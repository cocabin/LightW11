# LightW11 öneri karşılaştırması (2026-11-29)

Kaynaklar: **W** = WinUtil (Chris Titus), **D** = Win11Debloat (Raphire), **U** = FR33THY Ultimate, **S** = FR33THY WinSux, **O** = O&O ShutUp10++, **K** = optimizerDuck.
W, D, U, S MIT lisanslı (kod alınırsa telif notu gerekir). O kapalı kaynak, K GPL v3; ikisinden sadece fikir alınır.

Amaç: oyun odaklı, güvenli ve geri alınabilir Windows 11 (24H2+) ayarı. Defender, TPM, Secure Boot, Windows Update korunur.
İki profil: **Masaüstü** ve **El konsolu** (ROG Ally X gibi; pil, uyku, taşınabilirlik önemli).

Renkler (O&O gibi): 🟢 Önerilen (profil seçer) · 🟡 Duruma bağlı (kullanıcı kendi seçer) · 🔴 Önerilmez (sadece bilerek)

`✓` programda var · `＋` yeni öneri · `!` mevcut seviyesi değişmeli

## 1. Programda olanlar: önerilen seviye

| Ayar | Kaynak | Masaüstü | El konsolu | Not |
|---|---|---|---|---|
| ✓ Recall kapat | D W | 🟢 | 🟢 | |
| ✓ Click to Do kapat | D | 🟢 | 🟢 | |
| ✓ Copilot kapat | D W S | 🟢 | 🟢 | |
| ✓ Windows AI hizmeti otomatik başlamasın | D | 🟢 | 🟢 | ! D'de varsayılan; bizde kapalı |
| ✓ Edge AI özellikleri kapat | D | 🟢 | 🟢 | ! şu an varsayılan değil |
| ✓ Paint / Not Defteri AI kapat | D | 🟢 | 🟢 | ! şu an varsayılan değil |
| ✓ Eski sağ tık menüsü | D W S | 🟡 | 🟡 | ! tercih meselesi, şu an varsayılan |
| ✓ Görev çubuğu sola | D S | 🟡 | 🟡 | ! tercih, şu an varsayılan |
| ✓ Widget'ları gizle | D W S | 🟢 | 🟢 | |
| ✓ Sohbet düğmesini gizle | D S | 🟢 | 🟢 | |
| ✓ Görev Görünümü düğmesini gizle | D S | 🟡 | 🟡 | ! tercih |
| ✓ Karanlık mod | D W S | 🟡 | 🟡 | ! tercih, şu an varsayılan |
| ✓ Görevi Sonlandır (sağ tık) | D W S | 🟢 | 🟢 | ! W standart listesinde |
| ✓ Dosya uzantılarını göster | D W S | 🟢 | 🟢 | ! güvenlik faydası, D varsayılan |
| ✓ Son etkin pencereye geç | D | 🟡 | 🟡 | |
| ✓ WU ile otomatik sürücü kurma kapalı | D S | 🟢 | 🟡 | ! konsolda OEM sürücüleri WU'dan gelir |
| ✓ Aygıt üretici uygulamalarını indirme | D W | 🟢 | 🟡 | ! konsolda Armoury Crate vb. |
| ✓ WPBT engelle | W S | 🟢 | 🔴 | ! masaüstünde W standart; Ally Armoury Crate'i bununla kurar |
| ✓ Gezgin Bu Bilgisayar'da açılsın | D S | 🟡 | 🟡 | |
| ✓ Gezginde Ana Sayfa / Galeri / OneDrive gizle | D W S | 🟡 | 🟡 | |
| ✓ Game DVR kapat | D W S | 🟢 | 🟢 | |
| ✓ Oyun Modu aç | W S | 🟢 | 🟢 | |
| ✓ Fare hızlandırma kapat | D W S U | 🟢 | 🟡 | konsolda fare yok sayılır |
| ✓ Ultimate güç planı | W S U | 🟢 | 🔴 | ! pil; çift CCD X3D'de 🔴 |
| ✓ USB/PCIe güç tasarrufu kapat | S U | 🟢 | 🔴 | ! pil, şu an varsayılan |
| ✓ Sessiz mod %99 | | 🟡 | 🟡 | |
| ✓ Oyunlara CPU/GPU önceliği | U | 🟢 | 🟢 | |
| ✓ Arka plan uygulamalarını kapat | W S U | 🟡 | 🟢 | ! masaüstünde bildirimleri bozabilir; konsolda pil |
| ✓ HAGS | S U | 🟡 | 🟡 | RTX 40/50 Frame Gen için açık |
| ✓ VBS / HVCI kapat | S U | 🔴 | 🔴 | güvenlik, bazı anti-cheat ister |
| ✓ Nagle kapat | | 🟡 | 🟡 | etkisi ölçülmedi |
| ✓ Pencereli oyun optimizasyonu | S U | 🟢 | 🟢 | |
| ✓ MPO kapat | W U | 🟡 | 🟡 | sadece titreme sorunu varsa |
| ✓ GPU MSI modu | U | 🟡 | 🔴 | APU'da gereksiz |
| ✓ Yapışkan Tuşlar kısayolu kapat | D W | 🟢 | 🟢 | ! şu an varsayılan değil |
| ✓ Xbox düğmesi Game Bar açmasın | D S | 🟢 | 🟡 | konsolda Game Bar kullanılıyor olabilir |
| ✓ Görüşmede ses kısılmasın | S | 🟢 | 🟢 | |
| ✓ Arka plan fare hız sınırı kaldır | U S | 🟡 | 🟡 | |
| ✓ Ön plana daha fazla CPU zamanı | U | 🟡 | 🟡 | |
| ✓ Ağ kartı güç tasarrufu ve uyandırma kapat | S U | 🟢 | 🟡 | Wi-Fi pil |
| ✓ Yazıcı servisi kapat | | 🟡 | 🟡 | yazıcı kullanmayan için |
| ✓ Mobil hotspot servisi kapat | | 🟢 | 🟡 | |
| ✓ Telefon servisi kapat | | 🟡 | 🟡 | Phone Link aramaları |
| ✓ Teredo kapat | W | 🔴 | 🔴 | ! Xbox / Game Pass çok oyunculu bağlantısını bozar, NAT 'Katı' görünebilir |
| ✓ ISATAP kapat | | 🟢 | 🟢 | |
| ✓ Defender kapat / güvenlik azaltmaları kapat | S U | 🔴 | 🔴 | |
| ✓ Xbox uygulamalarını / WebView2 kaldır | S | 🔴 | 🔴 | |
| ✓ Görsel efektler en iyi performans | W S | 🟡 | 🟡 | ! güncel donanımda fark yok, şu an varsayılan |
| ✓ Klavye ön yükleme ve menü gecikmesi kapat | S | 🟢 | 🟢 | |
| ✓ Power Throttling kapat | S | 🟢 | 🔴 | ! pil, şu an varsayılan |
| ✓ Teslimat Optimizasyonu kapat | D W S | 🟢 | 🟢 | |
| ✓ Hazırda bekletme kapat | W S | 🟡 | 🔴 | konsol uykuda pil biter |
| ✓ SysMain kapat | | 🟡 | 🟡 | |
| ✓ Şeffaflık kapat | D S | 🟡 | 🟡 | |
| ✓ Hızlı Başlat kapat | D S | 🟢 | 🟡 | ! sürücü sorunlarını azaltır |
| ✓ Spotlight ve kilit ekranı ipuçları kapat | D S | 🟢 | 🟢 | |
| ✓ Telemetri temel seviye | D W S O | 🟢 | 🟢 | |
| ✓ Reklam kimliği / kişiselleştirilmiş deneyim kapat | D S O | 🟢 | 🟢 | |
| ✓ Geri bildirim istekleri kapat | D S O | 🟢 | 🟢 | |
| ✓ Konum hizmeti kapat | D W S | 🟢 | 🟡 | ! konsolda otomatik saat dilimi |
| ✓ Önerilen uygulamaları otomatik kurma kapat | W | 🟢 | 🟢 | |
| ✓ Telemetri görevleri kapat | | 🟢 | 🟢 | |
| ✓ Ayarlar'da 365 önerileri kapat | D | 🟢 | 🟢 | ! şu an varsayılan değil |
| ✓ Edge reklam ve önerileri kapat | D | 🟢 | 🟢 | ! D varsayılan |
| ✓ Etkinlik geçmişi kapat | W S | 🟢 | 🟢 | ! W standart |
| ✓ Yazma/el yazısı verisi kapat | D S | 🟢 | 🟢 | ! |
| ✓ DiagTrack, WAP push, WER, faks, demo, LLTD, Insider → Manuel | W | 🟢 | 🟢 | |
| ✓ Harita / coğrafi konum servisi → Manuel | W | 🟢 | 🟡 | |
| ✓ Başlat: son uygulamalar / dosyalar / Önerilen gizle | D S | 🟢 | 🟢 | |
| ✓ Web ve Bing araması kapat | D W S | 🟢 | 🟢 | |
| ✓ Başlat ve Ayarlar reklamları kapat | D S | 🟢 | 🟢 | |
| ✓ Başlat'ta Telefon Bağlantısı gizle | D S | 🟢 | 🟢 | ! |
| ✓ Güvenlik dışı özellik güncellemelerini geciktir | D | 🟢 | 🟢 | ! |
| ✓ Oturum açıkken otomatik yeniden başlamayı önle | D | 🟢 | 🟢 | ! oyun ortasında yeniden başlama olmaz |
| ✓ Snap önerileri / yerleşimleri kapat | D S | 🟡 | 🟡 | |
| ✓ Filtre Tuşları ve Geçiş Tuşları kısayollarını kapat | K | 🟢 | 🟢 | oyunda yanlışlıkla açılmasın |
| ✓ Kullanılmayan eski servisleri kapat (Uzak Kayıt Defteri, AllJoyn, Net.Tcp, Uzaktan Erişim, App-V, UE-V) | K | 🟢 | 🟢 | |
| ✓ Edge arka planda çalışmasın | K | 🟢 | 🟢 | |
| ✓ Akıllı ad çözümlemeyi kapat | K | 🟢 | 🟢 | |

