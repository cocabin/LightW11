#Requires -RunAsAdministrator
<#
  Windows Update aç/kapat.
  -Action Disable : otomatik güncellemeyi ve Update servisini kapatır (önerilmez).
  -Action Enable  : geri açar.
  İşaret dosyası, programı kaldırırken güncellemenin geri açılması içindir.
#>
param(
  [ValidateSet('Disable','Enable')]
  [string]$Action = 'Disable'
)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Common.ps1')
$ver = Test-WindowsSupport
if (-not $ver.Ok) { Write-Output "ENGELLENDİ: $($ver.Message)"; return }
$policy = 'HKLM:\SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate\AU'
$services = @('wuauserv','UsoSvc')
$flag = Join-Path $PSScriptRoot '..\data\wu-disabled.flag'

if ($Action -eq 'Disable') {
  if (-not (Test-Path $policy)) { New-Item -Path $policy -Force | Out-Null }
  New-ItemProperty -Path $policy -Name 'NoAutoUpdate' -PropertyType DWord -Value 1 -Force | Out-Null
  New-ItemProperty -Path $policy -Name 'AUOptions' -PropertyType DWord -Value 1 -Force | Out-Null

  foreach ($s in $services) {
    Stop-Service -Name $s -Force -ErrorAction SilentlyContinue
    Set-Service -Name $s -StartupType Disabled -ErrorAction SilentlyContinue
  }
  New-Item -ItemType Directory -Path (Split-Path $flag) -Force | Out-Null
  Set-Content -Path $flag -Value '1'
  Write-Output "Windows Update kapatıldı."
  Write-Output "Uyarı: Secure Boot sertifika güncellemeleri ve oyun/sürücü düzeltmeleri gecikebilir. Anti-cheat uyumluluğu için periyodik olarak açıp güncelleme kontrolü yapmanız önerilir."
}
else {
  if (Test-Path $policy) {
    Remove-ItemProperty -Path $policy -Name 'NoAutoUpdate' -ErrorAction SilentlyContinue
    Remove-ItemProperty -Path $policy -Name 'AUOptions' -ErrorAction SilentlyContinue
  }
  foreach ($s in $services) {
    Set-Service -Name $s -StartupType Manual -ErrorAction SilentlyContinue
    Start-Service -Name $s -ErrorAction SilentlyContinue
  }
  Remove-Item -Path $flag -Force -ErrorAction SilentlyContinue
  Write-Output "Windows Update açıldı."
}
