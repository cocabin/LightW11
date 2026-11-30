# Sorun bildirirken kullanılacak sistem özeti. Programın data klasörüne metin dosyası yazar.
$dataDir = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\data'))
New-Item -ItemType Directory -Path $dataDir -Force | Out-Null
$out = Join-Path $dataDir 'LightW11-rapor.txt'
$cs  = Get-CimInstance Win32_ComputerSystem
$cpu = Get-CimInstance Win32_Processor | Select-Object -First 1
$gpu = Get-CimInstance Win32_VideoController
$cv  = Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion'
$ramGb = [math]::Round($cs.TotalPhysicalMemory / 1GB, 1)

$lines = @()
$lines += "Tarih: $(Get-Date)"
$lines += "Bilgisayar: $($cs.Manufacturer) $($cs.Model)"
$lines += "Windows: $($cv.ProductName) $($cv.DisplayVersion) (build $($cv.CurrentBuild))"
$lines += "CPU: $($cpu.Name)"
$lines += "RAM: $ramGb GB"
foreach ($g in $gpu) { $lines += "GPU: $($g.Name) - sürücü $($g.DriverVersion)" }
$lines += '--- Uygulanan kategori yedekleri ---'
$lines += Get-ChildItem (Join-Path $PSScriptRoot '..\data') -Filter '*-backup.json' -ErrorAction SilentlyContinue |
          ForEach-Object { "$($_.Name) - $($_.LastWriteTime)" }
$lines += '--- Kayıt defteri yedek klasörleri ---'
$lines += Get-ChildItem (Join-Path $PSScriptRoot '..\data\reg-backup') -Directory -ErrorAction SilentlyContinue |
          ForEach-Object { $_.Name }

Set-Content -Path $out -Value $lines -Encoding UTF8
Write-Output "Rapor oluşturuldu: $out"
