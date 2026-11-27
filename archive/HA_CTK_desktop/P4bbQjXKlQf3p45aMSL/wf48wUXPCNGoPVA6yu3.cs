using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;

namespace GeneratedNamespace_0017;

[StandardModule]
internal sealed class wf48wUXPCNGoPVA6yu3
{
	private static object q8Ftgo78UbAyT3vain4G;

	public static string MkHX5DEBKL(object P_0)
	{
		return LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9990) + (string)P_0 + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9990);
	}

	public static string WLfXmqy39o(object P_0)
	{
		return LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9996) + (string)P_0 + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9996);
	}

	public static string r3CXcQP985(object P_0)
	{
		return LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4474) + (string)P_0 + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4480);
	}

	public static string NSFXWUrVMr(object P_0)
	{
		return ((string)P_0).Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9990), "");
	}

	public static string bpQXYD4a0f(object P_0)
	{
		string text = ((string)P_0).Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10002), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10010));
		return text.Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10030), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10010));
	}

	public static string AlaXnbJ5kE(object P_0)
	{
		return ((string)P_0).Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10010), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10002));
	}

	public static string ogsXBfj09Z(object P_0)
	{
		if (Operators.CompareString((string)P_0, "", TextCompare: false) == 0)
		{
			return "";
		}
		P_0 = ((string)P_0).Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4456), "");
		checked
		{
			if (Strings.Len((string)P_0) > 3)
			{
				int num = (int)Conversion.Int((double)Strings.Len((string)P_0) / 3.0);
				int num2 = Strings.Len((string)P_0) - 3 * num;
				string text = "";
				text = ((num2 <= 0) ? Strings.Mid((string)P_0, num2 + 1, 3) : (Strings.Left((string)P_0, num2) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4456) + Strings.Mid((string)P_0, num2 + 1, 3)));
				int num3 = num;
				for (int i = 2; i <= num3; i++)
				{
					text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4456) + Strings.Mid((string)P_0, num2 + (i - 1) * 3 + 1, 3);
				}
				return text;
			}
			return (string)P_0;
		}
	}

	public static int VTyXkswIkn(object P_0)
	{
		if (Operators.CompareString((string)P_0, "", TextCompare: false) == 0)
		{
			return 0;
		}
		int result = default;
		try
		{
			result = Conversions.ToInteger(((string)P_0).Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4456), ""));
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static bool g4wXQ1d2sL(int P_0)
	{
		if (P_0 % 2 != 0)
		{
			return false;
		}
		return true;
	}

	public static bool Fo8XptRVs0(object P_0)
	{
		if (Operators.CompareString((string)P_0, "", TextCompare: false) != 0)
		{
			if (Strings.Asc((string)P_0) == 0)
			{
				return true;
			}
			if (!string.IsNullOrEmpty((string)P_0))
			{
				bool result = true;
				for (int i = 0; i < ((string)P_0).Length; i = checked(i + 1))
				{
					string value = Conversions.ToString(((string)P_0)[i]);
					if (!char.IsWhiteSpace(Conversions.ToChar(value)))
					{
						result = false;
					}
				}
				return result;
			}
			return true;
		}
		return true;
	}

	public static string Tc6XIfooWq(int P_0)
	{
		string result = Conversions.ToString(P_0);
		if (P_0 > 5)
		{
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10036);
		}
		return result;
	}

	public static string kS7XsywCUl(object P_0)
	{
		string text = ((string)P_0).Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4468), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10044));
		return text.Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4456), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10044));
	}

	public static string zlMXdngCuy(object P_0)
	{
		string text = (string)P_0;
		string newValue = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10044);
		ArrayList arrayList = new ArrayList();
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4474));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4480));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5788));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9990));
		foreach (object item in arrayList)
		{
			string oldValue = Conversions.ToString(item);
			text = text.Replace(oldValue, newValue);
		}
		return text;
	}

	public static string vt7Xx0DuCO(object P_0)
	{
		string text = (string)P_0;
		string newValue = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10044);
		ArrayList arrayList = new ArrayList();
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10050));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10056));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10062));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4486));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10068));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10074));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10080));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10086));
		arrayList.Add('"');
		foreach (object item in arrayList)
		{
			string oldValue = Conversions.ToString(item);
			text = text.Replace(oldValue, newValue);
		}
		return text;
	}

	public static string tWSXbGXj19(object P_0, bool P_1 = false)
	{
		string text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10092);
		string text2 = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10230);
		string text3 = "";
		int length = ((string)P_0).Length;
		for (int i = 1; i <= length; i = checked(i + 1))
		{
			string text4 = Strings.Mid((string)P_0, i, 1);
			int num = text.IndexOf(text4);
			if (num < 0)
			{
				num = text.IndexOf(Strings.LCase(text4));
				text3 = ((num >= 0) ? (text3 + Conversions.ToString(Strings.UCase(text2[num]))) : (text3 + text4));
			}
			else
			{
				text3 += Conversions.ToString(text2[num]);
			}
		}
		ArrayList arrayList = new ArrayList();
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10056));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10050));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10062));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4486));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10068));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9990));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10086));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4456));
		foreach (object item in arrayList)
		{
			string oldValue = Conversions.ToString(item);
			text3 = text3.Replace(oldValue, "");
		}
		if (P_1)
		{
			text3 = text3.Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4468), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10044));
		}
		return text3.ToLower();
	}

	public static string wXPX2MCcTl(object P_0)
	{
		string text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10368);
		string text2 = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10376);
		string text3 = "";
		int length = ((string)P_0).Length;
		for (int i = 1; i <= length; i = checked(i + 1))
		{
			string text4 = Strings.Mid((string)P_0, i, 1);
			int num = text.IndexOf(text4);
			text3 = ((num < 0) ? (text3 + text4) : (text3 + Conversions.ToString(text2[num])));
		}
		return text3;
	}

	public static string I8eX3mkGhZ(object P_0)
	{
		P_0 = ((string)P_0).Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4468), "");
		P_0 = ((string)P_0).Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4456), "");
		string text = Strings.Left((string)P_0, 4);
		text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4468) + Strings.Mid((string)P_0, 5, 3);
		return text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4468) + Strings.Mid((string)P_0, 8);
	}

	public static string limXa3fEVd(object P_0)
	{
		P_0 = SbhXGehg43(P_0);
		return LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10384) + Strings.Mid((string)P_0, 2);
	}

	public static string d4MXCWkFE3(object P_0, List<string> P_1)
	{
		foreach (string item in P_1)
		{
			P_0 = ((string)P_0).Replace(item, "");
		}
		return (string)P_0;
	}

	public static string SbhXGehg43(object P_0)
	{
		P_0 = d4MXCWkFE3(P_0, new List<string>(new string[2]
		{
			LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4468),
			LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4456)
		}));
		return (string)P_0;
	}

	public static bool ktbXRg4CDG(object P_0)
	{
		string[] array = ((string)P_0).Split(new char[1] { ':' });
		if (array.Length < 2)
		{
			return false;
		}
		string[] array2 = array;
		int num = 0;
		while (true)
		{
			if (num < array2.Length)
			{
				string expression = array2[num];
				if (!Versioned.IsNumeric(expression))
				{
					break;
				}
				num = checked(num + 1);
				continue;
			}
			return true;
		}
		return false;
	}

	public static int oGNXLtwBAL(bool P_0)
	{
		if (P_0)
		{
			return 1;
		}
		return 0;
	}

	public static bool D8YXSr68aE(int P_0)
	{
		if (P_0 == 1)
		{
			return true;
		}
		return false;
	}

	public static int CARXVeXd2p(object P_0)
	{
		int result;
		try
		{
			result = Conversions.ToInteger((string)P_0);
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = 0;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static long wnGXgxrHaB(object P_0)
	{
		long result;
		try
		{
			result = Conversions.ToLong((string)P_0);
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = 0L;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static decimal hqfXjUGIee(object P_0)
	{
		decimal result;
		try
		{
			return Conversions.ToDecimal((string)P_0);
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = 0m;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static DateTime UINXtkAsRM(object P_0)
	{
		DateTime result;
		try
		{
			return DateTime.Parse((string)P_0);
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = new DateTime(1970, 1, 1, 1, 1, 1);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static bool ePOXhS6hFY(object P_0)
	{
		bool result;
		try
		{
			result = Conversions.ToBoolean((string)P_0);
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static ArrayList YiQXXHfE7E(object P_0)
	{
		ArrayList arrayList = new ArrayList();
		P_0 = ((string)P_0).Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4468), "");
		if (Operators.CompareString((string)P_0, "", TextCompare: false) != 0)
		{
			string[] array = ((string)P_0).Split(new char[1] { '+' });
			string[] array2 = array;
			foreach (string text in array2)
			{
				string[] array3 = text.Split('*');
				if (array3.Length != 1)
				{
					int num = Conversions.ToInteger(array3[0]);
					for (int j = 1; j <= num; j = checked(j + 1))
					{
						arrayList.Add(array3[1]);
					}
				}
				else
				{
					arrayList.Add(array3[0]);
				}
			}
			return arrayList;
		}
		return arrayList;
	}

	public static string VrMXEhNpaJ(object P_0, object P_1)
	{
		string text = "";
		if (((Array)P_0).Length <= 1)
		{
			return "";
		}
		text = (string)((object[])P_0)[1];
		checked
		{
			if (((Array)P_0).Length > 2)
			{
				int num = ((Array)P_0).Length - 1;
				for (int i = 2; i <= num; i++)
				{
					text = text + (string)P_1 + (string)((object[])P_0)[i];
				}
			}
			return text;
		}
	}

	static wf48wUXPCNGoPVA6yu3()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool ejDuoF789CIkQjqVag7m()
	{
		return q8Ftgo78UbAyT3vain4G == null;
	}

	internal static wf48wUXPCNGoPVA6yu3 xZHivW78eTAuHfrtsECN()
	{
		return (wf48wUXPCNGoPVA6yu3)q8Ftgo78UbAyT3vain4G;
	}
}
