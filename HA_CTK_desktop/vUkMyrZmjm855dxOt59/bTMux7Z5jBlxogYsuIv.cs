using System;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;
using ctk_common;

namespace vUkMyrZmjm855dxOt59;

[StandardModule]
internal sealed class bTMux7Z5jBlxogYsuIv
{
	private static object DgCbJy6XPOLMTKU0wiPB;

	public static decimal w7FZcvGjgk(decimal P_0, int P_1 = 0)
	{
		return Math.Round(P_0, P_1);
	}

	public static int vDlZWpFqjv(decimal P_0, int P_1, bool P_2 = true)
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

	public static bool vnMZYSMafS(decimal P_0, decimal P_1, decimal Tolerance = 0m)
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

	public static decimal pJUZnyaebR(decimal P_0)
	{
		return Math.Abs(P_0);
	}

	public static string lOoZBPI3tL(decimal P_0)
	{
		return Conversions.ToString(Math.Round(decimal.Multiply(P_0, 100m), 1)) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9984);
	}

	static bTMux7Z5jBlxogYsuIv()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool j1Mqee6XKO4S1NprFRGh()
	{
		return DgCbJy6XPOLMTKU0wiPB == null;
	}

	internal static bTMux7Z5jBlxogYsuIv l8fufO6X5HHVR7XiJBQM()
	{
		return (bTMux7Z5jBlxogYsuIv)DgCbJy6XPOLMTKU0wiPB;
	}
}
