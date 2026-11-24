using System;
using System.Collections;
using System.IO;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using GeneratedNamespace_0024;
using TEgiIpq4XelSMI4I2c7;
using GeneratedNamespace_0032;
using GeneratedNamespace_0080;

namespace kcs_common;

public class clsKCS_Config
{
	public struct STR_KCS_CONFIG_STATE
	{
		public bool login_state;

		public int login_id;

		public int config_profile_id;

		private static object B1kG5d6fxcaNVbLy17Ze;

		public STR_KCS_CONFIG_STATE(bool new_state, int new_id, int new_profile_id)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			this = default;
			login_state = new_state;
			login_id = new_id;
			config_profile_id = new_profile_id;
		}

		public void Set_Default()
		{
			login_state = false;
			login_id = 0;
			config_profile_id = 0;
		}

		public string Get_to_String()
		{
			ArrayList arrayList = new ArrayList();
			arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31680), Conversions.ToString(login_state)));
			arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31706), Conversions.ToString(login_id)));
			arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31726), Conversions.ToString(config_profile_id)));
			return DBCTCHnml0Rnqd9kFvb.stWnWKFc7o(arrayList);
		}

		public void Set_from_String(string xText)
		{
			ArrayList arrayList = DBCTCHnml0Rnqd9kFvb.haMnYvdSUP(xText);
			foreach (object item in arrayList)
			{
				clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG = ((item == null) ? default(clsSYS_DATA_Tag.STR_DATA_TAG) : ((clsSYS_DATA_Tag.STR_DATA_TAG)item));
				string data_value = sTR_DATA_TAG.data_value;
				string data_tag = sTR_DATA_TAG.data_tag;
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31680), TextCompare: false) == 0)
				{
					login_state = Conversions.ToBoolean(data_value);
				}
				else if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31706), TextCompare: false) == 0)
				{
					login_id = Conversions.ToInteger(data_value);
				}
				else if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31726), TextCompare: false) == 0)
				{
					config_profile_id = Conversions.ToInteger(data_value);
				}
			}
		}

		public void Load()
		{
			string file_KCS_Config_State = File_KCS_Config_State;
			if (File.Exists(file_KCS_Config_State))
			{
				StreamReader streamReader = new StreamReader(file_KCS_Config_State, detectEncodingFromByteOrderMarks: true);
				try
				{
					string from_String = streamReader.ReadLine();
					Set_from_String(from_String);
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					Set_Default();
					ProjectData.ClearProjectError();
				}
				streamReader.Close();
			}
			else
			{
				Set_Default();
			}
		}

		public void Save()
		{
			string file_KCS_Config_State = File_KCS_Config_State;
			if (File.Exists(file_KCS_Config_State))
			{
				try
				{
					File.Delete(file_KCS_Config_State);
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					ProjectData.ClearProjectError();
					return;
				}
			}
			StreamWriter streamWriter = new StreamWriter(file_KCS_Config_State, append: true, Encoding.UTF8);
			string to_String = Get_to_String();
			streamWriter.WriteLine(to_String);
			streamWriter.Close();
		}

		static STR_KCS_CONFIG_STATE()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool M4FP836fbuSySwk4Z3xE()
		{
			return B1kG5d6fxcaNVbLy17Ze == null;
		}

		internal static object HPCF326f29X5cnxCaMdU()
		{
			return B1kG5d6fxcaNVbLy17Ze;
		}
	}

	public static string File_KCS_Config_State;

	private static string stringField_0604;

	public static string SYS_File_Style_Default;

	private static string rsSWRsIjpm;

	private static string stringField_0605;

	private static string stringField_0606;

	private static string stringField_0607;

	private static string stringField_0608;

	internal static clsKCS_Config oA4eIH6e2KOR82nvthpP;

	static clsKCS_Config()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		File_KCS_Config_State = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26628);
		stringField_0604 = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26708);
		SYS_File_Style_Default = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26776);
		rsSWRsIjpm = clsSYS_VAR.SQL_Data_ServerName;
		stringField_0605 = clsSYS_VAR.SQL_Data_UserName;
		stringField_0606 = clsSYS_VAR.SQL_Data_Password;
		stringField_0607 = clsSYS_VAR.SQL_Data_DatabaseName;
		stringField_0608 = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26842);
	}

	public clsKCS_Config()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static void File_Save_KCS_Config()
	{
		string value = KCS_Config_Get_to_String();
		if (File.Exists(clsSYS_VAR.File_KCS_Config))
		{
			File.Delete(clsSYS_VAR.File_KCS_Config);
		}
		StreamWriter streamWriter = new StreamWriter(clsSYS_VAR.File_KCS_Config, append: true, Encoding.UTF8);
		streamWriter.WriteLine(value);
		streamWriter.Close();
	}

	public static void File_Save_KCS_Config_wOnline()
	{
		string value = KCS_Config_Get_to_String();
		STR_KCS_CONFIG_STATE sTR_KCS_CONFIG_STATE = default;
		sTR_KCS_CONFIG_STATE.Load();
		if (sTR_KCS_CONFIG_STATE.login_state & (sTR_KCS_CONFIG_STATE.config_profile_id > 0))
		{
			SQL_Config_Profile_Update(sTR_KCS_CONFIG_STATE.config_profile_id, "", value);
		}
		if (File.Exists(clsSYS_VAR.File_KCS_Config))
		{
			File.Delete(clsSYS_VAR.File_KCS_Config);
		}
		StreamWriter streamWriter = new StreamWriter(clsSYS_VAR.File_KCS_Config, append: true, Encoding.UTF8);
		streamWriter.WriteLine(value);
		streamWriter.Close();
	}

	public static void File_Load_KCS_Config()
	{
		if (File.Exists(clsSYS_VAR.File_KCS_Config))
		{
			StreamReader streamReader = new StreamReader(clsSYS_VAR.File_KCS_Config, detectEncodingFromByteOrderMarks: true);
			try
			{
				string xText = streamReader.ReadLine();
				KCS_Config_Set_from_String(xText);
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				KCS_Config_Default();
				ProjectData.ClearProjectError();
			}
			streamReader.Close();
		}
		else
		{
			KCS_Config_Default();
		}
	}

	public static void File_Load_KCS_Config_wOnline()
	{
		STR_KCS_CONFIG_STATE sTR_KCS_CONFIG_STATE = default;
		sTR_KCS_CONFIG_STATE.Load();
		if (sTR_KCS_CONFIG_STATE.login_state & (sTR_KCS_CONFIG_STATE.config_profile_id > 0))
		{
			string text = SQL_Config_Profile_Get_byID(sTR_KCS_CONFIG_STATE.config_profile_id);
			if (Operators.CompareString(text, "", TextCompare: false) != 0)
			{
				KCS_Config_Set_from_String(DBCTCHnml0Rnqd9kFvb.yuSnk2WB1n(text, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22040)));
				if (clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE.IndexOf(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10056)) < 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE = SYS_File_Style_Default;
				}
				if (Operators.CompareString(clsSYS_VAR.SYS_L_BORDER, "", TextCompare: false) == 0)
				{
					KCS_STYLE_DEFAULT();
				}
				return;
			}
		}
		if (!File.Exists(clsSYS_VAR.File_KCS_Config))
		{
			KCS_Config_Default();
			return;
		}
		StreamReader streamReader = new StreamReader(clsSYS_VAR.File_KCS_Config, detectEncodingFromByteOrderMarks: true);
		try
		{
			string xText = streamReader.ReadLine();
			KCS_Config_Set_from_String(xText);
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			KCS_Config_Default();
			ProjectData.ClearProjectError();
		}
		streamReader.Close();
	}

	public static bool SQL_Config_Profile_Upload(int user_id, string name, string value)
	{
		clsFunc_SQL.SQL_Connect_Start(rsSWRsIjpm, stringField_0605, stringField_0606, stringField_0607);
		ArrayList arrayList = new ArrayList();
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25730), Conversions.ToString(user_id)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26866), GeneratedType_0103.PbWBlumxIi(name)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22040), GeneratedType_0103.PbWBlumxIi(value)));
		bool result = clsFunc_SQL.SQL_InsertData(stringField_0608, arrayList) != 0;
		clsFunc_SQL.SQL_Connect_Close();
		return result;
	}

	public static ArrayList SQL_Config_Profile_Get_Array(int user_id)
	{
		clsFunc_SQL.SQL_Connect_Start(rsSWRsIjpm, stringField_0605, stringField_0606, stringField_0607);
		string[] colname_list = new string[3]
		{
			LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310),
			LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26866),
			LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22040)
		};
		string condition = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26878) + Conversions.ToString(user_id);
		ArrayList result = clsFunc_SQL.SQL_GetData(stringField_0608, condition, colname_list);
		clsFunc_SQL.SQL_Connect_Close();
		return result;
	}

	public static string SQL_Config_Profile_Get_byID(int profile_id)
	{
		string result = "";
		clsFunc_SQL.SQL_Connect_Start(rsSWRsIjpm, stringField_0605, stringField_0606, stringField_0607);
		string[] colname_list = new string[3]
		{
			LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310),
			LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26866),
			LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22040)
		};
		string condition = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26914) + Conversions.ToString(profile_id);
		ArrayList arrayList = clsFunc_SQL.SQL_GetData(stringField_0608, condition, colname_list);
		if (arrayList.Count > 0)
		{
			result = Conversions.ToString(arrayList[0]);
		}
		clsFunc_SQL.SQL_Connect_Close();
		return result;
	}

	public static bool SQL_Config_Profile_Update(int profile_id, string name, string value)
	{
		clsFunc_SQL.SQL_Connect_Start(rsSWRsIjpm, stringField_0605, stringField_0606, stringField_0607);
		ArrayList arrayList = new ArrayList();
		if (Operators.CompareString(name, "", TextCompare: false) != 0)
		{
			arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26866), GeneratedType_0103.PbWBlumxIi(name)));
		}
		if (Operators.CompareString(value, "", TextCompare: false) != 0)
		{
			arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22040), GeneratedType_0103.PbWBlumxIi(value)));
		}
		string condition = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26914) + Conversions.ToString(profile_id);
		bool result = clsFunc_SQL.SQL_UpdateData(stringField_0608, arrayList, condition);
		clsFunc_SQL.SQL_Connect_Close();
		return result;
	}

	private static string generatedMethod_0609()
	{
		ArrayList arrayList = new ArrayList();
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4500), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4588), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4674), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4766), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4836), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4908), clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4988), clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5070), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5150), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5220), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5296), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5372), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_San)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5438), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5518), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5602), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5670), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5738), GeneratedType_0100.dPQYhod9Uh(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5788))));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5794), clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5848), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5904), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5968), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_BIG)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6032), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_Text_Space)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6086), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_Text_WidthFactor)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6152), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Space)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6204), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6254), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6302), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_BorderGap)));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6354), Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght)));
		return DBCTCHnml0Rnqd9kFvb.stWnWKFc7o(arrayList);
	}

	private static void OMUWdZPqmF(object P_0)
	{
		ArrayList arrayList = DBCTCHnml0Rnqd9kFvb.haMnYvdSUP(P_0);
		foreach (object item in arrayList)
		{
			clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG = ((item != null) ? ((clsSYS_DATA_Tag.STR_DATA_TAG)item) : default(clsSYS_DATA_Tag.STR_DATA_TAG));
			string data_value = sTR_DATA_TAG.data_value;
			string data_tag = sTR_DATA_TAG.data_tag;
			switch (_003CPrivateImplementationDetails_003E_007B242467CC_002D05D7_002DB056_002D958D_002DF4470D4BDE9E_007D.ComputeStringHash(data_tag))
			{
			case 1603194788u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6302), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_BorderGap = Conversions.ToDecimal(data_value);
				}
				break;
			case 1488217776u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6254), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext = Conversions.ToDecimal(data_value);
				}
				break;
			case 1408221834u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4500), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type = Conversions.ToInteger(data_value);
				}
				break;
			case 1810848762u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5794), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE = data_value;
				}
				break;
			case 1699924795u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5070), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong = Conversions.ToInteger(data_value);
				}
				break;
			case 2161423890u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4588), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien = Conversions.ToBoolean(data_value);
				}
				break;
			case 1917027698u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4766), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK = Conversions.ToInteger(data_value);
				}
				break;
			case 459820497u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5438), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc = Conversions.ToInteger(data_value);
				}
				break;
			case 250965205u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5738), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array = GeneratedType_0100.XJnYjDdWBp(data_value, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5788));
				}
				break;
			case 234860177u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6086), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_Text_WidthFactor = Conversions.ToDecimal(data_value);
				}
				break;
			case 507962101u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5518), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi = Conversions.ToInteger(data_value);
				}
				break;
			case 495837944u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5220), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan = Conversions.ToInteger(data_value);
				}
				break;
			case 1210985884u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5150), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo = Conversions.ToInteger(data_value);
				}
				break;
			case 1019714528u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5296), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong = Conversions.ToInteger(data_value);
				}
				break;
			case 3628602321u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4836), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT = Conversions.ToInteger(data_value);
				}
				break;
			case 3571724998u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4908), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh = data_value;
				}
				break;
			case 3848156729u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5848), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT = Conversions.ToDecimal(data_value);
				}
				break;
			case 3641832461u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6204), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot = Conversions.ToDecimal(data_value);
				}
				break;
			case 3209024052u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6032), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_Text_Space = Conversions.ToDecimal(data_value);
				}
				break;
			case 3015179753u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6152), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_DIM_Space = Conversions.ToDecimal(data_value);
				}
				break;
			case 2511802894u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6354), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght = Conversions.ToInteger(data_value);
				}
				break;
			case 3981646622u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4988), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach = data_value;
				}
				break;
			case 3973734394u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5372), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_San = Conversions.ToInteger(data_value);
				}
				break;
			case 3918033043u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4674), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut = Conversions.ToDecimal(data_value);
				}
				break;
			case 4084618138u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5602), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1 = Conversions.ToInteger(data_value);
				}
				break;
			case 4067840519u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5670), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2 = Conversions.ToInteger(data_value);
				}
				break;
			case 4135861428u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5968), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_BIG = Conversions.ToDecimal(data_value);
				}
				break;
			case 4128853848u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5904), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID = Conversions.ToDecimal(data_value);
				}
				break;
			}
		}
	}

	private static void generatedMethod_0610(object P_0)
	{
		ArrayList arrayList = DBCTCHnml0Rnqd9kFvb.haMnYvdSUP(P_0);
		foreach (object item in arrayList)
		{
			clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG = ((item != null) ? ((clsSYS_DATA_Tag.STR_DATA_TAG)item) : default(clsSYS_DATA_Tag.STR_DATA_TAG));
			string data_value = sTR_DATA_TAG.data_value;
			string data_tag = sTR_DATA_TAG.data_tag;
			switch (_003CPrivateImplementationDetails_003E_007B242467CC_002D05D7_002DB056_002D958D_002DF4470D4BDE9E_007D.ComputeStringHash(data_tag))
			{
			case 1576195119u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7264), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_TEXT_SLCK = data_value;
				}
				break;
			case 1428043137u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7176), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_STEEL_TOP = data_value;
				}
				break;
			case 1727270021u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6840), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_LANH_TO = data_value;
				}
				break;
			case 1718781314u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7460), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_THONGKE_THIN = data_value;
				}
				break;
			case 1617144915u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7500), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_HATCH_COLUMN = data_value;
				}
				break;
			case 2311736045u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7240), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_TEXT = data_value;
				}
				break;
			case 2229802472u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6974), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_SSD = data_value;
				}
				break;
			case 2160869982u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7098), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_STEEL_HIDDEN = data_value;
				}
				break;
			case 2115520177u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7210), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_STIRRUP = data_value;
				}
				break;
			case 2053870041u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6936), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_SOTHEP_TEXT = data_value;
				}
				break;
			case 1754691752u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6732), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_DIM = data_value;
				}
				break;
			case 2846604461u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7330), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_TEXT_THCT = data_value;
				}
				break;
			case 2587361394u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7606), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_TEXT_BANVE_TEN = data_value;
				}
				break;
			case 3238615497u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6996), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_SSD_HIDDEN = data_value;
				}
				break;
			case 3219029622u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6526), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_AXIS_SUB = data_value;
				}
				break;
			case 3173537809u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7708), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_HATCH_PILE = data_value;
				}
				break;
			case 3561039278u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6660), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_COLUMN_FINISH = data_value;
				}
				break;
			case 3336219793u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6808), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_KHONG_IN = data_value;
				}
				break;
			case 3263097709u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7058), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_STEEL_BOTTOM = data_value;
				}
				break;
			case 4230679885u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7032), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_STEEL = data_value;
				}
				break;
			case 3846027420u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6582), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_BORDER = data_value;
				}
				break;
			case 3802249638u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6780), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_HIDDEN = data_value;
				}
				break;
			case 314517727u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7396), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_TEXT_TMCS = data_value;
				}
				break;
			case 66551838u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7540), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_WALL = data_value;
				}
				break;
			case 398315818u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6894), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_SOTHEP_CIRCLE = data_value;
				}
				break;
			case 384605320u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7430), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_THONGKE = data_value;
				}
				break;
			case 376073992u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6452), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_AXIS_CIRCLE = data_value;
				}
				break;
			case 438639236u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6632), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_COLUMN = data_value;
				}
				break;
			case 426588853u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7564), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_TEXT_BANVE_SO = data_value;
				}
				break;
			case 598560193u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6558), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_BEAM = data_value;
				}
				break;
			case 547625970u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6490), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_AXIS_LABEL = data_value;
				}
				break;
			case 542307454u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7744), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_Plotter_Block = data_value;
				}
				break;
			case 1131284988u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7298), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_TEXT_TCK = data_value;
				}
				break;
			case 1119195468u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7786), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_Plotter = data_value;
				}
				break;
			case 1115704526u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6870), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_PILE = data_value;
				}
				break;
			case 1379039052u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6610), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_CHI = data_value;
				}
				break;
			case 1325646115u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6702), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_COMMENT = data_value;
				}
				break;
			case 1160825027u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6428), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_AXIS = data_value;
				}
				break;
			case 990405587u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7674), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_XREF_LOCK = data_value;
				}
				break;
			case 863828822u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7364), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_TEXT_TMC = data_value;
				}
				break;
			case 1091979532u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6754), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_HATCH = data_value;
				}
				break;
			case 1054065343u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7138), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_STEEL_SNODE = data_value;
				}
				break;
			case 1038360843u:
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7650), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_L_XREF = data_value;
				}
				break;
			}
		}
	}

	private static string CBJWbRHwXM()
	{
		ArrayList arrayList = new ArrayList();
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6428), clsSYS_VAR.SYS_L_AXIS));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6452), clsSYS_VAR.SYS_L_AXIS_CIRCLE));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6490), clsSYS_VAR.SYS_L_AXIS_LABEL));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6526), clsSYS_VAR.SYS_L_AXIS_SUB));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6558), clsSYS_VAR.SYS_L_BEAM));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6582), clsSYS_VAR.SYS_L_BORDER));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6610), clsSYS_VAR.SYS_L_CHI));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6632), clsSYS_VAR.SYS_L_COLUMN));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6660), clsSYS_VAR.SYS_L_COLUMN_FINISH));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6732), clsSYS_VAR.SYS_L_DIM));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6754), clsSYS_VAR.SYS_L_HATCH));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6780), clsSYS_VAR.SYS_L_HIDDEN));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6808), clsSYS_VAR.SYS_L_KHONG_IN));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6840), clsSYS_VAR.SYS_L_LANH_TO));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6870), clsSYS_VAR.SYS_L_PILE));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6894), clsSYS_VAR.SYS_L_SOTHEP_CIRCLE));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6936), clsSYS_VAR.SYS_L_SOTHEP_TEXT));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6974), clsSYS_VAR.SYS_L_SSD));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6996), clsSYS_VAR.SYS_L_SSD_HIDDEN));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7032), clsSYS_VAR.SYS_L_STEEL));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7058), clsSYS_VAR.SYS_L_STEEL_BOTTOM));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7098), clsSYS_VAR.SYS_L_STEEL_HIDDEN));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7138), clsSYS_VAR.SYS_L_STEEL_SNODE));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7176), clsSYS_VAR.SYS_L_STEEL_TOP));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7210), clsSYS_VAR.SYS_L_STIRRUP));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7240), clsSYS_VAR.SYS_L_TEXT));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7264), clsSYS_VAR.SYS_L_TEXT_SLCK));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7298), clsSYS_VAR.SYS_L_TEXT_TCK));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7330), clsSYS_VAR.SYS_L_TEXT_THCT));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7364), clsSYS_VAR.SYS_L_TEXT_TMC));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7396), clsSYS_VAR.SYS_L_TEXT_TMCS));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7430), clsSYS_VAR.SYS_L_THONGKE));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7460), clsSYS_VAR.SYS_L_THONGKE_THIN));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7500), clsSYS_VAR.SYS_L_HATCH_COLUMN));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7540), clsSYS_VAR.SYS_L_WALL));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7564), clsSYS_VAR.SYS_L_TEXT_BANVE_SO));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7606), clsSYS_VAR.SYS_L_TEXT_BANVE_TEN));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(6702), clsSYS_VAR.SYS_L_COMMENT));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7650), clsSYS_VAR.SYS_L_XREF));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7674), clsSYS_VAR.SYS_L_XREF_LOCK));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7708), clsSYS_VAR.SYS_L_HATCH_PILE));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7744), clsSYS_VAR.SYS_L_Plotter_Block));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7786), clsSYS_VAR.SYS_L_Plotter));
		return DBCTCHnml0Rnqd9kFvb.stWnWKFc7o(arrayList);
	}

	private static string generatedMethod_0611()
	{
		ArrayList arrayList = new ArrayList();
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7816), clsSYS_VAR.SYS_TextStyle));
		return DBCTCHnml0Rnqd9kFvb.stWnWKFc7o(arrayList);
	}

	private static void generatedMethod_0612(object P_0)
	{
		ArrayList arrayList = DBCTCHnml0Rnqd9kFvb.haMnYvdSUP(P_0);
		foreach (object item in arrayList)
		{
			clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG = ((item != null) ? ((clsSYS_DATA_Tag.STR_DATA_TAG)item) : default(clsSYS_DATA_Tag.STR_DATA_TAG));
			string data_value = sTR_DATA_TAG.data_value;
			string data_tag = sTR_DATA_TAG.data_tag;
			if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7816), TextCompare: false) == 0)
			{
				clsSYS_VAR.SYS_TextStyle = data_value;
			}
		}
	}

	private static string iQMWapxcVY()
	{
		ArrayList arrayList = new ArrayList();
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7846), clsSYS_VAR.SYS_HatchPattern_BetongCotThep));
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7910), clsSYS_VAR.SYS_HatchPattern_BetongLot));
		return DBCTCHnml0Rnqd9kFvb.stWnWKFc7o(arrayList);
	}

	private static void esFWCXpHow(object P_0)
	{
		ArrayList arrayList = DBCTCHnml0Rnqd9kFvb.haMnYvdSUP(P_0);
		foreach (object item in arrayList)
		{
			clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG = ((item != null) ? ((clsSYS_DATA_Tag.STR_DATA_TAG)item) : default(clsSYS_DATA_Tag.STR_DATA_TAG));
			string data_value = sTR_DATA_TAG.data_value;
			string data_tag = sTR_DATA_TAG.data_tag;
			if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7846), TextCompare: false) != 0)
			{
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7910), TextCompare: false) == 0)
				{
					clsSYS_VAR.SYS_HatchPattern_BetongLot = data_value;
				}
			}
			else
			{
				clsSYS_VAR.SYS_HatchPattern_BetongCotThep = data_value;
			}
		}
	}

	public static string KCS_Config_Get_to_String()
	{
		string text = "";
		ArrayList arrayList = new ArrayList();
		text = generatedMethod_0609();
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7966), text));
		text = CBJWbRHwXM();
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7982), text));
		text = generatedMethod_0611();
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7996), text));
		text = iQMWapxcVY();
		arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8018), text));
		return DBCTCHnml0Rnqd9kFvb.stWnWKFc7o(arrayList);
	}

	public static void KCS_Config_Set_from_String(string xText)
	{
		try
		{
			ArrayList arrayList = DBCTCHnml0Rnqd9kFvb.haMnYvdSUP(xText);
			foreach (object item in arrayList)
			{
				clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG = ((item == null) ? default(clsSYS_DATA_Tag.STR_DATA_TAG) : ((clsSYS_DATA_Tag.STR_DATA_TAG)item));
				string data_value = sTR_DATA_TAG.data_value;
				string data_tag = sTR_DATA_TAG.data_tag;
				if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7966), TextCompare: false) == 0)
				{
					OMUWdZPqmF(data_value);
				}
				else if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7982), TextCompare: false) != 0)
				{
					if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(7996), TextCompare: false) != 0)
					{
						if (Operators.CompareString(data_tag, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8018), TextCompare: false) == 0)
						{
							esFWCXpHow(data_value);
						}
					}
					else
					{
						generatedMethod_0612(data_value);
					}
				}
				else
				{
					generatedMethod_0610(data_value);
				}
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
	}

	public static void KCS_Config_Default()
	{
		clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type = clsSYS_VAR.SYS_ID_KCS_CONFIG_TongHopCotThep_01_TheoNhomDuongKinh;
		clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8046);
		clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8056);
		clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong = 40;
		clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi = 12;
		clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo = 30;
		clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan = 25;
		clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong = 40;
		clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1 = 100;
		clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2 = 100;
		clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc = 10;
		clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK = 2;
		clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT = 1;
		clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien = true;
		clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut = 5m;
		clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE = SYS_File_Style_Default;
		clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT = 2.5m;
		clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID = 4m;
		clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_BIG = 5m;
		clsSYS_VAR.SYS_KCS_CONFIG_Text_Space = 1m;
		clsSYS_VAR.SYS_KCS_CONFIG_Text_WidthFactor = 0.7m;
		clsSYS_VAR.SYS_KCS_CONFIG_DIM_Space = 2m;
		clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot = 8m;
		clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext = 1.5m;
		clsSYS_VAR.SYS_KCS_CONFIG_BorderGap = 15m;
		clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght = 6;
		clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array.Clear();
		clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array.Add(6);
		clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array.Add(8);
		clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array.Add(10);
		clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array.Add(12);
		clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array.Add(14);
		clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array.Add(16);
		clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array.Add(18);
		clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array.Add(20);
		clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array.Add(22);
		clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array.Add(25);
		clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array.Add(28);
		clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array.Add(32);
		KCS_STYLE_DEFAULT();
	}

	public static void KCS_STYLE_DEFAULT()
	{
		clsSYS_VAR.SYS_L_AXIS = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8062);
		clsSYS_VAR.SYS_L_AXIS_CIRCLE = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8082);
		clsSYS_VAR.SYS_L_AXIS_LABEL = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8116);
		clsSYS_VAR.SYS_L_AXIS_SUB = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8148);
		clsSYS_VAR.SYS_L_BEAM = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8176);
		clsSYS_VAR.SYS_L_BORDER = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8196);
		clsSYS_VAR.SYS_L_CHI = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8220);
		clsSYS_VAR.SYS_L_COLUMN = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8238);
		clsSYS_VAR.SYS_L_COLUMN_FINISH = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8262);
		clsSYS_VAR.SYS_L_COMMENT = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8300);
		clsSYS_VAR.SYS_L_DIM = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8320);
		clsSYS_VAR.SYS_L_HATCH = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8338);
		clsSYS_VAR.SYS_L_HATCH_COLUMN = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8360);
		clsSYS_VAR.SYS_L_HATCH_PILE = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8390);
		clsSYS_VAR.SYS_L_HIDDEN = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8422);
		clsSYS_VAR.SYS_L_KHONG_IN = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8446);
		clsSYS_VAR.SYS_L_LANH_TO = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8474);
		clsSYS_VAR.SYS_L_PILE = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8500);
		clsSYS_VAR.SYS_L_Plotter = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8520);
		clsSYS_VAR.SYS_L_Plotter_Block = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8546);
		clsSYS_VAR.SYS_L_SOTHEP_CIRCLE = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8584);
		clsSYS_VAR.SYS_L_SOTHEP_TEXT = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8622);
		clsSYS_VAR.SYS_L_SSD = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8656);
		clsSYS_VAR.SYS_L_SSD_HIDDEN = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8674);
		clsSYS_VAR.SYS_L_STEEL = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8706);
		clsSYS_VAR.SYS_L_STEEL_BOTTOM = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8728);
		clsSYS_VAR.SYS_L_STEEL_HIDDEN = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8764);
		clsSYS_VAR.SYS_L_STEEL_SNODE = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8800);
		clsSYS_VAR.SYS_L_STEEL_TOP = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8834);
		clsSYS_VAR.SYS_L_STIRRUP = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8864);
		clsSYS_VAR.SYS_L_TEXT = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8890);
		clsSYS_VAR.SYS_L_TEXT_BANVE_SO = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8910);
		clsSYS_VAR.SYS_L_TEXT_BANVE_TEN = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8948);
		clsSYS_VAR.SYS_L_TEXT_SLCK = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8988);
		clsSYS_VAR.SYS_L_TEXT_TCK = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9018);
		clsSYS_VAR.SYS_L_TEXT_THCT = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9046);
		clsSYS_VAR.SYS_L_TEXT_TMC = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9076);
		clsSYS_VAR.SYS_L_TEXT_TMCS = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9104);
		clsSYS_VAR.SYS_L_THONGKE = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9134);
		clsSYS_VAR.SYS_L_THONGKE_THIN = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9160);
		clsSYS_VAR.SYS_L_WALL = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9196);
		clsSYS_VAR.SYS_L_XREF = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9216);
		clsSYS_VAR.SYS_L_XREF_LOCK = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9228);
		clsSYS_VAR.SYS_TextStyle = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9250);
		clsSYS_VAR.SYS_HatchPattern_BetongCotThep = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9274);
		clsSYS_VAR.SYS_HatchPattern_BetongLot = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9290);
	}

	public static void File_Save_KCS_Config_oldVersion()
	{
		if (File.Exists(stringField_0604))
		{
			File.Delete(stringField_0604);
		}
		string text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26940);
		StreamWriter streamWriter = new StreamWriter(stringField_0604, append: true, Encoding.UTF8);
		string text2 = "";
		text2 = Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type);
		text2 = text2 + text + clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh;
		text2 = text2 + text + clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach;
		text2 = text2 + text + Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong);
		text2 = text2 + text + Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo);
		text2 = text2 + text + Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK);
		text2 = text2 + text + Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT);
		text2 = text2 + text + Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan);
		text2 = text2 + text + Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc);
		text2 = text2 + text + Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien);
		text2 = text2 + text + GeneratedType_0100.dPQYhod9Uh(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5788));
		text2 = text2 + text + Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong);
		text2 = text2 + text + Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi);
		text2 = text2 + text + Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1);
		text2 = text2 + text + Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2);
		text2 = text2 + text + Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut);
		text2 = text2 + text + clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE;
		text2 = text2 + text + Conversions.ToString(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT);
		streamWriter.WriteLine(text2);
		text2 = clsSYS_VAR.SYS_L_AXIS;
		text2 = text2 + text + clsSYS_VAR.SYS_L_AXIS_CIRCLE;
		text2 = text2 + text + clsSYS_VAR.SYS_L_AXIS_LABEL;
		text2 = text2 + text + clsSYS_VAR.SYS_L_AXIS_SUB;
		text2 = text2 + text + clsSYS_VAR.SYS_L_BEAM;
		text2 = text2 + text + clsSYS_VAR.SYS_L_BORDER;
		text2 = text2 + text + clsSYS_VAR.SYS_L_CHI;
		text2 = text2 + text + clsSYS_VAR.SYS_L_COLUMN;
		text2 = text2 + text + clsSYS_VAR.SYS_L_COLUMN_FINISH;
		text2 = text2 + text + clsSYS_VAR.SYS_L_DIM;
		text2 = text2 + text + clsSYS_VAR.SYS_L_HATCH;
		text2 = text2 + text + clsSYS_VAR.SYS_L_HIDDEN;
		text2 = text2 + text + clsSYS_VAR.SYS_L_KHONG_IN;
		text2 = text2 + text + clsSYS_VAR.SYS_L_LANH_TO;
		text2 = text2 + text + clsSYS_VAR.SYS_L_PILE;
		text2 = text2 + text + clsSYS_VAR.SYS_L_SOTHEP_CIRCLE;
		text2 = text2 + text + clsSYS_VAR.SYS_L_SOTHEP_TEXT;
		text2 = text2 + text + clsSYS_VAR.SYS_L_SSD;
		text2 = text2 + text + clsSYS_VAR.SYS_L_SSD_HIDDEN;
		text2 = text2 + text + clsSYS_VAR.SYS_L_STEEL;
		text2 = text2 + text + clsSYS_VAR.SYS_L_STEEL_BOTTOM;
		text2 = text2 + text + clsSYS_VAR.SYS_L_STEEL_HIDDEN;
		text2 = text2 + text + clsSYS_VAR.SYS_L_STEEL_SNODE;
		text2 = text2 + text + clsSYS_VAR.SYS_L_STEEL_TOP;
		text2 = text2 + text + clsSYS_VAR.SYS_L_STIRRUP;
		text2 = text2 + text + clsSYS_VAR.SYS_L_TEXT;
		text2 = text2 + text + clsSYS_VAR.SYS_L_TEXT_SLCK;
		text2 = text2 + text + clsSYS_VAR.SYS_L_TEXT_TCK;
		text2 = text2 + text + clsSYS_VAR.SYS_L_TEXT_THCT;
		text2 = text2 + text + clsSYS_VAR.SYS_L_TEXT_TMC;
		text2 = text2 + text + clsSYS_VAR.SYS_L_TEXT_TMCS;
		text2 = text2 + text + clsSYS_VAR.SYS_L_THONGKE;
		text2 = text2 + text + clsSYS_VAR.SYS_L_THONGKE_THIN;
		text2 = text2 + text + clsSYS_VAR.SYS_L_HATCH_COLUMN;
		text2 = text2 + text + clsSYS_VAR.SYS_L_WALL;
		text2 = text2 + text + clsSYS_VAR.SYS_L_TEXT_BANVE_SO;
		text2 = text2 + text + clsSYS_VAR.SYS_L_TEXT_BANVE_TEN;
		text2 = text2 + text + clsSYS_VAR.SYS_L_COMMENT;
		text2 = text2 + text + clsSYS_VAR.SYS_L_XREF;
		text2 = text2 + text + clsSYS_VAR.SYS_L_XREF_LOCK;
		text2 = text2 + text + clsSYS_VAR.SYS_L_HATCH_PILE;
		text2 = text2 + text + clsSYS_VAR.SYS_L_Plotter_Block;
		streamWriter.WriteLine(text2);
		text2 = clsSYS_VAR.SYS_TextStyle;
		streamWriter.WriteLine(text2);
		text2 = clsSYS_VAR.SYS_HatchPattern_BetongCotThep;
		text2 = text2 + text + clsSYS_VAR.SYS_HatchPattern_BetongLot;
		streamWriter.WriteLine(text2);
		streamWriter.Close();
	}

	public static void File_Load_KCS_Config_oldVersion()
	{
		if (File.Exists(stringField_0604))
		{
			string value = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26940);
			StreamReader streamReader = new StreamReader(stringField_0604, detectEncodingFromByteOrderMarks: true);
			try
			{
				string text = streamReader.ReadLine();
				string[] array = text.Split(Conversions.ToChar(value));
				int xIndex = -1;
				string[] xText = array;
				object Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type;
				clsFunc.Return_Value_from_Array(xText, ref xIndex, ref Return_Value);
				clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type = Conversions.ToInteger(Return_Value);
				string[] xText2 = array;
				Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh;
				clsFunc.Return_Value_from_Array(xText2, ref xIndex, ref Return_Value);
				clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh = Conversions.ToString(Return_Value);
				string[] xText3 = array;
				Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach;
				clsFunc.Return_Value_from_Array(xText3, ref xIndex, ref Return_Value);
				clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach = Conversions.ToString(Return_Value);
				string[] xText4 = array;
				Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong;
				clsFunc.Return_Value_from_Array(xText4, ref xIndex, ref Return_Value);
				clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong = Conversions.ToInteger(Return_Value);
				string[] xText5 = array;
				Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo;
				clsFunc.Return_Value_from_Array(xText5, ref xIndex, ref Return_Value);
				clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo = Conversions.ToInteger(Return_Value);
				string[] xText6 = array;
				Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK;
				clsFunc.Return_Value_from_Array(xText6, ref xIndex, ref Return_Value);
				clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK = Conversions.ToInteger(Return_Value);
				string[] xText7 = array;
				Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT;
				clsFunc.Return_Value_from_Array(xText7, ref xIndex, ref Return_Value);
				clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT = Conversions.ToInteger(Return_Value);
				string[] xText8 = array;
				Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan;
				clsFunc.Return_Value_from_Array(xText8, ref xIndex, ref Return_Value);
				clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan = Conversions.ToInteger(Return_Value);
				string[] xText9 = array;
				Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc;
				clsFunc.Return_Value_from_Array(xText9, ref xIndex, ref Return_Value);
				clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc = Conversions.ToInteger(Return_Value);
				string[] xText10 = array;
				Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien;
				clsFunc.Return_Value_from_Array(xText10, ref xIndex, ref Return_Value);
				clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien = Conversions.ToBoolean(Return_Value);
				string text2 = "";
				string[] xText11 = array;
				Return_Value = text2;
				clsFunc.Return_Value_from_Array(xText11, ref xIndex, ref Return_Value);
				text2 = Conversions.ToString(Return_Value);
				clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array = GeneratedType_0100.XJnYjDdWBp(text2, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5788));
				string[] xText12 = array;
				Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong;
				clsFunc.Return_Value_from_Array(xText12, ref xIndex, ref Return_Value);
				clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong = Conversions.ToInteger(Return_Value);
				string[] xText13 = array;
				Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi;
				clsFunc.Return_Value_from_Array(xText13, ref xIndex, ref Return_Value);
				clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi = Conversions.ToInteger(Return_Value);
				string[] xText14 = array;
				Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1;
				clsFunc.Return_Value_from_Array(xText14, ref xIndex, ref Return_Value);
				clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1 = Conversions.ToInteger(Return_Value);
				string[] xText15 = array;
				Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2;
				clsFunc.Return_Value_from_Array(xText15, ref xIndex, ref Return_Value);
				clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2 = Conversions.ToInteger(Return_Value);
				string[] xText16 = array;
				Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut;
				clsFunc.Return_Value_from_Array(xText16, ref xIndex, ref Return_Value);
				clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut = Conversions.ToDecimal(Return_Value);
				try
				{
					string[] xText17 = array;
					Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE;
					clsFunc.Return_Value_from_Array(xText17, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE = Conversions.ToString(Return_Value);
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE = SYS_File_Style_Default;
					ProjectData.ClearProjectError();
				}
				try
				{
					string[] xText18 = array;
					Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT;
					clsFunc.Return_Value_from_Array(xText18, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT = Conversions.ToDecimal(Return_Value);
				}
				catch (Exception projectError2)
				{
					ProjectData.SetProjectError(projectError2);
					clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT = 2.5m;
					ProjectData.ClearProjectError();
				}
				try
				{
					text = streamReader.ReadLine();
					array = text.Split(Conversions.ToChar(value));
					xIndex = -1;
					string[] xText19 = array;
					Return_Value = clsSYS_VAR.SYS_L_AXIS;
					clsFunc.Return_Value_from_Array(xText19, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_AXIS = Conversions.ToString(Return_Value);
					string[] xText20 = array;
					Return_Value = clsSYS_VAR.SYS_L_AXIS_CIRCLE;
					clsFunc.Return_Value_from_Array(xText20, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_AXIS_CIRCLE = Conversions.ToString(Return_Value);
					string[] xText21 = array;
					Return_Value = clsSYS_VAR.SYS_L_AXIS_LABEL;
					clsFunc.Return_Value_from_Array(xText21, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_AXIS_LABEL = Conversions.ToString(Return_Value);
					string[] xText22 = array;
					Return_Value = clsSYS_VAR.SYS_L_AXIS_SUB;
					clsFunc.Return_Value_from_Array(xText22, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_AXIS_SUB = Conversions.ToString(Return_Value);
					string[] xText23 = array;
					Return_Value = clsSYS_VAR.SYS_L_BEAM;
					clsFunc.Return_Value_from_Array(xText23, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_BEAM = Conversions.ToString(Return_Value);
					string[] xText24 = array;
					Return_Value = clsSYS_VAR.SYS_L_BORDER;
					clsFunc.Return_Value_from_Array(xText24, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_BORDER = Conversions.ToString(Return_Value);
					string[] xText25 = array;
					Return_Value = clsSYS_VAR.SYS_L_CHI;
					clsFunc.Return_Value_from_Array(xText25, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_CHI = Conversions.ToString(Return_Value);
					string[] xText26 = array;
					Return_Value = clsSYS_VAR.SYS_L_COLUMN;
					clsFunc.Return_Value_from_Array(xText26, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_COLUMN = Conversions.ToString(Return_Value);
					string[] xText27 = array;
					Return_Value = clsSYS_VAR.SYS_L_COLUMN_FINISH;
					clsFunc.Return_Value_from_Array(xText27, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_COLUMN_FINISH = Conversions.ToString(Return_Value);
					string[] xText28 = array;
					Return_Value = clsSYS_VAR.SYS_L_DIM;
					clsFunc.Return_Value_from_Array(xText28, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_DIM = Conversions.ToString(Return_Value);
					string[] xText29 = array;
					Return_Value = clsSYS_VAR.SYS_L_HATCH;
					clsFunc.Return_Value_from_Array(xText29, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_HATCH = Conversions.ToString(Return_Value);
					string[] xText30 = array;
					Return_Value = clsSYS_VAR.SYS_L_HIDDEN;
					clsFunc.Return_Value_from_Array(xText30, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_HIDDEN = Conversions.ToString(Return_Value);
					string[] xText31 = array;
					Return_Value = clsSYS_VAR.SYS_L_KHONG_IN;
					clsFunc.Return_Value_from_Array(xText31, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_KHONG_IN = Conversions.ToString(Return_Value);
					string[] xText32 = array;
					Return_Value = clsSYS_VAR.SYS_L_LANH_TO;
					clsFunc.Return_Value_from_Array(xText32, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_LANH_TO = Conversions.ToString(Return_Value);
					string[] xText33 = array;
					Return_Value = clsSYS_VAR.SYS_L_PILE;
					clsFunc.Return_Value_from_Array(xText33, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_PILE = Conversions.ToString(Return_Value);
					string[] xText34 = array;
					Return_Value = clsSYS_VAR.SYS_L_SOTHEP_CIRCLE;
					clsFunc.Return_Value_from_Array(xText34, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_SOTHEP_CIRCLE = Conversions.ToString(Return_Value);
					string[] xText35 = array;
					Return_Value = clsSYS_VAR.SYS_L_SOTHEP_TEXT;
					clsFunc.Return_Value_from_Array(xText35, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_SOTHEP_TEXT = Conversions.ToString(Return_Value);
					string[] xText36 = array;
					Return_Value = clsSYS_VAR.SYS_L_SSD;
					clsFunc.Return_Value_from_Array(xText36, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_SSD = Conversions.ToString(Return_Value);
					string[] xText37 = array;
					Return_Value = clsSYS_VAR.SYS_L_SSD_HIDDEN;
					clsFunc.Return_Value_from_Array(xText37, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_SSD_HIDDEN = Conversions.ToString(Return_Value);
					string[] xText38 = array;
					Return_Value = clsSYS_VAR.SYS_L_STEEL;
					clsFunc.Return_Value_from_Array(xText38, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_STEEL = Conversions.ToString(Return_Value);
					string[] xText39 = array;
					Return_Value = clsSYS_VAR.SYS_L_STEEL_BOTTOM;
					clsFunc.Return_Value_from_Array(xText39, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_STEEL_BOTTOM = Conversions.ToString(Return_Value);
					string[] xText40 = array;
					Return_Value = clsSYS_VAR.SYS_L_STEEL_HIDDEN;
					clsFunc.Return_Value_from_Array(xText40, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_STEEL_HIDDEN = Conversions.ToString(Return_Value);
					string[] xText41 = array;
					Return_Value = clsSYS_VAR.SYS_L_STEEL_SNODE;
					clsFunc.Return_Value_from_Array(xText41, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_STEEL_SNODE = Conversions.ToString(Return_Value);
					string[] xText42 = array;
					Return_Value = clsSYS_VAR.SYS_L_STEEL_TOP;
					clsFunc.Return_Value_from_Array(xText42, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_STEEL_TOP = Conversions.ToString(Return_Value);
					string[] xText43 = array;
					Return_Value = clsSYS_VAR.SYS_L_STIRRUP;
					clsFunc.Return_Value_from_Array(xText43, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_STIRRUP = Conversions.ToString(Return_Value);
					string[] xText44 = array;
					Return_Value = clsSYS_VAR.SYS_L_TEXT;
					clsFunc.Return_Value_from_Array(xText44, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_TEXT = Conversions.ToString(Return_Value);
					string[] xText45 = array;
					Return_Value = clsSYS_VAR.SYS_L_TEXT_SLCK;
					clsFunc.Return_Value_from_Array(xText45, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_TEXT_SLCK = Conversions.ToString(Return_Value);
					string[] xText46 = array;
					Return_Value = clsSYS_VAR.SYS_L_TEXT_TCK;
					clsFunc.Return_Value_from_Array(xText46, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_TEXT_TCK = Conversions.ToString(Return_Value);
					string[] xText47 = array;
					Return_Value = clsSYS_VAR.SYS_L_TEXT_THCT;
					clsFunc.Return_Value_from_Array(xText47, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_TEXT_THCT = Conversions.ToString(Return_Value);
					string[] xText48 = array;
					Return_Value = clsSYS_VAR.SYS_L_TEXT_TMC;
					clsFunc.Return_Value_from_Array(xText48, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_TEXT_TMC = Conversions.ToString(Return_Value);
					string[] xText49 = array;
					Return_Value = clsSYS_VAR.SYS_L_TEXT_TMCS;
					clsFunc.Return_Value_from_Array(xText49, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_TEXT_TMCS = Conversions.ToString(Return_Value);
					string[] xText50 = array;
					Return_Value = clsSYS_VAR.SYS_L_THONGKE;
					clsFunc.Return_Value_from_Array(xText50, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_THONGKE = Conversions.ToString(Return_Value);
					string[] xText51 = array;
					Return_Value = clsSYS_VAR.SYS_L_THONGKE_THIN;
					clsFunc.Return_Value_from_Array(xText51, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_THONGKE_THIN = Conversions.ToString(Return_Value);
					string[] xText52 = array;
					Return_Value = clsSYS_VAR.SYS_L_HATCH_COLUMN;
					clsFunc.Return_Value_from_Array(xText52, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_HATCH_COLUMN = Conversions.ToString(Return_Value);
					string[] xText53 = array;
					Return_Value = clsSYS_VAR.SYS_L_WALL;
					clsFunc.Return_Value_from_Array(xText53, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_L_WALL = Conversions.ToString(Return_Value);
					try
					{
						string[] xText54 = array;
						Return_Value = clsSYS_VAR.SYS_L_TEXT_BANVE_SO;
						clsFunc.Return_Value_from_Array(xText54, ref xIndex, ref Return_Value);
						clsSYS_VAR.SYS_L_TEXT_BANVE_SO = Conversions.ToString(Return_Value);
						string[] xText55 = array;
						Return_Value = clsSYS_VAR.SYS_L_TEXT_BANVE_TEN;
						clsFunc.Return_Value_from_Array(xText55, ref xIndex, ref Return_Value);
						clsSYS_VAR.SYS_L_TEXT_BANVE_TEN = Conversions.ToString(Return_Value);
					}
					catch (Exception projectError3)
					{
						ProjectData.SetProjectError(projectError3);
						clsSYS_VAR.SYS_L_TEXT_BANVE_SO = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8910);
						clsSYS_VAR.SYS_L_TEXT_BANVE_TEN = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8948);
						ProjectData.ClearProjectError();
					}
					try
					{
						string[] xText56 = array;
						Return_Value = clsSYS_VAR.SYS_L_COMMENT;
						clsFunc.Return_Value_from_Array(xText56, ref xIndex, ref Return_Value);
						clsSYS_VAR.SYS_L_COMMENT = Conversions.ToString(Return_Value);
						string[] xText57 = array;
						Return_Value = clsSYS_VAR.SYS_L_XREF;
						clsFunc.Return_Value_from_Array(xText57, ref xIndex, ref Return_Value);
						clsSYS_VAR.SYS_L_XREF = Conversions.ToString(Return_Value);
						string[] xText58 = array;
						Return_Value = clsSYS_VAR.SYS_L_XREF_LOCK;
						clsFunc.Return_Value_from_Array(xText58, ref xIndex, ref Return_Value);
						clsSYS_VAR.SYS_L_XREF_LOCK = Conversions.ToString(Return_Value);
					}
					catch (Exception projectError4)
					{
						ProjectData.SetProjectError(projectError4);
						clsSYS_VAR.SYS_L_COMMENT = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8300);
						clsSYS_VAR.SYS_L_XREF = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9216);
						clsSYS_VAR.SYS_L_XREF_LOCK = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9228);
						ProjectData.ClearProjectError();
					}
					try
					{
						string[] xText59 = array;
						Return_Value = clsSYS_VAR.SYS_L_HATCH_PILE;
						clsFunc.Return_Value_from_Array(xText59, ref xIndex, ref Return_Value);
						clsSYS_VAR.SYS_L_HATCH_PILE = Conversions.ToString(Return_Value);
						string[] xText60 = array;
						Return_Value = clsSYS_VAR.SYS_L_Plotter_Block;
						clsFunc.Return_Value_from_Array(xText60, ref xIndex, ref Return_Value);
						clsSYS_VAR.SYS_L_Plotter_Block = Conversions.ToString(Return_Value);
					}
					catch (Exception projectError5)
					{
						ProjectData.SetProjectError(projectError5);
						clsSYS_VAR.SYS_L_HATCH_PILE = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8390);
						clsSYS_VAR.SYS_L_Plotter_Block = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8546);
						ProjectData.ClearProjectError();
					}
					clsSYS_VAR.SYS_TextStyle = streamReader.ReadLine();
				}
				catch (Exception projectError6)
				{
					ProjectData.SetProjectError(projectError6);
					KCS_STYLE_DEFAULT();
					ProjectData.ClearProjectError();
				}
				try
				{
					text = streamReader.ReadLine();
					array = text.Split(Conversions.ToChar(value));
					xIndex = -1;
					string[] xText61 = array;
					Return_Value = clsSYS_VAR.SYS_HatchPattern_BetongCotThep;
					clsFunc.Return_Value_from_Array(xText61, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_HatchPattern_BetongCotThep = Conversions.ToString(Return_Value);
					string[] xText62 = array;
					Return_Value = clsSYS_VAR.SYS_HatchPattern_BetongLot;
					clsFunc.Return_Value_from_Array(xText62, ref xIndex, ref Return_Value);
					clsSYS_VAR.SYS_HatchPattern_BetongLot = Conversions.ToString(Return_Value);
				}
				catch (Exception projectError7)
				{
					ProjectData.SetProjectError(projectError7);
					clsSYS_VAR.SYS_HatchPattern_BetongCotThep = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9274);
					clsSYS_VAR.SYS_HatchPattern_BetongLot = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9290);
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception projectError8)
			{
				ProjectData.SetProjectError(projectError8);
				KCS_Config_Default();
				ProjectData.ClearProjectError();
			}
			streamReader.Close();
		}
		else
		{
			KCS_Config_Default();
		}
	}

	internal static bool fHFr0Z6e3D14RZmcUNo5()
	{
		return oA4eIH6e2KOR82nvthpP == null;
	}

	internal static clsKCS_Config M0xORp6eaKCpjly86XRk()
	{
		return oA4eIH6e2KOR82nvthpP;
	}
}
