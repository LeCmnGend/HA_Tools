using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace COhx1A0508gJ5I5xaiA;

internal class Y2Ya4c0KHkUpmYcLfjv
{
	private object eY90YmOtF3;

	private object cD70nY0jxh;

	private static object vDBfdd6EulolnenUXoCF;

	public Y2Ya4c0KHkUpmYcLfjv()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		eY90YmOtF3 = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(15672);
		cD70nY0jxh = new TripleDESCryptoServiceProvider();
		((TripleDES)cD70nY0jxh).Key = iTJ0mGJA6a((string)eY90YmOtF3, ((SymmetricAlgorithm)cD70nY0jxh).KeySize / 8);
		((SymmetricAlgorithm)cD70nY0jxh).IV = iTJ0mGJA6a("", ((SymmetricAlgorithm)cD70nY0jxh).BlockSize / 8);
	}

	private byte[] iTJ0mGJA6a(string P_0, int P_1)
	{
		SHA1CryptoServiceProvider sHA1CryptoServiceProvider = new SHA1CryptoServiceProvider();
		byte[] bytes = Encoding.Unicode.GetBytes(P_0);
		byte[] arySrc = sHA1CryptoServiceProvider.ComputeHash(bytes);
		return (byte[])Utils.CopyArray(arySrc, new byte[checked(P_1 - 1 + 1)]);
	}

	public string QM80c6TJMM(string P_0)
	{
		byte[] bytes = Encoding.Unicode.GetBytes(P_0);
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream cryptoStream = new CryptoStream(memoryStream, ((SymmetricAlgorithm)cD70nY0jxh).CreateEncryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(bytes, 0, bytes.Length);
		cryptoStream.FlushFinalBlock();
		return Convert.ToBase64String(memoryStream.ToArray());
	}

	public string V0t0W9goBW(string P_0)
	{
		byte[] array = Convert.FromBase64String(P_0);
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream cryptoStream = new CryptoStream(memoryStream, ((SymmetricAlgorithm)cD70nY0jxh).CreateDecryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(array, 0, array.Length);
		cryptoStream.FlushFinalBlock();
		return Encoding.Unicode.GetString(memoryStream.ToArray());
	}

	static Y2Ya4c0KHkUpmYcLfjv()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool g3lmsh6EAIh8NibvSnfu()
	{
		return vDBfdd6EulolnenUXoCF == null;
	}

	internal static Y2Ya4c0KHkUpmYcLfjv mUP3EU6EM3akTS4SYGmo()
	{
		return (Y2Ya4c0KHkUpmYcLfjv)vDBfdd6EulolnenUXoCF;
	}
}
