using System;
using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;
using GeneratedNamespace_0022;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using GeneratedNamespace_0029;
using ctk_2024;
using ctk_common;
using kcs_common;
using kcs_common_wpf;
using GeneratedNamespace_0071;

namespace GeneratedNamespace_0043;

[StandardModule]
internal sealed class GeneratedType_0006
{
	private static object stringField_0187;

	internal static object CXhH7a6jkf5me2IIThbf;

	static GeneratedType_0006()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		stringField_0187 = ctk_2024.Helper_Func.Return_App_Path() + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(3862);
	}

	public static void uydHzdxveg()
	{
		if (clsCTK.TK_Num > 1)
		{
			if (Operators.CompareString(clsSYS_VAR.SYS_File_Project, "", TextCompare: false) != 0)
			{
				clsCTK.CTK_Save_File_Ex(clsSYS_VAR.SYS_File_Project);
			}
			else
			{
				s4d8ThX9di();
			}
		}
		else
		{
			kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(3902));
		}
	}

	public static void s4d8ThX9di()
	{
		SaveFileDialog saveFileDialog = ((frmMain)GeneratedType_0011.MainFormInstance).SaveFileDialog1;
		saveFileDialog.RestoreDirectory = true;
		saveFileDialog.Filter = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(3938);
		bool? selected = saveFileDialog.ShowDialog();
		int? num = selected.HasValue ? (selected.Value ? 1 : 0) : (int?)null;
		if (((!num.HasValue) ? ((bool?)null) : new bool?(num == 2)) != true)
		{
			string fileName = saveFileDialog.FileName;
			saveFileDialog = null;
			if (Operators.CompareString(fileName, "", TextCompare: false) != 0)
			{
				clsSYS_VAR.SYS_File_Project = fileName;
				clsCTK.CTK_Save_File_Ex(clsSYS_VAR.SYS_File_Project);
				((frmMain)GeneratedType_0011.MainFormInstance).lblForm_Title.Text = "HA CTK - " + System.IO.Path.GetFileNameWithoutExtension(clsSYS_VAR.SYS_File_Project);
			}
		}
	}

	public static void Q1n865vGIk()
	{
		OpenFileDialog openFileDialog = ((frmMain)GeneratedType_0011.MainFormInstance).OpenFileDialog1;
		openFileDialog.RestoreDirectory = true;
		openFileDialog.Filter = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(3938);
		bool? selected = openFileDialog.ShowDialog();
		int? num = selected.HasValue ? (selected.Value ? 1 : 0) : (int?)null;
		if (((!num.HasValue) ? ((bool?)null) : new bool?(num == 2)) != true)
		{
			string fileName = openFileDialog.FileName;
			openFileDialog = null;
			clsSYS_VAR.SYS_File_Project = fileName;
			clsCTK.CTK_Open_File_Ex(clsSYS_VAR.SYS_File_Project);
			((frmMain)GeneratedType_0011.MainFormInstance).lblForm_Title.Text = "HA CTK - " + System.IO.Path.GetFileNameWithoutExtension(clsSYS_VAR.SYS_File_Project);
		}
	}

	public static void rYW87mC0u1()
	{
		clsFunc_Excel.Excel_Open_App();
		string text = kcs_common.clsFunc.Get_Save_File_Dialog(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4002), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4026), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4042));
		checked
		{
			if (Operators.CompareString(text, "", TextCompare: false) != 0)
			{
				try
				{
					File.Copy((string)stringField_0187, text, overwrite: true);
					clsFunc_Excel.Excel_Open_File(text);
					int num = default;
					int num2 = 2;
					ctk_common.clsFunc.ShowExportWindow(clsCTK.TK_Num);
					int tK_Num = clsCTK.TK_Num;
					decimal num3 = default;
					for (int i = 1; i <= tK_Num; i++)
					{
						ctk_common.clsFunc.UpdateExportProgress(i, string.Format(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4074), i, clsCTK.TK_Num));
						object obj = clsCTK.TK_List[i].C_Type;
						ref int d_Fi = ref clsCTK.TK_List[i].D_Fi;
						object value = d_Fi;
						ref int e_SL = ref clsCTK.TK_List[i].E_SL;
						object value2 = e_SL;
						ref int f_L = ref clsCTK.TK_List[i].F_L1;
						object value3 = f_L;
						ref int g_L = ref clsCTK.TK_List[i].G_L2;
						object value4 = g_L;
						ref int h_L = ref clsCTK.TK_List[i].H_L3;
						object value5 = h_L;
						ref int i_L = ref clsCTK.TK_List[i].I_L4;
						object value6 = i_L;
						ref int j_L = ref clsCTK.TK_List[i].J_L5;
						object value7 = j_L;
						ref int k_L = ref clsCTK.TK_List[i].K_L6;
						object value8 = k_L;
						ref int l_L = ref clsCTK.TK_List[i].L_L7;
						object value9 = l_L;
						ref int m_M = ref clsCTK.TK_List[i].M_M;
						object value10 = m_M;
						ref int p_D = ref clsCTK.TK_List[i].P_D;
						object value11 = p_D;
						ref int n_R = ref clsCTK.TK_List[i].N_R;
						object value12 = n_R;
						ref int q_H = ref clsCTK.TK_List[i].Q_H;
						object value13 = q_H;
						GeneratedType_0008.Pqt8NS7rZd(obj, ref value, ref value2, ref value3, ref value4, ref value5, ref value6, ref value7, ref value8, ref value9, ref value10, ref value11, ref value12, ref value13);
						q_H = Conversions.ToInteger(value13);
						n_R = Conversions.ToInteger(value12);
						p_D = Conversions.ToInteger(value11);
						m_M = Conversions.ToInteger(value10);
						l_L = Conversions.ToInteger(value9);
						k_L = Conversions.ToInteger(value8);
						j_L = Conversions.ToInteger(value7);
						i_L = Conversions.ToInteger(value6);
						h_L = Conversions.ToInteger(value5);
						g_L = Conversions.ToInteger(value4);
						f_L = Conversions.ToInteger(value3);
						e_SL = Conversions.ToInteger(value2);
						d_Fi = Conversions.ToInteger(value);
						if (clsCTK.TK_List[i].A_Symbol == 1)
						{
							clsFunc_Excel.Excel_Set_Range_Value(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4112), num2, clsCTK.TK_List[i].B_Name.Trim() + clsCTK.TK_List[i].E_SL.ToString().Trim());
							num3 = Conversions.ToDecimal(clsCTK.TK_List[i].E_SL.ToString().Trim());
						}
						else
						{
							clsFunc_Excel.Excel_Set_Range_Value(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4118), num2, clsCTK.TK_List[i].B_Name);
							clsFunc_Excel.Excel_Set_Range_Image(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4124), num2, generatedMethod_0188(clsCTK.TK_List[i].C_Type));
							decimal num4 = new decimal(clsCTK.TK_List[i].D_Fi);
							clsFunc_Excel.Excel_Set_Range_Value(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4130), num2, num4);
							clsFunc_Excel.Excel_Set_Range_Value(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4136), num2, RuntimeHelpers.GetObjectValue((clsCTK.TK_List[i].F_L1 != 0) ? ((object)clsCTK.TK_List[i].F_L1) : ""));
							clsFunc_Excel.Excel_Set_Range_Value(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4142), num2, RuntimeHelpers.GetObjectValue((clsCTK.TK_List[i].G_L2 != 0) ? ((object)clsCTK.TK_List[i].G_L2) : ""));
							clsFunc_Excel.Excel_Set_Range_Value(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4148), num2, RuntimeHelpers.GetObjectValue((clsCTK.TK_List[i].H_L3 != 0) ? ((object)clsCTK.TK_List[i].H_L3) : ""));
							clsFunc_Excel.Excel_Set_Range_Value(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4154), num2, RuntimeHelpers.GetObjectValue((clsCTK.TK_List[i].I_L4 == 0) ? "" : ((object)clsCTK.TK_List[i].I_L4)));
							clsFunc_Excel.Excel_Set_Range_Value(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4160), num2, RuntimeHelpers.GetObjectValue((clsCTK.TK_List[i].J_L5 != 0) ? ((object)clsCTK.TK_List[i].J_L5) : ""));
							clsFunc_Excel.Excel_Set_Range_Value(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4166), num2, RuntimeHelpers.GetObjectValue((clsCTK.TK_List[i].K_L6 == 0) ? "" : ((object)clsCTK.TK_List[i].K_L6)));
							clsFunc_Excel.Excel_Set_Range_Value(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4172), num2, RuntimeHelpers.GetObjectValue((clsCTK.TK_List[i].L_L7 != 0) ? ((object)clsCTK.TK_List[i].L_L7) : ""));
							clsFunc_Excel.Excel_Set_Range_Value(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4178), num2, RuntimeHelpers.GetObjectValue((clsCTK.TK_List[i].M_M == 0) ? "" : ((object)clsCTK.TK_List[i].M_M)));
							clsFunc_Excel.Excel_Set_Range_Value(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4184), num2, RuntimeHelpers.GetObjectValue((clsCTK.TK_List[i].Q_H != 0) ? ((object)clsCTK.TK_List[i].Q_H) : ""));
							clsFunc_Excel.Excel_Set_Range_Value(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4190), num2, RuntimeHelpers.GetObjectValue((clsCTK.TK_List[i].P_D == 0) ? "" : ((object)clsCTK.TK_List[i].P_D)));
							clsFunc_Excel.Excel_Set_Range_Value(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4196), num2, RuntimeHelpers.GetObjectValue((clsCTK.TK_List[i].N_R == 0) ? "" : ((object)clsCTK.TK_List[i].N_R)));
							decimal num5 = Conversions.ToDecimal(GeneratedType_0004.Calculator(i));
							clsFunc_Excel.Excel_Set_Range_Value(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4202), num2, num5);
							decimal num6 = Convert.ToDecimal(clsCTK.TK_List[i].E_SL);
							clsFunc_Excel.Excel_Set_Range_Value(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4208), num2, num6);
							decimal num7 = decimal.Multiply(Convert.ToDecimal(clsCTK.TK_List[i].E_SL), num3);
							clsFunc_Excel.Excel_Set_Range_Value(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4214), num2, num7);
							decimal num8 = Conversions.ToDecimal(Operators.DivideObject(Operators.MultiplyObject(Operators.MultiplyObject(GeneratedType_0004.Calculator(i), num3), Convert.ToDecimal(clsCTK.TK_List[i].E_SL)), 1000));
							clsFunc_Excel.Excel_Set_Range_Value(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4220), num2, num8);
							num4 = decimal.Divide(num4, 10m);
							decimal d = new decimal(Math.PI * Convert.ToDouble(decimal.Divide(decimal.Multiply(num4, num4), 4m)));
							decimal num9 = new decimal(Convert.ToDouble(decimal.Multiply(num8, d)) * 0.00785 * 100.0);
							clsFunc_Excel.Excel_Set_Range_Value(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4226), num2, num9);
							num2++;
						}
					}
					ctk_common.clsFunc.CloseExportWindow();
					kcs_common.clsFunc.Show_File_in_Explore(text);
					clsFunc_Excel.Excel_Close_File();
					clsFunc_Excel.Excel_Close_App();
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					clsFunc_Excel.Excel_Close_App();
					kcs_common_wpf.clsFunc.WPF_MsgBox_Error(ex2.Message);
					ProjectData.ClearProjectError();
					return;
				}
			}
			clsFunc_Excel.Excel_Close_App();
		}
	}

	private static string generatedMethod_0188(int P_0)
	{
		string result;
		try
		{
			string text = string.Format(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4232), ctk_2024.Helper_Func.Return_App_Path(), P_0);
			result = text;
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = null;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	internal static bool yFpewd6jQ3pSNfi7bi42()
	{
		return CXhH7a6jkf5me2IIThbf == null;
	}

	internal static GeneratedType_0006 fuGfgQ6jpqNqyTksopJv()
	{
		return (GeneratedType_0006)CXhH7a6jkf5me2IIThbf;
	}
}
