using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;
using kcs_common;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class ctrSearchBox : UserControl, IComponentConnector
{
	public delegate void TextChangedEventHandler(string search_string);

	public delegate void KeyPressed_EnterEventHandler(string search_string);

	public delegate void TextClearEventHandler();

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextChangedEventHandler TextChangedEvent;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private KeyPressed_EnterEventHandler KeyPressed_EnterEvent;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextClearEventHandler TextClearEvent;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSearch")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextBox _txtSearch;

	internal static ctrSearchBox Ccow6Hw7RGuwLeAHInkq;

	internal virtual TextBox txtSearch
	{
		[CompilerGenerated]
		get
		{
			return _txtSearch;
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
					_txtSearch = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
					{
						num2 = 5;
					}
				}
			}
		}
	}

	public event TextChangedEventHandler TextChanged
	{
		[CompilerGenerated]
		add
		{
			int num = 4;
			TextChangedEventHandler textChangedEventHandler2 = default;
			TextChangedEventHandler textChangedEventHandler = default;
			TextChangedEventHandler value2 = default;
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
						case 3:
							textChangedEventHandler2 = textChangedEventHandler;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
							{
								num3 = 1;
							}
							continue;
						case 0:
							if ((object)textChangedEventHandler == textChangedEventHandler2)
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
								{
									num3 = 2;
								}
								continue;
							}
							goto case 3;
						case 2:
							return;
						case 4:
							textChangedEventHandler = TextChangedEvent;
							num3 = 3;
							continue;
						case 1:
							goto end_IL_0010;
						}
						switch (num2)
						{
						case 992:
							break;
						default:
							return;
						case 11:
							textChangedEventHandler = Interlocked.CompareExchange(ref TextChangedEvent, value2, textChangedEventHandler2);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
							{
								num3 = 0;
							}
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				value2 = (TextChangedEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(textChangedEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
				num = 11;
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 3;
			TextChangedEventHandler textChangedEventHandler2 = default;
			TextChangedEventHandler textChangedEventHandler = default;
			TextChangedEventHandler value2 = default;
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
							return;
						case 1:
							if ((object)textChangedEventHandler2 == textChangedEventHandler)
							{
								num = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
								{
									num = 11;
								}
								break;
							}
							goto case 2;
						case 2:
							textChangedEventHandler = textChangedEventHandler2;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
							{
								num3 = 5;
							}
							continue;
						case 3:
							textChangedEventHandler2 = TextChangedEvent;
							num3 = 2;
							continue;
						case 4:
							textChangedEventHandler2 = Interlocked.CompareExchange(ref TextChangedEvent, value2, textChangedEventHandler);
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
							{
								num3 = 1;
							}
							continue;
						case 0:
							value2 = (TextChangedEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(textChangedEventHandler, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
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
	}

	public event KeyPressed_EnterEventHandler KeyPressed_Enter
	{
		[CompilerGenerated]
		add
		{
			int num = 1;
			KeyPressed_EnterEventHandler keyPressed_EnterEventHandler2 = default;
			KeyPressed_EnterEventHandler keyPressed_EnterEventHandler = default;
			KeyPressed_EnterEventHandler value2 = default;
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
								goto case 3;
							}
							return;
						case 3:
							if ((object)keyPressed_EnterEventHandler2 == keyPressed_EnterEventHandler)
							{
								break;
							}
							goto case 0;
						case 4:
							keyPressed_EnterEventHandler2 = Interlocked.CompareExchange(ref KeyPressed_EnterEvent, value2, keyPressed_EnterEventHandler);
							num3 = 3;
							continue;
						case 0:
							keyPressed_EnterEventHandler = keyPressed_EnterEventHandler2;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
							{
								num3 = 2;
							}
							continue;
						case 1:
							keyPressed_EnterEventHandler2 = KeyPressed_EnterEvent;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
							{
								num3 = 1;
							}
							continue;
						case 2:
							value2 = (KeyPressed_EnterEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(keyPressed_EnterEventHandler, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 4;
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
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
				{
					num = 9;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 2;
			KeyPressed_EnterEventHandler keyPressed_EnterEventHandler2 = default;
			KeyPressed_EnterEventHandler keyPressed_EnterEventHandler = default;
			KeyPressed_EnterEventHandler value2 = default;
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
						case 1:
							keyPressed_EnterEventHandler2 = keyPressed_EnterEventHandler;
							num3 = 3;
							continue;
						case 4:
							keyPressed_EnterEventHandler = Interlocked.CompareExchange(ref KeyPressed_EnterEvent, value2, keyPressed_EnterEventHandler2);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
							{
								num3 = 2;
							}
							continue;
						case 2:
							keyPressed_EnterEventHandler = KeyPressed_EnterEvent;
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
							{
								num3 = 1;
							}
							continue;
						case 0:
							if ((object)keyPressed_EnterEventHandler == keyPressed_EnterEventHandler2)
							{
								goto end_IL_0010;
							}
							goto case 1;
						case 3:
							break;
						}
						goto IL_00c7;
						IL_003b:
						if (num2 == 992)
						{
							break;
						}
						goto IL_00c7;
						IL_00c7:
						value2 = (KeyPressed_EnterEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(keyPressed_EnterEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
						num3 = 4;
					}
					continue;
					end_IL_0010:
					break;
				}
				num = 11;
			}
		}
	}

	public event TextClearEventHandler TextClear
	{
		[CompilerGenerated]
		add
		{
			int num = 3;
			TextClearEventHandler textClearEventHandler = default;
			TextClearEventHandler value2 = default;
			TextClearEventHandler textClearEventHandler2 = default;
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
								goto case 3;
							}
							textClearEventHandler = Interlocked.CompareExchange(ref TextClearEvent, value2, textClearEventHandler2);
							num3 = 4;
							continue;
						case 0:
							break;
						case 1:
							return;
						case 3:
							textClearEventHandler = TextClearEvent;
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
							{
								num3 = 2;
							}
							continue;
						case 4:
							if ((object)textClearEventHandler == textClearEventHandler2)
							{
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
								{
									num3 = 8;
								}
								continue;
							}
							goto case 2;
						case 2:
							textClearEventHandler2 = textClearEventHandler;
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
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
				value2 = (TextClearEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(textClearEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
				num = 2;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
				{
					num = 11;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 4;
			TextClearEventHandler value2 = default;
			TextClearEventHandler textClearEventHandler2 = default;
			TextClearEventHandler textClearEventHandler = default;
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
							value2 = (TextClearEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(textClearEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
							{
								num3 = 2;
							}
							continue;
						case 2:
							textClearEventHandler = Interlocked.CompareExchange(ref TextClearEvent, value2, textClearEventHandler2);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
							{
								num3 = 7;
							}
							continue;
						case 1:
							if ((object)textClearEventHandler == textClearEventHandler2)
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
								{
									num3 = 2;
								}
								continue;
							}
							break;
						case 0:
							return;
						case 3:
							break;
						case 4:
							textClearEventHandler = TextClearEvent;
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
				textClearEventHandler2 = textClearEventHandler;
				num = 11;
			}
		}
	}

	public ctrSearchBox()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
		{
			num = 3;
		}
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			default:
				switch (num2)
				{
				case 990:
					break;
				default:
					return;
				case 10:
					InitializeComponent();
					num = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
					{
						num = 6;
					}
					goto end_IL_0053;
				}
				goto IL_004f;
			case 1:
				kcs_common.clsSYS_VAR.SYS_Load_File_Status = false;
				num = 2;
				break;
			case 0:
				kcs_common.clsSYS_VAR.SYS_Load_File_Status = true;
				num2 = 10;
				goto IL_004f;
			case 2:
				return;
				IL_004f:
				num = num2;
				break;
				end_IL_0053:
				break;
			}
		}
	}

	private void d8LilX7m4G(object P_0, TextChangedEventArgs P_1)
	{
		int num = 8;
		TextChangedEventHandler textChangedEventHandler = default;
		bool sYS_Load_File_Status = default;
		bool flag = default;
		TextClearEventHandler textClearEventHandler = default;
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
							goto case 0;
						}
						goto case 6;
					case 10:
						if (textChangedEventHandler != null)
						{
							num3 = 5;
							continue;
						}
						return;
					case 7:
						if (sYS_Load_File_Status)
						{
							num3 = 9;
							continue;
						}
						goto case 2;
					case 8:
						sYS_Load_File_Status = kcs_common.clsSYS_VAR.SYS_Load_File_Status;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
						{
							num3 = 15;
						}
						continue;
					case 2:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtSearch, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM), "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 11;
						continue;
					case 1:
						if (textClearEventHandler == null)
						{
							num3 = 12;
							continue;
						}
						goto case 0;
					case 5:
						textChangedEventHandler(kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtSearch, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM));
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
						{
							num3 = 12;
						}
						continue;
					case 0:
						textClearEventHandler();
						num3 = 6;
						continue;
					case 9:
						return;
					case 11:
						if (flag)
						{
							break;
						}
						goto end_IL_0010;
					case 6:
					case 12:
						textChangedEventHandler = TextChangedEvent;
						num3 = 10;
						continue;
					case 4:
						return;
					case 3:
						break;
					}
					textClearEventHandler = TextClearEvent;
					num3 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
					{
						num3 = 3;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 19;
		}
	}

	private void s8ViWhn0iG(object P_0, KeyEventArgs P_1)
	{
		int num = 13;
		Key key = default;
		KeyPressed_EnterEventHandler keyPressed_EnterEventHandler = default;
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
						if (num2 != 21)
						{
							if (num2 == 1002)
							{
								goto end_IL_0014;
							}
							goto case 5;
						}
						return;
					case 12:
						if (key != Key.Return)
						{
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
							{
								num3 = 5;
							}
							continue;
						}
						goto case 11;
					case 0:
						return;
					case 1:
						return;
					case 9:
						return;
					case 5:
					case 8:
						if (key != Key.Escape)
						{
							num = 2;
							break;
						}
						goto case 7;
					case 14:
						keyPressed_EnterEventHandler = KeyPressed_EnterEvent;
						num3 = 4;
						continue;
					case 3:
						if (!flag)
						{
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
							{
								num3 = 14;
							}
							continue;
						}
						goto case 14;
					case 2:
						return;
					case 11:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtSearch, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM), "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num = 3;
						break;
					case 13:
						key = Lf3vyyToH1O9wRkKfGWO.DwUTAOlWLtI(P_1, Lf3vyyToH1O9wRkKfGWO.YOCToN9wZEH);
						num = 12;
						break;
					case 7:
						mFniPYLVhX(null, null);
						num = 21;
						break;
					case 6:
						keyPressed_EnterEventHandler(kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtSearch, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM));
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num3 = 21;
						}
						continue;
					case 4:
						if (keyPressed_EnterEventHandler == null)
						{
							num3 = 9;
							continue;
						}
						goto case 6;
					case 10:
						return;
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

	private void mFniPYLVhX(object P_0, RoutedEventArgs P_1)
	{
		int num = 1;
		TextClearEventHandler textClearEventHandler = default;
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
						textClearEventHandler();
						num = 5;
						break;
					case 4:
						if (textClearEventHandler != null)
						{
							num = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
							{
								num = 12;
							}
							break;
						}
						return;
					case 1:
						kcs_common.clsSYS_VAR.SYS_Load_File_Status = true;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
						{
							num3 = 0;
						}
						continue;
					case 5:
						return;
					case 3:
						textClearEventHandler = TextClearEvent;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
						{
							num3 = 4;
						}
						continue;
					case 2:
						kcs_common.clsSYS_VAR.SYS_Load_File_Status = false;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
						{
							num3 = 3;
						}
						continue;
					case 0:
						x2SS8QT27XwKfYZfdc6C.DwUTAOlWLtI(txtSearch, "", x2SS8QT27XwKfYZfdc6C.DEaT2ygCHW3);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
						{
							num3 = 2;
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

	public void Set_Value(string xText)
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
					x2SS8QT27XwKfYZfdc6C.DwUTAOlWLtI(txtSearch, xText, x2SS8QT27XwKfYZfdc6C.DEaT2ygCHW3);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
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

	static ctrSearchBox()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool t5vmgxw7YEOiiC8oFfaQ()
	{
		return Ccow6Hw7RGuwLeAHInkq == null;
	}

	internal static ctrSearchBox JbinTQw7mWHucXDCpUaF()
	{
		return Ccow6Hw7RGuwLeAHInkq;
	}
}
