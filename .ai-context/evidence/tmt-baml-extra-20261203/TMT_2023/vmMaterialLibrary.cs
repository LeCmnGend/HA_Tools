using CYJNnyMJ6nK08TNYbtw;
using TMT_2023.KCSLibrary;
using b3vSW1gwF4lElEDwdse;

namespace TMT_2023;

public class vmMaterialLibrary : PropertyChangedBase
{
	public static vmMaterialLibrary DcMaterialLibrary;

	private ObservableRangeCollection<mol_SYS_Type.Material> _ListMaterial;

	private int _IndSelected;

	internal static vmMaterialLibrary MN9h25TePvWFUP3firN3;

	public ObservableRangeCollection<mol_SYS_Type.Material> ListMaterial
	{
		get
		{
			int num = 1;
			ObservableRangeCollection<mol_SYS_Type.Material> listMaterial = default;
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
						return listMaterial;
					case 1:
						break;
					}
					goto IL_003b;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_003b;
					IL_003b:
					listMaterial = _ListMaterial;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
					{
						num2 = 0;
					}
				}
			}
		}
		set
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
						if (num == 990)
						{
							goto end_IL_0014;
						}
						goto case 2;
					case 2:
						_ListMaterial = value;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
						{
							num2 = 5;
						}
						break;
					case 1:
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F7BA50 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122));
						num2 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
						{
							num2 = 0;
						}
						break;
					case 0:
						return;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}
	}

	public int IndSelected
	{
		get
		{
			int num = 1;
			int indSelected = default;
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
						indSelected = _IndSelected;
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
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
					return indSelected;
				}
			}
		}
		set
		{
			int num = 2;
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
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31372428 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b));
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
						{
							num2 = 4;
						}
						continue;
					case 2:
						_IndSelected = value;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb != 0)
						{
							num2 = 0;
						}
						continue;
					}
					break;
				}
			}
			while (num == 990);
		}
	}

	static vmMaterialLibrary()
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
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb != 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
						{
							num3 = 6;
						}
						continue;
					case 3:
						break;
					case 0:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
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
			DcMaterialLibrary = new vmMaterialLibrary();
			num = 10;
		}
	}

	public vmMaterialLibrary()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
		{
			num = 4;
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

	internal static bool uYW7OlTeSiKB4vgGHxwX()
	{
		return MN9h25TePvWFUP3firN3 == null;
	}

	internal static vmMaterialLibrary PPqAPGTeztEuWUA1uVKi()
	{
		return MN9h25TePvWFUP3firN3;
	}
}
