# Oyun performansını en çok etkileyen temel ayarları kontrol eder. Hiçbir şeyi değiştirmez.
# Çıktı: [TAMAM] iyi, [UYARI] düzeltilmesi önerilir, [BİLGİ] bilgi amaçlı.
$warn = 0
function Ok($m)   { Write-Output "[TAMAM] $m" }
function Warn($m) { Write-Output "[UYARI] $m"; $script:warn++ }
function Info($m) { Write-Output "[BİLGİ] $m" }

# 1) RAM hızı: XMP/EXPO kapalıysa RAM JEDEC hızında kalır (en büyük FPS ve 1% low kaybı)
try {
  $mods = @(Get-CimInstance Win32_PhysicalMemory)
  $speed = ($mods | Measure-Object ConfiguredClockSpeed -Minimum).Minimum
  $type = ($mods | Select-Object -First 1).SMBIOSMemoryType
  $gen = switch ($type) { 26 { 'DDR4' } 34 { 'DDR5' } default { '' } }
  $gb = [math]::Round((($mods | Measure-Object Capacity -Sum).Sum) / 1GB)
  if (($gen -eq 'DDR4' -and $speed -le 2666) -or ($gen -eq 'DDR5' -and $speed -le 4800)) {
    Warn "RAM $gen $speed MT/s çalışıyor. XMP/EXPO kapalı olabilir: BIOS'ta aç (çoğu kitte 3200-3600 DDR4, 6000+ DDR5)."
  } elseif ($speed) { Ok "RAM: $gb GB $gen $speed MT/s." }
  if ($mods.Count -eq 1) { Warn "Tek RAM modülü takılı (tek kanal). Çift kanal (2 modül) oyunlarda belirgin fark yaratır." }
  if ($gb -lt 16) { Warn "Toplam RAM $gb GB. Güncel oyunlar için 16 GB, tercihen 32 GB önerilir." }
} catch { Info "RAM bilgisi okunamadı." }

# 2) Monitör yenileme hızı
try {
  foreach ($g in Get-CimInstance Win32_VideoController | Where-Object CurrentRefreshRate) {
    if ($g.MaxRefreshRate -and $g.CurrentRefreshRate -lt $g.MaxRefreshRate -and $g.MaxRefreshRate -gt 60) {
      Warn "$($g.Name): ekran $($g.CurrentRefreshRate) Hz, desteklenen en yüksek $($g.MaxRefreshRate) Hz. Ayarlar > Ekran > Gelişmiş ekran'dan yükselt."
    } else { Ok "$($g.Name): ekran $($g.CurrentRefreshRate) Hz." }
  }
} catch { Info "Ekran bilgisi okunamadı." }

# 3) Güç planı
try {
  $plan = (powercfg /getactivescheme | Out-String).Trim()
  if ($plan -match '\((.+)\)') { $plan = $Matches[1] }
  if ($plan -match '(?i)saver|tasarruf') { Warn "Güç planı: $plan. Oyun için Dengeli veya Yüksek performans seç." }
  else { Ok "Güç planı: $plan." }
  $cap = powercfg /query SCHEME_CURRENT 54533251-82be-4824-96c1-47b60b740d00 bc5038f7-23e0-4960-96da-33abaf5935ec | Out-String
  if ($cap -match '(?i)AC.*?0x([0-9a-f]{8})') {
    $v = [Convert]::ToInt32($Matches[1], 16)
    if ($v -lt 100) { Warn "İşlemci üst sınırı %$v. Turbo hızları kapalı; oyun performansı için %100 yap (Oyun sekmesinde 'Sessiz mod' öğesini geri al)." }
  }
} catch { Info "Güç planı okunamadı." }

# 4) Pil
try {
  $bat = Get-CimInstance Win32_Battery -ErrorAction SilentlyContinue | Select-Object -First 1
  if ($bat) {
    if ($bat.BatteryStatus -eq 1) { Warn "Cihaz pilde çalışıyor. Oyun için şarja tak; pilde GPU ve CPU kısıtlanır." }
    else { Ok "Cihaz şarjda." }
  }
} catch { }

# 5) Windows oyun ayarları
$gm = (Get-ItemProperty 'HKCU:\Software\Microsoft\GameBar' -ErrorAction SilentlyContinue).AutoGameModeEnabled
if ($gm -eq 0) { Warn "Oyun Modu kapalı. Oyun sekmesinden aç." } else { Ok "Oyun Modu açık." }

$dx = (Get-ItemProperty 'HKCU:\Software\Microsoft\DirectX\UserGpuPreferences' -ErrorAction SilentlyContinue).DirectXUserGlobalSettings
if ($dx -match 'SwapEffectUpgradeEnable=1') { Ok "Pencereli oyunlar için optimizasyonlar açık." }
else { Warn "Pencereli oyunlar için optimizasyonlar kapalı. Kenarlıksız modda input lag'i düşürür; Oyun sekmesinden aç." }

$hags = (Get-ItemProperty 'HKLM:\SYSTEM\CurrentControlSet\Control\GraphicsDrivers' -ErrorAction SilentlyContinue).HwSchMode
if ($hags -eq 2) { Info "HAGS: açık. RTX 40/50'de Frame Generation için açık olmalı; diğer kartlarda kapalı genelde daha stabil." }
else { Info "HAGS: kapalı. RTX 40/50'de Frame Generation için açık olmalı; diğer kartlarda kapalı genelde daha stabil." }

