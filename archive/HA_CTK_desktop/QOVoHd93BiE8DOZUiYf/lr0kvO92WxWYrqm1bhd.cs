using System.Collections;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;
using GeneratedNamespace_0030;
using kcs_common;

namespace GeneratedNamespace_0019;

[StandardModule]
internal sealed class GeneratedType_0163
{
	private static object tHAgDN7l4WXDIkIZGckt;

	public static string wIo9awIB2p(object P_0)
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
		return GeneratedType_0162.INGUJX1dYn(arrayList, "");
	}

	public static ArrayList U1P9CVMN3F(object P_0)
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

	public static string OuV9GUlC9B(object P_0)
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
			return GeneratedType_0162.INGUJX1dYn(arrayList, "");
		}
		return "";
	}

	public static ArrayList JlS9RkoGr0(object P_0)
	{
		ArrayList result = new ArrayList();
		if (Operators.CompareString((string)P_0, "", TextCompare: false) == 0)
		{
			return result;
		}
		return clsSYS_DATA_Tag.UniversalString_to_Array((string)P_0);
	}

	public static string I3C9Lbufxc(object P_0, object P_1)
	{
		string result = "";
		ArrayList arrayList = U1P9CVMN3F(P_0);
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

	static GeneratedType_0163()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool nwxDkk7llCeMOtffcjrP()
	{
		return tHAgDN7l4WXDIkIZGckt == null;
	}

	internal static GeneratedType_0163 MFhGuB7lyPJPaYBeWGQ2()
	{
		return (GeneratedType_0163)tHAgDN7l4WXDIkIZGckt;
	}
}
