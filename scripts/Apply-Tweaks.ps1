#Requires -RunAsAdministrator
<#
  Genel ayar motoru (registry + komut).
  -Action Preview   : değişmeden listeler
  -Action Check     : registry değerlerinin şu an olması gereken değerde olup olmadığını gösterir
  -Action Apply     : uygular, orijinal değerleri kategori yedeğine kaydeder (her öğeden sonra)
  -Action Undo      : yedekten ve uygulanmış öğelerin komut geri alımlarından geri döndürür
  -CatalogPath      : kategori dosyası (ör. catalog\gaming.json)
  -IncludeOptional  : "default": false olan öğeleri de dahil eder
  -RestorePoint     : Apply'dan önce geri yükleme noktası oluşturur (UI kullanıcıya sorar)
  -OptIn            : kullanıcının bilerek seçtiği riskli öğeler (defender,xbox,webview2,mitigations)
#>
param(
  [ValidateSet('Preview','Apply','Undo','Check')]
  [string]$Action = 'Preview',
  [Parameter(Mandatory)] [string]$CatalogPath,
  [string]$BackupPath,
  [switch]$IncludeOptional,
  [switch]$RestorePoint,
  [string[]]$OptIn = @()
)

$ErrorActionPreference = 'Stop'
$ScriptsDir = $PSScriptRoot
. (Join-Path $PSScriptRoot 'Common.ps1')
$OptIn = @($OptIn | ForEach-Object { $_ -split ',' } | Where-Object { $_ })

# 1) Sürüm kontrolü: her işlemde zorunlu
$ver = Test-WindowsSupport
if (-not $ver.Ok) { Write-Output "ENGELLENDİ: $($ver.Message)"; return }
if ($ver.Status -ne 'supported') { Write-Output "UYARI: $($ver.Message)" }

function Get-CurrentValue($path, $name) {
  try {
    if ($name -eq '') {
      if (-not (Test-Path $path)) { return $null }
      return (Get-Item -Path $path).GetValue('')
    }
    return (Get-ItemProperty -Path $path -Name $name -ErrorAction Stop).$name
  } catch { return $null }
}

function Set-Value($path, $name, $type, $value) {
  if (-not (Test-Path $path)) { New-Item -Path $path -Force | Out-Null }
  if ($name -eq '') { Set-Item -Path $path -Value $value; return }
  if ($type -eq 'DWord') {
    # 0xFFFFFFFF gibi işaretsiz değerleri 32-bit işaretli değere çevir
    $v = [int64]$value
    if ($v -gt 2147483647) { $v = $v - 4294967296 }
    $value = [int]$v
  }
  New-ItemProperty -Path $path -Name $name -PropertyType $type -Value $value -Force | Out-Null
}

function Test-SameValue($cur, $expected, $type) {
  # Değer hiç yoksa uygulanmış sayılmaz (boş metin beklenen ayarlarda yanlış sonuç vermesin)
  if ($null -eq $cur) { return $false }
  if ($type -eq 'DWord') {
    return (([int64]$cur -band 4294967295L) -eq ([int64]$expected -band 4294967295L))
  }
  return ("$cur" -eq "$expected")
}

$catalog = Get-Content -Raw -Path $CatalogPath -Encoding UTF8 | ConvertFrom-Json
if (-not $PSBoundParameters.ContainsKey('BackupPath')) {
  $BackupPath = Join-Path $PSScriptRoot "..\data\$($catalog.category)-backup.json"
}

# 2) Koruma listesi: eşleşen öğeler atlanır ve bildirilir
$protected = Get-Protected
$tweaks = @()
foreach ($t in ($catalog.tweaks | Where-Object { ($_.default -ne $false) -or $IncludeOptional })) {
  $why = Test-TweakAgainstProtected $t $protected
  # Kullanıcı bilerek seçtiyse (optin) koruma listesi bu öğe için devre dışı kalır
  $userChose = $t.optin -and ($OptIn -contains $t.optin)
  if ($why -and -not $userChose) { Write-Output "ATLANDI [$($t.id)]: $why"; continue }
  $tweaks += $t
}

