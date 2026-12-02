using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;

namespace kcs_project_manager;

public class SmartFolderWatcher : IDisposable
{
	public delegate void File_ChangedEventHandler(string fullPath);

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private File_ChangedEventHandler File_ChangedEvent;

	private FileSystemWatcher _watcher;

	private Dictionary<string, DateTime> _pending;

	private object _lockObj;

	private Timer _timer;

	private int _debounceMs;

	private HashSet<string> _allowedExt;

	private static SmartFolderWatcher QpIB7VwUyj9maPpl5aAs;

	public event File_ChangedEventHandler File_Changed
	{
		[CompilerGenerated]
		add
		{
			int num = 4;
			File_ChangedEventHandler file_ChangedEventHandler2 = default;
			File_ChangedEventHandler file_ChangedEventHandler = default;
			File_ChangedEventHandler value2 = default;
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
							}
							else if ((object)file_ChangedEventHandler2 == file_ChangedEventHandler)
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
								{
									num3 = 3;
								}
								continue;
							}
							goto case 3;
						case 0:
							return;
						case 1:
							break;
						case 4:
							file_ChangedEventHandler2 = File_ChangedEvent;
							num3 = 3;
							continue;
						case 2:
							value2 = (File_ChangedEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(file_ChangedEventHandler, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
							{
								num3 = 1;
							}
							continue;
						case 3:
							file_ChangedEventHandler = file_ChangedEventHandler2;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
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
				file_ChangedEventHandler2 = Interlocked.CompareExchange(ref File_ChangedEvent, value2, file_ChangedEventHandler);
				num = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
				{
					num = 11;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 1;
			File_ChangedEventHandler file_ChangedEventHandler2 = default;
			File_ChangedEventHandler file_ChangedEventHandler = default;
			File_ChangedEventHandler value2 = default;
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
							if ((object)file_ChangedEventHandler2 == file_ChangedEventHandler)
							{
								num3 = 4;
								continue;
							}
							goto case 0;
						case 4:
							return;
						case 2:
							break;
						case 0:
							file_ChangedEventHandler = file_ChangedEventHandler2;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
							{
								num3 = 3;
							}
							continue;
						case 1:
							file_ChangedEventHandler2 = File_ChangedEvent;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
							{
								num3 = 0;
							}
							continue;
						case 3:
							value2 = (File_ChangedEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(file_ChangedEventHandler, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
							{
								num3 = 7;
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
				file_ChangedEventHandler2 = Interlocked.CompareExchange(ref File_ChangedEvent, value2, file_ChangedEventHandler);
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
				{
					num = 4;
				}
			}
		}
	}

	public SmartFolderWatcher(string folderPath, bool includeSub = true, int debounceMs = 800, IEnumerable<string> allowedExtensions = null)
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 6;
		int num3 = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			int num2;
			switch (num)
			{
			default:
				if (num3 != 25)
				{
					if (num3 == 1005)
					{
						goto IL_003a;
					}
					goto case 4;
				}
				_debounceMs = UevjH0TI84H6BArDKHyJ.DwUTAOlWLtI(200, debounceMs, UevjH0TI84H6BArDKHyJ.eYjTIUITVt4);
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
				{
					num = 16;
				}
				break;
			case 8:
				_allowedExt = new HashSet<string>(allowedExtensions.Select([SpecialName] (string e) =>
				{
					int num4 = 1;
					string result = default;
					while (true)
					{
						int num5 = num4;
						while (true)
						{
							switch (num5)
							{
							default:
								if (num4 == 990)
								{
									goto end_IL_0014;
								}
								goto case 0;
							case 0:
							case 2:
								return result;
							case 1:
								result = zdTssafNT6(e);
								num5 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
								{
									num5 = 5;
								}
								break;
							}
							continue;
							end_IL_0014:
							break;
						}
					}
				}), NXeDKdTDP01mNjWXJgkC.DwUTAOlWLtI(NXeDKdTDP01mNjWXJgkC.FQLTDScQ0yn));
				num = 5;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
				{
					num = 12;
				}
				break;
			case 3:
				IqjVW3TRhjaxXUNTQEsT.DwUTAOlWLtI(_watcher, I6TsmqumJs, IqjVW3TRhjaxXUNTQEsT.DYnTR9MqhjT);
				num = 15;
				break;
			case 5:
				kuHbdDTRogUE96pMeATm.DwUTAOlWLtI(_watcher, TirsYIBGSg, kuHbdDTRogUE96pMeATm.X2MTRI6d5ov);
				num = 3;
				break;
			case 6:
				_pending = new Dictionary<string, DateTime>(NXeDKdTDP01mNjWXJgkC.DwUTAOlWLtI(NXeDKdTDP01mNjWXJgkC.FQLTDScQ0yn));
				num = 16;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
				{
					num = 4;
				}
				break;
			case 12:
				_watcher = new FileSystemWatcher(folderPath);
				num2 = 14;
				goto IL_0036;
			case 0:
				dkDYlGT3ljOe6jf8iXt6.DwUTAOlWLtI(_watcher, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-812417464 ^ -213352870 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), dkDYlGT3ljOe6jf8iXt6.Dk6T3W6ysaD);
				num = 17;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
				{
					num = 17;
				}
				break;
			case 16:
				flag2 = allowedExtensions != null;
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
				{
					num = 13;
				}
				break;
			case 2:
				if (!flag)
				{
					num2 = 25;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
					{
						num2 = 18;
					}
					goto IL_0036;
				}
				goto case 10;
			case 14:
				STfBOlTDzXeYU0MGCu6y.DwUTAOlWLtI(_watcher, includeSub, STfBOlTDzXeYU0MGCu6y.K4mTRAKPAst);
				num = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
				{
					num = 9;
				}
				break;
			case 10:
				throw new Exception(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA1E8AF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379));
			case 13:
				if (flag2)
				{
					num2 = 8;
					goto IL_0036;
				}
				goto case 12;
			case 7:
				pJJ3VMT3ztbPZsCq45Jy.DwUTAOlWLtI(_watcher, TirsYIBGSg, pJJ3VMT3ztbPZsCq45Jy.S8hTuAe1U1l);
				num = 5;
				break;
			case 4:
				_lockObj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(new object(), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
				num = 6;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
				{
					num = 1;
				}
				break;
			case 1:
				flag = !FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(folderPath, FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep);
				num = 2;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
				{
					num = 0;
				}
				break;
			case 15:
				_timer = new Timer(MnistgmdDY, null, -1, -1);
				num = 21;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
				{
					num = 11;
				}
				break;
			case 9:
				C1pCryTRTtusLS2NgCB1.DwUTAOlWLtI(_watcher, 65536, C1pCryTRTtusLS2NgCB1.E05TRwMMUOQ);
				num = 17;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
				{
					num = 7;
				}
				break;
			case 11:
				return;
			case 17:
				{
					X7UqkiT3JlixTfhKGrGZ.DwUTAOlWLtI(_watcher, NotifyFilters.FileName | NotifyFilters.Size | NotifyFilters.LastWrite, X7UqkiT3JlixTfhKGrGZ.fG5T3FMrJT7);
					num = 9;
					break;
				}
				IL_0036:
				num3 = num2;
				goto IL_003a;
				IL_003a:
				num = num3;
				break;
			}
		}
	}