## 2. Yeni öneriler

### 🟢 Önerilen (iki profilde de, aksi yazmıyorsa)
| Ayar | Kaynak | Masaüstü | El konsolu | Not |
|---|---|---|---|---|
| ＋ Store arama önerilerini kapat | D W | 🟢 | 🟢 | |
| ＋ "Cihazını kurmayı bitir" ve hesap bildirimlerini kapat | D S | 🟢 | 🟢 | Scoobe, hesap bildirimi, yedekleme hatırlatması |
| ＋ Senkron sağlayıcı (OneDrive) reklam bildirimleri kapat | D S | 🟢 | 🟢 | |
| ＋ Başlangıç uygulaması gecikmesini kaldır | D S | 🟢 | 🟢 | |
| ＋ "Güncellemeleri hemen al" kapat | D | 🟢 | 🟢 | sadece yeni özelliklerin erken gelmesini kapatır; güvenlik güncellemeleri etkilenmez |
| ＋ Çevrimiçi konuşma tanıma kapat | D O | 🟢 | 🟢 | |
| ＋ Edge tanılama verisi politikası | D | 🟢 | 🟢 | |
| ＋ Görev çubuğu Copilot düğmesi / Copilot sabitleme ekranı | D S | 🟢 | 🟢 | |
| ＋ Gezgin otomatik klasör türü algılama kapat | W | 🟢 | 🟢 | büyük oyun klasörlerinde Gezgin hızlanır |
| ＋ Arama vurguları kapat | S O | 🟢 | 🟢 | |
| ＋ Bulut içerik araması kapat | S O | 🟢 | 🟢 | |
| ＋ Uzak Yardım kapat | S O | 🟢 | 🟢 | |
| ＋ Otomatik Kullan (AutoPlay) kapat | S | 🟢 | 🟢 | |
| ＋ Ekran okuyucu kısayolu kapat | S | 🟢 | 🟢 | oyunda yanlışlıkla açılmasın |
| ＋ Kullanılmayan uygulamaları arşivleme kapat | S | 🟢 | 🟢 | Store oyunları arşivlenmesin |
| ＋ Haritaları otomatik güncelleme kapat | S | 🟢 | 🟢 | |
| ＋ Cihazlar arası devam / paylaşım kapat | S | 🟢 | 🟢 | |
| ＋ Gezginde web hizmetleri kapat | S | 🟢 | 🟢 | |
| ＋ Masaüstü Spotlight simgesini gizle | D | 🟢 | 🟢 | |
| ＋ Ayrıntılı mavi ekran (BSoD) | W S | 🟢 | 🟢 | çökme nedeni okunur; sadece CrashControl\DisplayParameters, döküm ayarlarına dokunulmaz |
| ＋ Uzun dosya yolları | W S | 🟢 | 🟢 | yeniden başlatma gerekir |
| ＋ Pano bulut eşitleme kapat | O | 🟢 | 🟢 | |
| ＋ Ayarları buluta eşitleme kapat | O | 🟢 | 🟢 | |
| ＋ Ek telemetri paketi (AutoLogger, CEIP) | O | 🟢 | 🟢 | |
| ＋ Kilit ekranında kamera ve bildirim kapat | O | 🟢 | 🟢 | |
| ＋ Klavye tekrar gecikmesi en kısa | | 🟢 | 🟢 | |
| ＋ Ethernet enerji tasarrufu (EEE, Green Ethernet) kapat | S | 🟢 | – | konsolda Ethernet yok |
| ＋ Bul (Find My Device) kapat | D S O | 🟢 | 🔴 | konsol kaybolabilir |
| ＋ Modern Standby'da ağı kapat | D W | 🟡 | 🟢 | konsolda uykuda pil biter; D varsayılan |
| ＋ Pil yüzdesini göster | W | – | 🟢 | |
| ＋ Game Bar presence writer kapat | S | 🟢 | 🟡 | |
| ＋ Araçlar: geçici dosya silme, disk temizliği, başlangıç uygulamaları, SFC/DISM | W S U | 🟢 | 🟢 | ayar değil, araç düğmesi |

