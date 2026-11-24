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
	private Border BXKR4sJ51d;

	[AccessedThroughProperty("lblForm_Title")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBlock hiGRl7E7cn;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cboSoft")]
	private ComboBox dQvRysjnJu;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("grpMain")]
	private GroupBox bXRRFBRN4l;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lstCheckBox")]
	private ListView jEyRvtDmKE;

	private bool bcCRDHnWZJ;

	internal static vSelect_Version R1mRwL7T7LSQp2xV12DJ;

	internal virtual Border HA_LEGACY_borMain
	{
		[CompilerGenerated]
		get
		{
			return BXKR4sJ51d;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			BXKR4sJ51d = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblForm_Title
	{
		[CompilerGenerated]
		get
		{
			return hiGRl7E7cn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			hiGRl7E7cn = value;
		}
	}

	internal virtual ComboBox HA_LEGACY_cboSoft
	{
		[CompilerGenerated]
		get
		{
			return dQvRysjnJu;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			dQvRysjnJu = value;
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
			return jEyRvtDmKE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			jEyRvtDmKE = value;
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

	private void lAqR7QaCZD(object P_0, MouseButtonEventArgs P_1)
	{
		if (P_1.ChangedButton == MouseButton.Left)
		{
			DragMove();
		}
	}

	private void wATRHCN2RV(object P_0, RoutedEventArgs P_1)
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

	private void GIuR8BKlMD(object P_0, MouseButtonEventArgs P_1)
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

	private void RKGROD6AAK(object P_0, SelectionChangedEventArgs P_1)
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