	public void Start()
	{
		int num = 2;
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
					goto case 2;
				case 2:
					yvxaa8T3P1mmFHYegOxm.DwUTAOlWLtI(_watcher, true, yvxaa8T3P1mmFHYegOxm.a5tT3SKF7dD);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
					{
						num2 = 1;
					}
					break;
				case 0:
					return;
				case 1:
					pKKltpTRj4gnNvIJcoKZ.DwUTAOlWLtI(_timer, 500, 500, pKKltpTRj4gnNvIJcoKZ.gy1TR5PCBcN);
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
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

	public void Stop()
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
					pKKltpTRj4gnNvIJcoKZ.DwUTAOlWLtI(_timer, -1, -1, pKKltpTRj4gnNvIJcoKZ.gy1TR5PCBcN);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
					{
						num2 = 2;
					}
					continue;
				case 1:
					yvxaa8T3P1mmFHYegOxm.DwUTAOlWLtI(_watcher, false, yvxaa8T3P1mmFHYegOxm.a5tT3SKF7dD);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
					{
						num2 = 0;
					}
					continue;
				case 2:
					return;
				}
				break;
			}
		}
		while (num == 990);
	}

	private void TirsYIBGSg(object P_0, FileSystemEventArgs P_1)
	{
		int num = 5;
		object lockObj = default;
		bool flag2 = default;
		int num5 = default;
		int num7 = default;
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
						if (num2 != 14)
						{
							if (num2 == 995)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						goto case 7;
					case 7:
						lockObj = _lockObj;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
						{
							num3 = 4;
						}
						break;
					case 2:
						try
						{
							bjWndKT9aj6c2T61YHWv.DwUTAOlWLtI(lockObj, ref flag2, bjWndKT9aj6c2T61YHWv.mMoT9ePggYd);
							int num4 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
							{
								num4 = 7;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num5 == 989)
									{
										num4 = num5;
										break;
									}
									return;
								case 0:
									_pending[d16aW7TuooqpCyq8KUeu.DwUTAOlWLtI(P_1, d16aW7TuooqpCyq8KUeu.fyaTuIAucD7)] = NMetgQTjTLmlTNlWC6pV.DwUTAOlWLtI(NMetgQTjTLmlTNlWC6pV.D7yTjw7Fou0);
									num4 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
									{
										num4 = 1;
									}
									break;
								case 1:
									return;
								}
							}
						}
						finally
						{
							if (flag2)
							{
								int num6 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
								{
									num6 = 1;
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
										WlcCYNT96voHxP85V5ci.DwUTAOlWLtI(lockObj, WlcCYNT96voHxP85V5ci.xsFT9OGhFIf);
										num6 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
										{
											num6 = 5;
										}
										continue;
									case 0:
										break;
									}
									break;
								}
							}
						}
					case 0:
						Xinrn1T9f5MeC9loaNkp.DwUTAOlWLtI(lockObj, Xinrn1T9f5MeC9loaNkp.NOIT9s0t2xu);
						num3 = 6;
						break;
					case 6:
						flag2 = false;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
						{
							num3 = 8;
						}
						break;
					case 1:
						return;
					case 4:
						if (flag)
						{
							return;
						}
						goto end_IL_0010;
					case 5:
						flag = xrBsffMGTy(d16aW7TuooqpCyq8KUeu.DwUTAOlWLtI(P_1, d16aW7TuooqpCyq8KUeu.fyaTuIAucD7));
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
						{
							num3 = 3;
						}
						break;
					case 3:
						return;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 14;
		}
	}

	private void I6TsmqumJs(object P_0, RenamedEventArgs P_1)
	{
		int num = 7;
		bool flag = default;
		object lockObj = default;
		bool flag2 = default;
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
						if (num2 != 14)
						{
							if (num2 == 995)
							{
								goto end_IL_0014;
							}
							goto case 5;
						}
						if (flag)
						{
							return;
						}
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
						{
							num3 = 4;
						}
						continue;
					case 1:
						return;
					case 3:
						return;
					case 0:
					case 4:
						lockObj = _lockObj;
						num3 = 6;
						continue;
					case 5:
						try
						{
							bjWndKT9aj6c2T61YHWv.DwUTAOlWLtI(lockObj, ref flag2, bjWndKT9aj6c2T61YHWv.mMoT9ePggYd);
							int num4 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
							{
								num4 = 0;
							}
							while (true)
							{
								switch (num4)
								{
								case 1:
									return;
								default:
									if (num5 != 989)
									{
										return;
									}
									num4 = num5;
									break;
								case 0:
									_pending[d16aW7TuooqpCyq8KUeu.DwUTAOlWLtI(P_1, d16aW7TuooqpCyq8KUeu.fyaTuIAucD7)] = NMetgQTjTLmlTNlWC6pV.DwUTAOlWLtI(NMetgQTjTLmlTNlWC6pV.D7yTjw7Fou0);
									num4 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
									{
										num4 = 5;
									}
									break;
								}
							}
						}
						finally
						{
							if (flag2)
							{
								int num6 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
								{
									num6 = 5;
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
										WlcCYNT96voHxP85V5ci.DwUTAOlWLtI(lockObj, WlcCYNT96voHxP85V5ci.xsFT9OGhFIf);
										num6 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
										{
											num6 = 0;
										}
										continue;
									case 0:
										break;
									}
									break;
								}
							}
						}
					case 7:
						break;
					case 2:
						flag2 = false;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
						{
							num3 = 5;
						}
						continue;
					case 6:
						Xinrn1T9f5MeC9loaNkp.DwUTAOlWLtI(lockObj, Xinrn1T9f5MeC9loaNkp.NOIT9s0t2xu);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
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
			flag = xrBsffMGTy(d16aW7TuooqpCyq8KUeu.DwUTAOlWLtI(P_1, d16aW7TuooqpCyq8KUeu.fyaTuIAucD7));
			num = 14;
		}
	}

	private void MnistgmdDY(object P_0)
	{
		int num = 1;
		List<string>.Enumerator enumerator3 = default;
		List<string> list = default;
		int num19 = default;
		File_ChangedEventHandler file_ChangedEventHandler = default;
		string current3 = default;
		bool flag5 = default;
		int num21 = default;
		bool flag = default;
		object lockObj = default;
		int num10 = default;
		List<string>.Enumerator enumerator = default;
		int num6 = default;
		string current = default;
		bool flag2 = default;
		int num9 = default;
		Dictionary<string, DateTime>.Enumerator enumerator2 = default;
		int num12 = default;
		TimeSpan timeSpan = default;
		DateTime dateTime = default;
		KeyValuePair<string, DateTime> current2 = default;
		bool flag3 = default;
		bool flag4 = default;
		int num14 = default;
		int num16 = default;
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
						if (num2 != 14)
						{
							goto end_IL_0014;
						}
						try
						{
							enumerator3 = list.GetEnumerator();
							int num17 = 3;
							while (true)
							{
								int num18;
								switch (num17)
								{
								case 2:
									return;
								default:
									if (num19 != 14)
									{
										if (num19 == 994)
										{
											goto IL_00e7;
										}
										goto case 6;
									}
									file_ChangedEventHandler(current3);
									num17 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
									{
										num17 = 0;
									}
									break;
								case 1:
									current3 = enumerator3.Current;
									num18 = 4;
									goto IL_00e3;
								case 6:
									if (file_ChangedEventHandler != null)
									{
										num18 = 14;
										goto IL_00e3;
									}
									goto case 0;
								case 5:
									if (!flag5)
									{
										num17 = 14;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
										{
											num17 = 2;
										}
										break;
									}
									goto case 1;
								case 0:
								case 3:
									flag5 = enumerator3.MoveNext();
									num17 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
									{
										num17 = 5;
									}
									break;
								case 4:
									{
										file_ChangedEventHandler = File_ChangedEvent;
										num17 = 6;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
										{
											num17 = 13;
										}
										break;
									}
									IL_00e7:
									num17 = num19;
									break;
									IL_00e3:
									num19 = num18;
									goto IL_00e7;
								}
							}
						}
						finally
						{
							((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
							int num20 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
							{
								num20 = 0;
							}
							while (true)
							{
								switch (num20)
								{
								default:
									if (num21 == 988)
									{
										num20 = num21;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
					case 7:
						flag = false;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
						{
							num3 = 7;
						}
						continue;
					case 3:
						return;
					case 6:
						break;
					case 1:
						list = new List<string>();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
						{
							num3 = 5;
						}
						continue;
					case 4:
						lockObj = _lockObj;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
						{
							num3 = 9;
						}
						continue;
					case 2:
						try
						{
							bjWndKT9aj6c2T61YHWv.DwUTAOlWLtI(lockObj, ref flag, bjWndKT9aj6c2T61YHWv.mMoT9ePggYd);
							int num4 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
							{
								num4 = 0;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num10 == 992)
									{
										num4 = num10;
										continue;
									}
									goto case 2;
								case 3:
									num4 = 4;
									continue;
								case 4:
									try
									{
										enumerator = list.GetEnumerator();
										int num5 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
										{
											num5 = 4;
										}
										while (true)
										{
											switch (num5)
											{
											default:
												if (num6 != 12)
												{
													if (num6 == 992)
													{
														goto IL_036a;
													}
													goto case 1;
												}
												goto end_IL_036e;
											case 2:
												current = enumerator.Current;
												num5 = 3;
												break;
											case 3:
												_pending.Remove(current);
												num5 = 4;
												break;
											case 1:
												if (!flag2)
												{
													int num7 = 11;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
													{
														num7 = 12;
													}
													num6 = num7;
													goto IL_036a;
												}
												goto case 2;
											case 0:
											case 4:
												{
													flag2 = enumerator.MoveNext();
													num5 = 1;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
													{
														num5 = 3;
													}
													break;
												}
												IL_036a:
												num5 = num6;
												break;
											}
											continue;
											end_IL_036e:
											break;
										}
									}
									finally
									{
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										int num8 = 3;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
										{
											num8 = 0;
										}
										while (true)
										{
											switch (num8)
											{
											default:
												if (num9 == 988)
												{
													num8 = num9;
													continue;
												}
												break;
											case 0:
												break;
											}
											break;
										}
									}
									break;
								case 0:
									num4 = 2;
									continue;
								case 2:
									try
									{
										enumerator2 = _pending.GetEnumerator();
										int num11 = 11;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
										{
											num11 = 8;
										}
										while (true)
										{
											switch (num11)
											{
											default:
												if (num12 != 16)
												{
													if (num12 == 996)
													{
														goto IL_050c;
													}
													goto case 7;
												}
												timeSpan = Rg0O3xTDugdaakuQvhB7.DwUTAOlWLtI(dateTime, current2.Value, Rg0O3xTDugdaakuQvhB7.COnTDCdMAnn);
												num11 = 0;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
												{
													num11 = 0;
												}
												continue;
											case 3:
												if (!flag3)
												{
													num11 = 2;
													continue;
												}
												goto case 7;
											case 6:
												if (!flag4)
												{
													num11 = 4;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
													{
														num11 = 13;
													}
													continue;
												}
												goto case 5;
											case 1:
											case 2:
											case 8:
												flag4 = enumerator2.MoveNext();
												num11 = 5;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
												{
													num11 = 6;
												}
												continue;
											case 7:
												list.Add(current2.Key);
												num11 = 1;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
												{
													num11 = 3;
												}
												continue;
											case 5:
												current2 = enumerator2.Current;
												num12 = 16;
												goto IL_050c;
											case 0:
												flag3 = F7anBQTRHd6VjVuOFPsW.DwUTAOlWLtI(ref timeSpan, F7anBQTRHd6VjVuOFPsW.S0pTRNHZUH0) >= (double)_debounceMs;
												num11 = 3;
												continue;
											case 4:
												break;
												IL_050c:
												num11 = num12;
												continue;
											}
											break;
										}
									}
									finally
									{
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										int num13 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
										{
											num13 = 5;
										}
										while (true)
										{
											switch (num13)
											{
											default:
												if (num14 == 988)
												{
													num13 = num14;
													continue;
												}
												break;
											case 0:
												break;
											}
											break;
										}
									}
									goto case 3;
								case 1:
									break;
								}
								break;
							}
						}
						finally
						{
							if (flag)
							{
								int num15 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
								{
									num15 = 0;
								}
								while (true)
								{
									switch (num15)
									{
									default:
										if (num16 == 989)
										{
											num15 = num16;
											continue;
										}
										break;
									case 0:
										break;
									case 1:
										goto end_IL_0730;
									}
									WlcCYNT96voHxP85V5ci.DwUTAOlWLtI(lockObj, WlcCYNT96voHxP85V5ci.xsFT9OGhFIf);
									num15 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
									{
										num15 = 1;
									}
									continue;
									end_IL_0730:
									break;
								}
							}
						}
						break;
					case 0:
						dateTime = NMetgQTjTLmlTNlWC6pV.DwUTAOlWLtI(NMetgQTjTLmlTNlWC6pV.D7yTjw7Fou0);
						num3 = 4;
						continue;
					case 5:
						Xinrn1T9f5MeC9loaNkp.DwUTAOlWLtI(lockObj, Xinrn1T9f5MeC9loaNkp.NOIT9s0t2xu);
						num3 = 7;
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
			while (num2 == 995);
			num = 14;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
			{
				num = 13;
			}
		}
	}

	private bool jI1sqG6Wxy(string P_0)
	{
		int num = 2;
		bool result = default;
		int num4 = default;
		FileStream fileStream = default;
		int num6 = default;
		int num8 = default;
		int num10 = default;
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
					goto case 1;
				case 0:
					return result;
				case 2:
					num2 = 7;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
					{
						num2 = 1;
					}
					break;
				case 1:
					try
					{
						bool flag = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(P_0, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						int num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num3 = 9;
						}
						while (true)
						{
							switch (num3)
							{
							default:
								if (num4 != 12)
								{
									if (num4 != 992)
									{
										break;
									}
									goto IL_009a;
								}
								goto case 0;
							case 0:
								fileStream = new FileStream(P_0, FileMode.Open, FileAccess.Read, FileShare.Read);
								num3 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
								{
									num3 = 1;
								}
								continue;
							case 4:
								goto end_IL_009e;
							case 2:
								result = false;
								num3 = 4;
								continue;
							case 3:
								if (!flag)
								{
									num4 = 12;
									goto IL_009a;
								}
								goto case 2;
							case 1:
								break;
								IL_009a:
								num3 = num4;
								continue;
							}
							try
							{
								result = true;
								int num5 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
								{
									num5 = 3;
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
							finally
							{
								int num7;
								if (fileStream == null)
								{
									num7 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
									{
										num7 = 0;
									}
									goto IL_01f8;
								}
								goto IL_022b;
								IL_01f8:
								while (true)
								{
									switch (num7)
									{
									default:
										if (num8 == 990)
										{
											goto IL_01f4;
										}
										goto end_IL_01f8;
									case 0:
										goto end_IL_01f8;
									case 2:
										break;
									case 1:
										goto end_IL_01f8;
									}
									goto IL_022b;
									IL_01f4:
									num7 = num8;
									continue;
									end_IL_01f8:
									break;
								}
								goto end_IL_01bf;
								IL_022b:
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(fileStream, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num7 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
								{
									num7 = 1;
								}
								goto IL_01f8;
								end_IL_01bf:;
							}
							break;
							continue;
							end_IL_009e:
							break;
						}
					}
					catch (Exception ex)
					{
						Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
						Exception ex2 = ex;
						int num9 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
						{
							num9 = 2;
						}
						while (true)
						{
							switch (num9)
							{
							default:
								if (num10 == 990)
								{
									num9 = num10;
									continue;
								}
								break;
							case 0:
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num9 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
								{
									num9 = 5;
								}
								continue;
							case 2:
								break;
							case 1:
								goto end_IL_0296;
							}
							result = false;
							num9 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
							{
								num9 = 0;
							}
							continue;
							end_IL_0296:
							break;
						}
					}
					goto case 0;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	private bool xrBsffMGTy(string P_0)
	{
		int num = 1;
		int num5 = default;
		bool result = default;
		bool flag7 = default;
		string text = default;
		bool flag5 = default;
		bool flag3 = default;
		bool flag9 = default;
		string item = default;
		bool flag10 = default;
		bool flag2 = default;
		bool flag4 = default;
		bool flag11 = default;
		bool flag6 = default;
		bool flag8 = default;
		int num7 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					goto IL_0025;
				case 1:
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
					{
						num2 = 0;
					}
					continue;
				case 2:
					break;
				case 0:
					try
					{
						bool flag = jib1rxTHkvn5Wp73CXKY.DwUTAOlWLtI(P_0, jib1rxTHkvn5Wp73CXKY.dA3TH3bjJMM);
						int num3 = 12;
						while (true)
						{
							int num4;
							switch (num3)
							{
							default:
								if (num5 != 56)
								{
									if (num5 == 1036)
									{
										goto IL_0082;
									}
									goto case 33;
								}
								goto end_IL_0086;
							case 33:
								result = true;
								num3 = 29;
								continue;
							case 41:
								result = true;
								num3 = 43;
								continue;
							case 32:
								result = true;
								num4 = 27;
								goto IL_007e;
							case 22:
							case 26:
							case 48:
								result = false;
								num3 = 31;
								continue;
							case 7:
								if (!flag7)
								{
									num3 = 44;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
									{
										num3 = 0;
									}
									continue;
								}
								goto case 1;
							case 47:
								goto end_IL_0086;
							case 34:
								flag7 = SIV9RKTk638d74K5uALR.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7300DAC2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), SIV9RKTk638d74K5uALR.nWMTkOBKH0d);
								num3 = 44;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
								{
									num3 = 7;
								}
								continue;
							case 15:
								flag5 = s58XgGTR13cepNNaqIw7.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D4788B5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), StringComparison.OrdinalIgnoreCase, s58XgGTR13cepNNaqIw7.AtuTRZDdsXg);
								num3 = 18;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
								{
									num3 = 6;
								}
								continue;
							case 0:
							case 39:
								flag3 = s58XgGTR13cepNNaqIw7.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E7E2CE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), StringComparison.OrdinalIgnoreCase, s58XgGTR13cepNNaqIw7.AtuTRZDdsXg);
								num3 = 35;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
								{
									num3 = 49;
								}
								continue;
							case 30:
								if (!flag9)
								{
									num4 = 21;
									goto IL_007e;
								}
								goto case 41;
							case 17:
								item = KiRbgQTrutXMIXntl5rW.DwUTAOlWLtI(P_0, KiRbgQTrutXMIXntl5rW.kv0TrC61e7G);
								num3 = 16;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
								{
									num3 = 36;
								}
								continue;
							case 14:
								if (flag10)
								{
									num3 = 13;
									continue;
								}
								goto case 16;
							case 8:
								goto end_IL_0086;
							case 1:
								result = true;
								num3 = 8;
								continue;
							case 16:
								flag2 = s58XgGTR13cepNNaqIw7.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x79527E3F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), StringComparison.OrdinalIgnoreCase, s58XgGTR13cepNNaqIw7.AtuTRZDdsXg);
								num4 = 5;
								goto IL_007e;
							case 20:
								result = true;
								num3 = 46;
								continue;
							case 24:
								flag4 = _allowedExt != null;
								num4 = 2;
								goto IL_007e;
							case 42:
								text = yJuPOoT4oRapJJU7OsZd.DwUTAOlWLtI(P_0, yJuPOoT4oRapJJU7OsZd.CXqT4I75v4o);
								num3 = 34;
								continue;
							case 18:
								result = true;
								num3 = 25;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
								{
									num3 = 54;
								}
								continue;
							case 43:
								goto end_IL_0086;
							case 38:
								if (flag11)
								{
									num3 = 19;
									continue;
								}
								goto case 42;
							case 4:
							case 21:
								flag10 = s58XgGTR13cepNNaqIw7.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47216E8A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), StringComparison.OrdinalIgnoreCase, s58XgGTR13cepNNaqIw7.AtuTRZDdsXg);
								num3 = 14;
								continue;
							case 44:
								result = true;
								num4 = 56;
								goto IL_007e;
							case 36:
								flag6 = !_allowedExt.Contains(item);
								num3 = 9;
								continue;
							case 19:
								result = true;
								num3 = 11;
								continue;
							case 37:
							case 45:
								flag9 = s58XgGTR13cepNNaqIw7.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111A2C10 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), StringComparison.OrdinalIgnoreCase, s58XgGTR13cepNNaqIw7.AtuTRZDdsXg);
								num3 = 30;
								continue;
							case 28:
								result = true;
								num3 = 3;
								continue;
							case 27:
								goto end_IL_0086;
							case 10:
								if (flag8)
								{
									num3 = 28;
									continue;
								}
								goto case 24;
							case 11:
								goto end_IL_0086;
							case 13:
								result = true;
								num3 = 47;
								continue;
							case 23:
								flag8 = s58XgGTR13cepNNaqIw7.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1541B4B9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), StringComparison.OrdinalIgnoreCase, s58XgGTR13cepNNaqIw7.AtuTRZDdsXg);
								num4 = 10;
								goto IL_007e;
							case 25:
								goto end_IL_0086;
							case 6:
								if (flag5)
								{
									num4 = 32;
									goto IL_007e;
								}
								goto case 23;
							case 9:
								if (!flag6)
								{
									num3 = 26;
									continue;
								}
								goto case 44;
							case 12:
								if (flag)
								{
									num3 = 18;
									continue;
								}
								break;
							case 35:
								if (!flag3)
								{
									num3 = 37;
									continue;
								}
								goto case 33;
							case 46:
								goto end_IL_0086;
							case 2:
								if (!flag4)
								{
									num3 = 48;
									continue;
								}
								goto case 17;
							case 5:
								if (flag2)
								{
									num3 = 20;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
									{
										num3 = 27;
									}
									continue;
								}
								goto case 15;
							case 40:
								break;
							case 29:
								goto end_IL_0086;
							case 3:
								goto end_IL_0086;
							case 31:
								goto end_IL_0086;
								IL_007e:
								num5 = num4;
								goto IL_0082;
								IL_0082:
								num3 = num5;
								continue;
							}
							flag11 = FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(P_0, FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep);
							num3 = 50;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
							{
								num3 = 38;
							}
							continue;
							end_IL_0086:
							break;
						}
					}
					catch (Exception ex)
					{
						Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
						int num6 = 2;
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
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
								{
									num6 = 0;
								}
								continue;
							case 2:
								break;
							case 0:
								goto end_IL_06da;
							}
							result = true;
							num6 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
							{
								num6 = 1;
							}
							continue;
							end_IL_06da:
							break;
						}
					}
					break;
				}
				goto IL_0058;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0058;
				IL_0058:
				return result;
			}
		}
	}

	private string zdTssafNT6(string P_0)
	{
		int num = 8;
		bool flag2 = default;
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
					switch (num3)
					{
					default:
						if (num2 != 15)
						{
							if (num2 == 996)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						if (flag2)
						{
							num3 = 2;
							continue;
						}
						goto case 1;
					case 5:
						result = "";
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
						{
							num3 = 0;
						}
						continue;
					case 6:
						flag2 = !SIV9RKTk638d74K5uALR.DwUTAOlWLtI(P_0, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171ECB9F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), SIV9RKTk638d74K5uALR.nWMTkOBKH0d);
						num = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
						{
							num = 15;
						}
						break;
					case 7:
						if (flag)
						{
							num = 5;
							break;
						}
						goto case 6;
					case 1:
						result = F60NO2T5TE5R2bh5VluU.DwUTAOlWLtI(P_0, F60NO2T5TE5R2bh5VluU.PZDT5w8P5nh);
						num3 = 3;
						continue;
					case 2:
						P_0 = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E6C93A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), P_0, yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
					case 3:
					case 4:
						return result;
					case 8:
						flag = jib1rxTHkvn5Wp73CXKY.DwUTAOlWLtI(P_0, jib1rxTHkvn5Wp73CXKY.dA3TH3bjJMM);
						num3 = 7;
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

	public void Dispose()
	{
		int num = 1;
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
					case 0:
						goto end_IL_0010;
					case 2:
						return;
					case 1:
						Stop();
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
						{
							num3 = 0;
						}
						continue;
					}
					switch (num2)
					{
					case 990:
						break;
					default:
						return;
					case 9:
						xGIGeOTR7ogVJ5naLcnD.DwUTAOlWLtI(_timer, xGIGeOTR7ogVJ5naLcnD.fq5TRytlsSi);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
						{
							num3 = 2;
						}
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			gvvZLXTRxoWB9QdnB8Av.DwUTAOlWLtI(_watcher, gvvZLXTRxoWB9QdnB8Av.F6QTR43TBtD);
			num = 9;
		}
	}

	void IDisposable.Dispose()
	{
		//ILSpy generated this explicit interface implementation from .override directive in Dispose
		this.Dispose();
	}

	static SmartFolderWatcher()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool nNdvQowUia7Csr0CGB2c()
	{
		return QpIB7VwUyj9maPpl5aAs == null;
	}

	internal static SmartFolderWatcher ljt78swUrhNWJZxGyRIw()
	{
		return QpIB7VwUyj9maPpl5aAs;
	}
}
