using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using kcs_common;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class vContent_Editor : Window, IComponentConnector
{
	public string result_title;

	public bool result_status;

	public string result_content;

	private clsFunc_Editor.KCS_ContentObject kCS_ContentObjectField_1047;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("borMain")]
	private Border borderField_1048;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblForm_Title")]
	[CompilerGenerated]
	private TextBlock textBlockField_1049;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("txtName")]
	private TextBox textBoxField_1050;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("scrItems")]
	[CompilerGenerated]
	private ScrollViewer scrollViewerField_1051;

	[CompilerGenerated]
	[AccessedThroughProperty("gridContent")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Grid gridField_1052;

	[AccessedThroughProperty("chkIsStatus")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private CheckBox checkBoxField_1053;

	private bool booleanField_1054;

	private static vContent_Editor NZJ9ul6wGTBwKWUIo4Jc;

	internal virtual Border HA_LEGACY_borMain
	{
		[CompilerGenerated]
		get
		{
			return borderField_1048;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			borderField_1048 = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblForm_Title
	{
		[CompilerGenerated]
		get
		{
			return textBlockField_1049;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBlockField_1049 = value;
		}
	}

	internal virtual TextBox HA_LEGACY_txtName
	{
		[CompilerGenerated]
		get
		{
			return textBoxField_1050;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBoxField_1050 = value;
		}
	}

	internal virtual ScrollViewer HA_LEGACY_scrItems
	{
		[CompilerGenerated]
		get
		{
			return scrollViewerField_1051;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			scrollViewerField_1051 = value;
		}
	}

	internal virtual Grid HA_LEGACY_gridContent
	{
		[CompilerGenerated]
		get
		{
			return gridField_1052;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			gridField_1052 = value;
		}
	}

	internal virtual CheckBox HA_LEGACY_chkIsStatus
	{
		[CompilerGenerated]
		get
		{
			return checkBoxField_1053;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			checkBoxField_1053 = value;
		}
	}

	private void nrG31Ofoej(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Left)
		{
			DragMove();
		}
	}

	public vContent_Editor(string content_string)
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		InitializeComponent();
		kCS_ContentObjectField_1047 = new clsFunc_Editor.KCS_ContentObject(content_string);
	}

	public void Show_Content()
	{
		gridContent.Children.Clear();
		foreach (clsFunc_Editor.cSTR_ContentUnit_Info item in kCS_ContentObjectField_1047)
		{
			RowDefinition rowDefinition = new RowDefinition();
			rowDefinition.Height = new GridLength(1.0, GridUnitType.Auto);
			gridContent.RowDefinitions.Add(rowDefinition);
			int value = checked(gridContent.RowDefinitions.Count - 1);
			clsFunc_Editor.ENUM_ContentUnit_Type type = item.type;
			if (type == clsFunc_Editor.ENUM_ContentUnit_Type.Text)
			{
				ctrContentUnit_Text element = new ctrContentUnit_Text(item);
				Grid.SetRow(element, value);
				gridContent.Children.Add(element);
			}
		}
	}

	private void generatedMethod_1055(object sender, RoutedEventArgs e)
	{
		clsFunc_Editor.cSTR_ContentUnit_Info cSTR_ContentUnit_Info = new clsFunc_Editor.cSTR_ContentUnit_Info();
		cSTR_ContentUnit_Info.type = clsFunc_Editor.ENUM_ContentUnit_Type.Text;
		cSTR_ContentUnit_Info.content = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(33870);
		kCS_ContentObjectField_1047.Add(cSTR_ContentUnit_Info);
		Show_Content();
	}

	private void generatedMethod_1056(object sender, RoutedEventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(33924)
		};
		if (!openFileDialog.ShowDialog() != true)
		{
			string left = clsFunc_Net.Http_Upload_Image_KCS(openFileDialog.FileName, 2, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(33982));
			if (Operators.CompareString(left, "", TextCompare: false) != 0)
			{
				clsSYS_TYPE.cSTR_Point cSTR_Point = clsFunc.WPF_Get_Image_Size(openFileDialog.FileName);
				int val = Convert.ToInt32(cSTR_Point.X);
				val = Math.Min(val, 400);
				Convert.ToInt32(decimal.Multiply(new decimal(val), decimal.Divide(cSTR_Point.Y, cSTR_Point.X)));
			}
		}
	}

	private void AddYouTube_Click(object sender, RoutedEventArgs e)
	{
	}

	private void SaveAndExit_Click(object sender, RoutedEventArgs e)
	{
	}

	private void Delete_Click(object sender, RoutedEventArgs e)
	{
	}

	static vContent_Editor()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool O8P5am6wRh3HfGBdHXmk()
	{
		return NZJ9ul6wGTBwKWUIo4Jc == null;
	}

	internal static vContent_Editor k4opth6wLs4nncNApYBr()
	{
		return NZJ9ul6wGTBwKWUIo4Jc;
	}
}
