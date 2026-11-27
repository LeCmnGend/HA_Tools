using System;
using System.IO;
using System.Threading.Tasks;

internal static class HA_Bootstrap
{
    internal static void Log(string message)
    {
        try
        {
            string directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
            Directory.CreateDirectory(directory);
            File.AppendAllText(Path.Combine(directory, "startup.log"), DateTime.Now.ToString("O") + " " + message + Environment.NewLine);
        }
        catch (Exception e) { System.Diagnostics.Trace.WriteLine(e); }
    }

    private static readonly Lazy<System.Collections.Generic.Dictionary<int, string>> Strings = new Lazy<System.Collections.Generic.Dictionary<int, string>>(() =>
    {
        var result = new System.Collections.Generic.Dictionary<int, string>();
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "HA_Strings.tsv");
        foreach (string line in File.ReadAllLines(path))
        {
            string[] parts = line.Split('\t');
            if (parts.Length != 2) throw new InvalidDataException("Invalid string table entry");
            result.Add(int.Parse(parts[0], System.Globalization.CultureInfo.InvariantCulture), System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(parts[1])));
        }
        Log("Loaded local string table: " + result.Count + " entries");
        return result;
    });

    private const string HaConfigPath = @"C:\HA_TOOL\HA_CONFIG\HA_Config.txt";
    internal static string DecodeOriginalString(int offset)
    {
        if (Strings.Value.TryGetValue(offset, out string value))
        {
            const string configFileName = "KCS Config v2023.txt";
            if (value.EndsWith(configFileName, StringComparison.OrdinalIgnoreCase))
            {
                Log("CONFIG_PATH offset=" + offset + " path=" + HaConfigPath);
                return HaConfigPath;
            }
            if (offset == 2568)
            {
                const string exportPath = @"C:\HA_TOOL\HA_CTK\CTK Export.txt";
                string parent = Path.GetDirectoryName(exportPath);
                if (!string.IsNullOrEmpty(parent)) Directory.CreateDirectory(parent);
                Log("EXPORT_PATH offset=" + offset + " path=" + exportPath);
                return exportPath;
            }
            const string legacyRoot = @"C:\KetcauSoft\";
            if (value.StartsWith(legacyRoot, StringComparison.OrdinalIgnoreCase))
            {
                string localRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HA_CTK");
                string localPath = Path.Combine(localRoot, value.Substring(legacyRoot.Length));
                string parent = Path.GetDirectoryName(localPath);
                if (!string.IsNullOrEmpty(parent)) Directory.CreateDirectory(parent);
                Log("LOCAL_PATH offset=" + offset + " path=" + localPath);
                return localPath;
            }
            return value.Replace("/CTK;component/", "/HA_CTK;component/");
        }
        Log("STRING_NOT_FOUND offset=" + offset);
        throw new InvalidDataException("Unresolved string offset: " + offset);
    }

    [STAThread]
    private static void Main()
    {
        Log("START exe=" + AppDomain.CurrentDomain.FriendlyName);
        AppDomain.CurrentDomain.UnhandledException += (sender, e) => Log("UNHANDLED terminating=" + e.IsTerminating + " " + e.ExceptionObject);
        TaskScheduler.UnobservedTaskException += (sender, e) => Log("UNOBSERVED_TASK " + e.Exception);
        try
        {
            System.Windows.Threading.Dispatcher.CurrentDispatcher.UnhandledException += (sender, e) => Log("DISPATCHER_EXCEPTION " + e.Exception);
            Log("Calling original application entry point");
            ctk_2024.Application.Main();
            Log("Application entry point returned");
        }
        catch (Exception e)
        {
            Log("STARTUP_FAILURE " + e);
            Environment.ExitCode = 1;
        }
    }
}
