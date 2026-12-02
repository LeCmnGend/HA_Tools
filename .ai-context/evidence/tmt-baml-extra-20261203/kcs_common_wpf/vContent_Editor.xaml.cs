using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using CYJNnyMJ6nK08TNYbtw;
using CaLgoCrn20WyFcv5wG8;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;
using b3vSW1gwF4lElEDwdse;
using kcs_common;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class vContent_Editor : Window, IComponentConnector
{
	[CompilerGenerated]
	private sealed class VB_0024StateMachine_14_btnAddImageURL_Click : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncVoidMethodBuilder _0024Builder;

		internal object _0024VB_0024Local_sender;

		internal RoutedEventArgs _0024VB_0024Local_e;

		internal vContent_Editor _0024VB_0024Me;

		internal string _0024VB_0024ResumableLocal_url_00240;

		internal (int Width, int Height) _0024VB_0024ResumableLocal_img_size_00241;

		internal int _0024VB_0024ResumableLocal_image_width_00242;

		internal clsFunc_Editor.cSTR_ContentUnit_Info _0024VB_0024ResumableLocal_xobject_00243;

		internal clsFunc_Editor.cSTR_ContentUnit_Info _0024W4;

		internal TaskAwaiter<(int Width, int Height)> _0024A0;

		internal static VB_0024StateMachine_14_btnAddImageURL_Click EvXOKtw3lyl6MM7yrZUy;

		public VB_0024StateMachine_14_btnAddImageURL_Click()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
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
			int num = 2;
			int num6 = default;
			TaskAwaiter<(int, int)> awaiter = default;
			bool flag = default;
			int num4 = default;
			int num9 = default;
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
							if (num2 == 10)
							{
								return;
							}
							goto end_IL_0014;
						case 1:
							try
							{
								int num5;
								if (num4 == 0)
								{
									num5 = 4;
									goto IL_0070;
								}
								goto IL_013d;
								IL_013d:
								_0024VB_0024ResumableLocal_url_00240 = clsFunc.WPF_Get_Input_String(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536F767D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47210A42 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7));
								num5 = 31;
								goto IL_0070;
								IL_0070:
								while (true)
								{
									int num7;
									switch (num5)
									{
									case 12:
										return;
									default:
									{
										if (num6 != 40)
										{
											if (num6 != 1020)
											{
												break;
											}
											goto IL_006c;
										}
										ref AsyncVoidMethodBuilder reference = ref _0024Builder;
										VB_0024StateMachine_14_btnAddImageURL_Click stateMachine = this;
										reference.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
										num7 = 12;
										goto IL_0068;
									}
									case 2:
									case 4:
									case 13:
										num4 = (_0024State = -1);
										num5 = 16;
										continue;
									case 26:
										goto end_IL_0070;
									case 0:
									case 5:
										break;
									case 21:
										_0024A0 = awaiter;
										num7 = 40;
										goto IL_0068;
									case 16:
										awaiter = _0024A0;
										num5 = 22;
										continue;
									case 8:
										_0024W4 = _0024VB_0024ResumableLocal_xobject_00243;
										num5 = 15;
										continue;
									case 17:
									case 23:
										awaiter = DqtYTjrVUVHYF96XQZr.DVlrm16ai1(_0024VB_0024ResumableLocal_url_00240).GetAwaiter();
										num5 = 9;
										continue;
									case 27:
										_0024VB_0024ResumableLocal_image_width_00242 = _0024VB_0024ResumableLocal_img_size_00241.Width;
										num5 = 7;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
										{
											num5 = 12;
										}
										continue;
									case 29:
										_0024W4 = null;
										num5 = 3;
										continue;
									case 10:
										_0024W4.width_org = _0024VB_0024ResumableLocal_img_size_00241.Width;
										num5 = 9;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
										{
											num5 = 14;
										}
										continue;
									case 19:
										if (flag)
										{
											goto end_IL_0070;
										}
										num5 = 14;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
										{
											num5 = 23;
										}
										continue;
									case 14:
										_0024W4.width_edited = _0024VB_0024ResumableLocal_image_width_00242;
										num5 = 11;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
										{
											num5 = 1;
										}
										continue;
									case 9:
										if (awaiter.IsCompleted)
										{
											num5 = 28;
											continue;
										}
										goto case 24;
									case 7:
										_0024VB_0024ResumableLocal_image_width_00242 = zBJRm7Tui4fIckCGvCA0.DwUTAOlWLtI(_0024VB_0024ResumableLocal_image_width_00242, 400, zBJRm7Tui4fIckCGvCA0.BGsTurDxHg3);
										num5 = 18;
										continue;
									case 22:
										_0024A0 = default;
										num5 = 25;
										continue;
									case 18:
										_0024VB_0024ResumableLocal_xobject_00243 = new clsFunc_Editor.cSTR_ContentUnit_Info();
										num5 = 8;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
										{
											num5 = 25;
										}
										continue;
									case 1:
										_0024VB_0024Me.Show_Content();
										num5 = 32;
										continue;
									case 6:
										_0024W4.content = _0024VB_0024ResumableLocal_url_00240;
										num5 = 10;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 != 0)
										{
											num5 = 40;
										}
										continue;
									case 15:
										_0024W4.type = clsFunc_Editor.ENUM_ContentUnit_Type.Image;
										num5 = 6;
										continue;
									case 11:
										_0024W4.img_aspect = new decimal((double)_0024VB_0024ResumableLocal_img_size_00241.Height / (double)_0024VB_0024ResumableLocal_img_size_00241.Width);
										num5 = 29;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
										{
											num5 = 2;
										}
										continue;
									case 31:
										flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_0024VB_0024ResumableLocal_url_00240, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
										num5 = 19;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
										{
											num5 = 0;
										}
										continue;
									case 24:
										num4 = (_0024State = 0);
										num5 = 21;
										continue;
									case 30:
										_0024VB_0024ResumableLocal_xobject_00243.order_id = _0024VB_0024ResumableLocal_xobject_00243.id;
										num5 = 21;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
										{
											num5 = 1;
										}
										continue;
									case 20:
									case 25:
									case 28:
									{
										(int, int) result = awaiter.GetResult();
										awaiter = default;
										_0024VB_0024ResumableLocal_img_size_00241 = result;
										num5 = 27;
										continue;
									}
									case 3:
										_0024VB_0024Me.content_object.Add(_0024VB_0024ResumableLocal_xobject_00243);
										num5 = 30;
										continue;
									case 32:
										goto end_IL_0070;
										IL_006c:
										num5 = num6;
										continue;
										IL_0068:
										num6 = num7;
										goto IL_006c;
									}
									goto IL_013d;
									continue;
									end_IL_0070:
									break;
								}
							}
							catch (Exception ex)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception ex2 = ex;
								int num8 = 1;
								while (true)
								{
									switch (num8)
									{
									case 0:
										return;
									default:
										switch (num9)
										{
										default:
											return;
										case 990:
											break;
										case 10:
											CUOInSTHgacMP81uUDK9.DwUTAOlWLtI(ref _0024Builder, ex2, CUOInSTHgacMP81uUDK9.dIPTHdMLOQi);
											num8 = 2;
											goto end_IL_05b1;
										}
										goto IL_05ad;
									case 1:
									{
										_0024State = -2;
										int num10 = 3;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
										{
											num10 = 10;
										}
										num9 = num10;
										goto IL_05ad;
									}
									case 2:
										{
											OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
											num8 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
											{
												num8 = 8;
											}
											break;
										}
										IL_05ad:
										num8 = num9;
										break;
										end_IL_05b1:
										break;
									}
								}
							}
							goto case 3;
						case 0:
							break;
						case 2:
							num4 = _0024State;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
							{
								num3 = 3;
							}
							continue;
						case 3:
							num4 = (_0024State = -2);
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
							{
								num3 = 0;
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
				while (num2 == 991);
				WAjgZBTH6BTvAamPk5t0.DwUTAOlWLtI(ref _0024Builder, WAjgZBTH6BTvAamPk5t0.sTuTHOOuBiy);
				num = 10;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
				{
					num = 6;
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

		static VB_0024StateMachine_14_btnAddImageURL_Click()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool GgN234w3WNggF2lOdKS3()
		{
			return EvXOKtw3lyl6MM7yrZUy == null;
		}

		internal static VB_0024StateMachine_14_btnAddImageURL_Click tVUH2Bw3PBY69im6Bytr()
		{
			return EvXOKtw3lyl6MM7yrZUy;
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _Closure_0024__
	{
		public static readonly _Closure_0024__ _0024I;

		public static Func<clsFunc_Editor.cSTR_ContentUnit_Info, int> _0024I8_002D0;

		public static Func<clsFunc_Editor.cSTR_ContentUnit_Info, int> _0024I9_002D1;

		public static Func<clsFunc_Editor.cSTR_ContentUnit_Info, int> _0024I9_002D2;

		internal static _Closure_0024__ vGlsBLw3SEpFD0Rm2dYq;

		public _Closure_0024__()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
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

		static _Closure_0024__()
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
								goto case 3;
							}
							DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
							{
								num3 = 7;
							}
							continue;
						case 0:
							return;
						case 2:
							break;
						case 3:
							Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
							{
								num3 = 1;
							}
							continue;
						case 1:
							_0024I = new _Closure_0024__();
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
							{
								num3 = 0;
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
				DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
				num = 10;
			}
		}

		[SpecialName]
		internal int _Lambda_0024__8_002D0(clsFunc_Editor.cSTR_ContentUnit_Info x)
		{
			int num = 2;
			int order_id = default;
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
						order_id = x.order_id;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
						{
							num2 = 2;
						}
						continue;
					case 0:
					case 1:
						break;
					}
					goto IL_0084;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0084;
					IL_0084:
					return order_id;
				}
			}
		}

		[SpecialName]
		internal int _Lambda_0024__9_002D1(clsFunc_Editor.cSTR_ContentUnit_Info x)
		{
			int num = 1;
			int order_id = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						goto IL_0025;
					case 0:
					case 2:
						return order_id;
					case 1:
						break;
					}
					goto IL_005f;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_005f;
					IL_005f:
					order_id = x.order_id;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
					{
						num2 = 5;
					}
				}
			}
		}

		[SpecialName]
		internal int _Lambda_0024__9_002D2(clsFunc_Editor.cSTR_ContentUnit_Info x)
		{
			int num = 1;
			int order_id = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						goto IL_0025;
					case 0:
					case 2:
						return order_id;
					case 1:
						break;
					}
					goto IL_005f;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_005f;
					IL_005f:
					order_id = x.order_id;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
					{
						num2 = 1;
					}
				}
			}
		}

		internal static bool UqOGeqw3ztm1K3OVPWq7()
		{
			return vGlsBLw3SEpFD0Rm2dYq == null;
		}

		internal static _Closure_0024__ YPp8jqwuA8C4lCc69T0v()
		{
			return vGlsBLw3SEpFD0Rm2dYq;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__13_002D0
	{
		public string _0024VB_0024Local_local_path;

		public clsFunc_Editor.cSTR_ContentUnit_Info _0024VB_0024Local_xobject;

		public vContent_Editor _0024VB_0024Me;

		internal static _Closure_0024__13_002D0 LWMypIwuTfseZg5cN1Ru;

		public _Closure_0024__13_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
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
		internal void _Lambda_0024__0()
		{
			int num = 1;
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
							if (num2 == 13)
							{
								return;
							}
							goto IL_0043;
						case 3:
							return;
						case 0:
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
							{
								num3 = 10;
							}
							continue;
						case 2:
							if (flag)
							{
								return;
							}
							num3 = 6;
							continue;
						case 5:
						case 6:
							_0024VB_0024Local_xobject.content = text;
							num3 = 4;
							continue;
						case 4:
							goto end_IL_0010;
						case 1:
							break;
						}
						goto IL_00f6;
						IL_0043:
						if (num2 == 994)
						{
							break;
						}
						goto IL_00f6;
						IL_00f6:
						text = clsFunc_Net.Http_Upload_Image_KCS(_0024VB_0024Local_local_path, 2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BB4251 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b));
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
						{
							num3 = 0;
						}
					}
					continue;
					end_IL_0010:
					break;
				}
				Voq9YGTKcx5VcEdn9fI3.DwUTAOlWLtI(_0024VB_0024Me, Voq9YGTKcx5VcEdn9fI3.YbtTKEVL2gV).Invoke([SpecialName] () =>
				{
					int num4 = 1;
					do
					{
						int num5 = num4;
						while (true)
						{
							switch (num5)
							{
							case 1:
								LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(_0024VB_0024Me.mainProcessBar, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
								num5 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
								{
									num5 = 3;
								}
								continue;
							case 0:
								return;
							}
							break;
						}
					}
					while (num4 == 989);
				});
				num = 13;
			}
		}

		static _Closure_0024__13_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool mh2g6rwuwW13YpZ2su8y()
		{
			return LWMypIwuTfseZg5cN1Ru == null;
		}

		internal static _Closure_0024__13_002D0 GwUxG5wuofghWxdq33w1()
		{
			return LWMypIwuTfseZg5cN1Ru;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__9_002D0
	{
		public clsFunc_Editor.cSTR_ContentUnit_Info _0024VB_0024Local_xobject;

		internal static _Closure_0024__9_002D0 PKZTNLwuIg6k9QhLIcJb;

		public _Closure_0024__9_002D0(_Closure_0024__9_002D0 arg0)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
			{
				num = 4;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 991)
					{
						num = num2;
						continue;
					}
					return;
				case 1:
					if (arg0 == null)
					{
						num = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
						{
							num = 9;
						}
						continue;
					}
					break;
				case 3:
					break;
				case 0:
					return;
				case 2:
					return;
				}
				_0024VB_0024Local_xobject = arg0._0024VB_0024Local_xobject;
				num = 2;
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__0(clsFunc_Editor.cSTR_ContentUnit_Info x)
		{
			int num = 1;
			bool result = default;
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
						result = x.order_id < _0024VB_0024Local_xobject.order_id;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
						{
							num2 = 5;
						}
						continue;
					case 0:
					case 2:
						break;
					}
					goto IL_006d;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_006d;
					IL_006d:
					return result;
				}
			}
		}

		static _Closure_0024__9_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool AOeLVZwuhTVc1Ku5eood()
		{
			return PKZTNLwuIg6k9QhLIcJb == null;
		}

		internal static _Closure_0024__9_002D0 aAZ4pgwu9vlA4EAVxpl3()
		{
			return PKZTNLwuIg6k9QhLIcJb;
		}
	}

	public string result_title;

	public bool result_status;

	public string result_content;

	public string result_html;

	public string submit_confirm;

	private clsFunc_Editor.KCS_ContentObject content_object;

	[AccessedThroughProperty("borMain")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Border _borMain;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblForm_Title")]
	private TextBlock _lblForm_Title;

	[AccessedThroughProperty("txtName")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBox _txtName;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("scrItems")]
	[CompilerGenerated]
	private ScrollViewer _scrItems;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("gridContent")]
	private Grid _gridContent;

	[AccessedThroughProperty("mainProcessBar")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private ProgressBar _mainProcessBar;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkIsStatus")]
	[CompilerGenerated]
	private CheckBox _chkIsStatus;

	internal static vContent_Editor X6ZBEPwyishNu076S3Kx;

	internal virtual Border borMain
	{
		[CompilerGenerated]
		get
		{
			return _borMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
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
						_borMain = value;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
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

	internal virtual TextBlock lblForm_Title
	{
		[CompilerGenerated]
		get
		{
			return _lblForm_Title;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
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
					_lblForm_Title = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
					{
						num2 = 5;
					}
				}
			}
		}
	}

	internal virtual TextBox txtName
	{
		[CompilerGenerated]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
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
						_txtName = value;
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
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

	internal virtual ScrollViewer scrItems
	{
		[CompilerGenerated]
		get
		{
			return _scrItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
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
					_scrItems = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
					{
						num2 = 3;
					}
				}
			}
		}
	}

	internal virtual Grid gridContent
	{
		[CompilerGenerated]
		get
		{
			return _gridContent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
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
						_gridContent = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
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

	internal virtual ProgressBar mainProcessBar
	{
		[CompilerGenerated]
		get
		{
			return _mainProcessBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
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
						_mainProcessBar = value;
						num2 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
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

	internal virtual CheckBox chkIsStatus
	{
		[CompilerGenerated]
		get
		{
			return _chkIsStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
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
					_chkIsStatus = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	private void R78rtvjX2A(object P_0, MouseButtonEventArgs P_1)
	{
		int num = 2;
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
						if (num2 != 10)
						{
							goto end_IL_0014;
						}
						if (!flag)
						{
							num3 = 3;
							continue;
						}
						goto case 1;
					case 0:
						return;
					case 3:
						return;
					case 1:
						LuwaZSTh7Wwm2CoIsuyg.DwUTAOlWLtI(this, LuwaZSTh7Wwm2CoIsuyg.avpThyJ38Cf);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
						{
							num3 = 0;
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
				if (num2 != 991)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
			flag = XsfRGDThxO6n5u4PkMwJ.DwUTAOlWLtI(P_1, XsfRGDThxO6n5u4PkMwJ.MdVTh4jjbkU) == MouseButton.Left;
			num = 9;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
			{
				num = 10;
			}
		}
	}

	public vContent_Editor(string content_string)
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 3;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
		{
			num = 2;
		}
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num2 != 13)
				{
					if (num2 != 993)
					{
						break;
					}
					goto IL_004f;
				}
				content_object = new clsFunc_Editor.KCS_ContentObject();
				num = 2;
				continue;
			case 3:
				submit_confirm = "";
				num2 = 13;
				goto IL_004f;
			case 0:
				LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(mainProcessBar, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
				num = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
				{
					num = 11;
				}
				continue;
			case 4:
				return;
			case 2:
				InitializeComponent();
				num = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
				{
					num = 11;
				}
				continue;
			case 5:
				Show_Content();
				num = 4;
				continue;
			case 1:
				break;
				IL_004f:
				num = num2;
				continue;
			}
			content_object = new clsFunc_Editor.KCS_ContentObject(content_string);
			num = 5;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
			{
				num = 0;
			}
		}
	}

	public void Show_Content()
	{
		int num = 3;
		List<clsFunc_Editor.cSTR_ContentUnit_Info>.Enumerator enumerator = default;
		ctrContentUnit_Button ctrContentUnit_Button2 = default;
		int num6 = default;
		ctrContentUnit_Text_v2 ctrContentUnit_Text_v3 = default;
		clsFunc_Editor.cSTR_ContentUnit_Info current = default;
		ctrContentUnit_Header ctrContentUnit_Header2 = default;
		clsFunc_Editor.ENUM_ContentUnit_Type type = default;
		bool flag2 = default;
		ctrContentUnit_Youtube ctrContentUnit_Youtube2 = default;
		RowDefinition rowDefinition = default;
		bool flag = default;
		ctrContentUnit_Image ctrContentUnit_Image2 = default;
		int num8 = default;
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
					goto case 3;
				case 3:
					zABfisTKDPP1fMDttOWb.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(gridContent, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), zABfisTKDPP1fMDttOWb.dS8TKRLMuFf);
					num2 = 2;
					break;
				case 1:
					try
					{
						enumerator = content_object.OrderBy([SpecialName] (clsFunc_Editor.cSTR_ContentUnit_Info x) =>
						{
							int num9 = 2;
							int order_id = default;
							while (true)
							{
								int num10 = num9;
								while (true)
								{
									switch (num10)
									{
									default:
										goto IL_0025;
									case 2:
										order_id = x.order_id;
										num10 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
										{
											num10 = 2;
										}
										continue;
									case 0:
									case 1:
										break;
									}
									goto IL_0084;
									IL_0025:
									if (num9 == 990)
									{
										break;
									}
									goto IL_0084;
									IL_0084:
									return order_id;
								}
							}
						}).ToList().GetEnumerator();
						int num3 = 16;
						while (true)
						{
							int num4 = num3;
							while (true)
							{
								int num5 = num4;
								while (true)
								{
									switch (num5)
									{
									default:
										if (num4 != 53)
										{
											if (num4 == 1033)
											{
												goto end_IL_00bf;
											}
											goto case 19;
										}
										voF0psThgT6qEwdq5Iov.DwUTAOlWLtI(ctrContentUnit_Button2, num6, voF0psThgT6qEwdq5Iov.FdWThd8pAgk);
										num5 = 6;
										continue;
									case 14:
										ctrContentUnit_Text_v3 = new ctrContentUnit_Text_v2(current);
										num5 = 24;
										continue;
									case 4:
									case 42:
										ctrContentUnit_Header2 = new ctrContentUnit_Header(current);
										num3 = 27;
										break;
									case 5:
										switch (type)
										{
										case clsFunc_Editor.ENUM_ContentUnit_Type.Image:
											goto IL_0287;
										case clsFunc_Editor.ENUM_ContentUnit_Type.Youtube_Clip:
											goto IL_05a3;
										case clsFunc_Editor.ENUM_ContentUnit_Type.Text:
											goto IL_0668;
										}
										num5 = 17;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
										{
											num5 = 13;
										}
										continue;
									case 0:
									case 1:
									case 8:
									case 16:
									case 20:
									case 41:
									case 44:
									case 45:
										flag2 = enumerator.MoveNext();
										num5 = 29;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
										{
											num5 = 27;
										}
										continue;
									case 19:
										IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(gridContent, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), ctrContentUnit_Text_v3, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
										num5 = 8;
										continue;
									case 30:
										goto IL_0287;
									case 33:
										voF0psThgT6qEwdq5Iov.DwUTAOlWLtI(ctrContentUnit_Header2, num6, voF0psThgT6qEwdq5Iov.FdWThd8pAgk);
										num5 = 12;
										continue;
									case 22:
										ctrContentUnit_Youtube2.Do_Delete_Click += Do_Delete_Click;
										num5 = 42;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
										{
											num5 = 10;
										}
										continue;
									case 43:
										IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(gridContent, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), ctrContentUnit_Youtube2, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
										num5 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
										{
											num5 = 5;
										}
										continue;
									case 32:
										ctrContentUnit_Button2.Do_MoveUp_Click += Do_MoveUp_Click;
										num5 = 38;
										continue;
									case 3:
										ctrContentUnit_Button2 = new ctrContentUnit_Button(current);
										num5 = 32;
										continue;
									case 26:
										ctrContentUnit_Header2.Do_Delete_Click += Do_Delete_Click;
										num5 = 33;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
										{
											num5 = 22;
										}
										continue;
									case 28:
										ctrContentUnit_Text_v3.Do_Delete_Click += Do_Delete_Click;
										num5 = 18;
										continue;
									case 18:
										voF0psThgT6qEwdq5Iov.DwUTAOlWLtI(ctrContentUnit_Text_v3, num6, voF0psThgT6qEwdq5Iov.FdWThd8pAgk);
										num3 = 19;
										break;
									case 27:
										ctrContentUnit_Header2.Do_MoveUp_Click += Do_MoveUp_Click;
										num5 = 26;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
										{
											num5 = 32;
										}
										continue;
									case 29:
										if (!flag2)
										{
											num5 = 12;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
											{
												num5 = 7;
											}
											continue;
										}
										goto case 23;
									case 15:
										T1G4cfThuZCjjqcUcqgw.DwUTAOlWLtI(F7LSocThigm7LgplUvnC.DwUTAOlWLtI(gridContent, F7LSocThigm7LgplUvnC.HipThrELmyJ), rowDefinition, T1G4cfThuZCjjqcUcqgw.Si9ThCP8PON);
										num5 = 17;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
										{
											num5 = 5;
										}
										continue;
									case 2:
										if (!flag)
										{
											num5 = 36;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
											{
												num5 = 4;
											}
											continue;
										}
										goto case 14;
									case 38:
										ctrContentUnit_Button2.Do_Delete_Click += Do_Delete_Click;
										num3 = 53;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
										{
											num3 = 10;
										}
										break;
									case 6:
										IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(gridContent, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), ctrContentUnit_Button2, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
										num5 = 41;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
										{
											num5 = 8;
										}
										continue;
									case 39:
										IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(gridContent, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), ctrContentUnit_Image2, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
										num5 = 53;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
										{
											num5 = 1;
										}
										continue;
									case 40:
										nNoYXoTVYryRhRZhTS8G.DwUTAOlWLtI(rowDefinition, new GridLength(1.0, GridUnitType.Auto), nNoYXoTVYryRhRZhTS8G.hg3TVmP7qQs);
										num5 = 15;
										continue;
									case 37:
										goto IL_05a3;
									case 35:
										type = current.type;
										num5 = 5;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
										{
											num5 = 38;
										}
										continue;
									case 34:
										ctrContentUnit_Youtube2.Do_MoveUp_Click += Do_MoveUp_Click;
										num3 = 22;
										break;
									case 36:
										ctrContentUnit_Image2.Do_Delete_Click += Do_Delete_Click;
										num5 = 9;
										continue;
									case 13:
									case 31:
										if (type != clsFunc_Editor.ENUM_ContentUnit_Type.Button)
										{
											num5 = 44;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
											{
												num5 = 26;
											}
											continue;
										}
										goto case 3;
									case 11:
										goto IL_0668;
									case 10:
										voF0psThgT6qEwdq5Iov.DwUTAOlWLtI(ctrContentUnit_Youtube2, num6, voF0psThgT6qEwdq5Iov.FdWThd8pAgk);
										num3 = 43;
										break;
									case 17:
										num6 = checked(wM2bQgTVtIUTv8ORNyyV.DwUTAOlWLtI(F7LSocThigm7LgplUvnC.DwUTAOlWLtI(gridContent, F7LSocThigm7LgplUvnC.HipThrELmyJ), wM2bQgTVtIUTv8ORNyyV.RGFTVqynT4K) - 1);
										num5 = 35;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
										{
											num5 = 7;
										}
										continue;
									case 23:
										current = enumerator.Current;
										num5 = 21;
										continue;
									case 25:
										ctrContentUnit_Image2.Do_MoveUp_Click += Do_MoveUp_Click;
										num5 = 36;
										continue;
									case 12:
										IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(gridContent, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), ctrContentUnit_Header2, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
										num5 = 45;
										continue;
									case 9:
										voF0psThgT6qEwdq5Iov.DwUTAOlWLtI(ctrContentUnit_Image2, num6, voF0psThgT6qEwdq5Iov.FdWThd8pAgk);
										num5 = 39;
										continue;
									case 21:
										rowDefinition = new RowDefinition();
										num5 = 40;
										continue;
									case 24:
										ctrContentUnit_Text_v3.Do_MoveUp_Click += Do_MoveUp_Click;
										num5 = 40;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
										{
											num5 = 28;
										}
										continue;
									case 7:
										return;
										IL_0287:
										ctrContentUnit_Image2 = new ctrContentUnit_Image(current);
										num5 = 25;
										continue;
										IL_0668:
										flag = current.text_format == clsFunc_Editor.ENUM_HeaderLevel.None;
										num5 = 2;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
										{
											num5 = 53;
										}
										continue;
										IL_05a3:
										ctrContentUnit_Youtube2 = new ctrContentUnit_Youtube(current);
										num5 = 34;
										continue;
									}
									goto end_IL_00bb;
									continue;
									end_IL_00bf:
									break;
								}
								continue;
								end_IL_00bb:
								break;
							}
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						int num7 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
						{
							num7 = 4;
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
				case 0:
					return;
				case 2:
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
					{
						num2 = 8;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public void Do_MoveUp_Click(clsFunc_Editor.cSTR_ContentUnit_Info xobject)
	{
		int num = 1;
		bool flag2 = default;
		_Closure_0024__9_002D0 obj = default;
		clsFunc_Editor.cSTR_ContentUnit_Info cSTR_ContentUnit_Info2 = default;
		object Value_ = default;
		clsFunc_Editor.cSTR_ContentUnit_Info cSTR_ContentUnit_Info = default;
		List<clsFunc_Editor.cSTR_ContentUnit_Info>.Enumerator enumerator = default;
		int num6 = default;
		clsFunc_Editor.cSTR_ContentUnit_Info current = default;
		int num4 = default;
		bool flag = default;
		int num8 = default;
		object Value_2 = default;
		clsFunc_Editor.cSTR_ContentUnit_Info cSTR_ContentUnit_Info3 = default;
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
							goto case 8;
						}
						if (flag2)
						{
							num = 6;
							break;
						}
						return;
					case 10:
						Show_Content();
						num3 = 5;
						continue;
					case 1:
						obj = new _Closure_0024__9_002D0(obj);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						obj._0024VB_0024Local_xobject = xobject;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
						{
							num3 = 2;
						}
						continue;
					case 8:
						cSTR_ContentUnit_Info2.order_id = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(Value_, qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
						num = 10;
						break;
					case 3:
						flag2 = cSTR_ContentUnit_Info != null;
						num = 18;
						break;
					case 6:
						Value_ = (cSTR_ContentUnit_Info2 = cSTR_ContentUnit_Info).order_id;
						num3 = 9;
						continue;
					case 4:
						try
						{
							enumerator = content_object.OrderBy((_Closure_0024__._0024I9_002D2 == null) ? (_Closure_0024__._0024I9_002D2 = [SpecialName] (clsFunc_Editor.cSTR_ContentUnit_Info x) =>
							{
								int num9 = 1;
								int order_id = default;
								while (true)
								{
									int num10 = num9;
									while (true)
									{
										switch (num10)
										{
										default:
											goto IL_0025;
										case 0:
										case 2:
											return order_id;
										case 1:
											break;
										}
										goto IL_005f;
										IL_0025:
										if (num9 == 990)
										{
											break;
										}
										goto IL_005f;
										IL_005f:
										order_id = x.order_id;
										num10 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
										{
											num10 = 1;
										}
									}
								}
							}) : _Closure_0024__._0024I9_002D2).ToList().GetEnumerator();
							int num5 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
							{
								num5 = 12;
							}
							while (true)
							{
								switch (num5)
								{
								default:
									if (num6 != 13)
									{
										if (num6 == 993)
										{
											goto IL_019a;
										}
										goto case 1;
									}
									current.order_id = num4;
									num5 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
									{
										num5 = 1;
									}
									break;
								case 3:
									current = enumerator.Current;
									num5 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb != 0)
									{
										num5 = 9;
									}
									break;
								case 1:
								case 2:
									flag = enumerator.MoveNext();
									num5 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
									{
										num5 = 13;
									}
									break;
								case 0:
									num4 = checked(num4 + 1);
									num6 = 13;
									goto IL_019a;
								case 5:
									if (!flag)
									{
										num5 = 4;
										break;
									}
									goto case 3;
								case 4:
									return;
									IL_019a:
									num5 = num6;
									break;
								}
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num7 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
							{
								num7 = 0;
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
					case 9:
						Value_2 = (cSTR_ContentUnit_Info3 = obj._0024VB_0024Local_xobject).order_id;
						Helper_Func.Trao_Doi_Gia_Tri(ref Value_, ref Value_2);
						num3 = 7;
						continue;
					case 7:
						cSTR_ContentUnit_Info3.order_id = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(Value_2, qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
						num = 8;
						break;
					case 5:
						num4 = 0;
						num = 4;
						break;
					case 11:
						return;
					case 2:
						cSTR_ContentUnit_Info = content_object.Where(obj._Lambda_0024__0).OrderByDescending([SpecialName] (clsFunc_Editor.cSTR_ContentUnit_Info x) =>
						{
							int num9 = 1;
							int order_id = default;
							while (true)
							{
								int num10 = num9;
								while (true)
								{
									switch (num10)
									{
									default:
										goto IL_0025;
									case 0:
									case 2:
										return order_id;
									case 1:
										break;
									}
									goto IL_005f;
									IL_0025:
									if (num9 == 990)
									{
										break;
									}
									goto IL_005f;
									IL_005f:
									order_id = x.order_id;
									num10 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
									{
										num10 = 5;
									}
								}
							}
						}).FirstOrDefault();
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
		}
	}

	public void Do_Delete_Click(clsFunc_Editor.cSTR_ContentUnit_Info xobject)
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
					if (num == 990)
					{
						goto end_IL_0014;
					}
					goto case 0;
				case 2:
					return;
				case 0:
					Show_Content();
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
					{
						num2 = 2;
					}
					break;
				case 1:
					content_object.Remove(xobject);
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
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

	private void ScNrqBFQ1k(object P_0, RoutedEventArgs P_1)
	{
		int num = 5;
		clsFunc_Editor.cSTR_ContentUnit_Info cSTR_ContentUnit_Info = default;
		bool? flag3 = default;
		bool? flag2 = default;
		vHeader_Editor vHeader_Editor2 = default;
		bool valueOrDefault = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					bool? flag;
					switch (num3)
					{
					default:
						if (num2 != 20)
						{
							if (num2 == 1001)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						content_object.Add(cSTR_ContentUnit_Info);
						num3 = 7;
						continue;
					case 1:
						Show_Content();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num3 = 16;
						}
						continue;
					case 11:
						flag3 = null;
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
						{
							num3 = 19;
						}
						continue;
					case 0:
						return;
					case 9:
						return;
					case 4:
						flag2 = jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vHeader_Editor2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
						{
							num3 = 3;
						}
						continue;
					case 3:
						if (flag2.HasValue)
						{
							num = 6;
							break;
						}
						goto case 11;
					case 5:
						vHeader_Editor2 = new vHeader_Editor("", clsFunc_Editor.ENUM_HeaderLevel.H2);
						num3 = 4;
						continue;
					case 8:
						flag = flag3;
						goto IL_0217;
					case 12:
						valueOrDefault = flag2 == true;
						num3 = 10;
						continue;
					case 2:
					case 13:
						cSTR_ContentUnit_Info = new clsFunc_Editor.cSTR_ContentUnit_Info
						{
							type = clsFunc_Editor.ENUM_ContentUnit_Type.Text,
							text_format = vHeader_Editor2.result_level,
							content = vHeader_Editor2.result_content
						};
						num = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
						{
							num = 20;
						}
						break;
					case 10:
						if (valueOrDefault)
						{
							return;
						}
						num3 = 2;
						continue;
					case 7:
						cSTR_ContentUnit_Info.order_id = cSTR_ContentUnit_Info.id;
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
						{
							num3 = 1;
						}
						continue;
					case 6:
						{
							flag = flag2 != true;
							goto IL_0217;
						}
						IL_0217:
						flag2 = flag;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
						{
							num3 = 12;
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

	private void vPrrfdaRWN(object P_0, RoutedEventArgs P_1)
	{
		int num = 7;
		bool valueOrDefault = default;
		bool? flag2 = default;
		bool? flag3 = default;
		vText_Editor vText_Editor2 = default;
		clsFunc_Editor.cSTR_ContentUnit_Info xobject = default;
		while (true)
		{
			int num2 = num;
			bool? flag;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					default:
						if (num2 != 20)
						{
							if (num2 == 1001)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						valueOrDefault = flag2 == true;
						num3 = 12;
						continue;
					case 10:
						return;
					case 11:
						flag3 = null;
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
						{
							num3 = 2;
						}
						continue;
					case 12:
						if (valueOrDefault)
						{
							return;
						}
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num3 = 18;
						}
						continue;
					case 0:
						if (flag2.HasValue)
						{
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto case 11;
					case 3:
						Show_Content();
						num3 = 5;
						continue;
					case 6:
						flag2 = jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vText_Editor2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
						{
							num3 = 0;
						}
						continue;
					case 5:
						return;
					case 7:
						vText_Editor2 = new vText_Editor(null);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
						{
							num3 = 6;
						}
						continue;
					case 8:
						xobject.order_id = xobject.id;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
						{
							num3 = 3;
						}
						continue;
					case 13:
						content_object.Add(xobject);
						num3 = 8;
						continue;
					case 4:
					case 9:
						xobject = vText_Editor2.xobject;
						num3 = 13;
						continue;
					case 2:
						flag = flag3;
						break;
					case 1:
						flag = flag2 != true;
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
			flag2 = flag;
			num = 20;
		}
	}

	private void ANqrs2BFNG(object P_0, RoutedEventArgs P_1)
	{
		int num = 26;
		OpenFileDialog openFileDialog = default;
		_Closure_0024__13_002D0 obj = default;
		bool? flag3 = default;
		int num4 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point = default;
		clsFunc_Editor.cSTR_ContentUnit_Info cSTR_ContentUnit_Info = default;
		bool valueOrDefault = default;
		bool? flag = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					bool? flag2;
					switch (num3)
					{
					default:
					{
						if (num2 != 35)
						{
							if (num2 == 1016)
							{
								goto end_IL_0014;
							}
							goto case 23;
						}
						OpenFileDialog openFileDialog2 = new OpenFileDialog();
						WqqnPnToPsSk2g2ilm65.DwUTAOlWLtI(openFileDialog2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755AE158 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), WqqnPnToPsSk2g2ilm65.HB1ToS60VZi);
						openFileDialog = openFileDialog2;
						num3 = 5;
						continue;
					}
					case 26:
						obj = new _Closure_0024__13_002D0();
						num3 = 25;
						continue;
					case 21:
						flag3 = null;
						num3 = 13;
						continue;
					case 9:
						num4 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(cSTR_Point.X, PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
						num = 19;
						break;
					case 25:
						obj._0024VB_0024Me = this;
						num = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
						{
							num = 35;
						}
						break;
					case 4:
						cSTR_ContentUnit_Info.width_org = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(cSTR_Point.X, PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
						{
							num3 = 3;
						}
						continue;
					case 14:
						obj._0024VB_0024Local_xobject.order_id = obj._0024VB_0024Local_xobject.id;
						num3 = 20;
						continue;
					case 19:
						num4 = zBJRm7Tui4fIckCGvCA0.DwUTAOlWLtI(num4, 400, zBJRm7Tui4fIckCGvCA0.BGsTurDxHg3);
						num3 = 7;
						continue;
					case 20:
						Show_Content();
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
						{
							num3 = 20;
						}
						continue;
					case 11:
						return;
					case 27:
						return;
					case 16:
						cSTR_ContentUnit_Info.type = clsFunc_Editor.ENUM_ContentUnit_Type.Image;
						num3 = 12;
						continue;
					case 17:
						cSTR_ContentUnit_Info = null;
						num3 = 28;
						continue;
					case 24:
						valueOrDefault = flag == true;
						num3 = 10;
						continue;
					case 10:
						if (valueOrDefault)
						{
							return;
						}
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
						{
							num3 = 18;
						}
						continue;
					case 1:
						cSTR_ContentUnit_Info.img_aspect = VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(cSTR_Point.Y, cSTR_Point.X, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw);
						num3 = 33;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
						{
							num3 = 17;
						}
						continue;
					case 6:
						cSTR_ContentUnit_Info = obj._0024VB_0024Local_xobject;
						num3 = 16;
						continue;
					case 13:
						flag2 = flag3;
						goto IL_0451;
					case 28:
						content_object.Add(obj._0024VB_0024Local_xobject);
						num3 = 26;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
						{
							num3 = 14;
						}
						continue;
					case 8:
						cSTR_Point = clsFunc.WPF_Get_Image_Size(obj._0024VB_0024Local_local_path);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
						{
							num3 = 29;
						}
						continue;
					case 12:
						cSTR_ContentUnit_Info.local_path = obj._0024VB_0024Local_local_path;
						num3 = 4;
						continue;
					case 0:
						GN9v7gTVfChordAS3ZVv.DwUTAOlWLtI(obj._Lambda_0024__0, GN9v7gTVfChordAS3ZVv.fDcTVsjwVlb);
						num3 = 11;
						continue;
					case 15:
					case 22:
						obj._0024VB_0024Local_local_path = ALsx0YTIolnvUUZL0v66.DwUTAOlWLtI(openFileDialog, ALsx0YTIolnvUUZL0v66.vo0TII8levO);
						num3 = 8;
						continue;
					case 2:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(mainProcessBar, (Visibility)byte.MaxValue, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
						{
							num3 = 0;
						}
						continue;
					case 5:
						flag = voqOPPTITExUBC5xA2VI.DwUTAOlWLtI(openFileDialog, voqOPPTITExUBC5xA2VI.TCcTIw28TCI);
						num3 = 18;
						continue;
					case 7:
						obj._0024VB_0024Local_xobject = new clsFunc_Editor.cSTR_ContentUnit_Info();
						num3 = 6;
						continue;
					case 18:
						if (flag.HasValue)
						{
							num3 = 23;
							continue;
						}
						goto case 21;
					case 3:
						cSTR_ContentUnit_Info.width_edited = num4;
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
						{
							num3 = 1;
						}
						continue;
					case 23:
						{
							flag2 = flag != true;
							goto IL_0451;
						}
						IL_0451:
						flag = flag2;
						num = 24;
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

	[DebuggerStepThrough]
	[AsyncStateMachine(typeof(VB_0024StateMachine_14_btnAddImageURL_Click))]
	private void x3BrauZTQ5(object P_0, RoutedEventArgs P_1)
	{
		int num = 5;
		VB_0024StateMachine_14_btnAddImageURL_Click stateMachine = default;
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
							goto case 6;
						}
						stateMachine._0024Builder.Start(ref stateMachine);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
						{
							num3 = 6;
						}
						continue;
					case 4:
						stateMachine._0024VB_0024Me = this;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
						{
							num3 = 6;
						}
						continue;
					case 6:
						stateMachine._0024VB_0024Local_sender = P_0;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
						{
							num3 = 11;
						}
						continue;
					case 3:
						break;
					case 0:
						return;
					case 5:
						stateMachine = new VB_0024StateMachine_14_btnAddImageURL_Click();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
						{
							num3 = 4;
						}
						continue;
					case 1:
						stateMachine._0024VB_0024Local_e = P_1;
						num3 = 2;
						continue;
					case 2:
						stateMachine._0024State = -1;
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
			stateMachine._0024Builder = P87iJmTwT3gDMTa9e47p.DwUTAOlWLtI(P87iJmTwT3gDMTa9e47p.AvATwwmtFJW);
			num = 13;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
			{
				num = 2;
			}
		}
	}

	private void OCsreStHWL(object P_0, RoutedEventArgs P_1)
	{
		int num = 10;
		clsFunc_Editor.cSTR_ContentUnit_Info cSTR_ContentUnit_Info2 = default;
		string text = default;
		clsFunc_Editor.cSTR_ContentUnit_Info cSTR_ContentUnit_Info = default;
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
						if (num2 != 21)
						{
							if (num2 == 1002)
							{
								goto end_IL_0014;
							}
							goto case 13;
						}
						cSTR_ContentUnit_Info2.content = text;
						num3 = 11;
						continue;
					case 10:
						text = clsFunc.WPF_Get_Input_String(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x73008152 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x79522595 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f));
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
						{
							num3 = 9;
						}
						continue;
					case 8:
						goto end_IL_0010;
					case 0:
						Show_Content();
						num3 = 7;
						continue;
					case 11:
						cSTR_ContentUnit_Info2.img_aspect = 0.525m;
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
						return;
					case 5:
						cSTR_ContentUnit_Info.order_id = cSTR_ContentUnit_Info.id;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
						{
							num3 = 16;
						}
						continue;
					case 2:
					case 3:
						cSTR_ContentUnit_Info = new clsFunc_Editor.cSTR_ContentUnit_Info();
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb != 0)
						{
							num3 = 9;
						}
						continue;
					case 1:
						cSTR_ContentUnit_Info2 = null;
						num3 = 12;
						continue;
					case 7:
						return;
					case 12:
						content_object.Add(cSTR_ContentUnit_Info);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
						{
							num3 = 19;
						}
						continue;
					case 14:
						num4 = ((P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) ? 1 : 0);
						break;
					case 9:
						if (text != null)
						{
							num3 = 21;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
							{
								num3 = 14;
							}
							continue;
						}
						num4 = 1;
						break;
					case 6:
						if (flag)
						{
							return;
						}
						num3 = 3;
						continue;
					case 13:
						cSTR_ContentUnit_Info2 = cSTR_ContentUnit_Info;
						num3 = 8;
						continue;
					}
					flag = (byte)num4 != 0;
					num3 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
					{
						num3 = 6;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			cSTR_ContentUnit_Info2.type = clsFunc_Editor.ENUM_ContentUnit_Type.Youtube_Clip;
			num = 21;
		}
	}

	private void Qc8rMn20x5(object P_0, RoutedEventArgs P_1)
	{
		int num = 5;
		bool? flag2 = default;
		bool valueOrDefault = default;
		vLink_Editor vLink_Editor2 = default;
		clsFunc_Editor.cSTR_ContentUnit_Info cSTR_ContentUnit_Info = default;
		bool? flag3 = default;
		clsFunc_Editor.cSTR_ContentUnit_Info cSTR_ContentUnit_Info2 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					bool? flag;
					switch (num3)
					{
					default:
						if (num2 != 25)
						{
							if (num2 == 1006)
							{
								goto end_IL_0014;
							}
							goto case 12;
						}
						return;
					case 7:
						if (flag2.HasValue)
						{
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 1;
					case 15:
						return;
					case 12:
						if (valueOrDefault)
						{
							num3 = 15;
							continue;
						}
						goto case 10;
					case 17:
						Show_Content();
						num = 25;
						break;
					case 5:
						vLink_Editor2 = new vLink_Editor();
						num3 = 4;
						continue;
					case 8:
						cSTR_ContentUnit_Info.link = vLink_Editor2.result_link;
						num = 11;
						break;
					case 16:
						cSTR_ContentUnit_Info.content = vLink_Editor2.result_content;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
						{
							num3 = 8;
						}
						continue;
					case 9:
						flag = flag3;
						goto IL_02bc;
					case 13:
						flag2 = jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vLink_Editor2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
						num3 = 7;
						continue;
					case 6:
						cSTR_ContentUnit_Info2.order_id = cSTR_ContentUnit_Info2.id;
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
						{
							num3 = 8;
						}
						continue;
					case 11:
						cSTR_ContentUnit_Info = null;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
						{
							num3 = 22;
						}
						continue;
					case 18:
						cSTR_ContentUnit_Info.type = clsFunc_Editor.ENUM_ContentUnit_Type.Button;
						num3 = 16;
						continue;
					case 2:
						valueOrDefault = flag2 == true;
						num3 = 12;
						continue;
					case 3:
						content_object.Add(cSTR_ContentUnit_Info2);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num3 = 24;
						}
						continue;
					case 1:
						flag3 = null;
						num3 = 9;
						continue;
					case 14:
						cSTR_ContentUnit_Info = cSTR_ContentUnit_Info2;
						num3 = 18;
						continue;
					case 10:
						cSTR_ContentUnit_Info2 = new clsFunc_Editor.cSTR_ContentUnit_Info();
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
						{
							num3 = 4;
						}
						continue;
					case 4:
						x2SS8QT27XwKfYZfdc6C.DwUTAOlWLtI(vLink_Editor2.txtTextShow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E7BCB2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), x2SS8QT27XwKfYZfdc6C.DEaT2ygCHW3);
						num3 = 13;
						continue;
					case 0:
						{
							flag = flag2 != true;
							goto IL_02bc;
						}
						IL_02bc:
						flag2 = flag;
						num3 = 2;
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

	private void XcSrvm0o1i(object P_0, RoutedEventArgs P_1)
	{
		int num = 4;
		Helper_File.KCS_File_Object kCS_File_Object = default;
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
						if (num2 != 11)
						{
							if (num2 == 992)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						kCS_File_Object = new Helper_File.KCS_File_Object(text);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
						{
							num3 = 6;
						}
						continue;
					case 3:
						return;
					case 0:
						kCS_File_Object.Add_Row(content_object.Get_to_HTML());
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
						{
							num3 = 11;
						}
						continue;
					case 2:
						D9VP4aTooJB5IGCwnpfE.DwUTAOlWLtI(text, D9VP4aTooJB5IGCwnpfE.tNgToIIi62J);
						num3 = 3;
						continue;
					case 4:
						break;
					case 1:
						kCS_File_Object.Save();
						num3 = 2;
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
			text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(Helper_Func.Return_App_Path(), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1A4555 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
			num = 2;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
			{
				num = 11;
			}
		}
	}

	private void N0YrgUonVU(object P_0, RoutedEventArgs P_1)
	{
		int num = 6;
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
							goto case 10;
						}
						if (flag)
						{
							return;
						}
						num3 = 7;
						continue;
					case 11:
						result_status = UOHJyaTIiPNygleL0U16.DwUTAOlWLtI(chkIsStatus, UOHJyaTIiPNygleL0U16.OwETIrsE1xw).Value;
						num3 = 2;
						continue;
					case 2:
						flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(submit_confirm, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 10;
						continue;
					case 3:
						return;
					case 0:
					case 7:
					case 9:
						OOuT6YTwPiPliIyoq0Un.DwUTAOlWLtI(this, true, OOuT6YTwPiPliIyoq0Un.LPPTwSYxv1v);
						num3 = 8;
						continue;
					case 5:
						result_content = content_object.Get_to_String();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
						{
							num3 = 2;
						}
						continue;
					case 1:
						result_html = content_object.Get_to_HTML();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
						{
							num3 = 11;
						}
						continue;
					case 4:
						flag = clsFunc.WPF_MsgBox_Confirm(submit_confirm) == clsFunc.ENUM_Dialog_Result.Cancel;
						num = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
						{
							num = 18;
						}
						break;
					case 10:
						if (!flag2)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 4;
					case 8:
						return;
					case 6:
						result_title = kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtName, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM);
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

	static vContent_Editor()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool EaPrAowyrpoYuq9RvEcZ()
	{
		return X6ZBEPwyishNu076S3Kx == null;
	}

	internal static vContent_Editor wamAmnwykwGdvZ6fi2sl()
	{
		return X6ZBEPwyishNu076S3Kx;
	}
}
