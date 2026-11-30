# Ekran kartı shader önbelleklerini temizler. Oyunlar ilk açılışta yeniden derler.
$paths = @(
  "$env:LOCALAPPDATA\NVIDIA\DXCache",
  "$env:LOCALAPPDATA\NVIDIA\GLCache",
  "$env:LOCALAPPDATA\AMD\DxCache",
  "$env:LOCALAPPDATA\AMD\GLCache",
  "$env:LOCALAPPDATA\D3DSCache"
)
foreach ($p in $paths) {
  if (Test-Path $p) {
    $mb = [math]::Round(((Get-ChildItem $p -Recurse -File -ErrorAction SilentlyContinue | Measure-Object Length -Sum).Sum) / 1MB, 1)
    Get-ChildItem $p -Force -ErrorAction SilentlyContinue | Remove-Item -Recurse -Force -ErrorAction SilentlyContinue
    Write-Output "Temizlendi: $p ($mb MB)"
  }
}
Write-Output 'Shader önbelleği temizliği bitti.'
