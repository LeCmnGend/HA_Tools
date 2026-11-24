using System;
using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Microsoft.VisualBasic.CompilerServices;
using PrhUVoLzlalykWCqh25;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using ecNolyRanM2TI4XXb3x;
using kcs_common;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class vSelect_User : Window, IComponentConnector
{
	public ArrayList result_selected_ids;

	public string result_name;

	public bool isWithName;

	private clsKCS_Database yxMGf9DUF2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("borMain")]
	private Border awpGu9hfpG;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("lblForm_Title")]
	private TextBlock kfKGALHjDh;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("gridName")]
	private Grid EitGMcAiPx;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("txtName")]
	private TextBox XsdGJMa1nD;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblTextHint")]
	private TextBlock FY0GrPvuxQ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtSearch")]
	private TextBox nv5GwuyHpj;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lstSearchList")]
	private ListView hAmGzOpyHr;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lstSelectedList")]
	private ListView pUjRTbDIxo;

	private bool sqtR6yNZe3;

	private static vSelect_User H6IO6F6zzIRElyxkBv4l;

	internal virtual Border HA_LEGACY_borMain
	{
		[CompilerGenerated]
		get
		{
			return awpGu9hfpG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			awpGu9hfpG = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblForm_Title
	{
		[CompilerGenerated]
		get
		{
			return kfKGALHjDh;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			kfKGALHjDh = value;
		}
	}

	internal virtual Grid HA_LEGACY_gridName
	{
		[CompilerGenerated]
		get
		{
			return EitGMcAiPx;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EitGMcAiPx = value;
		}
	}

	internal virtual TextBox HA_LEGACY_txtName
	{
		[CompilerGenerated]
		get
		{
			return XsdGJMa1nD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			TextChangedEventHandler value2 = Search_TextChanged;
			TextBox textBox = XsdGJMa1nD;
			if (textBox != null)
			{
				textBox.TextChanged -= value2;
			}
			XsdGJMa1nD = value;
			textBox = XsdGJMa1nD;
			if (textBox != null)
			{
				textBox.TextChanged += value2;
			}
		}
	}

	internal virtual TextBlock HA_LEGACY_lblTextHint
	{
		[CompilerGenerated]
		get
		{
			return FY0GrPvuxQ;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			FY0GrPvuxQ = value;
		}
	}

	internal virtual TextBox HA_LEGACY_txtSearch
	{
		[CompilerGenerated]
		get
		{
			return nv5GwuyHpj;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			nv5GwuyHpj = value;
		}
	}

	internal virtual ListView HA_LEGACY_lstSearchList
	{
		[CompilerGenerated]
		get
		{
			return hAmGzOpyHr;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			hAmGzOpyHr = value;
		}
	}

	internal virtual ListView HA_LEGACY_lstSelectedList
	{
		[CompilerGenerated]
		get
		{
			return pUjRTbDIxo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			pUjRTbDIxo = value;
		}
	}

	public vSelect_User(clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Array user_array, ArrayList selected_id)
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		result_selected_ids = new ArrayList();
		yxMGf9DUF2 = new clsKCS_Database(typeof(mdUserList));
		InitializeComponent();
		yxMGf9DUF2.Clear();
		foreach (clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object item in user_array.object_array)
		{
			int id = Conversions.ToInteger(item.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)));
			string name = item.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26866));
			string image = item.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36102));
			mdUserList xvalue = new mdUserList(id, name, image);
			yxMGf9DUF2.Add_Row(xvalue);
		}
		result_selected_ids.AddRange(selected_id);
		Relist_Search_List("");
		Relist_Selected_List();
	}

	private void DNLGipVjZP(object P_0, MouseButtonEventArgs P_1)
	{
		if (P_1.ChangedButton == MouseButton.Left)
		{
			DragMove();
		}
	}

	public bool Check_Input()
	{
		if ((Operators.CompareString(txtName.Text, "", TextCompare: false) == 0) & isWithName)
		{
			clsFunc.WPF_MsgBox_Thongbao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36116));
			return false;
		}
		if (result_selected_ids.Count == 0)
		{
			clsFunc.WPF_MsgBox_Thongbao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36150));
			return false;
		}
		return true;
	}

	private void BIKGUUTOh9(object P_0, RoutedEventArgs P_1)
	{
		if (Check_Input())
		{
			result_name = txtName.Text;
			DialogResult = true;
		}
	}

	private void po7G9WAqQv(object P_0, SelectionChangedEventArgs P_1)
	{
		if (clsSYS_VAR.SYS_Load_File_Status)
		{
			return;
		}
		foreach (object item in (IEnumerable)lstSearchList.Items)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(item);
			mdUserList mdUserList2 = (mdUserList)objectValue;
			int id = mdUserList2.id;
			if (lstSearchList.SelectedItems.Contains(RuntimeHelpers.GetObjectValue(objectValue)))
			{
				if (!result_selected_ids.Contains(id))
				{
					result_selected_ids.Add(id);
				}
			}
			else if (result_selected_ids.Contains(id))
			{
				result_selected_ids.Remove(id);
			}
		}
		Relist_Selected_List();
	}

	private void Xv3GejNdjF(object P_0, SelectionChangedEventArgs P_1)
	{
		if (clsSYS_VAR.SYS_Load_File_Status)
		{
			return;
		}
		foreach (object selectedItem in lstSelectedList.SelectedItems)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
			mdUserList mdUserList2 = (mdUserList)objectValue;
			int id = mdUserList2.id;
			if (result_selected_ids.Contains(id))
			{
				result_selected_ids.Remove(id);
			}
		}
		Relist_Selected_List();
		clsSYS_VAR.SYS_Load_File_Status = true;
		foreach (object item in (IEnumerable)lstSearchList.Items)
		{
			object objectValue2 = RuntimeHelpers.GetObjectValue(item);
			mdUserList mdUserList3 = (mdUserList)objectValue2;
			if (result_selected_ids.Contains(mdUserList3.id))
			{
				lstSearchList.SelectedItems.Add(RuntimeHelpers.GetObjectValue(objectValue2));
				continue;
			}
			try
			{
				lstSearchList.SelectedItems.Remove(RuntimeHelpers.GetObjectValue(objectValue2));
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
		}
		clsSYS_VAR.SYS_Load_File_Status = false;
	}

	private void R3mG1jBy16(object P_0, TextChangedEventArgs P_1)
	{
		Relist_Search_List(txtSearch.Text);
	}

	private void CloseSearch_Click(object P_0, RoutedEventArgs P_1)
	{
	}

	public void Relist_Search_List(string search_string)
	{
		string condition = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36198) + xU90ORLw7k9VZWtPtbT.fo4S0K7ya4(search_string) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36226);
		ArrayList arrayList = yxMGf9DUF2.Select_Row(condition, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36234));
		clsSYS_VAR.SYS_Load_File_Status = true;
		MainViewModel.vmMain.User_SearchList.Clear();
		foreach (mdUserList item in arrayList)
		{
			MainViewModel.vmMain.User_SearchList.Add(item);
		}
		foreach (object item2 in (IEnumerable)lstSearchList.Items)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(item2);
			mdUserList mdUserList2 = (mdUserList)objectValue;
			int id = mdUserList2.id;
			if (result_selected_ids.Contains(id))
			{
				lstSearchList.SelectedItems.Add(RuntimeHelpers.GetObjectValue(objectValue));
			}
		}
		clsSYS_VAR.SYS_Load_File_Status = false;
	}

	public void Relist_Selected_List()
	{
		clsSYS_VAR.SYS_Load_File_Status = true;
		MainViewModel.vmMain.User_SelectedList.Clear();
		if (result_selected_ids.Count != 0)
		{
			string condition = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36256) + m2AsSNR32gnb6OYLeKT.FBdRSDMUuu(result_selected_ids);
			ArrayList arrayList = yxMGf9DUF2.Select_Row(condition);
			foreach (mdUserList item in arrayList)
			{
				_ = item.id;
				MainViewModel.vmMain.User_SelectedList.Add(item);
			}
			clsSYS_VAR.SYS_Load_File_Status = false;
		}
		else
		{
			clsSYS_VAR.SYS_Load_File_Status = false;
		}
	}

	private void Search_TextChanged(object P_0, TextChangedEventArgs P_1)
	{
	}

	static vSelect_User()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool AWk4wr7TT697TP8fGyQp()
	{
		return H6IO6F6zzIRElyxkBv4l == null;
	}

	internal static vSelect_User Wqm5Pv7T6SRrIcfumuZZ()
	{
		return H6IO6F6zzIRElyxkBv4l;
	}
}
