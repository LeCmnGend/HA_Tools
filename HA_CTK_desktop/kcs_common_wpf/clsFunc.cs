using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media.Imaging;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using kcs_common;

namespace kcs_common_wpf;

public class clsFunc
{
	public enum ENUM_Dialog_Result
	{
		YesOk = 1,
		Cancel,
		No
	}

	internal static clsFunc tvvati6rAG5R2clQHyGk;

	public clsFunc()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static string WPF_Get_Input_String(string form_title, string message, string default_value = "", string checkbox_title = "")
	{
		string result = "";
		vInputBox vInputBox2 = new vInputBox();
		vInputBox vInputBox3 = vInputBox2;
		vInputBox3.lblForm_Title.Text = form_title;
		vInputBox3.lblMessage.Text = message;
		vInputBox3.txtInput.Text = default_value;
		vInputBox3.txtInput.Focus();
		vInputBox3.txtInput.SelectAll();
		if (Operators.CompareString(checkbox_title, "", TextCompare: false) == 0)
		{
			vInputBox3.chkOption.Visibility = Visibility.Collapsed;
		}
		else
		{
			vInputBox3.chkOption.Visibility = Visibility.Visible;
			vInputBox3.chkOption.Content = checkbox_title;
		}
		bool? flag = vInputBox3.ShowDialog();
		flag = flag;
		if (flag == true)
		{
			result = vInputBox2.result_text;
			clsSYS_VAR.SYS_Dialog_Result_Boolean_1 = vInputBox2.result_checkbox;
		}
		vInputBox3 = null;
		return result;
	}

	public static object WPF_Get_Date(string form_title, string message, DateTime default_value)
	{
		vSelect_Date vSelect_Date2 = new vSelect_Date();
		vSelect_Date vSelect_Date3 = vSelect_Date2;
		vSelect_Date3.lblForm_Title.Text = form_title;
		vSelect_Date3.grpMain.Header = message;
		vSelect_Date3.dpSDate.SelectedDate = default_value;
		bool? flag = vSelect_Date3.ShowDialog();
		flag = flag;
		if (flag != true)
		{
			return null;
		}
		DateTime result = vSelect_Date3.result;
		vSelect_Date3 = null;
		return result;
	}

