using CYJNnyMJ6nK08TNYbtw;
using XtD6dfmsuBYbHBNpSb4;
using b3vSW1gwF4lElEDwdse;
using kcs_common;

namespace kcs_common_openai;

public class clsFunc
{
	internal static clsFunc AeSv7vwaAYDWIjMPnXIc;

	public clsFunc()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 4;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
		{
			num = 0;
		}
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			case 0:
				return;
			}
			if (num2 == 988)
			{
				num = num2;
				continue;
			}
			return;
		}
	}

	public static string OpenAI_Create_VectorStore(string local_path)
	{
		int num = 4;
		bool status = default;
		clsSYS_TYPE.STR_OpenAI_Result sTR_OpenAI_Result = default;
		string result = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					default:
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						status = sTR_OpenAI_Result.status;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
						{
							num3 = 13;
						}
						continue;
					case 4:
						sTR_OpenAI_Result = ORKyYEmf3COIp6r1OHA.R4ema7gtgY(local_path);
						num = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
						{
							num = 7;
						}
						break;
					case 1:
					case 5:
					case 6:
						return result;
					case 2:
						result = sTR_OpenAI_Result.msg;
						num = 5;
						break;
					case 3:
						if (status)
						{
							num3 = 2;
							continue;
						}
						goto case 0;
					case 0:
						result = "";
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num3 = 9;
						}
						continue;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
		}
	}

	public static string OpenAI_UploadFile(string local_path, string file_purpose = "assistants")
	{
		int num = 6;
		bool status = default;
		clsSYS_TYPE.STR_OpenAI_Result sTR_OpenAI_Result = default;
		string result = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					default:
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 5;
						}
						goto case 0;
					case 1:
						if (status)
						{
							num3 = 2;
							continue;
						}
						break;
					case 2:
						goto end_IL_0010;
					case 6:
						sTR_OpenAI_Result = ORKyYEmf3COIp6r1OHA.QVimeBn06P(local_path, file_purpose);
						num3 = 5;
						continue;
					case 5:
						status = sTR_OpenAI_Result.status;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
						{
							num3 = 5;
						}
						continue;
					case 0:
					case 4:
						return result;
					case 3:
						break;
					}
					result = "";
					num3 = 9;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
					{
						num3 = 0;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			result = sTR_OpenAI_Result.msg;
			num = 13;
		}
	}

	public static clsSYS_TYPE.STR_OpenAI_Result OpenAI_GetResponse_SimpleMode(string system_rule, string user_query, string image_url = "", string vectorstore_id = "", int limit_ouput_tokens = 0)
	{
		int num = 2;
		clsSYS_TYPE.STR_OpenAI_Result result = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					goto IL_0025;
				case 2:
					result = ORKyYEmf3COIp6r1OHA.FSHmMlAYAt(system_rule, user_query, image_url, vectorstore_id, limit_ouput_tokens);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
					{
						num2 = 7;
					}
					continue;
				case 0:
				case 1:
					break;
				}
				goto IL_0089;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0089;
				IL_0089:
				return result;
			}
		}
	}

	public static clsSYS_TYPE.STR_OpenAI_Result OpenAI_GetResponse_SimpleMode_wFile(string system_rule, string user_query, string file_id, int limit_ouput_tokens = 0)
	{
		int num = 2;
		clsSYS_TYPE.STR_OpenAI_Result result = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					goto IL_0025;
				case 2:
					result = ORKyYEmf3COIp6r1OHA.pHYmvjLJwf(system_rule, user_query, file_id, limit_ouput_tokens);
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
					{
						num2 = 1;
					}
					continue;
				case 0:
				case 1:
					break;
				}
				goto IL_0063;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0063;
				IL_0063:
				return result;
			}
		}
	}

	public static object OpenAI_GetResponse_Org(string link, object query_object)
	{
		int num = 1;
		object result = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					if (num == 990)
					{
						break;
					}
					goto case 1;
				case 1:
					result = clsFunc_Net.Http_OpenAI_SendRequest_org(link, ORKyYEmf3COIp6r1OHA.SYS_OpenAI_ApiKey, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(query_object, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx));
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
				case 2:
					return result;
				}
				break;
			}
		}
	}

	public static string OpenAI_GetRequest(string link)
	{
		int num = 2;
		string result = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					goto IL_0025;
				case 2:
					result = clsFunc_Net.Http_OpenAI_Get_Request(link, ORKyYEmf3COIp6r1OHA.SYS_OpenAI_ApiKey);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
					{
						num2 = 1;
					}
					continue;
				case 0:
				case 1:
					break;
				}
				goto IL_0089;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0089;
				IL_0089:
				return result;
			}
		}
	}

	static clsFunc()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool yKEjNKwaTsKk6cx8jrN6()
	{
		return AeSv7vwaAYDWIjMPnXIc == null;
	}

	internal static clsFunc arViijwawosuVGVWXZdI()
	{
		return AeSv7vwaAYDWIjMPnXIc;
	}
}
