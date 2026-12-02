using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Threading;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common_wpf;

public sealed class ToastService
{
	public enum ENUM_ToastType
	{
		Info,
		Success,
		Warning,
		Error
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__4_002D0
	{
		public Window _0024VB_0024Local_window;

		public string _0024VB_0024Local_message;

		public ENUM_ToastType _0024VB_0024Local_type;

		public int _0024VB_0024Local_offsetY;

		public int _0024VB_0024Local_durationSeconds;

		public Action _0024VB_0024Local_onClosed;

		public bool _0024VB_0024Local_closedOnce;

		public ToastAdorner _0024VB_0024Local_adorner;

		public ctrToastControl _0024VB_0024Local_toast;

		public Action _0024I3;

		private static _Closure_0024__4_002D0 pbWYGQwBo02wbSLyhdBR;

		public _Closure_0024__4_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
			{
				num = 5;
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

		[SpecialName]
		internal void _Lambda_0024__0()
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
					goto IL_0036;
					IL_0021:
					if (num == 989)
					{
						break;
					}
					goto IL_0036;
					IL_0036:
					Show(_0024VB_0024Local_window, _0024VB_0024Local_message, _0024VB_0024Local_type, _0024VB_0024Local_offsetY, _0024VB_0024Local_durationSeconds, _0024VB_0024Local_onClosed);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
					{
						num2 = 4;
					}
				}
			}
		}

