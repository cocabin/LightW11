# Aşama 0: Hata Düzeltmeleri ve Test Düzeni — Uygulama Planı

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** İlk incelemede bulunan güvenlik açığını (H1) ve dört hatayı (H2–H5) kapatmak; PowerShell script'leri için çalışan bir test düzeni kurmak.

**Architecture:** Script'lerin çoğu `#Requires -RunAsAdministrator` taşıdığı için testlerde doğrudan çalıştırılamaz (test kabuğu yönetici değil). Bu yüzden test edilecek mantık `scripts/Common.ps1` içine saf (ya da yalnızca HKCU'ya yazan) fonksiyonlar olarak çıkarılır; asıl script'ler bu fonksiyonları çağırır. Testler Windows PowerShell 5.1 ile gelen Pester 3.4 ile yazılır.

**Tech Stack:** Windows PowerShell 5.1, Pester 3.4.0 (yerleşik, `Should Be` sözdizimi — `Should -Be` 3.4'te yok), GitHub Actions (`windows-latest`, `shell: powershell`).

**Spec:** Ayrı bir tasarım belgesi yok. Gereksinimler bu sohbetteki ilk inceleme bulgularıdır ve aşağıda "Bulgular" bölümünde aynen yazılıdır.

## Bulgular (spec yerine)

- **H1:** `Enable-AutoGameMode.ps1`, oturum açılışında en yüksek yetkiyle (`-RunLevel Highest`) `DebloatPro.exe --watch` çalıştıran bir görev kurar. İzleyici `scripts\Game-Session.ps1` ve `ui\games.json`'u exe'nin yanından okur. Klasör yönetici olmayanlarca yazılabiliyorsa (İndirilenler, Masaüstü) herhangi bir işlem bu dosyaları değiştirip UAC'siz yönetici kodu çalıştırabilir. Düzeltme: klasör (ve `scripts`, `ui`, `catalog` alt klasörleri ile exe) yönetici olmayan bir hesap tarafından yazılabiliyorsa görev **kurulmaz**; kullanıcıya programı `C:\Program Files` altına taşıması söylenir. Önceden kurulmuş görev varsa Sistem kontrolü uyarır.
- **H2:** `Apply-Tweaks.ps1` Undo, bazı değerler geri yüklenemese bile yedek dosyasını siler (satır 220). Düzeltme: geri yüklenemeyen girdiler yedekte kalır; dosya yalnızca hepsi başarılıysa silinir.
- **H3:** `Set-WindowsUpdate.ps1 -Action Enable`, `wuauserv` ve `UsoSvc`'yi her zaman `Manual` yapar. Bu makinede varsayılan: `wuauserv` Start=3; `UsoSvc` Start=2, DelayedAutoStart=1. Düzeltme: Disable öncesi değerler işaret dosyasına JSON olarak yazılır, Enable bunları geri yükler; eski biçimdeki (`1` içeren) işaret dosyası için Windows varsayılanları kullanılır.
- **H4:** `ui/supported.json`'da 26H2 `minBuild` = 26000. Bu makine `26H2 build 26300` — doğru değer **26300**.
- **H5:** `app/MainWindow.xaml.cs:149` yorumu "listede olmayan sürüm (24H2 dahil) kapanır" diyor; kod build 26100 ve üzerini kapatmaz, uyarır.

## Global Constraints

- Uygulamanın çalıştırdığı kabuk `powershell.exe` (5.1); `pwsh`'a özgü sözdizimi kullanılmaz.
- Yeni bağımlılık yok. Pester 5 kurulmaz.
- Kullanıcıya görünen metinler Türkçe; `ui/translations-en.json` mevcut çeviri mekanizmasıyla çalışır — yeni Türkçe çıktı cümleleri için bu dosyaya İngilizce karşılık eklenir.
- Test kabuğu yönetici değildir: testler HKLM'ye yazamaz, `#Requires -RunAsAdministrator` taşıyan script'leri çalıştıramaz. Testler yalnızca `HKCU:\Software\DebloatProTest` altına yazar ve sonunda onu siler.
- Test komutu (bütün görevler): `powershell -NoProfile -ExecutionPolicy Bypass -Command "Invoke-Pester -Script tests -EnableExit"`

## Review Focus

1. **Exe yolu boşluk veya tek tırnak içeriyorsa** (`C:\Program Files\DebloatPro`): ACL kontrolü doğru klasörü okumalı. → Task 2'de boşluklu klasörle test.
2. **Alt klasörlerden biri yoksa** (ör. `catalog` silinmiş): kontrol hata fırlatmamalı, var olanlara bakmalı. → Task 2'de eksik alt klasörle test.
3. **Mevcut kullanıcının kendi SID'i yazma iznine sahipse** (kullanıcı profili altındaki klasörler sahiplik üzerinden): yazılabilir sayılmalı. → Task 2'de sahip = mevcut kullanıcı testi.
4. **Undo sırasında hiçbir girdi başarısız değilse** yedek dosyası eskisi gibi silinmeli (regresyon). → Task 3'te tümü başarılı testi.
5. **Eski biçimli işaret dosyası (`1`) ya da bozuk JSON:** Enable hata vermeden Windows varsayılanlarına dönmeli. → Task 4'te iki test.

---

### Task 1: Test düzeni, `.gitignore` ve CI test adımı

**Files:**
- Create: `tests/Common.Tests.ps1`
- Create: `.gitignore`
- Modify: `.github/workflows/build.yml`

**Interfaces:**
- Produces: `tests/Common.Tests.ps1` — en üstte `. "$PSScriptRoot\..\scripts\Common.ps1"`; sonraki görevler buraya `Describe` blokları ekler.

- [ ] **Step 1: Duman testi yaz** — `Describe 'Common.ps1'` içinde `It 'yüklenir ve Read-JsonHash tanımlı'`: `(Get-Command Read-JsonHash).CommandType | Should Be 'Function'`.
- [ ] **Step 2: Çalıştır.** Komut: Global Constraints'teki test komutu. Expected: `Passed: 1 Failed: 0`. (Bu görevde önce başarısız olacak bir davranış yok; amaç düzenin çalıştığını görmek.)
- [ ] **Step 3: `.gitignore`** — satırlar: `.claude/worktrees/`, `.superpowers/`, `data/`, `app/bin/`, `app/obj/`.
- [ ] **Step 4: CI** — `build.yml`'de `Publish` adımından önce `- name: Test` adımı: `shell: powershell`, `run: Invoke-Pester -Script tests -EnableExit`.
- [ ] **Step 5: Commit** — `git add .gitignore tests .github/workflows/build.yml` · `test: add Pester test harness and CI test step`

### Task 2: H1 — kullanıcı yazılabilir klasörde otomatik oyun modunu engelle

**Files:**
- Modify: `scripts/Common.ps1` (sona ekle)
- Modify: `scripts/Enable-AutoGameMode.ps1:9`
- Modify: `scripts/System-Check.ps1` (overlay bölümünden sonra yeni kontrol)
- Modify: `ui/translations-en.json`
- Test: `tests/Common.Tests.ps1`

**Interfaces:**
- Produces:
  - `Test-UserWritableAcl([System.Security.AccessControl.FileSystemSecurity]$Acl, [string[]]$UnprivilegedSids) -> [bool]` — `$true` ise: sahip SID'i listede, ya da listedeki bir SID için `Allow` türünde ve `WriteData`, `AppendData`, `Delete`, `ChangePermissions` veya `TakeOwnership` haklarından birini içeren bir kural var. `Deny` kuralları yok sayılır (muhafazakâr).
  - `Get-UnprivilegedSids() -> [string[]]` — `S-1-1-0` (Everyone), `S-1-5-11` (Authenticated Users), `S-1-5-32-545` (Users), `S-1-5-4` (Interactive) ve `[Security.Principal.WindowsIdentity]::GetCurrent().User.Value`.
  - `Test-UserWritableInstall([string]$BaseDir) -> [bool]` — `$BaseDir`, `$BaseDir\DebloatPro.exe`, `scripts`, `ui`, `catalog` yollarından **var olan** her biri için `Get-Acl` + `Test-UserWritableAcl`; biri `$true` ise `$true`.

- [ ] **Step 1: Başarısız testleri yaz** (`Describe 'Test-UserWritableAcl'`), bellekte `New-Object System.Security.AccessControl.DirectorySecurity` ile, diske dokunmadan:
  - `It 'Users yazabiliyorsa true'`: sahip `S-1-5-32-544`, kural `S-1-5-32-545` Allow `Modify` → `Should Be $true`
  - `It 'yalnızca Administrators ve SYSTEM yazabiliyorsa false'`: sahip `S-1-5-32-544`, kurallar `S-1-5-32-544` FullControl, `S-1-5-18` FullControl, `S-1-5-32-545` `ReadAndExecute` → `Should Be $false`
  - `It 'sahip mevcut kullanıcıysa true'`: sahip = `Get-UnprivilegedSids`'in son elemanı, kural yok → `Should Be $true`
  - `It 'Users için yalnızca Deny Write varsa false'`: sahip `S-1-5-32-544`, kural `S-1-5-32-545` Deny `Write` → `Should Be $false`
  - `Describe 'Test-UserWritableInstall'` → `It 'kullanıcının TEMP altındaki boşluklu klasörü yazılabilir'`: `Join-Path $env:TEMP "dp test $(Get-Random)"` oluştur, içinde yalnızca `scripts` (catalog ve ui yok) → `Should Be $true`; `AfterAll`/`finally` ile sil.
- [ ] **Step 2: Çalıştır.** Expected: yeni testler FAIL, "The term 'Test-UserWritableAcl' is not recognized".
- [ ] **Step 3: Üç fonksiyonu `Common.ps1`'e ekle.** Haklar: `[System.Security.AccessControl.FileSystemRights]` bayrakları `-band` ile; SID'ler `$rule.IdentityReference.Translate([Security.Principal.SecurityIdentifier]).Value` ile karşılaştırılır (`GetAccessRules($true, $true, [Security.Principal.SecurityIdentifier])` doğrudan SID verir — bunu kullan). Sahip: `$Acl.GetOwner([Security.Principal.SecurityIdentifier]).Value`.
- [ ] **Step 4: Çalıştır.** Expected: tümü PASS.
- [ ] **Step 5: Kapıyı bağla.** `Enable-AutoGameMode.ps1`: `. (Join-Path $PSScriptRoot 'Common.ps1')` ekle; Enable dalında exe yolu kontrolünden hemen sonra `if (Test-UserWritableInstall (Split-Path $ExePath)) { Write-Output "ENGELLENDİ: Program yönetici olmayan hesapların yazabildiği bir klasörde. Otomatik oyun modu bu klasörden yönetici olarak çalışacağı için güvenli değil. DebloatPro klasörünü C:\Program Files altına taşı ve tekrar dene."; return }`.
- [ ] **Step 6: Sistem kontrolü.** `System-Check.ps1`'e: `DebloatPro-Watch` görevi varsa (`Get-ScheduledTask -TaskName DebloatPro-Watch -ErrorAction SilentlyContinue`) ve görevin `Actions[0].Execute` yolunun klasörü `Test-UserWritableInstall` ile `$true` ise `Warn "Otomatik oyun modu yönetici olmayanların yazabildiği bir klasörden çalışıyor. Modu kapat, programı C:\Program Files altına taşı ve yeniden aç."`. (`Warn` yardımcısı script'te zaten var; Common.ps1 dot-source edilmiyorsa ekle.)
- [ ] **Step 7: Çeviri.** İki yeni cümlenin İngilizce karşılıklarını `ui/translations-en.json`'a ekle; dosya geçerli JSON kalmalı: `Get-Content ui\translations-en.json -Raw | ConvertFrom-Json | Out-Null` hatasız.
- [ ] **Step 8: Testleri tekrar çalıştır**, Expected: tümü PASS. **Commit** — `fix(security): refuse auto game mode from user-writable folders`

