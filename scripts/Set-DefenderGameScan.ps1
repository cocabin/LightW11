#Requires -RunAsAdministrator
# Defender'ı kapatmaz. Oyun sırasında yükünü azaltır:
#  LowPriority : zamanlanmış taramalar düşük öncelikte ve en fazla %25 işlemciyle çalışır
#  ExcludeGames: Steam, Epic ve Xbox oyun klasörlerini gerçek zamanlı taramadan hariç tutar
# Eski değerler ve eklenen istisnalar data klasörüne yedeklenir; Undo yalnızca bizim eklediklerimizi kaldırır.
param([ValidateSet('LowPriority','UndoLowPriority','ExcludeGames','UndoExcludeGames')][string]$Action = 'LowPriority')
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Common.ps1')
$data = Join-Path $PSScriptRoot '..\data'
$prioFile = Join-Path $data 'defender-priority-backup.json'
$exclFile = Join-Path $data 'defender-exclusions-added.json'

try { $pref = Get-MpPreference } catch { Write-Output 'ATLANDI: Microsoft Defender etkin değil (başka bir antivirüs kullanılıyor olabilir).'; return }
New-Item -ItemType Directory -Path $data -Force | Out-Null

function Get-GameFolders {
  $dirs = @()
  $steam = (Get-ItemProperty 'HKCU:\Software\Valve\Steam' -ErrorAction SilentlyContinue).SteamPath
  if ($steam) {
    $vdf = Join-Path $steam 'steamapps\libraryfolders.vdf'
    $libs = if (Test-Path $vdf) { Get-SteamLibraryPaths (Get-Content -Raw $vdf) } else { @($steam) }
    $dirs += $libs | ForEach-Object { Join-Path $_ 'steamapps\common' }
  }
  $epic = 'C:\ProgramData\Epic\EpicGamesLauncher\Data\Manifests'
  if (Test-Path $epic) {
    $dirs += Get-ChildItem $epic -Filter *.item | ForEach-Object { (Get-Content -Raw $_.FullName | ConvertFrom-Json).InstallLocation }
  }
  $dirs += Get-PSDrive -PSProvider FileSystem | ForEach-Object { Join-Path $_.Root 'XboxGames' }
  # Sadece var olan klasörler; sürücü kökü asla istisna yapılmaz
  @($dirs | Where-Object { $_ -and (Test-Path $_ -PathType Container) -and ($_.TrimEnd('\') -notmatch '^[A-Za-z]:$') } | ForEach-Object { $_.TrimEnd('\') } | Sort-Object -Unique)
}

switch ($Action) {
  'LowPriority' {
    if (-not (Test-Path $prioFile)) {
      @{ EnableLowCpuPriority = [bool]$pref.EnableLowCpuPriority; ScanAvgCPULoadFactor = [int]$pref.ScanAvgCPULoadFactor } | ConvertTo-Json | Set-Content $prioFile -Encoding UTF8
    }
    Set-MpPreference -EnableLowCpuPriority $true -ScanAvgCPULoadFactor 25
    Write-Output 'Uygulandı: Defender taramaları düşük öncelikte, en fazla %25 işlemci.'
  }
  'UndoLowPriority' {
    $old = if (Test-Path $prioFile) { Read-JsonHash $prioFile } else { @{ EnableLowCpuPriority = $false; ScanAvgCPULoadFactor = 50 } }
    Set-MpPreference -EnableLowCpuPriority ([bool]$old.EnableLowCpuPriority) -ScanAvgCPULoadFactor ([int]$old.ScanAvgCPULoadFactor)
    Remove-Item $prioFile -Force -ErrorAction SilentlyContinue
    Write-Output 'Geri alındı: Defender tarama önceliği eski haline döndü.'
  }
  'ExcludeGames' {
    $existing = @($pref.ExclusionPath)
    $added = @(if (Test-Path $exclFile) { Get-Content -Raw $exclFile | ConvertFrom-Json })
    $new = @(Get-GameFolders | Where-Object { $existing -notcontains $_ })
    if (-not $new.Count) { Write-Output 'Eklenecek yeni oyun klasörü bulunamadı.'; return }
    Add-MpPreference -ExclusionPath $new
    ConvertTo-Json @($added + $new | Sort-Object -Unique) | Set-Content $exclFile -Encoding UTF8
    $new | ForEach-Object { Write-Output "Uygulandı: taramadan hariç: $_" }
  }
  'UndoExcludeGames' {
    if (-not (Test-Path $exclFile)) { Write-Output 'Programın eklediği istisna yok.'; return }
    $added = @(Get-Content -Raw $exclFile | ConvertFrom-Json)
    if ($added.Count) { Remove-MpPreference -ExclusionPath $added }
    Remove-Item $exclFile -Force
    $added | ForEach-Object { Write-Output "Geri alındı: istisna kaldırıldı: $_" }
  }
}