		[SpecialName]
		internal void _Lambda_0024__2()
		{
			int num = 11;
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
							if (num2 != 18)
							{
								if (num2 == 999)
								{
									goto end_IL_0014;
								}
							}
							else if (!flag)
							{
								num = 3;
								break;
							}
							goto case 7;
						case 2:
							return;
						case 11:
							flag2 = _0024VB_0024Local_closedOnce;
							num3 = 10;
							continue;
						case 5:
							return;
						case 8:
							return;
						case 7:
							_0024VB_0024Local_adorner.RemoveToast(_0024VB_0024Local_toast);
							num3 = 6;
							continue;
						case 10:
							if (flag2)
							{
								num3 = 2;
								continue;
							}
							goto case 0;
						case 1:
							return;
						case 0:
							_0024VB_0024Local_closedOnce = true;
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
							{
								num3 = 8;
							}
							continue;
						case 4:
							flag = JMQ9NmT0pIwyoEp4dGww.DwUTAOlWLtI(eNu6ByTTLM2CFmPhnZ8I.DwUTAOlWLtI(_0024VB_0024Local_window, eNu6ByTTLM2CFmPhnZ8I.PodTTXD3tDu), JMQ9NmT0pIwyoEp4dGww.AldT0VIhc0c);
							num = 18;
							break;
						case 6:
						{
							Action action = _0024VB_0024Local_onClosed;
							if (action == null)
							{
								num3 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
								{
									num3 = 10;
								}
							}
							else
							{
								action();
								num3 = 8;
							}
							continue;
						}
						case 3:
						case 9:
							eNu6ByTTLM2CFmPhnZ8I.DwUTAOlWLtI(_0024VB_0024Local_window, eNu6ByTTLM2CFmPhnZ8I.PodTTXD3tDu).Invoke([SpecialName] () =>
							{
								int num4 = 2;
								while (true)
								{
									int num5 = num4;
									while (true)
									{
										int num6 = num5;
										while (true)
										{
											switch (num6)
											{
											default:
												if (num5 == 9)
												{
													return;
												}
												goto IL_0033;
											case 2:
												_0024VB_0024Local_adorner.RemoveToast(_0024VB_0024Local_toast);
												num6 = 1;
												continue;
											case 0:
												return;
											case 1:
												break;
											}
											goto IL_0064;
											IL_0033:
											if (num5 == 990)
											{
												break;
											}
											goto IL_0064;
											IL_0064:
											Action action2 = _0024VB_0024Local_onClosed;
											if (action2 == null)
											{
												goto end_IL_0010;
											}
											action2();
											num6 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
											{
												num6 = 4;
											}
										}
										continue;
										end_IL_0010:
										break;
									}
									num4 = 9;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
									{
										num4 = 2;
									}
								}
							});
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
							{
								num3 = 14;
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

		[SpecialName]
		internal void _Lambda_0024__3()
		{
			int num = 2;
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
							if (num2 == 9)
							{
								return;
							}
							goto IL_0033;
						case 2:
							_0024VB_0024Local_adorner.RemoveToast(_0024VB_0024Local_toast);
							num3 = 1;
							continue;
						case 0:
							return;
						case 1:
							break;
						}
						goto IL_0064;
						IL_0033:
						if (num2 == 990)
						{
							break;
						}
						goto IL_0064;
						IL_0064:
						Action action = _0024VB_0024Local_onClosed;
						if (action == null)
						{
							goto end_IL_0010;
						}
						action();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
						{
							num3 = 4;
						}
					}
					continue;
					end_IL_0010:
					break;
				}
				num = 9;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
				{
					num = 2;
				}
			}
		}

		static _Closure_0024__4_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool VFMUhcwBIGkOc30qLLWe()
		{
			return pbWYGQwBo02wbSLyhdBR == null;
		}

		internal static _Closure_0024__4_002D0 ijAgBtwBhbqCf1wnxuPn()
		{
			return pbWYGQwBo02wbSLyhdBR;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__4_002D1
	{
		public RoutedEventHandler _0024VB_0024Local_handler;

		public _Closure_0024__4_002D0 _0024VB_0024NonLocal__0024VB_0024Closure_2;

		internal static _Closure_0024__4_002D1 O1DA5mwB9aYJ4GhZg5ga;

		public _Closure_0024__4_002D1()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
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

		[SpecialName]
		internal void _Lambda_0024__1(object s, RoutedEventArgs e)
		{
			int num = 2;
			do
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					case 1:
						Show(_0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_window, _0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_message, _0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_type, _0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_offsetY, _0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_durationSeconds, _0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_onClosed);
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
						return;
					case 2:
						p4oRuLTEackZTDYSwJnK.DwUTAOlWLtI(_0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_window, _0024VB_0024Local_handler, p4oRuLTEackZTDYSwJnK.MpITEedY5hG);
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 != 0)
						{
							num2 = 4;
						}
						continue;
					}
					break;
				}
			}
			while (num == 990);
		}

		static _Closure_0024__4_002D1()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool LCi0a7wBjic55Duuhgab()
		{
			return O1DA5mwB9aYJ4GhZg5ga == null;
		}

		internal static _Closure_0024__4_002D1 YsIQ0cwB5qdfQltNTjbV()
		{
			return O1DA5mwB9aYJ4GhZg5ga;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__5_002D0
	{
		public AdornerLayer _0024VB_0024Local_layer;

		public ToastAdorner _0024VB_0024Local_ad;

		public Window _0024VB_0024Local_window;

		internal static _Closure_0024__5_002D0 MXpU7awBH5wcyfG6qkPD;

		public _Closure_0024__5_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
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

		[SpecialName]
		[DebuggerHidden]
		internal void _Lambda_0024__R1(object a0, EventArgs a1)
		{
			_Lambda_0024__1();
		}

		[SpecialName]
		internal void _Lambda_0024__1()
		{
			int num = 3;
			int num4 = default;
			int num6 = default;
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
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
						{
							num2 = 2;
						}
						continue;
					case 1:
						return;
					case 2:
						try
						{
							KquxJVTEM8ssvAjtHFvt.DwUTAOlWLtI(_0024VB_0024Local_layer, _0024VB_0024Local_ad, KquxJVTEM8ssvAjtHFvt.l0STEv14c3R);
							int num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
							{
								num3 = 1;
							}
							while (true)
							{
								switch (num3)
								{
								default:
									if (num4 == 988)
									{
										num3 = num4;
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
							int num5 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
							{
								num5 = 1;
							}
							while (true)
							{
								switch (num5)
								{
								default:
									if (num6 == 989)
									{
										num5 = num6;
										continue;
									}
									break;
								case 1:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num5 = 6;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
									{
										num5 = 0;
									}
									continue;
								case 0:
									break;
								}
								break;
							}
						}
						break;
					case 0:
						break;
					}
					_map.Remove(_0024VB_0024Local_window);
					num2 = 7;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
					{
						num2 = 1;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		static _Closure_0024__5_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool y9Z1NywBN2wvQGVLOo26()
		{
			return MXpU7awBH5wcyfG6qkPD == null;
		}

		internal static _Closure_0024__5_002D0 kgyIs9wB1krNS0Ag6SHP()
		{
			return MXpU7awBH5wcyfG6qkPD;
		}
	}

	private static readonly Dictionary<Window, ToastAdorner> _map;

	private static ToastService iHOyGbwiU0t7dLVhJV4X;

	static ToastService()
	{
		int num = 2;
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
					case 1:
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
						{
							num3 = 6;
						}
						continue;
					case 0:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
						{
							num3 = 5;
						}
						continue;
					case 2:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num3 = 1;
						continue;
					case 3:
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
			_map = new Dictionary<Window, ToastAdorner>();
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
			{
				num = 3;
			}
		}
	}

	private ToastService()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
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

	public static void Show(Window window, string message, ENUM_ToastType type = ENUM_ToastType.Success, int offsetY = 30, int durationSeconds = 3, Action onClosed = null)
	{
		int num = 2;
		bool flag2 = default;
		bool flag3 = default;
		_Closure_0024__4_002D0 obj = default;
		_Closure_0024__4_002D1 obj2 = default;
		Action onClosed2 = default;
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
						if (num2 != 35)
						{
							if (num2 == 1016)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						if (flag2)
						{
							num3 = 18;
							continue;
						}
						flag3 = !JMQ9NmT0pIwyoEp4dGww.DwUTAOlWLtI(eNu6ByTTLM2CFmPhnZ8I.DwUTAOlWLtI(obj._0024VB_0024Local_window, eNu6ByTTLM2CFmPhnZ8I.PodTTXD3tDu), JMQ9NmT0pIwyoEp4dGww.AldT0VIhc0c);
						num3 = 23;
						continue;
					case 19:
						obj._0024VB_0024Local_adorner.StackMargin = new Thickness(0.0, obj._0024VB_0024Local_offsetY, 5.0, 0.0);
						num3 = 22;
						continue;
					case 20:
						return;
					case 14:
						obj._0024VB_0024Local_onClosed = onClosed;
						num3 = 10;
						continue;
					case 5:
						obj._0024VB_0024Local_offsetY = offsetY;
						num3 = 6;
						continue;
					case 22:
					{
						_Closure_0024__4_002D0 obj3 = obj;
						ctrToastControl ctrToastControl2 = new ctrToastControl();
						vF181uThYNQRIQugR2mM.DwUTAOlWLtI(ctrToastControl2, HorizontalAlignment.Right, vF181uThYNQRIQugR2mM.E70Thm8wcYH);
						obj3._0024VB_0024Local_toast = ctrToastControl2;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
						{
							num3 = 11;
						}
						continue;
					}
					case 13:
						return;
					case 15:
						return;
					case 7:
						obj2._0024VB_0024NonLocal__0024VB_0024Closure_2 = obj;
						num3 = 9;
						continue;
					case 26:
						obj._0024VB_0024Local_closedOnce = false;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
						{
							num3 = 8;
						}
						continue;
					case 12:
						eNu6ByTTLM2CFmPhnZ8I.DwUTAOlWLtI(obj._0024VB_0024Local_window, eNu6ByTTLM2CFmPhnZ8I.PodTTXD3tDu).Invoke(obj._Lambda_0024__0);
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
						{
							num3 = 3;
						}
						continue;
					case 1:
						obj._0024VB_0024Local_window = window;
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
						{
							num3 = 5;
						}
						continue;
					case 3:
					case 4:
						obj._0024VB_0024Local_adorner = fygkGvXE6P(obj._0024VB_0024Local_window);
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
						{
							num3 = 13;
						}
						continue;
					case 18:
						throw new ArgumentNullException(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E92891 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477));
					case 6:
						obj._0024VB_0024Local_durationSeconds = durationSeconds;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
						{
							num3 = 14;
						}
						continue;
					case 8:
						onClosed2 = obj._Lambda_0024__2;
						num3 = 17;
						continue;
					case 17:
						obj._0024VB_0024Local_toast.Show(obj._0024VB_0024Local_message, (int)obj._0024VB_0024Local_type, (ToastManager.ENUM_ToastType)obj._0024VB_0024Local_durationSeconds, onClosed2);
						num3 = 15;
						continue;
					case 25:
						obj2._0024VB_0024Local_handler = obj2._Lambda_0024__1;
						num3 = 28;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
						{
							num3 = 0;
						}
						continue;
					case 16:
						flag = !XKmPgCT0n6pPUMSn2V7r.DwUTAOlWLtI(obj._0024VB_0024Local_window, XKmPgCT0n6pPUMSn2V7r.AuXT00fUvt4);
						num3 = 21;
						continue;
					case 10:
						flag2 = obj._0024VB_0024Local_window == null;
						num = 35;
						break;
					case 23:
						if (flag3)
						{
							num3 = 12;
							continue;
						}
						goto case 16;
					case 27:
						obj._0024VB_0024Local_message = message;
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
						{
							num3 = 6;
						}
						continue;
					case 28:
						obj2 = new _Closure_0024__4_002D1();
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
						{
							num3 = 7;
						}
						continue;
					case 9:
						obj2._0024VB_0024Local_handler = null;
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
						{
							num3 = 25;
						}
						continue;
					case 0:
						pSrECdTohW3RJXSkT3wF.DwUTAOlWLtI(obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_window, obj2._0024VB_0024Local_handler, pSrECdTohW3RJXSkT3wF.erxTo9J3cLx);
						num3 = 13;
						continue;
					case 2:
						obj = new _Closure_0024__4_002D0();
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
						{
							num3 = 1;
						}
						continue;
					case 11:
						obj._0024VB_0024Local_adorner.AddToast(obj._0024VB_0024Local_toast);
						num3 = 26;
						continue;
					case 21:
						if (!flag)
						{
							num3 = 4;
							continue;
						}
						goto case 28;
					case 24:
						obj._0024VB_0024Local_type = type;
						num = 5;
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

	private static ToastAdorner fygkGvXE6P(object P_0)
	{
		int num = 16;
		_Closure_0024__5_002D0 obj = default;
		bool flag3 = default;
		UIElement uIElement = default;
		ToastAdorner result = default;
		bool flag = default;
		bool flag4 = default;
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
						if (num2 != 29)
						{
							if (num2 == 1010)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						odNfyaT0Y14jDdw0PjHR.DwUTAOlWLtI(obj._0024VB_0024Local_window, obj._Lambda_0024__R1, odNfyaT0Y14jDdw0PjHR.RXoT0miRfmr);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
						{
							num3 = 21;
						}
						continue;
					case 21:
						_map[obj._0024VB_0024Local_window] = obj._0024VB_0024Local_ad;
						num3 = 11;
						continue;
					case 0:
						obj._0024VB_0024Local_ad = null;
						num3 = 17;
						continue;
					case 4:
						flag3 = uIElement == null;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
						{
							num3 = 9;
						}
						continue;
					case 22:
						throw new InvalidOperationException(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A68EC01 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31));
					case 3:
						if (flag3)
						{
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
							{
								num3 = 2;
							}
						}
						else
						{
							obj._0024VB_0024Local_layer = fsTijyT0c6jmfh33te13.DwUTAOlWLtI(uIElement, fsTijyT0c6jmfh33te13.NqyT0EGGW6G);
							num3 = 8;
						}
						continue;
					case 1:
					case 13:
					case 18:
						return result;
					case 5:
						if (!flag)
						{
							obj._0024VB_0024Local_ad = new ToastAdorner(uIElement);
							num3 = 7;
							continue;
						}
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
						{
							num3 = 22;
						}
						continue;
					case 11:
						result = obj._0024VB_0024Local_ad;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
						{
							num3 = 18;
						}
						continue;
					case 10:
						if (flag4)
						{
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
							{
								num3 = 28;
							}
							continue;
						}
						goto case 12;
					case 8:
						flag4 = obj._0024VB_0024Local_layer == null;
						num3 = 10;
						continue;
					case 12:
						flag = obj._0024VB_0024Local_layer == null;
						num3 = 5;
						continue;
					case 2:
						throw new InvalidOperationException(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E7ABB6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9));
					case 20:
						if (flag2)
						{
							num3 = 19;
							continue;
						}
						goto case 6;
					case 14:
						obj._0024VB_0024Local_layer = fsTijyT0c6jmfh33te13.DwUTAOlWLtI(uIElement, fsTijyT0c6jmfh33te13.NqyT0EGGW6G);
						num3 = 12;
						continue;
					case 15:
						obj._0024VB_0024Local_window = (Window)P_0;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
						{
							num3 = 1;
						}
						continue;
					case 6:
						uIElement = nDxKC4TnpYfCqV9ENrhf.DwUTAOlWLtI(obj._0024VB_0024Local_window, nDxKC4TnpYfCqV9ENrhf.v50TnVmXTm9) as UIElement;
						num3 = 4;
						continue;
					case 17:
						flag2 = _map.TryGetValue(obj._0024VB_0024Local_window, out obj._0024VB_0024Local_ad);
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
						{
							num3 = 26;
						}
						continue;
					case 7:
						break;
					case 16:
						obj = new _Closure_0024__5_002D0();
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
						{
							num3 = 15;
						}
						continue;
					case 19:
						result = obj._0024VB_0024Local_ad;
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
						{
							num3 = 1;
						}
						continue;
					case 9:
						eNu6ByTTLM2CFmPhnZ8I.DwUTAOlWLtI(obj._0024VB_0024Local_window, eNu6ByTTLM2CFmPhnZ8I.PodTTXD3tDu).Invoke(DispatcherPriority.Loaded, (VB_0024AnonymousDelegate_0)([SpecialName] () =>
						{
						}));
						num3 = 14;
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
			ORP9wLT0DhbwYTS7YjTr.DwUTAOlWLtI(obj._0024VB_0024Local_layer, obj._0024VB_0024Local_ad, ORP9wLT0DhbwYTS7YjTr.GLnT0RpidGc);
			num = 27;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
			{
				num = 29;
			}
		}
	}

	internal static bool PFFG3owiLsba41Wkc8te()
	{
		return iHOyGbwiU0t7dLVhJV4X == null;
	}

	internal static ToastService JkEEeZwiXmGKhswxQMP0()
	{
		return iHOyGbwiU0t7dLVhJV4X;
	}
}
