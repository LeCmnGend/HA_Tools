using System;
using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;

namespace O1oM0BVkLFXTSv15kAx;

[StandardModule]
internal sealed class t6XUAaVBPCAUv1YZdm5
{
	private static object RlhaNT77QdIiZyjQ0oRy;

	public static List<int> jtgVQrtSjK(object P_0, object P_1)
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

	static t6XUAaVBPCAUv1YZdm5()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool ekY8UH77pInWQxrUaMBZ()
	{
		return RlhaNT77QdIiZyjQ0oRy == null;
	}

	internal static t6XUAaVBPCAUv1YZdm5 UKNOrI77ITPTvRe5b7Ci()
	{
		return (t6XUAaVBPCAUv1YZdm5)RlhaNT77QdIiZyjQ0oRy;
	}
}
