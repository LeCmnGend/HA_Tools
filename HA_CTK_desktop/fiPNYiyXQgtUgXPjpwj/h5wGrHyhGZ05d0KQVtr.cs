using System;
using System.Globalization;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;

namespace fiPNYiyXQgtUgXPjpwj;

[StandardModule]
internal sealed class h5wGrHyhGZ05d0KQVtr
{
	internal static object rX6jZV6hdtj6NHTS0gry;

	public static string NoGyElWS6u(object P_0)
	{
		string text = ((string)(P_0 ?? string.Empty)).Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4468), "");
		int num = 0;
		checked
		{
			while (text.Contains(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4474)))
			{
				int num2 = text.LastIndexOf('(');
				if (num2 == -1)
				{
					break;
				}
				int num3 = text.IndexOf(')', num2 + 1);
				if (num3 == -1)
				{
					break;
				}
				string text2 = text.Substring(num2 + 1, num3 - num2 - 1);
				decimal num4 = jAryiGT3d5(text2);
				string text3 = ((num2 > 0) ? text.Substring(0, num2) : "");
				string text4 = ((num3 + 1 >= text.Length) ? "" : text.Substring(num3 + 1));
				StringBuilder stringBuilder = new StringBuilder();
				if (text3.Length > 0)
				{
					stringBuilder.Append(text3);
					char c = text3[text3.Length - 1];
					if (char.IsDigit(c) || c == ')')
					{
						stringBuilder.Append(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4486));
					}
				}
				stringBuilder.Append(num4.ToString(CultureInfo.InvariantCulture));
				if (text4.Length > 0)
				{
					char c2 = text4[0];
					if (char.IsDigit(c2) || c2 == '(')
					{
						stringBuilder.Append(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4486));
					}
					stringBuilder.Append(text4);
				}
				text = stringBuilder.ToString();
				num++;
				if (num > 1000)
				{
					break;
				}
			}
			return Conversions.ToString(jAryiGT3d5(text));
		}
	}

	private static decimal jAryiGT3d5(object P_0)
	{
		string text = ((string)P_0).Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4462), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4492));
		string[] array = text.Split('+');
		decimal num = 0m;
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			num = decimal.Add(num, PWsyUA2qHx(text2));
		}
		return num;
	}

	private static decimal PWsyUA2qHx(object P_0)
	{
		string[] array = ((string)P_0).Split(new char[1] { '*' });
		decimal num = Srwy99SQMw(array[0]);
		checked
		{
			int num2 = array.Length - 1;
			for (int i = 1; i <= num2; i++)
			{
				num = decimal.Multiply(num, Srwy99SQMw(array[i]));
			}
			return num;
		}
	}

	private static decimal Srwy99SQMw(object P_0)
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

	static h5wGrHyhGZ05d0KQVtr()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool y5Yq2O6hxw8PTh20pVFk()
	{
		return rX6jZV6hdtj6NHTS0gry == null;
	}

	internal static h5wGrHyhGZ05d0KQVtr TK5jR76hb4FSGg2mkslW()
	{
		return (h5wGrHyhGZ05d0KQVtr)rX6jZV6hdtj6NHTS0gry;
	}
}
