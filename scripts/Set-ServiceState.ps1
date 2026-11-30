#Requires -RunAsAdministrator
param(
  [Parameter(Mandatory)][string]$Name,
  [ValidateSet('Apply','Undo')][string]$Action = 'Apply',
  [ValidateSet('Manual','Disabled')][string]$StartupType = 'Manual'
)
$ErrorActionPreference = 'Stop'
$service = Get-Service -Name $Name -ErrorAction SilentlyContinue
if (-not $service) { Write-Output "Servis mevcut değil, atlandı: $Name"; return }
$key = "HKLM:\SYSTEM\CurrentControlSet\Services\$Name"
$backupDir = Join-Path $PSScriptRoot '..\data\service-backup'
$backupFile = Join-Path $backupDir "$Name.json"

if ($Action -eq 'Apply') {
  if (-not (Test-Path $backupFile)) {
    $props = Get-ItemProperty -Path $key
    $snapshot = @{
      StartExisted = $props.PSObject.Properties.Name -contains 'Start'
      Start = $props.Start
      DelayedExisted = $props.PSObject.Properties.Name -contains 'DelayedAutoStart'
      Delayed = $props.DelayedAutoStart
      WasRunning = $service.Status -eq 'Running'
    }
    New-Item -ItemType Directory -Path $backupDir -Force | Out-Null
    $snapshot | ConvertTo-Json | Set-Content -Path $backupFile -Encoding UTF8
  }
  if ($service.Status -eq 'Running') { Stop-Service -Name $Name -Force -ErrorAction SilentlyContinue }
  $start = if ($StartupType -eq 'Disabled') { 4 } else { 3 }
  Set-ItemProperty -Path $key -Name Start -Type DWord -Value $start
  if (Test-Path $key) { Remove-ItemProperty -Path $key -Name DelayedAutoStart -ErrorAction SilentlyContinue }
  Write-Output "$Name başlangıç türü $StartupType yapıldı."
} else {
  if (-not (Test-Path $backupFile)) { Write-Output "Önceki servis yedeği yok: $Name"; return }
  $b = Get-Content -Raw -Path $backupFile | ConvertFrom-Json
  if ($b.StartExisted) { Set-ItemProperty -Path $key -Name Start -Type DWord -Value ([int]$b.Start) }
  else { Remove-ItemProperty -Path $key -Name Start -ErrorAction SilentlyContinue }
  if ($b.DelayedExisted) { Set-ItemProperty -Path $key -Name DelayedAutoStart -Type DWord -Value ([int]$b.Delayed) }
  else { Remove-ItemProperty -Path $key -Name DelayedAutoStart -ErrorAction SilentlyContinue }
  if ($b.WasRunning) { Start-Service -Name $Name -ErrorAction SilentlyContinue }
  else { Stop-Service -Name $Name -Force -ErrorAction SilentlyContinue }
  Remove-Item -Path $backupFile -Force
  Write-Output "$Name önceki başlangıç türüne ve çalışma durumuna döndürüldü."
}
