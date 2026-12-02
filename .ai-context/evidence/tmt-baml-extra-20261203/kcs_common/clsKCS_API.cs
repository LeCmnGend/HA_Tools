using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common;

public class clsKCS_API
{
	public struct STR_KCS_API_Result
	{
		public bool status_connection;

		public bool status_api;

		public ArrayList value_array;

		internal static object W5O12pTliUGcW2jgyspc;

		public string Get_Result_1stValue()
		{
			int num = 1;
			string result = default;
			bool flag = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3 = num2;
					while (true)
					{
						int num4;
						switch (num3)
						{
						default:
							if (num2 != 14)
							{
								if (num2 == 995)
								{
									goto end_IL_0014;
								}
								goto case 0;
							}
							result = "";
							num3 = 7;
							continue;
						case 1:
							if (value_array == null)
							{
								num3 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
								{
									num3 = 0;
								}
								continue;
							}
							goto case 2;
						case 4:
							result = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(value_array, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
							num3 = 6;
							continue;
						case 5:
						case 6:
						case 7:
							return result;
						case 3:
							if (flag)
							{
								break;
							}
							goto case 4;
						case 2:
							num4 = ((P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(value_array, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) == 0) ? 1 : 0);
							goto IL_0170;
						case 0:
							{
								num4 = 1;
								goto IL_0170;
							}
							IL_0170:
							flag = (byte)num4 != 0;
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
				num = 14;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
				{
					num = 13;
				}
			}
		}

		public string Get_Result_2stValue()
		{
			int num = 2;
			string result = default;
			bool flag = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3 = num2;
					while (true)
					{
						int num4;
						switch (num3)
						{
						default:
							if (num2 != 14 && num2 == 995)
							{
								goto end_IL_0014;
							}
							goto case 0;
						case 3:
							break;
						case 0:
						case 4:
							return result;
						case 5:
							if (!flag)
							{
								num3 = 7;
								continue;
							}
							break;
						case 6:
						case 7:
							result = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(value_array, 1, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
							{
								num3 = 2;
							}
							continue;
						case 1:
							num4 = ((P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(value_array, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) < 2) ? 1 : 0);
							goto IL_015b;
						case 2:
							{
								if (value_array != null)
								{
									num3 = 1;
									continue;
								}
								num4 = 1;
								goto IL_015b;
							}
							IL_015b:
							flag = (byte)num4 != 0;
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
							{
								num3 = 5;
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
				result = "";
				num = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
				{
					num = 14;
				}
			}
		}

		static STR_KCS_API_Result()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool kc8LE0Tlrot40wJj0Qfq()
		{
			return W5O12pTliUGcW2jgyspc == null;
		}

		internal static object dLEfUZTlknPNpNyFoVYY()
		{
			return W5O12pTliUGcW2jgyspc;
		}
	}

	public struct STR_KCS_API_Request
	{
		public ENUM_API_RequestType type;

		public string query;
	}

	public struct STR_KCS_API_Request_for_SoftREG
	{
		public string soft_name;

		public int soft_group;

		public bool isBuzz;
	}

	public enum ENUM_API_PIPE
	{
		KCS_Inside = 101,
		vWall = 212
	}

	public enum ENUM_API_RequestType
	{
		REG_SoftCounter = 1001,
		REG_CheckLisence = 1101,
		Inside_OpenAI = 2001,
		File_Send = 3001
	}

	public class clsKCS_API_Object
	{
		public delegate void request_receivedEventHandler(STR_KCS_API_Request xrequest);

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private request_receivedEventHandler request_receivedEvent;

		private FileSystemWatcher watcher;

		private static string api_path;

		private static string file_data_in;

		private static string file_signal_out;

		private static string file_data_out;

		private bool isServer;

		private static string file_pre_data_in;

		private static string file_pre_data_out;

		private static string file_pre_signal_out;

		private bool signal_havefile_out;

		private string last_file;

		internal static clsKCS_API_Object QSyExNTlEAJ1yNnDctAC;

		public event request_receivedEventHandler request_received
		{
			[CompilerGenerated]
			add
			{
				int num = 4;
				request_receivedEventHandler request_receivedEventHandler3 = default;
				request_receivedEventHandler request_receivedEventHandler2 = default;
				request_receivedEventHandler value2 = default;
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
								if (num2 == 11)
								{
									goto IL_004e;
								}
								if (num2 == 992)
								{
									goto end_IL_0014;
								}
								goto case 2;
							case 3:
								return;
							case 4:
								break;
							case 2:
								if ((object)request_receivedEventHandler3 == request_receivedEventHandler2)
								{
									num3 = 3;
									continue;
								}
								goto IL_004e;
							case 0:
								request_receivedEventHandler3 = Interlocked.CompareExchange(ref request_receivedEvent, value2, request_receivedEventHandler2);
								num3 = 2;
								continue;
							case 1:
								{
									value2 = (request_receivedEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(request_receivedEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
									num3 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
									{
										num3 = 0;
									}
									continue;
								}
								IL_004e:
								request_receivedEventHandler2 = request_receivedEventHandler3;
								num3 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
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
					request_receivedEventHandler3 = request_receivedEvent;
					num = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
					{
						num = 11;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 2;
				request_receivedEventHandler request_receivedEventHandler2 = default;
				request_receivedEventHandler request_receivedEventHandler3 = default;
				request_receivedEventHandler value2 = default;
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
									goto case 1;
								}
								return;
							case 2:
								request_receivedEventHandler2 = request_receivedEvent;
								num3 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
								{
									num3 = 1;
								}
								continue;
							case 1:
								request_receivedEventHandler3 = request_receivedEventHandler2;
								num3 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
								{
									num3 = 9;
								}
								continue;
							case 3:
								request_receivedEventHandler2 = Interlocked.CompareExchange(ref request_receivedEvent, value2, request_receivedEventHandler3);
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
								{
									num3 = 0;
								}
								continue;
							case 4:
								value2 = (request_receivedEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(request_receivedEventHandler3, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
								num3 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
								{
									num3 = 4;
								}
								continue;
							case 0:
								if ((object)request_receivedEventHandler2 == request_receivedEventHandler3)
								{
									break;
								}
								goto case 1;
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
					num = 11;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
					{
						num = 9;
					}
				}
			}
		}

		static clsKCS_API_Object()
		{
			int num = 3;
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
								goto case 1;
							}
							Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
							{
								num3 = 5;
							}
							continue;
						case 2:
							break;
						case 5:
							file_pre_data_in = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE926D4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060);
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
							{
								num3 = 4;
							}
							continue;
						case 1:
							file_pre_signal_out = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F71F44 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
							{
								num3 = 0;
							}
							continue;
						case 0:
							return;
						case 3:
							DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
							num3 = 2;
							continue;
						case 4:
							file_pre_data_out = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x15400E83 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566);
							num3 = 1;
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
				DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
				num = 12;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
				{
					num = 10;
				}
			}
		}

		public clsKCS_API_Object(ENUM_API_PIPE pileID, bool _isServer = false)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 16;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
			{
				num = 0;
			}
			int num3 = default;
			bool flag = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				default:
					if (num3 != 19)
					{
						if (num3 == 999)
						{
							goto IL_004f;
						}
						goto case 4;
					}
					dkDYlGT3ljOe6jf8iXt6.DwUTAOlWLtI(watcher, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F37FBF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), dkDYlGT3ljOe6jf8iXt6.Dk6T3W6ysaD);
					num = 7;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
					{
						num = 6;
					}
					break;
				case 6:
					yvxaa8T3P1mmFHYegOxm.DwUTAOlWLtI(watcher, true, yvxaa8T3P1mmFHYegOxm.a5tT3SKF7dD);
					num2 = 8;
					goto IL_004b;
				case 3:
					tpTVrHT3QPnccsrTGdne.DwUTAOlWLtI(watcher, api_path, tpTVrHT3QPnccsrTGdne.FoyT3GSpx2b);
					num = 5;
					break;
				case 5:
					X7UqkiT3JlixTfhKGrGZ.DwUTAOlWLtI(watcher, NotifyFilters.FileName, X7UqkiT3JlixTfhKGrGZ.fG5T3FMrJT7);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
					{
						num2 = 19;
					}
					goto IL_004b;
				case 9:
					flag = !FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(api_path, FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep);
					num = 10;
					break;
				case 1:
					c0deAGT51CIG1Ss2mObL.DwUTAOlWLtI(api_path, c0deAGT51CIG1Ss2mObL.wGJT5Z7CSBv);
					num = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
					{
						num = 4;
					}
					break;
				case 8:
					pJJ3VMT3ztbPZsCq45Jy.DwUTAOlWLtI(watcher, OYI4Ctp9hU, pJJ3VMT3ztbPZsCq45Jy.S8hTuAe1U1l);
					num = 2;
					break;
				case 4:
				case 7:
					isServer = _isServer;
					num = 11;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
					{
						num = 12;
					}
					break;
				case 11:
					watcher = new FileSystemWatcher();
					num = 12;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
					{
						num = 3;
					}
					break;
				case 2:
					return;
				case 0:
					api_path = Ls61kRtGLd(pileID);
					num = 9;
					break;
				case 10:
					{
						if (!flag)
						{
							num = 17;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
							{
								num = 7;
							}
							break;
						}
						goto case 1;
					}
					IL_004b:
					num3 = num2;
					goto IL_004f;
					IL_004f:
					num = num3;
					break;
				}
			}
		}

