using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;

namespace kcs_assistant;

public class MainViewModel : INotifyPropertyChanged
{
	public static MainViewModel vmMain;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private PropertyChangedEventHandler PropertyChangedEvent;

	private static MainViewModel dE9twJwmybBYhUHaQ8f5;

	public ObservableCollection<string> folder_list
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
					case 1:
						field = value;
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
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

	public event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		add
		{
			int num = 1;
			PropertyChangedEventHandler propertyChangedEventHandler2 = default;
			PropertyChangedEventHandler value2 = default;
			PropertyChangedEventHandler propertyChangedEventHandler = default;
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
							goto IL_00a5;
						case 2:
							propertyChangedEventHandler2 = Interlocked.CompareExchange(ref PropertyChangedEvent, value2, propertyChangedEventHandler);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
							{
								num3 = 5;
							}
							continue;
						case 1:
							propertyChangedEventHandler2 = PropertyChangedEvent;
							num = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
							{
								num = 11;
							}
							break;
						case 3:
							return;
						case 0:
							if ((object)propertyChangedEventHandler2 == propertyChangedEventHandler)
							{
								num3 = 3;
								continue;
							}
							goto IL_00a5;
						case 4:
							{
								value2 = (PropertyChangedEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(propertyChangedEventHandler, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
								num = 2;
								break;
							}
							IL_00a5:
							propertyChangedEventHandler = propertyChangedEventHandler2;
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
		[CompilerGenerated]
		remove
		{
			int num = 4;
			PropertyChangedEventHandler propertyChangedEventHandler = default;
			PropertyChangedEventHandler propertyChangedEventHandler2 = default;
			PropertyChangedEventHandler value2 = default;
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
							if ((object)propertyChangedEventHandler == propertyChangedEventHandler2)
							{
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
								{
									num3 = 8;
								}
								continue;
							}
							goto case 3;
						case 0:
							value2 = (PropertyChangedEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(propertyChangedEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 2;
							continue;
						case 2:
							break;
						case 3:
							propertyChangedEventHandler2 = propertyChangedEventHandler;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
							{
								num3 = 4;
							}
							continue;
						case 4:
							propertyChangedEventHandler = PropertyChangedEvent;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
							{
								num3 = 1;
							}
							continue;
						case 1:
							return;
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
				propertyChangedEventHandler = Interlocked.CompareExchange(ref PropertyChangedEvent, value2, propertyChangedEventHandler2);
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
				{
					num = 4;
				}
			}
		}
	}

	static MainViewModel()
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
						if (num2 != 10)
						{
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						return;
					case 1:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						break;
					case 3:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
						{
							num3 = 4;
						}
						continue;
					case 0:
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
						{
							num3 = 3;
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
			vmMain = new MainViewModel();
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
			{
				num = 10;
			}
		}
	}

	protected void OnPropertyChanged([CallerMemberName] string name = null)
	{
		int num = 1;
		PropertyChangedEventHandler propertyChangedEventHandler = default;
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
						propertyChangedEventHandler(this, new PropertyChangedEventArgs(name));
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
						{
							num3 = 2;
						}
						continue;
					case 2:
						return;
					case 0:
						break;
					case 1:
						propertyChangedEventHandler = PropertyChangedEvent;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
						{
							num3 = 6;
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
			if (propertyChangedEventHandler == null)
			{
				break;
			}
			num = 4;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
			{
				num = 9;
			}
		}
	}

	public MainViewModel()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 1;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
		{
			num = 1;
		}
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num2 == 989)
				{
					num = num2;
					break;
				}
				return;
			case 1:
				folder_list = new ObservableCollection<string>();
				num = 2;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
				{
					num = 0;
				}
				break;
			case 0:
				return;
			}
		}
	}

	internal static bool zU1smlwmi2Oc5VspGiFN()
	{
		return dE9twJwmybBYhUHaQ8f5 == null;
	}

	internal static MainViewModel hDIIW6wmrqRmFhj3SJ52()
	{
		return dE9twJwmybBYhUHaQ8f5;
	}
}
