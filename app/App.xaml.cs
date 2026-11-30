using System.Linq;
using System.Windows;
using LightW11.Services;

namespace LightW11
{
    public partial class App : Application
    {
        GameWatcher _watcher;
        System.Threading.Mutex _single;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            // Aynı anda iki pencere ya da iki izleyici çalışmasın (oyun oturumu iki kez başlardı)
            bool watch = e.Args.Contains("--watch");
            _single = new System.Threading.Mutex(true, watch ? @"Global\LightW11-Watch" : @"Global\LightW11-UI", out bool first);
            if (!first) { Shutdown(); return; }
            if (watch)
            {
                // Arka plan modu: pencere yok, yalnızca oyun izleme ve RAM kontrolü
                ShutdownMode = ShutdownMode.OnExplicitShutdown;
                _watcher = new GameWatcher(System.AppContext.BaseDirectory);
                _watcher.Start();
            }
            else
            {
                new MainWindow().Show();
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _watcher?.Dispose();
            base.OnExit(e);
        }
    }
}
