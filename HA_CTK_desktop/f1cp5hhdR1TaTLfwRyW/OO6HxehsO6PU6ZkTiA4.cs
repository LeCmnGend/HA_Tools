using System.Collections;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;
using GeneratedNamespace_0044;
using kcs_common;

namespace GeneratedNamespace_0045;

[StandardModule]
internal sealed class GeneratedType_0144
{
	internal static object rhTwS478GNkKA7YHoZ4a;

	public static string Vg3hxQNrpU(object P_0)
	{
		if (((ArrayList)P_0).Count != 0)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object item in (ArrayList)P_0)
			{
				arrayList.Add(((item == null) ? default(clsSYS_DATA_Tag.STR_DATA_TAG) : ((clsSYS_DATA_Tag.STR_DATA_TAG)item)).Get_to_String());
			}
			return GeneratedType_0143.R3ytfKIFoO(arrayList, "");
		}
		return "";
	}

	public static ArrayList ClphbBxpSp(object P_0)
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

	public static string o2Qh2cXG6d(object P_0)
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
				return GeneratedType_0143.R3ytfKIFoO(arrayList, "");
			}
			return "";
		}
		return "";
	}

	public static ArrayList Knih3LqTxi(object P_0)
	{
		ArrayList result = new ArrayList();
		if (Operators.CompareString((string)P_0, "", TextCompare: false) == 0)
		{
			return result;
		}
		return clsSYS_DATA_Tag.UniversalString_to_Array((string)P_0);
	}

	public static string go6haB5S7i(object P_0, object P_1)
	{
		string result = "";
		ArrayList arrayList = ClphbBxpSp(P_0);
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

	static GeneratedType_0144()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool UFQ3p978RH8lZWRfacVd()
	{
		return rhTwS478GNkKA7YHoZ4a == null;
	}

	internal static GeneratedType_0144 AOVIRY78LkYmvekYpK4H()
	{
		return (GeneratedType_0144)rhTwS478GNkKA7YHoZ4a;
	}
}
