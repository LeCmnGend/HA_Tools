using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CYJNnyMJ6nK08TNYbtw;
using V1xf17xqaDc7ZS8uJOS;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common;

public class KCS_Bunny_Service
{
	public class BunnyUploadResult
	{
		private static BunnyUploadResult LZMaSnwHjoREVjoRYNq0;

		public clsSYS_TYPE.ENUM_DownloadFile_Status Status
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
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public bool IsSuccess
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
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public int? StatusCode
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
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
						{
							num2 = 2;
						}
					}
				}
			}
		}

		public string ErrorMessage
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
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public string ResponseBody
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
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public ulong UploadedBytes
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
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
							{
								num2 = 4;
							}
							continue;
						}
						break;
					}
				}
				while (num == 989);
			}
		}

		public BunnyUploadResult()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 4;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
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

		static BunnyUploadResult()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool t8JGE8wH5h6lZExA4B9s()
		{
			return LZMaSnwHjoREVjoRYNq0 == null;
		}

		internal static BunnyUploadResult DBTxFvwHHU4phsEr08e8()
		{
			return LZMaSnwHjoREVjoRYNq0;
		}
	}

	[CompilerGenerated]
	private sealed class VB_0024StateMachine_2_Upload : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncTaskMethodBuilder<BunnyUploadResult> _0024Builder;

		internal string _0024VB_0024Local_localFile;

		internal string _0024VB_0024Local_serverPath;

		internal Action<ulong> _0024VB_0024Local_progressCallback;

		internal BunnyUploadResult _0024VB_0024ResumableLocal_result_00240;

		internal string _0024VB_0024ResumableLocal_url_00241;

		internal HttpWebRequest _0024VB_0024ResumableLocal_request_00242;

		internal FileStream _0024VB_0024ResumableLocal_fileStream_00243;

		internal Stream _0024VB_0024ResumableLocal_requestStream_00244;

		internal byte[] _0024VB_0024ResumableLocal_buffer_00245;

		internal ulong _0024VB_0024ResumableLocal_totalUploaded_00246;

		internal int _0024VB_0024ResumableLocal_bytesRead_00247;

		internal HttpWebResponse _0024VB_0024ResumableLocal_response_00248;

		internal WebException _0024VB_0024ResumableLocal_ex_00249;

		internal HttpWebResponse _0024VB_0024ResumableLocal_httpResp_002410;

		internal Stream _0024VB_0024ResumableLocal_respStream_002411;

		internal StreamReader _0024VB_0024ResumableLocal_sr_002412;

		internal IOException _0024VB_0024ResumableLocal_ex_002413;

		internal UnauthorizedAccessException _0024VB_0024ResumableLocal_ex_002414;

		internal Exception _0024VB_0024ResumableLocal_ex_002415;

		internal ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter _0024A0;

		internal ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter _0024A1;

		internal ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _0024A2;

		internal ConfiguredTaskAwaitable<WebResponse>.ConfiguredTaskAwaiter _0024A3;

		internal static VB_0024StateMachine_2_Upload CkjbnBwHNDAt3xYbc4TW;

		public VB_0024StateMachine_2_Upload()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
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

		[CompilerGenerated]
		internal void MoveNext()
		{
			int num = 2;
			int num4 = default;
			int num49 = default;
			BunnyUploadResult result = default;
			bool flag6 = default;
			bool flag5 = default;
			int num7 = default;
			int num9 = default;
			ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter awaiter2 = default;
			int num12 = default;
			ConfiguredTaskAwaitable<int> configuredTaskAwaitable3 = default;
			ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter awaiter4 = default;
			bool flag = default;
			ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter3 = default;
			ConfiguredTaskAwaitable configuredTaskAwaitable2 = default;
			int num14 = default;
			ConfiguredTaskAwaitable<Stream> configuredTaskAwaitable4 = default;
			int num17 = default;
			int num19 = default;
			int num21 = default;
			ConfiguredTaskAwaitable<WebResponse>.ConfiguredTaskAwaiter awaiter = default;
			ConfiguredTaskAwaitable<WebResponse> configuredTaskAwaitable = default;
			bool flag4 = default;
			int num27 = default;
			int num33 = default;
			int num30 = default;
			int num31 = default;
			int num35 = default;
			int num37 = default;
			int num40 = default;
			int num42 = default;
			int num46 = default;
			int num52 = default;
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
							switch (num2)
							{
							case 991:
								goto end_IL_0014;
							case 10:
								return;
							}
							goto end_IL_0010;
						case 3:
							goto end_IL_0010;
						case 2:
							num4 = _0024State;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
							{
								num3 = 1;
							}
							continue;
						case 0:
							num4 = (_0024State = -2);
							num3 = 3;
							continue;
						case 1:
							{
								try
								{
									int num5;
									if ((uint)(num4 - -5) <= 2u)
									{
										num5 = 32;
										goto IL_00c7;
									}
									goto IL_0171;
									IL_0171:
									if ((uint)num4 <= 3u)
									{
										num5 = 6;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
										{
											num5 = 0;
										}
										goto IL_00c7;
									}
									goto IL_054f;
									IL_00c7:
									while (true)
									{
										int num48;
										int num47;
										int num50;
										switch (num5)
										{
										default:
											if (num49 != 40)
											{
												if (num49 == 1020)
												{
													goto IL_00c3;
												}
												goto case 26;
											}
											UGyGybTuffGMuRulBDA2.DwUTAOlWLtI(_0024VB_0024ResumableLocal_request_00242, 60000, UGyGybTuffGMuRulBDA2.hHsTus7mXgl);
											num5 = 7;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
											{
												num5 = 1;
											}
											continue;
										case 16:
										case 18:
											break;
										case 6:
											_0024VB_0024ResumableLocal_result_00240.ErrorMessage = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0CE72 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763);
											num5 = 2;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
											{
												num5 = 31;
											}
											continue;
										case 2:
											_0024VB_0024ResumableLocal_result_00240.Status = clsSYS_TYPE.ENUM_DownloadFile_Status.False;
											num5 = 16;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
											{
												num5 = 7;
											}
											continue;
										case 5:
											_0024VB_0024ResumableLocal_request_00242 = (HttpWebRequest)TPhfBBTx7krRjdwrUBBp.DwUTAOlWLtI(_0024VB_0024ResumableLocal_url_00241, TPhfBBTx7krRjdwrUBBp.FFfTxyjyXBo);
											num5 = 30;
											continue;
										case 31:
											result = _0024VB_0024ResumableLocal_result_00240;
											num5 = 24;
											continue;
										case 13:
											JLCXhqTuY1J4AFLSVLHC.DwUTAOlWLtI(a7vPsxTuDFjLHo4jj3IU.DwUTAOlWLtI(_0024VB_0024ResumableLocal_request_00242, a7vPsxTuDFjLHo4jj3IU.CwcTuRCUhWm), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F265AC8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), clsSYS_VAR.SYS_BunnyCDN_Password, JLCXhqTuY1J4AFLSVLHC.A6ATum0fAPY);
											num5 = 4;
											continue;
										case 26:
										case 28:
											_0024VB_0024ResumableLocal_url_00241 = cckq8MTun0irHSrOWEwS.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BA865F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), clsSYS_VAR.SYS_BunnyCDN_StorageZoneName, clsSYS_VAR.SYS_BunnyCDN_RootPath, nnHeQrTupo2lHrXbaIR9.DwUTAOlWLtI(lsm2qAT9HUBCb9G1ZCGa.DwUTAOlWLtI(_0024VB_0024Local_serverPath, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BDA8F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1BAC8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), lsm2qAT9HUBCb9G1ZCGa.udGT9NMFFLo), new char[1] { '/' }, nnHeQrTupo2lHrXbaIR9.jC1TuVIX9uU), cckq8MTun0irHSrOWEwS.GncTu09caSn);
											num5 = 5;
											continue;
										case 19:
											if (!flag6)
											{
												num5 = 28;
												continue;
											}
											goto case 2;
										case 21:
											_0024VB_0024ResumableLocal_result_00240.Status = clsSYS_TYPE.ENUM_DownloadFile_Status.False;
											num5 = 20;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
											{
												num5 = 14;
											}
											continue;
										case 7:
											_0024VB_0024ResumableLocal_result_00240.IsSuccess = false;
											num5 = 6;
											continue;
										case 24:
											goto end_IL_00a0;
										case 30:
											tSh1QYTuc1L9h61nQWWZ.DwUTAOlWLtI(_0024VB_0024ResumableLocal_request_00242, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEACB24 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), tSh1QYTuc1L9h61nQWWZ.RRwTuEVujXH);
											num5 = 13;
											continue;
										case 27:
											num48 = ((!gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(_0024VB_0024Local_localFile, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw)) ? 1 : 0);
											goto IL_0680;
										case 22:
											goto end_IL_00a0;
										case 10:
											result = _0024VB_0024ResumableLocal_result_00240;
											num5 = 29;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
											{
												num5 = 22;
											}
											continue;
										case 20:
											_0024VB_0024ResumableLocal_result_00240.IsSuccess = false;
											num5 = 15;
											continue;
										case 4:
											iHR4AeTut6NQTAF8KPX2.DwUTAOlWLtI(_0024VB_0024ResumableLocal_request_00242, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1564872138 ^ -1599590547 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), iHR4AeTut6NQTAF8KPX2.AqLTuqwGXnw);
											num47 = 40;
											goto IL_00bf;
										case 25:
											num50 = (jib1rxTHkvn5Wp73CXKY.DwUTAOlWLtI(clsSYS_VAR.SYS_BunnyCDN_Password, jib1rxTHkvn5Wp73CXKY.dA3TH3bjJMM) ? 1 : 0);
											goto IL_06a2;
										case 17:
										case 29:
											if (!jib1rxTHkvn5Wp73CXKY.DwUTAOlWLtI(clsSYS_VAR.SYS_BunnyCDN_StorageZoneName, jib1rxTHkvn5Wp73CXKY.dA3TH3bjJMM))
											{
												num5 = 25;
												continue;
											}
											num50 = 1;
											goto IL_06a2;
										case 8:
										case 12:
											goto IL_054f;
										case 1:
											F5RqkrTua4VHVxJ6F2Ct.DwUTAOlWLtI(_0024VB_0024ResumableLocal_request_00242, 60000, F5RqkrTua4VHVxJ6F2Ct.eCfTueyEPEu);
											num5 = 34;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
											{
												num5 = 23;
											}
											continue;
										case 14:
											if (!jib1rxTHkvn5Wp73CXKY.DwUTAOlWLtI(_0024VB_0024Local_localFile, jib1rxTHkvn5Wp73CXKY.dA3TH3bjJMM))
											{
												num5 = 27;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
												{
													num5 = 1;
												}
												continue;
											}
											num48 = 1;
											goto IL_0680;
										case 0:
										case 3:
										case 23:
										case 32:
											num5 = 9;
											continue;
										case 11:
											if (!flag5)
											{
												num47 = 17;
												goto IL_00bf;
											}
											goto case 21;
										case 15:
											_0024VB_0024ResumableLocal_result_00240.ErrorMessage = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9DA00 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da);
											num5 = 16;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
											{
												num5 = 10;
											}
											continue;
										case 9:
											{
												try
												{
													int num6;
													int num22;
													switch (num4)
													{
													default:
														num6 = 16;
														goto IL_06f9;
													case -2:
													case -1:
														_0024VB_0024ResumableLocal_fileStream_00243 = new FileStream(_0024VB_0024Local_localFile, FileMode.Open, FileAccess.Read, FileShare.Read);
														num22 = 18;
														goto IL_06f1;
													case -5:
														goto IL_1641;
													case -4:
													case -3:
													case 0:
													case 1:
													case 2:
														goto IL_1722;
													case 3:
														goto IL_1845;
														IL_06f9:
														while (true)
														{
															switch (num6)
															{
															case 2:
																return;
															case 9:
																return;
															default:
																if (num7 != 32)
																{
																	if (num7 == 1012)
																	{
																		goto IL_06f5;
																	}
																	goto case 8;
																}
																checked
																{
																	try
																	{
																		int num8;
																		int num15;
																		switch (num4)
																		{
																		default:
																			num8 = 19;
																			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
																			{
																				num8 = 15;
																			}
																			goto IL_0a83;
																		case -3:
																			num4 = (_0024State = -1);
																			num8 = 8;
																			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
																			{
																				num8 = 5;
																			}
																			goto IL_0a83;
																		case -2:
																		case -1:
																			goto IL_0c1a;
																		case 0:
																			goto IL_1472;
																		case -4:
																		case 1:
																		case 2:
																			goto IL_14ce;
																			IL_0af2:
																			if (num9 == 1010)
																			{
																				goto IL_0a7f;
																			}
																			goto case -3;
																			IL_0a83:
																			while (true)
																			{
																				switch (num8)
																				{
																				case 5:
																					return;
																				case 8:
																					return;
																				case 14:
																				{
																					ref AsyncTaskMethodBuilder<BunnyUploadResult> reference2 = ref _0024Builder;
																					VB_0024StateMachine_2_Upload stateMachine = this;
																					reference2.AwaitUnsafeOnCompleted(ref awaiter2, ref stateMachine);
																					num8 = 5;
																					continue;
																				}
																				case 6:
																					awaiter2 = _0024A0;
																					num8 = 16;
																					continue;
																				case 4:
																				case 13:
																					goto end_IL_0a83;
																				case 11:
																					num4 = (_0024State = 0);
																					num8 = 21;
																					continue;
																				case 21:
																					_0024A0 = awaiter2;
																					num8 = 14;
																					continue;
																				case 9:
																				case 12:
																				case 19:
																					goto IL_0c1a;
																				case 18:
																					try
																					{
																						int num10;
																						if (num4 != -4)
																						{
																							num10 = 16;
																							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
																							{
																								num10 = 49;
																							}
																							goto IL_0c94;
																						}
																						goto IL_124f;
																						IL_0c94:
																						while (true)
																						{
																							int num11;
																							switch (num10)
																							{
																							case 3:
																								return;
																							case 15:
																								return;
																							case 17:
																								return;
																							default:
																								if (num12 == 59)
																								{
																									goto case 20;
																								}
																								if (num12 == 1039)
																								{
																									goto IL_0c90;
																								}
																								goto case 40;
																							case 0:
																							case 39:
																								configuredTaskAwaitable3 = qxvEseTuL0PLGrEPPo6V.DwUTAOlWLtI(_0024VB_0024ResumableLocal_fileStream_00243, _0024VB_0024ResumableLocal_buffer_00245, 0, _0024VB_0024ResumableLocal_buffer_00245.Length, qxvEseTuL0PLGrEPPo6V.TeWTuXaSsyu).ConfigureAwait(continueOnCapturedContext: false);
																								num10 = 50;
																								continue;
																							case 10:
																								goto end_IL_0c94;
																							case 21:
																								_0024VB_0024ResumableLocal_totalUploaded_00246 = 0uL;
																								num10 = 51;
																								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
																								{
																									num10 = 20;
																								}
																								continue;
																							case 45:
																								if (!awaiter4.IsCompleted)
																								{
																									num10 = 25;
																									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
																									{
																										num10 = 7;
																									}
																									continue;
																								}
																								goto case 6;
																							case 20:
																							{
																								bool flag2 = true;
																								num11 = 39;
																								goto IL_0c8c;
																							}
																							case 18:
																							case 24:
																								num4 = (_0024State = -1);
																								num10 = 35;
																								continue;
																							case 4:
																								_0024A1 = default;
																								num10 = 23;
																								continue;
																							case 34:
																								flag = _0024VB_0024ResumableLocal_bytesRead_00247 == 0;
																								num10 = 43;
																								continue;
																							case 31:
																								awaiter3 = default;
																								num10 = 11;
																								continue;
																							case 48:
																							case 49:
																								_0024VB_0024Local_progressCallback(_0024VB_0024ResumableLocal_totalUploaded_00246);
																								num11 = 41;
																								goto IL_0c8c;
																							case 42:
																								if (UTDaWPTuJZ5fLujFegYF.DwUTAOlWLtI(ref awaiter3, UTDaWPTuJZ5fLujFegYF.jioTuFjF9F6))
																								{
																									num10 = 13;
																									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
																									{
																										num10 = 2;
																									}
																									continue;
																								}
																								goto case 7;
																							case 36:
																							case 41:
																								_0024VB_0024ResumableLocal_result_00240.UploadedBytes = _0024VB_0024ResumableLocal_totalUploaded_00246;
																								num11 = 50;
																								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
																								{
																									num11 = 59;
																								}
																								goto IL_0c8c;
																							case 5:
																							case 13:
																							case 26:
																								bvtF6xTulkNKEZD22bke.DwUTAOlWLtI(ref awaiter3, bvtF6xTulkNKEZD22bke.yoITuWNqahE);
																								num10 = 31;
																								continue;
																							case 40:
																							case 44:
																								num4 = (_0024State = -1);
																								num10 = 2;
																								continue;
																							case 29:
																								if (_0024VB_0024Local_progressCallback == null)
																								{
																									goto case 36;
																								}
																								num10 = 49;
																								continue;
																							case 11:
																								_0024VB_0024ResumableLocal_totalUploaded_00246 += (ulong)_0024VB_0024ResumableLocal_bytesRead_00247;
																								num10 = 29;
																								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
																								{
																									num10 = 14;
																								}
																								continue;
																							case 2:
																								awaiter4 = _0024A1;
																								num10 = 4;
																								continue;
																							case 7:
																								num4 = (_0024State = 2);
																								num10 = 8;
																								continue;
																							case 6:
																							case 23:
																							{
																								int result3 = awaiter4.GetResult();
																								awaiter4 = default;
																								_0024VB_0024ResumableLocal_bytesRead_00247 = result3;
																								num10 = 34;
																								continue;
																							}
																							case 19:
																							case 30:
																								configuredTaskAwaitable2 = eO87l8TuQIyGF5O9qVrq.DwUTAOlWLtI(vHg8WVTu6QRNmv6RfCVR.DwUTAOlWLtI(_0024VB_0024ResumableLocal_requestStream_00244, _0024VB_0024ResumableLocal_buffer_00245, 0, _0024VB_0024ResumableLocal_bytesRead_00247, vHg8WVTu6QRNmv6RfCVR.cXXTuORxpL4), false, eO87l8TuQIyGF5O9qVrq.fF4TuGUwi24);
																								num10 = 4;
																								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
																								{
																									num10 = 46;
																								}
																								continue;
																							case 32:
																							{
																								ref AsyncTaskMethodBuilder<BunnyUploadResult> reference4 = ref _0024Builder;
																								VB_0024StateMachine_2_Upload stateMachine = this;
																								reference4.AwaitUnsafeOnCompleted(ref awaiter4, ref stateMachine);
																								num10 = 17;
																								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
																								{
																									num10 = 41;
																								}
																								continue;
																							}
																							case 8:
																								_0024A2 = awaiter3;
																								num10 = 22;
																								continue;
																							case 33:
																								_0024A1 = awaiter4;
																								num10 = 32;
																								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
																								{
																									num10 = 21;
																								}
																								continue;
																							case 14:
																								_0024A2 = default;
																								num10 = 5;
																								continue;
																							case 43:
																								if (flag)
																								{
																									goto end_IL_0c94;
																								}
																								num11 = 19;
																								goto IL_0c8c;
																							case 27:
																							case 28:
																							case 38:
																								_0024VB_0024ResumableLocal_buffer_00245 = new byte[8192];
																								num10 = 21;
																								continue;
																							case 50:
																								awaiter4 = configuredTaskAwaitable3.GetAwaiter();
																								num10 = 6;
																								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
																								{
																									num10 = 45;
																								}
																								continue;
																							case 1:
																							case 9:
																								break;
																							case 16:
																							case 37:
																								if (num4 == 1)
																								{
																									goto case 40;
																								}
																								num11 = 51;
																								goto IL_0c8c;
																							case 46:
																								awaiter3 = configuredTaskAwaitable2.GetAwaiter();
																								num10 = 42;
																								continue;
																							case 22:
																							{
																								ref AsyncTaskMethodBuilder<BunnyUploadResult> reference3 = ref _0024Builder;
																								VB_0024StateMachine_2_Upload stateMachine = this;
																								reference3.AwaitUnsafeOnCompleted(ref awaiter3, ref stateMachine);
																								num10 = 15;
																								continue;
																							}
																							case 35:
																								awaiter3 = _0024A2;
																								num10 = 11;
																								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
																								{
																									num10 = 14;
																								}
																								continue;
																							case 47:
																							case 51:
																								if (num4 == 2)
																								{
																									goto case 18;
																								}
																								num10 = 28;
																								continue;
																							case 25:
																								num4 = (_0024State = 1);
																								num10 = 33;
																								continue;
																							case 12:
																								goto end_IL_0c94;
																								IL_0c8c:
																								num12 = num11;
																								goto IL_0c90;
																								IL_0c90:
																								num10 = num12;
																								continue;
																							}
																							goto IL_124f;
																							continue;
																							end_IL_0c94:
																							break;
																						}
																						goto end_IL_0c5a;
																						IL_124f:
																						num4 = (_0024State = -1);
																						num10 = 29;
																						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
																						{
																							num10 = 3;
																						}
																						goto IL_0c94;
																						end_IL_0c5a:;
																					}
																					finally
																					{
																						int num13;
																						if (num4 >= 0)
																						{
																							num13 = 5;
																							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
																							{
																								num13 = 5;
																							}
																							goto IL_1368;
																						}
																						goto IL_140a;
																						IL_140a:
																						if (_0024VB_0024ResumableLocal_requestStream_00244 == null)
																						{
																							num13 = 3;
																							goto IL_1368;
																						}
																						goto IL_13f0;
																						IL_13f0:
																						cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(_0024VB_0024ResumableLocal_requestStream_00244, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
																						num13 = 2;
																						goto IL_1368;
																						IL_1368:
																						while (true)
																						{
																							switch (num13)
																							{
																							default:
																								if (num14 == 993)
																								{
																									num13 = num14;
																									continue;
																								}
																								goto IL_13f0;
																							case 5:
																								break;
																							case 2:
																								break;
																							case 3:
																								break;
																							case 0:
																								goto IL_13f0;
																							case 4:
																								goto IL_140a;
																							case 1:
																								break;
																							}
																							break;
																						}
																					}
																					goto end_IL_0a31;
																				case 0:
																				case 3:
																				case 7:
																				{
																					Stream result2 = awaiter2.GetResult();
																					awaiter2 = default;
																					_0024VB_0024ResumableLocal_requestStream_00244 = result2;
																					num8 = 4;
																					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
																					{
																						num8 = 1;
																					}
																					continue;
																				}
																				case 2:
																				case 17:
																					goto IL_1472;
																				case 1:
																				case 10:
																					goto IL_14ce;
																				case 22:
																					if (awaiter2.IsCompleted)
																					{
																						num8 = 7;
																						continue;
																					}
																					goto case 11;
																				case 16:
																					_0024A0 = default;
																					num8 = 0;
																					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
																					{
																						num8 = 22;
																					}
																					continue;
																				case 15:
																					goto IL_151a;
																				case 20:
																					goto end_IL_0a31;
																				}
																				if (num9 == 30)
																				{
																					awaiter2 = configuredTaskAwaitable4.GetAwaiter();
																					num8 = 22;
																					continue;
																				}
																				goto IL_0af2;
																				continue;
																				end_IL_0a83:
																				break;
																			}
																			goto case -3;
																			IL_151a:
																			configuredTaskAwaitable4 = L11X3mTu88q1AOiIjeSL.DwUTAOlWLtI(_0024VB_0024ResumableLocal_request_00242, L11X3mTu88q1AOiIjeSL.RQMTuU1E1Lv).ConfigureAwait(continueOnCapturedContext: false);
																			num15 = 30;
																			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
																			{
																				num15 = 19;
																			}
																			goto IL_0a7b;
																			IL_14ce:
																			num8 = 18;
																			goto IL_0a83;
																			IL_1472:
																			num4 = (_0024State = -1);
																			num15 = 6;
																			goto IL_0a7b;
																			IL_0a7b:
																			num9 = num15;
																			goto IL_0a7f;
																			IL_0c1a:
																			fipNJaTugILk6NPEbYom.DwUTAOlWLtI(_0024VB_0024ResumableLocal_request_00242, M9oOaWTuMQvVu9AAQeyZ.DwUTAOlWLtI(_0024VB_0024ResumableLocal_fileStream_00243, M9oOaWTuMQvVu9AAQeyZ.fwuTuvYuD3U), fipNJaTugILk6NPEbYom.bUATudoNjwm);
																			num8 = 15;
																			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
																			{
																				num8 = 10;
																			}
																			goto IL_0a83;
																			IL_0a7f:
																			num8 = num9;
																			goto IL_0a83;
																			end_IL_0a31:
																			break;
																		}
																	}
																	finally
																	{
																		if (num4 < 0)
																		{
																			int num16 = 4;
																			while (true)
																			{
																				switch (num16)
																				{
																				default:
																					if (num17 == 992)
																					{
																						num16 = num17;
																						continue;
																					}
																					goto case 4;
																				case 4:
																					if (_0024VB_0024ResumableLocal_fileStream_00243 == null)
																					{
																						num16 = 1;
																						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
																						{
																							num16 = 4;
																						}
																						continue;
																					}
																					break;
																				case 1:
																					goto end_IL_157c;
																				case 3:
																					break;
																				case 2:
																					goto end_IL_157c;
																				case 0:
																					goto end_IL_157c;
																				}
																				cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(_0024VB_0024ResumableLocal_fileStream_00243, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
																				num16 = 2;
																				continue;
																				end_IL_157c:
																				break;
																			}
																		}
																	}
																	goto case 1;
																}
															case 10:
																num4 = (_0024State = 3);
																num6 = 17;
																continue;
															case 0:
															case 6:
															case 16:
																break;
															case 5:
																try
																{
																	_0024VB_0024ResumableLocal_result_00240.IsSuccess = VSXfZiTuzRZorHcsX3nu.DwUTAOlWLtI(_0024VB_0024ResumableLocal_response_00248, VSXfZiTuzRZorHcsX3nu.Ko1TCAtPr4w) >= HttpStatusCode.OK && VSXfZiTuzRZorHcsX3nu.DwUTAOlWLtI(_0024VB_0024ResumableLocal_response_00248, VSXfZiTuzRZorHcsX3nu.Ko1TCAtPr4w) < HttpStatusCode.MultipleChoices;
																	int num18 = 2;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
																	{
																		num18 = 0;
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
																		case 0:
																			_0024VB_0024ResumableLocal_result_00240.StatusCode = (int)VSXfZiTuzRZorHcsX3nu.DwUTAOlWLtI(_0024VB_0024ResumableLocal_response_00248, VSXfZiTuzRZorHcsX3nu.Ko1TCAtPr4w);
																			num18 = 2;
																			continue;
																		case 2:
																			_0024VB_0024ResumableLocal_result_00240.Status = (_0024VB_0024ResumableLocal_result_00240.IsSuccess ? clsSYS_TYPE.ENUM_DownloadFile_Status.Done : clsSYS_TYPE.ENUM_DownloadFile_Status.False);
																			num18 = 2;
																			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
																			{
																				num18 = 1;
																			}
																			continue;
																		case 1:
																			break;
																		}
																		break;
																	}
																}
																finally
																{
																	int num20;
																	if (num4 >= 0)
																	{
																		num20 = 8;
																		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
																		{
																			num20 = 2;
																		}
																		goto IL_0957;
																	}
																	goto IL_0992;
																	IL_0953:
																	num20 = num21;
																	goto IL_0957;
																	IL_0992:
																	if (_0024VB_0024ResumableLocal_response_00248 != null)
																	{
																		num21 = 4;
																		goto IL_0953;
																	}
																	goto end_IL_091e;
																	IL_0957:
																	while (true)
																	{
																		switch (num20)
																		{
																		case 2:
																			goto end_IL_091e;
																		case 3:
																			goto IL_0992;
																		case 4:
																			cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(_0024VB_0024ResumableLocal_response_00248, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
																			num20 = 0;
																			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
																			{
																				num20 = 4;
																			}
																			continue;
																		case 0:
																			goto end_IL_091e;
																		case 1:
																			goto end_IL_091e;
																		}
																		break;
																	}
																	if (num21 == 992)
																	{
																		goto IL_0953;
																	}
																	goto IL_0992;
																	end_IL_091e:;
																}
																goto case 4;
															case 22:
															case 23:
																goto IL_1641;
															case 4:
																result = _0024VB_0024ResumableLocal_result_00240;
																num6 = 21;
																continue;
															case 8:
															case 11:
															case 19:
															{
																WebResponse result4 = awaiter.GetResult();
																awaiter = default;
																_0024VB_0024ResumableLocal_response_00248 = (HttpWebResponse)result4;
																num6 = 5;
																continue;
															}
															case 1:
																configuredTaskAwaitable = nhZ5nyTuPWRe2q0FeZ1d.DwUTAOlWLtI(_0024VB_0024ResumableLocal_request_00242, nhZ5nyTuPWRe2q0FeZ1d.NhfTuSqU6EV).ConfigureAwait(continueOnCapturedContext: false);
																num6 = 15;
																continue;
															case 12:
																awaiter = _0024A3;
																num6 = 24;
																continue;
															case 18:
															case 20:
																goto IL_1722;
															case 7:
																if (awaiter.IsCompleted)
																{
																	num6 = 8;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
																	{
																		num6 = 14;
																	}
																	continue;
																}
																goto case 10;
															case 17:
																_0024A3 = awaiter;
																num6 = 18;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
																{
																	num6 = 13;
																}
																continue;
															case 13:
															{
																ref AsyncTaskMethodBuilder<BunnyUploadResult> reference = ref _0024Builder;
																VB_0024StateMachine_2_Upload stateMachine = this;
																reference.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
																num6 = 2;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
																{
																	num6 = 27;
																}
																continue;
															}
															case 15:
																awaiter = configuredTaskAwaitable.GetAwaiter();
																num6 = 7;
																continue;
															case 24:
																_0024A3 = default;
																num6 = 11;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
																{
																	num6 = 29;
																}
																continue;
															case 3:
															case 14:
																goto IL_1845;
															case 21:
																goto end_IL_06b4;
															}
															break;
														}
														goto case -2;
														IL_1845:
														num4 = (_0024State = -1);
														num6 = 12;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
														{
															num6 = 13;
														}
														goto IL_06f9;
														IL_06f1:
														num7 = num22;
														goto IL_06f5;
														IL_1722:
														num22 = 32;
														goto IL_06f1;
														IL_1641:
														num4 = (_0024State = -1);
														num6 = 9;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
														{
															num6 = 26;
														}
														goto IL_06f9;
														IL_06f5:
														num6 = num7;
														goto IL_06f9;
														end_IL_06b4:
														break;
													}
												}
												catch (WebException ex)
												{
													Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
													WebException ex2 = ex;
													int num23 = 4;
													while (true)
													{
														IL_1894:
														int num24 = num23;
														while (true)
														{
															IL_1898:
															int num25 = num24;
															while (true)
															{
																switch (num25)
																{
																default:
																	if (num24 != 19)
																	{
																		if (num24 == 999)
																		{
																			goto IL_1898;
																		}
																		goto case 4;
																	}
																	num25 = 9;
																	continue;
																case 7:
																	_0024VB_0024ResumableLocal_result_00240.StatusCode = (int)VSXfZiTuzRZorHcsX3nu.DwUTAOlWLtI(_0024VB_0024ResumableLocal_httpResp_002410, VSXfZiTuzRZorHcsX3nu.Ko1TCAtPr4w);
																	num23 = 19;
																	break;
																case 8:
																	_0024VB_0024ResumableLocal_result_00240.ErrorMessage = lBOWnFTTac9OIJ0eBoAR.DwUTAOlWLtI(_0024VB_0024ResumableLocal_ex_00249, lBOWnFTTac9OIJ0eBoAR.jhsTTeGUl3h);
																	num25 = 6;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
																	{
																		num25 = 15;
																	}
																	continue;
																case 6:
																	_0024VB_0024ResumableLocal_httpResp_002410 = bu85IfTCTWbAsYJKyw3n.DwUTAOlWLtI(_0024VB_0024ResumableLocal_ex_00249, bu85IfTCTWbAsYJKyw3n.GMHTCwpmuVB) as HttpWebResponse;
																	num25 = 11;
																	continue;
																case 2:
																	if (flag4)
																	{
																		num25 = 7;
																		continue;
																	}
																	goto case 0;
																case 11:
																	flag4 = _0024VB_0024ResumableLocal_httpResp_002410 != null;
																	num23 = 2;
																	break;
																case 3:
																	_0024VB_0024ResumableLocal_result_00240.Status = clsSYS_TYPE.ENUM_DownloadFile_Status.False;
																	num25 = 8;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
																	{
																		num25 = 13;
																	}
																	continue;
																case 9:
																	try
																	{
																		_0024VB_0024ResumableLocal_respStream_002411 = YDn0ggTCo1AvTP5LVmn1.DwUTAOlWLtI(_0024VB_0024ResumableLocal_httpResp_002410, YDn0ggTCo1AvTP5LVmn1.drmTCIRYO3I);
																		int num26 = 5;
																		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
																		{
																			num26 = 0;
																		}
																		while (true)
																		{
																			switch (num26)
																			{
																			default:
																				if (num27 == 989)
																				{
																					goto IL_1a20;
																				}
																				break;
																			case 0:
																				break;
																			case 1:
																				goto end_IL_1a24;
																			}
																			try
																			{
																				bool flag3 = _0024VB_0024ResumableLocal_respStream_002411 != null;
																				int num28 = 2;
																				while (true)
																				{
																					switch (num28)
																					{
																					default:
																						if (num33 == 992)
																						{
																							num28 = num33;
																							continue;
																						}
																						goto case 2;
																					case 1:
																						try
																						{
																							_0024VB_0024ResumableLocal_result_00240.ResponseBody = ugLA6NTIxh0jGJ0c4m5R.DwUTAOlWLtI(_0024VB_0024ResumableLocal_sr_002412, ugLA6NTIxh0jGJ0c4m5R.zWeTI4Tvyt6);
																							int num29 = 1;
																							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
																							{
																								num29 = 0;
																							}
																							while (true)
																							{
																								switch (num29)
																								{
																								default:
																									if (num30 == 988)
																									{
																										num29 = num30;
																										continue;
																									}
																									break;
																								case 0:
																									break;
																								}
																								break;
																							}
																						}
																						finally
																						{
																							if (num4 >= 0)
																							{
																								num31 = 2;
																								goto IL_1b27;
																							}
																							goto IL_1b71;
																							IL_1b71:
																							int num32;
																							if (_0024VB_0024ResumableLocal_sr_002412 != null)
																							{
																								num32 = 8;
																								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
																								{
																									num32 = 0;
																								}
																								goto IL_1b2b;
																							}
																							goto end_IL_1b07;
																							IL_1b27:
																							num32 = num31;
																							goto IL_1b2b;
																							IL_1b2b:
																							while (true)
																							{
																								switch (num32)
																								{
																								default:
																									if (num31 == 992)
																									{
																										goto IL_1b27;
																									}
																									goto case 0;
																								case 0:
																									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(_0024VB_0024ResumableLocal_sr_002412, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
																									num32 = 3;
																									continue;
																								case 4:
																									break;
																								case 2:
																									goto end_IL_1b07;
																								case 3:
																									goto end_IL_1b07;
																								case 1:
																									goto end_IL_1b07;
																								}
																								break;
																							}
																							goto IL_1b71;
																							end_IL_1b07:;
																						}
																						break;
																					case 4:
																						_0024VB_0024ResumableLocal_sr_002412 = new StreamReader(_0024VB_0024ResumableLocal_respStream_002411, r1E9FaT9kmhfDtdipN26.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.YM6T93yQ9GQ));
																						num28 = 6;
																						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
																						{
																							num28 = 1;
																						}
																						continue;
																					case 3:
																						break;
																					case 2:
																						if (!flag3)
																						{
																							num28 = 3;
																							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
																							{
																								num28 = 1;
																							}
																							continue;
																						}
																						goto case 4;
																					case 0:
																						break;
																					}
																					break;
																				}
																			}
																			finally
																			{
																				int num34;
																				if (num4 >= 0)
																				{
																					num34 = 4;
																					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
																					{
																						num34 = 1;
																					}
																					goto IL_1cb5;
																				}
																				goto IL_1d2a;
																				IL_1cb5:
																				while (true)
																				{
																					switch (num34)
																					{
																					default:
																						if (num35 == 992)
																						{
																							goto IL_1cb1;
																						}
																						goto end_IL_1cb5;
																					case 1:
																						goto end_IL_1cb5;
																					case 3:
																						goto end_IL_1cb5;
																					case 4:
																						break;
																					case 2:
																						cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(_0024VB_0024ResumableLocal_respStream_002411, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
																						num35 = 3;
																						goto IL_1cb1;
																					case 0:
																						goto end_IL_1cb5;
																					}
																					goto IL_1d2a;
																					IL_1cb1:
																					num34 = num35;
																					continue;
																					end_IL_1cb5:
																					break;
																				}
																				goto end_IL_1c7c;
																				IL_1d2a:
																				if (_0024VB_0024ResumableLocal_respStream_002411 != null)
																				{
																					num34 = 2;
																					goto IL_1cb5;
																				}
																				end_IL_1c7c:;
																			}
																			break;
																			IL_1a20:
																			num26 = num27;
																			continue;
																			end_IL_1a24:
																			break;
																		}
																	}
																	catch (Exception ex3)
																	{
																		Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex3, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
																		int num36 = 4;
																		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
																		{
																			num36 = 0;
																		}
																		while (true)
																		{
																			switch (num36)
																			{
																			default:
																				if (num37 == 989)
																				{
																					num36 = num37;
																					continue;
																				}
																				break;
																			case 0:
																				OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
																				num36 = 1;
																				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
																				{
																					num36 = 4;
																				}
																				continue;
																			case 1:
																				break;
																			}
																			break;
																		}
																	}
																	goto case 0;
																case 0:
																	result = _0024VB_0024ResumableLocal_result_00240;
																	num25 = 10;
																	continue;
																case 10:
																	OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
																	num25 = 5;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
																	{
																		num25 = 19;
																	}
																	continue;
																case 1:
																	_0024VB_0024ResumableLocal_result_00240.IsSuccess = false;
																	num25 = 3;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
																	{
																		num25 = 8;
																	}
																	continue;
																case 4:
																	_0024VB_0024ResumableLocal_ex_00249 = ex2;
																	num25 = 6;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
																	{
																		num25 = 1;
																	}
																	continue;
																case 5:
																	goto end_IL_189c;
																}
																goto IL_1894;
																continue;
																end_IL_189c:
																break;
															}
															break;
														}
														break;
													}
												}
												catch (IOException ex4)
												{
													Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex4, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
													IOException ex5 = ex4;
													int num38 = 1;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
													{
														num38 = 5;
													}
													while (true)
													{
														int num39;
														switch (num38)
														{
														default:
															if (num40 != 13)
															{
																if (num40 == 993)
																{
																	goto IL_1ef8;
																}
																goto case 5;
															}
															_0024VB_0024ResumableLocal_result_00240.Status = clsSYS_TYPE.ENUM_DownloadFile_Status.False;
															num39 = 5;
															goto IL_1ef4;
														case 0:
															result = _0024VB_0024ResumableLocal_result_00240;
															num38 = 3;
															continue;
														case 5:
															_0024VB_0024ResumableLocal_result_00240.ErrorMessage = PyE7AgT5lI3ibLVq68YT.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536EB52D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), lBOWnFTTac9OIJ0eBoAR.DwUTAOlWLtI(_0024VB_0024ResumableLocal_ex_002413, lBOWnFTTac9OIJ0eBoAR.jhsTTeGUl3h), PyE7AgT5lI3ibLVq68YT.uAVT5WDmEJX);
															num38 = 0;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
															{
																num38 = 12;
															}
															continue;
														case 3:
															OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
															num38 = 5;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
															{
																num38 = 4;
															}
															continue;
														case 2:
															_0024VB_0024ResumableLocal_result_00240.IsSuccess = false;
															num39 = 13;
															goto IL_1ef4;
														case 1:
															_0024VB_0024ResumableLocal_ex_002413 = ex5;
															num38 = 2;
															continue;
														case 4:
															break;
															IL_1ef8:
															num38 = num40;
															continue;
															IL_1ef4:
															num40 = num39;
															goto IL_1ef8;
														}
														break;
													}
												}
												catch (UnauthorizedAccessException ex6)
												{
													Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex6, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
													UnauthorizedAccessException ex7 = ex6;
													int num41 = 2;
													while (true)
													{
														int num43;
														switch (num41)
														{
														default:
															if (num42 != 13)
															{
																if (num42 != 993)
																{
																	break;
																}
																goto IL_2046;
															}
															result = _0024VB_0024ResumableLocal_result_00240;
															num43 = 3;
															goto IL_2042;
														case 5:
															_0024VB_0024ResumableLocal_result_00240.ErrorMessage = PyE7AgT5lI3ibLVq68YT.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0808D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), lBOWnFTTac9OIJ0eBoAR.DwUTAOlWLtI(_0024VB_0024ResumableLocal_ex_002414, lBOWnFTTac9OIJ0eBoAR.jhsTTeGUl3h), PyE7AgT5lI3ibLVq68YT.uAVT5WDmEJX);
															num43 = 13;
															goto IL_2042;
														case 0:
															_0024VB_0024ResumableLocal_result_00240.IsSuccess = false;
															num41 = 13;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 != 0)
															{
																num41 = 1;
															}
															continue;
														case 1:
															_0024VB_0024ResumableLocal_result_00240.Status = clsSYS_TYPE.ENUM_DownloadFile_Status.False;
															num41 = 1;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
															{
																num41 = 5;
															}
															continue;
														case 3:
															OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
															num41 = 4;
															continue;
														case 2:
															_0024VB_0024ResumableLocal_ex_002414 = ex7;
															num41 = 10;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
															{
																num41 = 0;
															}
															continue;
														case 4:
															break;
															IL_2042:
															num42 = num43;
															goto IL_2046;
															IL_2046:
															num41 = num42;
															continue;
														}
														break;
													}
												}
												catch (Exception ex8)
												{
													Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex8, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
													Exception ex9 = ex8;
													int num44 = 3;
													while (true)
													{
														switch (num44)
														{
														default:
															if (num46 != 13)
															{
																if (num46 == 993)
																{
																	goto IL_21a4;
																}
																goto case 3;
															}
															_0024VB_0024ResumableLocal_result_00240.Status = clsSYS_TYPE.ENUM_DownloadFile_Status.False;
															num44 = 2;
															continue;
														case 4:
															result = _0024VB_0024ResumableLocal_result_00240;
															num44 = 10;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
															{
																num44 = 1;
															}
															continue;
														case 5:
														{
															_0024VB_0024ResumableLocal_result_00240.IsSuccess = false;
															int num45 = 12;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
															{
																num45 = 13;
															}
															num46 = num45;
															goto IL_21a4;
														}
														case 3:
															_0024VB_0024ResumableLocal_ex_002415 = ex9;
															num44 = 5;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
															{
																num44 = 5;
															}
															continue;
														case 1:
															OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
															num44 = 5;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
															{
																num44 = 0;
															}
															continue;
														case 2:
															_0024VB_0024ResumableLocal_result_00240.ErrorMessage = PyE7AgT5lI3ibLVq68YT.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB3CA4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), lBOWnFTTac9OIJ0eBoAR.DwUTAOlWLtI(_0024VB_0024ResumableLocal_ex_002415, lBOWnFTTac9OIJ0eBoAR.jhsTTeGUl3h), PyE7AgT5lI3ibLVq68YT.uAVT5WDmEJX);
															num44 = 4;
															continue;
														case 0:
															break;
															IL_21a4:
															num44 = num46;
															continue;
														}
														break;
													}
												}
												goto end_IL_00a0;
											}
											IL_06a2:
											flag6 = (byte)num50 != 0;
											num5 = 19;
											continue;
											IL_00bf:
											num49 = num47;
											goto IL_00c3;
											IL_00c3:
											num5 = num49;
											continue;
											IL_0680:
											flag5 = (byte)num48 != 0;
											num5 = 11;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
											{
												num5 = 21;
											}
											continue;
										}
										break;
									}
									goto IL_0171;
									IL_054f:
									_0024VB_0024ResumableLocal_result_00240 = new BunnyUploadResult();
									num5 = 36;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
									{
										num5 = 14;
									}
									goto IL_00c7;
									end_IL_00a0:;
								}
								catch (Exception ex10)
								{
									Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex10, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
									Exception exception = ex10;
									int num51 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
									{
										num51 = 0;
									}
									while (true)
									{
										switch (num51)
										{
										case 2:
											return;
										default:
											if (num52 != 10)
											{
												if (num52 != 990)
												{
													break;
												}
												goto IL_232b;
											}
											OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
											num51 = 2;
											continue;
										case 0:
											break;
										case 1:
											{
												_0024Builder.SetException(exception);
												num52 = 10;
												goto IL_232b;
											}
											IL_232b:
											num51 = num52;
											continue;
										}
										_0024State = -2;
										num51 = 5;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
										{
											num51 = 1;
										}
									}
								}
								goto case 0;
							}
							end_IL_0014:
							break;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				_0024Builder.SetResult(result);
				num = 10;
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

		static VB_0024StateMachine_2_Upload()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool zes1hWwH1uFM7jAR3PGb()
		{
			return CkjbnBwHNDAt3xYbc4TW == null;
		}

		internal static VB_0024StateMachine_2_Upload K6UFfcwHZF7dp5MJ26VP()
		{
			return CkjbnBwHNDAt3xYbc4TW;
		}
	}

	[CompilerGenerated]
	private sealed class VB_0024StateMachine_3_Download : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncTaskMethodBuilder<BunnyUploadResult> _0024Builder;

		internal string _0024VB_0024Local_serverPath;

		internal string _0024VB_0024Local_localSavePath;

		internal Action<ulong> _0024VB_0024Local_progressCallback;

		internal string _0024VB_0024ResumableLocal_fileUrl_00240;

		internal BunnyUploadResult _0024VB_0024ResumableLocal_result_00241;

		internal string _0024VB_0024ResumableLocal_dir_00242;

		internal HttpWebRequest _0024VB_0024ResumableLocal_request_00243;

		internal HttpWebResponse _0024VB_0024ResumableLocal_response_00244;

		internal Stream _0024VB_0024ResumableLocal_respStream_00245;

		internal FileStream _0024VB_0024ResumableLocal_fs_00246;

		internal byte[] _0024VB_0024ResumableLocal_buffer_00247;

		internal ulong _0024VB_0024ResumableLocal_totalDownloaded_00248;

		internal int _0024VB_0024ResumableLocal_read_00249;

		internal WebException _0024VB_0024ResumableLocal_ex_002410;

		internal HttpWebResponse _0024VB_0024ResumableLocal_httpResp_002411;

		internal Stream _0024VB_0024ResumableLocal_respStream_002412;

		internal StreamReader _0024VB_0024ResumableLocal_sr_002413;

		internal IOException _0024VB_0024ResumableLocal_ex_002414;

		internal UnauthorizedAccessException _0024VB_0024ResumableLocal_ex_002415;

		internal Exception _0024VB_0024ResumableLocal_ex_002416;

		internal ConfiguredTaskAwaitable<WebResponse>.ConfiguredTaskAwaiter _0024A0;

		internal ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter _0024A1;

		internal ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _0024A2;

		internal static VB_0024StateMachine_3_Download dMMsPHwHx4q8cZjyjtZ3;

		public VB_0024StateMachine_3_Download()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 6;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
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

		[CompilerGenerated]
		internal void MoveNext()
		{
			int num = 3;
			BunnyUploadResult result2 = default;
			int num4 = default;
			int num47 = default;
			bool flag8 = default;
			bool flag7 = default;
			int num7 = default;
			ConfiguredTaskAwaitable<WebResponse> configuredTaskAwaitable3 = default;
			ConfiguredTaskAwaitable<WebResponse>.ConfiguredTaskAwaiter awaiter = default;
			bool flag4 = default;
			int num19 = default;
			int num16 = default;
			bool flag3 = default;
			int num12 = default;
			ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter awaiter3 = default;
			ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter2 = default;
			ConfiguredTaskAwaitable<int> configuredTaskAwaitable = default;
			ConfiguredTaskAwaitable configuredTaskAwaitable2 = default;
			bool flag = default;
			int num15 = default;
			int num18 = default;
			int num20 = default;
			int num23 = default;
			bool flag5 = default;
			int num34 = default;
			int num31 = default;
			int num28 = default;
			int num30 = default;
			int num33 = default;
			int num36 = default;
			int num39 = default;
			int num41 = default;
			int num49 = default;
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
								goto case 3;
							}
							_0024Builder.SetResult(result2);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
							{
								num3 = 1;
							}
							continue;
						case 3:
							num4 = _0024State;
							num3 = 2;
							continue;
						case 0:
							break;
						case 1:
							return;
						case 2:
							try
							{
								int num5;
								if ((uint)(num4 - -4) <= 1u)
								{
									num5 = 6;
									goto IL_00c7;
								}
								goto IL_0199;
								IL_040b:
								_0024VB_0024ResumableLocal_fileUrl_00240 = cckq8MTun0irHSrOWEwS.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B1E38 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), clsSYS_VAR.SYS_BunnyCDN_PullZone, clsSYS_VAR.SYS_BunnyCDN_RootPath, _0024VB_0024Local_serverPath, cckq8MTun0irHSrOWEwS.GncTu09caSn);
								num5 = 22;
								goto IL_00c7;
								IL_00c7:
								while (true)
								{
									int num46;
									switch (num5)
									{
									default:
										switch (num47)
										{
										case 1012:
											break;
										default:
											goto end_IL_00c7;
										case 32:
											_0024VB_0024ResumableLocal_result_00241.Status = clsSYS_TYPE.ENUM_DownloadFile_Status.False;
											num5 = 17;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
											{
												num5 = 6;
											}
											continue;
										}
										goto IL_00c3;
									case 21:
										break;
									case 5:
									case 20:
										goto IL_0199;
									case 9:
										if (!flag8)
										{
											num5 = 12;
											continue;
										}
										goto case 4;
									case 2:
										_0024VB_0024ResumableLocal_result_00241.ErrorMessage = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x87066A0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8);
										num5 = 23;
										continue;
									case 15:
										flag8 = jib1rxTHkvn5Wp73CXKY.DwUTAOlWLtI(_0024VB_0024ResumableLocal_fileUrl_00240, jib1rxTHkvn5Wp73CXKY.dA3TH3bjJMM);
										num46 = 9;
										goto IL_00bf;
									case 1:
									case 6:
									case 7:
									case 13:
									case 18:
										num5 = 11;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
										{
											num5 = 11;
										}
										continue;
									case 22:
										_0024VB_0024ResumableLocal_result_00241 = new BunnyUploadResult();
										num5 = 22;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
										{
											num5 = 15;
										}
										continue;
									case 16:
										if (!flag7)
										{
											num5 = 13;
											continue;
										}
										goto case 3;
									case 4:
										_0024VB_0024ResumableLocal_result_00241.IsSuccess = false;
										num46 = 32;
										goto IL_00bf;
									case 19:
										_0024VB_0024ResumableLocal_result_00241.Status = clsSYS_TYPE.ENUM_DownloadFile_Status.False;
										num5 = 11;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
										{
											num5 = 2;
										}
										continue;
									case 3:
										_0024VB_0024ResumableLocal_result_00241.IsSuccess = false;
										num5 = 19;
										continue;
									case 17:
										_0024VB_0024ResumableLocal_result_00241.ErrorMessage = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8C061 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477);
										num5 = 24;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
										{
											num5 = 30;
										}
										continue;
									case 23:
										result2 = _0024VB_0024ResumableLocal_result_00241;
										num46 = 21;
										goto IL_00bf;
									case 0:
									case 8:
										goto IL_040b;
									case 12:
									case 14:
										flag7 = jib1rxTHkvn5Wp73CXKY.DwUTAOlWLtI(_0024VB_0024Local_localSavePath, jib1rxTHkvn5Wp73CXKY.dA3TH3bjJMM);
										num5 = 16;
										continue;
									case 24:
										result2 = _0024VB_0024ResumableLocal_result_00241;
										num5 = 10;
										continue;
									case 10:
										break;
									case 11:
										{
											try
											{
												int num6;
												int num8;
												switch (num4)
												{
												default:
													num6 = 21;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b != 0)
													{
														num6 = 1;
													}
													goto IL_0503;
												case -3:
													num4 = (_0024State = -1);
													num6 = 28;
													goto IL_0503;
												case 0:
													goto IL_0760;
												case -4:
												case 1:
												case 2:
													goto IL_085f;
												case -2:
												case -1:
													goto IL_08d5;
													IL_04fb:
													num7 = num8;
													goto IL_04ff;
													IL_0503:
													while (true)
													{
														switch (num6)
														{
														case 2:
															return;
														case 28:
															return;
														case 6:
															configuredTaskAwaitable3 = nhZ5nyTuPWRe2q0FeZ1d.DwUTAOlWLtI(_0024VB_0024ResumableLocal_request_00243, nhZ5nyTuPWRe2q0FeZ1d.NhfTuSqU6EV).ConfigureAwait(continueOnCapturedContext: false);
															num6 = 0;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
															{
																num6 = 25;
															}
															continue;
														case 18:
														case 30:
															goto end_IL_0503;
														case 9:
															tSh1QYTuc1L9h61nQWWZ.DwUTAOlWLtI(_0024VB_0024ResumableLocal_request_00243, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E416F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), tSh1QYTuc1L9h61nQWWZ.RRwTuEVujXH);
															num6 = 4;
															continue;
														case 24:
															if (awaiter.IsCompleted)
															{
																num6 = 19;
																continue;
															}
															goto case 33;
														case 14:
															_0024VB_0024ResumableLocal_result_00241.IsSuccess = true;
															num8 = 39;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
															{
																num8 = 41;
															}
															goto IL_04fb;
														case 21:
															awaiter = _0024A0;
															num6 = 0;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
															{
																num6 = 12;
															}
															continue;
														case 20:
															F5RqkrTua4VHVxJ6F2Ct.DwUTAOlWLtI(_0024VB_0024ResumableLocal_request_00243, 60000, F5RqkrTua4VHVxJ6F2Ct.eCfTueyEPEu);
															num6 = 6;
															continue;
														case 3:
															if (!flag4)
															{
																num6 = 5;
																continue;
															}
															goto case 16;
														case 13:
														case 19:
														case 29:
															goto IL_0723;
														case 11:
														case 23:
															goto IL_0760;
														case 33:
															num4 = (_0024State = 0);
															num6 = 0;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
															{
																num6 = 25;
															}
															continue;
														case 0:
															_0024A0 = awaiter;
															num6 = 26;
															continue;
														case 25:
															awaiter = configuredTaskAwaitable3.GetAwaiter();
															num6 = 24;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
															{
																num6 = 29;
															}
															continue;
														case 16:
															c0deAGT51CIG1Ss2mObL.DwUTAOlWLtI(_0024VB_0024ResumableLocal_dir_00242, c0deAGT51CIG1Ss2mObL.wGJT5Z7CSBv);
															num6 = 31;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
															{
																num6 = 17;
															}
															continue;
														case 7:
														case 22:
															goto IL_085f;
														case 10:
															result2 = _0024VB_0024ResumableLocal_result_00241;
															num8 = 27;
															goto IL_04fb;
														case 17:
															flag4 = !jib1rxTHkvn5Wp73CXKY.DwUTAOlWLtI(_0024VB_0024ResumableLocal_dir_00242, jib1rxTHkvn5Wp73CXKY.dA3TH3bjJMM);
															num8 = 3;
															goto IL_04fb;
														case 1:
														case 8:
														case 15:
															goto IL_08d5;
														case 32:
															try
															{
																int num9;
																if (num4 != -4)
																{
																	num9 = 3;
																	goto IL_091c;
																}
																goto IL_09e1;
																IL_09e1:
																num9 = 5;
																goto IL_091c;
																IL_091c:
																while (true)
																{
																	switch (num9)
																	{
																	default:
																		if (num19 != 15)
																		{
																			if (num19 == 995)
																			{
																				goto IL_0918;
																			}
																			goto case 1;
																		}
																		_0024VB_0024ResumableLocal_respStream_00245 = YDn0ggTCo1AvTP5LVmn1.DwUTAOlWLtI(_0024VB_0024ResumableLocal_response_00244, YDn0ggTCo1AvTP5LVmn1.drmTCIRYO3I);
																		num9 = 7;
																		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
																		{
																			num9 = 2;
																		}
																		continue;
																	case 0:
																	case 2:
																		_0024VB_0024ResumableLocal_result_00241.StatusCode = (int)VSXfZiTuzRZorHcsX3nu.DwUTAOlWLtI(_0024VB_0024ResumableLocal_response_00244, VSXfZiTuzRZorHcsX3nu.Ko1TCAtPr4w);
																		num19 = 15;
																		goto IL_0918;
																	case 6:
																	case 7:
																		break;
																	case 1:
																	case 3:
																		if ((uint)(num4 - 1) <= 1u)
																		{
																			break;
																		}
																		num9 = 1;
																		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
																		{
																			num9 = 0;
																		}
																		continue;
																	case 5:
																		try
																		{
																			int num10;
																			if (num4 != -4)
																			{
																				num10 = 2;
																				goto IL_0a3b;
																			}
																			goto IL_0af4;
																			IL_0af4:
																			num10 = 6;
																			goto IL_0a3b;
																			IL_0a3b:
																			while (true)
																			{
																				switch (num10)
																				{
																				default:
																					if (num16 == 22)
																					{
																						break;
																					}
																					if (num16 == 1002)
																					{
																						goto IL_0a37;
																					}
																					goto case 5;
																				case 9:
																					_0024VB_0024ResumableLocal_result_00241.ErrorMessage = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x15401463 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566);
																					num10 = 4;
																					continue;
																				case 0:
																				case 11:
																					_0024VB_0024ResumableLocal_fs_00246 = new FileStream(_0024VB_0024Local_localSavePath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true);
																					num16 = 22;
																					goto IL_0a37;
																				case 7:
																				case 13:
																					break;
																				case 2:
																				case 10:
																					if ((uint)(num4 - 1) <= 1u)
																					{
																						num10 = 13;
																						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
																						{
																							num10 = 13;
																						}
																						continue;
																					}
																					goto case 8;
																				case 12:
																					_0024VB_0024ResumableLocal_result_00241.IsSuccess = false;
																					num10 = 22;
																					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
																					{
																						num10 = 9;
																					}
																					continue;
																				case 4:
																					result2 = _0024VB_0024ResumableLocal_result_00241;
																					num10 = 9;
																					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
																					{
																						num10 = 1;
																					}
																					continue;
																				case 8:
																				case 14:
																					flag3 = _0024VB_0024ResumableLocal_respStream_00245 == null;
																					num10 = 5;
																					continue;
																				case 6:
																					checked
																					{
																						try
																						{
																							int num11;
																							if (num4 != -4)
																							{
																								num11 = 8;
																								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
																								{
																									num11 = 10;
																								}
																								goto IL_0c6a;
																							}
																							goto IL_0f0d;
																							IL_0c62:
																							int num13;
																							num12 = num13;
																							goto IL_0c66;
																							IL_0f0d:
																							num4 = (_0024State = -1);
																							num13 = 58;
																							goto IL_0c62;
																							IL_0c6a:
																							while (true)
																							{
																								switch (num11)
																								{
																								case 23:
																									return;
																								case 32:
																									return;
																								default:
																									if (num12 == 58)
																									{
																										return;
																									}
																									if (num12 == 1038)
																									{
																										goto IL_0c66;
																									}
																									goto case 50;
																								case 17:
																								case 26:
																									num4 = (_0024State = -1);
																									num11 = 39;
																									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
																									{
																										num11 = 13;
																									}
																									continue;
																								case 13:
																									awaiter3 = _0024A1;
																									num11 = 41;
																									continue;
																								case 29:
																									awaiter2 = default;
																									num11 = 22;
																									continue;
																								case 49:
																									_0024A2 = default;
																									num11 = 32;
																									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
																									{
																										num11 = 14;
																									}
																									continue;
																								case 37:
																									break;
																								case 4:
																									awaiter2 = _0024A2;
																									num11 = 49;
																									continue;
																								case 16:
																									awaiter3 = configuredTaskAwaitable.GetAwaiter();
																									num11 = 33;
																									continue;
																								case 0:
																								case 46:
																									num4 = (_0024State = -1);
																									num11 = 4;
																									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
																									{
																										num11 = 6;
																									}
																									continue;
																								case 15:
																								case 30:
																								case 36:
																									_0024VB_0024ResumableLocal_buffer_00247 = new byte[81920];
																									num11 = 18;
																									continue;
																								case 45:
																								case 47:
																									if (num4 == 2)
																									{
																										goto case 0;
																									}
																									goto IL_0ef4;
																								case 20:
																								case 44:
																									goto IL_0f0d;
																								case 24:
																								case 25:
																								case 39:
																								{
																									bool flag2 = true;
																									num11 = 15;
																									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
																									{
																										num11 = 3;
																									}
																									continue;
																								}
																								case 5:
																								case 21:
																								{
																									int result = awaiter3.GetResult();
																									awaiter3 = default;
																									_0024VB_0024ResumableLocal_read_00249 = result;
																									num11 = 6;
																									continue;
																								}
																								case 34:
																									_0024A2 = awaiter2;
																									num11 = 51;
																									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 != 0)
																									{
																										num11 = 38;
																									}
																									continue;
																								case 7:
																									configuredTaskAwaitable2 = eO87l8TuQIyGF5O9qVrq.DwUTAOlWLtI(vHg8WVTu6QRNmv6RfCVR.DwUTAOlWLtI(_0024VB_0024ResumableLocal_fs_00246, _0024VB_0024ResumableLocal_buffer_00247, 0, _0024VB_0024ResumableLocal_read_00249, vHg8WVTu6QRNmv6RfCVR.cXXTuORxpL4), false, eO87l8TuQIyGF5O9qVrq.fF4TuGUwi24);
																									num11 = 1;
																									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
																									{
																										num11 = 58;
																									}
																									continue;
																								case 1:
																									awaiter2 = configuredTaskAwaitable2.GetAwaiter();
																									num11 = 19;
																									continue;
																								case 22:
																									_0024VB_0024ResumableLocal_totalDownloaded_00248 += (ulong)_0024VB_0024ResumableLocal_read_00249;
																									num11 = 50;
																									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
																									{
																										num11 = 15;
																									}
																									continue;
																								case 41:
																									_0024A1 = default;
																									num11 = 21;
																									continue;
																								case 11:
																									if (flag)
																									{
																										num11 = 37;
																										continue;
																									}
																									goto case 7;
																								case 2:
																									_0024A1 = awaiter3;
																									num11 = 28;
																									continue;
																								case 28:
																								{
																									ref AsyncTaskMethodBuilder<BunnyUploadResult> reference3 = ref _0024Builder;
																									VB_0024StateMachine_3_Download stateMachine = this;
																									reference3.AwaitUnsafeOnCompleted(ref awaiter3, ref stateMachine);
																									num11 = 32;
																									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
																									{
																										num11 = 33;
																									}
																									continue;
																								}
																								case 12:
																								case 14:
																								case 43:
																									bvtF6xTulkNKEZD22bke.DwUTAOlWLtI(ref awaiter2, bvtF6xTulkNKEZD22bke.yoITuWNqahE);
																									num11 = 29;
																									continue;
																								case 6:
																									flag = _0024VB_0024ResumableLocal_read_00249 <= 0;
																									num11 = 11;
																									continue;
																								case 18:
																									_0024VB_0024ResumableLocal_totalDownloaded_00248 = 0uL;
																									num11 = 25;
																									continue;
																								case 38:
																								{
																									ref AsyncTaskMethodBuilder<BunnyUploadResult> reference2 = ref _0024Builder;
																									VB_0024StateMachine_3_Download stateMachine = this;
																									reference2.AwaitUnsafeOnCompleted(ref awaiter2, ref stateMachine);
																									num11 = 23;
																									continue;
																								}
																								case 33:
																									if (awaiter3.IsCompleted)
																									{
																										goto case 5;
																									}
																									goto IL_11a8;
																								case 27:
																									num4 = (_0024State = 1);
																									num11 = 2;
																									continue;
																								case 42:
																									if (_0024VB_0024Local_progressCallback == null)
																									{
																										goto case 24;
																									}
																									goto IL_11e1;
																								case 9:
																								case 48:
																									_0024VB_0024Local_progressCallback(_0024VB_0024ResumableLocal_totalDownloaded_00248);
																									num11 = 24;
																									continue;
																								case 3:
																								case 35:
																									configuredTaskAwaitable = qxvEseTuL0PLGrEPPo6V.DwUTAOlWLtI(_0024VB_0024ResumableLocal_respStream_00245, _0024VB_0024ResumableLocal_buffer_00247, 0, _0024VB_0024ResumableLocal_buffer_00247.Length, qxvEseTuL0PLGrEPPo6V.TeWTuXaSsyu).ConfigureAwait(continueOnCapturedContext: false);
																									num11 = 16;
																									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
																									{
																										num11 = 28;
																									}
																									continue;
																								case 10:
																								case 40:
																									if (num4 == 1)
																									{
																										goto case 17;
																									}
																									num11 = 45;
																									continue;
																								case 19:
																									if (UTDaWPTuJZ5fLujFegYF.DwUTAOlWLtI(ref awaiter2, UTDaWPTuJZ5fLujFegYF.jioTuFjF9F6))
																									{
																										num11 = 43;
																										continue;
																									}
																									goto case 31;
																								case 31:
																									num4 = (_0024State = 2);
																									num11 = 34;
																									continue;
																								case 50:
																									_0024VB_0024ResumableLocal_result_00241.UploadedBytes = _0024VB_0024ResumableLocal_totalDownloaded_00248;
																									num11 = 42;
																									continue;
																								case 8:
																									break;
																								}
																								break;
																							}
																							goto end_IL_0c30;
																							IL_0c66:
																							num11 = num12;
																							goto IL_0c6a;
																							IL_0ef4:
																							num13 = 15;
																							goto IL_0c62;
																							IL_11a8:
																							num13 = 27;
																							goto IL_0c62;
																							IL_11e1:
																							num13 = 9;
																							goto IL_0c62;
																							end_IL_0c30:;
																						}
																						finally
																						{
																							if (num4 < 0)
																							{
																								int num14 = 4;
																								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
																								{
																									num14 = 1;
																								}
																								while (true)
																								{
																									switch (num14)
																									{
																									default:
																										if (num15 == 991)
																										{
																											num14 = num15;
																											continue;
																										}
																										break;
																									case 2:
																										break;
																									case 1:
																										if (_0024VB_0024ResumableLocal_fs_00246 == null)
																										{
																											break;
																										}
																										num14 = 0;
																										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
																										{
																											num14 = 0;
																										}
																										continue;
																									case 0:
																										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(_0024VB_0024ResumableLocal_fs_00246, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
																										num14 = 2;
																										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
																										{
																											num14 = 0;
																										}
																										continue;
																									case 3:
																										break;
																									}
																									break;
																								}
																							}
																						}
																						goto end_IL_091c;
																					}
																				case 5:
																					if (!flag3)
																					{
																						num10 = 0;
																						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
																						{
																							num10 = 17;
																						}
																						continue;
																					}
																					goto case 12;
																				case 1:
																					goto end_IL_0a3b;
																				case 3:
																					goto end_IL_091c;
																					IL_0a37:
																					num10 = num16;
																					continue;
																				}
																				goto IL_0af4;
																				continue;
																				end_IL_0a3b:
																				break;
																			}
																		}
																		finally
																		{
																			if (num4 < 0)
																			{
																				int num17 = 7;
																				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
																				{
																					num17 = 1;
																				}
																				while (true)
																				{
																					switch (num17)
																					{
																					default:
																						if (num18 == 991)
																						{
																							num17 = num18;
																							continue;
																						}
																						goto case 0;
																					case 0:
																						cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(_0024VB_0024ResumableLocal_respStream_00245, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
																						num17 = 3;
																						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
																						{
																							num17 = 6;
																						}
																						continue;
																					case 1:
																						if (_0024VB_0024ResumableLocal_respStream_00245 != null)
																						{
																							num17 = 0;
																							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
																							{
																								num17 = 2;
																							}
																							continue;
																						}
																						break;
																					case 3:
																						break;
																					case 2:
																						break;
																					}
																					break;
																				}
																			}
																		}
																		goto end_IL_04b1;
																	case 4:
																		goto end_IL_091c;
																		IL_0918:
																		num9 = num19;
																		continue;
																	}
																	goto IL_09e1;
																	continue;
																	end_IL_091c:
																	break;
																}
															}
															finally
															{
																if (num4 >= 0)
																{
																	num20 = 2;
																	goto IL_1539;
																}
																goto IL_15df;
																IL_157d:
																cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(_0024VB_0024ResumableLocal_response_00244, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
																int num21 = 3;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
																{
																	num21 = 4;
																}
																goto IL_153d;
																IL_1539:
																num21 = num20;
																goto IL_153d;
																IL_153d:
																switch (num21)
																{
																case 0:
																	goto end_IL_1519;
																case 4:
																	goto end_IL_1519;
																case 1:
																	goto IL_157d;
																case 2:
																	goto end_IL_1519;
																case 3:
																	goto IL_15df;
																case 5:
																	goto end_IL_1519;
																}
																if (num20 == 993)
																{
																	goto IL_1539;
																}
																goto end_IL_1519;
																IL_15df:
																if (_0024VB_0024ResumableLocal_response_00244 == null)
																{
																	num21 = 4;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
																	{
																		num21 = 0;
																	}
																	goto IL_153d;
																}
																goto IL_157d;
																end_IL_1519:;
															}
															goto case 14;
														case 5:
														case 31:
															_0024VB_0024ResumableLocal_request_00243 = (HttpWebRequest)TPhfBBTx7krRjdwrUBBp.DwUTAOlWLtI(_0024VB_0024ResumableLocal_fileUrl_00240, TPhfBBTx7krRjdwrUBBp.FFfTxyjyXBo);
															num6 = 9;
															continue;
														case 4:
															UGyGybTuffGMuRulBDA2.DwUTAOlWLtI(_0024VB_0024ResumableLocal_request_00243, 60000, UGyGybTuffGMuRulBDA2.hHsTus7mXgl);
															num6 = 28;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
															{
																num6 = 20;
															}
															continue;
														case 12:
															_0024A0 = default;
															num6 = 13;
															continue;
														case 26:
														{
															ref AsyncTaskMethodBuilder<BunnyUploadResult> reference = ref _0024Builder;
															VB_0024StateMachine_3_Download stateMachine = this;
															reference.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
															num6 = 2;
															continue;
														}
														case 27:
															goto end_IL_04b1;
														}
														if (num7 != 41)
														{
															if (num7 == 1021)
															{
																goto IL_04ff;
															}
															goto IL_0723;
														}
														_0024VB_0024ResumableLocal_result_00241.Status = clsSYS_TYPE.ENUM_DownloadFile_Status.Done;
														num6 = 10;
														continue;
														IL_0723:
														WebResponse result3 = awaiter.GetResult();
														awaiter = default;
														_0024VB_0024ResumableLocal_response_00244 = (HttpWebResponse)result3;
														num6 = 28;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
														{
															num6 = 22;
														}
														continue;
														end_IL_0503:
														break;
													}
													goto case -3;
													IL_08d5:
													_0024VB_0024ResumableLocal_dir_00242 = soKFDCT5j8ojtNm6sblQ.DwUTAOlWLtI(_0024VB_0024Local_localSavePath, soKFDCT5j8ojtNm6sblQ.rWMT55v0djS);
													num8 = 17;
													goto IL_04fb;
													IL_085f:
													num6 = 32;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
													{
														num6 = 37;
													}
													goto IL_0503;
													IL_0760:
													num4 = (_0024State = -1);
													num6 = 35;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
													{
														num6 = 21;
													}
													goto IL_0503;
													IL_04ff:
													num6 = num7;
													goto IL_0503;
													end_IL_04b1:
													break;
												}
											}
											catch (WebException ex)
											{
												Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
												WebException ex2 = ex;
												int num22 = 1;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
												{
													num22 = 1;
												}
												while (true)
												{
													int num24;
													switch (num22)
													{
													default:
														if (num23 != 19)
														{
															if (num23 == 999)
															{
																goto IL_172c;
															}
															goto case 5;
														}
														_0024VB_0024ResumableLocal_httpResp_002411 = bu85IfTCTWbAsYJKyw3n.DwUTAOlWLtI(_0024VB_0024ResumableLocal_ex_002410, bu85IfTCTWbAsYJKyw3n.GMHTCwpmuVB) as HttpWebResponse;
														num24 = 9;
														goto IL_1728;
													case 3:
														num22 = 5;
														continue;
													case 9:
														flag5 = _0024VB_0024ResumableLocal_httpResp_002411 != null;
														num22 = 10;
														continue;
													case 6:
														_0024VB_0024ResumableLocal_result_00241.StatusCode = (int)VSXfZiTuzRZorHcsX3nu.DwUTAOlWLtI(_0024VB_0024ResumableLocal_httpResp_002411, VSXfZiTuzRZorHcsX3nu.Ko1TCAtPr4w);
														num22 = 3;
														continue;
													case 0:
														_0024VB_0024ResumableLocal_result_00241.Status = clsSYS_TYPE.ENUM_DownloadFile_Status.False;
														num22 = 2;
														continue;
													case 4:
														_0024VB_0024ResumableLocal_result_00241.IsSuccess = false;
														num22 = 6;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
														{
															num22 = 0;
														}
														continue;
													case 2:
														_0024VB_0024ResumableLocal_result_00241.ErrorMessage = lBOWnFTTac9OIJ0eBoAR.DwUTAOlWLtI(_0024VB_0024ResumableLocal_ex_002410, lBOWnFTTac9OIJ0eBoAR.jhsTTeGUl3h);
														num24 = 15;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
														{
															num24 = 19;
														}
														goto IL_1728;
													case 5:
														try
														{
															_0024VB_0024ResumableLocal_respStream_002412 = YDn0ggTCo1AvTP5LVmn1.DwUTAOlWLtI(_0024VB_0024ResumableLocal_httpResp_002411, YDn0ggTCo1AvTP5LVmn1.drmTCIRYO3I);
															int num25 = 4;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
															{
																num25 = 1;
															}
															while (true)
															{
																switch (num25)
																{
																default:
																	if (num34 == 989)
																	{
																		goto IL_18ba;
																	}
																	break;
																case 1:
																	try
																	{
																		bool flag6 = _0024VB_0024ResumableLocal_respStream_002412 != null;
																		int num26 = 3;
																		while (true)
																		{
																			switch (num26)
																			{
																			default:
																				if (num31 == 991)
																				{
																					num26 = num31;
																					continue;
																				}
																				break;
																			case 1:
																				_0024VB_0024ResumableLocal_sr_002413 = new StreamReader(_0024VB_0024ResumableLocal_respStream_002412, r1E9FaT9kmhfDtdipN26.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.YM6T93yQ9GQ));
																				num26 = 0;
																				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
																				{
																					num26 = 2;
																				}
																				continue;
																			case 2:
																				try
																				{
																					_0024VB_0024ResumableLocal_result_00241.ResponseBody = ugLA6NTIxh0jGJ0c4m5R.DwUTAOlWLtI(_0024VB_0024ResumableLocal_sr_002413, ugLA6NTIxh0jGJ0c4m5R.zWeTI4Tvyt6);
																					int num27 = 0;
																					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
																					{
																						num27 = 3;
																					}
																					while (true)
																					{
																						switch (num27)
																						{
																						default:
																							if (num28 == 988)
																							{
																								num27 = num28;
																								continue;
																							}
																							break;
																						case 0:
																							break;
																						}
																						break;
																					}
																				}
																				finally
																				{
																					int num29;
																					if (num4 >= 0)
																					{
																						num29 = 2;
																						goto IL_19fc;
																					}
																					goto IL_1a6b;
																					IL_1a3c:
																					cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(_0024VB_0024ResumableLocal_sr_002413, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
																					num29 = 3;
																					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
																					{
																						num29 = 0;
																					}
																					goto IL_19fc;
																					IL_19fc:
																					while (true)
																					{
																						switch (num29)
																						{
																						default:
																							if (num30 == 993)
																							{
																								num29 = num30;
																								continue;
																							}
																							break;
																						case 0:
																							break;
																						case 5:
																							break;
																						case 3:
																							goto IL_1a3c;
																						case 1:
																							goto IL_1a6b;
																						case 2:
																							break;
																						case 4:
																							break;
																						}
																						break;
																					}
																					goto end_IL_19d8;
																					IL_1a6b:
																					if (_0024VB_0024ResumableLocal_sr_002413 == null)
																					{
																						num29 = 5;
																						goto IL_19fc;
																					}
																					goto IL_1a3c;
																					end_IL_19d8:;
																				}
																				goto end_IL_1906;
																			case 3:
																				break;
																			case 0:
																				goto end_IL_1906;
																			}
																			if (flag6)
																			{
																				num26 = 2;
																				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
																				{
																					num26 = 1;
																				}
																				continue;
																			}
																			break;
																			continue;
																			end_IL_1906:
																			break;
																		}
																	}
																	finally
																	{
																		int num32;
																		if (num4 >= 0)
																		{
																			num32 = 1;
																			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
																			{
																				num32 = 9;
																			}
																			goto IL_1b4f;
																		}
																		goto IL_1bc9;
																		IL_1b4b:
																		num32 = num33;
																		goto IL_1b4f;
																		IL_1bc9:
																		if (_0024VB_0024ResumableLocal_respStream_002412 != null)
																		{
																			num33 = 2;
																			goto IL_1b4b;
																		}
																		goto end_IL_1b16;
																		IL_1b4f:
																		while (true)
																		{
																			switch (num32)
																			{
																			case 0:
																				goto end_IL_1b16;
																			case 2:
																				cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(_0024VB_0024ResumableLocal_respStream_002412, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
																				num32 = 0;
																				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
																				{
																					num32 = 3;
																				}
																				continue;
																			case 1:
																				goto end_IL_1b16;
																			case 4:
																				goto IL_1bc9;
																			case 3:
																				goto end_IL_1b16;
																			}
																			break;
																		}
																		if (num33 == 992)
																		{
																			goto IL_1b4b;
																		}
																		end_IL_1b16:;
																	}
																	break;
																case 0:
																	break;
																}
																break;
																IL_18ba:
																num25 = num34;
															}
														}
														catch (Exception ex3)
														{
															Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex3, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
															int num35 = 1;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
															{
																num35 = 0;
															}
															while (true)
															{
																switch (num35)
																{
																default:
																	if (num36 == 989)
																	{
																		num35 = num36;
																		continue;
																	}
																	break;
																case 1:
																	OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
																	num35 = 0;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
																	{
																		num35 = 2;
																	}
																	continue;
																case 0:
																	break;
																}
																break;
															}
														}
														goto case 7;
													case 1:
														_0024VB_0024ResumableLocal_ex_002410 = ex2;
														num22 = 9;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
														{
															num22 = 4;
														}
														continue;
													case 7:
														result2 = _0024VB_0024ResumableLocal_result_00241;
														num22 = 2;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
														{
															num22 = 8;
														}
														continue;
													case 8:
														OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
														num22 = 11;
														continue;
													case 10:
														if (flag5)
														{
															num22 = 6;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
															{
																num22 = 11;
															}
															continue;
														}
														goto case 7;
													case 11:
														break;
														IL_1728:
														num23 = num24;
														goto IL_172c;
														IL_172c:
														num22 = num23;
														continue;
													}
													break;
												}
											}
											catch (IOException ex4)
											{
												Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex4, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
												IOException ex5 = ex4;
												int num37 = 1;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
												{
													num37 = 12;
												}
												while (true)
												{
													int num38;
													switch (num37)
													{
													default:
														if (num39 != 13)
														{
															if (num39 == 993)
															{
																goto IL_1d77;
															}
															goto case 3;
														}
														_0024VB_0024ResumableLocal_result_00241.IsSuccess = false;
														num37 = 5;
														continue;
													case 3:
														_0024VB_0024ResumableLocal_result_00241.ErrorMessage = PyE7AgT5lI3ibLVq68YT.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E4005 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), lBOWnFTTac9OIJ0eBoAR.DwUTAOlWLtI(_0024VB_0024ResumableLocal_ex_002414, lBOWnFTTac9OIJ0eBoAR.jhsTTeGUl3h), PyE7AgT5lI3ibLVq68YT.uAVT5WDmEJX);
														num37 = 2;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
														{
															num37 = 3;
														}
														continue;
													case 0:
														OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
														num38 = 4;
														goto IL_1d73;
													case 5:
														_0024VB_0024ResumableLocal_result_00241.Status = clsSYS_TYPE.ENUM_DownloadFile_Status.False;
														num37 = 3;
														continue;
													case 2:
														result2 = _0024VB_0024ResumableLocal_result_00241;
														num37 = 0;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
														{
															num37 = 7;
														}
														continue;
													case 1:
														_0024VB_0024ResumableLocal_ex_002414 = ex5;
														num38 = 6;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
														{
															num38 = 13;
														}
														goto IL_1d73;
													case 4:
														break;
														IL_1d77:
														num37 = num39;
														continue;
														IL_1d73:
														num39 = num38;
														goto IL_1d77;
													}
													break;
												}
											}
											catch (UnauthorizedAccessException ex6)
											{
												Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex6, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
												UnauthorizedAccessException ex7 = ex6;
												int num40 = 4;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
												{
													num40 = 0;
												}
												while (true)
												{
													switch (num40)
													{
													default:
														if (num41 != 13)
														{
															if (num41 == 993)
															{
																goto IL_1ee9;
															}
															goto case 2;
														}
														_0024VB_0024ResumableLocal_result_00241.ErrorMessage = PyE7AgT5lI3ibLVq68YT.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0D14A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), lBOWnFTTac9OIJ0eBoAR.DwUTAOlWLtI(_0024VB_0024ResumableLocal_ex_002415, lBOWnFTTac9OIJ0eBoAR.jhsTTeGUl3h), PyE7AgT5lI3ibLVq68YT.uAVT5WDmEJX);
														num40 = 2;
														continue;
													case 0:
														_0024VB_0024ResumableLocal_ex_002415 = ex7;
														num40 = 4;
														continue;
													case 2:
														result2 = _0024VB_0024ResumableLocal_result_00241;
														num40 = 3;
														continue;
													case 5:
													{
														_0024VB_0024ResumableLocal_result_00241.Status = clsSYS_TYPE.ENUM_DownloadFile_Status.False;
														int num42 = 13;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
														{
															num42 = 12;
														}
														num41 = num42;
														goto IL_1ee9;
													}
													case 3:
														OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
														num40 = 1;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
														{
															num40 = 3;
														}
														continue;
													case 4:
														_0024VB_0024ResumableLocal_result_00241.IsSuccess = false;
														num40 = 5;
														continue;
													case 1:
														break;
														IL_1ee9:
														num40 = num41;
														continue;
													}
													break;
												}
											}
											catch (Exception ex8)
											{
												Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex8, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
												Exception ex9 = ex8;
												int num43 = 5;
												while (true)
												{
													IL_2033:
													int num44 = num43;
													while (true)
													{
														IL_2037:
														int num45 = num44;
														while (true)
														{
															switch (num45)
															{
															default:
																if (num44 != 13)
																{
																	if (num44 == 993)
																	{
																		goto IL_2037;
																	}
																	goto case 1;
																}
																_0024VB_0024ResumableLocal_result_00241.ErrorMessage = PyE7AgT5lI3ibLVq68YT.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F31C1D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), lBOWnFTTac9OIJ0eBoAR.DwUTAOlWLtI(_0024VB_0024ResumableLocal_ex_002416, lBOWnFTTac9OIJ0eBoAR.jhsTTeGUl3h), PyE7AgT5lI3ibLVq68YT.uAVT5WDmEJX);
																num45 = 12;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
																{
																	num45 = 1;
																}
																continue;
															case 5:
																_0024VB_0024ResumableLocal_ex_002416 = ex9;
																num45 = 3;
																continue;
															case 2:
																OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
																num45 = 0;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
																{
																	num45 = 7;
																}
																continue;
															case 1:
																result2 = _0024VB_0024ResumableLocal_result_00241;
																num45 = 2;
																continue;
															case 3:
																_0024VB_0024ResumableLocal_result_00241.IsSuccess = false;
																num45 = 4;
																continue;
															case 4:
																_0024VB_0024ResumableLocal_result_00241.Status = clsSYS_TYPE.ENUM_DownloadFile_Status.False;
																num43 = 9;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
																{
																	num43 = 13;
																}
																break;
															case 0:
																goto end_IL_203b;
															}
															goto IL_2033;
															continue;
															end_IL_203b:
															break;
														}
														break;
													}
													break;
												}
											}
											break;
										}
										IL_00c3:
										num5 = num47;
										continue;
										IL_00bf:
										num47 = num46;
										goto IL_00c3;
										end_IL_00c7:
										break;
									}
									break;
								}
								goto end_IL_00a0;
								IL_0199:
								if ((uint)num4 <= 2u)
								{
									num5 = 7;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
									{
										num5 = 10;
									}
									goto IL_00c7;
								}
								goto IL_040b;
								end_IL_00a0:;
							}
							catch (Exception ex10)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex10, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception exception = ex10;
								int num48 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
								{
									num48 = 2;
								}
								while (true)
								{
									switch (num48)
									{
									default:
										if (num49 == 10)
										{
											return;
										}
										if (num49 == 990)
										{
											goto IL_21a9;
										}
										goto case 0;
									case 0:
										_0024State = -2;
										num48 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
										{
											num48 = 4;
										}
										break;
									case 1:
										_0024Builder.SetException(exception);
										num48 = 2;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
										{
											num48 = 6;
										}
										break;
									case 2:
										{
											OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
											num49 = 10;
											goto IL_21a9;
										}
										IL_21a9:
										num48 = num49;
										break;
									}
								}
							}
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
				num4 = (_0024State = -2);
				num = 10;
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

		static VB_0024StateMachine_3_Download()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool IsSLrDwH4DHv1QHBWP0O()
		{
			return dMMsPHwHx4q8cZjyjtZ3 == null;
		}

		internal static VB_0024StateMachine_3_Download daTTa2wH75NSvK6iBE0O()
		{
			return dMMsPHwHx4q8cZjyjtZ3;
		}
	}

	private static KCS_Bunny_Service aLtyA0TG1OMtrZeqX6ux;

	public KCS_Bunny_Service()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 5;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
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

	[DebuggerStepThrough]
	[AsyncStateMachine(typeof(VB_0024StateMachine_2_Upload))]
	public static Task<BunnyUploadResult> Upload(string localFile, string serverPath, Action<ulong> progressCallback)
	{
		int num = 6;
		VB_0024StateMachine_2_Upload stateMachine = default;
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
							goto case 2;
						}
						stateMachine._0024VB_0024Local_localFile = localFile;
						num = 4;
						break;
					case 0:
						stateMachine._0024Builder = AsyncTaskMethodBuilder<BunnyUploadResult>.Create();
						num3 = 2;
						continue;
					case 5:
						stateMachine._0024State = -1;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						return stateMachine._0024Builder.Task;
					case 2:
						stateMachine._0024Builder.Start(ref stateMachine);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
						{
							num3 = 6;
						}
						continue;
					case 4:
						stateMachine._0024VB_0024Local_serverPath = serverPath;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
						{
							num3 = 1;
						}
						continue;
					case 6:
						stateMachine = new VB_0024StateMachine_2_Upload();
						num = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
						{
							num = 2;
						}
						break;
					case 1:
						stateMachine._0024VB_0024Local_progressCallback = progressCallback;
						num3 = 5;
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

	[AsyncStateMachine(typeof(VB_0024StateMachine_3_Download))]
	[DebuggerStepThrough]
	public static Task<BunnyUploadResult> Download(string serverPath, string localSavePath, Action<ulong> progressCallback)
	{
		int num = 3;
		VB_0024StateMachine_3_Download stateMachine = default;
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
							goto case 0;
						}
						stateMachine._0024State = -1;
						num3 = 4;
						continue;
					case 0:
						stateMachine._0024VB_0024Local_localSavePath = localSavePath;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
						{
							num3 = 1;
						}
						continue;
					case 2:
						stateMachine._0024VB_0024Local_serverPath = serverPath;
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						break;
					case 4:
						stateMachine._0024Builder = AsyncTaskMethodBuilder<BunnyUploadResult>.Create();
						num3 = 5;
						continue;
					case 6:
						return stateMachine._0024Builder.Task;
					case 3:
						stateMachine = new VB_0024StateMachine_3_Download();
						num3 = 2;
						continue;
					case 5:
						stateMachine._0024Builder.Start(ref stateMachine);
						num3 = 6;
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
			stateMachine._0024VB_0024Local_progressCallback = progressCallback;
			num = 13;
		}
	}

	public static string Get_ServerName(string file_name)
	{
		int num = 1;
		string result = default;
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
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 2:
					return result;
				case 1:
					result = RKdOZBToakspGZsiXJmG.DwUTAOlWLtI(molKCS_Ext_Datetime.KCS_TimeToFilename(zLCgpjT3tIDAdvpJ2efo.DwUTAOlWLtI(zLCgpjT3tIDAdvpJ2efo.hD4T3qCRSUb)), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6888E9FE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), lsm2qAT9HUBCb9G1ZCGa.DwUTAOlWLtI(ImnYyjxtU3yoMpU8QWa.LyPxQWwYdT(TcaGjFTyoMyInP3QmQsZ.DwUTAOlWLtI(file_name, TcaGjFTyoMyInP3QmQsZ.GyNTyIcfiDb)), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C68683 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C693C7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), lsm2qAT9HUBCb9G1ZCGa.udGT9NMFFLo), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E95545 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), RKdOZBToakspGZsiXJmG.cquToeT8itu);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
					{
						num2 = 7;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	static KCS_Bunny_Service()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool d50dNNTGZUtStKEXUCNO()
	{
		return aLtyA0TG1OMtrZeqX6ux == null;
	}

	internal static KCS_Bunny_Service meFKX2TGx3CAolUd3rtv()
	{
		return aLtyA0TG1OMtrZeqX6ux;
	}
}
