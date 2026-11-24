using System;
using System.Net.NetworkInformation;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common;

public class clsFunc_HDD
{
	internal static clsFunc_HDD tbh0kp69tWXfoagxs5RP;

	public clsFunc_HDD()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static string Return_MACAddress()
	{
		return new Guid(NetworkInterface.GetAllNetworkInterfaces()[NetworkInterface.LoopbackInterfaceIndex].Id).ToString();
	}

	public static string Return_MACAddress_TrueFormat()
	{
		string result = "";
		try
		{
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			result = allNetworkInterfaces[0].GetPhysicalAddress().ToString();
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	static clsFunc_HDD()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool st0bVZ69hfxXNhmyETZo()
	{
		return tbh0kp69tWXfoagxs5RP == null;
	}

	internal static clsFunc_HDD twMnBD69XAoRAS0xHIAC()
	{
		return tbh0kp69tWXfoagxs5RP;
	}
}
