using System;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;
using kcs_common;

namespace GeneratedNamespace_0041;

[StandardModule]
internal sealed class GeneratedType_0102
{
	private static object QpvEOv61kYoUMvUHmaD8;

	public static decimal emynwUbYF8(decimal P_0, int P_1 = 0)
	{
		return Math.Round(P_0, P_1);
	}

	public static int oEPnzPglY7(decimal P_0, int P_1, bool P_2 = true)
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

	public static bool hjQBThVfiq(decimal P_0, decimal P_1, decimal Tolerance = 0m)
	{
		if (decimal.Compare(Tolerance, 0m) == 0)
		{
			Tolerance = new decimal(1.0 / Math.Pow(10.0, Helper_Math.SYS_MATH_LAM_TRON_SO));
		}
		if (decimal.Compare(Math.Abs(decimal.Subtract(P_0, P_1)), Tolerance) <= 0)
		{
			return true;
		}
		return false;
	}

	public static decimal GewB6VBKbT(decimal P_0)
	{
		return Math.Abs(P_0);
	}

	public static string lSoB7bTBSy(decimal P_0)
	{
		return Conversions.ToString(Math.Round(decimal.Multiply(P_0, 100m), 1)) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9984);
	}

	static GeneratedType_0102()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool jEifNy61QJvTuyBeAID6()
	{
		return QpvEOv61kYoUMvUHmaD8 == null;
	}

	internal static GeneratedType_0102 MtJ91q61ppB9NBeotrnM()
	{
		return (GeneratedType_0102)QpvEOv61kYoUMvUHmaD8;
	}
}
