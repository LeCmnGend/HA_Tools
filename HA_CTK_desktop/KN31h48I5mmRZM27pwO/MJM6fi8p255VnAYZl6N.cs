using System;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;

namespace KN31h48I5mmRZM27pwO;

[StandardModule]
internal sealed class MJM6fi8p255VnAYZl6N
{
	internal static object iBeZu76jGCCx2yv0ZNhN;

	public static decimal oPD8s2yJoe(object P_0)
	{
		string text = ((string)P_0).Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4468), "");
		checked
		{
			int num = Strings.Len(text) - 1;
			for (int i = 1; i <= num; i++)
			{
				if (Operators.CompareString(Strings.Mid(text, i, 1), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4474), TextCompare: false) != 0)
				{
					continue;
				}
				int num2 = i + 2;
				int num3 = Strings.Len(text);
				for (int j = num2; j <= num3 && Operators.CompareString(Strings.Mid(text, j, 1), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4474), TextCompare: false) != 0; j++)
				{
					if (Operators.CompareString(Strings.Mid(text, j, 1), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4480), TextCompare: false) == 0)
					{
						string text2 = Strings.Mid(text, i + 1, j - i - 1);
						decimal num4 = HIr8dmircG(text2);
						string text3 = Strings.Left(text, i - 1);
						string text4 = Strings.Mid(text, j + 1);
						text = text3;
						if (Versioned.IsNumeric(Strings.Right(text3, 1)) & (Operators.CompareString(Strings.Right(text3, 1), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4474), TextCompare: false) != 0))
						{
							text += LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4486);
						}
						text += Conversions.ToString(num4);
						if (Versioned.IsNumeric(Strings.Left(text4, 1)) & (Operators.CompareString(Strings.Left(text4, 1), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4480), TextCompare: false) != 0))
						{
							text += LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4486);
						}
						text += text4;
					}
				}
			}
			return HIr8dmircG(text);
		}
	}

	private static decimal HIr8dmircG(object P_0)
	{
		string text = ((string)P_0).Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4462), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4492));
		string[] array = text.Split('+');
		decimal num = 0m;
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			num = decimal.Add(num, qUC8xJ5NoB(text2));
		}
		return num;
	}

	private static decimal qUC8xJ5NoB(object P_0)
	{
		string[] array = ((string)P_0).Split(new char[1] { '*' });
		decimal num = KpY8bh2ILl(array[0]);
		checked
		{
			int num2 = array.Length - 1;
			for (int i = 1; i <= num2; i++)
			{
				num = decimal.Multiply(num, KpY8bh2ILl(array[i]));
			}
			return num;
		}
	}

	private static decimal KpY8bh2ILl(object P_0)
	{
		string[] array = ((string)P_0).Split(new char[1] { '/' });
		decimal num = new decimal(Conversions.ToDouble(array[0]));
		checked
		{
			int num2 = array.Length - 1;
			for (int i = 1; i <= num2; i++)
			{
				num = new decimal(Convert.ToDouble(num) / Conversions.ToDouble(array[i]));
			}
			return num;
		}
	}

	static MJM6fi8p255VnAYZl6N()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool AYqfUt6jRUpDFi5ftd7x()
	{
		return iBeZu76jGCCx2yv0ZNhN == null;
	}

	internal static MJM6fi8p255VnAYZl6N WmMnXQ6jL5GooHpLmBxo()
	{
		return (MJM6fi8p255VnAYZl6N)iBeZu76jGCCx2yv0ZNhN;
	}
}
