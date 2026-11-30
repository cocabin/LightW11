# Görünüm ayarlarının etkinleşmesi için Gezgin'i yeniden başlatır.
# Windows Gezgin'i çoğu zaman kendisi açar; ayrıca başlatmak fazladan pencere açardı.
Stop-Process -Name explorer -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 2
if (-not (Get-Process -Name explorer -ErrorAction SilentlyContinue)) { Start-Process explorer.exe }
