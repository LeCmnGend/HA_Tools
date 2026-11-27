using System;
using System.Data;
using System.IO;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common;

public class clsLanguage
{
	public const string SYS_SYMBOL_SEPARATOR_LANGUAGE = "^";

	public static DataTable Data_Language_Table;

	public const int SYS_ID_LANGUAGE_TIENG_VIET = 1;

	public const int SYS_ID_LANGUAGE_TIENG_ANH = 2;

	public const int SYS_ID_LANGUAGE_OTHER = 0;

	public static string SYS_File_Language;

	public static string SYS_LANGUAGE_COMMON_XAC_MINH;

	public static string SYS_LANGUAGE_COMMON_THONG_BAO;

	public static int SYS_Config_Language;

	private static clsLanguage toPFP96eDRMt0fYWya91;

	static clsLanguage()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		SYS_File_Language = Helper_Func.Return_App_Path() + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24058);
		SYS_LANGUAGE_COMMON_XAC_MINH = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24086);
		SYS_LANGUAGE_COMMON_THONG_BAO = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(15264);
	}

	public clsLanguage()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static void Load_Language_Data()
	{
		generatedMethod_0590();
		Define_Data_Language_Table();
		if (File.Exists(SYS_File_Language))
		{
			bool Open_Done = default;
			Load_File_Language(ref Open_Done);
			if (!Open_Done)
			{
			}
		}
	}

	public static void Define_Data_Language_Table()
	{
		Data_Language_Table = new DataTable(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24108));
		Data_Language_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310), typeof(int));
		Data_Language_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416), typeof(string));
		Data_Language_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24128), typeof(string));
		Data_Language_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24152), typeof(string));
		Data_Language_Table.Columns[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)].AutoIncrement = true;
		Data_Language_Table.Columns[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)].AutoIncrementSeed = 1L;
	}

	public static void Load_File_Language(ref bool Open_Done)
	{
		string sYS_File_Language = SYS_File_Language;
		try
		{
			StreamReader streamReader = new StreamReader(sYS_File_Language, detectEncodingFromByteOrderMarks: true);
			string text;
			do
			{
				text = streamReader.ReadLine();
				if (!((Operators.CompareString(text, null, TextCompare: false) == 0) | (Operators.CompareString(text, "", TextCompare: false) == 0)))
				{
					string[] array = text.Split('^');
					DataRow dataRow = Data_Language_Table.NewRow();
					dataRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416)] = array[1];
					dataRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24128)] = array[2];
					dataRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24152)] = array[3];
					Data_Language_Table.Rows.Add(dataRow);
				}
			}
			while (text != null);
			Open_Done = true;
			streamReader.Close();
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			Open_Done = false;
			ProjectData.ClearProjectError();
		}
	}

	public static string Return_Language_by_Label(string tLabel)
	{
		string result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24174);
		DataRow[] array = Data_Language_Table.Select(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24188) + tLabel + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9990));
		if (array.Length > 0)
		{
			switch (SYS_Config_Language)
			{
			case 2:
				result = Conversions.ToString(array[0][LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24152)]);
				break;
			case 1:
				result = Conversions.ToString(array[0][LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24128)]);
				break;
			}
		}
		return result;
	}

	public static void Set_Object_Caption(object tObject, string tLabel)
	{
		NewLateBinding.LateSet(tObject, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22028), new object[1] { Return_Language_by_Label(tLabel) }, null, null);
	}

	private static void generatedMethod_0590()
	{
		string text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24206);
		string path = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24246);
		if (File.Exists(path))
		{
			StreamReader streamReader = new StreamReader(path, detectEncodingFromByteOrderMarks: true);
			string text2;
			do
			{
				text2 = streamReader.ReadLine();
				if (!((Operators.CompareString(text2, null, TextCompare: false) == 0) | (Operators.CompareString(text2, "", TextCompare: false) == 0)))
				{
					SYS_Config_Language = Conversions.ToInteger(text2);
				}
			}
			while (text2 != null);
			streamReader.Close();
		}
		else
		{
			SYS_Config_Language = 1;
		}
	}

	public static void Save_Config_Language()
	{
		string text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24206);
		string path = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24246);
		if (!Directory.Exists(text))
		{
			try
			{
				Directory.CreateDirectory(text);
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
		}
		if (File.Exists(path))
		{
			try
			{
				File.Delete(path);
			}
			catch (Exception projectError2)
			{
				ProjectData.SetProjectError(projectError2);
				ProjectData.ClearProjectError();
				return;
			}
		}
		StreamWriter streamWriter = new StreamWriter(path, append: true, Encoding.UTF8);
		streamWriter.WriteLine(SYS_Config_Language);
		streamWriter.Close();
	}

	internal static bool Fw7Lpk6eZkiafWAkaKml()
	{
		return toPFP96eDRMt0fYWya91 == null;
	}

	internal static clsLanguage fi3duO6eNqxasWZrLno5()
	{
		return toPFP96eDRMt0fYWya91;
	}
}
