using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;
using kcs_common;

namespace kcs_common_api;

public class KCS_API_Object
{
	public delegate void Message_ComeEventHandler(cSTR_API_RequestObject xrequest);

	public enum ENUM_API_Response_Code
	{
		Ok = 200,
		NotOk = 400
	}

	public enum ENUM_API_Request_Type
	{
		Send_Data = 1,
		Request = 11,
		Response = 12
	}

	public enum ENUM_API_Data_Type
	{
		bySingleString = 1,
		byFile
	}

	public enum ENUM_API_Data_Info
	{
		KCSInCAD_CallCommand = 102000,
		KCSInCAD_ByDrawingObject = 102001,
		KCSInCAD_ByRCBcLite = 102322,
		KCSInCAD_ModelByPFD = 102231,
		SFD_ModelFromCad = 102101,
		PFD_MatBangMongTuCad = 102301,
		PFD_ModelFromCad = 102302,
		KSM_To_TMT = 102401,
		KSM_To_WDL = 102402,
		TMT_To_KSM = 102403,
		WDL_To_KSM = 102404,
		RCB_GetbeamParameter = 103201,
		KSM_To_EQL = 102405,
		EQL_To_KSM = 102406
	}

	public class cSTR_API_Response
	{
		private static cSTR_API_Response xiGMUgwsq299Ey264ql2;

