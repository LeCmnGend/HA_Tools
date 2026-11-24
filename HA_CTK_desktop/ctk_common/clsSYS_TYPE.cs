using System;
using System.IO;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using GeneratedNamespace_0049;
using kcs_common_wpf;

namespace ctk_common;

public class clsSYS_TYPE
{
	public struct Config_Info
	{
		public bool isNormalSize;

		public bool isTopmot;

		public bool isRoundUp;

		public bool isAddOne;

		public decimal L_Steel;

		public decimal R_Steel;

		public bool Chk_isSL;

		public bool Chk_Get;

		internal static object hkbmKK6XUA1uR58a271L;

		public void Set_Default()
		{
			isNormalSize = true;
			isTopmot = false;
			isRoundUp = true;
			isAddOne = true;
			L_Steel = 100m;
			R_Steel = 50m;
			Chk_isSL = true;
			Chk_Get = true;
		}

		static Config_Info()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool S31Iq16X99yFYuVpQGs1()
		{
			return hkbmKK6XUA1uR58a271L == null;
		}

		internal static object jwdl4m6XevQdwejZbaGq()
		{
			return hkbmKK6XUA1uR58a271L;
		}
	}

	public static int SYS_CURRENT_ID_CONTROL;

	public static Config_Info SYS_Config;

	internal static clsSYS_TYPE i3G9ZA6h5WFTIiSykpNo;

	public clsSYS_TYPE()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static void Load_Config()
	{
		try
		{
			if (File.Exists((string)GeneratedType_0027.ldwyoTEcrE))
			{
				using (StreamReader streamReader = new StreamReader((string)GeneratedType_0027.ldwyoTEcrE, Encoding.UTF8))
				{
					SYS_Config.isNormalSize = bool.Parse(streamReader.ReadLine());
					SYS_Config.isTopmot = bool.Parse(streamReader.ReadLine());
					SYS_Config.isRoundUp = bool.Parse(streamReader.ReadLine());
					SYS_Config.isAddOne = bool.Parse(streamReader.ReadLine());
					SYS_Config.L_Steel = decimal.Parse(streamReader.ReadLine());
					SYS_Config.R_Steel = decimal.Parse(streamReader.ReadLine());
					SYS_Config.Chk_isSL = bool.Parse(streamReader.ReadLine());
					SYS_Config.Chk_Get = bool.Parse(streamReader.ReadLine());
					return;
				}
			}
			SYS_Config.Set_Default();
		}
		catch (IOException projectError)
		{
			ProjectData.SetProjectError(projectError);
			SYS_Config.Set_Default();
			ProjectData.ClearProjectError();
		}
		catch (Exception projectError2)
		{
			ProjectData.SetProjectError(projectError2);
			SYS_Config.Set_Default();
			ProjectData.ClearProjectError();
		}
	}

	public static void Save_Config()
	{
		try
		{
			using StreamWriter streamWriter = new StreamWriter((string)GeneratedType_0027.ldwyoTEcrE, append: false, Encoding.UTF8);
			streamWriter.WriteLine(SYS_Config.isNormalSize);
			streamWriter.WriteLine(SYS_Config.isTopmot);
			streamWriter.WriteLine(SYS_Config.isRoundUp);
			streamWriter.WriteLine(SYS_Config.isAddOne);
			streamWriter.WriteLine(SYS_Config.L_Steel);
			streamWriter.WriteLine(SYS_Config.R_Steel);
			streamWriter.WriteLine(SYS_Config.Chk_isSL);
			streamWriter.WriteLine(SYS_Config.Chk_Get);
		}
		catch (IOException ex)
		{
			ProjectData.SetProjectError(ex);
			IOException ex2 = ex;
			kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10820) + ex2.Message);
			ProjectData.ClearProjectError();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10820) + ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	static clsSYS_TYPE()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool c5NVbF6hmGiCMDLL4CSr()
	{
		return i3G9ZA6h5WFTIiSykpNo == null;
	}

	internal static clsSYS_TYPE phEdFp6hcn1Yh94T7RAy()
	{
		return i3G9ZA6h5WFTIiSykpNo;
	}
}
