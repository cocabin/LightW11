using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace LightW11.Services
{
    // Oyun başlayınca/bitince oyun oturumunu yönetir, boş RAM eşiğin altına inince bekleme listesini boşaltır.
    // Shader önbelleği otomatik temizlenmez: temizlik oyunların shader'ları yeniden derlemesine ve takılmaya yol açar.
    public class GameWatcher : IDisposable
    {
        readonly string _base;
        readonly HashSet<string> _games;
        readonly long _thresholdMb;
        readonly bool _purgeOnStart;
        readonly int _pollSeconds;
        readonly object _lock = new object();
        int _activeGames;
        DateTime _lastPurge = DateTime.MinValue;
        ManagementEventWatcher _startWatch, _stopWatch;
        Timer _poll;
        // Script'ler sırayla, kilit dışında çalışır; WMI olayları beklemeden işlenir
        Task _queue = Task.CompletedTask;

        public GameWatcher(string baseDir)
        {
            _base = baseDir;
            var cfg = JsonNode.Parse(File.ReadAllText(Path.Combine(baseDir, "ui", "games.json")))!.AsObject();
            _games = new HashSet<string>(cfg["games"]!.AsArray().Select(n => n!.GetValue<string>()), StringComparer.OrdinalIgnoreCase);
            _thresholdMb = cfg["freeMbThreshold"]?.GetValue<long>() ?? 512;
            _purgeOnStart = cfg["purgeOnGameStart"]?.GetValue<bool>() ?? false;
            _pollSeconds = cfg["pollSeconds"]?.GetValue<int>() ?? 30;
        }

        public void Start()
        {
            _startWatch = new ManagementEventWatcher(new WqlEventQuery("SELECT * FROM Win32_ProcessStartTrace"));
            _startWatch.EventArrived += (s, e) => OnProcess(e, started: true);
            _startWatch.Start();

            _stopWatch = new ManagementEventWatcher(new WqlEventQuery("SELECT * FROM Win32_ProcessStopTrace"));
            _stopWatch.EventArrived += (s, e) => OnProcess(e, started: false);
            _stopWatch.Start();

            _poll = new Timer(_ => CheckMemory(), null, TimeSpan.FromSeconds(_pollSeconds), TimeSpan.FromSeconds(_pollSeconds));
            Log("Otomatik oyun modu başladı.");
        }

        void OnProcess(EventArrivedEventArgs e, bool started)
        {
            var name = e.NewEvent.Properties["ProcessName"]?.Value?.ToString() ?? "";
            if (!_games.Contains(name)) return;

            lock (_lock)
            {
                if (started)
                {
                    _activeGames++;
                    if (_activeGames == 1)
                    {
                        Enqueue(() => RunScript("Game-Session.ps1", "-Action Start"));
                        if (_purgeOnStart) Enqueue(() => PurgeNow("oyun başlangıcı"));
                    }
                    Log($"Oyun başladı: {name}");
                }
                else
                {
                    _activeGames = Math.Max(0, _activeGames - 1);
                    if (_activeGames == 0) Enqueue(() => RunScript("Game-Session.ps1", "-Action Stop"));
                    Log($"Oyun kapandı: {name}");
                }
            }
        }

        void Enqueue(Action work)
        {
            lock (_lock)
            {
                _queue = _queue.ContinueWith(_ =>
                {
                    try { work(); }
                    catch (Exception ex) { Log("Arka plan işi hatası: " + ex.Message); }
                }, TaskScheduler.Default);
            }
        }

        void CheckMemory()
        {
            try
            {
                if (MemoryPurger.FreeMb() < _thresholdMb) PurgeNow("RAM eşiği altında");
            }
            catch (Exception ex) { Log("Bellek kontrolü hatası: " + ex.Message); }
        }

        void PurgeNow(string reason)
        {
            // Sürekli boşaltma sistemi yavaşlatır; en fazla 5 dakikada bir çalışır
            lock (_lock)
            {
                if (DateTime.Now - _lastPurge < TimeSpan.FromMinutes(5)) return;
                _lastPurge = DateTime.Now;
            }
            bool ok = MemoryPurger.PurgeStandbyList();
            Log($"Bekleme listesi boşaltıldı ({reason}): {(ok ? "başarılı" : "başarısız")}");
        }

        // Script'i gizli PowerShell ile çalıştırır. args: "-Action Start" gibi ek parametreler.
        void RunScript(string file, string args)
        {
            var script = Path.Combine(_base, "scripts", file);
            var psi = new ProcessStartInfo("powershell.exe",
                $"-NoProfile -ExecutionPolicy Bypass -File \"{script}\" {args}")
            { UseShellExecute = false, CreateNoWindow = true };
            using var p = Process.Start(psi);
            p?.WaitForExit(120000);
        }

        void Log(string msg)
        {
            try
            {
                var dir = Path.Combine(_base, "data", "logs");
                Directory.CreateDirectory(dir);
                File.AppendAllText(Path.Combine(dir, $"watch-{DateTime.Now:yyyyMMdd}.log"),
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {msg}{Environment.NewLine}");
            }
            catch { /* günlük yazılamasa da izleme devam eder */ }
        }

        public void Dispose()
        {
            _poll?.Dispose();
            _startWatch?.Stop(); _startWatch?.Dispose();
            _stopWatch?.Stop(); _stopWatch?.Dispose();
        }
    }
}
