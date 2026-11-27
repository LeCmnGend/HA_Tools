using System;
using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;

namespace ChePIuK6Ag6cNZGaDb0;

[StandardModule]
internal sealed class Av9bTVKT3oGb6KSv80y
{
	internal static object CJU6YF6idY52iBqmtcKk;

	public static List<int> wYeK7eIBft(object P_0, object P_1)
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

	static Av9bTVKT3oGb6KSv80y()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool ep0gty6ixJhFP2JvXKbq()
	{
		return CJU6YF6idY52iBqmtcKk == null;
	}

	internal static Av9bTVKT3oGb6KSv80y zMnUXY6ibGe3mUfK2KFq()
	{
		return (Av9bTVKT3oGb6KSv80y)CJU6YF6idY52iBqmtcKk;
	}
}
