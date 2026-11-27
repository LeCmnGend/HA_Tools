using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;
using kcs_common;
using xdin5742QMayctPHw1h;

namespace ctk_2024;

[StandardModule]
public sealed class Helper_Func
{
	private static Helper_Func VkZYCk6tQRR7tQsGdsQC;

	private static byte[] BXelychNSY(object P_0)
	{
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		return mD5CryptoServiceProvider.ComputeHash(uTF8Encoding.GetBytes((string)P_0));
	}

	public static string md5(string data)
	{
		return BitConverter.ToString(BXelychNSY(data)).Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4462), "").ToLower();
	}

	public static void Trao_Doi_Gia_Tri(ref object Value_1, ref object Value_2)
	{
		object objectValue = RuntimeHelpers.GetObjectValue(Value_1);
		Value_1 = RuntimeHelpers.GetObjectValue(Value_2);
		Value_2 = RuntimeHelpers.GetObjectValue(objectValue);
	}

	public static string Return_App_Path()
	{
		string location = Assembly.GetExecutingAssembly().Location;
		location = Path.GetDirectoryName(location);
		if (Operators.CompareString(Strings.Right(location, 1), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10056), TextCompare: false) != 0)
		{
			location += LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10056);
		}
		return location;
	}

	public static string Get_Config_Folder(string SoftName = "")
	{
		if (Operators.CompareString(SoftName, "", TextCompare: false) == 0)
		{
			SoftName = clsSYS_VAR.SYS_REG_Soft_Name;
		}
		string text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10418) + SoftName;
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10056);
	}

	public static string Get_Avatar_Name(string user_name)
	{
		user_name = UBTVNr4btbKMc5RWNPP.i5l4ixXEYr(user_name);
		string[] array = user_name.Split(' ');
		if (array.Length <= 1)
		{
			return Strings.UCase(Strings.Left(user_name, 2));
		}
		return checked(Strings.UCase(Strings.Left(array[array.Length - 2], 1)) + Strings.UCase(Strings.Left(array[array.Length - 1], 1)));
	}

	public static ArrayList Get_DrawPlan_ScaleArray()
	{
		ArrayList arrayList = new ArrayList();
		arrayList.Add(50);
		arrayList.Add(75);
		arrayList.Add(100);
		arrayList.Add(150);
		arrayList.Add(200);
		arrayList.Add(250);
		arrayList.Add(300);
		return arrayList;
	}

	static Helper_Func()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool hawVOb6tpga92idsHpuv()
	{
		return VkZYCk6tQRR7tQsGdsQC == null;
	}

	internal static Helper_Func vtnAUG6tIHMuUIq5dJqM()
	{
		return VkZYCk6tQRR7tQsGdsQC;
	}
}
