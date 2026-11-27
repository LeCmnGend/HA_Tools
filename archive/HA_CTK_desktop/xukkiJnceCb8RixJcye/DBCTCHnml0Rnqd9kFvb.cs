using System.Collections;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;
using GeneratedNamespace_0032;
using kcs_common;

namespace GeneratedNamespace_0080;

[StandardModule]
internal sealed class DBCTCHnml0Rnqd9kFvb
{
	internal static object aImh9461mRQc7hkBrZTP;

	public static string stWnWKFc7o(object P_0)
	{
		if (((ArrayList)P_0).Count != 0)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object item in (ArrayList)P_0)
			{
				arrayList.Add(((item == null) ? default(clsSYS_DATA_Tag.STR_DATA_TAG) : ((clsSYS_DATA_Tag.STR_DATA_TAG)item)).Get_to_String());
			}
			return GeneratedType_0100.dPQYhod9Uh(arrayList, "");
		}
		return "";
	}

	public static ArrayList haMnYvdSUP(object P_0)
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

	public static string X7fnnnYX8a(object P_0)
	{
		if (P_0 == null)
		{
			return "";
		}
		if (((ArrayList)P_0).Count == 0)
		{
			return "";
		}
		ArrayList arrayList = new ArrayList();
		foreach (object item in (ArrayList)P_0)
		{
			string text = Conversions.ToString(item);
			string value = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9566) + text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9572);
			arrayList.Add(value);
		}
		return GeneratedType_0100.dPQYhod9Uh(arrayList, "");
	}

	public static ArrayList jwXnBt5D4i(object P_0)
	{
		ArrayList result = new ArrayList();
		if (Operators.CompareString((string)P_0, "", TextCompare: false) != 0)
		{
			return clsSYS_DATA_Tag.UniversalString_to_Array((string)P_0);
		}
		return result;
	}

	public static string yuSnk2WB1n(object P_0, object P_1)
	{
		string result = "";
		ArrayList arrayList = haMnYvdSUP(P_0);
		foreach (object item in arrayList)
		{
			clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG = ((item == null) ? default(clsSYS_DATA_Tag.STR_DATA_TAG) : ((clsSYS_DATA_Tag.STR_DATA_TAG)item));
			if (Operators.CompareString(sTR_DATA_TAG.data_tag, (string)P_1, TextCompare: false) == 0)
			{
				result = sTR_DATA_TAG.data_value;
				break;
			}
		}
		return result;
	}

	static DBCTCHnml0Rnqd9kFvb()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool jkS2bw61cQTcsbPTbSgg()
	{
		return aImh9461mRQc7hkBrZTP == null;
	}

	internal static DBCTCHnml0Rnqd9kFvb FmZHmD61WLBq66Jun9xJ()
	{
		return (DBCTCHnml0Rnqd9kFvb)aImh9461mRQc7hkBrZTP;
	}
}
