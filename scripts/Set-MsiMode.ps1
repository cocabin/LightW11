#Requires -RunAsAdministrator
# Ekran kartının MSI (Message Signaled Interrupts) modunu açar/kapatır.
# Orijinal değerler data\msi-backup.json içine kaydedilir, Disable bunları geri yükler.
# NVIDIA sürücü güncellemesi bu değeri sıfırlayabilir: sürücü kurulumundan sonra tekrar çalıştır.
param([ValidateSet('Enable','Disable')][string]$Action = 'Enable')
. (Join-Path $PSScriptRoot 'Common.ps1')
$ver = Test-WindowsSupport
if (-not $ver.Ok) { Write-Output "ENGELLENDİ: $($ver.Message)"; return }

$backupFile = Join-Path $PSScriptRoot '..\data\msi-backup.json'
$backup = @{}
if (Test-Path $backupFile) { $backup = Read-JsonHash $backupFile }

$gpus = Get-CimInstance Win32_VideoController | Where-Object { $_.PNPDeviceID -like 'PCI\*' }
foreach ($g in $gpus) {
  $key = "HKLM:\SYSTEM\CurrentControlSet\Enum\$($g.PNPDeviceID)\Device Parameters\Interrupt Management\MessageSignaledInterruptProperties"
  if (-not (Test-Path $key)) { Write-Output "Anahtar yok, atlandı: $($g.Name)"; continue }
  $cur = (Get-ItemProperty -Path $key -Name MSISupported -ErrorAction SilentlyContinue).MSISupported

  if ($Action -eq 'Enable') {
    if (-not $backup.ContainsKey($g.PNPDeviceID)) { $backup[$g.PNPDeviceID] = @{ existed = ($null -ne $cur); value = $cur } }
    Set-ItemProperty -Path $key -Name MSISupported -Value 1 -Type DWord
    Write-Output "MSI açıldı: $($g.Name)"
  } else {
    if ($backup.ContainsKey($g.PNPDeviceID)) {
      $b = $backup[$g.PNPDeviceID]
      if ($b.existed) { Set-ItemProperty -Path $key -Name MSISupported -Value $b.value -Type DWord }
      else { Remove-ItemProperty -Path $key -Name MSISupported -ErrorAction SilentlyContinue }
      $backup.Remove($g.PNPDeviceID)
    }
    Write-Output "MSI geri alındı: $($g.Name)"
  }
}

if ($backup.Count -eq 0) { Remove-Item $backupFile -Force -ErrorAction SilentlyContinue }
else { New-Item -ItemType Directory -Path (Split-Path $backupFile) -Force | Out-Null; $backup | ConvertTo-Json -Depth 6 | Set-Content -Path $backupFile -Encoding UTF8 }
Write-Output 'Değişiklik için yeniden başlatma gerekir.'
