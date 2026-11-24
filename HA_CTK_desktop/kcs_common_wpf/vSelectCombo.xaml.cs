using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using kcs_common;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class vSelectCombo : Window, IComponentConnector
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("borMain")]
	private Border oLfG0HsubC;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblForm_Title")]
	private TextBlock ArIGPBOXdX;

	[AccessedThroughProperty("grpMain")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private GroupBox lPdGKqCI6u;

	[AccessedThroughProperty("cboSelect")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private ComboBox PH6G55wfGf;

	private bool SVMGmo05Do;

	private static vSelectCombo bPlbhT6z9EWxRaoC8CNN;

	internal virtual Border HA_LEGACY_borMain
	{
		[CompilerGenerated]
		get
		{
			return oLfG0HsubC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			oLfG0HsubC = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblForm_Title
	{
		[CompilerGenerated]
		get
		{
			return ArIGPBOXdX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			ArIGPBOXdX = value;
		}
	}

	internal virtual GroupBox HA_LEGACY_grpMain
	{
		[CompilerGenerated]
		get
		{
			return lPdGKqCI6u;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			lPdGKqCI6u = value;
		}
	}

	internal virtual ComboBox HA_LEGACY_cboSelect
	{
		[CompilerGenerated]
		get
		{
			return PH6G55wfGf;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			PH6G55wfGf = value;
		}
	}

	public vSelectCombo()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		InitializeComponent();
	}

	private void wDoGZ855kQ(object P_0, MouseButtonEventArgs P_1)
	{
		if (P_1.ChangedButton == MouseButton.Left)
		{
			DragMove();
		}
	}

	private void wdGGN2MSBR(object P_0, RoutedEventArgs P_1)
	{
		if (cboSelect.SelectedIndex < 0)
		{
			kcs_common.clsFunc.MsgBox_Thong_bao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(35584));
			return;
		}
		clsSYS_VAR.SYS_Dialog_Result_String_1 = Conversions.ToString(cboSelect.SelectedItem);
		DialogResult = true;
	}

	static vSelectCombo()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool dV64cX6zej5Zl0hc9YEA()
	{
		return bPlbhT6z9EWxRaoC8CNN == null;
	}

	internal static vSelectCombo f7mhy36z1hCdXIbYBL1h()
	{
		return bPlbhT6z9EWxRaoC8CNN;
	}
}
