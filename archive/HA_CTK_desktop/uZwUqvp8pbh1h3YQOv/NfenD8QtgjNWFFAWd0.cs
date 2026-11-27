using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.VisualBasic.CompilerServices;
using GeneratedNamespace_0022;
using TEgiIpq4XelSMI4I2c7;
using ctk_2024;
using jsdd47852XHIEkOFhAq;
using kcs_common;
using kcs_common_wpf;

namespace GeneratedNamespace_0071;

[StandardModule]
internal sealed class GeneratedType_0004
{
	private static object r6pAkt6gAPXpadBOcN5w;

	public static void zneI1RV4U()
	{
		int num = 1;
		frmMain aTl8ac74eT = (frmMain)GeneratedType_0011.MainFormInstance;
		aTl8ac74eT.Stack_ThongKe.Children.Clear();
		int tK_Num = clsCTK.TK_Num;
		checked
		{
			for (int i = 1; i <= tK_Num; i++)
			{
				if (Operators.CompareString(clsCTK.TK_List[i].B_Name, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(560), TextCompare: false) != 0)
				{
					if (clsCTK.TK_List[i].A_Symbol == 1)
					{
						ctr_Header ctr_Header2 = new ctr_Header();
						ctr_Header2.ID = num;
						ctr_Header2.lb_caukien.Content = clsCTK.TK_List[i].B_Name.Trim();
						ctr_Header2.lb_SL_caukien.Content = clsCTK.TK_List[i].E_SL.ToString().Trim();
						aTl8ac74eT.Stack_ThongKe.Children.Add(ctr_Header2);
						num++;
					}
					else
					{
						ctr_Body ctr_Body2 = new ctr_Body();
						ctr_Body2.ID = num;
						ctr_Body2.img_steel.Source = generatedMethod_0008(string.Format(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(578), clsCTK.TK_List[i].C_Type));
						ctr_Body2.lb_stt.Content = clsCTK.TK_List[i].B_Name;
						ctr_Body2.lb_phi.Content = clsCTK.TK_List[i].D_Fi;
						ctr_Body2.lb_chieudai.Content = RuntimeHelpers.GetObjectValue(Calculator(i));
						ctr_Body2.lb_SL.Content = clsCTK.TK_List[i].E_SL;
						aTl8ac74eT.Stack_ThongKe.Children.Add(ctr_Body2);
						num++;
					}
				}
			}
			if (GeneratedType_0011.taJ8jB2Jsl)
			{
				ctr_Notification element = new ctr_Notification();
				if (aTl8ac74eT.Stack_ThongKe.Children.Count == 0)
				{
					return;
				}
				int v208EZmNAo = GeneratedType_0011.SelectedTkIndex;
				if (v208EZmNAo <= aTl8ac74eT.Stack_ThongKe.Children.Count)
				{
					aTl8ac74eT.Stack_ThongKe.Children.Insert(v208EZmNAo, element);
				}
				else
				{
					aTl8ac74eT.Stack_ThongKe.Children.Add(element);
				}
			}
			aTl8ac74eT = null;
		}
	}

