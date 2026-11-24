using System;
using System.Collections;
using System.IO;
using System.Linq;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using S8e5HV833C9kZVGBrWI;
using TEgiIpq4XelSMI4I2c7;
using Wynmcp8DuswERd6qL1g;
using ctk_2024;
using kcs_common;

namespace jsdd47852XHIEkOFhAq;

[StandardModule]
internal sealed class gmAoJ48KRWcxGBGbh0c
{
	internal static object ERaZvO6j37DXuGXO9ody;

	public static string DNv8mX1S05()
	{
		string text = "";
		string text2 = "";
		string result;
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(ctk_2024.Helper_Func.Return_App_Path());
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

	public static void jaF8c9nfgq()
	{
		JQZITo82hxLwcFvVeUA.SelectedTkIndex = 0;
		JQZITo82hxLwcFvVeUA.VisibleStartIndex = 1;
		clsCTK.SYS_TK_Type = 1;
		clsCTK.TK_Num = 0;
		Q1HIfK8vCG91r7FL486.QCZ8Z8HBEi(clsCTK.SYS_TK_Type);
		Q1HIfK8vCG91r7FL486.bVm80okh8a(clsCTK.SYS_TK_Type);
		clsSYS_VAR.SYS_File_Project = "";
	}

	public static object k0H8WghQSB(decimal P_0, decimal P_1)
	{
		if ((decimal.Compare(P_0, 11700m) <= 0) | (decimal.Compare(P_1, 10m) < 0))
		{
			return P_0;
		}
		decimal num = decimal.Multiply(new decimal(clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong), P_1);
		decimal d = Conversion.Int(decimal.Divide(decimal.Subtract(decimal.Subtract(P_0, num), 1m), decimal.Subtract(11700m, num)));
		decimal d2 = decimal.Multiply(num, d);
		return decimal.Add(P_0, d2);
	}

	public static int abf8YwGBOL(int P_0)
	{
		return checked(P_0 * clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc);
	}

	public static void JnZ8nJpsoZ()
	{
		clsSYS_VAR.SYS_Load_File_Status = true;
		clsCTK.STR_Thong_Ke_Info sTR_Thong_Ke_Info = clsCTK.TK_List[JQZITo82hxLwcFvVeUA.SelectedTkIndex];
		switch (sTR_Thong_Ke_Info.A_Symbol)
		{
		case 2:
			clsCTK.SYS_TK_Type = sTR_Thong_Ke_Info.C_Type;
			Q1HIfK8vCG91r7FL486.QCZ8Z8HBEi(clsCTK.SYS_TK_Type);
			((frmMain)JQZITo82hxLwcFvVeUA.MainFormInstance).txtSH.Text = sTR_Thong_Ke_Info.B_Name.Trim();
			((frmMain)JQZITo82hxLwcFvVeUA.MainFormInstance).txtFi.Text = Conversions.ToString(sTR_Thong_Ke_Info.D_Fi);
			((frmMain)JQZITo82hxLwcFvVeUA.MainFormInstance).txtSL.Text = Conversions.ToString(sTR_Thong_Ke_Info.E_SL);
			((frmMain)JQZITo82hxLwcFvVeUA.MainFormInstance).txtL1.Text = Conversions.ToString(sTR_Thong_Ke_Info.F_L1);
			((frmMain)JQZITo82hxLwcFvVeUA.MainFormInstance).txtL2.Text = Conversions.ToString(sTR_Thong_Ke_Info.G_L2);
			((frmMain)JQZITo82hxLwcFvVeUA.MainFormInstance).txtL3.Text = Conversions.ToString(sTR_Thong_Ke_Info.H_L3);
			((frmMain)JQZITo82hxLwcFvVeUA.MainFormInstance).txtL4.Text = Conversions.ToString(sTR_Thong_Ke_Info.I_L4);
			((frmMain)JQZITo82hxLwcFvVeUA.MainFormInstance).txtL5.Text = Conversions.ToString(sTR_Thong_Ke_Info.J_L5);
			((frmMain)JQZITo82hxLwcFvVeUA.MainFormInstance).txtL6.Text = Conversions.ToString(sTR_Thong_Ke_Info.K_L6);
			((frmMain)JQZITo82hxLwcFvVeUA.MainFormInstance).txtL7.Text = Conversions.ToString(sTR_Thong_Ke_Info.L_L7);
			((frmMain)JQZITo82hxLwcFvVeUA.MainFormInstance).txtM.Text = Conversions.ToString(sTR_Thong_Ke_Info.M_M);
			((frmMain)JQZITo82hxLwcFvVeUA.MainFormInstance).txtR.Text = Conversions.ToString(sTR_Thong_Ke_Info.N_R);
			((frmMain)JQZITo82hxLwcFvVeUA.MainFormInstance).txtD.Text = Conversions.ToString(sTR_Thong_Ke_Info.P_D);
			((frmMain)JQZITo82hxLwcFvVeUA.MainFormInstance).txtH.Text = Conversions.ToString(sTR_Thong_Ke_Info.Q_H);
			break;
		case 1:
			((frmMain)JQZITo82hxLwcFvVeUA.MainFormInstance).txtCK_Name.Text = sTR_Thong_Ke_Info.B_Name.Trim();
			((frmMain)JQZITo82hxLwcFvVeUA.MainFormInstance).txtCK_Num.Text = Conversions.ToString(sTR_Thong_Ke_Info.E_SL);
			break;
		}
		clsSYS_VAR.SYS_Load_File_Status = false;
	}

	public static ArrayList RmS8Bti1Oi()
	{
		ArrayList arrayList = new ArrayList();
		int tK_Num = clsCTK.TK_Num;
		for (int i = 1; i <= tK_Num; i = checked(i + 1))
		{
			if (clsCTK.TK_List[i].A_Symbol == 1)
			{
				arrayList.Add(clsCTK.TK_List[i].B_Name);
			}
		}
		return arrayList;
	}

	public static string cFQ8klTwkU(object P_0)
	{
		ArrayList arrayList = RmS8Bti1Oi();
		checked
		{
			if (arrayList.Count != 0)
			{
				string text = Conversions.ToString(arrayList[arrayList.Count - 1]);
				string text2 = text;
				if (text.IndexOf(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4462)) >= 0)
				{
					string[] array = text.Split('-');
					int num = array.Length;
					string text3 = array[0] + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4462);
					string text4 = array[num - 1];
					if (Versioned.IsNumeric(text4))
					{
						string text5 = string.Join(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4462), array.Take(array.Length - 1));
						text2 = Conversions.ToString(Conversion.Val(text4) + 1.0);
						return text5 + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4462) + text2;
					}
					int num2 = 1;
					do
					{
						text2 = text3 + Conversions.ToString(num2);
						if (arrayList.IndexOf(text2) < 0)
						{
							break;
						}
						num2++;
					}
					while (num2 <= 1000);
				}
				return text2;
			}
			return (string)P_0;
		}
	}

	public static int LWl8QQcD68(int P_0)
	{
		int result = 0;
		checked
		{
			int num = P_0 + 1;
			int tK_Num = clsCTK.TK_Num;
			for (int i = num; i <= tK_Num; i++)
			{
				if (clsCTK.TK_List[i].A_Symbol == 1)
				{
					return i;
				}
			}
			return result;
		}
	}

	static gmAoJ48KRWcxGBGbh0c()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool vrU2AF6ja8Fm8RdYJMCN()
	{
		return ERaZvO6j37DXuGXO9ody == null;
	}

	internal static gmAoJ48KRWcxGBGbh0c tVPsNp6jCFpKPixPlgCe()
	{
		return (gmAoJ48KRWcxGBGbh0c)ERaZvO6j37DXuGXO9ody;
	}
}
