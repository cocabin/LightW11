#Requires -RunAsAdministrator
# Oyun oturumu: oyun sırasında arka plan servislerini durdurur, bitince geri açar.
param([ValidateSet('Start','Stop')][string]$Action = 'Start')
$state = Join-Path $PSScriptRoot '..\data\game-session.json'
$svcs = @('WSearch','SysMain','DiagTrack','WerSvc','MapsBroker','lfsvc','dmwappushservice')

if ($Action -eq 'Start') {
  if (Test-Path $state) { Write-Output 'Oyun oturumu zaten aktif.'; return }
  $saved = @{}
  foreach ($s in $svcs) {
    $svc = Get-Service -Name $s -ErrorAction SilentlyContinue
    if ($svc -and $svc.Status -eq 'Running') {
      $saved[$s] = 'Running'
      Stop-Service -Name $s -Force -ErrorAction SilentlyContinue
    }
  }
  New-Item -ItemType Directory -Path (Split-Path $state) -Force | Out-Null
  $saved | ConvertTo-Json | Set-Content -Path $state -Encoding UTF8
  Write-Output ('Oyun oturumu başladı. Durdurulan servisler: ' + (($saved.Keys) -join ', '))
}
else {
  if (-not (Test-Path $state)) { Write-Output 'Aktif oyun oturumu yok.'; return }
  $saved = Get-Content -Raw -Path $state -Encoding UTF8 | ConvertFrom-Json
  foreach ($p in $saved.PSObject.Properties) { Start-Service -Name $p.Name -ErrorAction SilentlyContinue }
  Remove-Item -Path $state -Force
  Write-Output 'Oyun oturumu bitti, servisler geri açıldı.'
}
