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
public partial class vSelect_Rebar : Window, IComponentConnector
{
	public clsSYS_TYPE.STR_BAR_INFO result;

	public bool isApplyToAll;

	public bool isForA;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("borMain")]
	private Border mNZGVTtfxH;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblForm_Title")]
	[CompilerGenerated]
	private TextBlock textBlockField_1167;

	[CompilerGenerated]
	[AccessedThroughProperty("cboFi")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private ComboBox comboBoxField_1168;

	[CompilerGenerated]
	[AccessedThroughProperty("lblInfo")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextBlock textBlockField_1169;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtN_A")]
	private TextBox textBoxField_1170;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("chkApply_to_All")]
	private CheckBox checkBoxField_1171;

	private bool rb9GEZymYP;

	internal static vSelect_Rebar x3BJUC6zJo93cIfgMU9u;

	internal virtual Border HA_LEGACY_borMain
	{
		[CompilerGenerated]
		get
		{
			return mNZGVTtfxH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			mNZGVTtfxH = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblForm_Title
	{
		[CompilerGenerated]
		get
		{
			return textBlockField_1167;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBlockField_1167 = value;
		}
	}

	internal virtual ComboBox HA_LEGACY_cboFi
	{
		[CompilerGenerated]
		get
		{
			return comboBoxField_1168;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			comboBoxField_1168 = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblInfo
	{
		[CompilerGenerated]
		get
		{
			return textBlockField_1169;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBlockField_1169 = value;
		}
	}

	internal virtual TextBox HA_LEGACY_txtN_A
	{
		[CompilerGenerated]
		get
		{
			return textBoxField_1170;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBoxField_1170 = value;
		}
	}

	internal virtual CheckBox HA_LEGACY_chkApply_to_All
	{
		[CompilerGenerated]
		get
		{
			return checkBoxField_1171;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			checkBoxField_1171 = value;
		}
	}

	public vSelect_Rebar()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		result = default;
		InitializeComponent();
	}

	public bool Check_Input()
	{
		if (Operators.CompareString(txtN_A.Text, "", TextCompare: false) != 0 && Versioned.IsNumeric(txtN_A.Text))
		{
			return true;
		}
		clsFunc.WPF_MsgBox_Error(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(35966) + lblInfo.Text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(35986));
		return false;
	}

	private void SelectRebar_Loaded(object sender, RoutedEventArgs e)
	{
	}

	private void XHTGLYae1r(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Left)
		{
			DragMove();
		}
	}

	private void generatedMethod_1173(object sender, RoutedEventArgs e)
	{
		if (Check_Input())
		{
			result.Fi = Conversions.ToInteger(cboFi.SelectedItem);
			if (!isForA)
			{
				result.N = Conversions.ToInteger(txtN_A.Text);
			}
			else
			{
				result.A = Conversions.ToInteger(txtN_A.Text);
			}
			isApplyToAll = chkApply_to_All.IsChecked.Value;
			DialogResult = true;
		}
	}

	static vSelect_Rebar()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool TjZZE96zrWK30vGXDWem()
	{
		return x3BJUC6zJo93cIfgMU9u == null;
	}

	internal static vSelect_Rebar oLK3mS6zwcLP7lOjV1f9()
	{
		return x3BJUC6zJo93cIfgMU9u;
	}
}
