using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;
using kaDBIcgmGFaCx8lxaRM;
using kcs_common;
using wTWZKZjOPEK6y6gJIMb;

namespace h74oeZVVHudoe1Y8drx;

[StandardModule]
internal sealed class RvsCZjVSQFVubBFCm0m
{
	private static object YsjpJO77RXle8tB46YNU;

	public static ArrayList DjSVgNqfEF(object P_0, object P_1)
	{
		ArrayList arrayList = new ArrayList();
		if (Operators.CompareString((string)P_0, "", TextCompare: false) != 0)
		{
			try
			{
				string[] array = ((string)P_0).Split(new char[1] { Conversions.ToChar((string)P_1) });
				string[] array2 = array;
				foreach (string text in array2)
				{
					if (Operators.CompareString(text, "", TextCompare: false) != 0)
					{
						int num = Conversions.ToInteger(text);
						arrayList.Add(num);
					}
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

	public static ArrayList JkUVjxUhbh(object P_0, string P_1 = "^", int P_2 = 0)
	{
		ArrayList arrayList = new ArrayList();
		if (Operators.CompareString((string)P_0, "", TextCompare: false) != 0)
		{
			try
			{
				string[] array = ((string)P_0).Split(new char[1] { Conversions.ToChar(P_1) });
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i = checked(i + 1))
				{
					string text = array2[i];
					if (Operators.CompareString(text, "", TextCompare: false) != 0)
					{
						if (P_2 == 1)
						{
							text = Strings.UCase(text);
						}
						if (P_2 == 2)
						{
							text = Strings.LCase(text);
						}
						arrayList.Add(text.Trim());
					}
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

	public static string trJVtQ4sOl(object P_0, string P_1 = "^", bool P_2 = false)
	{
		if (((ArrayList)P_0).Count == 0)
		{
			return "";
		}
		string text = Conversions.ToString(((ArrayList)P_0)[0]);
		if (P_2)
		{
			text = P_1 + text;
		}
		checked
		{
			int num = ((ArrayList)P_0).Count - 1;
			for (int i = 1; i <= num; i++)
			{
				string text2 = Conversions.ToString(((ArrayList)P_0)[i]);
				text = text + P_1 + text2.Trim();
			}
			if (P_2)
			{
				text += P_1;
			}
			return text;
		}
	}

	public static string xSdVhwDo5B(List<string> P_0, string P_1 = "^", bool P_2 = false)
	{
		return trJVtQ4sOl(HP7V9T3JTr(P_0.ToArray()), P_1, P_2);
	}

	public static string WPfVXKhqhr(object P_0)
	{
		checked
		{
			if (((ArrayList)P_0).Count != 0)
			{
				string text = Conversions.ToString(Operators.ConcatenateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4474), ((ArrayList)P_0)[0]));
				int num = ((ArrayList)P_0).Count - 1;
				for (int i = 1; i <= num; i++)
				{
					text = Conversions.ToString(Operators.ConcatenateObject(text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9528), ((ArrayList)P_0)[i]));
				}
				return text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4480);
			}
			return LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9520);
		}
	}

	public static string Y0iVEf8Soy(object P_0)
	{
		checked
		{
			if (((ArrayList)P_0).Count != 0)
			{
				string text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4474) + GEPElDj8yVjGDm7jVek.IECj490HsW(Conversions.ToString(((ArrayList)P_0)[0]));
				int num = ((ArrayList)P_0).Count - 1;
				for (int i = 1; i <= num; i++)
				{
					text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9528) + GEPElDj8yVjGDm7jVek.IECj490HsW(Conversions.ToString(((ArrayList)P_0)[i]));
				}
				return text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4480);
			}
			return LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9520);
		}
	}

	public static string[] DmKViqBvte(object P_0)
	{
		checked
		{
			string[] array = new string[((ArrayList)P_0).Count - 1 + 1];
			int num = ((ArrayList)P_0).Count - 1;
			for (int i = 0; i <= num; i++)
			{
				array[i] = Conversions.ToString(((ArrayList)P_0)[i]);
			}
			return array;
		}
	}

	public static string g1SVUyJ4t3(object P_0)
	{
		if (((ArrayList)P_0).Count == 0)
		{
			return "";
		}
		string text = "";
		clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Array kCS_DATA_Tag_Array = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Array();
		foreach (object item in (ArrayList)P_0)
		{
			int num = Conversions.ToInteger(item);
			if (kCS_DATA_Tag_Array.object_array.Count > 0)
			{
				clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object last = kCS_DATA_Tag_Array.Get_Last();
				if (!last.isNull() && Conversions.ToDouble(last.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9536))) == (double)num)
				{
					int num2 = Conversions.ToInteger(last.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9550)));
					num2 = checked(num2 + 1);
					last.Set_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9550), Conversions.ToString(num2));
					kCS_DATA_Tag_Array.Update_AtLast(last);
					continue;
				}
			}
			clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9536), Conversions.ToString(num));
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9550), Conversions.ToString(1));
			kCS_DATA_Tag_Array.Add(kCS_DATA_Tag_Object);
		}
		ArrayList arrayList = new ArrayList();
		foreach (clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object item2 in kCS_DATA_Tag_Array.object_array)
		{
			int num3 = Conversions.ToInteger(item2.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9536)));
			int num4 = Conversions.ToInteger(item2.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9550)));
			if (num4 > 1)
			{
				arrayList.Add(Conversions.ToString(num4) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4486) + Conversions.ToString(num3));
			}
			else
			{
				arrayList.Add(num3);
			}
		}
		return trJVtQ4sOl(arrayList, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9560));
	}

	public static ArrayList HP7V9T3JTr(object P_0)
	{
		ArrayList arrayList = new ArrayList();
		foreach (object item in (Array)P_0)
		{
			string value = Conversions.ToString(item);
			arrayList.Add(value);
		}
		return arrayList;
	}

	public static string ccZVe9OMUB(object P_0)
	{
		ArrayList arrayList = new ArrayList();
		foreach (clsSYS_TYPE.cSTR_Point item in (ArrayList)P_0)
		{
			arrayList.Add(item.Get_to_String());
		}
		return rF2K3ug5B537nWIcaPG.l5NgYhL4Pl(arrayList);
	}

	public static ArrayList Fe2V1R9c4d(object P_0)
	{
		ArrayList arrayList = new ArrayList();
		if (Operators.CompareString((string)P_0, "", TextCompare: false) == 0)
		{
			return arrayList;
		}
		try
		{
			ArrayList arrayList2 = rF2K3ug5B537nWIcaPG.uDhgn6WCaO(P_0);
			foreach (object item in arrayList2)
			{
				string xText = Conversions.ToString(item);
				arrayList.Add(new clsSYS_TYPE.cSTR_Point(xText));
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
		return arrayList;
	}

	public static List<clsSYS_TYPE.cSTR_Point> ltBVq1b9Eq(object P_0)
	{
		List<clsSYS_TYPE.cSTR_Point> list = new List<clsSYS_TYPE.cSTR_Point>();
		foreach (clsSYS_TYPE.cSTR_Point item in (ArrayList)P_0)
		{
			list.Add(item);
		}
		return list;
	}

	static RvsCZjVSQFVubBFCm0m()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool bEh3Ay77LcdwbiZNRxEa()
	{
		return YsjpJO77RXle8tB46YNU == null;
	}

	internal static RvsCZjVSQFVubBFCm0m kGYDiO77SLyULCSbrSBm()
	{
		return (RvsCZjVSQFVubBFCm0m)YsjpJO77RXle8tB46YNU;
	}
}