	public static bool HcRsDLkgD()
	{
		((ArrayList)GeneratedType_0011.TkNameList).Clear();
		int tK_Num = clsCTK.TK_Num;
		for (int i = 0; i <= tK_Num; i = checked(i + 1))
		{
			if (clsCTK.TK_List[i].A_Symbol == 1)
			{
				((ArrayList)GeneratedType_0011.TkNameList).Add((object)clsCTK.TK_List[i].B_Name.Trim());
			}
		}
		if (((ArrayList)GeneratedType_0011.TkNameList).Count == 0)
		{
			kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(590));
			return false;
		}
		ArrayList selected_items = new ArrayList();
		ArrayList arrayList = kcs_common_wpf.clsFunc.WPF_Get_Select_from_CheckListBox((ArrayList)GeneratedType_0011.TkNameList, selected_items, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(656));
		if (arrayList == null || arrayList.Count == 0)
		{
			return false;
		}
		GeneratedType_0011.TkNameList = arrayList;
		return true;
	}

	private static BitmapImage generatedMethod_0008(object P_0)
	{
		BitmapImage result;
		try
		{
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.UriSource = new Uri(string.Format(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(710), P_0), UriKind.RelativeOrAbsolute);
			bitmapImage.EndInit();
			result = bitmapImage;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(string.Format(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(794), ex2.Message));
			result = null;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static object Calculator(int TK_ID)
	{
		decimal num = new decimal(clsCTK.TK_List[TK_ID].D_Fi);
		decimal value = new decimal(clsCTK.TK_List[TK_ID].E_SL);
		decimal num2 = new decimal(clsCTK.TK_List[TK_ID].F_L1);
		decimal num3 = new decimal(clsCTK.TK_List[TK_ID].G_L2);
		decimal d = new decimal(clsCTK.TK_List[TK_ID].H_L3);
		decimal d2 = new decimal(clsCTK.TK_List[TK_ID].I_L4);
		decimal d3 = new decimal(clsCTK.TK_List[TK_ID].J_L5);
		decimal d4 = new decimal(clsCTK.TK_List[TK_ID].K_L6);
		decimal d5 = new decimal(clsCTK.TK_List[TK_ID].L_L7);
		decimal d6 = new decimal(clsCTK.TK_List[TK_ID].M_M);
		decimal value2 = new decimal(clsCTK.TK_List[TK_ID].N_R);
		decimal value3 = new decimal(clsCTK.TK_List[TK_ID].P_D);
		decimal num4 = new decimal(clsCTK.TK_List[TK_ID].Q_H);
		decimal num6 = default;
		switch (clsCTK.TK_List[TK_ID].C_Type)
		{
		case 0:
			num6 = num3;
			break;
		case 1:
			num6 = num3;
			break;
		case 3:
			num6 = decimal.Add(num3, decimal.Multiply(2m, d6));
			break;
		case 5:
			num6 = decimal.Add(num2, num3);
			break;
		case 7:
			num6 = decimal.Add(decimal.Add(num2, num3), decimal.Multiply(2m, d6));
			break;
		case 8:
			num6 = decimal.Add(decimal.Add(num2, num3), d);
			break;
		case 11:
			num6 = decimal.Add(decimal.Add(decimal.Add(num2, num3), d), decimal.Multiply(2m, d6));
			break;
		case 12:
			num6 = decimal.Add(decimal.Add(num2, decimal.Multiply(2m, num3)), decimal.Multiply(2m, d6));
			break;
		case 13:
			num6 = decimal.Add(decimal.Add(decimal.Multiply(2m, num2), decimal.Multiply(2m, num3)), decimal.Multiply(2m, d6));
			break;
		case 14:
			num6 = decimal.Add(decimal.Add(decimal.Add(decimal.Multiply(2m, num2), decimal.Multiply(2m, num3)), d), decimal.Multiply(2m, d6));
			break;
		case 15:
			num6 = new decimal(Math.PI * Convert.ToDouble(value3) + Convert.ToDouble(decimal.Multiply(2m, d6)));
			break;
		case 16:
			num6 = decimal.Add(decimal.Add(num2, num3), d);
			break;
		case 17:
			num6 = decimal.Add(num2, num3);
			break;
		case 19:
			num6 = decimal.Add(decimal.Add(num2, num3), decimal.Multiply(2m, d6));
			break;
		case 20:
			num6 = decimal.Add(decimal.Add(num2, num3), d);
			break;
		case 21:
			num6 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(num2, num3), decimal.Multiply(2m, d)), d2), d3);
			break;
		case 22:
			num6 = decimal.Add(decimal.Add(decimal.Add(num2, num3), d), decimal.Multiply(2m, d6));
			break;
		case 23:
			num6 = decimal.Add(decimal.Add(decimal.Add(num2, num3), d), d2);
			break;
		case 24:
			num6 = decimal.Add(decimal.Add(decimal.Add(num2, num3), d), d2);
			break;
		case 25:
			num6 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(num2, num3), d), d2), decimal.Multiply(2m, d6));
			break;
		case 26:
			num6 = decimal.Add(decimal.Add(decimal.Add(num2, num3), d), decimal.Multiply(2m, d6));
			break;
		case 27:
			num6 = decimal.Add(decimal.Add(decimal.Multiply(2m, num2), decimal.Multiply(2m, num3)), d);
			break;
		case 28:
			num6 = decimal.Add(decimal.Multiply(2m, num2), decimal.Multiply(2m, d6));
			break;
		case 29:
			num6 = decimal.Add(decimal.Multiply(4m, num2), decimal.Multiply(2m, d6));
			break;
		case 30:
			num6 = decimal.Add(decimal.Add(decimal.Add(num2, num3), d), decimal.Multiply(2m, d6));
			break;
		case 31:
			num6 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(num2, num3), d), d2), decimal.Multiply(2m, d6));
			break;
		case 32:
			num6 = new decimal(Convert.ToDouble(decimal.Add(decimal.Multiply(2m, num2), decimal.Multiply(2m, num3))) + Math.PI * Convert.ToDouble(value2) + Convert.ToDouble(decimal.Multiply(2m, d6)));
			break;
		case 33:
			num6 = decimal.Add(decimal.Add(decimal.Multiply(2m, num2), decimal.Multiply(2m, num3)), decimal.Multiply(2m, d));
			break;
		case 34:
			num6 = decimal.Add(decimal.Add(decimal.Multiply(2m, num2), decimal.Multiply(2m, num3)), decimal.Multiply(2m, d6));
			break;
		case 36:
			num6 = decimal.Add(decimal.Add(decimal.Add(num2, num3), d), d2);
			break;
		case 37:
			num6 = decimal.Add(decimal.Add(decimal.Multiply(2m, num2), decimal.Multiply(2m, num3)), d);
			break;
		case 38:
			num6 = decimal.Add(decimal.Add(num2, num3), d);
			break;
		case 39:
			num6 = decimal.Add(decimal.Add(num2, num3), d);
			break;
		case 40:
			num6 = new decimal(Convert.ToDouble(decimal.Add(decimal.Multiply(2m, num2), decimal.Multiply(2m, num3))) + Math.PI * Convert.ToDouble(value2));
			break;
		case 41:
			num6 = decimal.Add(decimal.Multiply(2m, num2), num3);
			break;
		case 42:
			num6 = decimal.Add(decimal.Add(decimal.Multiply(2m, num2), decimal.Multiply(2m, num3)), d);
			break;
		case 43:
			num6 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(num2, num3), d), d2), d6);
			break;
		case 44:
			num6 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num2, num3), decimal.Multiply(2m, d)), decimal.Multiply(2m, d2)), d3), d4);
			break;
		case 45:
			num6 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num2, num3), d), decimal.Multiply(2m, d2)), decimal.Multiply(2m, d3)), d4), d5);
			break;
		case 46:
			num6 = decimal.Add(decimal.Add(num2, num3), d);
			break;
		case 47:
			num6 = decimal.Add(decimal.Add(num2, num3), d);
			break;
		case 49:
			num6 = decimal.Add(decimal.Add(decimal.Add(num2, num3), d), d2);
			break;
		case 51:
			num6 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(num2, num3), d), d2), decimal.Multiply(2m, d6));
			break;
		case 52:
			num6 = decimal.Add(decimal.Add(num2, num3), d);
			break;
		case 54:
			num6 = decimal.Add(decimal.Add(num2, num3), d);
			break;
		case 57:
			num6 = decimal.Add(decimal.Add(decimal.Add(num2, num3), d), decimal.Multiply(2m, d6));
			break;
		case 58:
			num6 = decimal.Add(num2, num3);
			break;
		case 59:
			num6 = decimal.Add(num2, num3);
			break;
		case 61:
			num6 = decimal.Add(decimal.Add(num2, num3), d);
			break;
		case 63:
			num6 = decimal.Add(decimal.Add(num2, num3), d);
			break;
		case 64:
			num6 = decimal.Add(decimal.Add(decimal.Add(num2, num3), d), d2);
			break;
		case 67:
		{
			decimal num5 = new decimal(Math.Pow(Math.Pow(Convert.ToDouble(value3) * Math.PI, 2.0) + Math.Pow(Convert.ToDouble(num2), 2.0), 0.5) * Convert.ToDouble(value));
			num6 = num5;
			break;
		}
		}
		num6 = Conversions.ToDecimal(GeneratedType_0009.k0H8WghQSB(num6, num));
		return Math.Round(num6);
	}

	static GeneratedType_0004()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool RhECkm6gMZhKQL5fjY6u()
	{
		return r6pAkt6gAPXpadBOcN5w == null;
	}

	internal static GeneratedType_0004 RQhUmu6gJygiyRAKOtRw()
	{
		return (GeneratedType_0004)r6pAkt6gAPXpadBOcN5w;
	}
}
