using CYJNnyMJ6nK08TNYbtw;
using TMT_2023.KCSLibrary;
using b3vSW1gwF4lElEDwdse;

namespace TMT_2023;

public class vmHieuChinhGroupLoadCase : PropertyChangedBase
{
	public static vmHieuChinhGroupLoadCase DcHieuChinhGroupLoadCase;

	private string _Name;

	private ObservableRangeCollection<mol_SYS_Type.LoadCase> _ListLoadCase;

	private ObservableRangeCollection<mol_SYS_Type.LoadCase> _ListSelectedLoadCase;

	internal static vmHieuChinhGroupLoadCase R0j5ZdTe3329E3pAZYjr;

	public string Name
	{
		get
		{
			int num = 1;
			string name = default;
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
					case 0:
					case 2:
						return name;
					case 1:
						name = _Name;
						num2 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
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
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AE4797 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808));
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
						{
							num2 = 4;
						}
						continue;
					case 2:
						return;
					case 1:
						_Name = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
						{
							num2 = 3;
						}
						continue;
					}
					break;
				}
			}
			while (num == 990);
		}
	}

	public ObservableRangeCollection<mol_SYS_Type.LoadCase> ListLoadCase
	{
		get
		{
			int num = 2;
			ObservableRangeCollection<mol_SYS_Type.LoadCase> listLoadCase = default;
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
					case 1:
						return listLoadCase;
					case 2:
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
					listLoadCase = _ListLoadCase;
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
					{
						num2 = 1;
					}
				}
			}
		}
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
						if (num == 990)
						{
							goto end_IL_0014;
						}
						goto case 0;
					case 0:
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E9A777 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911));
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
						{
							num2 = 0;
						}
						break;
					case 1:
						_ListLoadCase = value;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
						{
							num2 = 0;
						}
						break;
					case 2:
						return;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}
	}

	public ObservableRangeCollection<mol_SYS_Type.LoadCase> ListSelectedLoadCase
	{
		get
		{
			int num = 2;
			ObservableRangeCollection<mol_SYS_Type.LoadCase> listSelectedLoadCase = default;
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
						listSelectedLoadCase = _ListSelectedLoadCase;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
						{
							num2 = 6;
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
					return listSelectedLoadCase;
				}
			}
		}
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
						goto IL_0025;
					case 0:
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x472074E6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7));
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
						{
							num2 = 2;
						}
						continue;
					case 2:
						return;
					case 1:
						break;
					}
					goto IL_007a;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_007a;
					IL_007a:
					_ListSelectedLoadCase = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
					{
						num2 = 7;
					}
				}
			}
		}
	}

	static vmHieuChinhGroupLoadCase()
	{
		int num = 3;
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
						DcHieuChinhGroupLoadCase = new vmHieuChinhGroupLoadCase();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
						{
							num3 = 4;
						}
						continue;
					case 3:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num3 = 2;
						continue;
					case 0:
						return;
					case 1:
						break;
					case 2:
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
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
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			num = 10;
		}
	}

	public vmHieuChinhGroupLoadCase()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
		{
			num = 0;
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
					continue;
				}
				break;
			case 1:
				return;
			case 0:
				break;
			}
			_Name = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE0AA08 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea);
			num = 5;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
			{
				num = 1;
			}
		}
	}

	internal static bool cutMp4Teu0R0JH7YLrnl()
	{
		return R0j5ZdTe3329E3pAZYjr == null;
	}

	internal static vmHieuChinhGroupLoadCase xG490fTeCw1IFcv3ZS9V()
	{
		return R0j5ZdTe3329E3pAZYjr;
	}
}
