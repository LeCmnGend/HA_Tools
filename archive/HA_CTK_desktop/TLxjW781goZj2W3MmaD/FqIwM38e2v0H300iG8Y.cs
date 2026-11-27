using System;
using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;

namespace TLxjW781goZj2W3MmaD;

[StandardModule]
internal sealed class FqIwM38e2v0H300iG8Y
{
	internal static object qq94MJ6jjPLw3EstRAOy;

	public static List<int> fxa8qspH5H(object P_0, object P_1)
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

	static FqIwM38e2v0H300iG8Y()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool lOvfa36jtybGPVGd6iTH()
	{
		return qq94MJ6jjPLw3EstRAOy == null;
	}

	internal static FqIwM38e2v0H300iG8Y K1SLDk6jhVGO4Xe2vxjy()
	{
		return (FqIwM38e2v0H300iG8Y)qq94MJ6jjPLw3EstRAOy;
	}
}
