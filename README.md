<p align="center"><img src="docs/banner.png" width="860" alt="LightW11"></p>

<p align="center"><b>English</b> · <a href="#-türkçe">Türkçe</a></p>

<p align="center"><img src="docs/screenshot.png" width="860" alt="LightW11 Game tab"></p>

LightW11 trims Windows 11 for gaming without breaking everyday use. It shows what every setting does, changes **nothing** until you press **Apply selected**, backs up every value it touches and can undo it.

## ⬇️ Download

| Platform | File | How |
|---|---|---|
| 🪟 Windows 11 24H2+ (x64) | [LightW11-1.0.0-windows-x64.zip](https://github.com/cocabin/LightW11/releases/latest) | Unzip anywhere, run `LightW11.exe` as administrator. Nothing to install, no .NET needed. |

All versions: [Releases](https://github.com/cocabin/LightW11/releases). The exe is unsigned, so SmartScreen may show a warning.

## ✨ Features

<table>
<tr>
<td valign="top" width="50%">

**🔍 System check**
- Reads RAM speed (XMP/EXPO), refresh rate, power plan, overlays and driver age
- Ticks the recommended settings that are not applied yet
- Keeps the boxes you changed by hand

**🎮 One-click selections**
- Desktop recommended, Handheld recommended, Game options
- They only tick boxes; nothing is applied yet

**🧠 Smart recommendations**
- Battery-aware: no battery-draining tweaks on handhelds
- X3D-aware: no Ultimate Performance plan on X3D CPUs
- Warns about conflicting selections

</td>
<td valign="top" width="50%">

**🚦 Clear status**
- 🟢 already applied · 🟡 will change · 🔴 high risk
- Progress while applying: `45 / 46 settings applied`
- Lists any setting that failed, with the reason

**↩️ Undo**
- Every changed value is backed up
- Optional Windows restore point before applying

**🛡️ Safety limits**
- Never touches Defender, TPM, Secure Boot or the Windows Update service
- Risky options live in their own tab, off by default
- Turkish and English interface

</td>
</tr>
</table>

## 🖱️ Buttons

| Button | What it does |
|---|---|
| **System check** | Hardware report and a colour-coded list of what will change |
| **Desktop / Handheld recommended** | Ticks the recommended settings for that device |
| **Game options** | Ticks only the settings that help in games |
| **Preview** | Shows what will change, without changing anything |
| **Apply selected** | Applies the ticked settings (asks about a restore point first) |
| **Undo** | Restores the backed-up values |

Removed apps are not covered by Undo; reinstall them from the Store.

## 🔒 Privacy

Backups and logs stay next to the exe in the `data` folder, **on your device only**. LightW11 sends nothing anywhere: no analytics, no tracking. To remove it, delete the folder (use **Undo** first if you want your settings back).

<details>
<summary>🛠️ <b>Build from source</b></summary>

Needs the .NET 8 SDK.

```powershell
dotnet publish app\LightW11.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o out
```

Tests (Windows PowerShell, Pester 3):

```powershell
Invoke-Pester -Script tests
```

</details>

---

## 🇹🇷 Türkçe

LightW11, Windows 11'i günlük kullanımı bozmadan oyun için hafifletir. Her ayarın ne yaptığını gösterir, sen **Seçilenleri uygula** demeden **hiçbir şeyi** değiştirmez, dokunduğu her değeri yedekler ve geri alabilir.

### ⬇️ İndir

| Platform | Dosya | Nasıl |
|---|---|---|
| 🪟 Windows 11 24H2+ (x64) | [LightW11-1.0.0-windows-x64.zip](https://github.com/cocabin/LightW11/releases/latest) | İstediğin yere aç, `LightW11.exe`'yi yönetici olarak çalıştır. Kurulum yok, .NET gerekmez. |

Tüm sürümler: [Releases](https://github.com/cocabin/LightW11/releases). Exe imzasız olduğu için SmartScreen uyarı gösterebilir.

### ✨ Özellikler

<table>
<tr>
<td valign="top" width="50%">

**🔍 Sistem kontrolü**
- RAM hızı (XMP/EXPO), yenileme hızı, güç planı, overlay'ler ve sürücü yaşını okur
- Önerilen ama henüz uygulanmamış ayarları işaretler
- Elle değiştirdiğin kutulara dokunmaz

**🎮 Tek tıkla seçim**
- Masaüstü önerilen, El konsolu önerilen, Oyun seçenekleri
- Yalnızca kutuları işaretler, hiçbir şey uygulanmaz

**🧠 Akıllı öneriler**
- Pilli cihazda pili tüketen ayarları önermez
- X3D işlemcide Ultimate Performance güç planını önermez
- Birbiriyle çelişen seçimlerde uyarır

</td>
<td valign="top" width="50%">

**🚦 Açık durum**
- 🟢 zaten uygulanmış · 🟡 değişecek · 🔴 yüksek riskli
- Uygularken ilerleme: `45 / 46 ayar uygulandı`
- Uygulanamayan ayarı nedeniyle birlikte gösterir

**↩️ Geri alma**
- Değişen her değer yedeklenir
- İstersen önce Windows geri yükleme noktası oluşturulur

**🛡️ Güvenlik sınırı**
- Defender, TPM, Secure Boot ve Windows Update servisine dokunmaz
- Riskli seçenekler ayrı sekmede, varsayılan olarak kapalı
- Türkçe ve İngilizce arayüz

</td>
</tr>
</table>

### 🖱️ Düğmeler

| Düğme | Ne yapar |
|---|---|
| **Sistem kontrolü yap** | Donanım raporu ve neyin değişeceğini gösteren renkli liste |
| **Masaüstü / El konsolu önerilen** | O cihaz için önerilen ayarları işaretler |
| **Oyun seçenekleri** | Yalnızca oyunda işe yarayan ayarları işaretler |
| **Önizleme** | Hiçbir şeyi değiştirmeden neyin değişeceğini gösterir |
| **Seçilenleri uygula** | İşaretli ayarları uygular (önce geri yükleme noktasını sorar) |
| **Geri al** | Yedeklenen değerleri geri yükler |

Kaldırılan uygulamalar Geri al kapsamında değildir; Store'dan tekrar kurulabilir.

### 🔒 Gizlilik

Yedekler ve günlükler exe'nin yanındaki `data` klasöründe, **yalnızca senin cihazında** durur. LightW11 hiçbir yere veri göndermez: analiz yok, takip yok. Silmek için klasörü silmen yeterli (ayarlarını geri istiyorsan önce **Geri al**'ı kullan).

<details>
<summary>🛠️ <b>Kaynaktan derleme</b></summary>

.NET 8 SDK gerekir.

```powershell
dotnet publish app\LightW11.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o out
```

Testler (Windows PowerShell, Pester 3):

```powershell
Invoke-Pester -Script tests
```

</details>

---

<sub>Ayar fikirleri için incelenen projeler / Projects reviewed for ideas: [WinUtil](https://github.com/ChrisTitusTech/winutil) · [Win11Debloat](https://github.com/Raphire/Win11Debloat) · [FR33THY Ultimate](https://github.com/FR33THYFR33THY/Ultimate) · [WinSux](https://github.com/FR33THYFR33THY/WinSux) · [optimizerDuck](https://github.com/itsfatduck/optimizerDuck) · O&O ShutUp10++ · Wi-Fi/Bluetooth driver tip: [JayzTwoCents](https://www.youtube.com/@Jayztwocents)</sub>
