using System.Collections;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;
using GeneratedNamespace_0042;
using kcs_common;

namespace GeneratedNamespace_0074;

[StandardModule]
internal sealed class GeneratedType_0116
{
	internal static object mu5hIv7TpXTVrRCwTQiX;

	public static string u8QLNjU8VS(object P_0)
	{
		if (((ArrayList)P_0).Count == 0)
		{
			return "";
		}
		ArrayList arrayList = new ArrayList();
		foreach (object item in (ArrayList)P_0)
		{
			arrayList.Add(((item != null) ? ((clsSYS_DATA_Tag.STR_DATA_TAG)item) : default(clsSYS_DATA_Tag.STR_DATA_TAG)).Get_to_String());
		}
		return GeneratedType_0114.hh5RRp5mpK(arrayList, "");
	}

	public static ArrayList LLfL0AfdBl(object P_0)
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

	public static string YZHLPMlo6W(object P_0)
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
				return GeneratedType_0114.hh5RRp5mpK(arrayList, "");
			}
			return "";
		}
		return "";
	}

	public static ArrayList hgKLKdB9IG(object P_0)
	{
		ArrayList result = new ArrayList();
		if (Operators.CompareString((string)P_0, "", TextCompare: false) == 0)
		{
			return result;
		}
		return clsSYS_DATA_Tag.UniversalString_to_Array((string)P_0);
	}

	public static string aCSL5u8Nu5(object P_0, object P_1)
	{
		string result = "";
		ArrayList arrayList = LLfL0AfdBl(P_0);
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

	static GeneratedType_0116()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool tUlenb7TI8pv6BG0VEnq()
	{
		return mu5hIv7TpXTVrRCwTQiX == null;
	}

	internal static GeneratedType_0116 iNmssf7TsEn6FRaZB0YX()
	{
		return (GeneratedType_0116)mu5hIv7TpXTVrRCwTQiX;
	}
}
