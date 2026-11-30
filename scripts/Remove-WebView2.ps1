#Requires -RunAsAdministrator
# DENEYSEL: WebView2 çalışma zamanını sistem kurulum aracıyla kaldırır.
$root = Join-Path ${env:ProgramFiles(x86)} 'Microsoft\EdgeWebView\Application'
$setup = Get-ChildItem -Path $root -Recurse -Filter setup.exe -ErrorAction SilentlyContinue |
         Where-Object FullName -match 'Installer' | Select-Object -First 1
if (-not $setup) { Write-Output 'WebView2 kurulum dosyası bulunamadı, atlandı.'; return }
Get-Process msedgewebview2 -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Process $setup.FullName -ArgumentList '--uninstall --msedgewebview --system-level --verbose-logging --force-uninstall' -Wait
Write-Output 'WebView2 kaldırma komutu çalıştırıldı. Bazı uygulamalar çalışmayabilir.'
