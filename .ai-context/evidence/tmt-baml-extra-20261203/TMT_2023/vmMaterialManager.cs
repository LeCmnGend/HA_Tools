using CYJNnyMJ6nK08TNYbtw;
using TMT_2023.KCSLibrary;
using b3vSW1gwF4lElEDwdse;

namespace TMT_2023;

public class vmMaterialManager : PropertyChangedBase
{
	public static vmMaterialManager DcMaterialMgr;

	private ObservableRangeCollection<mol_SYS_Type.Material> _ListMaterial;

	private int _IndSelected;

	private ObservableRangeCollection<int> _ListIndSelected;

	private static vmMaterialManager mLZhNYTMAZPMHHOjLZB1;

	public ObservableRangeCollection<mol_SYS_Type.Material> ListMaterial
	{
		get
		{
			int num = 2;
			ObservableRangeCollection<mol_SYS_Type.Material> listMaterial = default;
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
					case 1:
						return listMaterial;
					case 2:
						listMaterial = _ListMaterial;
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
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
					case 0:
						return;
					case 2:
						_ListMaterial = value;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
						{
							num2 = 7;
						}
						break;
					case 1:
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B56122 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870));
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
						{
							num2 = 5;
						}
						break;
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
			int num = 2;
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
					case 0:
					case 1:
						return indSelected;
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
					indSelected = _IndSelected;
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
					{
						num2 = 1;
					}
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
					case 1:
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2855F14E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0));
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
						{
							num2 = 2;
						}
						continue;
					case 2:
						_IndSelected = value;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 != 0)
						{
							num2 = 7;
						}
						continue;
					case 0:
						return;
					}
					break;
				}
			}
			while (num == 990);
		}
	}

	public ObservableRangeCollection<int> ListIndSelected
	{
		get
		{
			int num = 2;
			ObservableRangeCollection<int> listIndSelected = default;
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
						listIndSelected = _ListIndSelected;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
						{
							num2 = 3;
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
					return listIndSelected;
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
					case 2:
						return;
					case 1:
						_ListIndSelected = value;
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
						break;
					}
					goto IL_0061;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0061;
					IL_0061:
					OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1448D546 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118));
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	static vmMaterialManager()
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
						if (num2 == 10)
						{
							Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
							{
								num3 = 5;
							}
							continue;
						}
						goto IL_0037;
					case 3:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num3 = 2;
						continue;
					case 1:
						break;
					case 0:
						return;
					case 2:
						goto end_IL_0010;
					}
					goto IL_007d;
					IL_0037:
					if (num2 == 991)
					{
						break;
					}
					goto IL_007d;
					IL_007d:
					DcMaterialMgr = new vmMaterialManager();
					num3 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
					{
						num3 = 5;
					}
				}
				continue;
				end_IL_0010:
				break;
			}
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			num = 10;
		}
	}

	public vmMaterialManager()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 6;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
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

	internal static bool CBa3IVTMTepjv8PqoLPS()
	{
		return mLZhNYTMAZPMHHOjLZB1 == null;
	}

	internal static vmMaterialManager RgSWAJTMwP7vqsHmqCUd()
	{
		return mLZhNYTMAZPMHHOjLZB1;
	}
}
