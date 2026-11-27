using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace GeneratedNamespace_0018;

internal class MyyMXajws0Ctm9MUWWG
{
	private object JuetHIV02H;

	private object tripleDESCryptoServiceProviderField_1250;

	internal static object vawKLP78HiylQsMJeDDB;

	public MyyMXajws0Ctm9MUWWG()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		JuetHIV02H = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(15672);
		tripleDESCryptoServiceProviderField_1250 = new TripleDESCryptoServiceProvider();
		((TripleDES)tripleDESCryptoServiceProviderField_1250).Key = generatedMethod_1251((string)JuetHIV02H, ((SymmetricAlgorithm)tripleDESCryptoServiceProviderField_1250).KeySize / 8);
		((SymmetricAlgorithm)tripleDESCryptoServiceProviderField_1250).IV = generatedMethod_1251("", ((SymmetricAlgorithm)tripleDESCryptoServiceProviderField_1250).BlockSize / 8);
	}

	private byte[] generatedMethod_1251(string P_0, int P_1)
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
		CryptoStream cryptoStream = new CryptoStream(memoryStream, ((SymmetricAlgorithm)tripleDESCryptoServiceProviderField_1250).CreateEncryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(bytes, 0, bytes.Length);
		cryptoStream.FlushFinalBlock();
		return Convert.ToBase64String(memoryStream.ToArray());
	}

	public string nYvt7nu8v7(string P_0)
	{
		byte[] array = Convert.FromBase64String(P_0);
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream cryptoStream = new CryptoStream(memoryStream, ((SymmetricAlgorithm)tripleDESCryptoServiceProviderField_1250).CreateDecryptor(), CryptoStreamMode.Write);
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
