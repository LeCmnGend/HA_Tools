using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Microsoft.VisualBasic.CompilerServices;

namespace HA_CTK
{
    internal static class CtkQuickCalculator
    {
        private static Window window;
        private static decimal result;

        internal static decimal Show(Window owner)
        {
            if (window == null) Initialize();
            window.ShowDialog();
            return result;
        }

        private static void Initialize()
        {
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("HA_CTK.Resources.CtkQuickCalculator.xaml"))
            {
                if (stream == null) throw new InvalidOperationException("Khong tim thay form tinh nhanh.");
                window = (Window)XamlReader.Load(stream);
            }
            var expression = (TextBox)window.FindName("txtSoBiChia");
            var label = (Label)window.FindName("lblKetQua");
            var roundUp = (RadioButton)window.FindName("radRound_Up");
            var normal = (RadioButton)window.FindName("radRound_Nomal");
            var addOne = (CheckBox)window.FindName("chkAdd1");
            Action recalculate = () =>
            {
                try
                {
                    decimal value = CtkExpressionParts.SolveQuick(expression.Text);
                    int rounded = Convert.ToInt32(roundUp.IsChecked == true ? decimal.Ceiling(value) : decimal.Round(value));
                    label.Content = addOne.IsChecked == true ? checked(rounded + 1) : rounded;
                }
                catch (Exception ex) when (ex is FormatException || ex is InvalidCastException || ex is OverflowException || ex is DivideByZeroException || ex is ArgumentException)
                {
                    // shortcut: original invalid-expression exception behavior is unresolved; do not accept a stale result.
                    label.Content = "?";
                }
            };
            expression.TextChanged += (sender, e) => recalculate();
            roundUp.Checked += (sender, e) => recalculate();
            normal.Checked += (sender, e) => recalculate();
            addOne.Checked += (sender, e) => recalculate();
            addOne.Unchecked += (sender, e) => recalculate();
            ((Button)window.FindName("butOK")).Click += (sender, e) =>
            {
                if (!Microsoft.VisualBasic.Information.IsNumeric(label.Content))
                {
                    MessageBox.Show("Kiểm tra lại giá trị !", "");
                    return;
                }
                result = Conversions.ToDecimal(label.Content);
                window.Hide();
            };
            ((Button)window.FindName("closeButton")).Click += (sender, e) => window.Hide();
            ((Button)window.FindName("cancelButton")).Click += (sender, e) => window.Hide();
            ((FrameworkElement)window.FindName("titleBar")).MouseLeftButtonDown += (sender, e) => window.DragMove();
        }
    }
}