### 🟡 Duruma bağlı
| Ayar | Kaynak | Masaüstü | El konsolu | Not |
|---|---|---|---|---|
| ＋ Ayarlar Ana Sayfa'yı gizle | D W S | 🟡 | 🟡 | tercih |
| ＋ BitLocker otomatik şifrelemeyi engelle | D | 🟡 | 🔴 | var olanı çözmez, yenisini engeller |
| ＋ Depolama Algısı kapat | D W S | 🟡 | 🔴 | konsolda küçük SSD |
| ＋ Ayrılmış depolamayı kapat | W | 🟡 | 🟡 | ~7 GB kazanılır |
| ＋ svchost bölmeyi kapat (≤8 GB RAM) | W K | 🟡 | 🟡 | sadece az RAM'de; optimizerDuck 12 GB'a kadar uyguluyor |
| ＋ IPv4'ü tercih et | W | 🟡 | 🟡 | |
| ＋ Arama dizinleme kapat | W | 🟡 | 🟡 | Başlat araması yavaşlar |
| ＋ Edge debloat politikaları | W | 🟡 | 🟡 | |
| ＋ Razer / Logitech otomatik yazılım kurulumu engelle | W | 🟡 | 🟡 | |
| ＋ Açılışta Num Lock açık | W | 🟡 | – | |
| ＋ Ayrıntılı oturum açma iletileri | W | 🟡 | 🟡 | |
| ＋ Oturum açma ekranı bulanıklığı kapat | W S | 🟡 | 🟡 | |
| ＋ Kilit ekranını atla | W | 🟡 | 🔴 | konsolda güvenlik |
| ＋ Dinamik aydınlatma kapat | S | 🟡 | 🟡 | RGB yazılımıyla çakışıyorsa |
| ＋ Bellek sıkıştırma kapat | S U | 🟡 | 🔴 | sadece 32 GB+ RAM |
| ＋ Timer resolution (global istek) | S U | 🟡 | 🔴 | pil |
| ＋ Çekirdek park etmeyi kapat / min işlemci %100 | S U | 🟡 | 🔴 | çift CCD X3D'de 🔴 |
| ＋ Tüm aygıtlarda güç tasarrufu ve uyandırmayı kapat | S U | 🟡 | 🔴 | |
| ＋ Ekran kapanmasın / uyku kapalı | S | 🟡 | 🔴 | |
| ＋ AMD ULPS kapat | U | 🟡 | 🔴 | sadece AMD, sadece iki GPU'lu sistemde sorun varsa; tek GPU'da gereksiz |
| ＋ NVIDIA P0 durumu | U | 🟡 | – | sadece NVIDIA kartta gösterilir; güç tüketimi artar |
| ＋ HDCP kapat | U | 🟡 | 🟡 | Netflix, Disney+ vb. 4K ve bazı yayın uygulamaları bozulur |
| ＋ Pencereli oyunlarda VRR | S | 🟡 | 🟡 | |
| ＋ AMD güç modu "En iyi performans" | S | – | 🟡 | pil |
| ＋ İsteğe bağlı güncellemeleri kapat | | 🟡 | 🟡 | isteğe bağlı sürücü güncellemeleri de gelmez, elle kurulur |
| ＋ Dynamic Tick kapat | | 🟡 | 🔴 | bcdedit istisnası gerekir |
| ＋ Arama kutusunun WebView2 bileşenini kapat | K D | 🟡 | 🟡 | RAM kazancı; arama vurguları görünmeyebilir |
| ＋ Multimedya zamanlayıcı ek ayarları (SystemResponsiveness 10, ağ kısıtlama kapalı) | K | 🟡 | 🟡 | etkisi tartışmalı, oyuna göre değişir |
| ＋ Program Uyumluluk Yardımcısı'nı (PcaSvc) kapat | K | 🟡 | 🟡 | eski oyunlarda uyumluluk uyarısı gelmez |
| ＋ Donanım sensörlerini kapat | K | 🟡 | 🔴 | konsolda ekran döndürme ve parlaklık sensörü kullanılır |
| ＋ Güncelleme duraklatma süresini uzat | K | 🟡 | 🟡 | güvenlik yamaları da duraklar |
| ＋ Bluetooth servislerini kapat | K | 🟡 | 🔴 | Bluetooth kulaklık / kumanda kullanmıyorsan |
| ＋ Ağ paylaşımı servislerini kapat (dosya paylaşımı, UPnP, SSDP) | K | 🟡 | 🟡 | ağda dosya/yazıcı paylaşmıyorsan |
| ＋ Biyometrik servisi kapat (Windows Hello yüz/parmak izi) | K | 🟡 | 🔴 | Windows Hello kullanmıyorsan |
| ＋ Xbox Game Bar'ı tamamen kapat | K | 🟡 | 🟡 | FPS göstergesi ve kayıt için Game Bar kullanıyorsan seçme |
| ＋ Tam ekran optimizasyonlarını kapat | K | 🟡 | 🟡 | sadece belirli bir oyunda sorun varsa |
| ＋ NVIDIA DLSS göstergesi | K | 🟡 | – | sadece NVIDIA; DLSS'in çalıştığını ekranda gösterir |
| ＋ Gizli dosyaları göster | K W | 🟡 | 🟡 | tercih |
| ＋ Pano geçmişini aç (Win+V) | K | 🟡 | 🟡 | tercih |
| ＋ Görünüm tercihleri: masaüstü simgeleri, kısayol oku, görev çubuğu düğme birleştirme ve animasyonları, saatte saniye, Gezgin kompakt görünüm ve onay kutuları, pencere sallama | K | 🟡 | 🟡 | tercih, performansa etkisi yok |
| ＋ AMD video saat geçişini kapat | K | 🟡 | 🔴 | sadece AMD; video oynatmada takılma varsa |
| ＋ AMD PCIe bağlantı tasarrufunu (ASPM) kapat | K | 🟡 | 🔴 | sadece AMD; pil ve ısı artar |
| ＋ NVIDIA asenkron P-state'i kapat | K | 🟡 | – | sadece NVIDIA; güç tüketimi artar |
| ＋ Intel asenkron flip ve uyarlanır V-Sync'i kapat | K | 🟡 | 🟡 | sadece Intel GPU; takılma sorunu varsa |

