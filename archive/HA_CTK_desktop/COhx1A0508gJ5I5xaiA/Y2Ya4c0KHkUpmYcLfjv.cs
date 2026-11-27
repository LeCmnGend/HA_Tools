using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace GeneratedNamespace_0001;

internal class GeneratedType_0042
{
	private object stringField_0383;

	private object tripleDESCryptoServiceProviderField_0384;

	private static object vDBfdd6EulolnenUXoCF;

	public GeneratedType_0042()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		stringField_0383 = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(15672);
		tripleDESCryptoServiceProviderField_0384 = new TripleDESCryptoServiceProvider();
		((TripleDES)tripleDESCryptoServiceProviderField_0384).Key = generatedMethod_0385((string)stringField_0383, ((SymmetricAlgorithm)tripleDESCryptoServiceProviderField_0384).KeySize / 8);
		((SymmetricAlgorithm)tripleDESCryptoServiceProviderField_0384).IV = generatedMethod_0385("", ((SymmetricAlgorithm)tripleDESCryptoServiceProviderField_0384).BlockSize / 8);
	}

	private byte[] generatedMethod_0385(string P_0, int P_1)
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
		CryptoStream cryptoStream = new CryptoStream(memoryStream, ((SymmetricAlgorithm)tripleDESCryptoServiceProviderField_0384).CreateEncryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(bytes, 0, bytes.Length);
		cryptoStream.FlushFinalBlock();
		return Convert.ToBase64String(memoryStream.ToArray());
	}

	public string V0t0W9goBW(string P_0)
	{
		byte[] array = Convert.FromBase64String(P_0);
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream cryptoStream = new CryptoStream(memoryStream, ((SymmetricAlgorithm)tripleDESCryptoServiceProviderField_0384).CreateDecryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(array, 0, array.Length);
		cryptoStream.FlushFinalBlock();
		return Encoding.Unicode.GetString(memoryStream.ToArray());
	}

	static GeneratedType_0042()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool g3lmsh6EAIh8NibvSnfu()
	{
		return vDBfdd6EulolnenUXoCF == null;
	}

	internal static GeneratedType_0042 mUP3EU6EM3akTS4SYGmo()
	{
		return (GeneratedType_0042)vDBfdd6EulolnenUXoCF;
	}
}
