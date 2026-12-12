using System.Windows;
using System.Windows.Controls;

namespace HA_LAT
{
    // Static UI reconstruction of kcs_dsg.ctrMenu_LAT.
    internal partial class LatMenuControl : UserControl
    {
        internal LatMenuControl()
        {
            InitializeComponent();
            menuLatDraw.Click += mnuLAT_Click;
            menuLayerTools.Click += mnuLayerTools_Click;
        }

        private void mnuLAT_Click(object sender, RoutedEventArgs e) => LatMainWindow.ShowWindow();

        private void mnuLayerTools_Click(object sender, RoutedEventArgs e) => LatCommands.ChangeSelectedLayer();
    }
}