$dvr = (Get-ItemProperty 'HKCU:\System\GameConfigStore' -ErrorAction SilentlyContinue).GameDVR_Enabled
if ($dvr -eq 1) { Warn "Arka plan oyun kaydı (Game DVR) açık. Kapatmak FPS'e iyi gelir." } else { Ok "Arka plan oyun kaydı kapalı." }

# 6) VBS (Memory Integrity)
try {
  $dg = Get-CimInstance -Namespace root\Microsoft\Windows\DeviceGuard -ClassName Win32_DeviceGuard -ErrorAction Stop
  if ($dg.VirtualizationBasedSecurityStatus -eq 2) {
    Info "VBS/Bellek bütünlüğü açık. Bazı oyunlarda %5-10 FPS'e mal olabilir; anti-cheat istemiyorsa kapatmak opsiyoneldir."
  } else { Ok "VBS kapalı." }
} catch { }

# 7) Overlay ve arka plan uygulamaları (takılma kaynağı olabilir)
$known = @{
  'Discord' = 'Discord (oyun içi overlay açıksa kapat)'
  'NVIDIA Overlay' = 'NVIDIA uygulaması overlay'
  'RTSS' = 'RivaTuner Statistics Server'
  'MSIAfterburner' = 'MSI Afterburner'
  'Overwolf' = 'Overwolf'
  'Medal' = 'Medal.tv kaydı'
  'obs64' = 'OBS (kayıt/yayın açıksa)'
  'RazerCortex' = 'Razer Cortex'
  'XboxPcAppFT' = 'Xbox uygulaması'
}
$running = @(Get-Process -ErrorAction SilentlyContinue | Where-Object { $known.ContainsKey($_.ProcessName) } | ForEach-Object { $known[$_.ProcessName] } | Sort-Object -Unique)
if ($running.Count) { Info ("Çalışan overlay/kayıt uygulamaları: " + ($running -join ', ') + ". Takılma yaşıyorsan önce bunların overlay'ini kapatıp dene.") }
else { Ok "Bilinen overlay uygulaması çalışmıyor." }

# 8) Disk boş alanı
try {
  $c = Get-CimInstance Win32_LogicalDisk -Filter "DeviceID='$($env:SystemDrive)'"
  $pct = [math]::Round(100 * $c.FreeSpace / $c.Size)
  if ($pct -lt 10) { Warn "$($env:SystemDrive) diskinde yalnızca %$pct boş alan var. SSD'ler dolunca yavaşlar; en az %15 boş bırak." }
  else { Ok "$($env:SystemDrive) boş alan: %$pct." }
} catch { }

# 9) Ekran kartı sürücüsü yaşı
try {
  foreach ($d in Get-CimInstance Win32_PnPSignedDriver -Filter "DeviceClass='DISPLAY'" | Where-Object DriverDate) {
    $age = ((Get-Date) - $d.DriverDate).Days
    if ($age -gt 180) { Warn "$($d.DeviceName) sürücüsü $age günlük. Üreticinin sitesinden güncelle (yeni oyunlarda takılma düzeltmeleri gelir)." }
    else { Ok "$($d.DeviceName) sürücüsü güncel ($age gün)." }
  }
} catch { }

Write-Output ""
Write-Output "Elle kontrol et (programdan okunamaz):"
Write-Output " • BIOS'u anakart sitesinden güncelle; yeni sürümler bellek uyumluluğu ve kararlılık düzeltmeleri getirir."
Write-Output " • BIOS'ta Resizable BAR / Smart Access Memory açık olsun."
Write-Output " • AMD işlemcide BIOS'tan Precision Boost Overdrive'ı (PBO) aç; soğutman yeterliyse ek performans sağlar."
Write-Output " • Kullanmadığın Wi-Fi, Bluetooth ve dahili GPU'yu BIOS'tan kapat; kullanılmayan aygıt daha az kesme üretir."
Write-Output " • Online oyunda gecikme dalgalanıyorsa ana sayfadaki ağ gecikmesi testini (bufferbloat) yap; sorun modemde olabilir."
Write-Output " • Monitör kablosu DisplayPort (veya HDMI 2.1) olsun; G-Sync/FreeSync açık olsun."
Write-Output " • FPS limitini yenileme hızının 3 altına koy (144 Hz → 141). Takılmayı ve input lag'i en çok bu düşürür."
Write-Output " • Oyun destekliyorsa NVIDIA Reflex (Açık + Boost) veya AMD Anti-Lag 2'yi aç."
Write-Output " • Wi-Fi ve Bluetooth sürücülerini Windows Update yerine anakartının (laptopsa üreticinin) sitesinden kur; genel sürücüler takılma yapabilir. (İpucu: JayzTwoCents'e teşekkürler)"
Write-Output ""
if ($warn -eq 0) { Write-Output "Sonuç: Sorun bulunmadı." } else { Write-Output "Sonuç: $warn uyarı. Önce bunları düzelt, büyük fark bunlardan gelir." }
