#Requires -RunAsAdministrator
param([ValidateSet('Apply','Undo')][string]$Action = 'Apply')
$ErrorActionPreference = 'Stop'
$file = Join-Path $PSScriptRoot '..\data\powerplan-backup.json'
if ($Action -eq 'Apply') {
  # Çift CCD'li X3D işlemcilerde AMD sürücüsü oyunları önbellekli CCD'ye almak için Dengeli planı kullanır
  $cpu = (Get-CimInstance Win32_Processor | Select-Object -First 1).Name
  if ($cpu -match '(?i)\b(79[05]0X3D|99[05]0X3D)\b') {
    Write-Output "ATLANDI: $cpu algılandı. Bu işlemcide çekirdek park etme için Dengeli plan gerekir; Ultimate Performance oyun performansını düşürebilir."
    return
  }
  if (Get-CimInstance Win32_Battery -ErrorAction SilentlyContinue) {
    Write-Output "UYARI: Pilli cihaz algılandı. Ultimate Performance ısıyı artırıp throttling'e yol açabilir; sorun olursa geri al."
  }
  if (-not (Test-Path $file)) {
    $out = powercfg /getactivescheme 2>&1 | Out-String
    if ($out -notmatch '(?i)([0-9a-f]{8}-(?:[0-9a-f]{4}-){3}[0-9a-f]{12})') { throw "Etkin güç planı GUID'si okunamadı: $out" }
    New-Item -ItemType Directory -Path (Split-Path $file) -Force | Out-Null
    @{ Guid = $Matches[1] } | ConvertTo-Json | Set-Content -Path $file -Encoding UTF8
  }
  $b = Get-Content -Raw $file | ConvertFrom-Json
  if ($b.CreatedGuid) { $created = [string]$b.CreatedGuid }
  else {
    $out = powercfg -duplicatescheme e9a42b02-d5df-448d-aa00-03f14749eb61 2>&1 | Out-String
    $created = if ($out -match '(?i)([0-9a-f]{8}-(?:[0-9a-f]{4}-){3}[0-9a-f]{12})') { $Matches[1] } else { 'e9a42b02-d5df-448d-aa00-03f14749eb61' }
  }
  powercfg -setactive $created
  $b | Add-Member -NotePropertyName CreatedGuid -NotePropertyValue $created -Force
  $b | ConvertTo-Json | Set-Content -Path $file -Encoding UTF8
} else {
  if (-not (Test-Path $file)) { Write-Output 'Önceki güç planı yedeği yok.'; return }
  $b = Get-Content -Raw $file | ConvertFrom-Json
  powercfg -setactive $b.Guid
  if ($b.CreatedGuid -and $b.CreatedGuid -ne $b.Guid -and $b.CreatedGuid -ne 'e9a42b02-d5df-448d-aa00-03f14749eb61') { powercfg -delete $b.CreatedGuid }
  Remove-Item $file -Force
}
