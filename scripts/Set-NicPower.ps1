#Requires -RunAsAdministrator
# Fiziksel ağ kartlarında güç tasarrufunu ve uzaktan uyandırmayı kapatır.
# Yalnızca kartın sürücüsünde zaten tanımlı olan ayarlara dokunur; eski değerler yedeklenir.
param([ValidateSet('Apply','Undo')][string]$Action = 'Apply')
$ErrorActionPreference = 'Stop'
$class = 'SYSTEM\CurrentControlSet\Control\Class\{4d36e972-e325-11ce-bfc1-08002be10318}'
$file = Join-Path $PSScriptRoot '..\data\nic-power-backup.json'
$names = '*EEE','AdvancedEEE','EEELinkAdvertisement','EnableGreenEthernet','GigaLite','PowerSavingMode','SipsEnabled','ULPMode','S5WakeOnLan','WakeOnLink','*WakeOnMagicPacket','*WakeOnPattern','*ModernStandbyWoLMagicPacket'

function Open-AdapterKeys {
  $guids = @(Get-NetAdapter -Physical -ErrorAction SilentlyContinue | ForEach-Object { "$($_.InterfaceGuid)".ToLower() })
  $root = [Microsoft.Win32.Registry]::LocalMachine.OpenSubKey($class)
  foreach ($sub in $root.GetSubKeyNames()) {
    if ($sub -notmatch '^\d{4}$') { continue }
    try { $key = [Microsoft.Win32.Registry]::LocalMachine.OpenSubKey("$class\$sub", $true) } catch { continue }
    if ($key -and $guids -contains "$($key.GetValue('NetCfgInstanceId'))".ToLower()) { [pscustomobject]@{ Sub = $sub; Key = $key } }
  }
}

if ($Action -eq 'Apply') {
  $backup = @{}
  if (Test-Path $file) { (Get-Content -Raw -Path $file -Encoding UTF8 | ConvertFrom-Json).PSObject.Properties | ForEach-Object { $backup[$_.Name] = $_.Value } }
  $count = 0
  foreach ($a in Open-AdapterKeys) {
    $saved = @{}
    # * ile başlayan adlar joker sayıldığı için kayıt defterine .NET ile erişilir
    $pnp = $a.Key.GetValue('PnPCapabilities', $null)
    $saved['PnPCapabilities'] = $pnp
    $a.Key.SetValue('PnPCapabilities', 24, [Microsoft.Win32.RegistryValueKind]::DWord)
    $count++
    $params = $a.Key.OpenSubKey('Ndi\Params')
    foreach ($n in $names) {
      $cur = $a.Key.GetValue($n, $null)
      $defined = ($null -ne $cur) -or ($params -and $params.OpenSubKey($n))
      if (-not $defined) { continue }
      $saved[$n] = $cur
      $a.Key.SetValue($n, '0', [Microsoft.Win32.RegistryValueKind]::String)
      $count++
    }
    if (-not $backup.ContainsKey($a.Sub)) { $backup[$a.Sub] = $saved }
  }
  New-Item -ItemType Directory -Path (Split-Path $file) -Force | Out-Null
  $backup | ConvertTo-Json -Depth 4 | Set-Content -Path $file -Encoding UTF8
  Write-Output "Ağ kartı güç tasarrufu kapatıldı: $count ayar. Etkin olması için yeniden başlat."
} else {
  if (-not (Test-Path $file)) { Write-Output 'Ağ kartı yedeği yok.'; return }
  $backup = Get-Content -Raw -Path $file -Encoding UTF8 | ConvertFrom-Json
  foreach ($adapter in $backup.PSObject.Properties) {
    $key = [Microsoft.Win32.Registry]::LocalMachine.OpenSubKey("$class\$($adapter.Name)", $true)
    if (-not $key) { continue }
    foreach ($v in $adapter.Value.PSObject.Properties) {
      if ($null -eq $v.Value) { $key.DeleteValue($v.Name, $false) }
      elseif ($v.Name -eq 'PnPCapabilities') { $key.SetValue($v.Name, [int]$v.Value, [Microsoft.Win32.RegistryValueKind]::DWord) }
      else { $key.SetValue($v.Name, "$($v.Value)", [Microsoft.Win32.RegistryValueKind]::String) }
    }
  }
  Remove-Item -Path $file -Force
  Write-Output 'Ağ kartı ayarları geri alındı. Etkin olması için yeniden başlat.'
}
