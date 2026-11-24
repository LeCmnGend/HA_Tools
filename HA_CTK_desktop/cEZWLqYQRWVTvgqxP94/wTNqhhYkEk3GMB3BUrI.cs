using System;
using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;

namespace cEZWLqYQRWVTvgqxP94;

[StandardModule]
internal sealed class wTNqhhYkEk3GMB3BUrI
{
	private static object vS3J8861TA3ajL4j2VCs;

	public static List<int> gZqYpjYHJN(object P_0, object P_1)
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

	static wTNqhhYkEk3GMB3BUrI()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool RicBxV616VS3eX6LCqfr()
	{
		return vS3J8861TA3ajL4j2VCs == null;
	}

	internal static wTNqhhYkEk3GMB3BUrI rF5aTe617RtgJ5n1cckO()
	{
		return (wTNqhhYkEk3GMB3BUrI)vS3J8861TA3ajL4j2VCs;
	}
}
