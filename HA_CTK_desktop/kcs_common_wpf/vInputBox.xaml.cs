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
public partial class vInputBox : Window, IComponentConnector
{
	public string result_text;

	public bool result_checkbox;

	[AccessedThroughProperty("borMain")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Border fOSCg5sDiQ;

	[AccessedThroughProperty("lblForm_Title")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBlock PrBCjnmj3B;

	[AccessedThroughProperty("lblMessage")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBlock vhoCtRQJxw;

	[CompilerGenerated]
	[AccessedThroughProperty("txtInput")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextBox IJ9Chxfwb7;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("chkOption")]
	private CheckBox qAVCXXvfLI;

	private bool c2WCEkUdpB;

	internal static vInputBox NRfGds6zRc4hM8FoJ0TF;

	internal virtual Border HA_LEGACY_borMain
	{
		[CompilerGenerated]
		get
		{
			return fOSCg5sDiQ;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			fOSCg5sDiQ = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblForm_Title
	{
		[CompilerGenerated]
		get
		{
			return PrBCjnmj3B;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			PrBCjnmj3B = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblMessage
	{
		[CompilerGenerated]
		get
		{
			return vhoCtRQJxw;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			vhoCtRQJxw = value;
		}
	}

	internal virtual TextBox HA_LEGACY_txtInput
	{
		[CompilerGenerated]
		get
		{
			return IJ9Chxfwb7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			IJ9Chxfwb7 = value;
		}
	}

	internal virtual CheckBox HA_LEGACY_chkOption
	{
		[CompilerGenerated]
		get
		{
			return qAVCXXvfLI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			qAVCXXvfLI = value;
		}
	}

	public vInputBox()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		InitializeComponent();
	}

	private void aP6CSRR9Pw(object P_0, MouseButtonEventArgs P_1)
	{
		if (P_1.ChangedButton == MouseButton.Left)
		{
			DragMove();
		}
	}

	private void KwoCVkC4cC(object P_0, RoutedEventArgs P_1)
	{
		if (Operators.CompareString(txtInput.Text, "", TextCompare: false) == 0)
		{
			kcs_common.clsFunc.MsgBox_Thong_bao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(35224));
			return;
		}
		clsSYS_VAR.SYS_Dialog_Result_String_1 = txtInput.Text;
		result_text = txtInput.Text;
		result_checkbox = chkOption.IsChecked.Value;
		DialogResult = true;
	}

	static vInputBox()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool ivds1H6zL5TLQ7ZdPxxL()
	{
		return NRfGds6zRc4hM8FoJ0TF == null;
	}

	internal static vInputBox i3DlC26zSOjm9srGKtsw()
	{
		return NRfGds6zRc4hM8FoJ0TF;
	}
}
