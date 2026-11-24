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

	private clsFunc_Editor.KCS_ContentObject Axi3MvfnWE;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("borMain")]
	private Border NBB3JDBp2I;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblForm_Title")]
	[CompilerGenerated]
	private TextBlock TAL3rLPb2k;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("txtName")]
	private TextBox JaL3wRt7X6;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("scrItems")]
	[CompilerGenerated]
	private ScrollViewer GnN3zGFFfF;

	[CompilerGenerated]
	[AccessedThroughProperty("gridContent")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Grid F09aTeuRE6;

	[AccessedThroughProperty("chkIsStatus")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private CheckBox gm3a6XWx1w;

	private bool gOWa7Chtj9;

	private static vContent_Editor NZJ9ul6wGTBwKWUIo4Jc;

	internal virtual Border HA_LEGACY_borMain
	{
		[CompilerGenerated]
		get
		{
			return NBB3JDBp2I;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			NBB3JDBp2I = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblForm_Title
	{
		[CompilerGenerated]
		get
		{
			return TAL3rLPb2k;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			TAL3rLPb2k = value;
		}
	}

	internal virtual TextBox HA_LEGACY_txtName
	{
		[CompilerGenerated]
		get
		{
			return JaL3wRt7X6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			JaL3wRt7X6 = value;
		}
	}

	internal virtual ScrollViewer HA_LEGACY_scrItems
	{
		[CompilerGenerated]
		get
		{
			return GnN3zGFFfF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			GnN3zGFFfF = value;
		}
	}

	internal virtual Grid HA_LEGACY_gridContent
	{
		[CompilerGenerated]
		get
		{
			return F09aTeuRE6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			F09aTeuRE6 = value;
		}
	}

	internal virtual CheckBox HA_LEGACY_chkIsStatus
	{
		[CompilerGenerated]
		get
		{
			return gm3a6XWx1w;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			gm3a6XWx1w = value;
		}
	}

	private void nrG31Ofoej(object P_0, MouseButtonEventArgs P_1)
	{
		if (P_1.ChangedButton == MouseButton.Left)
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
		Axi3MvfnWE = new clsFunc_Editor.KCS_ContentObject(content_string);
	}

	public void Show_Content()
	{
		gridContent.Children.Clear();
		foreach (clsFunc_Editor.cSTR_ContentUnit_Info item in Axi3MvfnWE)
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

	private void RtW3qGJGeO(object P_0, RoutedEventArgs P_1)
	{
		clsFunc_Editor.cSTR_ContentUnit_Info cSTR_ContentUnit_Info = new clsFunc_Editor.cSTR_ContentUnit_Info();
		cSTR_ContentUnit_Info.type = clsFunc_Editor.ENUM_ContentUnit_Type.Text;
		cSTR_ContentUnit_Info.content = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(33870);
		Axi3MvfnWE.Add(cSTR_ContentUnit_Info);
		Show_Content();
	}

	private void jVE3oCJtQ7(object P_0, RoutedEventArgs P_1)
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

	private void AddYouTube_Click(object P_0, RoutedEventArgs P_1)
	{
	}

	private void SaveAndExit_Click(object P_0, RoutedEventArgs P_1)
	{
	}

	private void Delete_Click(object P_0, RoutedEventArgs P_1)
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
