**LightW11**  
**Windows 11'i oyun için hafiflet, günlük kullanımı bozma.**  
LightW11; takılmayı, input lag'i ve arka plan yükünü azaltmayı hedefleyen, Türkçe ve İngilizce arayüzlü bir Windows 11 ayar aracıdır. Hangi ayarın ne yaptığını gösterir, seçimi sana bırakır ve uyguladığı ayarları geri alabilir.  
*⚠️* ***Sorumluluk sana ait.*** *Bu araç sistem ayarlarını değiştirir. İlk denemeni mümkünse sanal makinede veya yedeği alınmış bir sistemde yap. FPS kazancı donanıma ve oyuna göre değişir, hiçbir artış garanti edilmez.*  
**Öne çıkanlar**  
- **Sistem kontrolü:** RAM hızı (XMP/EXPO), ekran yenileme hızı, güç planı, overlay'ler ve sürücü yaşını okur. Hiçbir şeyi değiştirmez.  
- **Hazır profiller:** Masaüstü ve el konsolu için önerilen seçimleri tek tıkla işaretler. Uygulamadan önce değiştirebilirsin.  
- **Risk etiketleri:** Her ayarda düşük, orta veya yüksek risk etiketi ve kısa bir açıklama bulunur.  
- **Geri alma:** Değişen değerler yedeklenir. İstersen uygulamadan önce geri yükleme noktası da oluşturulur.  
- **Otomatik oyun modu:** Listedeki bir oyun açılınca gereksiz servisleri durdurur, kapanınca geri açar.  
- **Taşınabilir:** Kurulum yoktur. Yedekler ve günlükler exe'nin yanındaki `data` klasöründe durur, klasörü silince onlar da gider.  
**Sekmeler**  
  
|  |  |  
| - | - |  
| **Sekme** |  **İçerik** |  
| **Ana sayfa** |  Sistem kontrolü, profiller, oyun araçları, ağ gecikmesi testi, programı silme |  
| **Oyun** |  Oyun Modu, Game DVR, fare hızlandırma, güç planı, pencereli oyun optimizasyonu, USB/PCIe güç tasarrufu, HAGS ve MPO |  
| **Performans ve ağ** |  Görsel efektler, güç kısıtlaması, ağ kartı güç tasarrufu, ağ servisleri |  
| **Gizlilik ve yapay zeka** |  Telemetri, reklam kimliği, Recall, Copilot, gereksiz servisler |  
| **Görünüm** |  Başlat menüsü, eski sağ tık menüsü, görev çubuğu, Dosya Gezgini, pencere düzeni |  
| **Sürücüler** |  Wi-Fi ve Bluetooth sürücü önerisi, sürücü sürümleri, otomatik sürücü kurulumu |  
| **Uygulamalar** |  Hazır uygulamaları, isteğe bağlı olarak Edge ve OneDrive'ı kaldırma |  
| **Windows Update** |  Güncelleme davranışı ve sıfırlama |  
| **Riskli seçenekler** |  Defender, Spectre/Meltdown gibi varsayılan olarak kapalı seçenekler |  
  
   
**İndirme**  
Program taşınabilirdir, kurulum yapmaz ve Program Ekle/Kaldır listesinde görünmez.  
Gereksinimler: Windows 11 24H2 veya üzeri (x64) ve yönetici hakları. .NET kurman gerekmez.  
1. Bu deponun **Actions** sekmesinde en son başarılı **build-exe** çalışmasını aç.  
2. Sayfanın altındaki **LightW11** dosyasını indirip zip'ten çıkar.  
3. `LightW11.exe` dosyasını aç. Exe'nin yanındaki dosya ve klasörleri silme.  
Exe imzasız olduğu için Windows SmartScreen uyarı gösterebilir.  
**Kullanım**  
1. **Sistem kontrolü yap** ile en büyük kazançların nerede olduğunu gör.  
2. Bir **profil seç** veya sekmelerden kendi seçimini yap.  
3. İstersen **Önizleme** ile neyin değişeceğine bak.  
4. **Seçilenleri uygula** de ve gerekirse bilgisayarı yeniden başlat.  
Kaldırılan uygulamalar **Geri al** kapsamında değildir; onları Store'dan tekrar kurabilirsin.  
**Programı silme**  
Kurulum olmadığı için **klasörü silmen yeterlidir.** Bütün yedekler ve günlükler o klasörün içindeki `data` klasöründedir.  
- **Kapatırken:** Yedek veya görev varsa program "Artıklar silinsin mi?" diye sorar. Evet dersen hepsini kendisi siler.  
- **Ana sayfa > Programı sil:** İstersen önce ayarları geri alır, sonra klasörü ve tüm izleri siler.  
Windows'un programı hatırladığı kayıtlar her kapanışta otomatik temizlenir.  
Sistemde kalanlar: uyguladığın ve geri almadığın ayarlar, kaldırdığın uygulamalar, geri yükleme noktaları ve Windows'un olay günlüğü gibi kendi kayıtları.  
***Ayarları geri almak istiyorsan klasörü silmeden önce Geri al'ı kullan.*** *Otomatik oyun modunu açtıysan da önce kapat; bu Windows görevi klasörün dışındadır ve klasörle birlikte silinmez.*  
**Proje yapısı**  
```  
app/      WPF arayüzü (C#, .NET 8)  
 catalog/  Ayar listeleri (JSON)  
 scripts/  Ayarları uygulayan PowerShell script'leri  
 ui/       Sekmeler, profiller, oyun listesi ve çeviriler  
   
```  
   
**Teşekkürler**  
- [JayzTwoCents: Wi-Fi ve Bluetooth sürücülerini anakart sitesinden kurma ipucu](https://www.youtube.com/@Jayztwocents "https://www.youtube.com/@Jayztwocents")  
- [Chris Titus Tech WinUtil,](https://github.com/ChrisTitusTech/winutil "https://github.com/ChrisTitusTech/winutil") [Win11Debloat,](https://github.com/Raphire/Win11Debloat "https://github.com/Raphire/Win11Debloat") [FR33THY Ultimate ve](https://github.com/FR33THYFR33THY/Ultimate "https://github.com/FR33THYFR33THY/Ultimate") [WinSux: ayar fikirleri için incelenen projeler](https://github.com/FR33THYFR33THY/WinSux "https://github.com/FR33THYFR33THY/WinSux")  
