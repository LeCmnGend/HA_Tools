using System;
using System.Collections;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.WindowsAPICodePack.Dialogs;
using SbudETorNaD1NcbNFmu;
using GeneratedNamespace_0024;
using TEgiIpq4XelSMI4I2c7;
using GeneratedNamespace_0032;
using GeneratedNamespace_0041;
using GeneratedNamespace_0081;

namespace kcs_common;

public class clsFunc
{
	[SpecialName]
	private static Random _0024STATIC_0024Get_Random_Integer_002402888_0024Generator;

	[SpecialName]
	private static StaticLocalInitFlag _0024STATIC_0024Get_Random_Integer_002402888_0024Generator_0024Init;

	internal static clsFunc amdZqP6eBllrpL3gv1ZP;

	public clsFunc()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static byte[] encryptData(string data)
	{
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		return mD5CryptoServiceProvider.ComputeHash(uTF8Encoding.GetBytes(data));
	}

	public static string md5(string data)
	{
		return BitConverter.ToString(encryptData(data)).Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4462), "").ToLower();
	}

	public static object Return_Input_Number(string xText, decimal Default_Value)
	{
		while (true)
		{
			string text = Interaction.InputBox(xText, xText, Conversions.ToString(Default_Value));
			if (Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				break;
			}
			if (!Versioned.IsNumeric(text) || Conversions.ToDouble(text) < 0.0)
			{
				MsgBox_Thong_bao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24648));
				continue;
			}
			return text;
		}
		return -1;
	}

	public static object Return_Input_Number_LonHon0(string xText, decimal Default_Value)
	{
		while (true)
		{
			string text = Interaction.InputBox(xText, xText, Conversions.ToString(Default_Value));
			if (Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				break;
			}
			if (!Versioned.IsNumeric(text))
			{
				MsgBox_Thong_bao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24702));
				continue;
			}
			if (Conversions.ToDouble(text) <= 0.0)
			{
				MsgBox_Thong_bao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24702));
				continue;
			}
			return text;
		}
		return -1;
	}

	public static string Return_Input_String(string xTitle1, string xTitle2)
	{
		return Interaction.InputBox(xTitle1, xTitle2);
	}

	public static string Get_Select_Path()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		CommonOpenFileDialog val = new CommonOpenFileDialog();
		val.IsFolderPicker = true;
		if ((int)((CommonFileDialog)val).ShowDialog() == 2)
		{
			return "";
		}
		return ((CommonFileDialog)val).FileName;
	}

	public static int Return_ViewMode_ID_by_Text(string xText)
	{
		switch (_003CPrivateImplementationDetails_003E_007B242467CC_002D05D7_002DB056_002D958D_002DF4470D4BDE9E_007D.ComputeStringHash(xText))
		{
		case 3055458886u:
			if (Operators.CompareString(xText, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24918), TextCompare: false) == 0)
			{
				return 34;
			}
			break;
		case 2980943676u:
			if (Operators.CompareString(xText, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25170), TextCompare: false) == 0)
			{
				return 91;
			}
			break;
		case 2677698527u:
			if (Operators.CompareString(xText, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25088), TextCompare: false) == 0)
			{
				return 51;
			}
			break;
		case 653056013u:
			if (Operators.CompareString(xText, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25012), TextCompare: false) == 0)
			{
				return 39;
			}
			break;
		case 522125685u:
			if (Operators.CompareString(xText, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24968), TextCompare: false) == 0)
			{
				return 35;
			}
			break;
		case 309538937u:
			if (Operators.CompareString(xText, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24886), TextCompare: false) == 0)
			{
				return 33;
			}
			break;
		case 3786777335u:
			if (Operators.CompareString(xText, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24782), TextCompare: false) == 0)
			{
				return 21;
			}
			break;
		case 3570743259u:
			if (Operators.CompareString(xText, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25126), TextCompare: false) == 0)
			{
				return 81;
			}
			break;
		case 3279091530u:
			if (Operators.CompareString(xText, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24846), TextCompare: false) == 0)
			{
				return 32;
			}
			break;
		case 4003256342u:
			if (Operators.CompareString(xText, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24810), TextCompare: false) == 0)
			{
				return 31;
			}
			break;
		case 3873916834u:
			if (Operators.CompareString(xText, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24754), TextCompare: false) == 0)
			{
				return 11;
			}
			break;
		case 3835428841u:
			if (Operators.CompareString(xText, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25056), TextCompare: false) == 0)
			{
				return 41;
			}
			break;
		}
		int result = default;
		return result;
	}

	public static string Return_ViewMode_Text_by_ID(int xID)
	{
		string result = "";
		switch (xID)
		{
		case 31:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24810);
			break;
		case 32:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24846);
			break;
		case 33:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24886);
			break;
		case 34:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24918);
			break;
		case 35:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24968);
			break;
		case 39:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25012);
			break;
		case 41:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25056);
			break;
		case 21:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24782);
			break;
		case 11:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24754);
			break;
		case 91:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25170);
			break;
		case 81:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25126);
			break;
		case 51:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25088);
			break;
		}
		return result;
	}

	public static void Trao_Doi_Gia_Tri(ref object Value_1, ref object Value_2)
	{
		object objectValue = RuntimeHelpers.GetObjectValue(Value_1);
		Value_1 = RuntimeHelpers.GetObjectValue(Value_2);
		Value_2 = RuntimeHelpers.GetObjectValue(objectValue);
	}

	public static decimal Return_Max_Value_withSign(decimal Value_1, decimal Value_2)
	{
		decimal result = Value_1;
		if (decimal.Compare(Math.Abs(Value_1), Math.Abs(Value_2)) < 0)
		{
			result = Value_2;
		}
		return result;
	}

	public static void MsgBox_Error(string xText)
	{
		Interaction.MsgBox(xText, MsgBoxStyle.Critical, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25194));
	}

	public static void MsgBox_Thong_bao(string xText)
	{
		Interaction.MsgBox(xText, MsgBoxStyle.Information, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25194));
	}

	public static MsgBoxResult MsgBox_Confirm(string xText)
	{
		return Interaction.MsgBox(xText, MsgBoxStyle.OkCancel | MsgBoxStyle.Question, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25218));
	}

	public static void Form_Select_Combo_by_Item(ComboBox cboCombo, string tItem)
	{
		checked
		{
			int num = cboCombo.Items.Count - 1;
			int num2 = 0;
			while (true)
			{
				if (num2 <= num)
				{
					if (Operators.ConditionalCompareObjectEqual(cboCombo.Items[num2], tItem, TextCompare: false))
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

	public static ArrayList Return_ValueArray_from_StringEqu(string xText)
	{
		return GeneratedType_0103.w0bBC5yFj0(xText);
	}

	public static string Return_StringEqu_from_ValueArray(ArrayList xArray)
	{
		return GeneratedType_0100.jBWY9kVra0(xArray);
	}

	public static string Get_Select_from_Combo(ArrayList xArray, string default_value, string dialog_title, string inside_title, bool is_disable = false)
	{
		string result = "";
		frmSelect_Combo frmSelect_Combo2 = new frmSelect_Combo();
		frmSelect_Combo frmSelect_Combo3 = frmSelect_Combo2;
		frmSelect_Combo3.Text = dialog_title;
		frmSelect_Combo3.grpInside.Text = inside_title;
		frmSelect_Combo3.cboSelect.Items.Clear();
		foreach (object item2 in xArray)
		{
			string item = Conversions.ToString(item2);
			frmSelect_Combo3.cboSelect.Items.Add(item);
		}
		frmSelect_Combo3.cboSelect.Enabled = !is_disable;
		if (frmSelect_Combo3.cboSelect.Items.Count > 0)
		{
			frmSelect_Combo3.cboSelect.SelectedIndex = 0;
		}
		Form_Select_Combo_by_Item(frmSelect_Combo3.cboSelect, default_value);
		if (frmSelect_Combo3.ShowDialog() == DialogResult.OK)
		{
			result = clsSYS_VAR.SYS_Dialog_Result_String_1;
		}
		frmSelect_Combo3 = null;
		return result;
	}

	public static void Form_Select_ToolStripCombo_by_Item(ToolStripComboBox cboCombo, string tItem)
	{
		checked
		{
			int num = cboCombo.Items.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				if (Operators.ConditionalCompareObjectEqual(cboCombo.Items[i], tItem, TextCompare: false))
				{
					cboCombo.SelectedIndex = i;
					break;
				}
			}
		}
	}

	public static void Form_CheckList_CheckAll(CheckedListBox lstCheck)
	{
		int count = lstCheck.Items.Count;
		checked
		{
			for (int i = 1; i <= count; i++)
			{
				lstCheck.SetItemChecked(i - 1, value: true);
			}
		}
	}

	public static void Form_CheckList_UnCheckAll(CheckedListBox lstCheck)
	{
		int count = lstCheck.Items.Count;
		checked
		{
			for (int i = 1; i <= count; i++)
			{
				lstCheck.SetItemChecked(i - 1, value: false);
			}
		}
	}

	public static void Form_CheckList_Check_Item_In_Array(CheckedListBox lstCheck, ArrayList xArray)
	{
		int count = lstCheck.Items.Count;
		checked
		{
			for (int i = 1; i <= count; i++)
			{
				string value = Conversions.ToString(lstCheck.Items[i - 1]);
				if (xArray.IndexOf(value) < 0)
				{
					lstCheck.SetItemChecked(i - 1, value: false);
				}
				else
				{
					lstCheck.SetItemChecked(i - 1, value: true);
				}
			}
		}
	}

	public static ArrayList Select_from_CheckList(ArrayList FromArray, string Title = "Chọn danh sách")
	{
		ArrayList arrayList = new ArrayList();
		frmSelect_CheckList frmSelect_CheckList2 = new frmSelect_CheckList();
		frmSelect_CheckList2.Text = Title;
		frmSelect_CheckList frmSelect_CheckList3 = frmSelect_CheckList2;
		Relist_Array_to_List(frmSelect_CheckList3.lstCOMB, FromArray);
		Form_CheckList_CheckAll(frmSelect_CheckList3.lstCOMB);
		if (frmSelect_CheckList3.ShowDialog() == DialogResult.OK)
		{
			arrayList.AddRange(clsSYS_VAR.SYS_Dialog_Result_Array_1);
		}
		frmSelect_CheckList3 = null;
		return arrayList;
	}

	public static string Return_Version_v2()
	{
		string text = "";
		string text2 = "";
		string result;
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(Return_App_Path());
			FileInfo[] files = directoryInfo.GetFiles();
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				string name = fileInfo.Name;
				if (Operators.CompareString(Strings.Right(name, 3), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4440), TextCompare: false) == 0)
				{
					text2 = name;
				}
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = "";
			ProjectData.ClearProjectError();
			goto IL_0162;
		}
		try
		{
			string[] array2 = text2.Split('.');
			string text3 = array2[0];
			string[] array3 = text3.Split('_');
			text3 = array3[checked(array3.Count() - 1)];
			if ((Strings.Len(text3) == 8) & Versioned.IsNumeric(text3))
			{
				text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4450);
				text += Strings.Left(text3, 4);
				text += LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4456);
				text += Strings.Mid(text3, 5, 2);
				text += LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4456);
				text += Strings.Right(text3, 2);
			}
			else
			{
				text = "";
			}
		}
		catch (Exception projectError2)
		{
			ProjectData.SetProjectError(projectError2);
			text = "";
			ProjectData.ClearProjectError();
		}
		result = text;
		goto IL_0162;
		IL_0162:
		return result;
	}

	public static string Return_Version_format(string version)
	{
		if (!((Strings.Len(version) == 8) & Versioned.IsNumeric(version)))
		{
			return version;
		}
		string text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4450);
		text += Strings.Left(version, 4);
		text += LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4456);
		text += Strings.Mid(version, 5, 2);
		text += LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4456);
		return text + Strings.Right(version, 2);
	}

	public static string Get_Soft_Current_Setup_Version(string soft_name)
	{
		string text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25240) + soft_name;
		if (!Directory.Exists(text))
		{
			return "";
		}
		string text2 = Get_File_In_Folder_Kui(text);
		if (Operators.CompareString(text2, "", TextCompare: false) == 0)
		{
			return "";
		}
		string text3 = Strings.Right(text2, 12);
		return text3.Split('.')[0];
	}

	public static string Get_File_In_Folder_Kui(string xFolder)
	{
		string result = "";
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(xFolder);
			FileInfo[] files = directoryInfo.GetFiles();
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				string name = fileInfo.Name;
				if (Operators.CompareString(Strings.Right(name, 3), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4440), TextCompare: false) == 0)
				{
					result = name;
				}
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static int Get_File_Total_Line(string File_name)
	{
		int result = default;
		try
		{
			result = File.ReadAllLines(File_name).Length;
			return result;
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static void Return_Value_from_Array(string[] xText, ref int xIndex, ref object Return_Value)
	{
		checked
		{
			xIndex++;
			Return_Value = xText[xIndex];
		}
	}

	public static void Return_Value_from_Array_Integer(string[] xText, ref int xIndex, ref object Return_Value)
	{
		checked
		{
			xIndex++;
			Return_Value = RuntimeHelpers.GetObjectValue(Conversion.Int(xText[xIndex]));
		}
	}

	public static string Return_App_Path()
	{
		string location = Assembly.GetExecutingAssembly().Location;
		location = Path.GetDirectoryName(location);
		if (Operators.CompareString(Strings.Right(location, 1), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10056), TextCompare: false) != 0)
		{
			location += LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10056);
		}
		return location;
	}

	public static string Get_Documents_Path()
	{
		string text = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
		if (Operators.CompareString(Strings.Right(text, 1), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10056), TextCompare: false) != 0)
		{
			text += LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10056);
		}
		return text;
	}

	public string Return_Temp_Path()
	{
		string text = Path.GetTempPath();
		if (Operators.CompareString(Strings.Right(text, 1), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10056), TextCompare: false) != 0)
		{
			text += LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10056);
		}
		return text;
	}

	public static string Return_Path_Fixed(object tPath)
	{
		string text = "";
		int num = Strings.Len(RuntimeHelpers.GetObjectValue(tPath));
		for (int i = 1; i <= num; i = checked(i + 1))
		{
			string text2 = Strings.Mid(Conversions.ToString(tPath), i, 1);
			text = ((Operators.CompareString(text2, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10050), TextCompare: false) == 0 || Operators.CompareString(text2, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4486), TextCompare: false) == 0 || Operators.CompareString(text2, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10068), TextCompare: false) == 0 || Operators.CompareString(text2, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10074), TextCompare: false) == 0 || Operators.CompareString(text2, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10080), TextCompare: false) == 0 || Operators.CompareString(text2, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10086), TextCompare: false) == 0) ? (text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25272)) : (text + text2));
		}
		return text;
	}

	public static void SHOW_PROGRESS_EX(ref ProgressBar progress1, int i, int n)
	{
		try
		{
			progress1.Maximum = n;
			progress1.Value = i;
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
	}

	public static void Panel_Add_Content(Panel myPanel, UserControl frm)
	{
		try
		{
			myPanel.Controls.Clear();
			UserControl userControl = new UserControl();
			userControl = frm;
			myPanel.Controls.Add(frm);
			userControl.Dock = DockStyle.Fill;
			userControl.BringToFront();
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
	}

	public static void Panel_Clear_Content(Panel myPanel)
	{
		myPanel.Controls.Clear();
	}

	public static void Relist_Array_to_Combo(ComboBox cbo, ArrayList xArray)
	{
		cbo.Items.Clear();
		foreach (object item2 in xArray)
		{
			string item = Conversions.ToString(item2);
			cbo.Items.Add(item);
		}
		try
		{
			cbo.SelectedIndex = 0;
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
	}

	public static void Relist_Array_to_List(ListBox cbo, ArrayList xArray)
	{
		cbo.Items.Clear();
		foreach (object item2 in xArray)
		{
			string item = Conversions.ToString(item2);
			cbo.Items.Add(item);
		}
		try
		{
			cbo.SelectedIndex = 0;
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
	}

	public static string KCS_GopText(string[] xText, string symbol)
	{
		string text = "";
		if (xText.Length <= 1)
		{
			return "";
		}
		text = xText[1];
		checked
		{
			if (xText.Length > 2)
			{
				int num = xText.Length - 1;
				for (int i = 2; i <= num; i++)
				{
					text = text + symbol + xText[i];
				}
			}
			return text;
		}
	}

	public static int Return_App_ModulID_by_FullSoftID(string Soft_ID)
	{
		int result = default;
		try
		{
			result = Conversions.ToInteger(Strings.Right(Soft_ID, 2));
			return result;
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static string ArrayToString(ArrayList xArray, string Symbol)
	{
		if (xArray.Count == 0)
		{
			return "";
		}
		string text = Conversions.ToString(xArray[0]);
		checked
		{
			int num = xArray.Count - 1;
			for (int i = 1; i <= num; i++)
			{
				text = Conversions.ToString(Operators.ConcatenateObject(text + Symbol, xArray[i]));
			}
			return text;
		}
	}

	public static ArrayList StringToArray_String(string xXau, string Symbol)
	{
		ArrayList arrayList = new ArrayList();
		if (Operators.CompareString(xXau, "", TextCompare: false) == 0)
		{
			return arrayList;
		}
		try
		{
			string[] array = xXau.Split(Conversions.ToChar(Symbol));
			string[] array2 = array;
			foreach (string value in array2)
			{
				arrayList.Add(value);
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
		return arrayList;
	}

	public static ArrayList StringToArray_Integer(string xXau, string Symbol)
	{
		ArrayList arrayList = new ArrayList();
		if (Operators.CompareString(xXau, "", TextCompare: false) != 0)
		{
			try
			{
				string[] array = xXau.Split(Conversions.ToChar(Symbol));
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i = checked(i + 1))
				{
					int num = Conversions.ToInteger(array2[i]);
					arrayList.Add(num);
				}
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
			return arrayList;
		}
		return arrayList;
	}

	public static string Get_Open_File_Dialog(string file_title, string file_ext, bool isMultiSelect = false)
	{
		if (Operators.CompareString(file_ext, "", TextCompare: false) == 0)
		{
			file_ext = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25278);
		}
		ArrayList arrayList = GeneratedType_0100.fcuYtAL2JY(file_ext, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5788));
		file_ext = Conversions.ToString(Operators.ConcatenateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25288), arrayList[0]));
		checked
		{
			int num = arrayList.Count - 1;
			for (int i = 1; i <= num; i++)
			{
				file_ext = Conversions.ToString(Operators.ConcatenateObject(file_ext, Operators.ConcatenateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25296), arrayList[i])));
			}
			OpenFileDialog openFileDialog = new OpenFileDialog();
			OpenFileDialog openFileDialog2 = openFileDialog;
			openFileDialog2.RestoreDirectory = true;
			openFileDialog2.Filter = file_title + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25306) + file_ext;
			openFileDialog2.FileName = "";
			openFileDialog2.Multiselect = isMultiSelect;
			if (openFileDialog2.ShowDialog() != DialogResult.Cancel)
			{
				if (isMultiSelect)
				{
					ArrayList arrayList2 = new ArrayList();
					string[] fileNames = openFileDialog2.FileNames;
					foreach (string value in fileNames)
					{
						arrayList2.Add(value);
					}
					return clsKCS_DATA_Tag_v2.DataTag_UniversalArray_to_String(arrayList2);
				}
				return openFileDialog2.FileName;
			}
			return "";
		}
	}

	public static string Get_Save_File_Dialog(string file_title, string file_ext, string file_name = "")
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		SaveFileDialog saveFileDialog2 = saveFileDialog;
		saveFileDialog2.RestoreDirectory = true;
		saveFileDialog2.Filter = file_title + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25306) + file_ext;
		saveFileDialog2.FileName = file_name;
		if (saveFileDialog2.ShowDialog() == DialogResult.Cancel)
		{
			return "";
		}
		return saveFileDialog2.FileName;
	}

	public static string Get_Filename_from_link(string link)
	{
		string[] array = link.Split('/');
		if (array.Length <= 0)
		{
			return "";
		}
		return array[checked(array.Length - 1)];
	}

	public static string Fix_Filename_with_Path(string file_path, string file_name)
	{
		if (!File.Exists(file_path + file_name))
		{
			return file_name;
		}
		string extension = Path.GetExtension(file_name);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file_name);
		int num = 1;
		string text = "";
		text = file_path + fileNameWithoutExtension + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25314) + Conversions.ToString(1) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4480) + extension;
		while (File.Exists(text))
		{
			num = checked(num + 1);
			text = file_path + fileNameWithoutExtension + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25314) + Conversions.ToString(num) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4480) + extension;
		}
		return fileNameWithoutExtension + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25314) + Conversions.ToString(num) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4480) + extension;
	}

	public static long Get_FileSize(string file_path)
	{
		return new FileInfo(file_path).Length;
	}

	public static string Get_FileSize_HumanLook(int filesize)
	{
		string[] array = new string[5]
		{
			LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25322),
			LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25336),
			LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25344),
			LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25352),
			LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25360)
		};
		double num = filesize;
		int num2 = 0;
		checked
		{
			while (num >= 1024.0 && num2 < array.Length - 1)
			{
				num2++;
				num /= 1024.0;
			}
			return string.Format(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25368), num, array[num2]);
		}
	}

	public static string Get_Input_String(string xShowText, string xTitle, string xText_Value = "")
	{
		string text = "";
		return Interaction.InputBox(xShowText, xTitle, xText_Value);
	}

	public static string Get_DateTime_HumanLook(DateTime day, bool isWithTime = false)
	{
		DateTime now = DateTime.Now;
		string text;
		if ((DateTime.Compare(day.Date, now.Date) == 0) & (day.Month == now.Month) & (day.Year == now.Year))
		{
			text = day.ToString(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9734));
		}
		else
		{
			double totalDays = now.Date.Subtract(day.Date).TotalDays;
			if (totalDays == 1.0)
			{
				text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9748);
				if (isWithTime)
				{
					text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9528) + day.ToString(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9734));
				}
			}
			else if (!(totalDays < 30.0))
			{
				text = day.ToString(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9792));
				if (isWithTime)
				{
					text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9528) + day.ToString(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9734));
				}
			}
			else
			{
				text = Conversions.ToString(totalDays) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9766);
				if (isWithTime)
				{
					text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9528) + day.ToString(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9734));
				}
			}
		}
		return text;
	}

	public static void Show_File_in_Explore(string file_path)
	{
		try
		{
			Process.Start(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25396), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25424) + file_path);
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
	}

	public static void Process_GoLink(string xurl)
	{
		try
		{
			Process.Start(xurl);
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
	}

	public static bool Create_File_with_Text(string file_name, string xText)
	{
		bool result;
		if (File.Exists(file_name))
		{
			try
			{
				File.Delete(file_name);
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				result = false;
				ProjectData.ClearProjectError();
				goto IL_0042;
			}
		}
		StreamWriter streamWriter = new StreamWriter(file_name, append: true, Encoding.UTF8);
		streamWriter.WriteLine(xText);
		streamWriter.Close();
		result = true;
		goto IL_0042;
		IL_0042:
		return result;
	}

	public static void Check_Folder_Exits_And_Create(string xPath)
	{
		if (!Directory.Exists(xPath))
		{
			Directory.CreateDirectory(xPath);
		}
	}

	public static ArrayList Get_Files_in_Folder(string local_path)
	{
		ArrayList arrayList = new ArrayList();
		string[] files = Directory.GetFiles(local_path);
		string[] array = files;
		foreach (string value in array)
		{
			arrayList.Add(value);
		}
		return arrayList;
	}

	public static ArrayList Get_SubFolder_in_Folder(string local_path)
	{
		ArrayList arrayList = new ArrayList();
		string[] directories = Directory.GetDirectories(local_path);
		string[] array = directories;
		foreach (string value in array)
		{
			arrayList.Add(value);
		}
		return arrayList;
	}

	public static void Copy_Folder_Contents(string source_path, string dest_path)
	{
		string[] files = Directory.GetFiles(source_path);
		foreach (string text in files)
		{
			string fileName = Path.GetFileName(text);
			File.Copy(text, dest_path + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10056) + fileName, overwrite: true);
		}
		string[] directories = Directory.GetDirectories(source_path);
		foreach (string text2 in directories)
		{
			string fileName2 = Path.GetFileName(text2);
			string text3 = dest_path + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10056) + fileName2;
			Directory.CreateDirectory(text3);
			Copy_Folder_Contents(text2, text3);
		}
	}

	public static bool Copy_File(string source_file, string dest_path)
	{
		string fileName = Path.GetFileName(source_file);
		bool result;
		try
		{
			File.Copy(source_file, dest_path + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10056) + fileName, overwrite: true);
			result = true;
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static int Get_Random_Integer(int Min, int Max)
	{
		if (_0024STATIC_0024Get_Random_Integer_002402888_0024Generator_0024Init == null)
		{
			Interlocked.CompareExchange(ref _0024STATIC_0024Get_Random_Integer_002402888_0024Generator_0024Init, new StaticLocalInitFlag(), null);
		}
		bool lockTaken = false;
		try
		{
			Monitor.Enter(_0024STATIC_0024Get_Random_Integer_002402888_0024Generator_0024Init, ref lockTaken);
			if (_0024STATIC_0024Get_Random_Integer_002402888_0024Generator_0024Init.State == 0)
			{
				_0024STATIC_0024Get_Random_Integer_002402888_0024Generator_0024Init.State = 2;
				_0024STATIC_0024Get_Random_Integer_002402888_0024Generator = new Random();
			}
			else if (_0024STATIC_0024Get_Random_Integer_002402888_0024Generator_0024Init.State == 2)
			{
				throw new IncompleteInitialization();
			}
		}
		finally
		{
			_0024STATIC_0024Get_Random_Integer_002402888_0024Generator_0024Init.State = 1;
			if (lockTaken)
			{
				Monitor.Exit(_0024STATIC_0024Get_Random_Integer_002402888_0024Generator_0024Init);
			}
		}
		return _0024STATIC_0024Get_Random_Integer_002402888_0024Generator.Next(Min, Max);
	}

	public static string Get_Avatar_Name(string user_name)
	{
		user_name = GeneratedType_0103.QMUBYR6mdQ(user_name);
		string[] array = user_name.Split(' ');
		if (array.Length > 1)
		{
			return checked(Strings.UCase(Strings.Left(array[array.Length - 2], 1)) + Strings.UCase(Strings.Left(array[array.Length - 1], 1)));
		}
		return Strings.UCase(Strings.Left(user_name, 2));
	}

	public static ArrayList Get_ExcelTable_from_Clipboard()
	{
		string text = Clipboard.GetText();
		text = text.Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10030), "");
		string[] array = text.Split('\r');
		string[] source = array[0].Split('\t');
		int num = array.Count();
		int num2 = source.Count();
		checked
		{
			string[,] array2 = new string[num - 1 + 1, num2 - 1 + 1];
			int num3 = array.Count() - 1;
			for (int i = 0; i <= num3; i++)
			{
				string[] array3 = array[i].Split('\t');
				int num4 = array3.Count() - 1;
				for (int j = 0; j <= num4; j++)
				{
					array2[i, j] = array3[j];
				}
			}
			ArrayList arrayList = new ArrayList();
			int num5 = num2 - 1;
			for (int k = 0; k <= num5; k++)
			{
				if (array2[0, k] == null || Operators.CompareString(array2[0, k], "", TextCompare: false) == 0)
				{
					arrayList.Add(k);
				}
			}
			string[,] array4 = new string[num - 1 + 1, num2 - 1 - arrayList.Count + 1];
			int num6 = 0;
			int num7 = num2 - 1;
			for (int l = 0; l <= num7; l++)
			{
				if (!arrayList.Contains(l))
				{
					int num8 = num - 1;
					for (int m = 0; m <= num8; m++)
					{
						array4[m, num6] = array2[m, l];
					}
					num6++;
				}
			}
			num2 -= arrayList.Count;
			ArrayList arrayList2 = new ArrayList();
			int num9 = num - 1;
			for (int n = 0; n <= num9; n++)
			{
				if (array4[n, 0] == null || Operators.CompareString(array4[n, 0], "", TextCompare: false) == 0)
				{
					arrayList2.Add(n);
				}
			}
			string[,] array5 = new string[num - 1 - arrayList2.Count + 1, num2 - 1 + 1];
			num6 = 0;
			int num10 = num - 1;
			for (int num11 = 0; num11 <= num10; num11++)
			{
				if (arrayList2.Contains(num11))
				{
					continue;
				}
				int num12 = num2 - 1;
				for (int num13 = 0; num13 <= num12; num13++)
				{
					if (array4[num11, num13] == null || Operators.CompareString(array4[num11, num13], "", TextCompare: false) == 0)
					{
						array5[num6, num13] = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(16140);
					}
					else
					{
						array5[num6, num13] = array4[num11, num13];
					}
				}
				num6++;
			}
			num -= arrayList2.Count;
			if ((num == 1) & (num2 == 1))
			{
				return null;
			}
			ArrayList arrayList3 = new ArrayList();
			int num14 = num - 1;
			for (int num15 = 0; num15 <= num14; num15++)
			{
				ArrayList arrayList4 = new ArrayList();
				int num16 = num2 - 1;
				for (int num17 = 0; num17 <= num16; num17++)
				{
					arrayList4.Add(array5[num15, num17]);
				}
				arrayList3.Add(arrayList4);
			}
			return arrayList3;
		}
	}

	public static string Get_Config_Folder(string SoftName = "")
	{
		if (Operators.CompareString(SoftName, "", TextCompare: false) == 0)
		{
			SoftName = clsSYS_VAR.SYS_REG_Soft_Name;
		}
		string text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10418) + SoftName;
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10056);
	}

	public static bool Check_File_is_Image(string file_name)
	{
		string item = Strings.LCase(Path.GetExtension(file_name).Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4456), ""));
		return clsSYS_VAR.SYS_Define_ImageExt_Array.Contains(item);
	}

	public static bool Check_Path_isFile_forExitsPath(string local_path)
	{
		bool result;
		try
		{
			FileInfo fileInfo = new FileInfo(local_path);
			_ = fileInfo.Length;
			result = true;
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Array Get_Soft_Versions_List(string soft_name = "")
	{
		if (Operators.CompareString(soft_name, "", TextCompare: false) == 0)
		{
			soft_name = clsSYS_VAR.SYS_REG_Soft_Name_forCheck;
		}
		return clsFunc_Net.Http_Get_Soft_Versions(soft_name);
	}

	public static void Run_SingleUpdate(string soft_version, string soft_name = "")
	{
		if (Operators.CompareString(soft_name, "", TextCompare: false) == 0)
		{
			soft_name = clsSYS_VAR.SYS_REG_Soft_Name_forCheck;
		}
		string args = soft_name + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10062) + soft_version;
		try
		{
			string file_path = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25444);
			Run_A_Program_Ex(file_path, args);
			clsSYS_VAR.SYS_isForceShutDown = true;
			Application.Exit();
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			MsgBox_Error(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25534));
			ProjectData.ClearProjectError();
		}
	}

	public static void Run_A_Program_Ex(string file_path, string args = "")
	{
		Process process = new Process();
		process.StartInfo.FileName = file_path;
		process.StartInfo.WorkingDirectory = Path.GetDirectoryName(file_path);
		process.StartInfo.Arguments = args;
		process.Start();
	}

	public static bool Check_Process_Running(string ProcessName)
	{
		Process[] processesByName = Process.GetProcessesByName(ProcessName);
		if (processesByName.Count() > 0)
		{
			return true;
		}
		return false;
	}

	public static string AutoLabel_Grid(string label)
	{
		string text = "";
		if (Operators.CompareString(label, "", TextCompare: false) == 0)
		{
			return "";
		}
		checked
		{
			if (Strings.Len(label) >= 2)
			{
				string text2 = Strings.Left(label, 1);
				int num = Conversions.ToInteger(Strings.Mid(label, 2));
				int num2 = Strings.Asc(Strings.UCase(text2));
				if (!((num2 >= 65) & (num2 <= 90)))
				{
					goto IL_00b4;
				}
				text = text2 + Conversions.ToString(num + 1);
			}
			else
			{
				int num3 = Strings.Asc(Strings.UCase(label));
				if (!((num3 >= 65) & (num3 <= 90)))
				{
					goto IL_00b4;
				}
				text = Conversions.ToString(Strings.Chr(num3 + 1));
			}
			goto IL_00c7;
		}
		IL_00b4:
		int num4 = Conversions.ToInteger(label);
		text = Conversions.ToString(checked(num4 + 1));
		goto IL_00c7;
		IL_00c7:
		return text;
	}

	public static ArrayList Get_DrawPlan_ScaleArray()
	{
		ArrayList arrayList = new ArrayList();
		arrayList.Add(50);
		arrayList.Add(75);
		arrayList.Add(100);
		arrayList.Add(150);
		arrayList.Add(200);
		arrayList.Add(250);
		arrayList.Add(300);
		return arrayList;
	}

	public static int Return_Snap_Value(decimal X, ArrayList Snap_Array, int Snap_Size, int Grid_Size)
	{
		foreach (object item in Snap_Array)
		{
			int num = Conversions.ToInteger(item);
			if (decimal.Compare(Math.Abs(decimal.Subtract(X, new decimal(num))), new decimal(Snap_Size)) < 0)
			{
				return num;
			}
		}
		return GeneratedType_0102.oEPnzPglY7(X, Grid_Size);
	}

	public static string Return_Bar_Notes_N_Fi(int N, int Fi)
	{
		return Conversions.ToString(N) + clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh + Conversions.ToString(Fi);
	}

	public static string Return_Bar_Notes_Fi_A(int Fi, int A)
	{
		return clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh + Conversions.ToString(Fi) + clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach + Conversions.ToString(A);
	}

	public static string Return_Bar_Notes_N_Fi_A(int N, int Fi, int A)
	{
		return Conversions.ToString(N) + clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh + Conversions.ToString(Fi) + clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach + Conversions.ToString(A);
	}

	public static void CAD_Set_Style_for_Check(ArrayList Check_Array)
	{
		clsSYS_VAR.SYS_CAD_Style_CheckArray = new ArrayList();
		clsSYS_VAR.SYS_CAD_Style_CheckArray.AddRange(Check_Array);
	}

	public static void Compare_Time(ref DateTime dest_time, DateTime source_time)
	{
		if (Operators.CompareString(GeneratedType_0101.rWjnsKFB2m(dest_time), GeneratedType_0101.rWjnsKFB2m(source_time), TextCompare: false) < 0)
		{
			dest_time = source_time;
		}
	}

	public static clsSYS_TYPE.cSTR_Point Get_TextSize(string xText, string fontName, int fontSize)
	{
		clsSYS_TYPE.cSTR_Point result = new clsSYS_TYPE.cSTR_Point();
		Font font = new Font(fontName, fontSize, FontStyle.Regular, GraphicsUnit.Pixel);
		Bitmap bitmap = new Bitmap(1, 1);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			SizeF sizeF = graphics.MeasureString(xText, font);
			bitmap.Dispose();
			result = new clsSYS_TYPE.cSTR_Point(new decimal(sizeF.Width), new decimal(sizeF.Height));
		}
		return result;
	}

	public static decimal Get_TextAspectRatio(string xText)
	{
		decimal result;
		try
		{
			clsSYS_TYPE.cSTR_Point cSTR_Point = Get_TextSize(xText, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25604), 12);
			result = decimal.Divide(cSTR_Point.X, cSTR_Point.Y);
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = 1m;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	static clsFunc()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool D1h1We6ek52JBY7UbRxM()
	{
		return amdZqP6eBllrpL3gv1ZP == null;
	}

	internal static clsFunc slVLHW6eQgGlWIMvnWK6()
	{
		return amdZqP6eBllrpL3gv1ZP;
	}
}
