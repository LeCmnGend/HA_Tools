using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class ctrUnit_LastFile : UserControl, IComponentConnector
{
	public delegate void LastProject_ClickedEventHandler(string lastproject);

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private LastProject_ClickedEventHandler LastProject_ClickedEvent;

	private string local_path;

	private DateTime updated_at;

	[AccessedThroughProperty("borMain")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Border _borMain;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("imgMain")]
	private Image _imgMain;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("lblProjectName")]
	private TextBlock _lblProjectName;

	[AccessedThroughProperty("lblLastEdit")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextBlock _lblLastEdit;

	internal static ctrUnit_LastFile XkhVBxw7MChuv0h180LL;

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
					_borMain = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
					{
						num2 = 6;
					}
				}
			}
		}
	}

	internal virtual Image imgMain
	{
		[CompilerGenerated]
		get
		{
			return _imgMain;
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
					_imgMain = value;
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual TextBlock lblProjectName
	{
		[CompilerGenerated]
		get
		{
			return _lblProjectName;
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
						_lblProjectName = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
						{
							num2 = 1;
						}
						continue;
					}
					break;
				}
			}
			while (num == 989);
		}
	}

	internal virtual TextBlock lblLastEdit
	{
		[CompilerGenerated]
		get
		{
			return _lblLastEdit;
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
					_lblLastEdit = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
					{
						num2 = 2;
					}
				}
			}
		}
	}

	public event LastProject_ClickedEventHandler LastProject_Clicked
	{
		[CompilerGenerated]
		add
		{
			int num = 2;
			LastProject_ClickedEventHandler value2 = default;
			LastProject_ClickedEventHandler lastProject_ClickedEventHandler2 = default;
			LastProject_ClickedEventHandler lastProject_ClickedEventHandler = default;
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
							return;
						case 4:
							value2 = (LastProject_ClickedEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(lastProject_ClickedEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
							{
								num3 = 0;
							}
							break;
						case 0:
							if ((object)lastProject_ClickedEventHandler == lastProject_ClickedEventHandler2)
							{
								goto end_IL_0010;
							}
							goto case 1;
						case 3:
							lastProject_ClickedEventHandler = Interlocked.CompareExchange(ref LastProject_ClickedEvent, value2, lastProject_ClickedEventHandler2);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
							{
								num3 = 10;
							}
							break;
						case 1:
							lastProject_ClickedEventHandler2 = lastProject_ClickedEventHandler;
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
							{
								num3 = 8;
							}
							break;
						case 2:
							lastProject_ClickedEventHandler = LastProject_ClickedEvent;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
							{
								num3 = 2;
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
				num = 11;
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 1;
			LastProject_ClickedEventHandler lastProject_ClickedEventHandler2 = default;
			LastProject_ClickedEventHandler lastProject_ClickedEventHandler = default;
			LastProject_ClickedEventHandler value2 = default;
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
								return;
							}
							goto IL_003b;
						case 0:
							lastProject_ClickedEventHandler2 = lastProject_ClickedEventHandler;
							num3 = 3;
							continue;
						case 2:
							if ((object)lastProject_ClickedEventHandler == lastProject_ClickedEventHandler2)
							{
								goto end_IL_0010;
							}
							goto case 0;
						case 3:
							value2 = (LastProject_ClickedEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(lastProject_ClickedEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 4;
							continue;
						case 1:
							lastProject_ClickedEventHandler = LastProject_ClickedEvent;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
							{
								num3 = 9;
							}
							continue;
						case 4:
							break;
						}
						goto IL_00b5;
						IL_003b:
						if (num2 == 992)
						{
							break;
						}
						goto IL_00b5;
						IL_00b5:
						lastProject_ClickedEventHandler = Interlocked.CompareExchange(ref LastProject_ClickedEvent, value2, lastProject_ClickedEventHandler2);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
						{
							num3 = 8;
						}
					}
					continue;
					end_IL_0010:
					break;
				}
				num = 11;
			}
		}
	}

	public ctrUnit_LastFile(string _local_path, DateTime _updated_at, string preview_path = "")
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 14;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
		{
			num = 8;
		}
		int num2 = default;
		bool flag = default;
		while (true)
		{
			int num3;
			switch (num)
			{
			default:
				switch (num2)
				{
				case 997:
					break;
				default:
					return;
				case 17:
					RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblLastEdit, molKCS_Ext_Datetime.KCS_Get_DateTime_HumanLook(updated_at), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
					num = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
					{
						num = 1;
					}
					continue;
				}
				goto IL_004f;
			case 2:
				return;
			case 8:
				InitializeComponent();
				num = 12;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
				{
					num = 6;
				}
				continue;
			case 3:
				updated_at = _updated_at;
				num = 16;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
				{
					num = 0;
				}
				continue;
			case 4:
				XUC5TOTBiyvB8KPsaEoT.DwUTAOlWLtI(imgMain, new BitmapImage(new Uri(preview_path, UriKind.Absolute)), XUC5TOTBiyvB8KPsaEoT.LwjTBrO77J2);
				num = 7;
				continue;
			case 1:
				if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(preview_path, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
				{
					num = 9;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
					{
						num = 9;
					}
					continue;
				}
				num3 = 0;
				break;
			case 0:
			{
				RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblProjectName, TcaGjFTyoMyInP3QmQsZ.DwUTAOlWLtI(local_path, TcaGjFTyoMyInP3QmQsZ.GyNTyIcfiDb), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
				int num4 = 13;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
				{
					num4 = 17;
				}
				num2 = num4;
				goto IL_004f;
			}
			case 5:
				if (!flag)
				{
					num = 2;
					continue;
				}
				goto case 4;
			case 7:
				return;
			case 9:
				num3 = (gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(preview_path, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw) ? 1 : 0);
				break;
			case 6:
				{
					local_path = _local_path;
					num = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
					{
						num = 8;
					}
					continue;
				}
				IL_004f:
				num = num2;
				continue;
			}
			flag = (byte)num3 != 0;
			num = 5;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
			{
				num = 10;
			}
		}
	}

	private void xX8rwKQrwg(object P_0, MouseButtonEventArgs P_1)
	{
		int num = 2;
		LastProject_ClickedEventHandler lastProject_ClickedEventHandler = default;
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
						if (num2 == 10)
						{
							if (lastProject_ClickedEventHandler == null)
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
								{
									num3 = 7;
								}
								continue;
							}
							break;
						}
						goto IL_0037;
					case 0:
						return;
					case 1:
						return;
					case 3:
						break;
					case 2:
						goto end_IL_0010;
					}
					goto IL_0096;
					IL_0037:
					if (num2 == 991)
					{
						break;
					}
					goto IL_0096;
					IL_0096:
					lastProject_ClickedEventHandler(local_path);
					num3 = 10;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
					{
						num3 = 1;
					}
				}
				continue;
				end_IL_0010:
				break;
			}
			lastProject_ClickedEventHandler = LastProject_ClickedEvent;
			num = 10;
		}
	}

	private void NHvroTtGUX(object P_0, MouseEventArgs P_1)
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
				fbGikNTB6lq0XW7aiRhR.DwUTAOlWLtI(borMain, new Thickness(1.0), fbGikNTB6lq0XW7aiRhR.TdKTBOJNynh);
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
				{
					num2 = 2;
				}
			}
		}
	}

	private void JhNrIIoXeT(object P_0, MouseEventArgs P_1)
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
					fbGikNTB6lq0XW7aiRhR.DwUTAOlWLtI(borMain, new Thickness(0.0), fbGikNTB6lq0XW7aiRhR.TdKTBOJNynh);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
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

	static ctrUnit_LastFile()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool yGWmtKw7v1Itt5P99i9U()
	{
		return XkhVBxw7MChuv0h180LL == null;
	}

	internal static ctrUnit_LastFile H7Ic73w7gj60fP1DWnMR()
	{
		return XkhVBxw7MChuv0h180LL;
	}
}
