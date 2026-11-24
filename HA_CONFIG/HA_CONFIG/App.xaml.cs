using System;
using System.IO;
using System.Windows;

namespace HA_CONFIG
{
    public partial class App : Application
    {
        private void OnStartup(object sender, StartupEventArgs e)
        {
            if (e.Args.Length == 2 && e.Args[0] == "--verify")
            {
                var original = HaConfigFile.Load(e.Args[1]);
                string temporary = Path.Combine(Path.GetTempPath(), "ha-config-check-" + Guid.NewGuid().ToString("N") + ".txt");
                try
                {
                    HaConfigFile.Save(temporary, original);
                    var actual = HaConfigFile.Load(temporary);
                    if (actual.Count != original.Count) throw new InvalidDataException("Key count mismatch.");
                    foreach (var item in original)
                        if (!actual.TryGetValue(item.Key, out string value) || value != item.Value)
                            throw new InvalidDataException("Value mismatch: " + item.Key);
                    File.WriteAllText(e.Args[1] + ".verify.txt", "PASS " + actual.Count + " keys");
                    Shutdown(0);
                }
                catch (Exception ex)
                {
                    File.WriteAllText(e.Args[1] + ".verify.txt", "FAIL " + ex);
                    Shutdown(1);
                }
                finally { if (File.Exists(temporary)) File.Delete(temporary); }
                return;
            }
            var window = new MainWindow();
            if (window.LoadFailed) { Shutdown(1); return; }
            MainWindow = window;
            window.Show();
        }
    }
}
