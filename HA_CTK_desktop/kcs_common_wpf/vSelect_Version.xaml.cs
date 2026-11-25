using System;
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
using kcs_common;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class vSelect_Version : Window, IComponentConnector
{
	public clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object result;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("borMain")]
	private Border borderField_1188;

	[AccessedThroughProperty("lblForm_Title")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBlock textBlockField_1189;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cboSoft")]
	private ComboBox comboBoxField_1190;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("grpMain")]
	private GroupBox bXRRFBRN4l;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lstCheckBox")]
	private ListView listViewField_1191;

	private bool bcCRDHnWZJ;

	internal static vSelect_Version R1mRwL7T7LSQp2xV12DJ;

	internal virtual Border HA_LEGACY_borMain
	{
		[CompilerGenerated]
		get
		{
			return borderField_1188;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			borderField_1188 = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblForm_Title
	{
		[CompilerGenerated]
		get
		{
			return textBlockField_1189;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBlockField_1189 = value;
		}
	}

	internal virtual ComboBox HA_LEGACY_cboSoft
	{
		[CompilerGenerated]
		get
		{
			return comboBoxField_1190;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			comboBoxField_1190 = value;
		}
	}

	internal virtual GroupBox HA_LEGACY_grpMain
	{
		[CompilerGenerated]
		get
		{
			return bXRRFBRN4l;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			bXRRFBRN4l = value;
		}
	}

	internal virtual ListView HA_LEGACY_lstCheckBox
	{
		[CompilerGenerated]
		get
		{
			return listViewField_1191;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			listViewField_1191 = value;
		}
	}

	public vSelect_Version(ArrayList softname_array)
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		result = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
		InitializeComponent();
		clsFunc.WPF_Relist_Array_to_Combo(cboSoft, softname_array);
	}

	private void generatedMethod_1192(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Left)
		{
			DragMove();
		}
	}

	private void wATRHCN2RV(object sender, RoutedEventArgs e)
	{
		if (lstCheckBox.SelectedIndex < 0)
		{
			clsFunc.WPF_MsgBox_Error(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36352));
			return;
		}
		mdSoftVersions mdSoftVersions2 = (mdSoftVersions)lstCheckBox.SelectedItem;
		clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = clsFunc_Net.Http_API_Get_Soft_Info(Conversions.ToString(cboSoft.SelectedItem));
		result = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
		result.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26606), Conversions.ToString(cboSoft.SelectedItem));
		result.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36398), mdSoftVersions2.version_org);
		result.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36426), kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36426)));
		result.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36454), kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36454)));
		DialogResult = true;
	}

	private void generatedMethod_1193(object sender, MouseButtonEventArgs e)
	{
		mdSoftVersions mdSoftVersions2 = (mdSoftVersions)lstCheckBox.SelectedItem;
		if (mdSoftVersions2 != null)
		{
			clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = clsFunc_Net.Http_API_Get_Soft_Info(Conversions.ToString(cboSoft.SelectedItem));
			result = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
			result.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26606), Conversions.ToString(cboSoft.SelectedItem));
			result.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36398), mdSoftVersions2.version_org);
			result.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36426), kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36426)));
			result.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36454), kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36454)));
			DialogResult = true;
		}
	}

	private void RKGROD6AAK(object sender, SelectionChangedEventArgs e)
	{
		string text = Conversions.ToString(cboSoft.SelectedItem);
		if (text == null)
		{
			return;
		}
		clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Array kCS_DATA_Tag_Array = kcs_common.clsFunc.Get_Soft_Versions_List(text);
		string left = kcs_common.clsFunc.Get_Soft_Current_Setup_Version(text);
		MainViewModel.vmMain.Soft_Versions.Clear();
		foreach (clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object item in kCS_DATA_Tag_Array.object_array)
		{
			string text2 = item.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36470));
			string text3 = item.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36488));
			if (Operators.CompareString(text3, "", TextCompare: false) == 0)
			{
				text3 = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36518);
			}
			string s = item.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36562));
			DateTime.Parse(s);
			bool is_current_version = false;
			if (Operators.CompareString(left, text2, TextCompare: false) == 0)
			{
				is_current_version = true;
			}
			MainViewModel.vmMain.Soft_Versions.Add(new mdSoftVersions(text2, text3, is_current_version));
		}
	}

	static vSelect_Version()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool KJAjUR7TH88NS1L97UFE()
	{
		return R1mRwL7T7LSQp2xV12DJ == null;
	}

	internal static vSelect_Version M512ax7T8fITNrh3QYO3()
	{
		return R1mRwL7T7LSQp2xV12DJ;
	}
}
