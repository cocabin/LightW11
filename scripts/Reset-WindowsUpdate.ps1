#Requires -RunAsAdministrator
# Windows Update bileşenlerini sıfırlar. Güncelleme açıldıktan sonra bozulursa kullanılır.
. (Join-Path $PSScriptRoot 'Common.ps1')
$ver = Test-WindowsSupport
if (-not $ver.Ok) { Write-Output "ENGELLENDİ: $($ver.Message)"; return }

$services = @('wuauserv','bits','cryptsvc','UsoSvc')
foreach ($s in $services) { Stop-Service -Name $s -Force -ErrorAction SilentlyContinue }

$sd  = Join-Path $env:SystemRoot 'SoftwareDistribution'
$cat = Join-Path $env:SystemRoot 'System32\catroot2'
$stamp = Get-Date -Format 'yyyyMMddHHmmss'
if (Test-Path $sd)  { Rename-Item $sd  "SoftwareDistribution.bak.$stamp"  -ErrorAction SilentlyContinue }
if (Test-Path $cat) { Rename-Item $cat "catroot2.bak.$stamp" -ErrorAction SilentlyContinue }

foreach ($s in $services) {
  # Yalnızca kapatılmış servis açılır; diğerlerinin başlangıç türü korunur
  if ((Get-Service -Name $s -ErrorAction SilentlyContinue).StartType -eq 'Disabled') { Set-Service -Name $s -StartupType Manual -ErrorAction SilentlyContinue }
  Start-Service -Name $s -ErrorAction SilentlyContinue
}
# Windows yeni klasörleri oluşturdu; eskileri sistemde artık bırakmasın
if (Test-Path "$sd.bak.$stamp")  { Remove-Item "$sd.bak.$stamp" -Recurse -Force -ErrorAction SilentlyContinue }
if (Test-Path "$cat.bak.$stamp") { Remove-Item "$cat.bak.$stamp" -Recurse -Force -ErrorAction SilentlyContinue }
Write-Output "Windows Update bileşenleri sıfırlandı."
