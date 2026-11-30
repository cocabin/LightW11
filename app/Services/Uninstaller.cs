using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Win32;

namespace LightW11.Services
{
    // Program taşınabilirdir: verileri exe'nin yanındaki data klasöründe durur, klasör silinince onlar da gider.
    // Burası Windows'un programla ilgili tuttuğu izleri ve eski sürümlerin artıklarını temizler.
    public static class Uninstaller
    {
        public static void RemoveData(string baseDir)
        {
            var programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            var windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            var temp = Path.GetTempPath();

            DeleteDir(Path.Combine(baseDir, "data"));
            DeleteDir(Path.Combine(programData, "LightW11")); // eski sürümlerden kalan
            DeleteFile(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "LightW11-rapor.txt"));
            DeleteDir(Path.Combine(temp, ".net", "LightW11"));
            DeleteFiles(temp, "debloat-*.json");
            // Windows Update sıfırlamasının bıraktığı eski klasörler
            DeleteDirs(windows, "SoftwareDistribution.bak.*");
            DeleteDirs(Path.Combine(windows, "System32"), "catroot2.bak.*");
        }

        // Windows'un programı hatırladığı kayıtlar. Her kapanışta sorulmadan temizlenir: kullanıcıya bir değeri yoktur.
        public static void CleanTraces(string exePath)
        {
            const string explorer = @"Software\Microsoft\Windows\CurrentVersion\Explorer\";
            foreach (var path in new[]
            {
                @"Software\Classes\Local Settings\Software\Microsoft\Windows\Shell\MuiCache",
                @"Software\Microsoft\Windows NT\CurrentVersion\AppCompatFlags\Compatibility Assistant\Store",
                explorer + @"FeatureUsage\AppSwitched",
                explorer + @"FeatureUsage\ShowJumpView",
                explorer + @"FeatureUsage\AppBadgeUpdated",
                explorer + @"FeatureUsage\AppLaunch"
            })
                DeleteMatchingValues(path, name => name.IndexOf(exePath, StringComparison.OrdinalIgnoreCase) >= 0);

            // UserAssist değer adları ROT13 ile saklanır
            try
            {
                using var assist = Registry.CurrentUser.OpenSubKey(explorer + "UserAssist");
                foreach (var sub in assist?.GetSubKeyNames() ?? Array.Empty<string>())
                    DeleteMatchingValues(explorer + @"UserAssist\" + sub + @"\Count",
                        name => Rot13(name).IndexOf("LightW11.exe", StringComparison.OrdinalIgnoreCase) >= 0);
            }
            catch { }
        }

        static void DeleteMatchingValues(string keyPath, Func<string, bool> match)
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(keyPath, true);
                if (key == null) return;
                foreach (var name in key.GetValueNames().Where(match).ToList())
                    key.DeleteValue(name, false);
            }
            catch { }
        }

        static string Rot13(string s) => new string(s.Select(c =>
            c >= 'a' && c <= 'z' ? (char)('a' + (c - 'a' + 13) % 26) :
            c >= 'A' && c <= 'Z' ? (char)('A' + (c - 'A' + 13) % 26) : c).ToArray());

        // Prefetch dosyası program çalışırken yazıldığı için kapandıktan sonra silinir
        public static void ScheduleTraceCleanup()
        {
            RunHidden($"Wait-Process -Id {Environment.ProcessId} -Timeout 30 -ErrorAction SilentlyContinue\n" +
                "Get-ChildItem -LiteralPath (Join-Path $env:SystemRoot 'Prefetch') -Filter 'LIGHTW11.EXE-*.pf' -File -ErrorAction SilentlyContinue | Remove-Item -Force -ErrorAction SilentlyContinue");
        }

        // Exe'yi ve yanındaki program dosyalarını, program kapandıktan sonra siler.
        // Yalnızca bu programa ait dosya türleri silinir: exe başka dosyaların olduğu bir klasördeyse onlara dokunulmaz.
        public static void ScheduleSelfDelete(string baseDir, string exePath)
        {
            var dir = baseDir.TrimEnd('\\');
            var script = new StringBuilder();
            script.AppendLine("$ErrorActionPreference='SilentlyContinue'");
            script.AppendLine($"Wait-Process -Id {Environment.ProcessId} -Timeout 30");
            script.AppendLine($"$exe={Q(exePath)}; $dir={Q(dir)}");
            script.AppendLine("foreach($i in 1..15){ Remove-Item -LiteralPath $exe -Force; if(-not (Test-Path -LiteralPath $exe)){break}; Start-Sleep -Seconds 1 }");
            script.AppendLine("Get-ChildItem -LiteralPath $dir -Filter '*_cor3.dll' -File | Remove-Item -Force");
            script.AppendLine("Remove-Item -LiteralPath (Join-Path $dir 'LightW11.pdb') -Force");
            // Klasör gerçekten bu programınsa (koruma listesi yanındaysa) alt klasörler temizlenir
            script.AppendLine("if(Test-Path -LiteralPath (Join-Path $dir 'catalog\\protected.json')){");
            script.AppendLine("  foreach($p in @(@('catalog','*.json'),@('scripts','*.ps1'),@('ui','*.json'))){");
            script.AppendLine("    $sub=Join-Path $dir $p[0]");
            script.AppendLine("    Get-ChildItem -LiteralPath $sub -Filter $p[1] -File | Remove-Item -Force");
            script.AppendLine("    if(-not (Get-ChildItem -LiteralPath $sub -Force)){ Remove-Item -LiteralPath $sub -Force }");
            script.AppendLine("  }");
            script.AppendLine("}");
            script.AppendLine("if(-not (Get-ChildItem -LiteralPath $dir -Force)){ Remove-Item -LiteralPath $dir -Force }");
            script.AppendLine("Get-ChildItem -LiteralPath (Join-Path $env:SystemRoot 'Prefetch') -Filter 'LIGHTW11.EXE-*.pf' -File | Remove-Item -Force");
            RunHidden(script.ToString());
        }

        // Diske dosya yazmadan çalışan gizli PowerShell
        static void RunHidden(string script)
        {
            var psi = new ProcessStartInfo("powershell.exe")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = Path.GetTempPath()
            };
            psi.ArgumentList.Add("-NoProfile");
            psi.ArgumentList.Add("-NonInteractive");
            psi.ArgumentList.Add("-EncodedCommand");
            psi.ArgumentList.Add(Convert.ToBase64String(Encoding.Unicode.GetBytes(script)));
            Process.Start(psi);
        }

        static string Q(string s) => "'" + s.Replace("'", "''") + "'";

        static void DeleteFile(string path) { try { File.Delete(path); } catch { } }
        static void DeleteDir(string path) { try { if (Directory.Exists(path)) Directory.Delete(path, true); } catch { } }

        static void DeleteFiles(string dir, string pattern)
        {
            try { foreach (var f in Directory.GetFiles(dir, pattern)) DeleteFile(f); } catch { }
        }

        static void DeleteDirs(string dir, string pattern)
        {
            try { foreach (var d in Directory.GetDirectories(dir, pattern)) DeleteDir(d); } catch { }
        }
    }
}
