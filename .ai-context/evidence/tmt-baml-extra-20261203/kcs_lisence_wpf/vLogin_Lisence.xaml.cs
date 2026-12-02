using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using CYJNnyMJ6nK08TNYbtw;
using IohfKsnptXbCZQ10hKx;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;
using gICtU2nkoXpbmd9EpX7;
using kcs_common;
using kcs_login;
using wUaTYRnWsGwJUZBqADs;

namespace kcs_lisence_wpf;

[DesignerGenerated]
public partial class vLogin_Lisence : Window, IComponentConnector
{
	private DispatcherTimer timerMain;

	private int Time_Counter;

	private int Time_Counter_0;

	public bool result;

	[CompilerGenerated]
	[AccessedThroughProperty("txtEmail")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextBox _txtEmail;

	[AccessedThroughProperty("txtPassword")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private PasswordBox _txtPassword;

	[CompilerGenerated]
	[AccessedThroughProperty("chkCompany_Lisence")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private CheckBox _chkCompany_Lisence;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtEmail_company")]
	private TextBox _txtEmail_company;

	[CompilerGenerated]
	[AccessedThroughProperty("lblResult")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextBlock _lblResult;

	[AccessedThroughProperty("butLogin")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Button _butLogin;

	[AccessedThroughProperty("chkAutoLogin")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private CheckBox _chkAutoLogin;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("strProgress")]
	private StackPanel _strProgress;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("progressMain")]
	private ProgressBar _progressMain;

	internal static vLogin_Lisence kjW0T8wEpIqOBl7ocX0j;

	internal virtual TextBox txtEmail
	{
		[CompilerGenerated]
		get
		{
			return _txtEmail;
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
					_txtEmail = value;
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual PasswordBox txtPassword
	{
		[CompilerGenerated]
		get
		{
			return _txtPassword;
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
						_txtPassword = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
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

	internal virtual CheckBox chkCompany_Lisence
	{
		[CompilerGenerated]
		get
		{
			return _chkCompany_Lisence;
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
					_chkCompany_Lisence = value;
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual TextBox txtEmail_company
	{
		[CompilerGenerated]
		get
		{
			return _txtEmail_company;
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
						_txtEmail_company = value;
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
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

	internal virtual TextBlock lblResult
	{
		[CompilerGenerated]
		get
		{
			return _lblResult;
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
						_lblResult = value;
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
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

	internal virtual Button butLogin
	{
		[CompilerGenerated]
		get
		{
			return _butLogin;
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
					_butLogin = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
					{
						num2 = 6;
					}
				}
			}
		}
	}

	internal virtual CheckBox chkAutoLogin
	{
		[CompilerGenerated]
		get
		{
			return _chkAutoLogin;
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
						_chkAutoLogin = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
						{
							num2 = 6;
						}
						continue;
					}
					break;
				}
			}
			while (num == 989);
		}
	}

	internal virtual StackPanel strProgress
	{
		[CompilerGenerated]
		get
		{
			return _strProgress;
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
						_strProgress = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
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

	internal virtual ProgressBar progressMain
	{
		[CompilerGenerated]
		get
		{
			return _progressMain;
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
					_progressMain = value;
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	public vLogin_Lisence()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 9;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f != 0)
		{
			num = 0;
		}
		int num3 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num3 != 12)
				{
					if (num3 == 992)
					{
						goto IL_004e;
					}
					goto case 1;
				}
				Time_Counter_0 = 3000;
				num = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
				{
					num = 8;
				}
				break;
			case 3:
				InitializeComponent();
				num = 4;
				break;
			case 1:
				result = false;
				num = 9;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
				{
					num = 3;
				}
				break;
			case 2:
			{
				Time_Counter = 3000;
				int num2 = 8;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
				{
					num2 = 12;
				}
				num3 = num2;
				goto IL_004e;
			}
			case 4:
				return;
			case 0:
				{
					timerMain = new DispatcherTimer();
					num = 2;
					break;
				}
				IL_004e:
				num = num3;
				break;
			}
		}
	}

	private void P89nzofJ9V(object P_0, RoutedEventArgs P_1)
	{
		int num = 8;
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
						if (num2 != 16)
						{
							if (num2 == 997)
							{
								goto end_IL_0014;
							}
							goto case 8;
						}
						x2SS8QT27XwKfYZfdc6C.DwUTAOlWLtI(txtEmail_company, clsLogin_Lisence.SYS_Login_Info_Lisence.F_Email_DoanhNghiep, x2SS8QT27XwKfYZfdc6C.DEaT2ygCHW3);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num3 = 6;
						}
						continue;
					case 2:
						return;
					case 6:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(progressMain, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
						{
							num3 = 3;
						}
						continue;
					case 4:
						break;
					case 8:
						x2SS8QT27XwKfYZfdc6C.DwUTAOlWLtI(txtEmail, clsLogin_Lisence.SYS_Login_Info_Lisence.B_Email, x2SS8QT27XwKfYZfdc6C.DEaT2ygCHW3);
						num3 = 7;
						continue;
					case 7:
						TfRR1xTDxvVuQnnZ6x6n.DwUTAOlWLtI(txtPassword, clsLogin_Lisence.SYS_Login_Info_Lisence.C_Password, TfRR1xTDxvVuQnnZ6x6n.zxxTD4Hb99t);
						num3 = 4;
						continue;
					case 5:
						QoZX1RTnlliM0c91JfnK.DwUTAOlWLtI(timerMain, ABJ0AH2OZB, QoZX1RTnlliM0c91JfnK.k89TnWtcvKB);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
						{
							num3 = 1;
						}
						continue;
					case 3:
						timerMain = new DispatcherTimer();
						num3 = 9;
						continue;
					case 1:
						ItkmB4TcYkUnce3TX6RX.DwUTAOlWLtI(timerMain, ItkmB4TcYkUnce3TX6RX.BJGTcmgixDP);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f != 0)
						{
							num3 = 2;
						}
						continue;
					case 9:
						pUSaD3TnJT4jBEDBuOg7.DwUTAOlWLtI(timerMain, e0BvMcTn8r4FurAvDFki.DwUTAOlWLtI(50.0, e0BvMcTn8r4FurAvDFki.agZTnUVd17y), pUSaD3TnJT4jBEDBuOg7.PxhTnFdPVXZ);
						num3 = 5;
						continue;
					case 0:
						XPLTYPTnBXugyQar5ycR.DwUTAOlWLtI(chkAutoLogin, clsLogin_Lisence.SYS_Login_Info_Lisence.D_IsAutoLogin, XPLTYPTnBXugyQar5ycR.osmTnbDheRI);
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
			XPLTYPTnBXugyQar5ycR.DwUTAOlWLtI(chkCompany_Lisence, clsLogin_Lisence.SYS_Login_Info_Lisence.E_IsCompany, XPLTYPTnBXugyQar5ycR.osmTnbDheRI);
			num = 16;
		}
	}

	private void ABJ0AH2OZB(object P_0, EventArgs P_1)
	{
		int num = 3;
		checked
		{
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
								goto case 8;
							}
							return;
						case 6:
						case 7:
							result = true;
							num3 = 8;
							continue;
						case 3:
							flag = Time_Counter > 0;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
							{
								num3 = 7;
							}
							continue;
						case 2:
							if (!flag)
							{
								num3 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
								{
									num3 = 7;
								}
								continue;
							}
							goto case 5;
						case 1:
							break;
						case 8:
							I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
							{
								num3 = 0;
							}
							continue;
						case 4:
							dbd5O8TDpE9hau5HetW0.DwUTAOlWLtI(this, (double)Time_Counter / (double)Time_Counter_0, dbd5O8TDpE9hau5HetW0.U6NTDVvF8UH);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
							{
								num3 = 6;
							}
							continue;
						case 5:
							RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblResult, yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F2ABFF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(Time_Counter, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
							num3 = 4;
							continue;
						case 0:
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
				Time_Counter -= 50;
				num = 10;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
				{
					num = 15;
				}
			}
		}
	}

	public bool Check_Input()
	{
		int num = 17;
		bool? flag4 = default;
		bool? flag5 = default;
		bool flag7 = default;
		bool flag6 = default;
		bool valueOrDefault = default;
		bool? flag2 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					bool? flag3;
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
							goto case 0;
						}
						goto case 2;
					case 0:
						flag4 = null;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
						flag3 = flag4;
						goto IL_0365;
					case 4:
						RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblResult, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F65079 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
						{
							num3 = 3;
						}
						continue;
					case 8:
						if (!flag5.HasValue)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
							{
								num3 = 23;
							}
							continue;
						}
						flag3 = flag5 == true;
						goto IL_0365;
					case 11:
						flag = false;
						break;
					case 9:
						RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblResult, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FA8B06 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
						{
							num3 = 24;
						}
						continue;
					case 5:
					case 13:
						flag7 = true;
						num3 = 15;
						continue;
					case 18:
						flag5 = UOHJyaTIiPNygleL0U16.DwUTAOlWLtI(chkCompany_Lisence, UOHJyaTIiPNygleL0U16.OwETIrsE1xw);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
						{
							num3 = 6;
						}
						continue;
					case 17:
						flag6 = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtEmail, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM), "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) | (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(HGHnhDTD7Fn8L29errOu.DwUTAOlWLtI(txtPassword, HGHnhDTD7Fn8L29errOu.H5CTDyLo6CH), "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0);
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
						{
							num3 = 16;
						}
						continue;
					case 6:
						if (!valueOrDefault)
						{
							num3 = 5;
							continue;
						}
						goto case 4;
					case 3:
						flag7 = false;
						num3 = 14;
						continue;
					case 12:
						valueOrDefault = flag2 == true;
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
						{
							num3 = 6;
						}
						continue;
					case 16:
						if (flag6)
						{
							num3 = 9;
							continue;
						}
						goto case 18;
					case 7:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtEmail_company, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM), "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
							{
								num3 = 11;
							}
							continue;
						}
						flag = flag2;
						break;
					case 2:
					case 14:
					case 15:
						return flag7;
					case 10:
						goto end_IL_0010;
						IL_0365:
						flag2 = flag3;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
						{
							num3 = 12;
						}
						continue;
					}
					flag2 = flag;
					num3 = 12;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
					{
						num3 = 25;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			flag7 = false;
			num = 25;
		}
	}

	private void r140TJeJfo(object P_0, MouseButtonEventArgs P_1)
	{
		int num = 2;
		bool flag = default;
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
					case 3:
						return;
					case 1:
						LuwaZSTh7Wwm2CoIsuyg.DwUTAOlWLtI(this, LuwaZSTh7Wwm2CoIsuyg.avpThyJ38Cf);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
						{
							num3 = 7;
						}
						continue;
					case 0:
						return;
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
			while (num2 == 991);
			flag = XsfRGDThxO6n5u4PkMwJ.DwUTAOlWLtI(P_1, XsfRGDThxO6n5u4PkMwJ.MdVTh4jjbkU) == MouseButton.Left;
			num = 5;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
			{
				num = 10;
			}
		}
	}

	private void jim0wipGIU(object P_0, RoutedEventArgs P_1)
	{
		int num = 32;
		bool flag3 = default;
		bool flag2 = default;
		bool flag = default;
		clsLisence.cSTR_LISENCE_CHECK_RESULT cSTR_LISENCE_CHECK_RESULT = default;
		bool check = default;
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
						if (num2 != 43)
						{
							if (num2 == 1024)
							{
								goto end_IL_0014;
							}
							goto case 15;
						}
						if (!flag3)
						{
							num3 = 21;
							continue;
						}
						goto case 23;
					case 30:
						clsLogin_Lisence.SYS_Login_Info_Lisence.B_Email = kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtEmail, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM);
						num3 = 17;
						continue;
					case 0:
						return;
					case 32:
						flag2 = !Check_Input();
						num3 = 31;
						continue;
					case 31:
						if (flag2)
						{
							return;
						}
						num3 = 12;
						continue;
					case 9:
					case 36:
						DqFe66TnP7fC9V6Q0ifE.DwUTAOlWLtI(timerMain, DqFe66TnP7fC9V6Q0ifE.UwPTnS98KLO);
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
						{
							num3 = 20;
						}
						continue;
					case 19:
					case 21:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(cSTR_LISENCE_CHECK_RESULT.api_token, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
						{
							num3 = 38;
						}
						continue;
					case 15:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(progressMain, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
						{
							num3 = 1;
						}
						continue;
					case 34:
						clsLogin_Lisence.SYS_Login_Info_Lisence.I_Hotline = cSTR_LISENCE_CHECK_RESULT.hotline;
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
						{
							num3 = 20;
						}
						continue;
					case 7:
						RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblResult, "", RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
						num3 = 41;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
						{
							num3 = 15;
						}
						continue;
					case 27:
						rpeYubnl4hLaO9iAlSB.SYS_KCS_Token.bbYEadbrY5(15);
						num3 = 36;
						continue;
					case 17:
						clsLogin_Lisence.SYS_Login_Info_Lisence.C_Password = HGHnhDTD7Fn8L29errOu.DwUTAOlWLtI(txtPassword, HGHnhDTD7Fn8L29errOu.H5CTDyLo6CH);
						num3 = 24;
						continue;
					case 6:
						clsLogin_Lisence.SYS_Login_Info_Lisence.F_Email_DoanhNghiep = kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtEmail_company, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM);
						num3 = 25;
						continue;
					case 10:
						clsLogin_Lisence.SYS_Login_Info_Lisence.A_Lisence_Mode = 2;
						num3 = 30;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
						{
							num3 = 38;
						}
						continue;
					case 22:
						clsLogin_Lisence.SYS_Login_Info_Lisence.Save();
						num = 2;
						break;
					case 13:
						clsLogin_Lisence.SYS_Login_Info_Lisence.is_trial_lisence = cSTR_LISENCE_CHECK_RESULT.is_trial_lisence;
						num3 = 22;
						continue;
					case 24:
						clsLogin_Lisence.SYS_Login_Info_Lisence.D_IsAutoLogin = UOHJyaTIiPNygleL0U16.DwUTAOlWLtI(chkAutoLogin, UOHJyaTIiPNygleL0U16.OwETIrsE1xw).Value;
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
						{
							num3 = 35;
						}
						continue;
					case 2:
						kcs_common.clsSYS_VAR.SYS_KCSLoginState = false;
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
						{
							num3 = 7;
						}
						continue;
					case 29:
						clsLogin_Lisence.SYS_Login_Info_Lisence.H_Lisence_Expdate = cSTR_LISENCE_CHECK_RESULT.edate;
						num3 = 33;
						continue;
					case 25:
						clsLogin_Lisence.SYS_Login_Info_Lisence.G_ApiToken = cSTR_LISENCE_CHECK_RESULT.api_token;
						num3 = 29;
						continue;
					case 23:
						kcs_common.clsSYS_VAR.SYS_KCSLoginState = true;
						num3 = 19;
						continue;
					case 11:
						flag3 = clsLogin_KCS.Http_KCS_LoginByLisence(clsLogin_Lisence.SYS_Login_Info_Lisence.B_Email, clsLogin_Lisence.SYS_Login_Info_Lisence.B_Email);
						num = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
						{
							num = 43;
						}
						break;
					case 28:
						MYM5gJTIkZagRp8YAoXZ.DwUTAOlWLtI(butLogin, true, MYM5gJTIkZagRp8YAoXZ.dbvTI3W1S3B);
						num3 = 38;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
						{
							num3 = 16;
						}
						continue;
					case 12:
					case 18:
						MYM5gJTIkZagRp8YAoXZ.DwUTAOlWLtI(butLogin, false, MYM5gJTIkZagRp8YAoXZ.dbvTI3W1S3B);
						num3 = 7;
						continue;
					case 35:
						clsLogin_Lisence.SYS_Login_Info_Lisence.E_IsCompany = UOHJyaTIiPNygleL0U16.DwUTAOlWLtI(chkCompany_Lisence, UOHJyaTIiPNygleL0U16.OwETIrsE1xw).Value;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
						{
							num3 = 22;
						}
						continue;
					case 26:
						if (check)
						{
							num = 10;
							break;
						}
						goto case 3;
					case 16:
						return;
					case 20:
						return;
					case 4:
						check = cSTR_LISENCE_CHECK_RESULT.check;
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
						{
							num3 = 26;
						}
						continue;
					case 1:
						cSTR_LISENCE_CHECK_RESULT = BXbdpynrWo7Nby5g3ox.a97nuY25B1(kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtEmail, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM), HGHnhDTD7Fn8L29errOu.DwUTAOlWLtI(txtPassword, HGHnhDTD7Fn8L29errOu.H5CTDyLo6CH), UOHJyaTIiPNygleL0U16.DwUTAOlWLtI(chkCompany_Lisence, UOHJyaTIiPNygleL0U16.OwETIrsE1xw).Value, kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtEmail_company, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM));
						num3 = 5;
						continue;
					case 14:
						if (!flag)
						{
							num3 = 9;
							continue;
						}
						goto case 27;
					case 8:
						clsLogin_Lisence.SYS_Login_Info_Lisence.H_Lisence_Type_Array = cSTR_LISENCE_CHECK_RESULT.lisence_type_array;
						num3 = 34;
						continue;
					case 33:
						clsLogin_Lisence.SYS_Login_Info_Lisence.H_Lisence_Type = cSTR_LISENCE_CHECK_RESULT.lisence_type;
						num = 8;
						break;
					case 3:
						RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblResult, TJqU4mnKjOvL6ubL4Ip.rxhnVaqCKp(cSTR_LISENCE_CHECK_RESULT.error_id), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
						num3 = 28;
						continue;
					case 5:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(progressMain, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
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
		}
	}

	private void qc50oufhGL(object P_0, RoutedEventArgs P_1)
	{
		int num = 2;
		vSignIn vSignIn2 = default;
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
				case 1:
					jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vSignIn2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
					{
						num2 = 0;
					}
					break;
				case 0:
					return;
				case 2:
					vSignIn2 = new vSignIn();
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
					{
						num2 = 1;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	private void saD0IHpxLp(object P_0, RoutedEventArgs P_1)
	{
		int num = 1;
		vReset_Password vReset_Password2 = default;
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 1:
					vReset_Password2 = new vReset_Password();
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
					{
						num2 = 3;
					}
					continue;
				case 2:
					return;
				case 0:
					jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vReset_Password2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
					{
						num2 = 7;
					}
					continue;
				}
				break;
			}
		}
		while (num == 990);
	}

	private void EuZ0hT0f1n(object P_0, RoutedEventArgs P_1)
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
					OOuT6YTwPiPliIyoq0Un.DwUTAOlWLtI(this, false, OOuT6YTwPiPliIyoq0Un.LPPTwSYxv1v);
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

	private void bAQ09cO2x7(object P_0, RoutedEventArgs P_1)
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
						if (num2 != 11)
						{
							if (num2 == 992)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						result = false;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
						{
							num3 = 4;
						}
						continue;
					case 2:
						break;
					case 1:
						clsLogin_Lisence.SYS_Login_Info_Lisence.Set_Default();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
						{
							num3 = 9;
						}
						continue;
					case 4:
						OOuT6YTwPiPliIyoq0Un.DwUTAOlWLtI(this, false, OOuT6YTwPiPliIyoq0Un.LPPTwSYxv1v);
						num3 = 3;
						continue;
					case 0:
						clsLogin_Lisence.SYS_Login_Info_Lisence.Save();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
						{
							num3 = 2;
						}
						continue;
					case 3:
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
			rpeYubnl4hLaO9iAlSB.SYS_KCS_Token.b4xEgy9NcE();
			num = 11;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
			{
				num = 10;
			}
		}
	}

	static vLogin_Lisence()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool nXZ6mpwEVrPpYHqumajV()
	{
		return kjW0T8wEpIqOBl7ocX0j == null;
	}

	internal static vLogin_Lisence KOvmivwEnt7osflt77LL()
	{
		return kjW0T8wEpIqOBl7ocX0j;
	}
}
