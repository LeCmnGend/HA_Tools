using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;

namespace Ip0sukNQEqV7j7uslyx;

[StandardModule]
internal sealed class f8vwsbNkQ5E1orsW3ka
{
	internal static object wAc0oT6EthXRhxQSpLps;

	private static string qRfNp7ARvH(object P_0)
	{
		byte[] bytes = Encoding.UTF8.GetBytes((string)P_0);
		SHA1CryptoServiceProvider sHA1CryptoServiceProvider = new SHA1CryptoServiceProvider();
		return BitConverter.ToString(sHA1CryptoServiceProvider.ComputeHash(bytes)).Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4462), "");
	}

	private static string KK0NItnlmJ(object P_0)
	{
		SHA256 sHA = SHA256.Create();
		byte[] bytes = Encoding.UTF8.GetBytes((string)P_0);
		byte[] array = sHA.ComputeHash(bytes);
		return HWNNanIswU(array);
	}

	private static string JLkNsCEkcE(object P_0)
	{
		SHA384 sHA = SHA384.Create();
		byte[] bytes = Encoding.UTF8.GetBytes((string)P_0);
		byte[] array = sHA.ComputeHash(bytes);
		return HWNNanIswU(array);
	}

	private static string MgBNd6EqK0(object P_0)
	{
		SHA512 sHA = SHA512.Create();
		byte[] bytes = Encoding.UTF8.GetBytes((string)P_0);
		byte[] array = sHA.ComputeHash(bytes);
		return HWNNanIswU(array);
	}

	private static string HYgNxMnrhL(object P_0)
	{
		SHA1 sHA = SHA1.Create();
		FileStream fileStream = File.OpenRead((string)P_0);
		fileStream.Position = 0L;
		byte[] array = sHA.ComputeHash(fileStream);
		string result = HWNNanIswU(array);
		fileStream.Close();
		return result;
	}

	private static string aApNbT7lyf(object P_0)
	{
		SHA256 sHA = SHA256.Create();
		FileStream fileStream = File.OpenRead((string)P_0);
		fileStream.Position = 0L;
		byte[] array = sHA.ComputeHash(fileStream);
		string result = HWNNanIswU(array);
		fileStream.Close();
		return result;
	}

	private static string C6bN2mgdgP(object P_0)
	{
		SHA384 sHA = SHA384.Create();
		FileStream fileStream = File.OpenRead((string)P_0);
		fileStream.Position = 0L;
		byte[] array = sHA.ComputeHash(fileStream);
		string result = HWNNanIswU(array);
		fileStream.Close();
		return result;
	}

	private static string mbEN38FBIv(object P_0)
	{
		SHA512 sHA = SHA512.Create();
		FileStream fileStream = File.OpenRead((string)P_0);
		fileStream.Position = 0L;
		byte[] array = sHA.ComputeHash(fileStream);
		string result = HWNNanIswU(array);
		fileStream.Close();
		return result;
	}

	private static string HWNNanIswU(object P_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		checked
		{
			int num = ((Array)P_0).Length - 1;
			for (int i = 0; i <= num; i++)
			{
				stringBuilder.Append(((byte[])P_0)[i].ToString(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(13364)));
			}
			return stringBuilder.ToString();
		}
	}

	public static bool TyFNCPHjV6(object P_0, object P_1)
	{
		string left = mbEN38FBIv(P_0);
		if (Operators.CompareString(left, (string)P_1, TextCompare: false) != 0)
		{
			return false;
		}
		return true;
	}

	static f8vwsbNkQ5E1orsW3ka()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool fgBOvR6Eh6lfCqp5npc7()
	{
		return wAc0oT6EthXRhxQSpLps == null;
	}

	internal static f8vwsbNkQ5E1orsW3ka KFFtnt6EXRly9XwjNM1t()
	{
		return (f8vwsbNkQ5E1orsW3ka)wAc0oT6EthXRhxQSpLps;
	}
}
