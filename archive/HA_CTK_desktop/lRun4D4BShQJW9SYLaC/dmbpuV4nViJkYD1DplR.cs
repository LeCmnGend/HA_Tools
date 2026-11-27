using System;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;
using ctk_2024;

namespace GeneratedNamespace_0060;

[StandardModule]
internal sealed class GeneratedType_0017
{
	internal static object jGTGKR6t8pT5Pdum5OuD;

	public static decimal oSB4kW4Ajg(decimal P_0, int P_1 = 0)
	{
		return Math.Round(P_0, P_1);
	}

	public static int P3K4QHgAH0(decimal P_0, int P_1, bool P_2 = true)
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

	public static bool Haa4pHb0Iq(decimal P_0, decimal P_1, decimal Tolerance = 0m)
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

	public static decimal yB84IeOy8b(decimal P_0)
	{
		return Math.Abs(P_0);
	}

	public static string p3J4svhGaJ(decimal P_0)
	{
		return Conversions.ToString(Math.Round(decimal.Multiply(P_0, 100m), 1)) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9984);
	}

	static GeneratedType_0017()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool PJfvpU6tOLYexyfOiH7i()
	{
		return jGTGKR6t8pT5Pdum5OuD == null;
	}

	internal static GeneratedType_0017 FGroHX6t4H7Qt0fvjs4Z()
	{
		return (GeneratedType_0017)jGTGKR6t8pT5Pdum5OuD;
	}
}
