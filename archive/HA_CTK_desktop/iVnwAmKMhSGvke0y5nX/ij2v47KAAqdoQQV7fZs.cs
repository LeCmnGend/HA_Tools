using System.Collections;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;
using GeneratedNamespace_0036;
using kcs_common;

namespace GeneratedNamespace_0051;

[StandardModule]
internal sealed class GeneratedType_0056
{
	internal static object FEeGVR6iivLmWaxD9pO4;

	public static string dCqKJ6RSEv(object P_0)
	{
		if (((ArrayList)P_0).Count == 0)
		{
			return "";
		}
		ArrayList arrayList = new ArrayList();
		foreach (object item in (ArrayList)P_0)
		{
			arrayList.Add(((item == null) ? default(clsSYS_DATA_Tag.STR_DATA_TAG) : ((clsSYS_DATA_Tag.STR_DATA_TAG)item)).Get_to_String());
		}
		return GeneratedType_0055.rV0KWfypEf(arrayList, "");
	}

	public static ArrayList jvTKr9iKNP(object P_0)
	{
		ArrayList arrayList = new ArrayList();
		if (Operators.CompareString((string)P_0, "", TextCompare: false) == 0)
		{
			return arrayList;
		}
		ArrayList arrayList2 = clsSYS_DATA_Tag.DataTagString_to_Array((string)P_0);
		foreach (object item in arrayList2)
		{
			string xText = Conversions.ToString(item);
			arrayList.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(xText));
		}
		return arrayList;
	}

	public static string zZHKweXV4b(object P_0)
	{
		if (P_0 != null)
		{
			if (((ArrayList)P_0).Count != 0)
			{
				ArrayList arrayList = new ArrayList();
				foreach (object item in (ArrayList)P_0)
				{
					string text = Conversions.ToString(item);
					string value = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9566) + text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9572);
					arrayList.Add(value);
				}
				return GeneratedType_0055.rV0KWfypEf(arrayList, "");
			}
			return "";
		}
		return "";
	}

	public static ArrayList UrrKzbsxpq(object P_0)
	{
		ArrayList result = new ArrayList();
		if (Operators.CompareString((string)P_0, "", TextCompare: false) != 0)
		{
			return clsSYS_DATA_Tag.UniversalString_to_Array((string)P_0);
		}
		return result;
	}

	public static string tJf5TCKtJR(object P_0, object P_1)
	{
		string result = "";
		ArrayList arrayList = jvTKr9iKNP(P_0);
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

	static GeneratedType_0056()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool onFpEQ6iUZASxEbr6gQi()
	{
		return FEeGVR6iivLmWaxD9pO4 == null;
	}

	internal static GeneratedType_0056 Hsyecn6i9KCRslGwaauL()
	{
		return (GeneratedType_0056)FEeGVR6iivLmWaxD9pO4;
	}
}
