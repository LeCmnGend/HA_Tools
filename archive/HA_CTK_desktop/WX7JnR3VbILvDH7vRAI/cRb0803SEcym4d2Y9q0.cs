using System.Threading;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;
using kcs_common_wpf;

namespace WX7JnR3VbILvDH7vRAI;

[StandardModule]
internal sealed class cRb0803SEcym4d2Y9q0
{
	private static object YHOG7P6wk9Uuu0XJDvNU;

	public static void BEj3g7jBwH()
	{
		clsProgressBar clsProgressBar2 = new clsProgressBar(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(33538));
		clsProgressBar2.Progress_Label = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(33556);
		clsProgressBar2.Max_Value = 100m;
		clsProgressBar2.Current_Value = 0m;
		clsProgressBar2.Show();
		int num = 1;
		do
		{
			Thread.Sleep(50);
			clsProgressBar clsProgressBar3;
			(clsProgressBar3 = clsProgressBar2).Current_Value = decimal.Add(clsProgressBar3.Current_Value, 1m);
			clsProgressBar2.Progress_Label = string.Format(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(33596), clsProgressBar2.Current_Value, clsProgressBar2.Max_Value);
			num = checked(num + 1);
		}
		while (num <= 100);
	}

	static cRb0803SEcym4d2Y9q0()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool rLufYt6wQUDqabPLtuWm()
	{
		return YHOG7P6wk9Uuu0XJDvNU == null;
	}

	internal static cRb0803SEcym4d2Y9q0 POunbr6wpc0HpnfSL2pt()
	{
		return (cRb0803SEcym4d2Y9q0)YHOG7P6wk9Uuu0XJDvNU;
	}
}
