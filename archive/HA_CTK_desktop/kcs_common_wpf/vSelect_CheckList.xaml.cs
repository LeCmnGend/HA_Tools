using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class vSelect_CheckList : Window, IComponentConnector
{
	public ArrayList result;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("borMain")]
	private Border hxbGB24MDT;

	[AccessedThroughProperty("lblForm_Title")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextBlock textBlockField_1153;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblContent")]
	private TextBlock textBlockField_1154;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("grpMain")]
	private GroupBox groupBoxField_1155;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ListCheckbox")]
	private ListView listViewField_1156;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("butSelect_All")]
	private Button buttonField_1157;

	private bool iNHGd540oe;

	private static vSelect_CheckList kaCthN6zqrQrWu6i2WRD;

	internal virtual Border HA_LEGACY_borMain
	{
		[CompilerGenerated]
		get
		{
			return hxbGB24MDT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			hxbGB24MDT = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblForm_Title
	{
		[CompilerGenerated]
		get
		{
			return textBlockField_1153;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBlockField_1153 = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblContent
	{
		[CompilerGenerated]
		get
		{
			return textBlockField_1154;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBlockField_1154 = value;
		}
	}

	internal virtual GroupBox HA_LEGACY_grpMain
	{
		[CompilerGenerated]
		get
		{
			return groupBoxField_1155;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			groupBoxField_1155 = value;
		}
	}

	internal virtual ListView HA_LEGACY_ListCheckbox
	{
		[CompilerGenerated]
		get
		{
			return listViewField_1156;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			listViewField_1156 = value;
		}
	}

	internal virtual Button HA_LEGACY_butSelect_All
	{
		[CompilerGenerated]
		get
		{
			return buttonField_1157;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			buttonField_1157 = value;
		}
	}

	public vSelect_CheckList()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		result = new ArrayList();
		InitializeComponent();
	}

	private void generatedMethod_1158(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Left)
		{
			DragMove();
		}
	}

	private void generatedMethod_1159(object sender, RoutedEventArgs e)
	{
		foreach (object selectedItem in ListCheckbox.SelectedItems)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
			result.Add(RuntimeHelpers.GetObjectValue(objectValue));
		}
		if (result.Count != 0 || clsFunc.WPF_MsgBox_Confirm(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(35690)) != clsFunc.ENUM_Dialog_Result.Cancel)
		{
			DialogResult = true;
		}
	}

	private void X04GY43TYC(object sender, RoutedEventArgs e)
	{
		ListCheckbox.SelectedItems.Clear();
	}

	private void generatedMethod_1160(object sender, RoutedEventArgs e)
	{
		foreach (object item in (IEnumerable)ListCheckbox.Items)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(item);
			ListCheckbox.SelectedItems.Add(RuntimeHelpers.GetObjectValue(objectValue));
		}
	}

	static vSelect_CheckList()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool MUS7jn6zoAwGM3XLwaPN()
	{
		return kaCthN6zqrQrWu6i2WRD == null;
	}

	internal static vSelect_CheckList ENoKmr6zfHKfLWS1B9BS()
	{
		return kaCthN6zqrQrWu6i2WRD;
	}
}
