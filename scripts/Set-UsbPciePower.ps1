#Requires -RunAsAdministrator
# Etkin güç planında USB seçici askıya almayı, USB 3 bağlantı tasarrufunu ve PCIe bağlantı tasarrufunu kapatır.
# Eski değerler plana özel olarak yedeklenir.
param([ValidateSet('Apply','Undo')][string]$Action = 'Apply')
$ErrorActionPreference = 'Stop'
$file = Join-Path $PSScriptRoot '..\data\usb-pcie-power-backup.json'
$usb = '2a737441-1930-4402-8d77-b2bebba308a3'
$pcie = '501a4d13-42af-4429-9fd1-a8218c268e20'
$settings = @(
  @{ Sub = $usb;  Set = '48e6b7a6-50f5-4782-a5d4-53bb8f07e226' },
  @{ Sub = $usb;  Set = 'd4e98f31-5ffe-4ce1-be31-1b38b384c009' },
  @{ Sub = $pcie; Set = 'ee12f906-d277-404b-b6da-e5fa1a576df5' }
)

if ($Action -eq 'Apply') {
  $out = powercfg /getactivescheme | Out-String
  if ($out -notmatch '(?i)([0-9a-f]{8}-(?:[0-9a-f]{4}-){3}[0-9a-f]{12})') { throw "Etkin güç planı GUID'si okunamadı: $out" }
  $scheme = $Matches[1]
  $items = @()
  foreach ($s in $settings) {
    $q = powercfg /query $scheme $s.Sub $s.Set 2>$null | Out-String
    # Bu ayar sistemde yoksa atlanır (bazı cihazlarda USB 3 ayarı bulunmaz)
    if ($LASTEXITCODE -ne 0) { $global:LASTEXITCODE = 0; continue }
    $hex = @([regex]::Matches($q, '0x[0-9a-fA-F]{8}') | ForEach-Object { $_.Value })
    if ($hex.Count -lt 2) { continue }
    $items += @{ Sub = $s.Sub; Set = $s.Set; Ac = [Convert]::ToInt32($hex[-2], 16); Dc = [Convert]::ToInt32($hex[-1], 16) }
    powercfg /setacvalueindex $scheme $s.Sub $s.Set 0
    powercfg /setdcvalueindex $scheme $s.Sub $s.Set 0
  }
  powercfg /setactive $scheme
  if (-not (Test-Path $file)) {
    New-Item -ItemType Directory -Path (Split-Path $file) -Force | Out-Null
    @{ Scheme = $scheme; Items = $items } | ConvertTo-Json -Depth 4 | Set-Content -Path $file -Encoding UTF8
  }
  Write-Output 'USB ve PCIe güç tasarrufu kapatıldı.'
} else {
  if (-not (Test-Path $file)) { Write-Output 'USB ve PCIe yedeği yok.'; return }
  $b = Get-Content -Raw -Path $file -Encoding UTF8 | ConvertFrom-Json
  # Güç planı da geri alındıysa bu plan silinmiş olabilir; o zaman yapılacak bir şey kalmaz
  powercfg /query $b.Scheme 2>$null | Out-Null
  if ($LASTEXITCODE -eq 0) {
    foreach ($i in $b.Items) {
      powercfg /setacvalueindex $b.Scheme $i.Sub $i.Set $i.Ac
      powercfg /setdcvalueindex $b.Scheme $i.Sub $i.Set $i.Dc
    }
    $out = powercfg /getactivescheme | Out-String
    if ($out -match [regex]::Escape($b.Scheme)) { powercfg /setactive $b.Scheme }
  }
  $global:LASTEXITCODE = 0
  Remove-Item -Path $file -Force
  Write-Output 'USB ve PCIe güç ayarları geri alındı.'
}
