#Requires -RunAsAdministrator
param([ValidateSet('Apply','Undo')][string]$Action='Apply')
$ErrorActionPreference='Stop'
$serviceKey='HKLM:\SYSTEM\CurrentControlSet\Services\WSAIFabricSvc'
$backup=Join-Path $PSScriptRoot '..\data\ai-service-start-backup.json'
if (-not (Test-Path $serviceKey)) {
  Write-Output 'WSAIFabricSvc bulunamadı; hiçbir değişiklik yapılmadı.'
  return
}
if ($Action -eq 'Apply') {
  $start=(Get-ItemProperty -Path $serviceKey -Name Start -ErrorAction SilentlyContinue).Start
  if ($null -eq $start) { Write-Output 'Hizmet başlangıç değeri bulunamadı; atlandı.'; return }
  if (-not (Test-Path $backup)) {
    $dir=Split-Path $backup
    if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
    @{Start=[int]$start} | ConvertTo-Json | Set-Content -Path $backup -Encoding UTF8
  }
  New-ItemProperty -Path $serviceKey -Name Start -PropertyType DWord -Value 3 -Force | Out-Null
  Write-Output 'WSAIFabricSvc başlangıcı El ile yapıldı.'
} else {
  if (-not (Test-Path $backup)) { Write-Output 'AI hizmeti için geri alma yedeği bulunamadı.'; return }
  $saved=Get-Content -Raw -Path $backup -Encoding UTF8 | ConvertFrom-Json
  New-ItemProperty -Path $serviceKey -Name Start -PropertyType DWord -Value ([int]$saved.Start) -Force | Out-Null
  Remove-Item -Path $backup -Force
  Write-Output 'WSAIFabricSvc önceki başlangıç değerine döndürüldü.'
}
