using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace GeneratedNamespace_0048;

internal class GeneratedType_0150
{
	private object stringField_1289;

	private object tripleDESCryptoServiceProviderField_1290;

	internal static object tbq5gr7Oz2xBubUajxc9;

	public GeneratedType_0150()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		stringField_1289 = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(15672);
		tripleDESCryptoServiceProviderField_1290 = new TripleDESCryptoServiceProvider();
		((TripleDES)tripleDESCryptoServiceProviderField_1290).Key = generatedMethod_1291((string)stringField_1289, ((SymmetricAlgorithm)tripleDESCryptoServiceProviderField_1290).KeySize / 8);
		((SymmetricAlgorithm)tripleDESCryptoServiceProviderField_1290).IV = generatedMethod_1291("", ((SymmetricAlgorithm)tripleDESCryptoServiceProviderField_1290).BlockSize / 8);
	}

	private byte[] generatedMethod_1291(string P_0, int P_1)
	{
		SHA1CryptoServiceProvider sHA1CryptoServiceProvider = new SHA1CryptoServiceProvider();
		byte[] bytes = Encoding.Unicode.GetBytes(P_0);
		byte[] arySrc = sHA1CryptoServiceProvider.ComputeHash(bytes);
		return (byte[])Utils.CopyArray(arySrc, new byte[checked(P_1 - 1 + 1)]);
	}

	public string JyWEITodlO(string P_0)
	{
		byte[] bytes = Encoding.Unicode.GetBytes(P_0);
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream cryptoStream = new CryptoStream(memoryStream, ((SymmetricAlgorithm)tripleDESCryptoServiceProviderField_1290).CreateEncryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(bytes, 0, bytes.Length);
		cryptoStream.FlushFinalBlock();
		return Convert.ToBase64String(memoryStream.ToArray());
	}

	public string Wl9Esw0nPc(string P_0)
	{
		byte[] array = Convert.FromBase64String(P_0);
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream cryptoStream = new CryptoStream(memoryStream, ((SymmetricAlgorithm)tripleDESCryptoServiceProviderField_1290).CreateDecryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(array, 0, array.Length);
		cryptoStream.FlushFinalBlock();
		return Encoding.Unicode.GetString(memoryStream.ToArray());
	}

	static GeneratedType_0150()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool RLvLjH74TaVtGy5YCJ16()
	{
		return tbq5gr7Oz2xBubUajxc9 == null;
	}

	internal static GeneratedType_0150 p0tTmp746T8hkQtUcBLN()
	{
		return (GeneratedType_0150)tbq5gr7Oz2xBubUajxc9;
	}
}
