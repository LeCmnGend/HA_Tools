using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common;

public class clsSTK
{
	public struct STR_Thong_Ke_Info
	{
		public int A_Symbol;

		public string B_Name;

		public int C_Type;

		public int D_SL;

		public decimal E_mo;

		public decimal F_size1;

		public decimal G_size2;

		public decimal H_size3;

		public decimal I_size4;

		public int J_L;

		internal static object OC0R3S6fmjRwBV95YeQo;

		public STR_Thong_Ke_Info(string xText)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			this = default;
			Set_from_String(xText);
		}

		public int Get_CK_Start_ID(int Header_ID)
		{
			if (Header_ID < TK_Num)
			{
				return checked(Header_ID + 1);
			}
			return 0;
		}

		public int Get_CK_End_ID(int Header_ID)
		{
			int num = 0;
			checked
			{
				int num2 = Header_ID + 1;
				int tK_Num = TK_Num;
				for (int i = num2; i <= tK_Num; i++)
				{
					if (TK_List[i].A_Symbol == 1)
					{
						num = i - 1;
						break;
					}
				}
				if (num == 0)
				{
					num = TK_Num;
				}
				return num;
			}
		}

		public string Get_to_String()
		{
			string text = Conversions.ToString(A_Symbol);
			text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304) + B_Name;
			text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304) + Conversions.ToString(C_Type);
			text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304) + Conversions.ToString(D_SL);
			text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304) + Conversions.ToString(E_mo);
			text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304) + Conversions.ToString(F_size1);
			text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304) + Conversions.ToString(G_size2);
			text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304) + Conversions.ToString(H_size3);
			text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304) + Conversions.ToString(I_size4);
			return text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304) + Conversions.ToString(J_L);
		}

		public void Set_from_String(string xText)
		{
			string[] xText2 = xText.Split('$');
			int xIndex = -1;
			try
			{
				ref int a_Symbol = ref A_Symbol;
				ref int reference = ref a_Symbol;
				object Return_Value = a_Symbol;
				clsFunc.Return_Value_from_Array(xText2, ref xIndex, ref Return_Value);
				reference = Conversions.ToInteger(Return_Value);
				ref string b_Name = ref B_Name;
				Return_Value = b_Name;
				clsFunc.Return_Value_from_Array(xText2, ref xIndex, ref Return_Value);
				b_Name = Conversions.ToString(Return_Value);
				ref int c_Type = ref C_Type;
				reference = ref c_Type;
				Return_Value = c_Type;
				clsFunc.Return_Value_from_Array(xText2, ref xIndex, ref Return_Value);
				reference = Conversions.ToInteger(Return_Value);
				ref int d_SL = ref D_SL;
				reference = ref d_SL;
				Return_Value = d_SL;
				clsFunc.Return_Value_from_Array(xText2, ref xIndex, ref Return_Value);
				reference = Conversions.ToInteger(Return_Value);
				ref decimal e_mo = ref E_mo;
				ref decimal reference2 = ref e_mo;
				Return_Value = e_mo;
				clsFunc.Return_Value_from_Array(xText2, ref xIndex, ref Return_Value);
				reference2 = Conversions.ToDecimal(Return_Value);
				ref decimal f_size = ref F_size1;
				reference2 = ref f_size;
				Return_Value = f_size;
				clsFunc.Return_Value_from_Array(xText2, ref xIndex, ref Return_Value);
				reference2 = Conversions.ToDecimal(Return_Value);
				ref decimal g_size = ref G_size2;
				reference2 = ref g_size;
				Return_Value = g_size;
				clsFunc.Return_Value_from_Array(xText2, ref xIndex, ref Return_Value);
				reference2 = Conversions.ToDecimal(Return_Value);
				ref decimal h_size = ref H_size3;
				reference2 = ref h_size;
				Return_Value = h_size;
				clsFunc.Return_Value_from_Array(xText2, ref xIndex, ref Return_Value);
				reference2 = Conversions.ToDecimal(Return_Value);
				ref decimal i_size = ref I_size4;
				reference2 = ref i_size;
				Return_Value = i_size;
				clsFunc.Return_Value_from_Array(xText2, ref xIndex, ref Return_Value);
				reference2 = Conversions.ToDecimal(Return_Value);
				ref int j_L = ref J_L;
				reference = ref j_L;
				Return_Value = j_L;
				clsFunc.Return_Value_from_Array(xText2, ref xIndex, ref Return_Value);
				reference = Conversions.ToInteger(Return_Value);
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
		}

		static STR_Thong_Ke_Info()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool ft08Nf6fcleJnFx6UAkp()
		{
			return OC0R3S6fmjRwBV95YeQo == null;
		}

		internal static object MahTyx6fWVFc8iltw21S()
		{
			return OC0R3S6fmjRwBV95YeQo;
		}
	}

	public class cSTR_SteelLib
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int int32Field_0593;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_0594;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int int32Field_0595;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0596;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0597;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0598;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0599;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0600;

		private static cSTR_SteelLib p6Fome6fYSyqFRGPZLrN;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0593;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0593 = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0594;
			}
			[CompilerGenerated]
			set
			{
				stringField_0594 = value;
			}
		}

		public int type_id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0595;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0595 = value;
			}
		}

		public decimal mo
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0596;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0596 = value;
			}
		}

		public decimal size1
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0597;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0597 = value;
			}
		}

		public decimal size2
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0598;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0598 = value;
			}
		}

		public decimal size3
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0599;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0599 = value;
			}
		}

		public decimal size4
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0600;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0600 = value;
			}
		}

		public cSTR_SteelLib()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		static cSTR_SteelLib()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool YY0qou6fnny2LeefDVrS()
		{
			return p6Fome6fYSyqFRGPZLrN == null;
		}

		internal static cSTR_SteelLib wasrjv6fBo0Y3ZkFn25Z()
		{
			return p6Fome6fYSyqFRGPZLrN;
		}
	}

	public static string SYS_FileName;

	public static string SYS_File_STK_Export;

	public static string SYS_File_STK_Export_2;

	public static string SYS_File_STK_UserDefine;

	public static clsKCS_Database Data_SteelLib;

	public static STR_Thong_Ke_Info[] TK_List;

	public static int TK_Num;

	public static STR_Thong_Ke_Info[] TK_Hidden_List;

	public static int TK_Hidden_Num;

	public static int SYS_TK_Type;

	public static ArrayList SYS_Data_Array;

	public const int SYS_ID_TK_SYMBOL_CK = 1;

	public const int SYS_ID_TK_SYMBOL_TK = 2;

	public const int SYS_ID_TYPE_01_GOC_DEU_CANH = 1;

	public const int SYS_ID_TYPE_02_GOC_KHONG_DEU_CANH = 2;

	public const int SYS_ID_TYPE_03_CHU_I = 3;

	public const int SYS_ID_TYPE_04_CHU_H = 4;

	public const int SYS_ID_TYPE_05_CHU_C = 5;

	public const int SYS_ID_TYPE_06_CHU_C_CANH_SONG_SONG = 6;

	public const int SYS_ID_TYPE_07_HOP = 7;

	public const int SYS_ID_TYPE_08_XA_GO_C = 8;

	public const int SYS_ID_TYPE_09_XA_GO_Z = 9;

	public const int SYS_ID_TYPE_10_THEP_ONG = 10;

	public const int SYS_ID_TYPE_11_THEP_TO_HOP = 11;

	public const int SYS_ID_TYPE_12_THEP_BAN = 12;

	public const int SYS_ID_TYPE_13_BULONG = 13;

	public const int SYS_ID_TYPE_98_DIEN_TICH_VA_CHIEU_DAY = 98;

	public const int SYS_ID_TYPE_99_USER_DEFINE = 99;

	public const int SYS_ID_TYPE_91_USER_DEFINE2 = 91;

	internal static clsSTK rFDvQj6e5c7oUw20fQt5;

	static clsSTK()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		SYS_File_STK_Export = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24410);
		SYS_File_STK_Export_2 = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24478);
		SYS_File_STK_UserDefine = Helper_Func.Return_App_Path() + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24548);
		Data_SteelLib = new clsKCS_Database(typeof(cSTR_SteelLib));
		TK_List = new STR_Thong_Ke_Info[10001];
		TK_Num = 0;
		TK_Hidden_List = new STR_Thong_Ke_Info[1001];
		SYS_Data_Array = new ArrayList();
	}

	public clsSTK()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static void STK_Add_Element(string xlabel, int Quantity)
	{
		STR_Thong_Ke_Info sTR_Thong_Ke_Info = generatedMethod_0592(xlabel, Quantity);
		SYS_Data_Array.Add(sTR_Thong_Ke_Info.Get_to_String());
	}

	public static void STK_Add_Plate_L1_L2_T(string xlabel, int Quantity, decimal L1, decimal L2, decimal T)
	{
		STR_Thong_Ke_Info sTR_Thong_Ke_Info = bFTWpfbogI(xlabel, Quantity, 12, L1, L2, T, 0m, 0, 0m);
		SYS_Data_Array.Add(sTR_Thong_Ke_Info.Get_to_String());
	}

	public static void STK_Add_Plate_A_T(string xlabel, int Quantity, decimal A, int T)
	{
		STR_Thong_Ke_Info sTR_Thong_Ke_Info = bFTWpfbogI(xlabel, Quantity, 98, A, new decimal(T), 0m, 0m, 0, 0m);
		SYS_Data_Array.Add(sTR_Thong_Ke_Info.Get_to_String());
	}

	public static void STK_Add_Bolt(string xlabel, int Quantity, decimal Fi, int L)
	{
		STR_Thong_Ke_Info sTR_Thong_Ke_Info = bFTWpfbogI(xlabel, Quantity, 13, Fi, 0m, 0m, 0m, L, 0m);
		SYS_Data_Array.Add(sTR_Thong_Ke_Info.Get_to_String());
	}

	public static void STK_Add_Purlin_C(string xlabel, int quantity, decimal H, decimal B, decimal H1, decimal t, int L)
	{
		decimal num = new decimal(Convert.ToDouble(decimal.Multiply(decimal.Add(decimal.Add(H, decimal.Multiply(2m, B)), H1), t)) * 0.001 * 7.85);
		STR_Thong_Ke_Info sTR_Thong_Ke_Info = bFTWpfbogI(xlabel, quantity, 8, H, B, H1, t, L, num);
		SYS_Data_Array.Add(sTR_Thong_Ke_Info.Get_to_String());
	}

	public static void STK_Add_Purlin_Z(string xlabel, int quantity, decimal H, decimal B1, decimal B, decimal H1, decimal t, int L)
	{
		decimal num = new decimal(Convert.ToDouble(decimal.Multiply(decimal.Add(decimal.Add(decimal.Add(H, B1), B), H1), t)) * 0.001 * 7.85);
		STR_Thong_Ke_Info sTR_Thong_Ke_Info = bFTWpfbogI(xlabel, quantity, 9, H, B1, H1, t, L, num);
		SYS_Data_Array.Add(sTR_Thong_Ke_Info.Get_to_String());
	}

	private static STR_Thong_Ke_Info generatedMethod_0592(object P_0, int P_1)
	{
		STR_Thong_Ke_Info result = default;
		result.A_Symbol = 1;
		result.B_Name = (string)P_0;
		result.D_SL = P_1;
		return result;
	}

	private static STR_Thong_Ke_Info bFTWpfbogI(object P_0, int P_1, int P_2, decimal P_3, decimal P_4, decimal P_5, decimal P_6, int P_7, decimal P_8)
	{
		STR_Thong_Ke_Info result = default;
		result.A_Symbol = 2;
		result.B_Name = (string)P_0;
		result.C_Type = P_2;
		result.D_SL = P_1;
		result.E_mo = P_8;
		result.F_size1 = P_3;
		result.G_size2 = P_4;
		result.H_size3 = P_5;
		result.I_size4 = P_6;
		result.J_L = P_7;
		return result;
	}

	public static void STK_NewFile()
	{
		SYS_Data_Array = new ArrayList();
	}

	public static void STK_ExportFile()
	{
		string sYS_File_STK_Export_ = SYS_File_STK_Export_2;
		if (File.Exists(sYS_File_STK_Export_))
		{
			try
			{
				File.Delete(sYS_File_STK_Export_);
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
				return;
			}
		}
		StreamWriter streamWriter = new StreamWriter(sYS_File_STK_Export_, append: true, Encoding.UTF8);
		foreach (object item in SYS_Data_Array)
		{
			string value = Conversions.ToString(item);
			streamWriter.WriteLine(value);
		}
		streamWriter.Close();
	}

	public static void STK_Save_SteelLib()
	{
		string file_name = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24582);
		ArrayList arrayList = new ArrayList();
		foreach (cSTR_SteelLib item in Data_SteelLib.Select_All())
		{
			arrayList.Add(clsKCS_DATA_Tag_v2.DataTag_Class_to_DataTagObject(item).Get_to_String());
		}
		Helper_File.Save_File_Ex(file_name, arrayList);
	}

	public static void STK_Load_SteelLib()
	{
		string file_name = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24582);
		ArrayList arrayList = Helper_File.Load_File_Ex(file_name);
		if (arrayList == null)
		{
			return;
		}
		Data_SteelLib.Clear();
		foreach (object item in arrayList)
		{
			string xText = Conversions.ToString(item);
			cSTR_SteelLib xvalue = (cSTR_SteelLib)clsKCS_DATA_Tag_v2.DataTag_String_to_Class<cSTR_SteelLib>(xText);
			Data_SteelLib.Add_Row(xvalue);
		}
	}

	internal static bool GdnnSE6emsfJS3Ts39fS()
	{
		return rFDvQj6e5c7oUw20fQt5 == null;
	}

	internal static clsSTK x9FfCx6ecPQu3AfqGbI3()
	{
		return rFDvQj6e5c7oUw20fQt5;
	}
}
