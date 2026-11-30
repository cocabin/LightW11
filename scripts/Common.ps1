# Ortak kontroller: sürüm, koruma listesi, geri yükleme noktası.
# Tüm script'ler bunu dot-source eder: . "$PSScriptRoot\Common.ps1"

$script:ProtectedPath = Join-Path $PSScriptRoot '..\catalog\protected.json'

function Test-WindowsSupport {
  # Sürüm listesi ui\supported.json içinde. Eşleşmeyen sürüm engellenir.
  $cv = Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion'
  $cfg = Get-Content -Raw -Path (Join-Path $PSScriptRoot '..\ui\supported.json') -Encoding UTF8 | ConvertFrom-Json
  $match = $cfg.versions | Where-Object { $_.display -eq $cv.DisplayVersion -and ([int]$cv.CurrentBuild -ge [int]$_.minBuild) } | Select-Object -First 1
  if (-not $match) {
    # Gelecekteki sürümler engellenmez, yalnızca uyarılır; 24H2 altı desteklenmez
    if ([int]$cv.CurrentBuild -ge 26100) {
      return [pscustomobject]@{ Ok = $true; Status = 'untested'
        Message = "Bu Windows sürümü ($($cv.DisplayVersion), build $($cv.CurrentBuild)) henüz test edilmedi; dikkatli kullan." }
    }
    return [pscustomobject]@{ Ok = $false; Status = 'unsupported'
      Message = "Desteklenmeyen sürüm: $($cv.DisplayVersion) (build $($cv.CurrentBuild))." }
  }
  $msg = if ($match.message) { $match.message } else { "$($match.display) doğrulandı." }
  return [pscustomobject]@{ Ok = $true; Status = $match.status; Message = $msg }
}

function Get-Protected {
  return Get-Content -Raw -Path $script:ProtectedPath -Encoding UTF8 | ConvertFrom-Json
}

# Bir öğe koruma listesine dokunuyorsa açıklama döner, yoksa $null
function Test-TweakAgainstProtected($tweak, $protected) {
  foreach ($r in $tweak.registry) {
    foreach ($p in $protected.registry_prefixes) {
      if ($r.path -like "$p*") { return "Koruma listesi: $($r.path)" }
    }
  }
  foreach ($c in $tweak.commands) {
    $text = "$($c.apply) $($c.undo)"
    # İzinli script'ler Defender'ı kapatmaz (bkz. protected.json allowed_scripts)
    if (@($protected.allowed_scripts | Where-Object { $text -match [regex]::Escape($_) }).Count) { continue }
    foreach ($bad in $protected.commands_forbidden) {
      if ($text -match [regex]::Escape($bad)) { return "Koruma listesi komutu: $bad" }
    }
  }
  return $null
}

function New-RestorePoint {
  # Windows aynı 24 saat içinde yalnızca bir geri yükleme noktasına izin verir; hata olursa işlem durmaz
  try {
    Enable-ComputerRestore -Drive "$env:SystemDrive\" -ErrorAction SilentlyContinue
    Checkpoint-Computer -Description 'LightW11 öncesi' -RestorePointType MODIFY_SETTINGS -ErrorAction Stop
    Write-Output 'Geri yükleme noktası oluşturuldu.'
  } catch {
    Write-Output "Geri yükleme noktası oluşturulamadı (son 24 saatte zaten bir nokta olabilir): $($_.Exception.Message)"
  }
}

# Windows PowerShell 5.1 (powershell.exe, uygulamanın kullandığı) ConvertFrom-Json -AsHashtable desteklemez.
# Bu yardımcılar JSON'u iç içe hashtable'a çevirir.
function ConvertTo-PlainHashtable($obj) {
  if ($null -eq $obj) { return $null }
  if ($obj -is [System.Management.Automation.PSCustomObject]) {
    $h = @{}
    foreach ($p in $obj.PSObject.Properties) { $h[$p.Name] = ConvertTo-PlainHashtable $p.Value }
    return $h
  }
  if ($obj -is [System.Collections.IDictionary]) {
    $h = @{}
    foreach ($k in $obj.Keys) { $h[$k] = ConvertTo-PlainHashtable $obj[$k] }
    return $h
  }
  if (($obj -is [System.Collections.IEnumerable]) -and ($obj -isnot [string])) {
    return @($obj | ForEach-Object { ConvertTo-PlainHashtable $_ })
  }
  return $obj
}

function Read-JsonHash($path) {
  return ConvertTo-PlainHashtable (Get-Content -Raw -Path $path -Encoding UTF8 | ConvertFrom-Json)
}

# Steam libraryfolders.vdf metninden kütüphane klasörlerini çıkarır ("path" "D:\\SteamLibrary")
function Get-SteamLibraryPaths([string]$VdfText) {
  @([regex]::Matches($VdfText, '"path"\s+"([^"]+)"') | ForEach-Object { $_.Groups[1].Value -replace '\\\\', '\' })
}
