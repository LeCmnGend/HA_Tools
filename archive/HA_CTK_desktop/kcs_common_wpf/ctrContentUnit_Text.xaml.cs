using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class ctrContentUnit_Text : UserControl, IComponentConnector
{
	private clsFunc_Editor.cSTR_ContentUnit_Info generatedField_1041;

	[AccessedThroughProperty("lblShowText")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBlock QoZ3UMNLRR;

	[AccessedThroughProperty("txtEditor")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBox Gsy39abogF;

	private bool booleanField_1042;

	internal static ctrContentUnit_Text IAcM3y6w3D2cfJnxwrYQ;

	internal virtual TextBlock HA_LEGACY_lblShowText
	{
		[CompilerGenerated]
		get
		{
			return QoZ3UMNLRR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			QoZ3UMNLRR = value;
		}
	}

	internal virtual TextBox HA_LEGACY_txtEditor
	{
		[CompilerGenerated]
		get
		{
			return Gsy39abogF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			Gsy39abogF = value;
		}
	}

	public ctrContentUnit_Text(clsFunc_Editor.cSTR_ContentUnit_Info _xobject)
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		InitializeComponent();
		generatedField_1041 = _xobject;
		lblShowText.Text = generatedField_1041.content;
		txtEditor.Visibility = Visibility.Hidden;
	}

	private void generatedMethod_1043(object sender, MouseButtonEventArgs e)
	{
		Show_Editor_Ex();
	}

	private void generatedMethod_1044(object sender, RoutedEventArgs e)
	{
		Update_Value();
	}

	public void Show_Editor_Ex()
	{
		txtEditor.Visibility = Visibility.Visible;
		txtEditor.Text = lblShowText.Text;
		txtEditor.Dispatcher.InvokeAsync([SpecialName] () =>
		{
			txtEditor.Focus();
			txtEditor.CaretIndex = txtEditor.Text.Length;
		}, DispatcherPriority.Background);
	}

	public void Update_Value()
	{
		lblShowText.Text = txtEditor.Text;
		txtEditor.Visibility = Visibility.Hidden;
		generatedField_1041.content = lblShowText.Text;
	}

	private void generatedMethod_1045(object sender, KeyEventArgs e)
	{
		Key key = e.Key;
		if (key == Key.Return)
		{
			Update_Value();
		}
	}

	static ctrContentUnit_Text()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool cQ8VRg6waE6daNpd5kOR()
	{
		return IAcM3y6w3D2cfJnxwrYQ == null;
	}

	internal static ctrContentUnit_Text O6J6GU6wCNixf09bwrwN()
	{
		return IAcM3y6w3D2cfJnxwrYQ;
	}
}
