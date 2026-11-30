#Requires -RunAsAdministrator
param([ValidateSet('Apply','Undo')][string]$Action = 'Apply')
$ErrorActionPreference = 'Stop'
$key = 'HKLM:\SYSTEM\CurrentControlSet\Control\Power'
$file = Join-Path $PSScriptRoot '..\data\hibernate-backup.json'
if ($Action -eq 'Apply') {
  if (-not (Test-Path $file)) {
    $p = Get-ItemProperty -Path $key -Name HibernateEnabled -ErrorAction SilentlyContinue
    New-Item -ItemType Directory -Path (Split-Path $file) -Force | Out-Null
    @{ Existed = ($null -ne $p); Value = if ($p) { [int]$p.HibernateEnabled } else { 1 } } | ConvertTo-Json | Set-Content -Path $file -Encoding UTF8
  }
  powercfg /hibernate off
} else {
  $enabled = 1
  if (Test-Path $file) {
    $b = Get-Content -Raw $file | ConvertFrom-Json
    $enabled = [int]$b.Value
  }
  if ($enabled -eq 0) { powercfg /hibernate off } else { powercfg /hibernate on }
  Remove-Item $file -Force -ErrorAction SilentlyContinue
}
