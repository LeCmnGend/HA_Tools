using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using kcs_common;

namespace ctk_2024;

[StandardModule]
public sealed class Helper_File
{
	public class KCS_File_Object
	{
		public ArrayList xArray;

		public List<string> xlist;

		private string stringField_0206;

		internal static KCS_File_Object uVQbW56tuEijt4hJ9s7w;

		public KCS_File_Object()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			xArray = new ArrayList();
			xlist = new List<string>();
			xlist = new List<string>();
		}

		public KCS_File_Object(string _file_name)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			xArray = new ArrayList();
			xlist = new List<string>();
			stringField_0206 = _file_name;
		}

		public void Add_TableName(string table_name)
		{
			string item = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10402) + table_name;
			xlist.Add(item);
		}

		public void Add_Row(string xText)
		{
			xlist.Add(xText);
		}

		public void Add_List<T>(List<T> xlist_object)
		{
			foreach (T item in xlist_object.ToList())
			{
				xlist.Add(clsFunc_JSON.JSON_Convert_Class_to_JSON(item));
			}
		}

		public bool Save()
		{
			return Save_File_Ex(stringField_0206, xlist);
		}

		public bool Load()
		{
			xlist = Load_File_Ex_v2(stringField_0206);
			if (xlist == null || xlist.Count <= 0)
			{
				return false;
			}
			return true;
		}

		public string Get_First()
		{
			if (xlist == null || xlist.Count <= 0)
			{
				return "";
			}
			return xlist[0];
		}

		public bool Check_TableName(string xText)
		{
			if (Operators.CompareString(Strings.Left(xText, Strings.Len(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10402))), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10402), TextCompare: false) != 0)
			{
				return false;
			}
			return true;
		}

		public string Get_TableName(string xText)
		{
			return Strings.Mid(xText, checked(Strings.Len(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10402)) + 1));
		}

		static KCS_File_Object()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool TYkMAL6tAamKQWWRWouU()
		{
			return uVQbW56tuEijt4hJ9s7w == null;
		}

		internal static KCS_File_Object GIiCAB6tMGPqc6EGNsZi()
		{
			return uVQbW56tuEijt4hJ9s7w;
		}
	}

	internal static Helper_File nJwdDO6tcsZVL9H8bQFm;

	public static bool Save_File_Ex(string file_name, List<string> xlist)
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
				goto IL_00c0;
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
				goto IL_00c0;
			}
		}
		try
		{
			UTF8Encoding encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
			StreamWriter streamWriter = new StreamWriter(file_name, append: true, encoding);
			foreach (string item in xlist.ToList())
			{
				streamWriter.WriteLine(item);
			}
			streamWriter.Close();
		}
		catch (Exception projectError3)
		{
			ProjectData.SetProjectError(projectError3);
			result = false;
			ProjectData.ClearProjectError();
			goto IL_00c0;
		}
		result = true;
		goto IL_00c0;
		IL_00c0:
		return result;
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
		List<string> list = new List<string>();
		list.Add(xText);
		return Save_File_Ex(file_name, list);
	}

	public static List<string> Load_File_Ex_v2(string file_name, bool isWithMsg = false, string file_name_default = "")
	{
		if (!File.Exists(file_name))
		{
			if (Operators.CompareString(file_name_default, "", TextCompare: false) == 0 || !File.Exists(file_name_default))
			{
				if (isWithMsg)
				{
				}
				return null;
			}
			File.Copy(file_name_default, file_name);
		}
		List<string> list = new List<string>();
		try
		{
			StreamReader streamReader = new StreamReader(file_name, detectEncodingFromByteOrderMarks: true);
			string text;
			do
			{
				text = streamReader.ReadLine();
				if (!((Operators.CompareString(text, null, TextCompare: false) == 0) | (Operators.CompareString(text, "", TextCompare: false) == 0)))
				{
					list.Add(text);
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
		return list;
	}

	public static ArrayList Load_File_Ex(string file_name, bool isWithMsg = false, string file_name_default = "")
	{
		if (!File.Exists(file_name))
		{
			if (Operators.CompareString(file_name_default, "", TextCompare: false) == 0 || !File.Exists(file_name_default))
			{
				if (isWithMsg)
				{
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

	public static string Get_TableName_from_String(string xText)
	{
		if (Operators.CompareString(Strings.Left(xText, Strings.Len(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10402))), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10402), TextCompare: false) != 0)
		{
			return "";
		}
		return Strings.Mid(xText, checked(Strings.Len(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10402)) + 1));
	}

	static Helper_File()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool nMBiHS6tWNh3Xfb0VamN()
	{
		return nJwdDO6tcsZVL9H8bQFm == null;
	}

	internal static Helper_File OJ0kxW6tYD5ocsKTIUx2()
	{
		return nJwdDO6tcsZVL9H8bQFm;
	}
}
