using System;
using System.IO;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common;

public class clsCTK
{
	public struct STR_Thong_Ke_Info
	{
		public int A_Symbol;

		public string B_Name;

		public int C_Type;

		public int D_Fi;

		public int E_SL;

		public int F_L1;

		public int G_L2;

		public int H_L3;

		public int I_L4;

		public int J_L5;

		public int K_L6;

		public int L_L7;

		public int M_M;

		public int N_R;

		public int P_D;

		public int Q_H;

		public string xData;

		private static object ESHYWq61wrLQUTJS6853;

		public int Get_M()
		{
			return checked(D_Fi * clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc);
		}

		public string Get_to_String()
		{
			return "A_Symbol:" + Conversions.ToString(A_Symbol)
				+ "$B_Name:" + B_Name + "$C_Type:" + Conversions.ToString(C_Type)
				+ "$D_Fi:" + Conversions.ToString(D_Fi) + "$E_SL:" + Conversions.ToString(E_SL)
				+ "$F_L1:" + Conversions.ToString(F_L1) + "$G_L2:" + Conversions.ToString(G_L2)
				+ "$H_L3:" + Conversions.ToString(H_L3) + "$I_L4:" + Conversions.ToString(I_L4)
				+ "$J_L5:" + Conversions.ToString(J_L5) + "$K_L6:" + Conversions.ToString(K_L6)
				+ "$L_L7:" + Conversions.ToString(L_L7) + "$M_M:" + Conversions.ToString(M_M)
				+ "$N_R:" + Conversions.ToString(N_R) + "$P_D:" + Conversions.ToString(P_D)
				+ "$Q_H:" + Conversions.ToString(Q_H) + "$xData:" + xData;
		}

