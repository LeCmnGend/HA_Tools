using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;

namespace kcs_assistant;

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

	internal static SmartFolderWatcher UX3ua1wmcS7jdeu8LaE2;

	public event File_ChangedEventHandler File_Changed
	{
		[CompilerGenerated]
		add
		{
			int num = 2;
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
								goto end_IL_0014;
							}
							if ((object)file_ChangedEventHandler2 == file_ChangedEventHandler)
							{
								num3 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
								{
									num3 = 0;
								}
								continue;
							}
							goto case 1;
						case 1:
							file_ChangedEventHandler = file_ChangedEventHandler2;
							num3 = 3;
							continue;
						case 2:
							file_ChangedEventHandler2 = File_ChangedEvent;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
							{
								num3 = 10;
							}
							continue;
						case 3:
							value2 = (File_ChangedEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(file_ChangedEventHandler, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
							{
								num3 = 9;
							}
							continue;
						case 0:
							return;
						case 4:
							break;
						}
						goto end_IL_0010;
						continue;
						end_IL_0014:
						break;
					}
					if (num2 != 992)
					{
						return;
					}
					continue;
					end_IL_0010:
					break;
				}
				file_ChangedEventHandler2 = Interlocked.CompareExchange(ref File_ChangedEvent, value2, file_ChangedEventHandler);
				num = 5;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
				{
					num = 11;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 3;
			File_ChangedEventHandler file_ChangedEventHandler2 = default;
			File_ChangedEventHandler file_ChangedEventHandler = default;
			File_ChangedEventHandler value2 = default;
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
							if (num2 != 11)
							{
								goto end_IL_0014;
							}
							if ((object)file_ChangedEventHandler2 == file_ChangedEventHandler)
							{
								num3 = 4;
								continue;
							}
							goto case 2;
						case 4:
							return;
						case 3:
							file_ChangedEventHandler2 = File_ChangedEvent;
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
							{
								num3 = 2;
							}
							continue;
						case 2:
							file_ChangedEventHandler = file_ChangedEventHandler2;
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
							{
								num3 = 0;
							}
							continue;
						case 1:
							break;
						case 0:
							value2 = (File_ChangedEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(file_ChangedEventHandler, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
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
				while (num2 == 992);
				file_ChangedEventHandler2 = Interlocked.CompareExchange(ref File_ChangedEvent, value2, file_ChangedEventHandler);
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
				{
					num = 7;
				}
			}
		}
	}

	public SmartFolderWatcher(string folderPath, bool includeSub = true, int debounceMs = 800, IEnumerable<string> allowedExtensions = null)
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
		{
			num = 1;
		}
		int num2 = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			int num3;
			switch (num)
			{
			default:
				if (num2 != 25)
				{
					if (num2 != 1005)
					{
						return;
					}
					goto IL_004f;
				}
				if (!flag2)
				{
					num = 2;
					break;
				}
				goto case 12;
			case 16:
				kuHbdDTRogUE96pMeATm.DwUTAOlWLtI(_watcher, CdkDvY4Py1, kuHbdDTRogUE96pMeATm.X2MTRI6d5ov);
				num = 7;
				break;
			case 15:
				flag2 = allowedExtensions != null;
				num3 = 25;
				goto IL_004b;
			case 0:
				_pending = new Dictionary<string, DateTime>(NXeDKdTDP01mNjWXJgkC.DwUTAOlWLtI(NXeDKdTDP01mNjWXJgkC.FQLTDScQ0yn));
				num = 9;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
				{
					num = 4;
				}
				break;
			case 12:
				_allowedExt = new HashSet<string>(allowedExtensions.Select([SpecialName] (string e) =>
				{
					int num4 = 2;
					string result = default;
					while (true)
					{
						int num5 = num4;
						while (true)
						{
							switch (num5)
							{
							default:
								goto IL_0025;
							case 2:
								result = FAwDL3MWj2(e);
								num5 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
								{
									num5 = 6;
								}
								continue;
							case 0:
							case 1:
								break;
							}
							goto IL_0085;
							IL_0025:
							if (num4 == 990)
							{
								break;
							}
							goto IL_0085;
							IL_0085:
							return result;
						}
					}
				}), NXeDKdTDP01mNjWXJgkC.DwUTAOlWLtI(NXeDKdTDP01mNjWXJgkC.FQLTDScQ0yn));
				num = 13;
				break;
			case 2:
			case 13:
				_watcher = new FileSystemWatcher(folderPath);
				num = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
				{
					num = 20;
				}
				break;
			case 9:
				_timer = new Timer(Ex4DdokN5I, null, -1, -1);
				num = 14;
				break;
			case 17:
				X7UqkiT3JlixTfhKGrGZ.DwUTAOlWLtI(_watcher, NotifyFilters.FileName | NotifyFilters.Size | NotifyFilters.LastWrite, X7UqkiT3JlixTfhKGrGZ.fG5T3FMrJT7);
				num = 3;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
				{
					num = 23;
				}
				break;
			case 4:
				_lockObj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(new object(), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
				num3 = 6;
				goto IL_004b;
			case 6:
				flag = !FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(folderPath, FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep);
				num = 10;
				break;
			case 8:
				pJJ3VMT3ztbPZsCq45Jy.DwUTAOlWLtI(_watcher, CdkDvY4Py1, pJJ3VMT3ztbPZsCq45Jy.S8hTuAe1U1l);
				num = 16;
				break;
			case 7:
				IqjVW3TRhjaxXUNTQEsT.DwUTAOlWLtI(_watcher, ecmDguZjUg, IqjVW3TRhjaxXUNTQEsT.DYnTR9MqhjT);
				num = 9;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
				{
					num = 23;
				}
				break;
			case 3:
				C1pCryTRTtusLS2NgCB1.DwUTAOlWLtI(_watcher, 65536, C1pCryTRTtusLS2NgCB1.E05TRwMMUOQ);
				num = 8;
				break;
			case 14:
				return;
			case 5:
				dkDYlGT3ljOe6jf8iXt6.DwUTAOlWLtI(_watcher, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE0730C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), dkDYlGT3ljOe6jf8iXt6.Dk6T3W6ysaD);
				num = 12;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
				{
					num = 17;
				}
				break;
			case 1:
				STfBOlTDzXeYU0MGCu6y.DwUTAOlWLtI(_watcher, includeSub, STfBOlTDzXeYU0MGCu6y.K4mTRAKPAst);
				num = 5;
				break;
			case 11:
				throw new Exception(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEB6B36 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62));
			case 10:
				{
					if (!flag)
					{
						_debounceMs = UevjH0TI84H6BArDKHyJ.DwUTAOlWLtI(200, debounceMs, UevjH0TI84H6BArDKHyJ.eYjTIUITVt4);
						num = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
						{
							num = 2;
						}
					}
					else
					{
						num = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
						{
							num = 11;
						}
					}
					break;
				}
				IL_004f:
				num = num2;
				break;
				IL_004b:
				num2 = num3;
				goto IL_004f;
			}
		}
	}

	public void Start()
	{
		int num = 2;
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 2:
					yvxaa8T3P1mmFHYegOxm.DwUTAOlWLtI(_watcher, true, yvxaa8T3P1mmFHYegOxm.a5tT3SKF7dD);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
					{
						num2 = 1;
					}
					continue;
				case 1:
					pKKltpTRj4gnNvIJcoKZ.DwUTAOlWLtI(_timer, 500, 500, pKKltpTRj4gnNvIJcoKZ.gy1TR5PCBcN);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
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
		while (num == 990);
	}

	public void Stop()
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
					goto IL_0025;
				case 2:
					yvxaa8T3P1mmFHYegOxm.DwUTAOlWLtI(_watcher, false, yvxaa8T3P1mmFHYegOxm.a5tT3SKF7dD);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
					{
						num2 = 1;
					}
					continue;
				case 1:
					break;
				case 0:
					return;
				}
				goto IL_0069;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0069;
				IL_0069:
				pKKltpTRj4gnNvIJcoKZ.DwUTAOlWLtI(_timer, -1, -1, pKKltpTRj4gnNvIJcoKZ.gy1TR5PCBcN);
				num2 = 6;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 != 0)
				{
					num2 = 0;
				}
			}
		}
	}

	private void CdkDvY4Py1(object P_0, FileSystemEventArgs P_1)
	{
		int num = 3;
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
							goto case 3;
						}
						goto case 1;
					case 5:
						return;
					case 6:
						try
						{
							bjWndKT9aj6c2T61YHWv.DwUTAOlWLtI(lockObj, ref flag2, bjWndKT9aj6c2T61YHWv.mMoT9ePggYd);
							int num4 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
							{
								num4 = 0;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num5 == 989)
									{
										num4 = num5;
										continue;
									}
									break;
								case 0:
									break;
								case 1:
									return;
								}
								_pending[d16aW7TuooqpCyq8KUeu.DwUTAOlWLtI(P_1, d16aW7TuooqpCyq8KUeu.fyaTuIAucD7)] = NMetgQTjTLmlTNlWC6pV.DwUTAOlWLtI(NMetgQTjTLmlTNlWC6pV.D7yTjw7Fou0);
								num4 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
								{
									num4 = 1;
								}
							}
						}
						finally
						{
							if (flag2)
							{
								int num6 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
								{
									num6 = 0;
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
									case 0:
										break;
									case 1:
										goto end_IL_015c;
									}
									WlcCYNT96voHxP85V5ci.DwUTAOlWLtI(lockObj, WlcCYNT96voHxP85V5ci.xsFT9OGhFIf);
									num6 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
									{
										num6 = 0;
									}
									continue;
									end_IL_015c:
									break;
								}
							}
						}
					case 7:
						flag2 = false;
						num = 6;
						break;
					case 3:
						flag = TbmDUMKCOD(d16aW7TuooqpCyq8KUeu.DwUTAOlWLtI(P_1, d16aW7TuooqpCyq8KUeu.fyaTuIAucD7));
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
						{
							num3 = 8;
						}
						continue;
					case 0:
						return;
					case 2:
						if (flag)
						{
							return;
						}
						num = 14;
						break;
					case 1:
						lockObj = _lockObj;
						num3 = 4;
						continue;
					case 4:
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
		}
	}

	private void ecmDguZjUg(object P_0, RenamedEventArgs P_1)
	{
		int num = 2;
		object lockObj = default;
		bool flag = default;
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
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 5;
						}
						return;
					case 4:
						lockObj = _lockObj;
						num3 = 3;
						break;
					case 0:
						return;
					case 1:
						if (flag)
						{
							goto end_IL_0010;
						}
						goto case 4;
					case 6:
						flag2 = false;
						num3 = 5;
						break;
					case 5:
						try
						{
							bjWndKT9aj6c2T61YHWv.DwUTAOlWLtI(lockObj, ref flag2, bjWndKT9aj6c2T61YHWv.mMoT9ePggYd);
							int num4 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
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
									if (num5 == 989)
									{
										num4 = num5;
										continue;
									}
									break;
								case 0:
									break;
								}
								_pending[d16aW7TuooqpCyq8KUeu.DwUTAOlWLtI(P_1, d16aW7TuooqpCyq8KUeu.fyaTuIAucD7)] = NMetgQTjTLmlTNlWC6pV.DwUTAOlWLtI(NMetgQTjTLmlTNlWC6pV.D7yTjw7Fou0);
								num4 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
								{
									num4 = 2;
								}
							}
						}
						finally
						{
							if (flag2)
							{
								int num6 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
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
										break;
									case 0:
										goto end_IL_0168;
									}
									WlcCYNT96voHxP85V5ci.DwUTAOlWLtI(lockObj, WlcCYNT96voHxP85V5ci.xsFT9OGhFIf);
									num6 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
									{
										num6 = 5;
									}
									continue;
									end_IL_0168:
									break;
								}
							}
						}
					case 3:
						Xinrn1T9f5MeC9loaNkp.DwUTAOlWLtI(lockObj, Xinrn1T9f5MeC9loaNkp.NOIT9s0t2xu);
						num3 = 6;
						break;
					case 2:
						flag = TbmDUMKCOD(d16aW7TuooqpCyq8KUeu.DwUTAOlWLtI(P_1, d16aW7TuooqpCyq8KUeu.fyaTuIAucD7));
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
						{
							num3 = 4;
						}
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 13;
		}
	}

	private void Ex4DdokN5I(object P_0)
	{
		int num = 2;
		object lockObj = default;
		bool flag2 = default;
		int num20 = default;
		List<string>.Enumerator enumerator3 = default;
		List<string> list = default;
		int num17 = default;
		string current3 = default;
		bool flag5 = default;
		int num19 = default;
		Dictionary<string, DateTime>.Enumerator enumerator2 = default;
		int num12 = default;
		KeyValuePair<string, DateTime> current2 = default;
		bool flag4 = default;
		TimeSpan timeSpan = default;
		DateTime dateTime = default;
		bool flag3 = default;
		int num14 = default;
		int num22 = default;
		List<string>.Enumerator enumerator = default;
		int num5 = default;
		bool flag = default;
		File_ChangedEventHandler file_ChangedEventHandler = default;
		string current = default;
		int num8 = default;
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
							goto case 7;
						}
						Xinrn1T9f5MeC9loaNkp.DwUTAOlWLtI(lockObj, Xinrn1T9f5MeC9loaNkp.NOIT9s0t2xu);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
						{
							num3 = 3;
						}
						continue;
					case 5:
						return;
					case 7:
						try
						{
							bjWndKT9aj6c2T61YHWv.DwUTAOlWLtI(lockObj, ref flag2, bjWndKT9aj6c2T61YHWv.mMoT9ePggYd);
							int num9 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
							{
								num9 = 4;
							}
							while (true)
							{
								switch (num9)
								{
								default:
									if (num20 == 992)
									{
										num9 = num20;
										continue;
									}
									goto case 3;
								case 3:
									try
									{
										enumerator3 = list.GetEnumerator();
										int num15 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
										{
											num15 = 0;
										}
										while (true)
										{
											int num16;
											switch (num15)
											{
											default:
												switch (num17)
												{
												case 992:
													break;
												default:
													goto end_IL_0102;
												case 12:
													_pending.Remove(current3);
													num15 = 5;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
													{
														num15 = 0;
													}
													continue;
												}
												break;
											case 3:
												current3 = enumerator3.Current;
												num16 = 2;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
												{
													num16 = 12;
												}
												goto IL_00fa;
											case 4:
												if (!flag5)
												{
													num16 = 2;
													goto IL_00fa;
												}
												goto case 3;
											case 0:
											case 1:
												flag5 = enumerator3.MoveNext();
												num16 = 4;
												goto IL_00fa;
											case 2:
												goto end_IL_0102;
												IL_00fa:
												num17 = num16;
												break;
											}
											num15 = num17;
											continue;
											end_IL_0102:
											break;
										}
									}
									finally
									{
										((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
										int num18 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
										{
											num18 = 2;
										}
										while (true)
										{
											switch (num18)
											{
											default:
												if (num19 == 988)
												{
													num18 = num19;
													continue;
												}
												break;
											case 0:
												break;
											}
											break;
										}
									}
									goto end_IL_009b;
								case 4:
									num9 = 9;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
									{
										num9 = 2;
									}
									continue;
								case 1:
									break;
								case 2:
									try
									{
										enumerator2 = _pending.GetEnumerator();
										int num10 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
										{
											num10 = 14;
										}
										while (true)
										{
											int num11;
											switch (num10)
											{
											default:
												if (num12 == 16)
												{
													goto case 0;
												}
												if (num12 == 996)
												{
													goto IL_02ab;
												}
												goto case 7;
											case 5:
												list.Add(current2.Key);
												num11 = 16;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
												{
													num11 = 6;
												}
												goto IL_02a7;
											case 0:
											case 4:
												flag4 = enumerator2.MoveNext();
												num11 = 7;
												goto IL_02a7;
											case 8:
												timeSpan = Rg0O3xTDugdaakuQvhB7.DwUTAOlWLtI(dateTime, current2.Value, Rg0O3xTDugdaakuQvhB7.COnTDCdMAnn);
												num10 = 3;
												continue;
											case 3:
												flag3 = F7anBQTRHd6VjVuOFPsW.DwUTAOlWLtI(ref timeSpan, F7anBQTRHd6VjVuOFPsW.S0pTRNHZUH0) >= (double)_debounceMs;
												num10 = 13;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
												{
													num10 = 1;
												}
												continue;
											case 7:
												if (!flag4)
												{
													num10 = 5;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
													{
														num10 = 2;
													}
													continue;
												}
												goto case 6;
											case 6:
												current2 = enumerator2.Current;
												num10 = 8;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
												{
													num10 = 7;
												}
												continue;
											case 1:
												if (!flag3)
												{
													num10 = 4;
													continue;
												}
												goto case 5;
											case 2:
												break;
												IL_02a7:
												num12 = num11;
												goto IL_02ab;
												IL_02ab:
												num10 = num12;
												continue;
											}
											break;
										}
									}
									finally
									{
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										int num13 = 6;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
										{
											num13 = 0;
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
									break;
								case 0:
									goto end_IL_009b;
								}
								num9 = 3;
								continue;
								end_IL_009b:
								break;
							}
						}
						finally
						{
							if (flag2)
							{
								int num21 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
								{
									num21 = 1;
								}
								while (true)
								{
									switch (num21)
									{
									default:
										if (num22 == 989)
										{
											num21 = num22;
											continue;
										}
										break;
									case 1:
										WlcCYNT96voHxP85V5ci.DwUTAOlWLtI(lockObj, WlcCYNT96voHxP85V5ci.xsFT9OGhFIf);
										num21 = 5;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
										{
											num21 = 0;
										}
										continue;
									case 0:
										break;
									}
									break;
								}
							}
						}
						goto case 4;
					case 2:
						list = new List<string>();
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
						dateTime = NMetgQTjTLmlTNlWC6pV.DwUTAOlWLtI(NMetgQTjTLmlTNlWC6pV.D7yTjw7Fou0);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
						{
							num3 = 0;
						}
						continue;
					case 4:
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
						{
							num3 = 6;
						}
						continue;
					case 0:
						break;
					case 3:
						flag2 = false;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
						{
							num3 = 0;
						}
						continue;
					case 6:
						try
						{
							enumerator = list.GetEnumerator();
							int num4 = 3;
							while (true)
							{
								int num6;
								switch (num4)
								{
								case 5:
									return;
								default:
									if (num5 != 15)
									{
										if (num5 == 995)
										{
											goto IL_0606;
										}
										goto case 6;
									}
									if (!flag)
									{
										num6 = 5;
										goto IL_0602;
									}
									goto case 7;
								case 2:
								case 3:
								case 4:
									flag = enumerator.MoveNext();
									num6 = 11;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
									{
										num6 = 15;
									}
									goto IL_0602;
								case 6:
									file_ChangedEventHandler(current);
									num4 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
									{
										num4 = 11;
									}
									break;
								case 0:
									if (file_ChangedEventHandler == null)
									{
										num4 = 4;
										break;
									}
									goto case 6;
								case 1:
									file_ChangedEventHandler = File_ChangedEvent;
									num4 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
									{
										num4 = 12;
									}
									break;
								case 7:
									{
										current = enumerator.Current;
										num6 = 1;
										goto IL_0602;
									}
									IL_0606:
									num4 = num5;
									break;
									IL_0602:
									num5 = num6;
									goto IL_0606;
								}
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num7 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
							{
								num7 = 6;
							}
							while (true)
							{
								switch (num7)
								{
								default:
									if (num8 == 988)
									{
										num7 = num8;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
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
			lockObj = _lockObj;
			num = 14;
		}
	}

	private bool WO6D8Jj8aS(string P_0)
	{
		int num = 1;
		int num4 = default;
		bool result = default;
		int num6 = default;
		FileStream fileStream = default;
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
					goto case 0;
				case 1:
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
					{
						num2 = 1;
					}
					continue;
				case 2:
					break;
				case 0:
					try
					{
						bool flag = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(P_0, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						int num3 = 3;
						while (true)
						{
							switch (num3)
							{
							default:
								if (num4 != 12)
								{
									if (num4 == 992)
									{
										goto IL_0085;
									}
									goto case 3;
								}
								try
								{
									result = true;
									int num5 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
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
										num7 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
										{
											num7 = 2;
										}
										goto IL_01ce;
									}
									goto IL_0216;
									IL_01ce:
									while (true)
									{
										switch (num7)
										{
										default:
											if (num8 == 990)
											{
												goto IL_01ca;
											}
											goto end_IL_01ce;
										case 1:
											goto end_IL_01ce;
										case 0:
											break;
										case 2:
											goto end_IL_01ce;
										}
										goto IL_0216;
										IL_01ca:
										num7 = num8;
										continue;
										end_IL_01ce:
										break;
									}
									goto end_IL_0195;
									IL_0216:
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(fileStream, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num7 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
									{
										num7 = 2;
									}
									goto IL_01ce;
									end_IL_0195:;
								}
								break;
							case 0:
							case 1:
								fileStream = new FileStream(P_0, FileMode.Open, FileAccess.Read, FileShare.Read);
								num4 = 12;
								goto IL_0085;
							case 3:
								if (!flag)
								{
									num3 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
									{
										num3 = 2;
									}
									continue;
								}
								goto case 2;
							case 2:
								result = false;
								num3 = 4;
								continue;
							case 4:
								break;
								IL_0085:
								num3 = num4;
								continue;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
						Exception ex2 = ex;
						int num9 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
						{
							num9 = 0;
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
							case 1:
								result = false;
								num9 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
								{
									num9 = 7;
								}
								continue;
							case 0:
								break;
							case 2:
								goto end_IL_0281;
							}
							OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
							num9 = 2;
							continue;
							end_IL_0281:
							break;
						}
					}
					break;
				}
				return result;
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	private bool TbmDUMKCOD(string P_0)
	{
		int num = 1;
		int num4 = default;
		bool flag11 = default;
		bool result = default;
		bool flag9 = default;
		string text = default;
		bool flag8 = default;
		bool flag7 = default;
		bool flag3 = default;
		bool flag6 = default;
		bool flag5 = default;
		bool flag10 = default;
		bool flag2 = default;
		string item = default;
		bool flag4 = default;
		int num7 = default;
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
				case 1:
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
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
						int num3 = 37;
						while (true)
						{
							int num5;
							switch (num3)
							{
							default:
								if (num4 != 59)
								{
									if (num4 == 1039)
									{
										goto IL_0082;
									}
									goto case 41;
								}
								goto case 26;
							case 21:
								if (!flag11)
								{
									num5 = 59;
									goto IL_007e;
								}
								goto case 2;
							case 31:
								result = true;
								num3 = 18;
								continue;
							case 28:
							case 34:
								flag9 = s58XgGTR13cepNNaqIw7.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A68A6D9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), StringComparison.OrdinalIgnoreCase, s58XgGTR13cepNNaqIw7.AtuTRZDdsXg);
								num3 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
								{
									num3 = 30;
								}
								continue;
							case 49:
								flag8 = SIV9RKTk638d74K5uALR.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31332BA9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), SIV9RKTk638d74K5uALR.nWMTkOBKH0d);
								num3 = 41;
								continue;
							case 5:
								goto end_IL_0086;
							case 23:
								goto end_IL_0086;
							case 18:
								goto end_IL_0086;
							case 19:
							case 27:
								flag7 = s58XgGTR13cepNNaqIw7.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E961D7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), StringComparison.OrdinalIgnoreCase, s58XgGTR13cepNNaqIw7.AtuTRZDdsXg);
								num3 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
								{
									num3 = 45;
								}
								continue;
							case 3:
								goto end_IL_0086;
							case 15:
								result = true;
								num3 = 5;
								continue;
							case 32:
								if (!flag3)
								{
									num3 = 27;
									continue;
								}
								goto case 17;
							case 35:
								goto end_IL_0086;
							case 30:
								if (flag9)
								{
									num3 = 41;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
									{
										num3 = 42;
									}
									continue;
								}
								break;
							case 1:
							case 33:
								flag6 = FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(P_0, FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep);
								num3 = 49;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
								{
									num3 = 20;
								}
								continue;
							case 0:
								flag5 = s58XgGTR13cepNNaqIw7.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE1B09A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), StringComparison.OrdinalIgnoreCase, s58XgGTR13cepNNaqIw7.AtuTRZDdsXg);
								num3 = 4;
								continue;
							case 39:
							case 46:
								flag11 = s58XgGTR13cepNNaqIw7.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE3D944 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), StringComparison.OrdinalIgnoreCase, s58XgGTR13cepNNaqIw7.AtuTRZDdsXg);
								num5 = 21;
								goto IL_007e;
							case 48:
								if (!flag10)
								{
									num3 = 39;
									continue;
								}
								goto case 47;
							case 10:
							case 44:
								text = yJuPOoT4oRapJJU7OsZd.DwUTAOlWLtI(P_0, yJuPOoT4oRapJJU7OsZd.CXqT4I75v4o);
								num3 = 49;
								continue;
							case 4:
								if (!flag5)
								{
									num3 = 7;
									continue;
								}
								goto case 38;
							case 45:
								if (!flag7)
								{
									num5 = 34;
									goto IL_007e;
								}
								goto case 13;
							case 6:
							case 7:
								flag3 = s58XgGTR13cepNNaqIw7.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31362016 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), StringComparison.OrdinalIgnoreCase, s58XgGTR13cepNNaqIw7.AtuTRZDdsXg);
								num3 = 13;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
								{
									num3 = 32;
								}
								continue;
							case 8:
								goto end_IL_0086;
							case 2:
								result = true;
								num3 = 23;
								continue;
							case 9:
								goto end_IL_0086;
							case 20:
								if (!flag6)
								{
									num3 = 10;
									continue;
								}
								goto case 31;
							case 29:
								flag2 = !_allowedExt.Contains(item);
								num3 = 27;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
								{
									num3 = 36;
								}
								continue;
							case 25:
								if (flag4)
								{
									num3 = 43;
									continue;
								}
								goto case 11;
							case 24:
								result = true;
								num3 = 16;
								continue;
							case 43:
								item = KiRbgQTrutXMIXntl5rW.DwUTAOlWLtI(P_0, KiRbgQTrutXMIXntl5rW.kv0TrC61e7G);
								num3 = 29;
								continue;
							case 51:
								goto end_IL_0086;
							case 37:
								if (!flag)
								{
									num3 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
									{
										num3 = 31;
									}
									continue;
								}
								goto case 14;
							case 47:
								result = true;
								num5 = 3;
								goto IL_007e;
							case 42:
								result = true;
								num3 = 15;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
								{
									num3 = 9;
								}
								continue;
							case 26:
								flag4 = _allowedExt != null;
								num3 = 25;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
								{
									num3 = 6;
								}
								continue;
							case 11:
							case 12:
								result = false;
								num3 = 40;
								continue;
							case 16:
								goto end_IL_0086;
							case 14:
								result = true;
								num3 = 35;
								continue;
							case 17:
								result = true;
								num3 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
								{
									num3 = 50;
								}
								continue;
							case 36:
								if (!flag2)
								{
									num3 = 11;
									continue;
								}
								goto case 24;
							case 38:
								result = true;
								num3 = 51;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
								{
									num3 = 39;
								}
								continue;
							case 41:
								if (flag8)
								{
									num3 = 15;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
									{
										num3 = 8;
									}
									continue;
								}
								goto case 0;
							case 13:
								result = true;
								num3 = 55;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
								{
									num3 = 8;
								}
								continue;
							case 22:
								break;
							case 50:
								goto end_IL_0086;
							case 40:
								goto end_IL_0086;
								IL_0082:
								num3 = num4;
								continue;
								IL_007e:
								num4 = num5;
								goto IL_0082;
							}
							flag10 = s58XgGTR13cepNNaqIw7.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E8BC19 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), StringComparison.OrdinalIgnoreCase, s58XgGTR13cepNNaqIw7.AtuTRZDdsXg);
							num3 = 48;
							continue;
							end_IL_0086:
							break;
						}
					}
					catch (Exception ex)
					{
						Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
						int num6 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
						{
							num6 = 1;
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
							case 0:
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num6 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
								{
									num6 = 5;
								}
								continue;
							case 1:
								result = true;
								num6 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
								{
									num6 = 1;
								}
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					break;
				}
				return result;
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	private string FAwDL3MWj2(string P_0)
	{
		int num = 10;
		string result = default;
		bool flag = default;
		bool flag2 = default;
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
							goto case 1;
						}
						goto case 6;
					case 1:
						result = "";
						num3 = 4;
						continue;
					case 2:
					case 8:
						flag = !SIV9RKTk638d74K5uALR.DwUTAOlWLtI(P_0, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111B07F0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), SIV9RKTk638d74K5uALR.nWMTkOBKH0d);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
						{
							num3 = 4;
						}
						continue;
					case 10:
						flag2 = jib1rxTHkvn5Wp73CXKY.DwUTAOlWLtI(P_0, jib1rxTHkvn5Wp73CXKY.dA3TH3bjJMM);
						num3 = 9;
						continue;
					case 3:
						P_0 = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536E3EB7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), P_0, yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
						{
							num3 = 6;
						}
						continue;
					case 6:
						result = F60NO2T5TE5R2bh5VluU.DwUTAOlWLtI(P_0, F60NO2T5TE5R2bh5VluU.PZDT5w8P5nh);
						num = 5;
						break;
					case 9:
						if (!flag2)
						{
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
							{
								num3 = 15;
							}
							continue;
						}
						goto case 1;
					case 0:
						if (!flag)
						{
							num = 17;
							break;
						}
						goto case 3;
					case 4:
					case 5:
					case 7:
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
					default:
						if (num2 != 9)
						{
							if (num2 == 990)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						return;
					case 0:
						gvvZLXTRxoWB9QdnB8Av.DwUTAOlWLtI(_watcher, gvvZLXTRxoWB9QdnB8Av.F6QTR43TBtD);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
						{
							num3 = 3;
						}
						continue;
					case 1:
						Stop();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
						{
							num3 = 2;
						}
						continue;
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
			xGIGeOTR7ogVJ5naLcnD.DwUTAOlWLtI(_timer, xGIGeOTR7ogVJ5naLcnD.fq5TRytlsSi);
			num = 9;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
			{
				num = 8;
			}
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

	internal static bool yHKGMjwmE8wAjLbdV9LQ()
	{
		return UX3ua1wmcS7jdeu8LaE2 == null;
	}

	internal static SmartFolderWatcher V84oydwmDtl6VNPxMx6R()
	{
		return UX3ua1wmcS7jdeu8LaE2;
	}
}
