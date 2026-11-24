using System;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;
using kcs_common_wpf;

namespace OHPSVyLq9rKDD6tVBWg;

[StandardModule]
internal sealed class a7qdXqL1cWwf62j7cfS
{
	private static object gfYk667T2AXGNtHHToq9;

	public static decimal MopLonrq6B(decimal P_0, int P_1 = 0)
	{
		return Math.Round(P_0, P_1);
	}

	public static int eVDLf4lZbf(decimal P_0, int P_1, bool P_2 = true)
	{
		int num = Convert.ToInt32(Math.Ceiling(decimal.Divide(P_0, new decimal(P_1))));
		checked
		{
			num *= P_1;
			if (!P_2 & (Convert.ToDouble(Math.Abs(decimal.Subtract(new decimal(num), P_0))) > (double)P_1 / 2.0))
			{
				num -= P_1;
			}
			return num;
		}
	}

	public static bool zT8LuSQbHw(decimal P_0, decimal P_1, decimal Tolerance = 0m)
	{
		if (decimal.Compare(Tolerance, 0m) == 0)
		{
			Tolerance = new decimal(1.0 / Math.Pow(10.0, Helper_Math.SYS_MATH_LAM_TRON_SO));
		}
		if (decimal.Compare(Math.Abs(decimal.Subtract(P_0, P_1)), Tolerance) > 0)
		{
			return false;
		}
		return true;
	}

	public static decimal cq8LAk055d(decimal P_0)
	{
		return Math.Abs(P_0);
	}

	public static string pXhLMjB7R6(decimal P_0)
	{
		return Conversions.ToString(Math.Round(decimal.Multiply(P_0, 100m), 1)) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9984);
	}

	static a7qdXqL1cWwf62j7cfS()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool rmBZ397T3Vk2dhZXwKl8()
	{
		return gfYk667T2AXGNtHHToq9 == null;
	}

	internal static a7qdXqL1cWwf62j7cfS IXnXUD7Ta5GGBf3lk2Yx()
	{
		return (a7qdXqL1cWwf62j7cfS)gfYk667T2AXGNtHHToq9;
	}
}
