#define DEBUG
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common_wpf;

public class clsLocator
{
	private string stringField_0908;

	internal static clsLocator LOgxwb6wT5JbVme9YuRa;

	public clsLocator()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public void InstallLocator(string path)
	{
		stringField_0908 = path;
		AppDomain.CurrentDomain.AssemblyResolve += generatedMethod_0909;
	}

	private Assembly generatedMethod_0909(object P_0, ResolveEventArgs P_1)
	{
		int num = P_1.Name.IndexOf(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5788));
		if (num > -1)
		{
			try
			{
				string text = P_1.Name.Substring(0, num);
				string empty = string.Empty;
				empty = stringField_0908 + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10056) + text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32764);
				if (File.Exists(empty))
				{
					return Assembly.LoadFrom(empty);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Debug.WriteLine(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
		return null;
	}

	static clsLocator()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool JkIr7Z6w6ECpRkNxPxIT()
	{
		return LOgxwb6wT5JbVme9YuRa == null;
	}

	internal static clsLocator Gnbun66w79JObUSj17eJ()
	{
		return LOgxwb6wT5JbVme9YuRa;
	}
}
