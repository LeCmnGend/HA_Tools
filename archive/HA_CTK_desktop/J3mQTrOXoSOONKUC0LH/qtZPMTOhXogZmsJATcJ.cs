using System.Collections;
using Microsoft.VisualBasic.CompilerServices;
using GeneratedNamespace_0020;
using TEgiIpq4XelSMI4I2c7;
using kcs_common;

namespace GeneratedNamespace_0009;

[StandardModule]
internal sealed class GeneratedType_0016
{
	private static object s8kC1r6jw7r4vgEuXyc5;

	public static string sMGOEgtwQ7(object P_0)
	{
		if (((ArrayList)P_0).Count != 0)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object item in (ArrayList)P_0)
			{
				arrayList.Add(((item == null) ? default(clsSYS_DATA_Tag.STR_DATA_TAG) : ((clsSYS_DATA_Tag.STR_DATA_TAG)item)).Get_to_String());
			}
			return GeneratedType_0015.AajOylPSyx(arrayList, "");
		}
		return "";
	}

	public static ArrayList tbSOiQLCXP(object P_0)
	{
		ArrayList arrayList = new ArrayList();
		if (Operators.CompareString((string)P_0, "", TextCompare: false) != 0)
		{
			ArrayList arrayList2 = clsSYS_DATA_Tag.DataTagString_to_Array((string)P_0);
			foreach (object item in arrayList2)
			{
				string xText = Conversions.ToString(item);
				arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(xText));
			}
			return arrayList;
		}
		return arrayList;
	}

	public static string N9EOU548wd(object P_0)
	{
		if (P_0 == null)
		{
			return "";
		}
		if (((ArrayList)P_0).Count != 0)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object item in (ArrayList)P_0)
			{
				string text = Conversions.ToString(item);
				string value = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9566) + text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9572);
				arrayList.Add(value);
			}
			return GeneratedType_0015.AajOylPSyx(arrayList, "");
		}
		return "";
	}

	public static ArrayList UcYO9jJEFk(object P_0)
	{
		ArrayList result = new ArrayList();
		if (Operators.CompareString((string)P_0, "", TextCompare: false) != 0)
		{
			return clsSYS_DATA_Tag.UniversalString_to_Array((string)P_0);
		}
		return result;
	}

	public static string x0kOeycBpk(object P_0, object P_1)
	{
		string result = "";
		ArrayList arrayList = tbSOiQLCXP(P_0);
		foreach (object item in arrayList)
		{
			clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG = ((item != null) ? ((clsSYS_DATA_Tag.STR_DATA_TAG)item) : default(clsSYS_DATA_Tag.STR_DATA_TAG));
			if (Operators.CompareString(sTR_DATA_TAG.data_tag, (string)P_1, TextCompare: false) == 0)
			{
				result = sTR_DATA_TAG.data_value;
				break;
			}
		}
		return result;
	}

	static GeneratedType_0016()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool bVmHwZ6jzPhgw9VxWgDU()
	{
		return s8kC1r6jw7r4vgEuXyc5 == null;
	}

	internal static GeneratedType_0016 gqQGbN6tTeewioQFv9di()
	{
		return (GeneratedType_0016)s8kC1r6jw7r4vgEuXyc5;
	}
}
