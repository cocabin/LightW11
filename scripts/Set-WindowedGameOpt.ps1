# "Pencereli oyunlar için optimizasyonlar" ayarını açar/geri alır.
# DirectXUserGlobalSettings içinde Auto HDR gibi başka ayarlar da durduğu için değer üzerine yazılmaz, yalnızca
# SwapEffectUpgradeEnable anahtarı eklenir. Orijinal değer data içinde saklanır.
param([ValidateSet('Apply','Undo')][string]$Action = 'Apply')
$ErrorActionPreference = 'Stop'
$key = 'HKCU:\Software\Microsoft\DirectX\UserGpuPreferences'
$name = 'DirectXUserGlobalSettings'
$file = Join-Path $PSScriptRoot '..\data\windowed-opt-backup.json'
$cur = (Get-ItemProperty -Path $key -Name $name -ErrorAction SilentlyContinue).$name

if ($Action -eq 'Apply') {
  if (-not (Test-Path $file)) {
    New-Item -ItemType Directory -Path (Split-Path $file) -Force | Out-Null
    @{ Existed = ($null -ne $cur); Value = "$cur" } | ConvertTo-Json | Set-Content -Path $file -Encoding UTF8
  }
  $parts = @("$cur" -split ';' | Where-Object { $_ -and $_ -notmatch '^SwapEffectUpgradeEnable=' })
  $new = (($parts + 'SwapEffectUpgradeEnable=1') -join ';') + ';'
  if (-not (Test-Path $key)) { New-Item -Path $key -Force | Out-Null }
  New-ItemProperty -Path $key -Name $name -PropertyType String -Value $new -Force | Out-Null
  Write-Output 'Pencereli oyunlar için optimizasyonlar açıldı.'
} else {
  if (-not (Test-Path $file)) { Write-Output 'Pencereli oyun ayarı için yedek yok.'; return }
  $b = Get-Content -Raw -Path $file -Encoding UTF8 | ConvertFrom-Json
  if ($b.Existed) { New-ItemProperty -Path $key -Name $name -PropertyType String -Value $b.Value -Force | Out-Null }
  else { Remove-ItemProperty -Path $key -Name $name -ErrorAction SilentlyContinue }
  Remove-Item $file -Force
  Write-Output 'Pencereli oyun ayarı önceki değerine döndürüldü.'
}