### 🔴 Önerilmez (listede ya hiç olmayacak ya da sadece bilerek)
| Ayar | Kaynak | Not |
|---|---|---|
| ＋ UAC kapat | S U | güvenlik |
| ＋ Defender, SmartScreen, LSA, savunmasız sürücü engel listesi kapat | S U | korunan alan |
| ＋ Spectre/Meltdown, DEP, SMT/HT kapat | U | güvenlik / performans kaybı |
| ＋ Yazma önbelleği temizlemeyi kapat | S U | elektrik kesintisinde veri kaybı |
| ＋ IPv6'yı tamamen kapat / IPv4 dışındaki tüm ağ bağları | W S | bağlantı sorunları |
| ＋ Otomatik bakımı kapat | S | TRIM ve taramalar durur |
| ＋ Store uygulama güncellemelerini kapat | S | güvenlik |
| ＋ Bildirim alanı ve takvimi kapat | W | Windows bozulur |
| ＋ S3 uyku zorla | W | çoğu yeni cihazda yok |
| ＋ Saati UTC yap | W | sadece Linux çift açılış |
| ＋ Legacy / bağımsız flip modelini zorla | U | deneysel |
| ＋ ReBar zorla, Core 1 Thread 1 | U | deneysel |
| ＋ Yerel NVMe sürücüsü | U | yedekleme yazılımlarını bozar |
| ＋ Sürücü WHQL / Secure Boot atlatma | U | korunan alan |
| ＋ Edge kaldırma | W S | bizde zaten deneysel, kapalı |
| ＋ DDU ile sürücü silme, güç planlarını silme | S | geri alınamaz |
| ＋ Xbox servislerini kapat | K | Game Pass oyunları, Xbox kumandası (XboxGipSvc) ve çok oyunculu bozulur |
| ＋ AMD güç geçişini (power gating) kapat | K | kararsızlık ve aşırı ısınma riski |
| ＋ Windows bildirimlerini tamamen kapat | K | önemli uyarılar kaçar; oyunda Windows zaten rahatsız etmez modunu açar |
| ＋ Geliştirici modu / tüm güvenilir uygulamalara izin | K | güvenliği azaltır, oyuna etkisi yok |