		public void Set_from_String(string xText)
		{
			try
			{
				string[] array = xText.Split('$');
				string[] array2 = array;
				foreach (string text in array2)
				{
					string[] array3 = text.Split(':');
					string text2 = array3.Length > 1 ? string.Join(":", array3, 1, array3.Length - 1) : "";
					string text3 = array3[0];
					switch (text3)
					{
					case "M_M": M_M = Conversions.ToInteger(text2); break;
					case "L_L7": L_L7 = Conversions.ToInteger(text2); break;
					case "D_Fi": D_Fi = Conversions.ToInteger(text2); break;
					case "K_L6": K_L6 = Conversions.ToInteger(text2); break;
					case "H_L3": H_L3 = Conversions.ToInteger(text2); break;
					case "Q_H": Q_H = Conversions.ToInteger(text2); break;
					case "J_L5": J_L5 = Conversions.ToInteger(text2); break;
					case "N_R": N_R = Conversions.ToInteger(text2); break;
					case "A_Symbol": A_Symbol = Conversions.ToInteger(text2); break;
					case "I_L4": I_L4 = Conversions.ToInteger(text2); break;
					case "G_L2": G_L2 = Conversions.ToInteger(text2); break;
					case "xData": xData = text2; break;
					case "P_D": P_D = Conversions.ToInteger(text2); break;
					case "B_Name": B_Name = text2; break;
					case "E_SL": E_SL = Conversions.ToInteger(text2); break;
					case "C_Type": C_Type = Conversions.ToInteger(text2); break;
					case "F_L1": F_L1 = Conversions.ToInteger(text2); break;
					}
				}
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
		}

		public void Set_from_Value(object Type_ID, object Fi, object SL, object tL1, object tL2, object tL3, object tL4, object tL5, object tL6, object tL7, object tM, object tD, object tR, object tH)
		{
			C_Type = Conversions.ToInteger(Type_ID);
			D_Fi = Conversions.ToInteger(Fi);
			E_SL = Conversions.ToInteger(SL);
			F_L1 = Conversions.ToInteger(tL1);
			G_L2 = Conversions.ToInteger(tL2);
			H_L3 = Conversions.ToInteger(tL3);
			I_L4 = Conversions.ToInteger(tL4);
			J_L5 = Conversions.ToInteger(tL5);
			K_L6 = Conversions.ToInteger(tL6);
			L_L7 = Conversions.ToInteger(tL7);
			M_M = Conversions.ToInteger(tM);
			N_R = Conversions.ToInteger(tR);
			P_D = Conversions.ToInteger(tD);
			Q_H = Conversions.ToInteger(tH);
		}

		public int Get_SicmaL()
		{
			checked
			{
				decimal value = default;
				switch (C_Type)
				{
				case -1:
				case 0:
				case 1:
					value = new decimal(G_L2);
					break;
				case 2:
					value = new decimal(G_L2 + 2 * M_M);
					break;
				case 3:
					value = new decimal(G_L2 + 2 * M_M);
					break;
				case 4:
					value = new decimal(G_L2 + 2 * M_M);
					break;
				case 5:
					value = new decimal(F_L1 + G_L2);
					break;
				case 6:
					value = new decimal(F_L1 + G_L2 + M_M);
					break;
				case 7:
					value = new decimal(F_L1 + G_L2 + 2 * M_M);
					break;
				case 8:
				case 9:
					value = new decimal(F_L1 + G_L2 + H_L3);
					break;
				case 10:
					value = new decimal(F_L1 + G_L2 + H_L3 + M_M);
					break;
				case 11:
					value = new decimal(F_L1 + G_L2 + H_L3 + 2 * M_M);
					break;
				case 12:
					value = new decimal(F_L1 + 2 * G_L2 + 2 * M_M);
					break;
				case 13:
					value = new decimal(2 * F_L1 + 2 * G_L2 + 2 * M_M);
					break;
				case 14:
					value = new decimal(2 * F_L1 + 2 * G_L2 + H_L3);
					break;
				case 15:
					value = new decimal(Math.PI * (double)P_D + (double)(2 * M_M));
					break;
				case 16:
					value = new decimal(F_L1 + G_L2 + H_L3);
					break;
				case 17:
					value = new decimal(F_L1 + G_L2);
					break;
				case 18:
					value = new decimal(F_L1 + G_L2 + M_M);
					break;
				case 19:
					value = new decimal(F_L1 + G_L2 + 2 * M_M);
					break;
				case 20:
					value = new decimal(F_L1 + G_L2 + H_L3);
					break;
				case 21:
					value = new decimal(F_L1 + G_L2 + 2 * H_L3 + I_L4 + J_L5);
					break;
				case 22:
					value = new decimal(F_L1 + G_L2 + H_L3 + 2 * M_M);
					break;
				case 23:
					value = new decimal(F_L1 + G_L2 + H_L3 + I_L4);
					break;
				case 24:
					value = new decimal(F_L1 + G_L2 + H_L3 + I_L4);
					break;
				case 25:
					value = new decimal(F_L1 + G_L2 + H_L3 + I_L4 + 2 * M_M);
					break;
				case 26:
					value = new decimal(F_L1 + G_L2 + H_L3 + 2 * M_M);
					break;
				case 27:
					value = new decimal(2 * F_L1 + 2 * G_L2 + H_L3);
					break;
				case 28:
					value = new decimal(2 * F_L1 + 2 * M_M);
					break;
				case 29:
					value = new decimal(4 * F_L1 + 2 * M_M);
					break;
				case 30:
					value = new decimal(F_L1 + G_L2 + H_L3 + 2 * M_M);
					break;
				case 31:
					value = new decimal(F_L1 + G_L2 + H_L3 + I_L4 + 2 * M_M);
					break;
				case 32:
					value = new decimal(2 * F_L1 + 2 * G_L2 + 2 * M_M + N_R);
					break;
				case 33:
					value = new decimal(2 * F_L1 + 2 * G_L2 + 2 * H_L3 + I_L4);
					break;
				case 34:
					value = new decimal(2 * F_L1 + 2 * G_L2 + H_L3 + 2 * M_M);
					break;
				case 35:
					value = new decimal(F_L1 + G_L2 + H_L3 + 2 * M_M);
					break;
				case 36:
					value = new decimal(F_L1 + G_L2 + H_L3 + I_L4);
					break;
				case 37:
					value = new decimal(2 * F_L1 + 2 * G_L2 + H_L3);
					break;
				case 38:
				case 39:
					value = new decimal(F_L1 + G_L2 + H_L3);
					break;
				case 40:
					value = new decimal((double)(2 * F_L1 + 2 * G_L2) + Math.PI * (double)N_R);
					break;
				case 41:
					value = new decimal(2 * F_L1 + G_L2);
					break;
				case 42:
					value = new decimal(2 * F_L1 + 2 * G_L2 + H_L3);
					break;
				case 43:
					value = new decimal(F_L1 + G_L2 + H_L3 + I_L4 + M_M);
					break;
				case 44:
					value = new decimal(F_L1 + G_L2 + 2 * H_L3 + 2 * I_L4 + J_L5 + K_L6);
					break;
				case 45:
					value = new decimal(F_L1 + G_L2 + H_L3 + 2 * I_L4 + 2 * J_L5 + K_L6 + L_L7);
					break;
				case 46:
				case 47:
					value = new decimal(F_L1 + G_L2 + H_L3);
					break;
				case 48:
					value = new decimal(F_L1 + G_L2 + H_L3 + M_M);
					break;
				case 49:
					value = new decimal(F_L1 + G_L2 + H_L3 + I_L4);
					break;
				case 50:
					value = new decimal(F_L1 + G_L2 + H_L3 + I_L4 + M_M);
					break;
				case 51:
					value = new decimal(F_L1 + G_L2 + H_L3 + I_L4 + 2 * M_M);
					break;
				case 52:
					value = new decimal(F_L1 + G_L2 + H_L3);
					break;
				case 53:
					value = new decimal(F_L1 + G_L2 + H_L3 + M_M);
					break;
				case 54:
					value = new decimal(F_L1 + G_L2 + H_L3);
					break;
				case 55:
				case 56:
					value = new decimal(F_L1 + G_L2 + H_L3 + M_M);
					break;
				case 57:
					value = new decimal(F_L1 + G_L2 + H_L3 + 2 * M_M);
					break;
				case 58:
				case 59:
				case 60:
					value = new decimal(F_L1 + G_L2);
					break;
				case 61:
				case 62:
				case 63:
					value = new decimal(F_L1 + G_L2 + H_L3);
					break;
				case 64:
					value = new decimal(F_L1 + G_L2 + H_L3 + I_L4);
					break;
				case 65:
					value = new decimal(F_L1 + G_L2 + H_L3 + I_L4 + M_M);
					break;
				case 67:
				{
					decimal num = new decimal(Math.Pow(Math.Pow((double)P_D * Math.PI, 2.0) + Math.Pow(F_L1, 2.0), 0.5) * (double)E_SL);
					value = num;
					break;
				}
				}
				return Convert.ToInt32(value);
			}
		}

		static STR_Thong_Ke_Info()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool N9uKoj61zWPc35isHh02()
		{
			return ESHYWq61wrLQUTJS6853 == null;
		}

		internal static object xocvoq6qTNIGLxeXU5km()
		{
			return ESHYWq61wrLQUTJS6853;
		}
	}

