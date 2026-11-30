using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace LightW11
{
    public partial class MainWindow : Window
    {
        static readonly string Base = AppContext.BaseDirectory;
        static readonly string CatalogDir = Path.Combine(Base, "catalog");
        static readonly string ScriptsDir = Path.Combine(Base, "scripts");
        // Program taşınabilir: yedek ve günlükler exe'nin yanında durur, klasör silinince onlar da gider
        static readonly string DataDir = Path.Combine(Base, "data");

        readonly Dictionary<string, List<CheckBox>> _boxes = new Dictionary<string, List<CheckBox>>();
        readonly Dictionary<string, JsonObject> _catalogs = new Dictionary<string, JsonObject>();
        readonly Dictionary<string, string> _english = new Dictionary<string, string>(StringComparer.Ordinal);
        readonly Dictionary<string, string> _reverse = new Dictionary<string, string>(StringComparer.Ordinal);
        // Günlük çevirisi: {0} içeren anahtarlar desen olarak, diğerleri uzundan kısaya düz metin olarak uygulanır
        readonly List<(Regex rx, string en)> _outPatterns = new List<(Regex, string)>();
        readonly List<(Regex rx, string en)> _outPlain = new List<(Regex, string)>();
        // Günlük satırları Türkçe kaynağıyla saklanır; dil değişince yeniden çizilir
        // Çalışan işin çıktısı; iş bitince sonuç penceresinde gösterilir
        readonly List<string> _opLines = new List<string>();

        // Kullanıcının elle işaretleyip kaldırdığı kutular; sistem kontrolü bunlara dokunmaz.
        // Ön ayar, Varsayılanlar, Seçimi temizle ve profil yükleme listeyi sıfırlar.
        readonly HashSet<string> _userTouched = new HashSet<string>();
        bool _closing;

        readonly List<CheckBox> _appBoxes = new List<CheckBox>();
        CheckBox _edgeBox, _onedriveBox;
        RadioButton _wuOff, _wuOn, _wuUnchanged;
        bool _wuChanged, _busy, _closeApproved;

        public MainWindow()
        {
            InitializeComponent();
            try
            {
                var translations = JsonNode.Parse(File.ReadAllText(Path.Combine(Base, "ui", "translations-en.json")))!.AsObject();
                foreach (var item in translations)
                {
                    _english[item.Key] = item.Value!.GetValue<string>();
                    if (!_reverse.ContainsKey(_english[item.Key])) _reverse[_english[item.Key]] = item.Key;
                }
            }
            catch { }
            BuildOutputTranslator();
            LanguageCombo.SelectionChanged += LanguageCombo_SelectionChanged;
            BuildTabs();
            ApplyLanguage();
            AddHandler(System.Windows.Controls.Primitives.ToggleButton.CheckedEvent, new RoutedEventHandler((s, e) => UpdateSelectedCount()));
            AddHandler(System.Windows.Controls.Primitives.ToggleButton.UncheckedEvent, new RoutedEventHandler((s, e) => UpdateSelectedCount()));
            SourceInitialized += (s, e) => RoundCorners();
            StateChanged += (s, e) => UpdateMaximizedLayout();
            Closing += Window_Closing;
            Loaded += (s, e) => { CheckWindows(); CheckSmartAppControl(); RefreshAutoToggle(); UpdateSelectedCount(); };
        }

        void BuildOutputTranslator()
        {
            foreach (var pair in _english.OrderByDescending(x => x.Key.Length))
            {
                var key = pair.Key;
                if (key.Length == 0) continue;
                if (Regex.IsMatch(key, @"\{\d\}"))
                {
                    // "Güç planı: {0}." -> değişken kısım (.*?) olarak yakalanır, İngilizce kalıba aynen taşınır
                    var parts = Regex.Split(key, @"\{(\d)\}");
                    var sb = new StringBuilder();
                    for (int i = 0; i < parts.Length; i++)
                        sb.Append(i % 2 == 0 ? Regex.Escape(parts[i]) : "(?<g" + parts[i] + ">.*?)");
                    if (key.EndsWith("}")) sb.Append(@"(?=\r?$)");
                    _outPatterns.Add((new Regex(sb.ToString(), RegexOptions.Multiline | RegexOptions.CultureInvariant), pair.Value));
                }
                else if (char.IsWhiteSpace(key[0]) || char.IsWhiteSpace(key[^1]))
                    _outPlain.Add((new Regex(Regex.Escape(key), RegexOptions.CultureInvariant), pair.Value));
                else
                    _outPlain.Add((new Regex(@"(?<![\p{L}\p{N}_])" + Regex.Escape(key) + @"(?![\p{L}\p{N}_])", RegexOptions.CultureInvariant), pair.Value));
            }
        }

        bool IsEnglish => LanguageCombo.SelectedIndex == 1;

        string T(string text) => IsEnglish && _english.TryGetValue(text, out var translated) ? translated : text;

        void LanguageCombo_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyLanguage();

        MessageBoxResult ShowLocalized(string message, string title, MessageBoxButton buttons, MessageBoxImage image) =>
            MessageBox.Show(this, TranslateOutput(message), TranslateOutput(title), buttons, image);

        void ApplyLanguage()
        {
            LanguageCombo.ToolTip = T("Arayüz dili");
            // Mantıksal ağaç gezilir: görsel ağaç yalnızca açık sekmeyi içerdiği için
            // diğer sekmeler Türkçe kalıyordu
            LocalizeTree(this, IsEnglish);
            UpdateMaximizedLayout();
            UpdateSelectedCount();
        }

        void LocalizeTree(DependencyObject node, bool english)
        {
            if (ReferenceEquals(node, LanguageCombo)) return;
            if (node is TextBlock textBlock && textBlock.Inlines.Count <= 1)
                textBlock.Text = LocalizeValue(textBlock.Text, english);
            if (node is ContentControl content && content.Content is string contentText)
                content.Content = LocalizeValue(contentText, english);
            if (node is HeaderedContentControl headered && headered.Header is string headerText)
                headered.Header = LocalizeValue(headerText, english);
            if (node is FrameworkElement element && element.ToolTip is string tip)
                element.ToolTip = LocalizeValue(tip, english);
            foreach (var child in LogicalTreeHelper.GetChildren(node).OfType<DependencyObject>().ToList())
                LocalizeTree(child, english);
        }

        string LocalizeValue(string current, bool english)
        {
            // Metin İngilizce kaldıysa (dil değişimi sırasında oluşturulan öğeler) Türkçe kaynağını bul
            var source = _reverse.TryGetValue(current, out var turkish) ? turkish : current;
            if (!english) return source;
            if (_english.TryGetValue(source, out var translated)) return translated;
            var risk = Regex.Match(source, @"^(.*?)(\s+)\[(düşük|orta|yüksek)\]$");
            if (risk.Success) return T(risk.Groups[1].Value) + risk.Groups[2].Value + "[" + T(risk.Groups[3].Value) + "]";
            var bullet = Regex.Match(source, @"^(\s*•\s*)(.*)$");
            if (bullet.Success) return bullet.Groups[1].Value + T(bullet.Groups[2].Value);
            return source;
        }

        string TranslateOutput(string text)
        {
            if (!IsEnglish || string.IsNullOrEmpty(text)) return text;
            // Önce tam cümle kalıpları (değişkenli satırlar), sonra kalan parçalar
            foreach (var (rx, en) in _outPatterns)
                text = rx.Replace(text, m => Regex.Replace(en, @"\{(\d)\}", g => m.Groups["g" + g.Groups[1].Value].Value));
            foreach (var (rx, en) in _outPlain)
                text = rx.Replace(text, _ => en);
            return text;
        }

        // Sürüm listesi ui/supported.json içinde: listede olmayan sürüm (24H2 dahil) kapanır
        void CheckWindows()
        {
            var key = @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion";
            var build = Registry.GetValue(key, "CurrentBuild", "")?.ToString() ?? "0";
            var display = Registry.GetValue(key, "DisplayVersion", "")?.ToString() ?? "";
            var versions = JsonNode.Parse(File.ReadAllText(Path.Combine(Base, "ui", "supported.json")))!["versions"]!.AsArray();
            int.TryParse(build, out int buildNo);
            var match = versions.FirstOrDefault(v =>
                v!["display"]!.GetValue<string>() == display && buildNo >= v["minBuild"]!.GetValue<int>());

            if (match != null) return;
            if (buildNo >= 26100)
            {
                Log($"UYARI: Bu Windows sürümü ({display}, build {build}) henüz test edilmedi; dikkatli kullan.");
                return;
            }
            ShowLocalized(
                $"Bu sürüm desteklenmiyor: {display} (build {build}).\nWindows 11 24H2 veya üzeri gerekir.",
                "Desteklenmeyen sürüm", MessageBoxButton.OK, MessageBoxImage.Error);
            Close();
        }

        void BuildTabs()
        {
            var tabs = JsonNode.Parse(File.ReadAllText(Path.Combine(Base, "ui", "tabs.json")))!["tabs"]!.AsArray();
            foreach (var t in tabs)
            {
                var title = t!["title"]!.GetValue<string>();
                var special = t["special"]?.GetValue<string>();
                var panel = new StackPanel { Margin = new Thickness(4, 8, 8, 8) };
                // Başlık solda, "Bu sekmeyi uygula" sağda
                var head = new Grid { Margin = new Thickness(0, 0, 0, 6) };
                head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                head.Children.Add(new TextBlock { Text = title, Style = (Style)FindResource("Section"), Margin = new Thickness(0), VerticalAlignment = VerticalAlignment.Center });
                panel.Children.Add(head);

                if (special == "apps") BuildAppsTab(panel);
                else if (special == "update") BuildUpdateTab(panel);
                else
                {
                    var cats = t["categories"]!.AsArray().Select(c => c!.GetValue<string>()).ToList();
                    var tabBtn = new Button { Content = "Bu sekmeyi uygula", Tag = string.Join(",", cats), Style = (Style)FindResource("Accent"), Margin = new Thickness(10, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
                    tabBtn.Click += TabApply_Click;
                    Grid.SetColumn(tabBtn, 1);
                    head.Children.Add(tabBtn);
                    foreach (var cat in cats) BuildCategory(panel, cat, cats.Count > 1);
                }

                Tabs.Items.Add(new TabItem
                {
                    Header = title,
                    Content = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }
                });
            }
        }

        static TextBlock Text(string s) => new TextBlock
        {
            Text = s, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8), FontSize = 12, Foreground = Brush("#9A9A9A")
        };

        void BuildCategory(StackPanel panel, string category, bool showTitle = false)
        {
            var cat = JsonNode.Parse(File.ReadAllText(Path.Combine(CatalogDir, category + ".json")))!.AsObject();
            _catalogs[category] = cat;
            var list = new List<CheckBox>();
            _boxes[category] = list;

            if (showTitle)
                panel.Children.Add(new TextBlock { Text = cat["title"]?.GetValue<string>() ?? category, Style = (Style)FindResource("Section") });
            panel.Children.Add(Text(cat["description"]?.GetValue<string>() ?? ""));
            if (category == "drivers")
            {
                BuildWirelessDriverCard(panel);
                var showDrivers = new Button { Content = "Sürücü sürümlerini göster", Margin = new Thickness(0, 0, 0, 12), HorizontalAlignment = HorizontalAlignment.Left };
                showDrivers.Click += async (s, e) => await Exclusive(async () => Log(await RunPs("Show-Drivers.ps1")));
                panel.Children.Add(showDrivers);
            }

            // WinUtil gibi düz liste: iki sütun kutucuk, açıklama üzerine gelince ipucu olarak
            var grid = new System.Windows.Controls.Primitives.UniformGrid { Columns = 2, Margin = new Thickness(0, 0, 0, 8) };
            foreach (var tw in cat["tweaks"]!.AsArray().OrderBy(t => RiskRank(t!["risk"]?.GetValue<string>() ?? "low")))
            {
                var risk = tw!["risk"]?.GetValue<string>() ?? "low";
                var note = tw["note"]?.GetValue<string>() ?? "";
                var cb = new CheckBox
                {
                    Content = tw["title"]!.GetValue<string>() + (risk == "low" ? "" : "   [" + RiskTr(risk) + "]"),
                    IsChecked = IsDefault(tw),
                    Tag = tw["id"]!.GetValue<string>(),
                    ToolTip = note.Length > 0 ? note : null
                };
                if (risk != "low") cb.Foreground = Brush(risk == "high" ? "#E06C75" : "#E5C07B");
                if (!Recommendable((string)cb.Tag))
                {
                    cb.Content += "   [X3D işlemcide önerilmez]";
                    cb.Foreground = Brush("#E06C75");
                }
                cb.Click += (s, e) => _userTouched.Add((string)cb.Tag); // Click yalnızca kullanıcı tıklayınca gelir
                list.Add(cb);
                grid.Children.Add(cb);
            }
            panel.Children.Add(grid);
        }

        void BuildAppsTab(StackPanel panel)
        {
            var apps = JsonNode.Parse(File.ReadAllText(Path.Combine(CatalogDir, "apps.json")))!.AsObject();
            _catalogs["apps"] = apps;

            panel.Children.Add(Text("Aşağıdaki hazır uygulamalar kaldırılır. Hesap makinesi, Fotoğraflar, Ekran Alıntısı, Not Defteri, Store ve Xbox korunur."));

            _appBoxes.Clear();
            var grid = new System.Windows.Controls.Primitives.UniformGrid { Columns = 2 };
            foreach (var a in apps["appx"]!.AsArray())
            {
                var box = new CheckBox { Content = a!["title"]!.GetValue<string>(), IsChecked = a["default"]?.GetValue<bool>() ?? true, Tag = a["name"]!.GetValue<string>(), Margin = new Thickness(0, 4, 12, 4) };
                _appBoxes.Add(box);
                grid.Children.Add(box);
            }
            panel.Children.Add(new Border { Style = (Style)FindResource("Card"), Child = grid });

            _edgeBox = AppOption(panel, apps["edge"]!.AsObject());
            _onedriveBox = AppOption(panel, apps["onedrive"]!.AsObject());

            var store = new Button { Content = "Kaldırılan uygulamaları Store'da geri bul", HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 4, 0, 0) };
            store.Click += (s, e) => Process.Start(new ProcessStartInfo("ms-windows-store:") { UseShellExecute = true });
            panel.Children.Add(store);
        }

        CheckBox AppOption(StackPanel panel, JsonObject item)
        {
            var box = new CheckBox { Content = item["title"]!.GetValue<string>() + "   [orta]", IsChecked = false, FontWeight = FontWeights.SemiBold };
            var body = new StackPanel();
            body.Children.Add(box);
            body.Children.Add(new TextBlock { Text = item["note"]!.GetValue<string>(), Margin = new Thickness(28, 4, 0, 0), FontSize = 12, Foreground = Brush("#99A8BE") });
            panel.Children.Add(new Border { Style = (Style)FindResource("Card"), Child = body });
            return box;
        }

        void BuildUpdateTab(StackPanel panel)
        {
            panel.Children.Add(Text("Windows Update seçimini değiştirene kadar mevcut ayara dokunulmaz. Kapatmak güvenlik güncellemelerini ve oyun/sürücü düzeltmelerini geciktirebilir."));

            _wuUnchanged = new RadioButton { Content = "Değişiklik yapma (önerilen)", IsChecked = true, GroupName = "wu" };
            _wuOff = new RadioButton { Content = "Kapat (önerilmez, güvenlik güncellemelerini durdurur)", GroupName = "wu" };
            _wuOn = new RadioButton { Content = "Açık", GroupName = "wu" };
            _wuOff.Checked += (s, e) => _wuChanged = true;
            _wuOn.Checked += (s, e) => _wuChanged = true;
            _wuUnchanged.Checked += (s, e) => _wuChanged = false;
            _wuChanged = false;
            var radios = new StackPanel();
            radios.Children.Add(_wuUnchanged);
            radios.Children.Add(_wuOff);
            radios.Children.Add(_wuOn);
            panel.Children.Add(new Border { Style = (Style)FindResource("Card"), Child = radios });

            var reset = new Button { Content = "Windows Update'i sıfırla (bozulursa)", HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 4, 0, 12) };
            reset.Click += async (s, e) => await Exclusive(async () => Log(await RunPs("Reset-WindowsUpdate.ps1")));
            panel.Children.Add(reset);
            BuildCategory(panel, "updates");
        }

        // Seçili öğeler: kategori -> id listesi
        Dictionary<string, List<string>> SelectedIds()
        {
            var d = new Dictionary<string, List<string>>();
            foreach (var kv in _boxes)
            {
                var ids = kv.Value.Where(c => c.IsChecked == true).Select(c => (string)c.Tag).ToList();
                if (ids.Count > 0) d[kv.Key] = ids;
            }
            return d;
        }

        // Seçili öğelerle geçici bir kategori dosyası üretir; motor yalnızca bunları uygular
        string WriteFilteredCatalog(string category, List<string> ids)
        {
            var src = (JsonObject)_catalogs[category].DeepClone();
            var keep = new HashSet<string>(ids);
            var filtered = new JsonArray();
            foreach (var t in src["tweaks"]!.AsArray())
            {
                if (!keep.Contains(t!["id"]!.GetValue<string>())) continue;
                filtered.Add(t.DeepClone());
            }
            src["tweaks"] = filtered;

            var path = Path.Combine(Path.GetTempPath(), $"debloat-{category}-{Guid.NewGuid():N}.json");
            File.WriteAllText(path, src.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
            return path;
        }

        // Seçili öğeleri motorla çalıştırır, geçici katalog dosyasını iş bitince siler
        Task<string> RunCatalog(string category, List<string> ids, string action, params string[] extra) =>
            RunCatalogLines(category, ids, action, null, extra);

        async Task<string> RunCatalogLines(string category, List<string> ids, string action, Action<string> onLine, params string[] extra)
        {
            var path = WriteFilteredCatalog(category, ids);
            try
            {
                var args = new List<string> { "-Action", action, "-CatalogPath", path, "-IncludeOptional", "-OptIn", OptInTokens };
                args.AddRange(extra);
                return await RunPsLines("Apply-Tweaks.ps1", onLine, args.ToArray());
            }
            finally
            {
                try { File.Delete(path); } catch { }
            }
        }

        // Görünüm ayarı değiştiyse Gezgin yalnızca bir kez, iş sonunda yeniden başlatılır
        bool NeedsExplorer(IEnumerable<string> categories) =>
            categories.Where(c => c != "apps" && _catalogs.ContainsKey(c)).Any(c => _catalogs[c]["tweaks"]!.AsArray().Any(t =>
                t!["registry"]?.AsArray().Any(r => Regex.IsMatch(r!["path"]!.GetValue<string>(), @"Explorer|Themes|Classes\\CLSID|Control Panel\\Desktop")) ?? false));

        // Aynı anda tek iş çalışır; iki script aynı yedeğe yazamasın diye arayüz kilitlenir
        async Task Exclusive(Func<Task> work)
        {
            if (_busy) return;
            _busy = true;
            _opLines.Clear();
            Tabs.IsEnabled = ActionBar.IsEnabled = false;
            try { await work(); }
            catch (Exception ex) { Log("HATA: " + ex.Message); }
            finally
            {
                _busy = false;
                Tabs.IsEnabled = ActionBar.IsEnabled = true;
            }
            if (_opLines.Count > 0 && !_closing)
            {
                var title = _opLines[0].StartsWith("---") ? _opLines[0].Trim('-', ' ') : "LightW11";
                ShowResult(title, null, _opLines.ToList());
            }
        }

        List<string> AppFlags()
        {
            var f = new List<string>();
            if (_edgeBox.IsChecked == true) f.Add("-RemoveEdge");
            if (_onedriveBox.IsChecked == true) f.Add("-RemoveOneDrive");
            var names = _appBoxes.Where(c => c.IsChecked == true).Select(c => (string)c.Tag).ToList();
            if (names.Count == 0) f.Add("-SkipAppx");
            else { f.Add("-AppxList"); f.Add(string.Join(",", names)); }
            return f;
        }

        bool AppsSelected => _appBoxes.Any(c => c.IsChecked == true) || _edgeBox.IsChecked == true || _onedriveBox.IsChecked == true;

        void SetAppBoxes(bool value) { foreach (var c in _appBoxes) c.IsChecked = value; }

        void SetDefaultAppBoxes()
        {
            foreach (var box in _appBoxes)
            {
                var app = _catalogs["apps"]["appx"]!.AsArray()
                    .First(a => a!["name"]!.GetValue<string>() == (string)box.Tag);
                box.IsChecked = app!["default"]?.GetValue<bool>() ?? true;
            }
        }

        static string Quote(string s) => "'" + s.Replace("'", "''") + "'";

        // Scripti UTF-8 çıktısıyla çalıştırır, böylece Türkçe karakterler bozulmaz
        static Task<string> RunPs(string script, params string[] args) => RunPsLines(script, null, args);

        // onLine verilirse her çıktı satırı geldiği anda bildirilir (ilerleme çubuğu için)
        static async Task<string> RunPsLines(string script, Action<string> onLine, params string[] args)
        {
            var call = "& " + Quote(Path.Combine(ScriptsDir, script));
            foreach (var a in args)
                call += " " + ((a.StartsWith("-") && !a.Contains(' ')) ? a : Quote(a));

            var psi = new ProcessStartInfo("powershell.exe")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };
            psi.ArgumentList.Add("-NoProfile");
            psi.ArgumentList.Add("-ExecutionPolicy");
            psi.ArgumentList.Add("Bypass");
            psi.ArgumentList.Add("-Command");
            psi.ArgumentList.Add("[Console]::OutputEncoding=[System.Text.Encoding]::UTF8; $OutputEncoding=[System.Text.Encoding]::UTF8; " + call);

            using var p = Process.Start(psi)!;
            var e = p.StandardError.ReadToEndAsync();
            var o = new StringBuilder();
            string line;
            while ((line = await p.StandardOutput.ReadLineAsync()) != null)
            {
                o.AppendLine(line);
                onLine?.Invoke(line);
            }
            await p.WaitForExitAsync();
            var err = await e;
            return o + (string.IsNullOrWhiteSpace(err) ? "" : "\nHATA: " + err);
        }

        static string LogDir => Path.Combine(DataDir, "logs");

        // İş sırasında toplanıp iş bitince açılır pencerede gösterilir; iş dışında gelen tek mesaj hemen gösterilir.
        // Günlük dosyasına yalnızca ayar uygulama çıktısı yazılır (yoksa her kapanışta "artık var" sorusu çıkar).
        void Log(string s)
        {
            var raw = s.TrimEnd();
            if (raw.Length == 0) return;
            if (_busy) _opLines.Add(raw);
            else ShowResult("LightW11", null, new List<string> { raw });
        }

        // Her satırın rengi: tamam yeşil, değişecek/uyarı sarı, hata/kritik kırmızı, bilgi mavi, başlık kalın
        static (string color, bool bold) LineColor(string t)
        {
            if (Regex.IsMatch(t, @"^\[(TAMAM|OK|UYGULANMIŞ|APPLIED|MEVCUT|CURRENT)\]|^(Uygulandı|Applied|Kaldırıldı|Removed)\b")) return ("#72D6A0", false);
            if (Regex.IsMatch(t, @"^(HATA|ERROR|ENGELLENDİ|BLOCKED)\b|^\[(KRİTİK|CRITICAL|UYGULANMADI|NOT APPLIED)\]")) return ("#F28B82", false);
            if (Regex.IsMatch(t, @"^\[(UYARI|WARN|KISMEN|PARTIAL|DEĞİŞECEK|WILL CHANGE)|^(UYARI|WARNING|ATLANDI|SKIPPED)\b")) return ("#F2C078", false);
            if (Regex.IsMatch(t, @"^\[(BİLGİ|INFO)\]")) return ("#8CC4FF", false);
            if (t.StartsWith("---") || t.StartsWith("»") || Regex.IsMatch(t, @"^(Sonuç|Result|Özet|Summary|GENEL TOPLAM|OVERALL)\b")) return ("#F3F6FB", true);
            return ("#D5DADF", false);
        }

        // Sonuç penceresi: başlık, isteğe bağlı kalın özet ve renkli satırlar
        void ShowResult(string title, string summary, List<string> lines)
        {
            var list = new StackPanel { Margin = new Thickness(16, 12, 16, 8) };
            if (!string.IsNullOrEmpty(summary))
                list.Children.Add(new TextBlock { Text = TranslateOutput(summary), FontSize = 15, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 10), TextWrapping = TextWrapping.Wrap });
            foreach (var raw in lines)
                foreach (var line in TranslateOutput(raw).Replace("\r\n", "\n").Split('\n'))
                {
                    if (line.StartsWith("---")) continue; // başlık zaten pencere adında
                    var (color, bold) = LineColor(line.TrimStart());
                    list.Children.Add(new TextBlock
                    {
                        Text = line, Foreground = Brush(color), FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal,
                        Margin = new Thickness(0, bold ? 8 : 1, 0, 1), TextWrapping = TextWrapping.Wrap
                    });
                }
            var close = new Button { Content = T("Kapat"), Style = (Style)FindResource("Accent"), HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 6, 16, 14), Padding = new Thickness(26, 5, 26, 5) };
            var root = new DockPanel { Background = Brush("#1C2024") };
            DockPanel.SetDock(close, Dock.Bottom);
            root.Children.Add(close);
            root.Children.Add(new ScrollViewer { Content = list, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
            var w = new Window
            {
                Title = TranslateOutput(title), Owner = this, Width = 780, Height = 580, MinWidth = 420, MinHeight = 260,
                WindowStartupLocation = WindowStartupLocation.CenterOwner, Content = root, Icon = Icon, ShowInTaskbar = false
            };
            w.Resources.MergedDictionaries.Add(Resources);
            w.SourceInitialized += (s, e) =>
            {
                int dark = 1; // koyu başlık çubuğu
                DwmSetWindowAttribute(new System.Windows.Interop.WindowInteropHelper(w).Handle, 20, ref dark, sizeof(int));
            };
            close.Click += (s, e) => w.Close();
            w.ShowDialog();
        }

        void OpenLogs_Click(object sender, RoutedEventArgs e)
        {
            if (!Directory.Exists(LogDir)) { Log("Henüz günlük yok. Günlük, ayar uygulanınca oluşur."); return; }
            Process.Start(new ProcessStartInfo("explorer.exe", LogDir) { UseShellExecute = false });
        }

        // ---- Düğmeler ----

        void ClearSelection_Click(object sender, RoutedEventArgs e)
        {
            _userTouched.Clear();
            foreach (var list in _boxes.Values) foreach (var c in list) c.IsChecked = false;
            SetAppBoxes(false);
            _edgeBox.IsChecked = _onedriveBox.IsChecked = false;
            _wuUnchanged.IsChecked = true;
        }

        // Alttaki "Seçilenleri uygula" düğmesinin yanında kaç öğe seçili olduğu gösterilir
        void UpdateSelectedCount()
        {
            if (SelectedCountText == null || _edgeBox == null) return;
            int n = _boxes.Values.Sum(l => l.Count(c => c.IsChecked == true))
                  + _appBoxes.Count(c => c.IsChecked == true)
                  + (_edgeBox.IsChecked == true ? 1 : 0) + (_onedriveBox.IsChecked == true ? 1 : 0)
                  + (_wuChanged ? 1 : 0);
            SelectedCountText.Text = n + " " + T("seçili");
        }

        void Defaults_Click(object sender, RoutedEventArgs e)
        {
            _userTouched.Clear();
            foreach (var kv in _boxes)
                foreach (var c in kv.Value)
                {
                    var t = _catalogs[kv.Key]["tweaks"]!.AsArray()
                        .First(x => x!["id"]!.GetValue<string>() == (string)c.Tag);
                    c.IsChecked = IsDefault(t);
                }
            SetDefaultAppBoxes();
            // Edge ve OneDrive kaldırma deneysel ve geri alınamaz; varsayılan olarak seçilmez
            _edgeBox.IsChecked = _onedriveBox.IsChecked = false;
            _wuUnchanged.IsChecked = true;
        }

        async void Preview_Click(object sender, RoutedEventArgs e) => await Exclusive(async () =>
        {
            Log("--- Önizleme ---");
            LogSettingsPlan(await AppliedTitles());
            if (AppsSelected)
            {
                var args = new List<string> { "-Action", "Preview" };
                args.AddRange(AppFlags());
                Log(await RunPs("Remove-Apps.ps1", args.ToArray()));
            }
        });

        async void Apply_Click(object sender, RoutedEventArgs e) =>
            await Exclusive(() => RunApply(SelectedIds(), AppsSelected, _wuChanged));

        // Yalnızca bu sekmedeki seçili öğeleri uygular (sekme sekme test için)
        async void TabApply_Click(object sender, RoutedEventArgs e)
        {
            var cats = ((string)((Button)sender).Tag).Split(',');
            var sel = new Dictionary<string, List<string>>();
            foreach (var cat in cats)
            {
                var ids = _boxes[cat].Where(c => c.IsChecked == true).Select(c => (string)c.Tag).ToList();
                if (ids.Count > 0) sel[cat] = ids;
            }
            if (sel.Count == 0) { Log("Bu sekmede seçili öğe yok."); return; }
            await Exclusive(() => RunApply(sel, false, false));
        }

        void SetProgress(int done, int total, string text = null)
        {
            var pct = total == 0 ? 100 : Math.Min(100, (int)Math.Round(100.0 * done / total));
            RunProgress.Value = pct;
            ProgressText.Text = text ?? $"%{pct} · {done} / {total} {T("ayar işlendi")}";
        }

        // Ayrıntılı çıktı yalnızca günlük dosyasına yazılır, arayüz sade kalır
        void LogFileOnly(string s)
        {
            try
            {
                Directory.CreateDirectory(LogDir);
                foreach (var old in Directory.GetFiles(LogDir, "*.log").Where(f => File.GetLastWriteTime(f) < DateTime.Now.AddDays(-30)))
                    File.Delete(old);
                File.AppendAllText(Path.Combine(LogDir, $"app-{DateTime.Now:yyyyMMdd}.log"),
                    $"{DateTime.Now:HH:mm:ss} {TranslateOutput(s.TrimEnd())}{Environment.NewLine}", Encoding.UTF8);
            }
            catch { }
        }

        async Task RunApply(Dictionary<string, List<string>> sel, bool appsOn, bool wuPending)
        {
            if (sel.Count == 0 && !appsOn && !wuPending)
            {
                Log("Seçili bir şey yok.");
                return;
            }

            if (sel.ContainsKey("optin"))
            {
                var names = _catalogs["optin"]["tweaks"]!.AsArray()
                    .Where(t => sel["optin"].Contains(t!["id"]!.GetValue<string>()))
                    .Select(t => "• " + t!["title"]!.GetValue<string>());
                var warn = ShowLocalized(
                    "Riskli seçenekler seçildi:\n" + string.Join("\n", names) +
                    "\n\nBunlar güvenliği azaltabilir. Anti-cheat'li oyunlarda sorun çıkabilir. Devam edilsin mi?",
                    "Riskli seçenek onayı", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (warn != MessageBoxResult.Yes) return;
            }

            if (OnBattery() && sel.ContainsKey("gaming"))
            {
                var ok = ShowLocalized(
                    "Cihaz şu an pilde. Ultimate Performance ve işlemci üst sınırı %99 gibi ayarlar pil süresini kısaltabilir ve ısıyı artırabilir. Yine de devam edilsin mi?",
                    "Pil uyarısı", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (ok != MessageBoxResult.Yes) return;
            }

            var conflicts = SelectedConflicts();
            if (conflicts.Count > 0 && ShowLocalized(
                    "Birbiriyle çelişen ayarlar seçili:\n\n" + string.Join("\n\n", conflicts.Select(c => "• " + c)) +
                    "\n\nYine de devam edilsin mi? Hayır dersen seçimi düzeltebilirsin.",
                    "Çelişen seçim", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            var ans = ShowLocalized(
                "Seçtiğiniz ayarlar uygulanmadan önce bir geri yükleme noktası (yedek) oluşturulsun mu?",
                "Yedekleme", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
            if (ans == MessageBoxResult.Cancel) return;

            bool restore = ans == MessageBoxResult.Yes;
            bool restoreUsed = false;
            // Her seçili ayar bir adım; uygulama kaldırma ve Windows Update birer adım
            int total = sel.Values.Sum(v => v.Count) + (appsOn ? 1 : 0) + (wuPending ? 1 : 0);
            int done = 0;
            var failed = new List<(string name, string reason)>();
            SetProgress(0, total);
            LogFileOnly("--- Uygulama başladı ---");

            foreach (var kv in sel)
            {
                var titles = kv.Value.ToDictionary(id => id, id => TweakTitle(kv.Key, id));
                var seen = new HashSet<string>();
                void OnLine(string line)
                {
                    // Motorun öğe sonucu: "Uygulandı [id]: ...", "HATA [id]: neden", "ATLANDI [id]: neden"
                    var m = Regex.Match(line.Trim(), @"^(Uygulandı|HATA|ATLANDI) \[([^\]]+)\]:\s*(.*)$");
                    var id = m.Groups[2].Value;
                    if (!m.Success || !titles.ContainsKey(id) || !seen.Add(id)) return;
                    if (m.Groups[1].Value != "Uygulandı") failed.Add((titles[id], m.Groups[3].Value));
                    SetProgress(++done, total);
                }
                var output = restore && !restoreUsed
                    ? await RunCatalogLines(kv.Key, kv.Value, "Apply", OnLine, "-RestorePoint")
                    : await RunCatalogLines(kv.Key, kv.Value, "Apply", OnLine);
                restoreUsed |= restore;
                LogFileOnly(output);
                // Sonuç satırı gelmeyen öğeler (sürüm engeli, script hatası) uygulanmadı sayılır
                var why = output.Split('\n').Select(l => l.Trim()).FirstOrDefault(l => l.StartsWith("ENGELLENDİ") || l.StartsWith("HATA:")) ?? "Script sonuç döndürmedi.";
                foreach (var id in kv.Value.Where(id => !seen.Contains(id)))
                {
                    failed.Add((titles[id], why));
                    SetProgress(++done, total);
                }
            }

            if (appsOn)
            {
                var args = new List<string> { "-Action", "Run" };
                args.AddRange(AppFlags());
                if (restore && !restoreUsed) { args.Add("-RestorePoint"); restoreUsed = true; }
                var output = await RunPs("Remove-Apps.ps1", args.ToArray());
                LogFileOnly(output);
                AddStepErrors(failed, "Hazır uygulamaları kaldır", output);
                SetProgress(++done, total);
            }

            if (wuPending)
            {
                var output = await RunPs("Set-WindowsUpdate.ps1", "-Action", _wuOn.IsChecked == true ? "Enable" : "Disable");
                LogFileOnly(output);
                AddStepErrors(failed, "Windows Update ayarı", output);
                _wuChanged = false;
                SetProgress(++done, total);
            }

            if (NeedsExplorer(sel.Keys)) await RunPs("Restart-Explorer.ps1");
            int applied = total - failed.Count;
            SetProgress(total, total, $"{applied} / {total} {T("ayar uygulandı")}" + (failed.Count == 0 ? " · " + T("Yeniden başlatma önerilir.") : ""));
            LogFileOnly($"Bitti: {applied}/{total} ayar uygulandı.");

            if (failed.Count > 0)
            {
                var lines = new List<string> { $"Uygulanmayan {failed.Count} ayar:" };
                foreach (var (name, reason) in failed)
                {
                    lines.Add("[UYGULANMADI] " + name);
                    lines.Add("    Neden: " + reason);
                }
                lines.Add("");
                lines.Add("Diğer ayarlar uygulandı. Tam etkisi için yeniden başlatma önerilir.");
                ShowResult("Uygulama sonucu", $"{total} ayardan {applied} tanesi uygulandı.", lines);
            }
        }

        // Birlikte seçilince birbirini boşa çıkaran ayarlar
        static readonly (string a, string b, string why)[] Conflicts =
        {
            ("gm-cpu-cap-99", "gm-power-plan", "Sessiz mod işlemciyi %99'da sınırlayıp turboyu kapatır, Ultimate Performance ise en yüksek hızı ister; ikisi birbirini boşa çıkarır."),
            ("pf-hibernate-off", "pf-fast-startup-off", "Hazırda bekletme kapanınca Hızlı Başlat da kendiliğinden kapanır; ikisini birlikte seçmek gereksizdir."),
        };

        List<string> SelectedConflicts()
        {
            var on = new HashSet<string>(_boxes.Values.SelectMany(l => l).Where(c => c.IsChecked == true).Select(c => (string)c.Tag));
            return Conflicts.Where(c => on.Contains(c.a) && on.Contains(c.b))
                .Select(c => $"{TitleOf(c.a)} + {TitleOf(c.b)}: {c.why}").ToList();
        }

        string TitleOf(string id) => _catalogs.Where(kv => kv.Key != "apps").SelectMany(kv => kv.Value["tweaks"]!.AsArray())
            .First(t => t!["id"]!.GetValue<string>() == id)!["title"]!.GetValue<string>();

        string TweakTitle(string cat, string id) =>
            _catalogs[cat]["tweaks"]!.AsArray().First(t => t!["id"]!.GetValue<string>() == id)!["title"]!.GetValue<string>();

        // Tek adımlık işlerde (uygulama kaldırma, Windows Update) hata satırları adımın nedeni olur
        static void AddStepErrors(List<(string name, string reason)> failed, string name, string output)
        {
            var errs = output.Split('\n').Select(l => l.Trim()).Where(l => l.StartsWith("HATA") || l.StartsWith("ENGELLENDİ")).ToList();
            if (errs.Count > 0) failed.Add((name, string.Join(" ", errs)));
        }

        async void Undo_Click(object sender, RoutedEventArgs e) => await Exclusive(async () =>
        {
            var ans = ShowLocalized(
                "Ayar kategorileri son uygulamadan önceki değerlerine döndürülecek.\nUygulama kaldırma ve Windows Update bu kapsamda değildir. Onlar için geri yükleme noktasını kullan.",
                "Geri al", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
            if (ans != MessageBoxResult.OK) return;

            Log("--- Geri alma başladı ---");
            await UndoAll();
        });

        async Task UndoAll()
        {
            var cats = _catalogs.Keys.Where(k => k != "apps").ToList();
            foreach (var cat in cats)
            {
                var output = await RunPs("Apply-Tweaks.ps1", "-Action", "Undo", "-CatalogPath", Path.Combine(CatalogDir, cat + ".json"), "-IncludeOptional", "-OptIn", OptInTokens);
                LogFileOnly(output);
                Log(output);
            }
            if (NeedsExplorer(cats)) await RunPs("Restart-Explorer.ps1");
        }

        // Çalışan oyun oturumunu bitirir, otomatik oyun modu görevini ve izleyiciyi kaldırır
        async Task StopBackground()
        {
            Log(await RunPs("Game-Session.ps1", "-Action", "Stop"));
            Log(await RunPs("Enable-AutoGameMode.ps1", "-Action", "Disable"));
        }

        static bool HasLeftovers() =>
            (Directory.Exists(DataDir) && Directory.EnumerateFiles(DataDir, "*", SearchOption.AllDirectories).Any()) || AutoModeOn();

        // Kapanışta artık varsa sorar. Windows'un tuttuğu izler her kapanışta sessizce temizlenir.
        async void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (_closeApproved) return;
            if (_busy) { e.Cancel = true; Log("İşlem sürüyor, bitince tekrar kapat."); return; }

            if (HasLeftovers())
            {
                e.Cancel = true;
                // Varsayılan "Hayır": Enter'a basmak yedekleri silmesin, Geri al çalışmaya devam etsin
                var ans = MessageBox.Show(this,
                    TranslateOutput("Programın bıraktığı dosyalar var: ayar yedekleri, günlükler ve açıksa otomatik oyun modu görevi.\n\nEvet: hepsini sil. Uyguladığın ayarlar sistemde kalır ama programla geri alınamaz.\nHayır: sakla, sonra geri alabilirsin.\nİptal: programa dön."),
                    TranslateOutput("Artıklar silinsin mi?"), MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.No);
                if (ans == MessageBoxResult.Cancel) return;
                if (ans == MessageBoxResult.Yes)
                {
                    _closing = true; // kapanırken sonuç penceresi gösterilmez
                    await Exclusive(async () =>
                    {
                        await StopBackground();
                        Services.Uninstaller.RemoveData(Base);
                    });
                }
                _closeApproved = true;
                Dispatcher.BeginInvoke(new Action(Close));
            }
            Services.Uninstaller.CleanTraces(Environment.ProcessPath ?? "");
            if (e.Cancel == false || _closeApproved) Services.Uninstaller.ScheduleTraceCleanup();
        }

        // Ayarları isteğe göre geri alır, programı ve bütün izlerini siler
        async void Uninstall_Click(object sender, RoutedEventArgs e) => await Exclusive(async () =>
        {
            var ans = ShowLocalized(
                "LightW11 bu klasörden silinecek: program dosyaları, yedekler, günlükler, otomatik oyun modu görevi ve geçici dosyalar gider.\n\nEvet: önce uyguladığın ayarları geri al, sonra sil.\nHayır: ayarlar böyle kalsın, sadece programı sil. Bu ayarlar artık programla geri alınamaz.\nİptal: hiçbir şey yapma.\n\nKaldırılan uygulamalar ve geri yükleme noktaları bu işlemin dışındadır.",
                "Programı sil", MessageBoxButton.YesNoCancel, MessageBoxImage.Warning);
            if (ans == MessageBoxResult.Cancel) return;

            Log("--- Program siliniyor ---");
            await StopBackground();
            if (ans == MessageBoxResult.Yes)
            {
                await UndoAll();
                if (File.Exists(Path.Combine(DataDir, "wu-disabled.flag")))
                    Log(await RunPs("Set-WindowsUpdate.ps1", "-Action", "Enable"));
            }

            var exe = Environment.ProcessPath ?? "";
            Services.Uninstaller.RemoveData(Base);
            Services.Uninstaller.CleanTraces(exe);
            Services.Uninstaller.ScheduleSelfDelete(Base, exe);
            _closeApproved = true;
            Application.Current.Shutdown();
        });

        void SaveProfile_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog { Filter = T("LightW11 profil (*.json)|*.json"), FileName = T("profil.json") };
            if (dlg.ShowDialog(this) != true) return;
            var profile = new JsonObject
            {
                ["ids"] = new JsonArray(SelectedIds().Values.SelectMany(v => v).Select(v => (JsonNode)JsonValue.Create(v)).ToArray()),
                ["apps"] = new JsonArray(_appBoxes.Where(c => c.IsChecked == true).Select(c => (JsonNode)JsonValue.Create((string)c.Tag)).ToArray()),
                ["edge"] = _edgeBox.IsChecked == true,
                ["onedrive"] = _onedriveBox.IsChecked == true
            };
            File.WriteAllText(dlg.FileName, profile.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
            Log("Profil kaydedildi: " + dlg.FileName);
        }

        void LoadProfile_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { Filter = T("LightW11 profil (*.json)|*.json") };
            if (dlg.ShowDialog(this) != true) return;
            _userTouched.Clear();
            JsonObject profile;
            try { profile = JsonNode.Parse(File.ReadAllText(dlg.FileName))!.AsObject(); if (profile["ids"] is not JsonArray) throw new FormatException(); }
            catch { Log("Profil dosyası okunamadı: " + dlg.FileName); return; }
            var ids = new HashSet<string>(profile["ids"]!.AsArray().Select(n => n!.GetValue<string>()));
            foreach (var list in _boxes.Values)
                foreach (var c in list) c.IsChecked = ids.Contains((string)c.Tag);
            var chosen = profile["apps"] is JsonArray arr ? new HashSet<string>(arr.Select(n => n!.GetValue<string>())) : null;
            foreach (var c in _appBoxes) c.IsChecked = chosen == null || chosen.Contains((string)c.Tag);
            _edgeBox.IsChecked = profile["edge"]?.GetValue<bool>() ?? false;
            _onedriveBox.IsChecked = profile["onedrive"]?.GetValue<bool>() ?? false;
            Log("Profil yüklendi: " + dlg.FileName);
        }

        const string OptInTokens = "defender,xbox,webview2,mitigations";

        async void Shader_Click(object sender, RoutedEventArgs e)
        {
            // Temizlik sonrası oyunlar shader'ları yeniden derler ve ilk oturumlarda takılır
            var ans = ShowLocalized(
                "Shader önbelleğini yalnızca ekran kartı sürücüsünü güncelledikten sonra veya bozuk görüntü sorununda temizle. Temizledikten sonra oyunlar shader'ları yeniden derler ve ilk açılışlarda takılma olur.\n\nDevam edilsin mi?",
                "Shader önbelleği", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (ans != MessageBoxResult.Yes) return;
            Log(await RunPs("Clear-ShaderCache.ps1"));
        }

        async void SystemCheck_Click(object sender, RoutedEventArgs e) => await Exclusive(async () =>
        {
            Log("--- Sistem kontrolü ---");
            Log(await RunPs("System-Check.ps1"));
            // Önerilen ama bu sistemde henüz uygulanmamış öğeleri işaretle; hiçbir şey uygulanmaz.
            // Kullanıcının elle işaretleyip kaldırdığı kutular olduğu gibi kalır.
            var applied = await AppliedTitles();
            foreach (var cat in _boxes.Keys)
                foreach (var c in _boxes[cat])
                {
                    if (_userTouched.Contains((string)c.Tag)) continue;
                    var tw = Tweak(cat, c);
                    c.IsChecked = IsDefault(tw) && !applied[cat].Contains(tw["title"]!.GetValue<string>());
                }
            Log("--- Ayar durumu ---");
            if (_userTouched.Count > 0) Log($"[BİLGİ] Elle değiştirdiğin {_userTouched.Count} kutu korundu.");
            LogSettingsPlan(applied);
        });

        // Her kategoride bu sistemde zaten uygulanmış öğelerin başlıkları (Check çıktısından; hiçbir şey değiştirmez)
        async Task<Dictionary<string, HashSet<string>>> AppliedTitles()
        {
            var result = new Dictionary<string, HashSet<string>>();
            foreach (var cat in _boxes.Keys.ToList())
            {
                var report = await RunPs("Apply-Tweaks.ps1", "-Action", "Check", "-CatalogPath", Path.Combine(CatalogDir, cat + ".json"), "-IncludeOptional", "-OptIn", OptInTokens);
                result[cat] = new HashSet<string>(report.Split('\n')
                    .Where(l => l.StartsWith("[UYGULANMIŞ]", StringComparison.Ordinal))
                    .Select(l => l.Substring("[UYGULANMIŞ]".Length).Trim()));
            }
            return result;
        }

        JsonNode Tweak(string cat, CheckBox c) =>
            _catalogs[cat]["tweaks"]!.AsArray().First(x => x!["id"]!.GetValue<string>() == (string)c.Tag)!;

        // Okunur liste: yeşil zaten uygulanmış, sarı Uygula'ya basınca değişecek, kırmızı yüksek riskli (kritik)
        void LogSettingsPlan(Dictionary<string, HashSet<string>> applied)
        {
            int change = 0, current = 0, critical = 0;
            foreach (var cat in _boxes.Keys)
            {
                var lines = new List<string>();
                foreach (var c in _boxes[cat])
                {
                    var tw = Tweak(cat, c);
                    var title = tw["title"]!.GetValue<string>();
                    var high = tw["risk"]?.GetValue<string>() == "high";
                    var isApplied = applied[cat].Contains(title);
                    var selected = c.IsChecked == true;
                    if (!isApplied && !selected) continue;
                    if (high) { critical++; lines.Add("  [KRİTİK] " + title + (isApplied ? " (uygulanmış, yüksek riskli)" : " (değişecek, yüksek riskli)")); }
                    else if (isApplied) { current++; lines.Add("  [MEVCUT] " + title); }
                    else { change++; lines.Add("  [DEĞİŞECEK] " + title + (tw["risk"]?.GetValue<string>() == "medium" ? " (orta riskli)" : "")); }
                }
                if (lines.Count == 0) continue;
                Log("» " + (_catalogs[cat]["title"]?.GetValue<string>() ?? cat));
                // Önce değişecekler, sonra kritikler, en son mevcutlar
                foreach (var l in lines.OrderBy(l => l.Contains("[DEĞİŞECEK]") ? 0 : l.Contains("[KRİTİK]") ? 1 : 2)) Log(l);
            }
            foreach (var c in SelectedConflicts()) Log("[UYARI] Çelişen seçim: " + c);
            Log($"Özet: {change} ayar değişecek, {current} ayar zaten uygulanmış, {critical} kritik ayar.");
            Log("Hiçbir şey değiştirilmedi. Değiştirmek için 'Seçilenleri uygula'ya bas.");
        }

        void Bufferbloat_Click(object sender, RoutedEventArgs e) =>
            Process.Start(new ProcessStartInfo("https://www.waveform.com/tools/bufferbloat") { UseShellExecute = true });
        async void Report_Click(object sender, RoutedEventArgs e) => Log(await RunPs("System-Report.ps1"));

        void History_Click(object sender, RoutedEventArgs e)
        {
            // Tüm satırlar tek pencerede gösterilir (her satır için ayrı pencere açılmasın)
            var dir = DataDir;
            var lines = new List<string>();
            if (!Directory.Exists(dir)) lines.Add("Henüz bir uygulama yapılmadı.");
            else
            {
                foreach (var f in Directory.GetFiles(dir, "*-backup.json"))
                    lines.Add($"Kategori yedeği: {Path.GetFileName(f)}  ({File.GetLastWriteTime(f)})");
                var reg = Path.Combine(dir, "reg-backup");
                if (Directory.Exists(reg))
                    foreach (var d in Directory.GetDirectories(reg))
                        lines.Add($"Kayıt defteri yedeği: {Path.GetFileName(d)}");
                if (lines.Count == 0) lines.Add("Henüz bir uygulama yapılmadı.");
            }
            ShowResult("Geçmiş", null, lines);
        }

        void EditGames_Click(object sender, RoutedEventArgs e) =>
            Process.Start(new ProcessStartInfo("notepad.exe", Path.Combine(Base, "ui", "games.json")) { UseShellExecute = false });

        async void DeleteCaptures_Click(object sender, RoutedEventArgs e)
        {
            var info = await RunPs("Clear-GameCaptures.ps1", "-Action", "Preview");
            var ans = ShowLocalized(
                info + "\n\nBu kayıtlar kalıcı olarak silinecek. Emin misin?",
                "Oyun kayıtlarını sil", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (ans != MessageBoxResult.Yes) { Log("Silme iptal edildi."); return; }
            Log(await RunPs("Clear-GameCaptures.ps1", "-Action", "Run"));
        }

        // Windows Update'in genel Wi-Fi/Bluetooth sürücüleri DPC gecikmesi ve takılma yapabilir; anakart sürücüsü önerilir
        void BuildWirelessDriverCard(StackPanel panel)
        {
            var (maker, model) = ReadBaseBoard();
            var body = new StackPanel();
            body.Children.Add(new TextBlock { Text = "Takılmayı azalt: Wi-Fi ve Bluetooth sürücülerini anakartının sitesinden kur", FontWeight = FontWeights.SemiBold });
            body.Children.Add(new TextBlock
            {
                Text = "Windows Update'in kurduğu genel Wi-Fi ve Bluetooth sürücüleri oyunda DPC gecikmesine ve anlık takılmalara yol açabilir. Anakartının (laptopsa üreticinin) destek sayfasındaki Wi-Fi, Bluetooth, LAN ve chipset sürücülerini indirip kur.",
                FontSize = 12, Foreground = Brush("#9A9A9A"), Margin = new Thickness(0, 4, 0, 8)
            });
            if (maker.Length > 0)
                body.Children.Add(new TextBlock { Text = "Algılanan anakart: " + maker + " " + model, FontSize = 12, Margin = new Thickness(0, 0, 0, 8) });
            var open = new Button { Content = "Anakart destek sayfasını aç", Style = (Style)FindResource("Accent"), HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 8) };
            open.Click += (s, e) => Process.Start(new ProcessStartInfo(SupportUrl(maker, model)) { UseShellExecute = true });
            body.Children.Add(open);
            body.Children.Add(new TextBlock { Text = "Bu ipucu için JayzTwoCents'e teşekkürler.", FontSize = 11, FontStyle = FontStyles.Italic, Foreground = Brush("#7F93AD") });
            panel.Children.Add(new Border { Style = (Style)FindResource("Card"), Child = body });
        }

        static (string maker, string model) ReadBaseBoard()
        {
            try
            {
                using var searcher = new System.Management.ManagementObjectSearcher("SELECT Manufacturer, Product FROM Win32_BaseBoard");
                foreach (System.Management.ManagementObject b in searcher.Get())
                    return ((b["Manufacturer"]?.ToString() ?? "").Trim(), (b["Product"]?.ToString() ?? "").Trim());
            }
            catch { }
            return ("", "");
        }

        static string SupportUrl(string maker, string model)
        {
            var m = maker.ToLowerInvariant();
            if (m.Contains("asus")) return "https://www.asus.com/support/";
            if (m.Contains("micro-star") || m.Contains("msi")) return "https://www.msi.com/support";
            if (m.Contains("gigabyte")) return "https://www.gigabyte.com/Support";
            if (m.Contains("asrock")) return "https://www.asrock.com/support/index.asp";
            var q = (maker + " " + model + " drivers support").Trim();
            return "https://www.bing.com/search?q=" + Uri.EscapeDataString(q);
        }

        // Smart App Control açıkken derlenmiş (imzasız) exe engellenebilir
        void CheckSmartAppControl()
        {
            var state = Registry.GetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\CI\Policy", "VerifiedAndReputablePolicyState", null);
            if (state is int v && v == 1)
                Log("UYARI: Smart App Control açık. İmzasız uygulamalar engellenebilir. Sorun olursa Windows Güvenlik > Uygulama ve tarayıcı denetimi'nden kapat. Bu kapatma geri alınamaz.");
        }

        // Pildeyken Ultimate Performance ve %99 gibi ayarlar pil süresini düşürür
        static bool OnBattery()
        {
            try
            {
                using var searcher = new System.Management.ManagementObjectSearcher("SELECT BatteryStatus FROM Win32_Battery");
                foreach (System.Management.ManagementObject b in searcher.Get())
                    if (Convert.ToInt32(b["BatteryStatus"]) == 1) return true;
            }
            catch { }
            return false;
        }

        static readonly Lazy<bool> HasBattery = new Lazy<bool>(() =>
        {
            try
            {
                using var searcher = new System.Management.ManagementObjectSearcher("SELECT BatteryStatus FROM Win32_Battery");
                return searcher.Get().Count > 0;
            }
            catch { return false; }
        });

        // Önerilen = bu cihazın önerilen ön ayarında olan öğe (pilli cihaz: el konsolu, değilse masaüstü).
        // Açılıştaki işaretler, "Varsayılanlar" ve sistem kontrolü aynı listeyi kullanır.
        static readonly Lazy<HashSet<string>> DeviceRecommended = new Lazy<HashSet<string>>(() =>
        {
            var id = HasBattery.Value ? "rog-ally-x" : "gaming-desktop";
            var presets = JsonNode.Parse(File.ReadAllText(Path.Combine(Base, "ui", "presets.json")))!["presets"]!.AsArray();
            return new HashSet<string>(presets.First(p => p!["id"]!.GetValue<string>() == id)!["ids"]!.AsArray().Select(n => n!.GetValue<string>()));
        });

        static bool IsDefault(JsonNode tweak) =>
            DeviceRecommended.Value.Contains(tweak["id"]!.GetValue<string>()) && Recommendable(tweak["id"]!.GetValue<string>());

        // X3D işlemcide (ör. 7800X3D, 9950X3D) Ultimate Performance önerilmez: AMD sürücüsü oyunları
        // önbellekli çekirdeklere Dengeli planla yönlendirir. Kullanıcı yine de elle seçebilir.
        static readonly Lazy<bool> IsX3D = new Lazy<bool>(() =>
        {
            try
            {
                using var searcher = new System.Management.ManagementObjectSearcher("SELECT Name FROM Win32_Processor");
                foreach (System.Management.ManagementObject cpu in searcher.Get())
                    if (Regex.IsMatch(cpu["Name"]?.ToString() ?? "", @"\d{4}X3D", RegexOptions.IgnoreCase)) return true;
            }
            catch { }
            return false;
        });

        static bool Recommendable(string id) => !(id == "gm-power-plan" && IsX3D.Value);

        static int RiskRank(string risk) => risk switch { "high" => 2, "medium" => 1, _ => 0 };

        static SolidColorBrush Brush(string hex) => (SolidColorBrush)new BrushConverter().ConvertFromString(hex);

        static string RiskTr(string risk) => risk switch { "high" => "yüksek", "medium" => "orta", _ => "düşük" };

        // Önerilen profil: yalnızca listedeki öğeleri seçer
        void ApplyPreset(string presetId)
        {
            _userTouched.Clear();
            var presets = JsonNode.Parse(File.ReadAllText(Path.Combine(Base, "ui", "presets.json")))!["presets"]!.AsArray();
            var preset = presets.First(p => p!["id"]!.GetValue<string>() == presetId)!.AsObject();
            var ids = new HashSet<string>(preset["ids"]!.AsArray().Select(n => n!.GetValue<string>()));
            foreach (var list in _boxes.Values)
                foreach (var c in list) c.IsChecked = ids.Contains((string)c.Tag) && Recommendable((string)c.Tag);
            if (preset["appx"]?.GetValue<bool>() ?? true) SetDefaultAppBoxes();
            else SetAppBoxes(false);
            _edgeBox.IsChecked = preset["edge"]?.GetValue<bool>() ?? false;
            _onedriveBox.IsChecked = preset["onedrive"]?.GetValue<bool>() ?? false;
            _wuUnchanged.IsChecked = true;
            Log("Önerilen profil seçildi: " + preset["title"]!.GetValue<string>() + " (uygulamak için Uygula'ya bas)");
        }

        // Ön ayar yalnızca kutuları işaretler; ardından neyin değişeceği renkli listelenir
        async Task SelectPreset(string presetId) => await Exclusive(async () =>
        {
            ApplyPreset(presetId);
            Log("--- Ayar durumu ---");
            LogSettingsPlan(await AppliedTitles());
        });

        async void PresetAlly_Click(object sender, RoutedEventArgs e) => await SelectPreset("rog-ally-x");
        async void PresetGaming_Click(object sender, RoutedEventArgs e) => await SelectPreset("gaming-desktop");
        // Pilli cihazda pili tüketen oyun ayarları (güç planı, USB/PCIe, Power Throttling) seçilmez
        async void PresetGame_Click(object sender, RoutedEventArgs e) => await SelectPreset(HasBattery.Value ? "game-handheld" : "game-desktop");

        // ---- Çerçevesiz pencere: kendi başlık çubuğu ----

        void MinWin_Click(object sender, RoutedEventArgs e) => SystemCommands.MinimizeWindow(this);
        void MaxWin_Click(object sender, RoutedEventArgs e)
        {
            if (WindowState == WindowState.Maximized) SystemCommands.RestoreWindow(this);
            else SystemCommands.MaximizeWindow(this);
        }
        void CloseWin_Click(object sender, RoutedEventArgs e) => SystemCommands.CloseWindow(this);

        // Tam ekranda pencere kenarları ekran dışına taşar; kenar kalınlığı kadar içeri alınır
        void UpdateMaximizedLayout()
        {
            if (RootBorder == null) return;
            bool max = WindowState == WindowState.Maximized;
            RootBorder.Margin = max ? SystemParameters.WindowResizeBorderThickness : new Thickness(0);
            MaxGlyph.Text = max ? "\uE923" : "\uE922";
            MaxBtn.ToolTip = T(max ? "Önceki boyut" : "Büyüt");
        }

        [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        // Windows 11: yuvarlak köşe ve ince kenar rengi (DWM). Eski sürümlerde sessizce yok sayılır
        void RoundCorners()
        {
            try
            {
                var hwnd = new System.Windows.Interop.WindowInteropHelper(this).Handle;
                int round = 2; // DWMWCP_ROUND
                DwmSetWindowAttribute(hwnd, 33, ref round, sizeof(int));
                int border = 0x00423B33; // COLORREF (BGR): #333B42
                DwmSetWindowAttribute(hwnd, 34, ref border, sizeof(int));
            }
            catch { }
        }

        static bool AutoModeOn()
        {
            using var p = Process.Start(new ProcessStartInfo("schtasks", "/Query /TN LightW11-Watch")
            { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true });
            p.WaitForExit();
            return p.ExitCode == 0;
        }

        void RefreshAutoToggle()
        {
            AutoToggleBtn.Content = T(AutoModeOn() ? "Otomatik oyun modunu kapat" : "Otomatik oyun modunu aç");
        }

        async void AutoToggle_Click(object sender, RoutedEventArgs e)
        {
            if (AutoModeOn())
                Log(await RunPs("Enable-AutoGameMode.ps1", "-Action", "Disable"));
            else
                Log(await RunPs("Enable-AutoGameMode.ps1", "-Action", "Enable", "-ExePath", Environment.ProcessPath ?? ""));
            RefreshAutoToggle();
        }
    }
}