		public bool status
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						default:
							goto IL_0021;
						case 0:
							return;
						case 1:
							break;
						}
						goto IL_0035;
						IL_0021:
						if (num == 989)
						{
							break;
						}
						goto IL_0035;
						IL_0035:
						field = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public ENUM_API_Response_Code code
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						default:
							goto IL_0021;
						case 0:
							return;
						case 1:
							break;
						}
						goto IL_0035;
						IL_0021:
						if (num == 989)
						{
							break;
						}
						goto IL_0035;
						IL_0035:
						field = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public string msg
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						default:
							goto IL_0021;
						case 0:
							return;
						case 1:
							break;
						}
						goto IL_0035;
						IL_0021:
						if (num == 989)
						{
							break;
						}
						goto IL_0035;
						IL_0035:
						field = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
						{
							num2 = 3;
						}
					}
				}
			}
		}

		public string error_msg
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						default:
							goto IL_0021;
						case 0:
							return;
						case 1:
							break;
						}
						goto IL_0035;
						IL_0021:
						if (num == 989)
						{
							break;
						}
						goto IL_0035;
						IL_0035:
						field = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public cSTR_API_Response()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
			{
				num = 1;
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

		static cSTR_API_Response()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool XgvGvnwsflbJDlFLPIsM()
		{
			return xiGMUgwsq299Ey264ql2 == null;
		}

		internal static cSTR_API_Response rXksaJwssJaRgnkmrHBM()
		{
			return xiGMUgwsq299Ey264ql2;
		}
	}

	public class cSTR_API_RequestObject
	{
		private static cSTR_API_RequestObject t7TTeMwsaT3ydM4WdxGh;

		public string api_id
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				do
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						case 1:
							field = value;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
							{
								num2 = 3;
							}
							continue;
						case 0:
							return;
						}
						break;
					}
				}
				while (num == 989);
			}
		}

		public ENUM_API_Request_Type api_type
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				do
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						case 0:
							return;
						case 1:
							field = value;
							num2 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
							{
								num2 = 0;
							}
							continue;
						}
						break;
					}
				}
				while (num == 989);
			}
		}

		public ENUM_API_Data_Type data_type
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						default:
							goto IL_0021;
						case 1:
							break;
						case 0:
							return;
						}
						goto IL_0034;
						IL_0021:
						if (num == 989)
						{
							break;
						}
						goto IL_0034;
						IL_0034:
						field = value;
						num2 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public ENUM_API_Data_Info data_info
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				do
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						case 0:
							return;
						case 1:
							field = value;
							num2 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
							{
								num2 = 0;
							}
							continue;
						}
						break;
					}
				}
				while (num == 989);
			}
		}

		public string data_string
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						default:
							goto IL_0021;
						case 1:
							break;
						case 0:
							return;
						}
						goto IL_0034;
						IL_0021:
						if (num == 989)
						{
							break;
						}
						goto IL_0034;
						IL_0034:
						field = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
						{
							num2 = 1;
						}
					}
				}
			}
		}

		public int function_key
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				do
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						case 0:
							return;
						case 1:
							field = value;
							num2 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
							{
								num2 = 0;
							}
							continue;
						}
						break;
					}
				}
				while (num == 989);
			}
		}

		public bool option_isReplace
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				do
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						case 1:
							field = value;
							num2 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
							{
								num2 = 0;
							}
							continue;
						case 0:
							return;
						}
						break;
					}
				}
				while (num == 989);
			}
		}

		public clsSYS_TYPE.ENUM_KCS_App from_appid
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				do
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						case 0:
							return;
						case 1:
							field = value;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
							{
								num2 = 0;
							}
							continue;
						}
						break;
					}
				}
				while (num == 989);
			}
		}

		public cSTR_API_RequestObject()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 2;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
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

		static cSTR_API_RequestObject()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool Mt6XjhwseZM3ZnKZHi07()
		{
			return t7TTeMwsaT3ydM4WdxGh == null;
		}

		internal static cSTR_API_RequestObject Idf9dnwsMKjVwL57Geq8()
		{
			return t7TTeMwsaT3ydM4WdxGh;
		}
	}

	[CompilerGenerated]
	private sealed class VB_0024StateMachine___Lambda_0024__10_002D0 : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncTaskMethodBuilder<Task> _0024Builder;

		internal KCS_API_Object _0024VB_0024Me;

		internal TcpClient _0024VB_0024ResumableLocal_client_00240;

		internal NetworkStream _0024VB_0024ResumableLocal_stream_00241;

		internal StreamReader _0024VB_0024ResumableLocal_reader_00242;

		internal string _0024VB_0024ResumableLocal_input_00243;

		internal cSTR_API_RequestObject _0024VB_0024ResumableLocal_xrequest_00244;

		internal Message_ComeEventHandler _0024S5;

		internal TaskAwaiter<TcpClient> _0024A0;

		internal TaskAwaiter<string> _0024A1;

		private static VB_0024StateMachine___Lambda_0024__10_002D0 aY3EWiwsv9DjGjrtWLFB;

		public VB_0024StateMachine___Lambda_0024__10_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
			{
				num = 2;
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

		[CompilerGenerated]
		internal void MoveNext()
		{
			int num = 3;
			int num4 = default;
			Task result = default;
			int num21 = default;
			TaskAwaiter<TcpClient> awaiter2 = default;
			int num17 = default;
			int num14 = default;
			int num11 = default;
			bool flag2 = default;
			TaskAwaiter<string> awaiter = default;
			int num13 = default;
			int num16 = default;
			int num19 = default;
			bool flag = default;
			int num24 = default;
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
							if (num2 != 10)
							{
								if (num2 == 991)
								{
									goto end_IL_0014;
								}
								goto case 2;
							}
							return;
						case 3:
							num4 = _0024State;
							num = 2;
							break;
						case 0:
							_0024Builder.SetResult(result);
							num = 10;
							break;
						case 2:
							try
							{
								int num5;
								switch (num4)
								{
								default:
									num5 = 10;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
									{
										num5 = 15;
									}
									goto IL_00c5;
								case -3:
								case 1:
									num5 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
									{
										num5 = 13;
									}
									goto IL_00c5;
								case 0:
									goto IL_015b;
								case -2:
								case -1:
									goto IL_0ba9;
									IL_015b:
									num4 = (_0024State = -1);
									num5 = 6;
									goto IL_00c5;
									IL_00c5:
									while (true)
									{
										int num20;
										switch (num5)
										{
										case 4:
											return;
										default:
											if (num21 == 27)
											{
												break;
											}
											if (num21 == 1007)
											{
												goto IL_00c1;
											}
											goto IL_015b;
										case 7:
											break;
										case 12:
										case 18:
											goto IL_015b;
										case 13:
										case 17:
										{
											TcpClient result3 = awaiter2.GetResult();
											awaiter2 = default;
											_0024VB_0024ResumableLocal_client_00240 = result3;
											num20 = 8;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
											{
												num20 = 27;
											}
											goto IL_00bd;
										}
										case 16:
											_0024A0 = default;
											num5 = 17;
											continue;
										case 2:
											try
											{
												int num6;
												if (num4 != -3)
												{
													num6 = 6;
													goto IL_0201;
												}
												goto IL_0981;
												IL_0981:
												num6 = 0;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
												{
													num6 = 3;
												}
												goto IL_0201;
												IL_0201:
												while (true)
												{
													int num7;
													switch (num6)
													{
													default:
														if (num17 != 14 && num17 == 994)
														{
															goto IL_01fd;
														}
														break;
													case 0:
														try
														{
															int num8;
															if (num4 != -3)
															{
																num8 = 2;
																goto IL_0269;
															}
															goto IL_0841;
															IL_0841:
															num8 = 14;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
															{
																num8 = 0;
															}
															goto IL_0269;
															IL_0269:
															while (true)
															{
																switch (num8)
																{
																default:
																	if (num14 != 14 && num14 == 994)
																	{
																		goto IL_0265;
																	}
																	goto case 6;
																case 2:
																case 5:
																	if (num4 != 1)
																	{
																		num14 = 14;
																		goto IL_0265;
																	}
																	break;
																case 6:
																	_0024VB_0024ResumableLocal_reader_00242 = new StreamReader(_0024VB_0024ResumableLocal_stream_00241);
																	num8 = 4;
																	continue;
																case 0:
																	try
																	{
																		int num9;
																		if (num4 != -3)
																		{
																			num9 = 5;
																			goto IL_0341;
																		}
																		goto IL_0637;
																		IL_0637:
																		num4 = (_0024State = -1);
																		num9 = 9;
																		goto IL_0341;
																		IL_0341:
																		while (true)
																		{
																			int num10;
																			switch (num9)
																			{
																			case 8:
																				return;
																			case 9:
																				return;
																			default:
																				if (num11 != 33)
																				{
																					if (num11 == 1013)
																					{
																						goto IL_033d;
																					}
																					goto case 13;
																				}
																				goto end_IL_0341;
																			case 19:
																				if (flag2)
																				{
																					num9 = 24;
																					continue;
																				}
																				goto end_IL_0341;
																			case 17:
																				_0024A1 = default;
																				num9 = 6;
																				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
																				{
																					num9 = 17;
																				}
																				continue;
																			case 10:
																			case 11:
																			case 23:
																				awaiter = gQ85pJT36TF6HtDto0Qf.DwUTAOlWLtI(_0024VB_0024ResumableLocal_reader_00242, gQ85pJT36TF6HtDto0Qf.VwUT3OhEA2x).GetAwaiter();
																				num9 = 17;
																				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
																				{
																					num9 = 21;
																				}
																				continue;
																			case 12:
																				_0024S5(_0024VB_0024ResumableLocal_xrequest_00244);
																				num10 = 33;
																				goto IL_0339;
																			case 18:
																				_0024A1 = awaiter;
																				num10 = 22;
																				goto IL_0339;
																			case 13:
																				_0024S5 = _0024VB_0024Me.Message_ComeEvent;
																				num9 = 2;
																				continue;
																			case 16:
																				num4 = (_0024State = 1);
																				num9 = 29;
																				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
																				{
																					num9 = 18;
																				}
																				continue;
																			case 6:
																			case 7:
																			{
																				string result2 = awaiter.GetResult();
																				awaiter = default;
																				_0024VB_0024ResumableLocal_input_00243 = result2;
																				num9 = 3;
																				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
																				{
																					num9 = 30;
																				}
																				continue;
																			}
																			case 15:
																			case 20:
																				num4 = (_0024State = -1);
																				num9 = 16;
																				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
																				{
																					num9 = 0;
																				}
																				continue;
																			case 22:
																			{
																				ref AsyncTaskMethodBuilder<Task> reference = ref _0024Builder;
																				VB_0024StateMachine___Lambda_0024__10_002D0 stateMachine = this;
																				reference.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
																				num9 = 31;
																				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
																				{
																					num9 = 8;
																				}
																				continue;
																			}
																			case 24:
																				_0024VB_0024ResumableLocal_xrequest_00244 = clsFunc_JSON.JSON_Convert_StringToClass<cSTR_API_RequestObject>(_0024VB_0024ResumableLocal_input_00243);
																				num9 = 22;
																				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
																				{
																					num9 = 13;
																				}
																				continue;
																			case 4:
																				goto end_IL_0341;
																			case 2:
																				if (_0024S5 == null)
																				{
																					num9 = 5;
																					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
																					{
																						num9 = 4;
																					}
																					continue;
																				}
																				goto case 12;
																			case 14:
																			case 25:
																				break;
																			case 1:
																			case 5:
																				if (num4 == 1)
																				{
																					goto case 15;
																				}
																				num9 = 11;
																				continue;
																			case 21:
																				if (!awaiter.IsCompleted)
																				{
																					num9 = 0;
																					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
																					{
																						num9 = 16;
																					}
																					continue;
																				}
																				goto case 6;
																			case 3:
																				flag2 = !NuSrOaTI75W0kaGGQeND.DwUTAOlWLtI(_0024VB_0024ResumableLocal_input_00243, NuSrOaTI75W0kaGGQeND.zcgTIyQ66Ng);
																				num9 = 19;
																				continue;
																			case 0:
																				{
																					awaiter = _0024A1;
																					num9 = 17;
																					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
																					{
																						num9 = 14;
																					}
																					continue;
																				}
																				IL_0339:
																				num11 = num10;
																				goto IL_033d;
																				IL_033d:
																				num9 = num11;
																				continue;
																			}
																			goto IL_0637;
																			continue;
																			end_IL_0341:
																			break;
																		}
																	}
																	finally
																	{
																		int num12;
																		if (num4 >= 0)
																		{
																			num12 = 4;
																			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
																			{
																				num12 = 3;
																			}
																			goto IL_0767;
																		}
																		goto IL_07b7;
																		IL_0767:
																		while (true)
																		{
																			switch (num12)
																			{
																			default:
																				if (num13 == 992)
																				{
																					num12 = num13;
																					continue;
																				}
																				goto end_IL_0767;
																			case 4:
																				goto end_IL_0767;
																			case 0:
																				break;
																			case 2:
																				goto end_IL_0767;
																			case 3:
																				cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(_0024VB_0024ResumableLocal_reader_00242, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
																				num12 = 2;
																				continue;
																			case 1:
																				goto end_IL_0767;
																			}
																			goto IL_07b7;
																			continue;
																			end_IL_0767:
																			break;
																		}
																		goto end_IL_072e;
																		IL_07b7:
																		if (_0024VB_0024ResumableLocal_reader_00242 != null)
																		{
																			num12 = 4;
																			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
																			{
																				num12 = 3;
																			}
																			goto IL_0767;
																		}
																		end_IL_072e:;
																	}
																	goto end_IL_0269;
																case 3:
																case 4:
																	break;
																case 1:
																	goto end_IL_0269;
																	IL_0265:
																	num8 = num14;
																	continue;
																}
																goto IL_0841;
																continue;
																end_IL_0269:
																break;
															}
														}
														finally
														{
															if (num4 < 0)
															{
																int num15 = 2;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
																{
																	num15 = 5;
																}
																while (true)
																{
																	switch (num15)
																	{
																	default:
																		if (num16 == 991)
																		{
																			num15 = num16;
																			continue;
																		}
																		break;
																	case 2:
																		if (_0024VB_0024ResumableLocal_stream_00241 != null)
																		{
																			num15 = 0;
																			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
																			{
																				num15 = 0;
																			}
																			continue;
																		}
																		break;
																	case 3:
																		break;
																	case 0:
																		cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(_0024VB_0024ResumableLocal_stream_00241, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
																		num15 = 3;
																		continue;
																	case 1:
																		break;
																	}
																	break;
																}
															}
														}
														goto end_IL_0201;
													case 1:
													case 6:
														if (num4 == 1)
														{
															break;
														}
														num7 = 2;
														goto IL_01f9;
													case 4:
														break;
													case 2:
													case 5:
														_0024VB_0024ResumableLocal_stream_00241 = tdnv1OTR8QMs5XufYrNo.DwUTAOlWLtI(_0024VB_0024ResumableLocal_client_00240, tdnv1OTR8QMs5XufYrNo.NB7TRUSvKXQ);
														num7 = 7;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
														{
															num7 = 14;
														}
														goto IL_01f9;
													case 3:
														goto end_IL_0201;
														IL_01f9:
														num17 = num7;
														goto IL_01fd;
													}
													goto IL_0981;
													IL_01fd:
													num6 = num17;
													continue;
													end_IL_0201:
													break;
												}
											}
											finally
											{
												if (num4 < 0)
												{
													int num18 = 0;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
													{
														num18 = 4;
													}
													while (true)
													{
														switch (num18)
														{
														default:
															if (num19 == 990)
															{
																num18 = num19;
																continue;
															}
															break;
														case 2:
															break;
														case 0:
															mOOgfRTR6BTpKF83BbP9.DwUTAOlWLtI(_0024VB_0024ResumableLocal_client_00240, mOOgfRTR6BTpKF83BbP9.oIWTROkVbcU);
															num18 = 2;
															continue;
														case 1:
															break;
														}
														break;
													}
												}
											}
											goto IL_0ba9;
										case 15:
										{
											ref AsyncTaskMethodBuilder<Task> reference2 = ref _0024Builder;
											VB_0024StateMachine___Lambda_0024__10_002D0 stateMachine = this;
											reference2.AwaitUnsafeOnCompleted(ref awaiter2, ref stateMachine);
											num5 = 4;
											continue;
										}
										case 3:
											_0024A0 = awaiter2;
											num5 = 15;
											continue;
										case 11:
											awaiter2 = LpUZiPTRLvfhqXUMFJBV.DwUTAOlWLtI(_0024VB_0024Me._listener, LpUZiPTRLvfhqXUMFJBV.nQOTRXbN2cs).GetAwaiter();
											num5 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
											{
												num5 = 8;
											}
											continue;
										case 9:
											num4 = (_0024State = 0);
											num5 = 3;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
											{
												num5 = 17;
											}
											continue;
										case 6:
											awaiter2 = _0024A0;
											num20 = 16;
											goto IL_00bd;
										case 8:
											if (!awaiter2.IsCompleted)
											{
												num5 = 9;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
												{
													num5 = 11;
												}
												continue;
											}
											goto case 13;
										case 10:
										case 14:
										case 19:
											goto IL_0ba9;
										case 5:
											result = xNqRDdTRJBJuVlPCXGst.DwUTAOlWLtI(xNqRDdTRJBJuVlPCXGst.k63TRFB051N);
											num5 = 1;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
											{
												num5 = 3;
											}
											continue;
										case 0:
											if (!flag)
											{
												num5 = 5;
												continue;
											}
											goto case 11;
										case 1:
											goto end_IL_007b;
											IL_00c1:
											num5 = num21;
											continue;
											IL_00bd:
											num21 = num20;
											goto IL_00c1;
										}
										break;
									}
									goto case -3;
									IL_0ba9:
									flag = !vvXmCrTRQvGIqg9joXVS.DwUTAOlWLtI(_0024VB_0024Me._cts, vvXmCrTRQvGIqg9joXVS.F9GTRGT3P0C);
									num5 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
									{
										num5 = 18;
									}
									goto IL_00c5;
									end_IL_007b:
									break;
								}
							}
							catch (Exception ex)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception exception = ex;
								int num22 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
								{
									num22 = 5;
								}
								while (true)
								{
									int num23;
									switch (num22)
									{
									case 0:
										return;
									default:
										if (num24 != 10)
										{
											if (num24 == 990)
											{
												goto IL_0c81;
											}
											goto case 1;
										}
										OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
										num22 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
										{
											num22 = 0;
										}
										break;
									case 2:
										_0024Builder.SetException(exception);
										num23 = 10;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
										{
											num23 = 10;
										}
										goto IL_0c7d;
									case 1:
										{
											_0024State = -2;
											num23 = 2;
											goto IL_0c7d;
										}
										IL_0c7d:
										num24 = num23;
										goto IL_0c81;
										IL_0c81:
										num22 = num24;
										break;
									}
								}
							}
							goto case 1;
						case 1:
							num4 = (_0024State = -2);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
							{
								num3 = 1;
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

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerNonUserCode]
		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		static VB_0024StateMachine___Lambda_0024__10_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool HNqwytwsgkwYOMWmbYfr()
		{
			return aY3EWiwsv9DjGjrtWLFB == null;
		}

		internal static VB_0024StateMachine___Lambda_0024__10_002D0 CIYCHnwsdI1unH5in9gA()
		{
			return aY3EWiwsv9DjGjrtWLFB;
		}
	}

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Message_ComeEventHandler Message_ComeEvent;

	private int _app_id;

	private TcpListener _listener;

	private CancellationTokenSource _cts;

	private static KCS_API_Object cQ9oxcwsiEAbGVLYDuN1;

	public event Message_ComeEventHandler Message_Come
	{
		[CompilerGenerated]
		add
		{
			int num = 4;
			Message_ComeEventHandler message_ComeEventHandler2 = default;
			Message_ComeEventHandler message_ComeEventHandler = default;
			Message_ComeEventHandler value2 = default;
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
							if (num2 != 11)
							{
								if (num2 == 992)
								{
									goto end_IL_0014;
								}
								goto case 4;
							}
							if ((object)message_ComeEventHandler2 == message_ComeEventHandler)
							{
								num3 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
								{
									num3 = 1;
								}
								continue;
							}
							goto case 3;
						case 0:
							value2 = (Message_ComeEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(message_ComeEventHandler, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 2;
							continue;
						case 4:
							message_ComeEventHandler2 = Message_ComeEvent;
							num3 = 3;
							continue;
						case 3:
							message_ComeEventHandler = message_ComeEventHandler2;
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
							{
								num3 = 0;
							}
							continue;
						case 1:
							return;
						case 2:
							break;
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
				message_ComeEventHandler2 = Interlocked.CompareExchange(ref Message_ComeEvent, value2, message_ComeEventHandler);
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
				{
					num = 11;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 2;
			Message_ComeEventHandler message_ComeEventHandler = default;
			Message_ComeEventHandler value2 = default;
			Message_ComeEventHandler message_ComeEventHandler2 = default;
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
						case 1:
							goto end_IL_0010;
						case 3:
							message_ComeEventHandler = Interlocked.CompareExchange(ref Message_ComeEvent, value2, message_ComeEventHandler2);
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
							{
								num3 = 0;
							}
							continue;
						case 4:
							return;
						case 0:
							if ((object)message_ComeEventHandler == message_ComeEventHandler2)
							{
								num3 = 10;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
								{
									num3 = 4;
								}
								continue;
							}
							goto end_IL_0010;
						case 2:
							message_ComeEventHandler = Message_ComeEvent;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
							{
								num3 = 4;
							}
							continue;
						}
						switch (num2)
						{
						case 992:
							break;
						default:
							return;
						case 11:
							value2 = (Message_ComeEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(message_ComeEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 3;
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				message_ComeEventHandler2 = message_ComeEventHandler;
				num = 3;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
				{
					num = 11;
				}
			}
		}
	}

	public KCS_API_Object()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
		{
			num = 4;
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

	public KCS_API_Object(clsSYS_TYPE.ENUM_KCS_App app_id)
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 2;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
		{
			num = 1;
		}
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num2 == 989)
				{
					num = num2;
					continue;
				}
				break;
			case 0:
				return;
			case 1:
				break;
			}
			_app_id = (int)app_id;
			num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
			{
				num = 4;
			}
		}
	}

	public void Start()
	{
		int num = 2;
		int num5 = default;
		int num7 = default;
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
						if (num2 != 12)
						{
							if (num2 == 993)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
						{
							num3 = 5;
						}
						continue;
					case 3:
						return;
					case 2:
						_cts = new CancellationTokenSource();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
						{
							num3 = 3;
						}
						continue;
					case 4:
						e7X7eaTRf2GEofHpOw2M.DwUTAOlWLtI(SGl0AgTRt2oERNJCu0Bl.DwUTAOlWLtI(_listener, SGl0AgTRt2oERNJCu0Bl.At3TRq0EjO7), SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true, e7X7eaTRf2GEofHpOw2M.DOCTRsTipWw);
						num = 12;
						break;
					case 5:
						try
						{
							ElORtYTRaG2fJUYeDPKn.DwUTAOlWLtI(_listener, ElORtYTRaG2fJUYeDPKn.SsxTRejHKDi);
							int num4 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
							{
								num4 = 5;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num5 == 988)
									{
										num4 = num5;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num6 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
							{
								num6 = 6;
							}
							while (true)
							{
								switch (num6)
								{
								default:
									if (num7 == 989)
									{
										num6 = num7;
										continue;
									}
									break;
								case 1:
									break;
								case 0:
									goto end_IL_016c;
								}
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num6 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
								{
									num6 = 3;
								}
								continue;
								end_IL_016c:
								break;
							}
						}
						goto case 0;
					case 0:
						Task.Run([SpecialName] [AsyncStateMachine(typeof(VB_0024StateMachine___Lambda_0024__10_002D0))] [DebuggerStepThrough] () =>
						{
							int num8 = 4;
							VB_0024StateMachine___Lambda_0024__10_002D0 stateMachine = default;
							while (true)
							{
								int num9 = num8;
								do
								{
									int num10 = num9;
									while (true)
									{
										switch (num10)
										{
										default:
											if (num9 == 11)
											{
												stateMachine._0024Builder.Start(ref stateMachine);
												num10 = 2;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
												{
													num10 = 0;
												}
												continue;
											}
											goto end_IL_0014;
										case 1:
											break;
										case 0:
											return stateMachine._0024Builder.Task;
										case 2:
											stateMachine._0024State = -1;
											num10 = 1;
											continue;
										case 3:
											stateMachine._0024VB_0024Me = this;
											num10 = 2;
											continue;
										case 4:
											stateMachine = new VB_0024StateMachine___Lambda_0024__10_002D0();
											num10 = 3;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
											{
												num10 = 3;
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
								while (num9 == 992);
								stateMachine._0024Builder = AsyncTaskMethodBuilder<Task>.Create();
								num8 = 11;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
								{
									num8 = 3;
								}
							}
						});
						num3 = 3;
						continue;
					case 1:
						_listener = new TcpListener(IPAddress.Loopback, _app_id);
						num = 4;
						break;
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

	public void Stop()
	{
		int num = 4;
		bool flag2 = default;
		bool flag = default;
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
						if (num2 == 14)
						{
							goto case 7;
						}
						if (num2 == 995)
						{
							goto end_IL_0014;
						}
						goto case 4;
					case 3:
						if (!flag2)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
							{
								num3 = 7;
							}
							continue;
						}
						break;
					case 0:
						MsohfZTRg3yE3ucreYo1.DwUTAOlWLtI(_listener, MsohfZTRg3yE3ucreYo1.tE7TRdGE0ZP);
						num3 = 6;
						continue;
					case 5:
						if (!flag)
						{
							num3 = 2;
							continue;
						}
						goto case 0;
					case 7:
						flag = _listener != null;
						num3 = 5;
						continue;
					case 1:
						break;
					case 2:
						return;
					case 6:
						return;
					case 4:
						flag2 = _cts != null;
						num3 = 3;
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
			QG7iwdTRMf8gy0xn0BjB.DwUTAOlWLtI(_cts, QG7iwdTRMf8gy0xn0BjB.Vy1TRvTgAkh);
			num = 8;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
			{
				num = 14;
			}
		}
	}

	public cSTR_API_Response Send_Data(clsSYS_TYPE.ENUM_KCS_App _app_id, cSTR_API_RequestObject xdata)
	{
		int num = 3;
		cSTR_API_Response result = default;
		int num9 = default;
		int num6 = default;
		StreamWriter streamWriter = default;
		int num8 = default;
		int num11 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					goto IL_002d;
				case 3:
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
					{
						num2 = 5;
					}
					continue;
				case 4:
					result = new cSTR_API_Response
					{
						status = true,
						code = ENUM_API_Response_Code.Ok,
						msg = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6889C494 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0)
					};
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
					{
						num2 = 1;
					}
					continue;
				case 2:
					try
					{
						TcpClient tcpClient = new TcpClient(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6889C75E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), (int)_app_id);
						int num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
						{
							num3 = 5;
						}
						while (true)
						{
							switch (num3)
							{
							default:
								if (num9 == 989)
								{
									goto IL_013a;
								}
								break;
							case 1:
								try
								{
									NetworkStream stream = tdnv1OTR8QMs5XufYrNo.DwUTAOlWLtI(tcpClient, tdnv1OTR8QMs5XufYrNo.NB7TRUSvKXQ);
									int num4 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
									{
										num4 = 0;
									}
									while (true)
									{
										switch (num4)
										{
										default:
											if (num6 != 10)
											{
												if (num6 == 990)
												{
													goto IL_019a;
												}
												goto case 0;
											}
											goto end_IL_019e;
										case 0:
										{
											LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, clsFunc_JSON.JSON_Convert_Class_to_String(xdata), LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
											int num5 = 3;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
											{
												num5 = 10;
											}
											num6 = num5;
											goto IL_019a;
										}
										case 1:
										{
											StreamWriter streamWriter2 = new StreamWriter(stream);
											hABpbuTHYlcnUZ5ca8kt.DwUTAOlWLtI(streamWriter2, true, hABpbuTHYlcnUZ5ca8kt.IgPTHmYxJ0b);
											streamWriter = streamWriter2;
											num4 = 2;
											break;
										}
										case 2:
											{
												StreamReader streamReader = new StreamReader(stream);
												num4 = 4;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
												{
													num4 = 0;
												}
												break;
											}
											IL_019a:
											num4 = num6;
											break;
										}
										continue;
										end_IL_019e:
										break;
									}
								}
								finally
								{
									int num7;
									if (tcpClient == null)
									{
										num7 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
										{
											num7 = 4;
										}
										goto IL_0288;
									}
									goto IL_02ac;
									IL_02ac:
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(tcpClient, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num8 = 2;
									goto IL_0284;
									IL_0284:
									num7 = num8;
									goto IL_0288;
									IL_0288:
									switch (num7)
									{
									case 1:
										goto IL_02ac;
									case 0:
										goto end_IL_024f;
									case 2:
										goto end_IL_024f;
									}
									if (num8 == 990)
									{
										goto IL_0284;
									}
									end_IL_024f:;
								}
								break;
							case 0:
								break;
							}
							break;
							IL_013a:
							num3 = num9;
						}
					}
					catch (Exception ex)
					{
						Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
						Exception ex2 = ex;
						int num10 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
						{
							num10 = 1;
						}
						while (true)
						{
							switch (num10)
							{
							default:
								if (num11 == 990)
								{
									num10 = num11;
									continue;
								}
								break;
							case 1:
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num10 = 2;
								continue;
							case 0:
								break;
							case 2:
								goto end_IL_0014;
							}
							result = new cSTR_API_Response
							{
								status = false,
								code = ENUM_API_Response_Code.NotOk,
								msg = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F27FC5A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321),
								error_msg = lBOWnFTTac9OIJ0eBoAR.DwUTAOlWLtI(ex2, lBOWnFTTac9OIJ0eBoAR.jhsTTeGUl3h)
							};
							num10 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
							{
								num10 = 1;
							}
						}
					}
					goto case 4;
				case 0:
				case 1:
					break;
					end_IL_0014:
					break;
				}
				goto IL_0401;
				IL_002d:
				if (num == 992)
				{
					break;
				}
				goto IL_0401;
				IL_0401:
				return result;
			}
		}
	}

	public string Get_New_Filename(string timeStamp = "")
	{
		int num = 1;
		string result = default;
		DateTime dateTime = default;
		bool flag = default;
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
						if (num2 == 13)
						{
							goto case 4;
						}
						if (num2 == 994)
						{
							goto end_IL_0014;
						}
						goto case 5;
					case 4:
						result = RKdOZBToakspGZsiXJmG.DwUTAOlWLtI(clsFunc.Get_Config_Folder(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1541B3C9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566)), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9A0E29 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), timeStamp, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x871C15E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), RKdOZBToakspGZsiXJmG.cquToeT8itu);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
						{
							num3 = 4;
						}
						continue;
					case 3:
						dateTime = zLCgpjT3tIDAdvpJ2efo.DwUTAOlWLtI(zLCgpjT3tIDAdvpJ2efo.hD4T3qCRSUb);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						break;
					case 1:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(timeStamp, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
						{
							num3 = 9;
						}
						continue;
					case 5:
					case 6:
						return result;
					case 0:
						if (!flag)
						{
							num3 = 4;
							continue;
						}
						goto case 3;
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
			timeStamp = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref dateTime, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D4656E3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
			num = 13;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
			{
				num = 1;
			}
		}
	}

	public string Get_TimeStamp_byFilename(string filePath)
	{
		int num = 2;
		string text = default;
		bool flag = default;
		int num5 = default;
		string result = default;
		int num7 = default;
		string text2 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					if (num == 991)
					{
						goto end_IL_0014;
					}
					goto case 2;
				case 3:
					try
					{
						int num3;
						if (NlVToLTIauPAOHk13aSE.DwUTAOlWLtI(text, NlVToLTIauPAOHk13aSE.jHJTIe6krDU) <= 4)
						{
							num3 = 5;
							goto IL_006c;
						}
						goto IL_00ce;
						IL_0184:
						int num4;
						flag = (byte)num4 != 0;
						num3 = 4;
						goto IL_006c;
						IL_006c:
						while (true)
						{
							switch (num3)
							{
							default:
								if (num5 != 14)
								{
									if (num5 == 994)
									{
										goto IL_0068;
									}
									goto IL_0162;
								}
								goto end_IL_003d;
							case 4:
								if (flag)
								{
									num3 = 3;
									continue;
								}
								goto case 6;
							case 0:
								break;
							case 6:
								result = "";
								num3 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
								{
									num3 = 1;
								}
								continue;
							case 3:
								result = text;
								num5 = 14;
								goto IL_0068;
							case 2:
								goto IL_0162;
							case 5:
								goto IL_0183;
							case 1:
								goto end_IL_003d;
								IL_0068:
								num3 = num5;
								continue;
							}
							break;
						}
						goto IL_00ce;
						IL_00ce:
						if (XhgM08Twl7P2ljuAS8Dm.DwUTAOlWLtI(pe5gq3T9xxLUa0QOexX1.DwUTAOlWLtI(text, 4, pe5gq3T9xxLUa0QOexX1.tWET94ZohSc), XhgM08Twl7P2ljuAS8Dm.KiOTwWGhbxF))
						{
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 != 0)
							{
								num3 = 2;
							}
							goto IL_006c;
						}
						goto IL_0183;
						IL_0162:
						num4 = (XhgM08Twl7P2ljuAS8Dm.DwUTAOlWLtI(taVZn3TjgUwPtm2WiR8k.DwUTAOlWLtI(text, 2, taVZn3TjgUwPtm2WiR8k.k9TTjdep5mP), XhgM08Twl7P2ljuAS8Dm.KiOTwWGhbxF) ? 1 : 0);
						goto IL_0184;
						IL_0183:
						num4 = 0;
						goto IL_0184;
						end_IL_003d:;
					}
					catch (Exception ex)
					{
						Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
						Exception ex2 = ex;
						int num6 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
						{
							num6 = 2;
						}
						while (true)
						{
							switch (num6)
							{
							default:
								if (num7 == 990)
								{
									num6 = num7;
									continue;
								}
								break;
							case 1:
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num6 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
								{
									num6 = 0;
								}
								continue;
							case 2:
								result = "";
								num6 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
								{
									num6 = 4;
								}
								continue;
							case 0:
								break;
							}
							break;
						}
					}
					goto case 0;
				case 2:
					text2 = TcaGjFTyoMyInP3QmQsZ.DwUTAOlWLtI(filePath, TcaGjFTyoMyInP3QmQsZ.GyNTyIcfiDb);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
					{
						num2 = 8;
					}
					break;
				case 0:
					return result;
				case 1:
					text = taVZn3TjgUwPtm2WiR8k.DwUTAOlWLtI(text2, 19, taVZn3TjgUwPtm2WiR8k.k9TTjdep5mP);
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
					{
						num2 = 0;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public string Find_File_byTimeStamp(string timeStamp)
	{
		int num = 6;
		bool flag = default;
		string result = default;
		string text = default;
		while (true)
		{
			int num2 = num;
			do
			{
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					default:
						if (num2 != 13)
						{
							goto end_IL_0014;
						}
						goto case 0;
					case 4:
						if (flag)
						{
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
							{
								num3 = 1;
							}
							continue;
						}
						break;
					case 1:
						result = text;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
						{
							num3 = 13;
						}
						continue;
					case 0:
					case 2:
						return result;
					case 5:
						flag = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(text, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 4;
						continue;
					case 3:
						break;
					case 6:
						text = Get_New_Filename(timeStamp);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
						{
							num3 = 10;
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
			while (num2 == 994);
			result = "";
			num = 13;
		}
	}

	static KCS_API_Object()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool qpcMuFwsrHy1oqQMBgFQ()
	{
		return cQ9oxcwsiEAbGVLYDuN1 == null;
	}

	internal static KCS_API_Object Y7m2nWwskBGp84NWIxZT()
	{
		return cQ9oxcwsiEAbGVLYDuN1;
	}
}
