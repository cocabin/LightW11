#Requires -RunAsAdministrator
# Nagle algoritmasını aktif ağ arayüzlerinde kapatır/açar (TcpAckFrequency=1, TCPNoDelay=1).
# Etkisi oyun içi gecikmede ölçülmedi; isteğe bağlıdır.
param([ValidateSet('Disable','Enable')][string]$Action = 'Disable')
. (Join-Path $PSScriptRoot 'Common.ps1')
$base = 'HKLM:\SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces'
$backupFile = Join-Path $PSScriptRoot '..\data\nagle-backup.json'
$backup = @{}
if (Test-Path $backupFile) { $backup = Read-JsonHash $backupFile }
$ifaces = Get-ChildItem $base -ErrorAction SilentlyContinue
foreach ($i in $ifaces) {
  $props = Get-ItemProperty $i.PSPath -ErrorAction SilentlyContinue
  # Yalnızca gerçek IPv4 adresi olan arayüzler
  if (-not $props.DhcpIPAddress -and -not $props.IPAddress) { continue }
  if ($Action -eq 'Disable') {
    if (-not $backup.ContainsKey($i.PSChildName)) {
      $backup[$i.PSChildName] = @{
        AckExisted = $props.PSObject.Properties.Name -contains 'TcpAckFrequency'
        AckValue = $props.TcpAckFrequency
        NoDelayExisted = $props.PSObject.Properties.Name -contains 'TCPNoDelay'
        NoDelayValue = $props.TCPNoDelay
      }
    }
    New-ItemProperty -Path $i.PSPath -Name 'TcpAckFrequency' -PropertyType DWord -Value 1 -Force | Out-Null
    New-ItemProperty -Path $i.PSPath -Name 'TCPNoDelay' -PropertyType DWord -Value 1 -Force | Out-Null
  } else {
    if ($backup.ContainsKey($i.PSChildName)) {
      $b = $backup[$i.PSChildName]
      if ($b.AckExisted) { Set-ItemProperty -Path $i.PSPath -Name 'TcpAckFrequency' -Type DWord -Value $b.AckValue }
      else { Remove-ItemProperty -Path $i.PSPath -Name 'TcpAckFrequency' -ErrorAction SilentlyContinue }
      if ($b.NoDelayExisted) { Set-ItemProperty -Path $i.PSPath -Name 'TCPNoDelay' -Type DWord -Value $b.NoDelayValue }
      else { Remove-ItemProperty -Path $i.PSPath -Name 'TCPNoDelay' -ErrorAction SilentlyContinue }
      $backup.Remove($i.PSChildName)
    }
  }
}
if ($Action -eq 'Disable' -and $backup.Count) {
  New-Item -ItemType Directory -Path (Split-Path $backupFile) -Force | Out-Null
  $backup | ConvertTo-Json -Depth 6 | Set-Content -Path $backupFile -Encoding UTF8
} elseif ($Action -eq 'Enable') { Remove-Item $backupFile -Force -ErrorAction SilentlyContinue }
Write-Output "Nagle $Action uygulandı. Ağ arayüzlerini yeniden bağlamak gerekebilir."