# Komutlardaki {SCRIPTS} yer tutucusu script klasörüne çevrilir (Invoke-Expression içinde $PSScriptRoot boş kalabiliyor)
function Invoke-TweakCommand($cmd) {
  $cmd = $cmd.Replace('{SCRIPTS}', $ScriptsDir)
  # Clear the native exit status so a prior command cannot make a successful
  # PowerShell-only action look like a failure (or hide a failed native tool).
  $global:LASTEXITCODE = 0
  Invoke-Expression $cmd
  if ($global:LASTEXITCODE -ne 0) { throw "Komut başarısız oldu (çıkış kodu $global:LASTEXITCODE): $cmd" }
}

# Yeni oluşturulacak anahtar zincirinin en üstteki halkası; geri alırken yalnızca bizim açtıklarımız silinir
function Get-MissingRoot($path) {
  if (Test-Path $path) { return $null }
  $top = $path
  $p = Split-Path $path -Parent
  while ($p -and -not (Test-Path $p)) { $top = $p; $p = Split-Path $p -Parent }
  return $top
}

function Remove-EmptyKeys($path, $top) {
  $p = $path
  while ($p -and (Test-Path $p)) {
    $k = Get-Item -Path $p
    if ($k.SubKeyCount -gt 0 -or $k.ValueCount -gt 0) { return }
    Remove-Item -Path $p
    if ($p -eq $top) { return }
    $p = Split-Path $p -Parent
  }
}

function Save-Backup($backup) {
  $dir = Split-Path $BackupPath
  if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
  $backup | ConvertTo-Json -Depth 6 | Set-Content -Path $BackupPath -Encoding UTF8
}

