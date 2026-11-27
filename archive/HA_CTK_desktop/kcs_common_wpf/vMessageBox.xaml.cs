using System.Diagnostics;
using System.IO;
using System.Reflection;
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
public partial class vMessageBox : Window, IComponentConnector
{
	public clsFunc.ENUM_Dialog_Result result;

	[AccessedThroughProperty("borMain")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Border ThtC1uksud;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblForm_Title")]
	private TextBlock textBlockField_1133;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("imgMain")]
	private Image imageField_1134;

	[CompilerGenerated]
	[AccessedThroughProperty("txtMessage")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextBlock textBlockField_1135;

	[AccessedThroughProperty("butYes")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Button WCYCu6ytJM;

	[AccessedThroughProperty("butNo")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Button ApjCAJI7sq;

	[AccessedThroughProperty("butCancel")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Button buttonField_1136;

	private bool booleanField_1137;

	internal static vMessageBox tXqgKM6zVtKQQKYJgb5Q;

	internal virtual Border HA_LEGACY_borMain
	{
		[CompilerGenerated]
		get
		{
			return ThtC1uksud;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			ThtC1uksud = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblForm_Title
	{
		[CompilerGenerated]
		get
		{
			return textBlockField_1133;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBlockField_1133 = value;
		}
	}

	internal virtual Image HA_LEGACY_imgMain
	{
		[CompilerGenerated]
		get
		{
			return imageField_1134;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			imageField_1134 = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_txtMessage
	{
		[CompilerGenerated]
		get
		{
			return textBlockField_1135;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBlockField_1135 = value;
		}
	}

	internal virtual Button HA_LEGACY_butYes
	{
		[CompilerGenerated]
		get
		{
			return WCYCu6ytJM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			WCYCu6ytJM = value;
		}
	}

	internal virtual Button HA_LEGACY_butNo
	{
		[CompilerGenerated]
		get
		{
			return ApjCAJI7sq;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			ApjCAJI7sq = value;
		}
	}

	internal virtual Button HA_LEGACY_butCancel
	{
		[CompilerGenerated]
		get
		{
			return buttonField_1136;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			buttonField_1136 = value;
		}
	}

	public vMessageBox()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		clsLocator clsLocator2 = new clsLocator();
		string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		clsLocator2.InstallLocator(directoryName);
		InitializeComponent();
		if (clsSYS_VAR.SYS_Language != 0)
		{
			LanguageHelper.ApplyLanguage_Local(clsSYS_VAR.SYS_Language, this);
		}
		else
		{
			LanguageHelper.ApplyLanguage_Local(clsSYS_TYPE.ENUM_Language.Vietnamese, this);
		}
	}

	private void generatedMethod_1138(object sender, RoutedEventArgs e)
	{
		if (clsSYS_VAR.SYS_Language != 0)
		{
			LanguageHelper.ApplyLanguage_Local(clsSYS_VAR.SYS_Language, this);
		}
		else
		{
			LanguageHelper.ApplyLanguage_Local(clsSYS_TYPE.ENUM_Language.Vietnamese, this);
		}
	}

	private void LZWCURZSXi(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Left)
		{
			DragMove();
		}
	}

	private void ymwC9AAIYH(object sender, RoutedEventArgs e)
	{
		result = clsFunc.ENUM_Dialog_Result.YesOk;
		DialogResult = true;
	}

	private void generatedMethod_1139(object sender, RoutedEventArgs e)
	{
		result = clsFunc.ENUM_Dialog_Result.No;
		DialogResult = true;
	}

	static vMessageBox()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool wXSXa76zgX009oWlZaHt()
	{
		return tXqgKM6zVtKQQKYJgb5Q == null;
	}

	internal static vMessageBox SM566R6zj3vC7PRxIi0M()
	{
		return tXqgKM6zVtKQQKYJgb5Q;
	}
}
