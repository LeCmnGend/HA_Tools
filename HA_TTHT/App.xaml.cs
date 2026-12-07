using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace HA_TTHT;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        // Keep WPF visible on environments where hardware composition returns a blank window.
        RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;
        base.OnStartup(e);
    }
}