switch ($Action) {

  'Preview' {
    foreach ($t in $tweaks) {
      Write-Output ("[{0}] {1} (risk: {2})" -f $t.id, $t.title, $t.risk)
      foreach ($r in $t.registry) {
        Write-Output ("    {0}\{1}: {2} -> {3}" -f $r.path, $r.name, "$(Get-CurrentValue $r.path $r.name)", "$($r.value)")
      }
      foreach ($c in $t.commands) { Write-Output "    komut: $($c.apply)" }
    }
  }

  'Check' {
    # Her öğe için tek satır: seçenek adı ve durumu. Ham registry değerleri gösterilmez.
    $done = 0; $notDone = 0; $partial = 0; $unknown = 0
    foreach ($t in $tweaks) {
      $total = @($t.registry).Count
      if ($total -eq 0) {
        if (@($t.commands).Count -gt 0) {
          Write-Output "[KONTROL EDİLEMEZ] $($t.title)"
          $unknown++
        }
        continue
      }
      $okCount = 0
      foreach ($r in $t.registry) {
        $cur = Get-CurrentValue $r.path $r.name
        if (Test-SameValue $cur $r.value $r.type) { $okCount++ }
      }
      if ($okCount -eq $total)  { Write-Output "[UYGULANMIŞ]   $($t.title)"; $done++ }
      elseif ($okCount -eq 0)   { Write-Output "[UYGULANMAMIŞ] $($t.title)"; $notDone++ }
      else                      { Write-Output "[KISMEN]        $($t.title) ($okCount/$total değer)"; $partial++ }
    }
    Write-Output ""
    Write-Output "Özet: $done uygulanmış, $partial kısmen, $notDone uygulanmamış, $unknown komutla yapılan (kontrol edilemez)."
    Write-Output "Not: Komutla yapılan öğeler otomatik kontrol edilemez."
  }

  'Apply' {
    if ($RestorePoint) { New-RestorePoint }

    # Uygulamadan önce etkilenen registry anahtarlarının .reg yedeği
    $regDir = Join-Path $PSScriptRoot ("..\data\reg-backup\" + (Get-Date -Format 'yyyyMMdd-HHmmss'))
    $paths = @($tweaks | ForEach-Object { $_.registry } | ForEach-Object { $_.path } | Sort-Object -Unique)
    if ($paths.Count) { New-Item -ItemType Directory -Path $regDir -Force | Out-Null }
    $i = 0
    foreach ($rp in $paths) {
      $i++
      $native = $rp.Replace('HKCU:', 'HKCU').Replace('HKLM:', 'HKLM')
      # Anahtar yoksa atla; cmd üzerinden çalıştırmak PowerShell'in hata kayıtlarını önler
      cmd /c "reg query ""$native"" >nul 2>&1"
      if ($LASTEXITCODE -eq 0) { cmd /c "reg export ""$native"" ""$(Join-Path $regDir "$i.reg")"" /y >nul 2>&1" }
    }
    if ($paths.Count) {
      Write-Output "Kayıt defteri yedeği: $regDir"
      # Yedekler birikmesin: son 20 kayıt tutulur
      Get-ChildItem (Split-Path $regDir) -Directory | Sort-Object Name -Descending | Select-Object -Skip 20 | Remove-Item -Recurse -Force
    }

    $backup = @{}
    if (Test-Path $BackupPath) { $backup = Read-JsonHash $BackupPath }
    if (-not $backup.ContainsKey('__applied')) { $backup['__applied'] = @() }

    foreach ($t in $tweaks) {
      try {
        foreach ($r in $t.registry) {
          $key = "$($r.path)|$($r.name)"
          $cur = Get-CurrentValue $r.path $r.name
          # Orijinal değer yalnızca ilk kez kaydedilir
          if (-not $backup.ContainsKey($key)) {
            $backup[$key] = @{ path = $r.path; name = $r.name; existed = ($null -ne $cur); value = $cur; type = $r.type; top = (Get-MissingRoot $r.path) }
          }
          Set-Value $r.path $r.name $r.type $r.value
        }
        foreach ($c in $t.commands) {
          Invoke-TweakCommand $c.apply
        }
        if ($backup['__applied'] -notcontains $t.id) { $backup['__applied'] = @($backup['__applied']) + $t.id }
        # Arayüz bu satırı öğe kimliğiyle eşleştirip ilerlemeyi sayar: "Uygulandı [id]: başlık"
        Write-Output "Uygulandı [$($t.id)]: $($t.title)"
      }
      catch {
        Write-Output "HATA [$($t.id)]: $($_.Exception.Message)"
      }
      # Her öğeden sonra yedeği kaydet: yarıda kesilse bile geri alma mümkün kalır
      Save-Backup $backup
    }
  }

  'Undo' {
    $applied = @()
    if (Test-Path $BackupPath) {
      $backup = Read-JsonHash $BackupPath
      if ($backup.ContainsKey('__applied')) { $applied = @($backup['__applied']) }
      foreach ($key in @($backup.Keys | Where-Object { $_ -ne '__applied' })) {
        $b = $backup[$key]
        try {
          if ($b.existed) { Set-Value $b.path $b.name $b.type $b.value }
          elseif ($b.name -eq '') { Remove-ItemProperty -Path $b.path -Name '(default)' -ErrorAction SilentlyContinue }
          else { Remove-ItemProperty -Path $b.path -Name $b.name -ErrorAction SilentlyContinue }
        } catch { Write-Output "  UYARI (geri alma): $($b.path)\$($b.name): $($_.Exception.Message)" }
      }
      # Programın açtığı anahtarlar boş kaldıysa silinir; en derin anahtardan başlanır
      $created = @($backup.Keys | Where-Object { $_ -ne '__applied' } | ForEach-Object { $backup[$_] } | Where-Object { $_.top })
      foreach ($b in ($created | Sort-Object { $_.path.Length } -Descending)) { Remove-EmptyKeys $b.path $b.top }
      Remove-Item -Path $BackupPath -Force
    }
    foreach ($t in $tweaks) {
      if ($applied -notcontains $t.id) { continue }
      foreach ($c in $t.commands) {
        if ($c.undo) {
          try { Invoke-TweakCommand $c.undo } catch { Write-Output "  UYARI [$($t.id)]: $($_.Exception.Message)" }
        }
      }
    }
    Write-Output "Geri alındı."
  }
}

# Gezgin'i arayüz iş sonunda bir kez yeniden başlatır (Restart-Explorer.ps1)
