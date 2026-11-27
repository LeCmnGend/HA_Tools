using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;

namespace J7pwu4EGfcYibpoPUnm;

[StandardModule]
internal sealed class mVtRkgECZG9KM9dl9uZ
{
	internal static object YgtGje74OSjlnKiTRQjK;

	private static string qdIERqUH2w(object P_0)
	{
		byte[] bytes = Encoding.UTF8.GetBytes((string)P_0);
		SHA1CryptoServiceProvider sHA1CryptoServiceProvider = new SHA1CryptoServiceProvider();
		return BitConverter.ToString(sHA1CryptoServiceProvider.ComputeHash(bytes)).Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4462), "");
	}

	private static string lHjELSvZ2k(object P_0)
	{
		SHA256 sHA = SHA256.Create();
		byte[] bytes = Encoding.UTF8.GetBytes((string)P_0);
		byte[] array = sHA.ComputeHash(bytes);
		return AhPEX8JXTe(array);
	}

	private static string Yo3ES3bLWt(object P_0)
	{
		SHA384 sHA = SHA384.Create();
		byte[] bytes = Encoding.UTF8.GetBytes((string)P_0);
		byte[] array = sHA.ComputeHash(bytes);
		return AhPEX8JXTe(array);
	}

	private static string BPcEVh0F5O(object P_0)
	{
		SHA512 sHA = SHA512.Create();
		byte[] bytes = Encoding.UTF8.GetBytes((string)P_0);
		byte[] array = sHA.ComputeHash(bytes);
		return AhPEX8JXTe(array);
	}

	private static string O70Eg2OplB(object P_0)
	{
		SHA1 sHA = SHA1.Create();
		FileStream fileStream = File.OpenRead((string)P_0);
		fileStream.Position = 0L;
		byte[] array = sHA.ComputeHash(fileStream);
		string result = AhPEX8JXTe(array);
		fileStream.Close();
		return result;
	}

	private static string rKAEjvDEZ5(object P_0)
	{
		SHA256 sHA = SHA256.Create();
		FileStream fileStream = File.OpenRead((string)P_0);
		fileStream.Position = 0L;
		byte[] array = sHA.ComputeHash(fileStream);
		string result = AhPEX8JXTe(array);
		fileStream.Close();
		return result;
	}

	private static string ByDEt9ybZX(object P_0)
	{
		SHA384 sHA = SHA384.Create();
		FileStream fileStream = File.OpenRead((string)P_0);
		fileStream.Position = 0L;
		byte[] array = sHA.ComputeHash(fileStream);
		string result = AhPEX8JXTe(array);
		fileStream.Close();
		return result;
	}

	private static string oDvEhracDm(object P_0)
	{
		SHA512 sHA = SHA512.Create();
		FileStream fileStream = File.OpenRead((string)P_0);
		fileStream.Position = 0L;
		byte[] array = sHA.ComputeHash(fileStream);
		string result = AhPEX8JXTe(array);
		fileStream.Close();
		return result;
	}

	private static string AhPEX8JXTe(object P_0)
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

	public static bool m9WEEHHY4H(object P_0, object P_1)
	{
		string left = oDvEhracDm(P_0);
		if (Operators.CompareString(left, (string)P_1, TextCompare: false) == 0)
		{
			return true;
		}
		return false;
	}

	static mVtRkgECZG9KM9dl9uZ()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool nhg324744cDyVNvhraTK()
	{
		return YgtGje74OSjlnKiTRQjK == null;
	}

	internal static mVtRkgECZG9KM9dl9uZ W7T1j974l5gCEHFdBPRp()
	{
		return (mVtRkgECZG9KM9dl9uZ)YgtGje74OSjlnKiTRQjK;
	}
}
