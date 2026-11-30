# Mevcut oyun kayıtlarını (Videos\Captures) listeler veya siler.
# -Action Preview: sadece sayı ve boyut. -Action Run: siler. Silme geri alınamaz.
param([ValidateSet('Preview','Run')][string]$Action = 'Preview')
$dir = Join-Path $env:USERPROFILE 'Videos\Captures'
if (-not (Test-Path $dir)) { Write-Output 'Kayıt klasörü yok, silinecek bir şey bulunamadı.'; return }
$files = Get-ChildItem -Path $dir -File -Recurse -ErrorAction SilentlyContinue
$mb = [math]::Round((($files | Measure-Object Length -Sum).Sum) / 1MB, 1)
if ($Action -eq 'Preview') { Write-Output "Kayıt sayısı: $($files.Count), toplam: $mb MB ($dir)"; return }
$files | Remove-Item -Force -ErrorAction SilentlyContinue
Write-Output "Silindi: $($files.Count) dosya, $mb MB."
