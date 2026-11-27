using System;
using System.Collections;
using System.IO;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common;

public class clsFunc_File
{
	public class KCS_File_Object
	{
		public ArrayList xArray;

		internal static KCS_File_Object QvjfyL6oyFisGUQ8kFff;

		public KCS_File_Object()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			xArray = new ArrayList();
			xArray = new ArrayList();
		}

		public KCS_File_Object(string file_name)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			xArray = new ArrayList();
			xArray = Load_File_Ex(file_name);
		}

		public void Add_TableName(string table_name)
		{
			string value = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10402) + table_name;
			xArray.Add(value);
		}

		public void Add_Row(string xText)
		{
			xArray.Add(xText);
		}

		public bool Save(string file_name)
		{
			return Save_File_Ex(file_name, xArray);
		}

		static KCS_File_Object()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool PEO5416oFCi1X6rJCtSk()
		{
			return QvjfyL6oyFisGUQ8kFff == null;
		}

		internal static KCS_File_Object kSywfA6ovt9vVOC9bwPi()
		{
			return QvjfyL6oyFisGUQ8kFff;
		}
	}

	internal static clsFunc_File DDh9uy69RxIkXvQVF4sq;

	public clsFunc_File()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static string Get_TableName_from_String(string xText)
	{
		if (Operators.CompareString(Strings.Left(xText, Strings.Len(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10402))), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10402), TextCompare: false) == 0)
		{
			return Strings.Mid(xText, checked(Strings.Len(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10402)) + 1));
		}
		return "";
	}

	public static bool Save_File_Ex(string file_name, ArrayList xArray)
	{
		string directoryName = Path.GetDirectoryName(file_name);
		bool result;
		if (!Directory.Exists(directoryName))
		{
			try
			{
				Directory.CreateDirectory(directoryName);
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				result = false;
				ProjectData.ClearProjectError();
				goto IL_00c8;
			}
		}
		if (File.Exists(file_name))
		{
			try
			{
				File.Delete(file_name);
			}
			catch (Exception projectError2)
			{
				ProjectData.SetProjectError(projectError2);
				result = false;
				ProjectData.ClearProjectError();
				goto IL_00c8;
			}
		}
		try
		{
			UTF8Encoding encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
			StreamWriter streamWriter = new StreamWriter(file_name, append: true, encoding);
			foreach (object item in xArray)
			{
				string value = Conversions.ToString(item);
				streamWriter.WriteLine(value);
			}
			streamWriter.Close();
		}
		catch (Exception projectError3)
		{
			ProjectData.SetProjectError(projectError3);
			result = false;
			ProjectData.ClearProjectError();
			goto IL_00c8;
		}
		result = true;
		goto IL_00c8;
		IL_00c8:
		return result;
	}

	public static bool Save_File_Ex(string file_name, string xText)
	{
		ArrayList arrayList = new ArrayList();
		arrayList.Add(xText);
		return Save_File_Ex(file_name, arrayList);
	}

	public static ArrayList Load_File_Ex(string file_name, bool isWithMsg = false, string file_name_default = "")
	{
		if (!File.Exists(file_name))
		{
			if (Operators.CompareString(file_name_default, "", TextCompare: false) == 0 || !File.Exists(file_name_default))
			{
				if (isWithMsg)
				{
					clsFunc.MsgBox_Error(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21922) + file_name);
				}
				return null;
			}
			File.Copy(file_name_default, file_name);
		}
		ArrayList arrayList = new ArrayList();
		try
		{
			StreamReader streamReader = new StreamReader(file_name, detectEncodingFromByteOrderMarks: true);
			string text;
			do
			{
				text = streamReader.ReadLine();
				if (!((Operators.CompareString(text, null, TextCompare: false) == 0) | (Operators.CompareString(text, "", TextCompare: false) == 0)))
				{
					arrayList.Add(text);
				}
			}
			while (text != null);
			streamReader.Close();
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
		return arrayList;
	}

	public static string Load_File_Ex_to_String(string file_name, bool isWithMsg = false)
	{
		ArrayList arrayList = Load_File_Ex(file_name, isWithMsg);
		if (arrayList == null || arrayList.Count == 0)
		{
			return "";
		}
		return Conversions.ToString(arrayList[0]);
	}

	static clsFunc_File()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool LqwTK569LZvaVNjHtHZ7()
	{
		return DDh9uy69RxIkXvQVF4sq == null;
	}

	internal static clsFunc_File HTqxhl69SapgE1LHYUW7()
	{
		return DDh9uy69RxIkXvQVF4sq;
	}
}
