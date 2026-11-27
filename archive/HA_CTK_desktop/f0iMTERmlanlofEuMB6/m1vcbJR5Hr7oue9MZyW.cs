using System;
using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;

namespace f0iMTERmlanlofEuMB6;

[StandardModule]
internal sealed class m1vcbJR5Hr7oue9MZyW
{
	private static object FlEbHd7TyQeO7LPleE6r;

	public static List<int> SCNRcToTjK(object P_0, object P_1)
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

	static m1vcbJR5Hr7oue9MZyW()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool OnlbCR7TFL6mDbi4NDVT()
	{
		return FlEbHd7TyQeO7LPleE6r == null;
	}

	internal static m1vcbJR5Hr7oue9MZyW l1UH7N7TvZ4sZfDQ8fvg()
	{
		return (m1vcbJR5Hr7oue9MZyW)FlEbHd7TyQeO7LPleE6r;
	}
}
