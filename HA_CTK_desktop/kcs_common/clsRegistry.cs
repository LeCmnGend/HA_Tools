using System.Reflection;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common;

public class clsRegistry
{
	public static string KCS_Root_Key;

	private static clsRegistry WXM8Fw6e03srhObLq32N;

	static clsRegistry()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		KCS_Root_Key = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24274);
	}

	public clsRegistry()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static void Registry_KCS_Save_Key_Ex(string key, string value)
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(KCS_Root_Key, writable: true);
		if (registryKey == null)
		{
			Registry.CurrentUser.CreateSubKey(KCS_Root_Key);
			registryKey = Registry.CurrentUser.OpenSubKey(KCS_Root_Key, writable: true);
		}
		registryKey.SetValue(key, value, RegistryValueKind.String);
	}

	public static string Registry_KCS_Load_Key_Ex(string key)
	{
		string result = "";
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(KCS_Root_Key);
		if (registryKey != null)
		{
			return Conversions.ToString(registryKey.GetValue(key, ""));
		}
		return result;
	}

	public static bool Check_Registry_KCS_Exit()
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(KCS_Root_Key, writable: true);
		if (registryKey == null)
		{
			return false;
		}
		return true;
	}

	private static void generatedMethod_0591()
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24316), writable: true);
		registryKey.SetValue(clsSYS_VAR.SYS_REG_Soft_Name, Assembly.GetEntryAssembly().Location);
		registryKey.Close();
	}

	private static void laUWnxwNE3()
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24316), writable: true);
		registryKey.DeleteValue(clsSYS_VAR.SYS_REG_Soft_Name);
		registryKey.Close();
	}

	private static bool FXSWBOicKl()
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24316), writable: true);
		bool result = (Operators.ConditionalCompareObjectNotEqual(registryKey.GetValue(clsSYS_VAR.SYS_REG_Soft_Name), null, TextCompare: false) ? true : false);
		registryKey.Close();
		return result;
	}

	private static string qAKWkelTQE()
	{
		string result = "";
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24316), writable: true);
		if (Operators.ConditionalCompareObjectNotEqual(registryKey.GetValue(clsSYS_VAR.SYS_REG_Soft_Name), null, TextCompare: false))
		{
			result = Conversions.ToString(registryKey.GetValue(clsSYS_VAR.SYS_REG_Soft_Name));
		}
		registryKey.Close();
		return result;
	}

	public static void REG_Check_Start_with_Window(bool is_make_StartWithWindow = true, bool is_CreateNew_EventIfExist = false)
	{
		if (!is_make_StartWithWindow)
		{
			if (FXSWBOicKl())
			{
				laUWnxwNE3();
			}
			return;
		}
		string left = qAKWkelTQE();
		if (Operators.CompareString(left, "", TextCompare: false) == 0)
		{
			generatedMethod_0591();
		}
		else if ((Operators.CompareString(left, Assembly.GetEntryAssembly().Location, TextCompare: false) != 0) & is_CreateNew_EventIfExist)
		{
			laUWnxwNE3();
			generatedMethod_0591();
		}
	}

	internal static bool RBdkVn6eP3KfpljSZsDq()
	{
		return WXM8Fw6e03srhObLq32N == null;
	}

	internal static clsRegistry r8W40T6eKI5fV3wRK4Yq()
	{
		return WXM8Fw6e03srhObLq32N;
	}
}
