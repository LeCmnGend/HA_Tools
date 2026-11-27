using System;
using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Renci.SshNet;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common;

public class clsFunc_Bunny
{
	public delegate void Update_ProgresBar(ulong uploaded);

	[CompilerGenerated]
	internal sealed class _Closure_0024__8_002D0
	{
		public Update_ProgresBar _0024VB_0024Local_Update_ProressBar_Func;

		internal static _Closure_0024__8_002D0 YqIclM6q6WlYTQi9I4aG;

		public _Closure_0024__8_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal void _Lambda_0024__0(ulong uploaded)
		{
			_0024VB_0024Local_Update_ProressBar_Func(uploaded);
		}

		static _Closure_0024__8_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool bgZt0G6q7JOCIgj4URdl()
		{
			return YqIclM6q6WlYTQi9I4aG == null;
		}

		internal static _Closure_0024__8_002D0 QOBat16qHa1WV6QQyvfx()
		{
			return YqIclM6q6WlYTQi9I4aG;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__9_002D0
	{
		public Update_ProgresBar _0024VB_0024Local_Update_ProressBar_Func;

		private static _Closure_0024__9_002D0 HGNXr56q8mdneEbChUvD;

		public _Closure_0024__9_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal void _Lambda_0024__0(ulong uploaded)
		{
			_0024VB_0024Local_Update_ProressBar_Func(uploaded);
		}

		static _Closure_0024__9_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool kUQhnn6qOfpTvNPDulZb()
		{
			return HGNXr56q8mdneEbChUvD == null;
		}

		internal static _Closure_0024__9_002D0 zKE3BU6q4TGGbrvW111h()
		{
			return HGNXr56q8mdneEbChUvD;
		}
	}

	public static SftpClient SYS_Bunny_Client;

	private static string stringField_0424;

	internal static clsFunc_Bunny N732Bx69sqYFn5fiNmAv;

	static clsFunc_Bunny()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		stringField_0424 = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21214);
	}

	public clsFunc_Bunny()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static bool Bunny_Check_Object_Exits(string object_path)
	{
		string text = clsSYS_VAR.SYS_BunnyCDN_RootPath + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10050) + object_path;
		return SYS_Bunny_Client.Exists(text);
	}

	public static bool Bunny_Create_Folder(string object_path)
	{
		bool result;
		try
		{
			string text = clsSYS_VAR.SYS_BunnyCDN_RootPath + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10050) + object_path;
			SYS_Bunny_Client.CreateDirectory(text);
			result = true;
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static bool Bunny_Connect_Start()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		bool result;
		try
		{
			SYS_Bunny_Client = new SftpClient(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21226), clsSYS_VAR.SYS_BunnyCDN_StorageZoneName, clsSYS_VAR.SYS_BunnyCDN_Password);
			((BaseClient)SYS_Bunny_Client).Connect();
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = false;
			ProjectData.ClearProjectError();
			goto IL_003f;
		}
		result = true;
		goto IL_003f;
		IL_003f:
		return result;
	}

	public static bool Bunny_Upload_File(string local_path, string server_path, string server_name, Update_ProgresBar Update_ProressBar_Func)
	{
		_Closure_0024__8_002D0 CS_0024_003C_003E8__locals2 = new _Closure_0024__8_002D0();
		CS_0024_003C_003E8__locals2._0024VB_0024Local_Update_ProressBar_Func = Update_ProressBar_Func;
		if (!Bunny_Check_Object_Exits(server_path))
		{
			Bunny_Create_Folder(server_path);
		}
		string text = clsSYS_VAR.SYS_BunnyCDN_RootPath + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10050) + server_path + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10050) + server_name + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21270);
		string text2 = local_path;
		long num = clsFunc.Get_FileSize(local_path);
		if ((double)num < 100000000.0)
		{
			text2 = stringField_0424 + Path.GetFileName(local_path);
			File.Copy(local_path, text2, overwrite: true);
		}
		bool result;
		try
		{
			using Stream stream = File.OpenRead(text2);
			num = checked((int)stream.Length);
			SYS_Bunny_Client.UploadFile(stream, text, (Action<ulong>)([SpecialName] (ulong uploaded) =>
			{
				CS_0024_003C_003E8__locals2._0024VB_0024Local_Update_ProressBar_Func(uploaded);
			}));
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = false;
			ProjectData.ClearProjectError();
			goto IL_00ef;
		}
		result = true;
		goto IL_00ef;
		IL_00ef:
		return result;
	}

	public static clsSYS_TYPE.ENUM_DownloadFile_Status Bunny_Download_File(string server_path, string local_path, Update_ProgresBar Update_ProressBar_Func)
	{
		_Closure_0024__9_002D0 CS_0024_003C_003E8__locals2 = new _Closure_0024__9_002D0();
		CS_0024_003C_003E8__locals2._0024VB_0024Local_Update_ProressBar_Func = Update_ProressBar_Func;
		clsSYS_TYPE.ENUM_DownloadFile_Status result;
		if (Bunny_Check_Object_Exits(server_path))
		{
			string text = clsSYS_VAR.SYS_BunnyCDN_RootPath + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10050) + server_path;
			try
			{
				SYS_Bunny_Client.GetAttributes(text);
				Stream stream = File.OpenWrite(local_path);
				SYS_Bunny_Client.DownloadFile(text, stream, (Action<ulong>)([SpecialName] (ulong uploaded) =>
				{
					CS_0024_003C_003E8__locals2._0024VB_0024Local_Update_ProressBar_Func(uploaded);
				}));
				stream.Close();
				result = clsSYS_TYPE.ENUM_DownloadFile_Status.Done;
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				result = clsSYS_TYPE.ENUM_DownloadFile_Status.False;
				ProjectData.ClearProjectError();
			}
		}
		else
		{
			result = clsSYS_TYPE.ENUM_DownloadFile_Status.FileNotExits;
		}
		return result;
	}

	internal static bool vPGCjT69dxu28864y6Lw()
	{
		return N732Bx69sqYFn5fiNmAv == null;
	}

	internal static clsFunc_Bunny YnlQ3i69xm7ms6qREbM4()
	{
		return N732Bx69sqYFn5fiNmAv;
	}
}