	public static string File_ThongKe_Data;

	public static string File_ThongKe_Excel_Template;

	public static int SYS_TK_Type;

	public static STR_Thong_Ke_Info[] TK_List;

	public static int TK_Num;

	public static STR_Thong_Ke_Info[] TK_Hidden_List;

	public static int TK_Hidden_Num;

	public const int SYS_ID_TK_SYMBOL_CK = 1;

	public const int SYS_ID_TK_SYMBOL_TK = 2;

	internal static clsCTK lYEYhe69Q2cqIRpmAQep;

	static clsCTK()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		File_ThongKe_Data = Helper_Func.Return_App_Path() + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21152);
		File_ThongKe_Excel_Template = Helper_Func.Return_App_Path() + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21188);
		TK_List = new STR_Thong_Ke_Info[1001];
		TK_Hidden_List = new STR_Thong_Ke_Info[1001];
	}

	public clsCTK()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static void CTK_Start_New()
	{
		TK_Num = 0;
		TK_List = new STR_Thong_Ke_Info[checked(TK_Num + 1)];
	}

	public static void Add_TK_CK(string Label, int Quantity)
	{
		checked
		{
			TK_Num++;
			TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
			ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
			reference.A_Symbol = 1;
			reference.B_Name = Label;
			reference.E_SL = Quantity;
		}
	}

	public static void Add_TK_Rebar_L1(int Type_ID, string SH, int Fi, int SL, decimal L1, string xData = "")
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.F_L1 = Convert.ToInt32(L1);
				reference.xData = xData;
			}
		}
	}

	public static void Add_TK_Rebar_L2(int Type_ID, string SH, int Fi, int SL, decimal L2, string xData = "")
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.G_L2 = Convert.ToInt32(L2);
				reference.xData = xData;
			}
		}
	}

	public static void Add_TK_Rebar_L1_L2(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal L2, string xData = "")
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.F_L1 = Convert.ToInt32(L1);
				reference.G_L2 = Convert.ToInt32(L2);
				reference.xData = xData;
			}
		}
	}

	public static void Add_TK_Rebar_L1_L2_R(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal L2, decimal R)
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.F_L1 = Convert.ToInt32(L1);
				reference.G_L2 = Convert.ToInt32(L2);
				reference.N_R = Convert.ToInt32(R);
			}
		}
	}

	public static void Add_TK_Rebar_L1_L2_L3(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal L2, decimal L3, string xData = "")
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.F_L1 = Convert.ToInt32(L1);
				reference.G_L2 = Convert.ToInt32(L2);
				reference.H_L3 = Convert.ToInt32(L3);
				reference.xData = xData;
			}
		}
	}

	public static void Add_TK_Rebar_L1_L2_L3_L4(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal L2, decimal L3, decimal L4)
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.F_L1 = Convert.ToInt32(L1);
				reference.G_L2 = Convert.ToInt32(L2);
				reference.H_L3 = Convert.ToInt32(L3);
				reference.I_L4 = Convert.ToInt32(L4);
			}
		}
	}

	public static void Add_TK_Rebar_L1_L2_L3_L4_L5(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal L2, decimal L3, decimal L4, decimal L5, string xData = "")
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.F_L1 = Convert.ToInt32(L1);
				reference.G_L2 = Convert.ToInt32(L2);
				reference.H_L3 = Convert.ToInt32(L3);
				reference.I_L4 = Convert.ToInt32(L4);
				reference.J_L5 = Convert.ToInt32(L5);
				reference.xData = xData;
			}
		}
	}

	public static void Add_TK_Rebar_L1_L2_L3_L4_L5_L6(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal L2, decimal L3, decimal L4, decimal L5, decimal L6, string xData = "")
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.F_L1 = Convert.ToInt32(L1);
				reference.G_L2 = Convert.ToInt32(L2);
				reference.H_L3 = Convert.ToInt32(L3);
				reference.I_L4 = Convert.ToInt32(L4);
				reference.J_L5 = Convert.ToInt32(L5);
				reference.K_L6 = Convert.ToInt32(L6);
				reference.xData = xData;
			}
		}
	}

	public static void Add_TK_Rebar_L1_L2_L3_L4_L5_L6_L7(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal L2, decimal L3, decimal L4, decimal L5, decimal L6, decimal L7, string xData = "")
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.F_L1 = Convert.ToInt32(L1);
				reference.G_L2 = Convert.ToInt32(L2);
				reference.H_L3 = Convert.ToInt32(L3);
				reference.I_L4 = Convert.ToInt32(L4);
				reference.J_L5 = Convert.ToInt32(L5);
				reference.K_L6 = Convert.ToInt32(L6);
				reference.L_L7 = Convert.ToInt32(L7);
				reference.xData = xData;
			}
		}
	}

	public static void Add_TK_Rebar_L1_L2_L3_M(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal L2, decimal L3, decimal M, string xData = "")
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.F_L1 = Convert.ToInt32(L1);
				reference.G_L2 = Convert.ToInt32(L2);
				reference.H_L3 = Convert.ToInt32(L3);
				reference.M_M = Convert.ToInt32(M);
				reference.xData = xData;
			}
		}
	}

	public static void Add_TK_Rebar_L1_L2_L3_L4_M(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal L2, decimal L3, decimal L4, decimal M, string xData = "")
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.F_L1 = Convert.ToInt32(L1);
				reference.G_L2 = Convert.ToInt32(L2);
				reference.H_L3 = Convert.ToInt32(L3);
				reference.I_L4 = Convert.ToInt32(L4);
				reference.M_M = Convert.ToInt32(M);
				reference.xData = xData;
			}
		}
	}

	public static void Add_TK_Stirrup_L1_L2(int Type_ID, string SH, int Fi, int SL, int L1, int L2, string xData = "")
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.F_L1 = L1;
				reference.G_L2 = L2;
				reference.M_M = reference.Get_M();
				reference.xData = xData;
			}
		}
	}

	public static void Add_TK_Stirrup_L2(int Type_ID, string SH, int Fi, int SL, int L2, string xData = "")
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.G_L2 = L2;
				reference.M_M = reference.Get_M();
				reference.xData = xData;
			}
		}
	}

	public static void Add_TK_Stirrup_D(int Type_ID, string SH, int Fi, int SL, int D, string xData = "")
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.P_D = D;
				reference.M_M = reference.Get_M();
				reference.xData = xData;
			}
		}
	}

	public static void Add_TK_Stirrup_L1_L2(int Type_ID, string SH, int Fi, int SL, int L1, int L2)
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.F_L1 = L1;
				reference.G_L2 = L2;
				reference.M_M = reference.Get_M();
			}
		}
	}

	public static void Add_TK_Stirrup_L1_L2_L3(int Type_ID, string SH, int Fi, int SL, int L1, int L2, int L3)
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.F_L1 = L1;
				reference.G_L2 = L2;
				reference.H_L3 = L3;
				reference.M_M = reference.Get_M();
			}
		}
	}

	public static void Add_TK_Stirrup_L1_L2_M(int Type_ID, string SH, int Fi, int SL, int L1, int L2, int M)
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.F_L1 = L1;
				reference.G_L2 = L2;
				reference.M_M = M;
			}
		}
	}

	public static void Add_TK_Stirrup_L2_M(int Type_ID, string SH, int Fi, int SL, int L2, int M)
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.G_L2 = L2;
				reference.M_M = M;
			}
		}
	}

	public static void Add_TK_Stirrup_L1_L2_M_R(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal L2, decimal M, decimal R, string xData = "")
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.F_L1 = Convert.ToInt32(L1);
				reference.G_L2 = Convert.ToInt32(L2);
				reference.M_M = Convert.ToInt32(M);
				reference.N_R = Convert.ToInt32(R);
				reference.xData = xData;
			}
		}
	}

	public static void Add_TK_Stirrup_L1_L2_M_H(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal L2, decimal M, decimal H, string xData = "")
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.F_L1 = Convert.ToInt32(L1);
				reference.G_L2 = Convert.ToInt32(L2);
				reference.M_M = Convert.ToInt32(M);
				reference.Q_H = Convert.ToInt32(H);
				reference.xData = xData;
			}
		}
	}

	public static void Add_TK_Stirrup_L1_M(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal M, string xData = "")
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.F_L1 = Convert.ToInt32(L1);
				reference.M_M = Convert.ToInt32(M);
				reference.xData = xData;
			}
		}
	}

	public static void Add_TK_Stirrup_L1_M_H(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal M, decimal H, string xData = "")
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.F_L1 = Convert.ToInt32(L1);
				reference.M_M = Convert.ToInt32(M);
				reference.Q_H = Convert.ToInt32(H);
				reference.xData = xData;
			}
		}
	}

	public static void Add_TK_Stirrup_L1_L2_R(int Type_ID, string SH, int Fi, int SL, int L1, int L2, int R, string xData = "")
	{
		checked
		{
			if (SL != 0)
			{
				TK_Num++;
				TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
				ref STR_Thong_Ke_Info reference = ref TK_List[TK_Num];
				reference.A_Symbol = 2;
				reference.B_Name = SH;
				reference.C_Type = Type_ID;
				reference.D_Fi = Fi;
				reference.E_SL = SL;
				reference.F_L1 = L1;
				reference.G_L2 = L2;
				reference.N_R = R;
				reference.xData = xData;
			}
		}
	}

	public static void File_Thong_Ke_Export()
	{
		string file_Name = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(2568);
		CTK_Save_File_Ex(file_Name);
	}

	public static void CTK_Save_File_Ex(string File_Name)
	{
		if (File.Exists(File_Name))
		{
			File.Delete(File_Name);
		}
		StreamWriter streamWriter = new StreamWriter(File_Name, append: true, Encoding.UTF8);
		string text = "";
		int tK_Num = TK_Num;
		for (int i = 1; i <= tK_Num; i = checked(i + 1))
		{
			text = TK_List[i].Get_to_String();
			streamWriter.WriteLine(text);
		}
		streamWriter.Close();
	}

	public static void CTK_Open_File_Ex(string File_Name)
	{
		TK_Num = 0;
		StreamReader streamReader = new StreamReader(File_Name, detectEncodingFromByteOrderMarks: true);
		string text = "";
		checked
		{
			do
			{
				text = streamReader.ReadLine();
				if (!((Operators.CompareString(text, null, TextCompare: false) == 0) | (Operators.CompareString(text, "", TextCompare: false) == 0)))
				{
					TK_Num++;
					TK_List = (STR_Thong_Ke_Info[])Utils.CopyArray(TK_List, new STR_Thong_Ke_Info[TK_Num + 1]);
					TK_List[TK_Num].Set_from_String(text);
				}
			}
			while (text != null);
			streamReader.Close();
		}
	}

	internal static bool GNav0b69pg7w6XcKOOwf()
	{
		return lYEYhe69Q2cqIRpmAQep == null;
	}

	internal static clsCTK IPIMgd69I6fuqAJXpniR()
	{
		return lYEYhe69Q2cqIRpmAQep;
	}
}
