using System.Collections;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;
using kcs_common;
using s8eC1CDTeN39l1o0Ntc;

namespace RgvFXFDVP03AWM4WQD7;

[StandardModule]
internal sealed class O3ZuPZDSTRqvkW1UjnV
{
	internal static object qAq1CF6XFuFUloyCQbrU;

	public static string n5SDgch9Lx(object P_0)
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
		return KAYvRPvzG04yhnO4VUn.MGLDH79mZp(arrayList, "");
	}

	public static ArrayList zvpDjowSkR(object P_0)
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

	public static string LwXDtTgLTh(object P_0)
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
		return KAYvRPvzG04yhnO4VUn.MGLDH79mZp(arrayList, "");
	}

	public static ArrayList l0WDhAZX26(object P_0)
	{
		ArrayList result = new ArrayList();
		if (Operators.CompareString((string)P_0, "", TextCompare: false) != 0)
		{
			return clsSYS_DATA_Tag.UniversalString_to_Array((string)P_0);
		}
		return result;
	}

	public static string vnxDXj069M(object P_0, object P_1)
	{
		string result = "";
		ArrayList arrayList = zvpDjowSkR(P_0);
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

	static O3ZuPZDSTRqvkW1UjnV()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool Ux1iEZ6XvaOCM75HAdJV()
	{
		return qAq1CF6XFuFUloyCQbrU == null;
	}

	internal static O3ZuPZDSTRqvkW1UjnV igcTjn6XDUqZQ9HmiFAH()
	{
		return (O3ZuPZDSTRqvkW1UjnV)qAq1CF6XFuFUloyCQbrU;
	}
}