## 3. Profillere etkisi

- **Masaüstü ön ayarı** artık Masaüstü sütunundaki 🟢 öğelerin tamamı (61 öğe).
- **El konsolu ön ayarı** artık El konsolu sütunundaki 🟢 öğelerin tamamı (48 öğe); Teredo çıkarıldı.
- **Sistem kontrolü**, açılıştaki işaretler ve 'Varsayılanlar' düğmesi artık cihazın önerilen ön ayarını kullanıyor: pilliyse El konsolu, değilse Masaüstü.
- Katalogda `risk` (düşük/orta/yüksek) yerine `level` alanı: `{ "desktop": "green", "handheld": "red" }` gibi.

## 4. Düğmeler ne seçiyor (şu anki hali)

Programdaki her ayar ve hangi düğmenin onu işaretlediği. **Varsayılan** = program açılınca ve sistem kontrolünde işaretlenen.
Düğmeler sadece kutuları işaretler; "Seçilenleri uygula"ya basmadan hiçbir şey değişmez.
Pilli cihazda "Oyun seçenekleri" düğmesi el konsolu sütununu, diğerlerinde masaüstü sütununu seçer.
| Ayar | Risk | Varsayılan | Masaüstü önerilen | El konsolu önerilen | Oyun seç. (masaüstü) | Oyun seç. (el konsolu) |
|---|---|---|---|---|---|---|
| **Yapay zeka** | | | | | | |
| Recall'u kapat (ekran geçmişi kaydı) | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| Click to Do'yu kapat | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| Copilot'u politika ile kapat | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| Microsoft Edge yapay zeka ve Copilot özelliklerini kapat | 🟢 düşük |  | ✓ | ✓ |  |  |
| Paint içindeki yapay zeka özelliklerini kapat | 🟢 düşük |  | ✓ | ✓ |  |  |
| Not Defteri içindeki yapay zeka özelliklerini kapat | 🟢 düşük |  | ✓ | ✓ |  |  |
| Windows AI hizmetini otomatik başlatma | 🟢 düşük |  | ✓ | ✓ | ✓ | ✓ |
| **Klasik görünüm** | | | | | | |
| Eski tip sağ tık menüsünü kullan | 🟢 düşük | ✓ |  |  |  |  |
| Görev çubuğu simgelerini sola hizala | 🟢 düşük | ✓ |  |  |  |  |
| Görev çubuğunda Widget'ları gizle | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| Görev çubuğunda Sohbet (Teams) düğmesini gizle | 🟢 düşük | ✓ | ✓ | ✓ |  |  |
| Görev çubuğunda Görev Görünümü düğmesini gizle | 🟢 düşük | ✓ |  |  |  |  |
| Karanlık modu aç (uygulamalar ve sistem) | 🟢 düşük | ✓ |  |  |  |  |
| Görev çubuğu sağ tık menüsüne Görevi Sonlandır ekle | 🟢 düşük |  | ✓ | ✓ |  |  |
| Görev çubuğu simgesine tıklayınca son etkin pencereye geç | 🟢 düşük |  |  |  |  |  |
| Şeffaflık efektlerini kapat | 🟢 düşük |  |  |  |  |  |
| **Sürücüler** | | | | | | |
| Sürücüleri Windows Update ile otomatik kurmayı kapat | 🟢 düşük | ✓ | ✓ |  | ✓ |  |
| Aygıt üreticilerinin uygulamalarını otomatik indirmeyi kapat | 🟢 düşük |  | ✓ |  |  |  |
| Anakartın Windows'a otomatik program kurmasını engelle (WPBT) | 🟡 orta |  | ✓ |  |  |  |
| **Dosya Gezgini** | | | | | | |
| Dosya Gezgini’ni Bu Bilgisayar’da aç | 🟢 düşük |  |  |  |  |  |
| Gezinme bölmesinde Ana Sayfa’yı gizle | 🟢 düşük |  |  |  |  |  |
| Gezinme bölmesinde Galeri’yi gizle | 🟢 düşük |  |  |  |  |  |
| Gezinme bölmesinde OneDrive’ı gizle | 🟢 düşük |  |  |  |  |  |
| Dosya uzantılarını göster | 🟢 düşük |  | ✓ | ✓ |  |  |
| **Oyun** | | | | | | |
| Oyun kaydını (Game DVR) kapat | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| Oyun Modunu aç | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| Fare hızlandırmayı kapat (nişan tutarlılığı) | 🟢 düşük | ✓ | ✓ |  | ✓ |  |
| Ultimate Performance güç planını etkinleştir | 🟢 düşük | ✓ | ✓ |  | ✓ |  |
| USB ve PCIe güç tasarrufunu kapat (fare ve cihaz takılmaları) | 🟢 düşük | ✓ | ✓ |  | ✓ |  |
| Sessiz mod: işlemci üst sınırını %99 yap (turbo kapanır, FPS düşer) | 🟡 orta |  |  |  |  |  |
| Oyunlara CPU ve GPU önceliği ver | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| Arka plan uygulamalarını kapat | 🟢 düşük | ✓ |  | ✓ |  | ✓ |
| Donanım hızlandırmalı GPU zamanlaması (HAGS) | 🟡 orta |  |  |  |  |  |
| VBS / HVCI kapat (isteğe bağlı, yüksek risk) | 🔴 yüksek |  |  |  |  |  |
| Nagle algoritmasını kapat (ağ gecikmesi, ölçülmedi) | 🟢 düşük |  |  |  |  |  |
| Pencereli oyunlar için optimizasyonları aç (borderless input lag) | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| Multiplane Overlay'i (MPO) kapat (titreme ve takılma düzeltmesi) | 🟡 orta |  |  |  |  |  |
| Ekran kartında MSI modunu aç (IRQ gecikmesi) | 🟡 orta |  |  |  |  |  |
| Shift tuşuna 5 kez basınca Yapışkan Tuşlar kısayolunu açmayı kapat | 🟢 düşük |  | ✓ | ✓ | ✓ | ✓ |
| Filtre Tuşları ve Geçiş Tuşları kısayollarını kapat | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| Kumandadaki Xbox düğmesinin Game Bar açmasını kapat | 🟢 düşük | ✓ | ✓ |  | ✓ |  |
| Görüşmede oyun sesinin kısılmasını kapat | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| Arka plan fare hız sınırını kaldır | 🟢 düşük |  |  |  |  |  |
| Ön plandaki uygulamaya daha fazla işlemci zamanı ver | 🟢 düşük |  |  |  |  |  |
| Defender taramalarını düşük öncelikte çalıştır (oyunu yavaşlatmasın) | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| Oyun klasörlerini Defender taramasından hariç tut | 🟡 orta |  |  |  |  |  |
| **Ağ** | | | | | | |
| Ağ kartı güç tasarrufunu ve uzaktan uyandırmayı kapat | 🟢 düşük | ✓ | ✓ |  | ✓ |  |
| Teredo tünelini kapat (önerilmez) | 🔴 yüksek |  |  |  |  |  |
| ISATAP tünelini kapat | 🟢 düşük |  | ✓ | ✓ | ✓ |  |
| Akıllı ad çözümlemeyi kapat | 🟢 düşük | ✓ | ✓ | ✓ |  |  |
| **Riskli seçenekler** | | | | | | |
| Microsoft Defender'ı devre dışı bırak (önerilmez) | 🔴 yüksek |  |  |  |  |  |
| Xbox uygulamalarını kaldır | 🔴 yüksek |  |  |  |  |  |
| WebView2'yi kaldır (deneysel) | 🔴 yüksek |  |  |  |  |  |
| Güvenlik azaltmalarını (Spectre/Meltdown) kapat (önerilmez) | 🔴 yüksek |  |  |  |  |  |
| **Performans** | | | | | | |
| Görsel efektleri en iyi performansa ayarla (3 seçenek açık kalır) | 🟢 düşük | ✓ |  |  |  |  |
| Klavye uygulamasının ön yüklemesini ve menü gecikmesini kapat | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| Güç kısıtlamasını (Power Throttling) kapat | 🟢 düşük | ✓ | ✓ |  | ✓ |  |
| Hazırda bekletmeyi kapat (disk alanı, hızlı başlatma kapanır) | 🟡 orta |  |  |  |  |  |
| SysMain (Superfetch) servisini kapat | 🟡 orta |  |  |  |  |  |
| Hızlı Başlat'ı kapat (temiz açılış, sürücü sorunlarını azaltır) | 🟢 düşük |  | ✓ |  | ✓ |  |
| Edge arka planda çalışmasın (Startup Boost, arka plan modu) | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| **Gizlilik ve arka plan** | | | | | | |
| Kilit ekranı Spotlight ve ipuçlarını kapat | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| Telemetriyi temel seviyeye indir | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| Reklam kimliğini kapat | 🟢 düşük | ✓ | ✓ | ✓ |  |  |
| Geri bildirim isteklerini kapat | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| Konum hizmetini kapat | 🟢 düşük | ✓ | ✓ |  |  |  |
| Kişiselleştirilmiş reklam ve öneriler için tanılama verisini kullanma | 🟢 düşük | ✓ | ✓ | ✓ |  |  |
| Windows'un önerilen uygulamaları otomatik kurmasını kapat | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| Telemetri zamanlanmış görevlerini kapat | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| Microsoft Edge’de reklam, haber ve önerileri kapat | 🟢 düşük |  | ✓ | ✓ |  |  |
| Etkinlik geçmişinin Windows ile eşitlenmesini kapat | 🟢 düşük |  | ✓ | ✓ |  |  |
| Yazma ve el yazısı verisi toplamayı kapat | 🟢 düşük |  | ✓ | ✓ |  |  |
| **Hizmetler** | | | | | | |
| Telemetri servisi (DiagTrack) → Manuel | 🟡 orta | ✓ | ✓ | ✓ | ✓ | ✓ |
| WAP push mesaj servisi → Manuel | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| Harita indirme servisi → Manuel | 🟢 düşük | ✓ | ✓ |  | ✓ |  |
| Coğrafi konum servisi → Manuel | 🟢 düşük | ✓ | ✓ |  |  |  |
| Windows hata raporlama servisi → Manuel | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| Faks servisi → Manuel | 🟢 düşük | ✓ | ✓ | ✓ |  |  |
| Mağaza demo servisi → Manuel | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| Ağ bulma eşleyici (LLTD) → Manuel | 🟢 düşük | ✓ | ✓ | ✓ |  |  |
| Windows Insider servisi → Manuel | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| Yazıcı servisini (Spooler) kapat | 🟢 düşük |  |  |  |  |  |
| Mobil hotspot servisini kapat | 🟢 düşük | ✓ | ✓ |  |  |  |
| Telefon bağlantı servisini kapat | 🟢 düşük | ✓ |  |  |  |  |
| Kullanılmayan eski servisleri kapat (Uzak Kayıt Defteri, AllJoyn, Net.Tcp, Uzaktan Erişim, App-V, UE-V) | 🟢 düşük | ✓ | ✓ | ✓ |  |  |
| **Başlat menüsü** | | | | | | |
| Son eklenen ve en çok kullanılan uygulamaları gizle | 🟢 düşük | ✓ | ✓ | ✓ |  |  |
| Son açılan dosyaları gizle | 🟢 düşük | ✓ | ✓ | ✓ |  |  |
| Başlatta 'Önerilen' bölümünü kapat | 🟢 düşük | ✓ | ✓ | ✓ |  |  |
| Arama kutusunda web önerilerini ve Bing sonuçlarını kapat | 🟢 düşük | ✓ | ✓ | ✓ |  |  |
| Başlat ve Ayarlar'daki reklam ve önerileri kapat | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| Başlat menüsündeki Telefon Bağlantısı bölümünü gizle | 🟢 düşük |  | ✓ | ✓ |  |  |
| Ayarlar’daki Microsoft 365 önerilerini kapat | 🟢 düşük |  | ✓ | ✓ |  |  |
| **Windows Update** | | | | | | |
| Yeni güvenlik dışı özellik güncellemelerini geciktir | 🟢 düşük |  | ✓ | ✓ |  |  |
| Oturum açıkken güncelleme sonrası otomatik yeniden başlamayı önle | 🟡 orta |  | ✓ | ✓ | ✓ | ✓ |
| Teslimat Optimizasyonunu kapat (eşler arası indirme ve bant genişliği) | 🟢 düşük | ✓ | ✓ | ✓ | ✓ | ✓ |
| **Pencere düzeni** | | | | | | |
| Pencere yakalarken uygulama önerilerini kapat | 🟢 düşük |  |  |  |  |  |
| Üstteki ve büyüt düğmesindeki Snap yerleşim açılır penceresini kapat | 🟢 düşük |  |  |  |  |  |

Öğe sayıları: Masaüstü önerilen: 65 · El konsolu önerilen: 52 · Oyun seç. (masaüstü): 38 · Oyun seç. (el konsolu): 29