	public static void WPF_MsgBox_Thongbao(string form_massage, string form_title = "")
	{
		vMessageBox vMessageBox2 = new vMessageBox();
		vMessageBox vMessageBox3 = vMessageBox2;
		if (Operators.CompareString(form_title, "", TextCompare: false) == 0)
		{
			form_title = Conversions.ToString(vMessageBox2.Resources[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32274)]);
		}
		vMessageBox3.lblForm_Title.Text = form_title;
		vMessageBox3.txtMessage.Text = form_massage;
		vMessageBox3.butYes.Content = RuntimeHelpers.GetObjectValue(vMessageBox2.Resources[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32292)]);
		vMessageBox3.butCancel.Visibility = Visibility.Collapsed;
		vMessageBox3.butNo.Visibility = Visibility.Collapsed;
		vMessageBox3.ShowDialog();
		vMessageBox3.Focus();
		vMessageBox3 = null;
	}

	public static void WPF_MsgBox_Error(string form_massage, string form_title = "")
	{
		vMessageBox vMessageBox2 = new vMessageBox();
		vMessageBox vMessageBox3 = vMessageBox2;
		if (Operators.CompareString(form_title, "", TextCompare: false) == 0)
		{
			form_title = Conversions.ToString(vMessageBox2.Resources[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32274)]);
		}
		vMessageBox3.imgMain.Source = new BitmapImage(new Uri(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32300), UriKind.Relative));
		vMessageBox3.lblForm_Title.Text = form_title;
		vMessageBox3.txtMessage.Text = form_massage;
		vMessageBox3.butYes.Content = RuntimeHelpers.GetObjectValue(vMessageBox2.Resources[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32292)]);
		vMessageBox3.butCancel.Visibility = Visibility.Collapsed;
		vMessageBox3.butNo.Visibility = Visibility.Collapsed;
		vMessageBox3.ShowDialog();
		vMessageBox3 = null;
	}

	public static ENUM_Dialog_Result WPF_MsgBox_Confirm(string form_massage, bool isYesNoCancel = false)
	{
		vMessageBox vMessageBox2 = new vMessageBox();
		vMessageBox vMessageBox3 = vMessageBox2;
		vMessageBox3.imgMain.Source = new BitmapImage(new Uri(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32406), UriKind.Relative));
		vMessageBox3.lblForm_Title.Text = Conversions.ToString(vMessageBox2.Resources[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32514)]);
		vMessageBox3.txtMessage.Text = form_massage;
		vMessageBox3.butYes.Content = RuntimeHelpers.GetObjectValue(vMessageBox2.Resources[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32532)]);
		if (!isYesNoCancel)
		{
			vMessageBox3.butNo.Visibility = Visibility.Collapsed;
		}
		if (!vMessageBox3.ShowDialog() != true)
		{
			vMessageBox3 = null;
			return vMessageBox2.result;
		}
		return ENUM_Dialog_Result.Cancel;
	}

	public static void WPF_Select_Combo_by_Item(ComboBox cboCombo, string xItem)
	{
		checked
		{
			int num = cboCombo.Items.Count - 1;
			int num2 = 0;
			while (true)
			{
				if (num2 <= num)
				{
					if (Operators.ConditionalCompareObjectEqual(cboCombo.Items[num2], xItem, TextCompare: false))
					{
						break;
					}
					num2++;
					continue;
				}
				return;
			}
			cboCombo.SelectedIndex = num2;
		}
	}

	public static void WPF_Relist_Array_to_Combo(ComboBox xobject, ArrayList xArray, string default_value = "")
	{
		xobject.Items.Clear();
		foreach (object item in xArray)
		{
			string newItem = Conversions.ToString(item);
			xobject.Items.Add(newItem);
		}
		try
		{
			xobject.SelectedIndex = 0;
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
		if (Operators.CompareString(default_value, "", TextCompare: false) != 0)
		{
			WPF_Select_Combo_by_Item(xobject, default_value);
		}
	}

	public static void WPF_Relist_Array_to_Combo(ComboBox xobject, List<string> xList, string default_value = "")
	{
		xobject.Items.Clear();
		foreach (string x in xList)
		{
			xobject.Items.Add(x);
		}
		try
		{
			xobject.SelectedIndex = 0;
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
		if (Operators.CompareString(default_value, "", TextCompare: false) != 0)
		{
			WPF_Select_Combo_by_Item(xobject, default_value);
		}
	}

	public static void WPF_Relist_Array_to_ListBox(ListBox xobject, ArrayList xArray, ArrayList default_value)
	{
		clsSYS_VAR.SYS_Load_File_Status = true;
		xobject.Items.Clear();
		foreach (object item in xArray)
		{
			string newItem = Conversions.ToString(item);
			xobject.Items.Add(newItem);
		}
		if (default_value.Count > 0)
		{
			foreach (object item2 in default_value)
			{
				string value = Conversions.ToString(item2);
				xobject.SelectedItems.Add(value);
			}
		}
		clsSYS_VAR.SYS_Load_File_Status = false;
	}

	public static void WPF_Relist_Array_to_ListBox(ListBox xobject, List<string> xlist, List<string> default_value)
	{
		clsSYS_VAR.SYS_Load_File_Status = true;
		xobject.Items.Clear();
		foreach (string item in xlist)
		{
			xobject.Items.Add(item);
		}
		if (default_value.Count > 0)
		{
			foreach (string item2 in default_value)
			{
				xobject.SelectedItems.Add(item2);
			}
		}
		clsSYS_VAR.SYS_Load_File_Status = false;
	}

	public static Window WPF_Get_MainWindow()
	{
		foreach (Window window in Application.Current.Windows)
		{
			if (Operators.CompareString(window.Name, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32542), TextCompare: false) == 0)
			{
				return window;
			}
		}
		return null;
	}

	public static Window WPF_Get_Window_byName(string name)
	{
		foreach (Window window in Application.Current.Windows)
		{
			if (Operators.CompareString(window.Name, name, TextCompare: false) == 0)
			{
				return window;
			}
		}
		return null;
	}

	public static string WPF_Get_Select_from_Combo(string dialog_title, string inside_title, ArrayList xArray, string default_value, bool is_disable = false)
	{
		string result = "";
		vSelectCombo vSelectCombo2 = new vSelectCombo();
		vSelectCombo vSelectCombo3 = vSelectCombo2;
		vSelectCombo3.lblForm_Title.Text = dialog_title;
		vSelectCombo3.grpMain.Header = inside_title;
		vSelectCombo3.cboSelect.Items.Clear();
		foreach (object item in xArray)
		{
			string newItem = Conversions.ToString(item);
			vSelectCombo3.cboSelect.Items.Add(newItem);
		}
		vSelectCombo3.cboSelect.IsEnabled = !is_disable;
		if (vSelectCombo3.cboSelect.Items.Count > 0)
		{
			vSelectCombo3.cboSelect.SelectedIndex = 0;
		}
		WPF_Select_Combo_by_Item(vSelectCombo3.cboSelect, default_value);
		bool? flag = vSelectCombo3.ShowDialog();
		flag = flag;
		if (flag == true)
		{
			result = clsSYS_VAR.SYS_Dialog_Result_String_1;
		}
		vSelectCombo3 = null;
		return result;
	}

	public static ArrayList WPF_Get_Select_from_CheckListBox(ArrayList source_array, ArrayList selected_items, string form_title = "", string form_content = "", bool isMutiSelect = true)
	{
		MainViewModel.vmMain.List_Of_String.Clear();
		foreach (object item2 in source_array)
		{
			string item = Conversions.ToString(item2);
			MainViewModel.vmMain.List_Of_String.Add(item);
		}
		vSelect_CheckList vSelect_CheckList2 = new vSelect_CheckList();
		vSelect_CheckList vSelect_CheckList3 = vSelect_CheckList2;
		if (Operators.CompareString(form_title, "", TextCompare: false) != 0)
		{
			vSelect_CheckList3.lblForm_Title.Text = form_title;
		}
		foreach (object selected_item in selected_items)
		{
			string value = Conversions.ToString(selected_item);
			vSelect_CheckList3.ListCheckbox.SelectedItems.Add(value);
		}
		if (Operators.CompareString(form_content, "", TextCompare: false) != 0)
		{
			vSelect_CheckList3.lblContent.Text = form_content;
		}
		else
		{
			vSelect_CheckList3.lblContent.Visibility = Visibility.Collapsed;
		}
		if (!isMutiSelect)
		{
			vSelect_CheckList3.ListCheckbox.SelectionMode = SelectionMode.Single;
			vSelect_CheckList3.butSelect_All.Visibility = Visibility.Collapsed;
		}
		if (!vSelect_CheckList3.ShowDialog() == true)
		{
			return null;
		}
		vSelect_CheckList3 = null;
		return vSelect_CheckList2.result;
	}

	public static void WPF_ListCheckBox_SelectAll(ListView lstObject)
	{
		foreach (object item in (IEnumerable)lstObject.Items)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(item);
			lstObject.SelectedItems.Add(RuntimeHelpers.GetObjectValue(objectValue));
		}
	}

	public static void WPF_ListCheckBox_SelectClear(ListView lstObject)
	{
		lstObject.SelectedItems.Clear();
	}

	public static void WPF_Show_Taskbar_Notis(string message_title, string message_content)
	{
		vNotification vNotification2 = new vNotification(clsSYS_VAR.SYS_REG_Soft_Name, message_title, message_content);
		vNotification2.Show();
	}

	public static ArrayList WPF_Get_Select_User(clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Array user_array, ArrayList selected_ids, string form_title, string text_hint = "")
	{
		vSelect_User vSelect_User2 = new vSelect_User(user_array, selected_ids);
		vSelect_User vSelect_User3 = vSelect_User2;
		vSelect_User3.lblForm_Title.Text = form_title;
		if (Operators.CompareString(text_hint, "", TextCompare: false) == 0)
		{
			vSelect_User3.isWithName = false;
			vSelect_User3.gridName.Visibility = Visibility.Collapsed;
		}
		else
		{
			vSelect_User3.isWithName = true;
			vSelect_User3.lblTextHint.Text = text_hint;
		}
		if (!vSelect_User3.ShowDialog() != true)
		{
			vSelect_User3 = null;
			clsSYS_VAR.SYS_Dialog_Result_String_1 = vSelect_User2.result_name;
			return vSelect_User2.result_selected_ids;
		}
		return new ArrayList();
	}

	public static clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object WPF_Get_Select_SoftVersion()
	{
		clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object result = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
		ArrayList arrayList = clsFunc_Net.Http_API_Get_Soft_List();
		if (arrayList.Count == 0)
		{
			WPF_MsgBox_Error(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32622));
			return result;
		}
		vSelect_Version vSelect_Version2 = new vSelect_Version(arrayList);
		vSelect_Version vSelect_Version3 = vSelect_Version2;
		if (!vSelect_Version3.ShowDialog() != true)
		{
			vSelect_Version3 = null;
			return vSelect_Version2.result;
		}
		return null;
	}

	public static clsSYS_TYPE.STR_BAR_INFO WPF_Get_Select_Bar(clsSYS_TYPE.STR_BAR_INFO default_value, bool isWith_ApplyToAll = false)
	{
		Helper_KCSConfig.File_Load_KCS_Config();
		vSelect_Rebar vSelect_Rebar2 = new vSelect_Rebar();
		vSelect_Rebar vSelect_Rebar3 = vSelect_Rebar2;
		WPF_Relist_Array_to_Combo(vSelect_Rebar3.cboFi, clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, Conversions.ToString(default_value.Fi));
		if (default_value.A == 0)
		{
			vSelect_Rebar3.lblInfo.Text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32718);
			vSelect_Rebar3.txtN_A.Text = Conversions.ToString(default_value.N);
			vSelect_Rebar3.isForA = false;
		}
		else
		{
			vSelect_Rebar3.lblInfo.Text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32738);
			vSelect_Rebar3.txtN_A.Text = Conversions.ToString(default_value.A);
			vSelect_Rebar3.isForA = true;
		}
		if (!isWith_ApplyToAll)
		{
			vSelect_Rebar3.chkApply_to_All.Visibility = Visibility.Hidden;
		}
		else
		{
			vSelect_Rebar3.chkApply_to_All.Visibility = Visibility.Visible;
		}
		if (!vSelect_Rebar3.ShowDialog() == true)
		{
			return default_value.Get_Null();
		}
		vSelect_Rebar3 = null;
		clsSYS_VAR.SYS_Dialog_Result_Boolean = vSelect_Rebar2.isApplyToAll;
		return vSelect_Rebar2.result;
	}

	public static decimal WPF_FontsizeToMM(decimal fontsize)
	{
		double num = 96.0;
		decimal value = new decimal(SystemParameters.PrimaryScreenWidth / SystemParameters.WorkArea.Width);
		num *= Convert.ToDouble(value);
		return new decimal(Convert.ToDouble(fontsize) * 25.4 / num);
	}

	public static clsSYS_TYPE.cSTR_Point WPF_Get_Image_Size(string imagePath)
	{
		BitmapImage bitmapImage = new BitmapImage(new Uri(imagePath));
		return new clsSYS_TYPE.cSTR_Point(new decimal(bitmapImage.PixelWidth), new decimal(bitmapImage.PixelHeight));
	}

	public static void WPF_Set_AttachToMainWindow(Window frm)
	{
		IntPtr handle = new WindowInteropHelper(Application.Current.MainWindow).Handle;
		new WindowInteropHelper(frm).Owner = handle;
	}

	public static void WPF_Show_Image(string imgPath)
	{
		vShow_Image vShow_Image2 = new vShow_Image();
		vShow_Image vShow_Image3 = vShow_Image2;
		vShow_Image3.imgMain.Source = new BitmapImage(new Uri(imgPath, UriKind.Absolute));
		vShow_Image3.ShowDialog();
		vShow_Image3 = null;
	}

	static clsFunc()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool xminnX6rMjbNfHQ376kP()
	{
		return tvvati6rAG5R2clQHyGk == null;
	}

	internal static clsFunc xNwmK06rJqrDBbirAGEW()
	{
		return tvvati6rAG5R2clQHyGk;
	}
}
