using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace h5UZSwEQ72ZlOKiZQgL;

internal class PnFwb1EkOfHANyrHX8e
{
	private object jj7EdZHaVI;

	private object R3mExGQXNr;

	internal static object tbq5gr7Oz2xBubUajxc9;

	public PnFwb1EkOfHANyrHX8e()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		jj7EdZHaVI = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(15672);
		R3mExGQXNr = new TripleDESCryptoServiceProvider();
		((TripleDES)R3mExGQXNr).Key = DG8Ep1SZ5l((string)jj7EdZHaVI, ((SymmetricAlgorithm)R3mExGQXNr).KeySize / 8);
		((SymmetricAlgorithm)R3mExGQXNr).IV = DG8Ep1SZ5l("", ((SymmetricAlgorithm)R3mExGQXNr).BlockSize / 8);
	}

	private byte[] DG8Ep1SZ5l(string P_0, int P_1)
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
		CryptoStream cryptoStream = new CryptoStream(memoryStream, ((SymmetricAlgorithm)R3mExGQXNr).CreateEncryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(bytes, 0, bytes.Length);
		cryptoStream.FlushFinalBlock();
		return Convert.ToBase64String(memoryStream.ToArray());
	}

	public string Wl9Esw0nPc(string P_0)
	{
		byte[] array = Convert.FromBase64String(P_0);
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream cryptoStream = new CryptoStream(memoryStream, ((SymmetricAlgorithm)R3mExGQXNr).CreateDecryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(array, 0, array.Length);
		cryptoStream.FlushFinalBlock();
		return Encoding.Unicode.GetString(memoryStream.ToArray());
	}

	static PnFwb1EkOfHANyrHX8e()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool RLvLjH74TaVtGy5YCJ16()
	{
		return tbq5gr7Oz2xBubUajxc9 == null;
	}

	internal static PnFwb1EkOfHANyrHX8e p0tTmp746T8hkQtUcBLN()
	{
		return (PnFwb1EkOfHANyrHX8e)tbq5gr7Oz2xBubUajxc9;
	}
}
