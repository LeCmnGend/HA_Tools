using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;
using kcs_common_wpf;

namespace kcs_project_manager;

[DesignerGenerated]
public partial class ctrPM_ProjectGroup : UserControl, IComponentConnector
{
	public delegate void Create_ProjectGroupEventHandler(string new_path);

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Create_ProjectGroupEventHandler Create_ProjectGroupEvent;

	private string local_path;

	[AccessedThroughProperty("borMain")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Border _borMain;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblMain")]
	[CompilerGenerated]
	private TextBlock _lblMain;

	private static ctrPM_ProjectGroup UeXUI8w8gMveMEaVnahH;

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
						num2 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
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

	internal virtual TextBlock lblMain
	{
		[CompilerGenerated]
		get
		{
			return _lblMain;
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
					_lblMain = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
					{
						num2 = 4;
					}
				}
			}
		}
	}

	public event Create_ProjectGroupEventHandler Create_ProjectGroup
	{
		[CompilerGenerated]
		add
		{
			int num = 1;
			Create_ProjectGroupEventHandler create_ProjectGroupEventHandler2 = default;
			Create_ProjectGroupEventHandler create_ProjectGroupEventHandler = default;
			Create_ProjectGroupEventHandler value2 = default;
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
							else if ((object)create_ProjectGroupEventHandler2 == create_ProjectGroupEventHandler)
							{
								num3 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
								{
									num3 = 0;
								}
								continue;
							}
							goto case 0;
						case 0:
							create_ProjectGroupEventHandler = create_ProjectGroupEventHandler2;
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
							{
								num3 = 2;
							}
							continue;
						case 1:
							create_ProjectGroupEventHandler2 = Create_ProjectGroupEvent;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
							{
								num3 = 2;
							}
							continue;
						case 4:
							value2 = (Create_ProjectGroupEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(create_ProjectGroupEventHandler, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
							{
								num3 = 3;
							}
							continue;
						case 2:
							return;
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
				create_ProjectGroupEventHandler2 = Interlocked.CompareExchange(ref Create_ProjectGroupEvent, value2, create_ProjectGroupEventHandler);
				num = 11;
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 3;
			Create_ProjectGroupEventHandler create_ProjectGroupEventHandler = default;
			Create_ProjectGroupEventHandler value2 = default;
			Create_ProjectGroupEventHandler create_ProjectGroupEventHandler2 = default;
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
							create_ProjectGroupEventHandler = Interlocked.CompareExchange(ref Create_ProjectGroupEvent, value2, create_ProjectGroupEventHandler2);
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
							{
								num3 = 4;
							}
							continue;
						case 1:
							return;
						case 0:
							break;
						case 3:
							create_ProjectGroupEventHandler = Create_ProjectGroupEvent;
							num3 = 2;
							continue;
						case 4:
							if ((object)create_ProjectGroupEventHandler == create_ProjectGroupEventHandler2)
							{
								num3 = 1;
								continue;
							}
							goto case 2;
						case 2:
							create_ProjectGroupEventHandler2 = create_ProjectGroupEventHandler;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 != 0)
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
				value2 = (Create_ProjectGroupEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(create_ProjectGroupEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
				num = 10;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
				{
					num = 11;
				}
			}
		}
	}

	public ctrPM_ProjectGroup(string _local_path, bool _is_root = false)
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 10;
		int num2 = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			int num3;
			switch (num)
			{
			default:
				if (num2 != 18)
				{
					if (num2 == 998)
					{
						goto IL_003a;
					}
					goto case 4;
				}
				flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(FcnTLDTbgkqV7x76EfJe.DwUTAOlWLtI(lblMain, FcnTLDTbgkqV7x76EfJe.Bu4TbdQD9Io), "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
				num = 3;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
				{
					num = 11;
				}
				continue;
			case 1:
				local_path = _local_path;
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
				{
					num = 0;
				}
				continue;
			case 8:
			case 9:
				flag = _is_root;
				num = 6;
				continue;
			case 5:
				return;
			case 10:
				InitializeComponent();
				num = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
				{
					num = 0;
				}
				continue;
			case 3:
				if (!flag2)
				{
					num = 10;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
					{
						num = 8;
					}
					continue;
				}
				goto case 4;
			case 7:
				return;
			case 0:
				RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblMain, yJuPOoT4oRapJJU7OsZd.DwUTAOlWLtI(local_path, yJuPOoT4oRapJJU7OsZd.CXqT4I75v4o), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
				num3 = 18;
				goto IL_0036;
			case 6:
				if (!flag)
				{
					num = 5;
					continue;
				}
				break;
			case 4:
				RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblMain, local_path, RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
				num3 = 9;
				goto IL_0036;
			case 2:
				break;
				IL_0036:
				num2 = num3;
				goto IL_003a;
				IL_003a:
				num = num2;
				continue;
			}
			ewpgFbTBPdF3xsYkh1hv.DwUTAOlWLtI(borMain, (Brush)sK25gCTh6iFWtssCqnRu.DwUTAOlWLtI(this, clsSYS_VAR.SYS_StyleName_Color_Danger, sK25gCTh6iFWtssCqnRu.i7UThOH1FOn), ewpgFbTBPdF3xsYkh1hv.dsNTBSsZtf0);
			num = 7;
		}
	}

	private void Jsns1w8ApQ(object P_0, RoutedEventArgs P_1)
	{
		int num = 7;
		string text = default;
		Create_ProjectGroupEventHandler create_ProjectGroupEventHandler = default;
		string new_path = default;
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
						if (num2 != 16)
						{
							if (num2 == 997)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						return;
					case 7:
						text = clsFunc.WPF_Get_Input_String(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7CF392 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F6A9DA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5081C60E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3));
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
						{
							num3 = 6;
						}
						continue;
					case 8:
						create_ProjectGroupEventHandler = Create_ProjectGroupEvent;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						create_ProjectGroupEventHandler(new_path);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
						{
							num3 = 1;
						}
						continue;
					case 3:
						new_path = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(local_path, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C93CF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), text, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 8;
						continue;
					case 5:
						return;
					case 4:
						num4 = ((P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) ? 1 : 0);
						break;
					case 9:
						if (flag)
						{
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
							{
								num3 = 5;
							}
							continue;
						}
						goto case 3;
					case 1:
						return;
					case 0:
						if (create_ProjectGroupEventHandler == null)
						{
							goto end_IL_0010;
						}
						goto case 2;
					case 6:
						if (text != null)
						{
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
							{
								num3 = 4;
							}
							continue;
						}
						num4 = 1;
						break;
					}
					flag = (byte)num4 != 0;
					num3 = 9;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 16;
		}
	}

	static ctrPM_ProjectGroup()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool AbqdGww8dUTFREDfA90x()
	{
		return UeXUI8w8gMveMEaVnahH == null;
	}

	internal static ctrPM_ProjectGroup V62fmIw88YZiRFRXT41o()
	{
		return UeXUI8w8gMveMEaVnahH;
	}
}