		private void OYI4Ctp9hU(object P_0, FileSystemEventArgs P_1)
		{
			int num = 24;
			bool flag5 = default;
			bool flag4 = default;
			request_receivedEventHandler request_receivedEventHandler2 = default;
			STR_KCS_API_Request xrequest = default;
			bool flag7 = default;
			bool flag3 = default;
			bool flag6 = default;
			string jsonString = default;
			int num5 = default;
			int num7 = default;
			string[] source = default;
			bool flag2 = default;
			bool flag = default;
			string text = default;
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
							if (num2 != 44)
							{
								if (num2 == 1025)
								{
									goto end_IL_0014;
								}
								goto case 27;
							}
							goto case 19;
						case 21:
							flag5 = !hm5Lf8T91J0nf8l4PiTu.DwUTAOlWLtI(d16aW7TuooqpCyq8KUeu.DwUTAOlWLtI(P_1, d16aW7TuooqpCyq8KUeu.fyaTuIAucD7), file_pre_data_in, hm5Lf8T91J0nf8l4PiTu.W2jT9ZTw5Ba);
							num3 = 38;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
							{
								num3 = 3;
							}
							continue;
						case 34:
							if (flag4)
							{
								num3 = 14;
								continue;
							}
							goto case 31;
						case 7:
							flag4 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(d16aW7TuooqpCyq8KUeu.DwUTAOlWLtI(P_1, d16aW7TuooqpCyq8KUeu.fyaTuIAucD7), last_file, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
							num3 = 34;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
							{
								num3 = 42;
							}
							continue;
						case 25:
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
							{
								num3 = 12;
							}
							continue;
						case 9:
							request_receivedEventHandler2(xrequest);
							num3 = 25;
							continue;
						case 23:
							flag7 = yrobUUTuT5NhqHSGFXMd.DwUTAOlWLtI(P_1, yrobUUTuT5NhqHSGFXMd.MPTTuwg2ta7) != WatcherChangeTypes.Created;
							num3 = 32;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 != 0)
							{
								num3 = 24;
							}
							continue;
						case 8:
							return;
						case 17:
							file_data_out = GSA13Q4K5A(d16aW7TuooqpCyq8KUeu.DwUTAOlWLtI(P_1, d16aW7TuooqpCyq8KUeu.fyaTuIAucD7), file_pre_data_out);
							num3 = 20;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
							{
								num3 = 27;
							}
							continue;
						case 1:
							if (!flag3)
							{
								num = 44;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
								{
									num = 33;
								}
								break;
							}
							return;
						case 5:
							return;
						case 14:
							return;
						case 16:
							return;
						case 18:
							return;
						case 28:
							return;
						case 33:
							return;
						case 37:
							return;
						case 19:
							last_file = d16aW7TuooqpCyq8KUeu.DwUTAOlWLtI(P_1, d16aW7TuooqpCyq8KUeu.fyaTuIAucD7);
							num3 = 15;
							continue;
						case 32:
							if (flag7)
							{
								num3 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
								{
									num3 = 37;
								}
								continue;
							}
							goto case 30;
						case 22:
							if (flag6)
							{
								num3 = 28;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
								{
									num3 = 31;
								}
								continue;
							}
							goto case 35;
						case 36:
							flag3 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(d16aW7TuooqpCyq8KUeu.DwUTAOlWLtI(P_1, d16aW7TuooqpCyq8KUeu.fyaTuIAucD7), last_file, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
							{
								num3 = 7;
							}
							continue;
						case 26:
							signal_havefile_out = true;
							num3 = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
							{
								num3 = 18;
							}
							continue;
						case 11:
							xrequest = clsFunc_JSON.JSON_StringToClass<STR_KCS_API_Request>(jsonString);
							num3 = 10;
							continue;
						case 12:
							try
							{
								Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(d16aW7TuooqpCyq8KUeu.DwUTAOlWLtI(P_1, d16aW7TuooqpCyq8KUeu.fyaTuIAucD7), Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
								int num4 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
								{
									num4 = 0;
								}
								while (true)
								{
									switch (num4)
									{
									case 0:
										return;
									}
									if (num5 != 988)
									{
										return;
									}
									num4 = num5;
								}
							}
							catch (Exception ex)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception ex2 = ex;
								int num6 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
								{
									num6 = 7;
								}
								while (true)
								{
									switch (num6)
									{
									case 0:
										return;
									default:
										if (num7 != 989)
										{
											return;
										}
										num6 = num7;
										break;
									case 1:
										OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
										num6 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
										{
											num6 = 4;
										}
										break;
									}
								}
							}
						case 31:
							last_file = d16aW7TuooqpCyq8KUeu.DwUTAOlWLtI(P_1, d16aW7TuooqpCyq8KUeu.fyaTuIAucD7);
							num3 = 21;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
							{
								num3 = 38;
							}
							continue;
						case 24:
						{
							string text2 = epCZVhT583GSh5Y4u1rs.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F7FC85 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), yrobUUTuT5NhqHSGFXMd.DwUTAOlWLtI(P_1, yrobUUTuT5NhqHSGFXMd.MPTTuwg2ta7), d16aW7TuooqpCyq8KUeu.DwUTAOlWLtI(P_1, d16aW7TuooqpCyq8KUeu.fyaTuIAucD7), epCZVhT583GSh5Y4u1rs.nsDT5Uln4Ii);
							num = 23;
							break;
						}
						case 6:
							flag6 = source.Count() == 1;
							num3 = 22;
							continue;
						case 35:
							file_signal_out = GSA13Q4K5A(d16aW7TuooqpCyq8KUeu.DwUTAOlWLtI(P_1, d16aW7TuooqpCyq8KUeu.fyaTuIAucD7), file_pre_signal_out);
							num = 17;
							break;
						case 15:
							flag2 = !hm5Lf8T91J0nf8l4PiTu.DwUTAOlWLtI(d16aW7TuooqpCyq8KUeu.DwUTAOlWLtI(P_1, d16aW7TuooqpCyq8KUeu.fyaTuIAucD7), file_data_out, hm5Lf8T91J0nf8l4PiTu.W2jT9ZTw5Ba);
							num3 = 32;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
							{
								num3 = 2;
							}
							continue;
						case 10:
							request_receivedEventHandler2 = request_receivedEvent;
							num3 = 29;
							continue;
						case 4:
							if (flag)
							{
								num3 = 7;
								continue;
							}
							goto case 36;
						case 3:
							if (flag5)
							{
								num3 = 33;
								continue;
							}
							goto case 13;
						case 29:
							if (request_receivedEventHandler2 != null)
							{
								num3 = 9;
								continue;
							}
							goto case 25;
						case 0:
							jsonString = Helper_File.Load_File_Ex_to_String(d16aW7TuooqpCyq8KUeu.DwUTAOlWLtI(P_1, d16aW7TuooqpCyq8KUeu.fyaTuIAucD7));
							num3 = 11;
							continue;
						case 13:
							text = TcaGjFTyoMyInP3QmQsZ.DwUTAOlWLtI(d16aW7TuooqpCyq8KUeu.DwUTAOlWLtI(P_1, d16aW7TuooqpCyq8KUeu.fyaTuIAucD7), TcaGjFTyoMyInP3QmQsZ.GyNTyIcfiDb);
							num3 = 20;
							continue;
						case 30:
							flag = isServer;
							num3 = 37;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
							{
								num3 = 4;
							}
							continue;
						case 2:
							if (flag2)
							{
								num3 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
								{
									num3 = 42;
								}
								continue;
							}
							goto case 26;
						case 20:
							source = h0RvJPTTJLnFXKx9UAfK.DwUTAOlWLtI(text, new char[1] { '_' }, h0RvJPTTJLnFXKx9UAfK.DvQTTFQetyu);
							num3 = 24;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
							{
								num3 = 6;
							}
							continue;
						case 27:
							Helper_File.Save_File_Ex(file_signal_out, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5C4D4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870));
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
							{
								num3 = 36;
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

		public STR_KCS_API_Result Call_API(STR_KCS_API_Request xrequest)
		{
			int num = 25;
			string xText = default;
			bool flag2 = default;
			int num4 = default;
			string text = default;
			STR_KCS_API_Result sTR_KCS_API_Result2 = default;
			STR_KCS_API_Result sTR_KCS_API_Result = default;
			int num10 = default;
			int num12 = default;
			STR_KCS_API_Result result = default;
			bool flag3 = default;
			ArrayList arrayList = default;
			int num6 = default;
			int num8 = default;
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
							if (num2 != 39)
							{
								if (num2 == 1020)
								{
									goto end_IL_0014;
								}
								goto case 25;
							}
							xText = clsFunc_JSON.JSON_ClassToString(xrequest);
							num3 = 6;
							continue;
						case 32:
							num3 = 18;
							continue;
						case 10:
						case 26:
							flag2 = (num4 < 1000) & !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(text, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
							num3 = 27;
							continue;
						case 27:
							if (!flag2)
							{
								num3 = 22;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
								{
									num3 = 8;
								}
								continue;
							}
							goto case 0;
						case 20:
							sTR_KCS_API_Result2 = default;
							num = 11;
							break;
						case 15:
							sTR_KCS_API_Result = default;
							num3 = 21;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
							{
								num3 = 34;
							}
							continue;
						case 29:
							sTR_KCS_API_Result2.status_api = true;
							num3 = 17;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
							{
								num3 = 25;
							}
							continue;
						case 18:
							try
							{
								Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(text, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
								int num9 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
								{
									num9 = 0;
								}
								while (true)
								{
									switch (num9)
									{
									default:
										if (num10 == 988)
										{
											num9 = num10;
											continue;
										}
										break;
									case 0:
										break;
									}
									break;
								}
							}
							catch (Exception ex3)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex3, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception ex4 = ex3;
								int num11 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
								{
									num11 = 0;
								}
								while (true)
								{
									switch (num11)
									{
									default:
										if (num12 == 989)
										{
											num11 = num12;
											continue;
										}
										break;
									case 0:
										break;
									case 1:
										goto end_IL_0223;
									}
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num11 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
									{
										num11 = 2;
									}
									continue;
									end_IL_0223:
									break;
								}
							}
							goto case 8;
						case 9:
							result = sTR_KCS_API_Result2;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
							{
								num3 = 21;
							}
							continue;
						case 8:
						case 14:
						case 28:
							flag3 = !signal_havefile_out;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
							{
								num3 = 21;
							}
							continue;
						case 1:
							if (flag3)
							{
								num3 = 33;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
								{
									num3 = 14;
								}
								continue;
							}
							goto case 13;
						case 11:
							sTR_KCS_API_Result2.status_connection = true;
							num3 = 29;
							continue;
						case 17:
							sTR_KCS_API_Result2.value_array = new ArrayList();
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
							{
								num3 = 31;
							}
							continue;
						case 23:
							num3 = 5;
							continue;
						case 31:
							AwvuNYT5uaMhgdiJpf47.DwUTAOlWLtI(sTR_KCS_API_Result2.value_array, arrayList, AwvuNYT5uaMhgdiJpf47.rN1T5CoQn14);
							num3 = 23;
							continue;
						case 21:
							sTR_KCS_API_Result.status_connection = false;
							num = 12;
							break;
						case 2:
						case 3:
						case 4:
							return result;
						case 7:
							num4 = 0;
							num = 10;
							break;
						case 19:
							text = GSA13Q4K5A(file_data_in, file_pre_signal_out);
							num3 = 7;
							continue;
						case 12:
							result = sTR_KCS_API_Result;
							num3 = 4;
							continue;
						case 25:
							file_data_in = sjskgdToLoyr8K2SOfWb.DwUTAOlWLtI(new string[5]
							{
								api_path,
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB78FE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27),
								molKCS_Ext_Datetime.KCS_TimeToFilename(zLCgpjT3tIDAdvpJ2efo.DwUTAOlWLtI(zLCgpjT3tIDAdvpJ2efo.hD4T3qCRSUb)),
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE95CF4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060),
								file_pre_data_in
							}, sjskgdToLoyr8K2SOfWb.c6ZToXQW6T8);
							num3 = 38;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
							{
								num3 = 24;
							}
							continue;
						case 16:
							num4 = checked(num4 + 100);
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
							{
								num3 = 26;
							}
							continue;
						case 6:
							Helper_File.Save_File_Ex(file_data_in, xText);
							num3 = 19;
							continue;
						case 24:
							file_data_out = GSA13Q4K5A(file_data_in, file_pre_data_out);
							num = 20;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
							{
								num = 39;
							}
							break;
						case 5:
							try
							{
								Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(file_data_out, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
								int num5 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
								{
									num5 = 0;
								}
								while (true)
								{
									switch (num5)
									{
									default:
										if (num6 == 988)
										{
											num5 = num6;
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
								int num7 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
								{
									num7 = 4;
								}
								while (true)
								{
									switch (num7)
									{
									default:
										if (num8 == 989)
										{
											num7 = num8;
											continue;
										}
										break;
									case 0:
										break;
									case 1:
										goto end_IL_059f;
									}
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num7 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
									{
										num7 = 1;
									}
									continue;
									end_IL_059f:
									break;
								}
							}
							goto case 9;
						case 30:
							if (flag)
							{
								num3 = 15;
								continue;
							}
							goto case 32;
						case 0:
							Rq1E1aTuhq6IK0rOEcAO.DwUTAOlWLtI(100, Rq1E1aTuhq6IK0rOEcAO.S7mTu93B8bv);
							num = 16;
							break;
						case 22:
							flag = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(text, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
							num = 30;
							break;
						case 13:
							arrayList = Helper_File.Load_File_Ex(file_data_out);
							num3 = 20;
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

		public void Set_Result(ArrayList xArray)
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
						Helper_File.Save_File_Ex(file_data_out, xArray);
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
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

		public void Set_Result(string xText)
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
						Helper_File.Save_File_Ex(file_data_out, xText);
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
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

		internal static bool hVbuXeTlDmwXh71mEQkB()
		{
			return QSyExNTlEAJ1yNnDctAC == null;
		}

		internal static clsKCS_API_Object WWhfoUTlRXWmVsvnT3Se()
		{
			return QSyExNTlEAJ1yNnDctAC;
		}
	}

	private static clsKCS_API wyAwGcTQTAGcdwn51qAQ;

	public clsKCS_API()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 6;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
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

	private static string Ls61kRtGLd(ENUM_API_PIPE P_0)
	{
		int num = 11;
		string text = default;
		ENUM_API_PIPE eNUM_API_PIPE = default;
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
						if (num2 != 19)
						{
							if (num2 == 1000)
							{
								goto end_IL_0014;
							}
							goto case 9;
						}
						goto case 4;
					case 1:
						text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D09DB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 6;
						continue;
					case 4:
					case 6:
					case 8:
						text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0ADBFD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
						{
							num3 = 10;
						}
						continue;
					case 10:
						eNUM_API_PIPE = P_0;
						num3 = 12;
						continue;
					case 12:
						if (eNUM_API_PIPE != ENUM_API_PIPE.KCS_Inside)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
							{
								num3 = 2;
							}
							continue;
						}
						goto case 9;
					case 3:
						result = text;
						num = 2;
						break;
					case 0:
					case 7:
						if (eNUM_API_PIPE != ENUM_API_PIPE.vWall)
						{
							num3 = 4;
							continue;
						}
						goto case 1;
					case 9:
						text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536E84FD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
						{
							num = 19;
						}
						break;
					case 11:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x50805AA8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3);
						num3 = 10;
						continue;
					case 2:
					case 5:
						return result;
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

	private static string GSA13Q4K5A(object P_0, object P_1)
	{
		int num = 2;
		string result = default;
		string text2 = default;
		string[] array = default;
		string text = default;
		string text3 = default;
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
						if (num2 != 17)
						{
							if (num2 == 998)
							{
								goto end_IL_0014;
							}
							goto case 5;
						}
						result = text2;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
						{
							num3 = 4;
						}
						continue;
					case 0:
						array = h0RvJPTTJLnFXKx9UAfK.DwUTAOlWLtI(text, new char[1] { '_' }, h0RvJPTTJLnFXKx9UAfK.DvQTTFQetyu);
						num3 = 3;
						continue;
					case 5:
					case 8:
					case 9:
						return result;
					case 2:
						text3 = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(soKFDCT5j8ojtNm6sblQ.DwUTAOlWLtI((string)P_0, soKFDCT5j8ojtNm6sblQ.rWMT55v0djS), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137E1FA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
						{
							num3 = 1;
						}
						continue;
					case 6:
					case 10:
						break;
					case 1:
						text = TcaGjFTyoMyInP3QmQsZ.DwUTAOlWLtI((string)P_0, TcaGjFTyoMyInP3QmQsZ.GyNTyIcfiDb);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
						{
							num3 = 17;
						}
						continue;
					case 7:
						result = "";
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
						{
							num3 = 8;
						}
						continue;
					case 3:
						flag = array.Count() == 1;
						num3 = 4;
						continue;
					case 4:
						if (!flag)
						{
							num3 = 10;
							continue;
						}
						goto case 7;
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
			text2 = RKdOZBToakspGZsiXJmG.DwUTAOlWLtI(text3, array[0], DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04A694 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), (string)P_1, RKdOZBToakspGZsiXJmG.cquToeT8itu);
			num = 17;
		}
	}

	static clsKCS_API()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool u5pnjZTQwWS4kv4XssWU()
	{
		return wyAwGcTQTAGcdwn51qAQ == null;
	}

	internal static clsKCS_API UrRE9STQotHuit6B1g4U()
	{
		return wyAwGcTQTAGcdwn51qAQ;
	}
}
