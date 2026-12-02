using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class ctrContentUnit_Text : UserControl, IComponentConnector
{
	private clsFunc_Editor.cSTR_ContentUnit_Info xobject;

	[AccessedThroughProperty("lblShowText")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBlock _lblShowText;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("txtEditor")]
	private TextBox _txtEditor;

	internal static ctrContentUnit_Text tHgbdxwywraSiBs0P0pw;

	internal virtual TextBlock lblShowText
	{
		[CompilerGenerated]
		get
		{
			return _lblShowText;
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
					_lblShowText = value;
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual TextBox txtEditor
	{
		[CompilerGenerated]
		get
		{
			return _txtEditor;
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
						_txtEditor = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
						{
							num2 = 4;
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

	public ctrContentUnit_Text(clsFunc_Editor.cSTR_ContentUnit_Info _xobject)
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 1;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
		{
			num = 4;
		}
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num2 != 11)
				{
					if (num2 == 991)
					{
						goto IL_004f;
					}
					goto case 3;
				}
				return;
			case 3:
			{
				LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(txtEditor, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
				int num3 = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
				{
					num3 = 1;
				}
				num2 = num3;
				goto IL_004f;
			}
			case 2:
				RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblShowText, xobject.content, RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
				num = 3;
				break;
			case 1:
				InitializeComponent();
				num = 9;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
				{
					num = 0;
				}
				break;
			case 0:
				{
					xobject = _xobject;
					num = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
					{
						num = 11;
					}
					break;
				}
				IL_004f:
				num = num2;
				break;
			}
		}
	}

	private void ck8riTWUXt(object P_0, MouseButtonEventArgs P_1)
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
					Show_Editor_Ex();
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
					{
						num2 = 6;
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

	private void PvBrrwaa4l(object P_0, RoutedEventArgs P_1)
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
				Update_Value();
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
				{
					num2 = 1;
				}
			}
		}
	}

	public void Show_Editor_Ex()
	{
		int num = 1;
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
						if (num2 == 9)
						{
							return;
						}
						goto end_IL_0014;
					case 0:
						x2SS8QT27XwKfYZfdc6C.DwUTAOlWLtI(txtEditor, FcnTLDTbgkqV7x76EfJe.DwUTAOlWLtI(lblShowText, FcnTLDTbgkqV7x76EfJe.Bu4TbdQD9Io), x2SS8QT27XwKfYZfdc6C.DEaT2ygCHW3);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
						{
							num3 = 2;
						}
						continue;
					case 1:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(txtEditor, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
						{
							num3 = 6;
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
			while (num2 == 990);
			UU7HmQTp8UC0XORnTXkT.DwUTAOlWLtI(eNu6ByTTLM2CFmPhnZ8I.DwUTAOlWLtI(txtEditor, eNu6ByTTLM2CFmPhnZ8I.PodTTXD3tDu), [SpecialName] () =>
			{
				int num4 = 1;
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
							goto case 1;
						case 1:
							iQrLNZToxJ90GCSZdlDv.DwUTAOlWLtI(txtEditor, iQrLNZToxJ90GCSZdlDv.bhQTo4xWCWY);
							num5 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
							{
								num5 = 0;
							}
							break;
						case 2:
							return;
						case 0:
							St3bBwTpL5SOTW2ljU60.DwUTAOlWLtI(txtEditor, NlVToLTIauPAOHk13aSE.DwUTAOlWLtI(kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtEditor, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM), NlVToLTIauPAOHk13aSE.jHJTIe6krDU), St3bBwTpL5SOTW2ljU60.vtZTpXGo2RQ);
							num5 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
							{
								num5 = 1;
							}
							break;
						}
						continue;
						end_IL_0014:
						break;
					}
				}
			}, DispatcherPriority.Background, UU7HmQTp8UC0XORnTXkT.frWTpUk0BW9);
			num = 9;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
			{
				num = 5;
			}
		}
	}

	public void Update_Value()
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
						if (num2 != 9)
						{
							if (num2 == 990)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(txtEditor, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
						{
							num3 = 1;
						}
						continue;
					case 2:
						break;
					case 0:
						return;
					case 1:
						xobject.content = FcnTLDTbgkqV7x76EfJe.DwUTAOlWLtI(lblShowText, FcnTLDTbgkqV7x76EfJe.Bu4TbdQD9Io);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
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
			RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblShowText, kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtEditor, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
			num = 9;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
			{
				num = 9;
			}
		}
	}

	private void jxWrkPOwEN(object P_0, KeyEventArgs P_1)
	{
		int num = 4;
		Key key = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				IL_0010:
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					default:
						switch (num2)
						{
						case 992:
							break;
						case 11:
							return;
						default:
							goto IL_0097;
						}
						goto IL_0010;
					case 3:
						break;
					case 0:
						goto IL_0060;
					case 1:
						return;
					case 2:
						return;
					case 4:
						goto IL_0097;
						IL_0097:
						key = Lf3vyyToH1O9wRkKfGWO.DwUTAOlWLtI(P_1, Lf3vyyToH1O9wRkKfGWO.YOCToN9wZEH);
						num3 = 3;
						continue;
					}
					break;
				}
				if (key != Key.Return)
				{
					num = 11;
					break;
				}
				goto IL_0060;
				IL_0060:
				Update_Value();
				num = 2;
				break;
			}
		}
	}

	static ctrContentUnit_Text()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool SDAuN7wyo2RNx40tiM1c()
	{
		return tHgbdxwywraSiBs0P0pw == null;
	}

	internal static ctrContentUnit_Text tbODlfwyIaOaL8CyMqMI()
	{
		return tHgbdxwywraSiBs0P0pw;
	}
}