### Task 3: H2 — başarısız geri yüklemelerin yedeği korunur

**Files:**
- Modify: `scripts/Common.ps1` (Set-Value buraya taşınır; yeni fonksiyon)
- Modify: `scripts/Apply-Tweaks.ps1:43-53` (Set-Value tanımı silinir), `:204-221` (Undo)
- Test: `tests/Common.Tests.ps1`

**Interfaces:**
- Consumes: `Read-JsonHash` (mevcut).
- Produces:
  - `Set-Value($path, $name, $type, $value)` — `Apply-Tweaks.ps1`'deki mevcut gövde aynen taşınır (davranış değişmez).
  - `Restore-RegistryBackup([hashtable]$Backup) -> [pscustomobject]@{ Remaining = [hashtable]; Messages = [string[]] }` — `__applied` dışındaki her girdiyi geri yükler (mevcut Undo döngüsünün mantığı ve boş anahtar temizliği dahil); başarısız olanlar `Remaining`'de kalır; `Remaining` başarısız girdi yoksa boş hashtable'dır. Uyarı satırları `Messages`'ta, mevcut biçimde (`"  UYARI (geri alma): ..."`).

- [ ] **Step 1: Başarısız testleri yaz** (`Describe 'Restore-RegistryBackup'`, `BeforeEach` `HKCU:\Software\DebloatProTest\A` oluşturur, `AfterEach` `HKCU:\Software\DebloatProTest`'i siler):
  - `It 'tüm girdiler başarılıysa Remaining boş'`: `A\X` şu an `5`; yedek `@{ 'HKCU:\Software\DebloatProTest\A|X' = @{ path='HKCU:\Software\DebloatProTest\A'; name='X'; existed=$true; value=1; type='DWord'; top=$null } }` → sonuç `Remaining.Count | Should Be 0`; `(Get-ItemProperty HKCU:\Software\DebloatProTest\A).X | Should Be 1`
  - `It 'başarısız girdi Remaining içinde kalır'`: aynı yedeğe ikinci girdi `...|Y` = `@{ existed=$true; value='abc'; type='DWord'; ... }` (Set-Value `[int64]'abc'` dönüşümünde hata verir) → `Remaining.Keys | Should Be 'HKCU:\Software\DebloatProTest\A|Y'`; `Messages.Count | Should Be 1`
  - `It 'olmayan değer silinir'`: `existed=$false` girdisi → değer kalmamalı, `Remaining.Count | Should Be 0`
- [ ] **Step 2: Çalıştır.** Expected: FAIL, "Restore-RegistryBackup ... not recognized".
- [ ] **Step 3: Uygula.** `Set-Value`'yu taşı; `Restore-RegistryBackup`'ı mevcut Undo döngüsünden çıkar (try/catch içinde başarısız anahtarı `Remaining`'e ekle). `Remove-EmptyKeys` da Common.ps1'e taşınır (fonksiyonun içinde kullanılıyor).
- [ ] **Step 4: Çalıştır.** Expected: tümü PASS.
- [ ] **Step 5: Undo'yu bağla.** `Apply-Tweaks.ps1` Undo: `$r = Restore-RegistryBackup $backup; $r.Messages | Write-Output`; `if ($r.Remaining.Count -eq 0) { Remove-Item $BackupPath -Force } else { $r.Remaining['__applied'] = @(); $r.Remaining | ConvertTo-Json -Depth 6 | Set-Content -Path $BackupPath -Encoding UTF8; Write-Output "UYARI: $($r.Remaining.Count) değer geri alınamadı; yedekte tutuldu, Geri al'ı tekrar deneyebilirsin." }`. Komut geri alımları (`__applied`) mevcut haliyle `$applied` üzerinden çalışmaya devam eder.
- [ ] **Step 6: Çeviri** — yeni UYARI cümlesinin İngilizcesi `translations-en.json`'a (`{0}` deseniyle).
- [ ] **Step 7: Testler PASS; Commit** — `fix(undo): keep backup entries that failed to restore`

### Task 4: H3 — Windows Update açılırken servislerin önceki başlangıç türü geri gelir

**Files:**
- Modify: `scripts/Common.ps1`
- Modify: `scripts/Set-WindowsUpdate.ps1`
- Test: `tests/Common.Tests.ps1`

**Interfaces:**
- Produces: `Get-WuRestoreTarget([string]$FlagContent) -> [hashtable]` — anahtar servis adı (`wuauserv`, `UsoSvc`), değer `@{ Start = [int]; Delayed = [int] or $null }`. JSON çözülebiliyorsa ondan; çözülemiyorsa (eski `1`, boş, bozuk) Windows varsayılanı: `wuauserv` = `@{Start=3; Delayed=$null}`, `UsoSvc` = `@{Start=2; Delayed=1}`.

- [ ] **Step 1: Başarısız testleri yaz** (`Describe 'Get-WuRestoreTarget'`):
  - `It 'JSON içeriği aynen döner'`: `'{"wuauserv":{"Start":2,"Delayed":null},"UsoSvc":{"Start":3,"Delayed":null}}'` → `.wuauserv.Start | Should Be 2`; `.UsoSvc.Start | Should Be 3`
  - `It 'eski biçim 1 ise varsayılanlar'`: `'1'` → `.UsoSvc.Start | Should Be 2`; `.UsoSvc.Delayed | Should Be 1`; `.wuauserv.Start | Should Be 3`
  - `It 'bozuk JSON ise varsayılanlar'`: `'{bozuk'` → `.wuauserv.Start | Should Be 3`
- [ ] **Step 2: Çalıştır.** Expected: FAIL, "Get-WuRestoreTarget ... not recognized".
- [ ] **Step 3: Uygula** (`ConvertFrom-Json` try/catch; `'1'` geçerli JSON sayısıdır — hashtable değilse de varsayılana düş).
- [ ] **Step 4: Çalıştır.** Expected: PASS.
- [ ] **Step 5: Script'i bağla.** Disable: servisleri değiştirmeden **önce**, işaret dosyası yoksa, her servis için `HKLM:\SYSTEM\CurrentControlSet\Services\<ad>` altından `Start` ve `DelayedAutoStart`'ı okuyup `@{ wuauserv=@{Start=..;Delayed=..}; UsoSvc=@{...} } | ConvertTo-Json` ile işaret dosyasına yaz (dosya zaten varsa üzerine yazma — ilk orijinal korunur). Enable: `Get-WuRestoreTarget (Get-Content $flag -Raw)` (dosya yoksa `''`), her servis için registry `Start`'ı yaz, `Delayed` `$null` değilse `DelayedAutoStart`'ı yaz, değilse sil; ardından `Start-Service`. `Set-Service -StartupType Manual` satırı kalkar. `MainWindow.xaml.cs:822` işaret dosyasının **varlığını** kontrol ettiği için değişiklik gerektirmez.
- [ ] **Step 6: Testler PASS; Commit** — `fix(wu): restore original service start types when re-enabling updates`

### Task 5: H4 ve H5 — sürüm listesi ve yorum

**Files:**
- Modify: `ui/supported.json`
- Modify: `app/MainWindow.xaml.cs:149`
- Test: `tests/Config.Tests.ps1`

- [ ] **Step 1: Başarısız testi yaz** — `Describe 'supported.json'` → `It 'sürümler minBuild sırasına göre artar'`: dosyayı oku, `versions` dizisinde her `i>0` için `versions[i].minBuild -gt versions[i-1].minBuild` → hepsi `$true` (`Should Be $true`). Ayrıca `It '26H2 minBuild 26300'`.
- [ ] **Step 2: Çalıştır.** Expected: FAIL (26000 < 26200).
- [ ] **Step 3:** `26H2` → `"minBuild": 26300`.
- [ ] **Step 4:** Yorum: `// Sürüm listesi ui/supported.json içinde. Listede olmayan sürüm build 26100 ve üzeriyse uyarı verilir, altındaysa program kapanır.`
- [ ] **Step 5: Testler PASS; Commit** — `fix: correct 26H2 minimum build and version-check comment`

---

## Yürütme notları

- C# tarafında değişiklik yalnızca bir yorum (H5); bu makinede .NET SDK olmadığı için derleme doğrulaması CI'daki `build-exe` çalışmasıyla yapılır. Push kullanıcı onayı gerektirir; onaysız push yok.
- H1'in kapısı (`Enable-AutoGameMode.ps1`) ve Sistem kontrolü uyarısı yönetici yetkisi gerektirdiği için otomatik test edilemez; doğrulama, kullanıcının kendi makinesinde uygulamadan "Otomatik oyun modunu aç" ile yapılır (İndirilenler'den: ENGELLENDİ beklenir).
