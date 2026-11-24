using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace PnCJ5UjzsZInJ7GC5vQ;

internal class MyyMXajws0Ctm9MUWWG
{
	private object JuetHIV02H;

	private object LsAt8SqgVp;

	internal static object vawKLP78HiylQsMJeDDB;

	public MyyMXajws0Ctm9MUWWG()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		JuetHIV02H = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(15672);
		LsAt8SqgVp = new TripleDESCryptoServiceProvider();
		((TripleDES)LsAt8SqgVp).Key = JqWtTrhScy((string)JuetHIV02H, ((SymmetricAlgorithm)LsAt8SqgVp).KeySize / 8);
		((SymmetricAlgorithm)LsAt8SqgVp).IV = JqWtTrhScy("", ((SymmetricAlgorithm)LsAt8SqgVp).BlockSize / 8);
	}

	private byte[] JqWtTrhScy(string P_0, int P_1)
	{
		SHA1CryptoServiceProvider sHA1CryptoServiceProvider = new SHA1CryptoServiceProvider();
		byte[] bytes = Encoding.Unicode.GetBytes(P_0);
		byte[] arySrc = sHA1CryptoServiceProvider.ComputeHash(bytes);
		return (byte[])Utils.CopyArray(arySrc, new byte[checked(P_1 - 1 + 1)]);
	}

	public string k1yt6rQbE8(string P_0)
	{
		byte[] bytes = Encoding.Unicode.GetBytes(P_0);
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream cryptoStream = new CryptoStream(memoryStream, ((SymmetricAlgorithm)LsAt8SqgVp).CreateEncryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(bytes, 0, bytes.Length);
		cryptoStream.FlushFinalBlock();
		return Convert.ToBase64String(memoryStream.ToArray());
	}

	public string nYvt7nu8v7(string P_0)
	{
		byte[] array = Convert.FromBase64String(P_0);
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream cryptoStream = new CryptoStream(memoryStream, ((SymmetricAlgorithm)LsAt8SqgVp).CreateDecryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(array, 0, array.Length);
		cryptoStream.FlushFinalBlock();
		return Encoding.Unicode.GetString(memoryStream.ToArray());
	}

	static MyyMXajws0Ctm9MUWWG()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool fNUpJp788PJmWv0kwVQ8()
	{
		return vawKLP78HiylQsMJeDDB == null;
	}

	internal static MyyMXajws0Ctm9MUWWG jxC0v278O8b5AJK0vQ0W()
	{
		return (MyyMXajws0Ctm9MUWWG)vawKLP78HiylQsMJeDDB;
	}
}
