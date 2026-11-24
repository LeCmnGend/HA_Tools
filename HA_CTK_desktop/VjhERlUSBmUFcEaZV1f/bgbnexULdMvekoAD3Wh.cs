using System;
using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;

namespace VjhERlUSBmUFcEaZV1f;

[StandardModule]
internal sealed class bgbnexULdMvekoAD3Wh
{
	private static object XofQZt74ebQI7ZIXABqy;

	public static List<int> EXZUVrx0Wc(object P_0, object P_1)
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

	static bgbnexULdMvekoAD3Wh()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool SYn3FC741IjYXDvEmoPL()
	{
		return XofQZt74ebQI7ZIXABqy == null;
	}

	internal static bgbnexULdMvekoAD3Wh osh4vf74qttnZ2i5i6ev()
	{
		return (bgbnexULdMvekoAD3Wh)XofQZt74ebQI7ZIXABqy;
	}
}
