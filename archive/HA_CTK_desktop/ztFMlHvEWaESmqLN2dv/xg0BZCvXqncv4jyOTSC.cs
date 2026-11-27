using System;
using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;

namespace ztFMlHvEWaESmqLN2dv;

[StandardModule]
internal sealed class xg0BZCvXqncv4jyOTSC
{
	private static object mSJtMS6hoDEC0yyNQo0u;

	public static List<int> hwNvin03Yb(object P_0, object P_1)
	{
		List<int> list = new List<int>();
		if (Operators.CompareString((string)P_0, "", TextCompare: false) == 0)
		{
			return list;
		}
		try
		{
			string[] array = ((string)P_0).Split(new char[1] { Conversions.ToChar((string)P_1) });
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i = checked(i + 1))
			{
				int num = Conversions.ToInteger(array2[i]);
				if ((double)num != Conversions.ToDouble(""))
				{
					int item = num;
					list.Add(item);
				}
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
		return list;
	}

	static xg0BZCvXqncv4jyOTSC()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool EF2tqh6hfs4S4K6Bm7R6()
	{
		return mSJtMS6hoDEC0yyNQo0u == null;
	}

	internal static xg0BZCvXqncv4jyOTSC x13Gvt6hu6671Lwq4MKt()
	{
		return (xg0BZCvXqncv4jyOTSC)mSJtMS6hoDEC0yyNQo0u;
	}
}
