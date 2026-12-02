using System;
using System.Collections.Generic;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json.Linq;
using TMT_2023.KCSLibrary;
using b3vSW1gwF4lElEDwdse;

namespace TMT_2023;

[StandardModule]
public sealed class mol_SYS_Type
{
	public class Material : PropertyChangedBase, IEquatable<Material>
	{
		private string _Name;

		private double _TrongLuong;

		private double _HSDoTinCay;

		private string _DonVi;

		internal static Material QjbLN1TgKdAckmvfkkxA;

		public string Name
		{
			get
			{
				int num = 2;
				string name = default;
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
							return name;
						case 2:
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
						name = _Name;
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
						{
							num2 = 1;
						}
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
						case 1:
							_Name = value;
							num2 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
							{
								num2 = 0;
							}
							continue;
						case 0:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A69BC7F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31));
							num2 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
							{
								num2 = 2;
							}
							continue;
						case 2:
							return;
						}
						break;
					}
				}
				while (num == 990);
			}
		}

		public double TrongLuong
		{
			get
			{
				int num = 1;
				double trongLuong = default;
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
							trongLuong = _TrongLuong;
							num2 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
							{
								num2 = 0;
							}
							continue;
						case 0:
						case 2:
							break;
						}
						goto IL_0060;
						IL_0025:
						if (num == 990)
						{
							break;
						}
						goto IL_0060;
						IL_0060:
						return trongLuong;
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
						case 2:
							_TrongLuong = value;
							num2 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
							{
								num2 = 1;
							}
							continue;
						case 0:
							return;
						case 1:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE980B8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060));
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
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
		}

		public string DonVi
		{
			get
			{
				int num = 2;
				string donVi = default;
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
								break;
							}
							goto case 2;
						case 2:
							donVi = _DonVi;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
							{
								num2 = 1;
							}
							continue;
						case 0:
						case 1:
							return donVi;
						}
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
							_DonVi = value;
							num2 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
							{
								num2 = 1;
							}
							break;
						case 1:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953BBBF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f));
							num2 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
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
		}

		public double HSDoTinCay
		{
			get
			{
				int num = 2;
				double hSDoTinCay = default;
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
								break;
							}
							goto case 2;
						case 2:
							hSDoTinCay = _HSDoTinCay;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
							{
								num2 = 1;
							}
							continue;
						case 0:
						case 1:
							return hSDoTinCay;
						}
						break;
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
						case 2:
							_HSDoTinCay = value;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
							{
								num2 = 1;
							}
							continue;
						case 0:
							return;
						case 1:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F26EF90 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321));
							num2 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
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

		public Material(string _name, double _trongLuong, string _DonVi, double _hsDoTinCay)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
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
							if (num2 != 11)
							{
								if (num2 == 991)
								{
									goto end_IL_003e;
								}
								goto case 2;
							}
							TrongLuong = _trongLuong;
							num = 1;
							break;
						case 3:
							return;
						case 0:
							HSDoTinCay = _hsDoTinCay;
							num = 3;
							break;
						case 1:
							DonVi = _DonVi;
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
							{
								num3 = 0;
							}
							continue;
						case 2:
							Name = _name;
							num = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
							{
								num = 11;
							}
							break;
						}
						goto end_IL_003a;
						continue;
						end_IL_003e:
						break;
					}
					continue;
					end_IL_003a:
					break;
				}
			}
		}

		public object Copy()
		{
			int num = 2;
			object result = default;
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
						result = Sw2qd4TH8Q8Qt6hV9Itl.DwUTAOlWLtI(this, Sw2qd4TH8Q8Qt6hV9Itl.Jj7THUCop2i);
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb != 0)
						{
							num2 = 4;
						}
						continue;
					case 0:
					case 1:
						break;
					}
					goto IL_0065;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0065;
					IL_0065:
					return result;
				}
			}
		}

		public bool Equals1(Material other)
		{
			int num = 5;
			bool result = default;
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
								goto case 7;
							}
							num4 = ((HSDoTinCay == other.HSDoTinCay) ? 1 : 0);
							goto IL_01bd;
						case 9:
							result = true;
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
							{
								num3 = 2;
							}
							continue;
						case 0:
						case 1:
						case 8:
							return result;
						case 3:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_DonVi, other.DonVi, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
							{
								break;
							}
							goto case 4;
						case 6:
							result = false;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
							{
								num3 = 3;
							}
							continue;
						case 7:
							if (flag)
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
								{
									num3 = 9;
								}
								continue;
							}
							goto case 6;
						case 5:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(Name, other.Name, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
							{
								num3 = 4;
								continue;
							}
							goto case 2;
						case 2:
							if (TrongLuong == other.TrongLuong)
							{
								num3 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
								{
									num3 = 15;
								}
								continue;
							}
							goto case 4;
						case 4:
							{
								num4 = 0;
								goto IL_01bd;
							}
							IL_01bd:
							flag = (byte)num4 != 0;
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 != 0)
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
				num = 16;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
				{
					num = 3;
				}
			}
		}

		bool IEquatable<Material>.Equals(Material other)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Equals1
			return this.Equals1(other);
		}

		static Material()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool Gqnc6ATgpnOXgS9IP1wG()
		{
			return QjbLN1TgKdAckmvfkkxA == null;
		}

		internal static Material ziCChHTgVPd7ScRPvqAs()
		{
			return QjbLN1TgKdAckmvfkkxA;
		}
	}

	public class Slab : PropertyChangedBase
	{
		private string _Name;

		private ObservableRangeCollection<VatLieuCauTaoSan> _ListVatLieuCauTao;

		internal static Slab aUqbjMTgnlLerfCROBRk;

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
								break;
							}
							goto case 1;
						case 1:
							name = _Name;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
							{
								num2 = 4;
							}
							continue;
						case 0:
						case 2:
							return name;
						}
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
							_Name = value;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
							{
								num2 = 1;
							}
							break;
						case 1:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F75DA9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70));
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
							{
								num2 = 3;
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

		public ObservableRangeCollection<VatLieuCauTaoSan> ListVatLieuCauTao
		{
			get
			{
				int num = 2;
				ObservableRangeCollection<VatLieuCauTaoSan> listVatLieuCauTao = default;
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
								break;
							}
							goto case 2;
						case 2:
							listVatLieuCauTao = _ListVatLieuCauTao;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
							{
								num2 = 2;
							}
							continue;
						case 0:
						case 1:
							return listVatLieuCauTao;
						}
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
							goto case 1;
						case 1:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE0ABC8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea));
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
							{
								num2 = 0;
							}
							break;
						case 2:
							_ListVatLieuCauTao = value;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
							{
								num2 = 1;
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

		public Slab(string _name, ObservableRangeCollection<VatLieuCauTaoSan> _listVatLieu)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 5;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
			{
				num = 0;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 990)
					{
						num = num2;
						break;
					}
					goto case 2;
				case 2:
					ListVatLieuCauTao = _listVatLieu;
					num = 8;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
					{
						num = 1;
					}
					break;
				case 1:
					return;
				case 0:
					Name = _name;
					num = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
					{
						num = 2;
					}
					break;
				}
			}
		}

		public object Copy()
		{
			int num = 2;
			object result = default;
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
						return result;
					case 2:
						result = Sw2qd4TH8Q8Qt6hV9Itl.DwUTAOlWLtI(this, Sw2qd4TH8Q8Qt6hV9Itl.Jj7THUCop2i);
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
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

		static Slab()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool vUYi1ATg07IG4P03HX8v()
		{
			return aUqbjMTgnlLerfCROBRk == null;
		}

		internal static Slab zqu1EdTgcXy6dd5w93u8()
		{
			return aUqbjMTgnlLerfCROBRk;
		}
	}

	public class VatLieuCauTaoSan : PropertyChangedBase
	{
		private Material _VatLieu;

		private string _ChieuDay;

		private double _TaiTieuChuan;

		private double _TaiTinhToan;

		internal static VatLieuCauTaoSan YTLIjiTgECduY2Pnu8BP;

		public Material VatLieu
		{
			get
			{
				int num = 1;
				Material vatLieu = default;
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
								break;
							}
							goto case 1;
						case 1:
							vatLieu = _VatLieu;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
							{
								num2 = 6;
							}
							continue;
						case 0:
						case 2:
							return vatLieu;
						}
						break;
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
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2855EB06 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0));
							num2 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
							{
								num2 = 2;
							}
							break;
						case 1:
							_VatLieu = value;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
							{
								num2 = 4;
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

		public string ChieuDay
		{
			get
			{
				int num = 1;
				string chieuDay = default;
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
							chieuDay = _ChieuDay;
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
						goto IL_0060;
						IL_0025:
						if (num == 990)
						{
							break;
						}
						goto IL_0060;
						IL_0060:
						return chieuDay;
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
								OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1564872138 ^ -162508475 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911));
								num3 = 8;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
								{
									num3 = 1;
								}
								continue;
							case 2:
								break;
							case 1:
								Recalculate();
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
								{
									num3 = 3;
								}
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
					_ChieuDay = value;
					num = 9;
				}
			}
		}

		public double TaiTieuChuan
		{
			get
			{
				int num = 2;
				double taiTieuChuan = default;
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
							taiTieuChuan = _TaiTieuChuan;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
							{
								num2 = 1;
							}
							continue;
						case 0:
						case 1:
							break;
						}
						goto IL_0060;
						IL_0025:
						if (num == 990)
						{
							break;
						}
						goto IL_0060;
						IL_0060:
						return taiTieuChuan;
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
						case 2:
							_TaiTieuChuan = value;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
							{
								num2 = 1;
							}
							continue;
						case 0:
							return;
						case 1:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C67D11 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e));
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
							{
								num2 = 5;
							}
							continue;
						}
						break;
					}
				}
				while (num == 990);
			}
		}

		public double TaiTinhToan
		{
			get
			{
				int num = 1;
				double taiTinhToan = default;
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
							taiTinhToan = _TaiTinhToan;
							num2 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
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
						return taiTinhToan;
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
						case 0:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B6336C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30));
							num2 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
							{
								num2 = 1;
							}
							continue;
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
						_TaiTinhToan = value;
						num2 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public VatLieuCauTaoSan(Material _vatLieu, string _chieuDay)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
			{
				num = 0;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 990)
					{
						num = num2;
						break;
					}
					goto case 0;
				case 0:
					ChieuDay = _chieuDay;
					num = 2;
					break;
				case 1:
					VatLieu = _vatLieu;
					num = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
					{
						num = 0;
					}
					break;
				case 2:
					return;
				}
			}
		}

		public void Recalculate()
		{
			int num = 5;
			bool flag5 = default;
			bool flag3 = default;
			bool flag4 = default;
			bool flag2 = default;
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
							if (num2 != 30)
							{
								if (num2 == 1011)
								{
									goto end_IL_0014;
								}
								goto case 0;
							}
							TaiTinhToan = TaiTieuChuan * VatLieu.HSDoTinCay;
							num3 = 7;
							continue;
						case 23:
							flag5 = XhgM08Twl7P2ljuAS8Dm.DwUTAOlWLtI(VatLieu.DonVi, XhgM08Twl7P2ljuAS8Dm.KiOTwWGhbxF);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
							{
								num3 = 24;
							}
							continue;
						case 12:
						case 17:
							flag3 = bUpGtUTTlVw77UHcudM5.DwUTAOlWLtI(VatLieu.DonVi, bUpGtUTTlVw77UHcudM5.tCITTWoj5Y1) == 2.0;
							num3 = 15;
							continue;
						case 5:
							flag4 = VatLieu != null;
							num3 = 18;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
							{
								num3 = 4;
							}
							continue;
						case 21:
							flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(VatLieu.DonVi, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111B7D22 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
							{
								num3 = 2;
							}
							continue;
						case 15:
							if (flag3)
							{
								num3 = 3;
								continue;
							}
							return;
						case 8:
							return;
						case 20:
							return;
						case 6:
							if (!flag2)
							{
								num3 = 10;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
								{
									num3 = 25;
								}
								continue;
							}
							goto case 16;
						case 7:
							return;
						case 9:
							return;
						case 18:
							return;
						case 0:
							TaiTinhToan = TaiTieuChuan * VatLieu.HSDoTinCay;
							num3 = 8;
							continue;
						case 14:
							flag = bUpGtUTTlVw77UHcudM5.DwUTAOlWLtI(VatLieu.DonVi, bUpGtUTTlVw77UHcudM5.tCITTWoj5Y1) == 1.0;
							num3 = 19;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
							{
								num3 = 11;
							}
							continue;
						case 2:
							TaiTinhToan = TaiTieuChuan * VatLieu.HSDoTinCay;
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
							{
								num3 = 20;
							}
							continue;
						case 1:
							if (flag5)
							{
								num3 = 18;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
								{
									num3 = 14;
								}
								continue;
							}
							goto case 21;
						case 16:
							TaiTieuChuan = VatLieu.TrongLuong * bUpGtUTTlVw77UHcudM5.DwUTAOlWLtI(ChieuDay, bUpGtUTTlVw77UHcudM5.tCITTWoj5Y1) / 1000.0;
							num = 30;
							break;
						case 13:
							TaiTinhToan = TaiTieuChuan * VatLieu.HSDoTinCay;
							num3 = 9;
							continue;
						case 22:
							TaiTieuChuan = VatLieu.TrongLuong * bUpGtUTTlVw77UHcudM5.DwUTAOlWLtI(ChieuDay, bUpGtUTTlVw77UHcudM5.tCITTWoj5Y1) / 1000.0;
							num3 = 24;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
							{
								num3 = 2;
							}
							continue;
						case 4:
							if (!flag4)
							{
								num = 18;
								break;
							}
							goto case 23;
						case 3:
							TaiTieuChuan = VatLieu.TrongLuong;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
							{
								num3 = 25;
							}
							continue;
						case 19:
							if (!flag)
							{
								num3 = 25;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
								{
									num3 = 17;
								}
								continue;
							}
							goto case 22;
						case 10:
						case 11:
							TaiTieuChuan = VatLieu.TrongLuong;
							num3 = 13;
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

		public object Copy()
		{
			int num = 2;
			object result = default;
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
							break;
						}
						goto case 2;
					case 2:
						result = Sw2qd4TH8Q8Qt6hV9Itl.DwUTAOlWLtI(this, Sw2qd4TH8Q8Qt6hV9Itl.Jj7THUCop2i);
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
						{
							num2 = 1;
						}
						continue;
					case 0:
					case 1:
						return result;
					}
					break;
				}
			}
		}

		static VatLieuCauTaoSan()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool LecGjmTgDlxTvM4GaSIX()
		{
			return YTLIjiTgECduY2Pnu8BP == null;
		}

		internal static VatLieuCauTaoSan ypJW0vTgRLWEaxoLrdmG()
		{
			return YTLIjiTgECduY2Pnu8BP;
		}
	}

	public class Wall : PropertyChangedBase
	{
		private string _Name;

		private ObservableRangeCollection<VatLieuCauTaoTuong> _ListVatLieuCauTao;

		private static Wall gjVVmSTgYqMVUWYBtWKq;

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
							goto IL_0025;
						case 1:
							name = _Name;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
							{
								num2 = 7;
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
						return name;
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
						case 1:
							_Name = value;
							num2 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
							{
								num2 = 0;
							}
							continue;
						case 2:
							return;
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
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB6D8EE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f));
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
						{
							num2 = 4;
						}
					}
				}
			}
		}

		public ObservableRangeCollection<VatLieuCauTaoTuong> ListVatLieuCauTao
		{
			get
			{
				int num = 1;
				ObservableRangeCollection<VatLieuCauTaoTuong> listVatLieuCauTao = default;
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
							return listVatLieuCauTao;
						case 1:
							listVatLieuCauTao = _ListVatLieuCauTao;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
							{
								num2 = 4;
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
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D83DF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc));
							num2 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
							{
								num2 = 2;
							}
							continue;
						case 1:
							break;
						case 2:
							return;
						}
						goto IL_0078;
						IL_0025:
						if (num == 990)
						{
							break;
						}
						goto IL_0078;
						IL_0078:
						_ListVatLieuCauTao = value;
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public Wall(string _name, ObservableRangeCollection<VatLieuCauTaoTuong> _listVatLieu)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
			{
				num = 1;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 990)
					{
						num = num2;
						break;
					}
					return;
				case 2:
					return;
				case 0:
					ListVatLieuCauTao = _listVatLieu;
					num = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
					{
						num = 2;
					}
					break;
				case 1:
					Name = _name;
					num = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
					{
						num = 3;
					}
					break;
				}
			}
		}

		public object Copy()
		{
			int num = 2;
			object result = default;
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
						result = Sw2qd4TH8Q8Qt6hV9Itl.DwUTAOlWLtI(this, Sw2qd4TH8Q8Qt6hV9Itl.Jj7THUCop2i);
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 1:
						break;
					}
					goto IL_0089;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0089;
					IL_0089:
					return result;
				}
			}
		}

		static Wall()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool ror9nOTgmvnR2jswDYMf()
		{
			return gjVVmSTgYqMVUWYBtWKq == null;
		}

		internal static Wall MibdblTgtdYJjapo68Ub()
		{
			return gjVVmSTgYqMVUWYBtWKq;
		}
	}

	public class VatLieuCauTaoTuong : PropertyChangedBase
	{
		private Material _VatLieu;

		private string _ChieuDay;

		private static VatLieuCauTaoTuong ftcA2yTgqgZrv5QhBptK;

		public Material VatLieu
		{
			get
			{
				int num = 1;
				Material vatLieu = default;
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
							return vatLieu;
						case 1:
							vatLieu = _VatLieu;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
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
				int num = 2;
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
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AE436F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808));
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
							{
								num2 = 3;
							}
							continue;
						case 2:
							break;
						case 0:
							return;
						}
						goto IL_007e;
						IL_0025:
						if (num == 990)
						{
							break;
						}
						goto IL_007e;
						IL_007e:
						_VatLieu = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
						{
							num2 = 1;
						}
					}
				}
			}
		}

		public string ChieuDay
		{
			get
			{
				int num = 1;
				string chieuDay = default;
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
							chieuDay = _ChieuDay;
							num2 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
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
						return chieuDay;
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
						case 1:
							_ChieuDay = value;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
							{
								num2 = 6;
							}
							continue;
						case 0:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E6FC64 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9));
							num2 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
							{
								num2 = 7;
							}
							continue;
						case 2:
							return;
						}
						break;
					}
				}
				while (num == 990);
			}
		}

		public VatLieuCauTaoTuong(Material _vatLieu, string _chieuDay)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
			{
				num = 0;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 990)
					{
						num = num2;
						break;
					}
					goto case 2;
				case 1:
					return;
				case 2:
					ChieuDay = _chieuDay;
					num = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
					{
						num = 1;
					}
					break;
				case 0:
					VatLieu = _vatLieu;
					num = 2;
					break;
				}
			}
		}

		public object Copy()
		{
			int num = 2;
			object result = default;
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
							break;
						}
						goto case 2;
					case 2:
						result = Sw2qd4TH8Q8Qt6hV9Itl.DwUTAOlWLtI(this, Sw2qd4TH8Q8Qt6hV9Itl.Jj7THUCop2i);
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 1:
						return result;
					}
					break;
				}
			}
		}

		static VatLieuCauTaoTuong()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool NHb5nnTgfLZIwgjG3iMq()
		{
			return ftcA2yTgqgZrv5QhBptK == null;
		}

		internal static VatLieuCauTaoTuong xeYg3fTgsvd2Y3F22d2b()
		{
			return ftcA2yTgqgZrv5QhBptK;
		}
	}

	public class Story : PropertyChangedBase
	{
		private double _Height;

		private double _HSLoMoCua;

		internal static Story WWmg9uTgaVVCvCAqWewI;

		public double Height
		{
			get
			{
				int num = 1;
				double height = default;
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
							height = _Height;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
							{
								num2 = 0;
							}
							continue;
						case 0:
						case 2:
							break;
						}
						goto IL_0060;
						IL_0025:
						if (num == 990)
						{
							break;
						}
						goto IL_0060;
						IL_0060:
						return height;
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
						case 2:
							return;
						case 0:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0E5F9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105));
							num2 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
							{
								num2 = 7;
							}
							break;
						case 1:
							_Height = value;
							num2 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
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
		}

		public double HSLoMoCua
		{
			get
			{
				int num = 2;
				double hSLoMoCua = default;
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
							return hSLoMoCua;
						case 2:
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
						hSLoMoCua = _HSLoMoCua;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
						{
							num2 = 7;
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
						case 2:
							_HSLoMoCua = value;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
							{
								num2 = 4;
							}
							continue;
						case 0:
							return;
						case 1:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x211828D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b));
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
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

		public Story(double _height, double _hsLoMoCua)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 4;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
			{
				num = 0;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 990)
					{
						num = num2;
						break;
					}
					goto case 1;
				case 2:
					return;
				case 1:
					HSLoMoCua = _hsLoMoCua;
					num = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
					{
						num = 4;
					}
					break;
				case 0:
					Height = _height;
					num = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
					{
						num = 5;
					}
					break;
				}
			}
		}

		static Story()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool DaUisETgeHD2rU212Gf6()
		{
			return WWmg9uTgaVVCvCAqWewI == null;
		}

		internal static Story t4Jb7iTgMCcOkTrvTHGb()
		{
			return WWmg9uTgaVVCvCAqWewI;
		}
	}

	public class LiveLoad : PropertyChangedBase, IEquatable<LiveLoad>
	{
		private int _ID;

		private string _TenKhuVuc;

		private string _PhanLoai;

		private double _TaiPhanBoTieuChuan;

		private double _HSDoTinCay;

		private double _PhanDaiHan;

		private double _TaiPhanBoTinhToan;

		private string _KyHieuKhuVuc;

		private static LiveLoad GyC8fYTgvg0DboTxLT5X;

		public int ID
		{
			get
			{
				int num = 2;
				int iD = default;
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
							iD = _ID;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb != 0)
							{
								num2 = 7;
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
						return iD;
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
							goto case 1;
						case 1:
							_ID = value;
							num2 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
							{
								num2 = 0;
							}
							break;
						case 2:
							return;
						case 0:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8744F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477));
							num2 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
							{
								num2 = 7;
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

		public string KyHieuKhuVuc
		{
			get
			{
				int num = 2;
				string kyHieuKhuVuc = default;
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
							return kyHieuKhuVuc;
						case 2:
							kyHieuKhuVuc = _KyHieuKhuVuc;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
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
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116D0332 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f));
							num2 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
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
						_KyHieuKhuVuc = value;
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public string TenKhuVuc
		{
			get
			{
				int num = 2;
				string tenKhuVuc = default;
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
							tenKhuVuc = _TenKhuVuc;
							num2 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
							{
								num2 = 1;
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
						return tenKhuVuc;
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
							goto IL_0025;
						case 1:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47207B1A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7));
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
							{
								num2 = 6;
							}
							continue;
						case 2:
							break;
						case 0:
							return;
						}
						goto IL_0079;
						IL_0025:
						if (num == 990)
						{
							break;
						}
						goto IL_0079;
						IL_0079:
						_TenKhuVuc = value;
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
						{
							num2 = 1;
						}
					}
				}
			}
		}

		public string PhanLoai
		{
			get
			{
				int num = 2;
				string phanLoai = default;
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
							return phanLoai;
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
						phanLoai = _PhanLoai;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
						{
							num2 = 5;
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
							goto IL_0025;
						case 1:
							_PhanLoai = value;
							num2 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 != 0)
							{
								num2 = 0;
							}
							continue;
						case 2:
							return;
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
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA0FDA7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379));
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
						{
							num2 = 2;
						}
					}
				}
			}
		}

		public double TaiPhanBoTieuChuan
		{
			get
			{
				int num = 2;
				double taiPhanBoTieuChuan = default;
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
							return taiPhanBoTieuChuan;
						case 2:
							taiPhanBoTieuChuan = _TaiPhanBoTieuChuan;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
							{
								num2 = 3;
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
				do
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						case 1:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1B0E17 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15));
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
							{
								num2 = 2;
							}
							continue;
						case 0:
							return;
						case 2:
							_TaiPhanBoTieuChuan = value;
							num2 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
							{
								num2 = 1;
							}
							continue;
						}
						break;
					}
				}
				while (num == 990);
			}
		}

		public double HSDoTinCay
		{
			get
			{
				int num = 1;
				double hSDoTinCay = default;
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
								break;
							}
							goto case 1;
						case 1:
							hSDoTinCay = _HSDoTinCay;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
							{
								num2 = 1;
							}
							continue;
						case 0:
						case 2:
							return hSDoTinCay;
						}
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
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0644E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763));
							num2 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
							{
								num2 = 0;
							}
							continue;
						case 2:
							return;
						case 1:
							_HSDoTinCay = value;
							num2 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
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

		public double PhanDaiHan
		{
			get
			{
				int num = 1;
				double phanDaiHan = default;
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
							return phanDaiHan;
						case 1:
							phanDaiHan = _PhanDaiHan;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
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
						case 1:
							_PhanDaiHan = value;
							num2 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
							{
								num2 = 0;
							}
							continue;
						case 0:
							break;
						case 2:
							return;
						}
						goto IL_005f;
						IL_0025:
						if (num == 990)
						{
							break;
						}
						goto IL_005f;
						IL_005f:
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31373522 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b));
						num2 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
						{
							num2 = 2;
						}
					}
				}
			}
		}

		public double TaiPhanBoTinhToan
		{
			get
			{
				int num = 1;
				double taiPhanBoTinhToan = default;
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
							return taiPhanBoTinhToan;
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
						taiPhanBoTinhToan = _TaiPhanBoTinhToan;
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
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
							_TaiPhanBoTinhToan = value;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
							{
								num2 = 5;
							}
							break;
						case 0:
							return;
						case 1:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-1051328533) ^ 0x18CEFB5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321));
							num2 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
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
		}

		public LiveLoad()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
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

		public object Copy()
		{
			int num = 1;
			object result = default;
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
						return result;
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
					result = Sw2qd4TH8Q8Qt6hV9Itl.DwUTAOlWLtI(this, Sw2qd4TH8Q8Qt6hV9Itl.Jj7THUCop2i);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
					{
						num2 = 0;
					}
				}
			}
		}

		public bool Equals1(LiveLoad other)
		{
			int num = 6;
			bool result = default;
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
							if (num2 != 18)
							{
								if (num2 == 999)
								{
									goto end_IL_0014;
								}
								goto case 6;
							}
							if (HSDoTinCay == other.HSDoTinCay)
							{
								num3 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
								{
									num3 = 11;
								}
								continue;
							}
							goto IL_0206;
						case 6:
							if (ID == other.ID)
							{
								num3 = 5;
								continue;
							}
							goto IL_0206;
						case 4:
							num4 = ((PhanDaiHan == other.PhanDaiHan) ? 1 : 0);
							goto IL_0207;
						case 0:
							result = false;
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
							{
								num3 = 8;
							}
							continue;
						case 11:
							if (TaiPhanBoTinhToan == other.TaiPhanBoTinhToan)
							{
								num3 = 4;
								continue;
							}
							goto IL_0206;
						case 5:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(TenKhuVuc, other.TenKhuVuc, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
							{
								num3 = 7;
								continue;
							}
							goto IL_0206;
						case 1:
						case 2:
						case 8:
							return result;
						case 9:
							if (TaiPhanBoTieuChuan == other.TaiPhanBoTieuChuan)
							{
								num = 11;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
								{
									num = 18;
								}
								break;
							}
							goto IL_0206;
						case 10:
							result = true;
							num3 = 2;
							continue;
						case 7:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(PhanLoai, other.PhanLoai, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
							{
								num = 9;
								break;
							}
							goto IL_0206;
						case 3:
							{
								if (flag)
								{
									num3 = 17;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
									{
										num3 = 10;
									}
									continue;
								}
								goto case 0;
							}
							IL_0207:
							flag = (byte)num4 != 0;
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
							{
								num3 = 3;
							}
							continue;
							IL_0206:
							num4 = 0;
							goto IL_0207;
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

		bool IEquatable<LiveLoad>.Equals(LiveLoad other)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Equals1
			return this.Equals1(other);
		}

		static LiveLoad()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool mkLTqeTggxMLkBBV5ILu()
		{
			return GyC8fYTgvg0DboTxLT5X == null;
		}

		internal static LiveLoad QYhHFnTgdPQS1cwnZTOK()
		{
			return GyC8fYTgvg0DboTxLT5X;
		}
	}

	public class TaiQuyDoi : PropertyChangedBase
	{
		private string _TenTaiTrong;

		private mol_SYS_Var.DangQuyDoi _DangQuyDoi;

		private double _GiaTriQuyDoi;

		private double _TaiTieuChuanTrenDienTich;

		private double _TaiTinhToan;

		private double _TaiTieuChuan;

		private mol_SYS_Var.NhomTaiTrong _NhomTaiTrong;

		private double _TaiTinhToanTrenDienTich;

		private string _DangQuyDoiName;

		private object _LoadCase;

		private static TaiQuyDoi SWMhG3Tg8xB2QYZBB29s;

		public mol_SYS_Var.NhomTaiTrong NhomTaiTrong
		{
			get
			{
				int num = 2;
				mol_SYS_Var.NhomTaiTrong nhomTaiTrong = default;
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
							nhomTaiTrong = _NhomTaiTrong;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
							{
								num2 = 4;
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
						return nhomTaiTrong;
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
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21182A3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b));
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
							{
								num2 = 2;
							}
							continue;
						case 1:
							break;
						case 2:
							return;
						}
						goto IL_0079;
						IL_0025:
						if (num == 990)
						{
							break;
						}
						goto IL_0079;
						IL_0079:
						_NhomTaiTrong = value;
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public string TenTaiTrong
		{
			get
			{
				int num = 1;
				string tenTaiTrong = default;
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
							return tenTaiTrong;
						case 1:
							tenTaiTrong = _TenTaiTrong;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
							{
								num2 = 6;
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
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21182BF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b));
							num2 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
							{
								num2 = 3;
							}
							continue;
						case 2:
							return;
						case 1:
							_TenTaiTrong = value;
							num2 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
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

		public mol_SYS_Var.DangQuyDoi DangQuyDoi
		{
			get
			{
				int num = 1;
				mol_SYS_Var.DangQuyDoi dangQuyDoi = default;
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
							return dangQuyDoi;
						case 1:
							dangQuyDoi = _DangQuyDoi;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
							{
								num2 = 2;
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
				mol_SYS_Var.DangQuyDoi dangQuyDoi = default;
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
								if (num2 == 17)
								{
									dangQuyDoi = DangQuyDoi;
									num3 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
									{
										num3 = 14;
									}
									continue;
								}
								goto end_IL_0014;
							case 0:
								switch (dangQuyDoi)
								{
								case mol_SYS_Var.DangQuyDoi.DienTich:
									goto IL_0109;
								case mol_SYS_Var.DangQuyDoi.BeRong:
									goto IL_018b;
								case mol_SYS_Var.DangQuyDoi.ChieuCao:
									goto IL_01b8;
								}
								num3 = 3;
								continue;
							case 8:
								return;
							case 1:
								break;
							case 10:
								goto IL_0109;
							case 3:
							case 4:
							case 5:
							case 6:
							case 9:
								OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953B8B7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f));
								num3 = 8;
								continue;
							case 7:
								goto IL_018b;
							case 2:
								goto IL_01b8;
								IL_01b8:
								DangQuyDoiName = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B7914 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647);
								num3 = 17;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
								{
									num3 = 6;
								}
								continue;
								IL_018b:
								DangQuyDoiName = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAB965 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449);
								num3 = 5;
								continue;
								IL_0109:
								DangQuyDoiName = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137E696 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b);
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
					while (num2 == 998);
					_DangQuyDoi = value;
					num = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
					{
						num = 17;
					}
				}
			}
		}

		public string DangQuyDoiName
		{
			get
			{
				int num = 1;
				string dangQuyDoiName = default;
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
							return dangQuyDoiName;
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
						dangQuyDoiName = _DangQuyDoiName;
						num2 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
						{
							num2 = 0;
						}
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
						case 1:
							_DangQuyDoiName = value;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
							{
								num2 = 0;
							}
							continue;
						case 2:
							return;
						case 0:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F263CD4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321));
							num2 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
							{
								num2 = 4;
							}
							continue;
						}
						break;
					}
				}
				while (num == 990);
			}
		}

		public double GiaTriQuyDoi
		{
			get
			{
				int num = 1;
				double giaTriQuyDoi = default;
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
							return giaTriQuyDoi;
						case 1:
							giaTriQuyDoi = _GiaTriQuyDoi;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
							{
								num2 = 2;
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
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB80D0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6));
							num2 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
							{
								num2 = 2;
							}
							break;
						case 2:
							return;
						case 1:
							_GiaTriQuyDoi = value;
							num2 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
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
		}

		public double TaiTieuChuanTrenDienTich
		{
			get
			{
				int num = 1;
				double taiTieuChuanTrenDienTich = default;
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
							return taiTieuChuanTrenDienTich;
						case 1:
							taiTieuChuanTrenDienTich = _TaiTieuChuanTrenDienTich;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
							{
								num2 = 6;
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
						case 2:
							_TaiTieuChuanTrenDienTich = value;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
							{
								num2 = 1;
							}
							break;
						case 0:
							return;
						case 1:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E2607 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c));
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
							{
								num2 = 6;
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

		public double TaiTinhToanTrenDienTich
		{
			get
			{
				int num = 1;
				double taiTinhToanTrenDienTich = default;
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
							return taiTinhToanTrenDienTich;
						case 1:
							taiTinhToanTrenDienTich = _TaiTinhToanTrenDienTich;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
							{
								num2 = 6;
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
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536ED35B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b));
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
							{
								num2 = 2;
							}
							continue;
						case 2:
							return;
						case 1:
							_TaiTinhToanTrenDienTich = value;
							num2 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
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

		public double TaiTieuChuan
		{
			get
			{
				int num = 2;
				double taiTieuChuan = default;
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
							taiTieuChuan = _TaiTieuChuan;
							num2 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
							{
								num2 = 1;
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
						return taiTieuChuan;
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
						case 0:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x144815C8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118));
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
							{
								num2 = 2;
							}
							continue;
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
						_TaiTieuChuan = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public double TaiTinhToan
		{
			get
			{
				int num = 2;
				double taiTinhToan = default;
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
							taiTinhToan = _TaiTinhToan;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
							{
								num2 = 7;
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
						return taiTinhToan;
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
							_TaiTinhToan = value;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
							{
								num2 = 7;
							}
							break;
						case 0:
							return;
						case 1:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA02D95 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379));
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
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
		}

		public object LoadCase
		{
			get
			{
				int num = 1;
				object loadCase = default;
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
								break;
							}
							goto case 1;
						case 1:
							loadCase = _LoadCase;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
							{
								num2 = 6;
							}
							continue;
						case 0:
						case 2:
							return loadCase;
						}
						break;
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
						case 0:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-274749178) ^ 0x7D890C30 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060));
							num2 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
							{
								num2 = 4;
							}
							continue;
						case 1:
							break;
						}
						goto IL_007b;
						IL_0025:
						if (num == 990)
						{
							break;
						}
						goto IL_007b;
						IL_007b:
						_LoadCase = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
						{
							num2 = 5;
						}
					}
				}
			}
		}

		public TaiQuyDoi(mol_SYS_Var.NhomTaiTrong _nhomTaiTrong, string _tenTaiTrong, mol_SYS_Var.DangQuyDoi _dangQuyDoi, double _giaTriQuyDoi, double _taiTieuChuanTrenDienTich, double _taiTinhToanTrenDienTich, object _load)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 7;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
			{
				num = 12;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 != 16)
					{
						if (num2 == 996)
						{
							goto IL_004f;
						}
						goto case 3;
					}
					GiaTriQuyDoi = _giaTriQuyDoi;
					num = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
					{
						num = 6;
					}
					break;
				case 0:
					return;
				case 5:
					TaiTinhToan = TaiTinhToanTrenDienTich * GiaTriQuyDoi;
					num = 3;
					break;
				case 1:
					DangQuyDoi = _dangQuyDoi;
					num2 = 16;
					goto IL_004f;
				case 3:
					LoadCase = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(_load, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
					num = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
					{
						num = 9;
					}
					break;
				case 6:
					TaiTieuChuanTrenDienTich = _taiTieuChuanTrenDienTich;
					num = 4;
					break;
				case 8:
					TenTaiTrong = _tenTaiTrong;
					num = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
					{
						num = 3;
					}
					break;
				case 2:
					TaiTieuChuan = TaiTieuChuanTrenDienTich * GiaTriQuyDoi;
					num = 5;
					break;
				case 7:
					NhomTaiTrong = _nhomTaiTrong;
					num = 8;
					break;
				case 4:
					{
						TaiTinhToanTrenDienTich = _taiTinhToanTrenDienTich;
						num = 2;
						break;
					}
					IL_004f:
					num = num2;
					break;
				}
			}
		}

		public void ReCalculate()
		{
			int num = 8;
			bool flag2 = default;
			LiveLoad liveLoad = default;
			JObject jObject = default;
			bool flag3 = default;
			Slab slab = default;
			bool flag4 = default;
			IEnumerator<VatLieuCauTaoSan> enumerator = default;
			int num5 = default;
			VatLieuCauTaoSan current = default;
			bool flag = default;
			int num8 = default;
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
							if (num2 != 30)
							{
								if (num2 == 1011)
								{
									goto end_IL_0014;
								}
								goto case 8;
							}
							flag2 = liveLoad == null;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
							{
								num3 = 17;
							}
							continue;
						case 5:
							liveLoad = (LiveLoad)U9KrwwTof9FIhPfAtXpA.DwUTAOlWLtI(jObject, kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(LiveLoad).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), U9KrwwTof9FIhPfAtXpA.lrXTosNT10L);
							num3 = 10;
							continue;
						case 3:
							flag3 = slab == null;
							num3 = 4;
							continue;
						case 0:
							return;
						case 11:
							return;
						case 4:
							if (!flag3)
							{
								num3 = 21;
								continue;
							}
							goto case 23;
						case 7:
							if (flag4)
							{
								num3 = 20;
								continue;
							}
							goto case 19;
						case 20:
							slab = LoadCase as Slab;
							num3 = 3;
							continue;
						case 1:
							if (!flag2)
							{
								num3 = 18;
								continue;
							}
							goto case 9;
						case 9:
							jObject = (JObject)LoadCase;
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
							{
								num3 = 20;
							}
							continue;
						case 15:
							TaiTinhToan = TaiTinhToanTrenDienTich * GiaTriQuyDoi;
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
							{
								num3 = 11;
							}
							continue;
						case 22:
							TaiTinhToanTrenDienTich = 0.0;
							num = 17;
							break;
						case 14:
							TaiTieuChuan = TaiTieuChuanTrenDienTich * GiaTriQuyDoi;
							num3 = 15;
							continue;
						case 12:
						case 21:
							TaiTieuChuanTrenDienTich = 0.0;
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
							{
								num3 = 22;
							}
							continue;
						case 8:
							flag4 = NhomTaiTrong == mol_SYS_Var.NhomTaiTrong.ThuongXuyen;
							num3 = 30;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
							{
								num3 = 7;
							}
							continue;
						case 16:
							TaiTieuChuan = TaiTieuChuanTrenDienTich * GiaTriQuyDoi;
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
							{
								num3 = 7;
							}
							continue;
						case 6:
							TaiTinhToan = TaiTinhToanTrenDienTich * GiaTriQuyDoi;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
							{
								num3 = 20;
							}
							continue;
						case 13:
							TaiTinhToanTrenDienTich = liveLoad.TaiPhanBoTinhToan;
							num3 = 25;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
							{
								num3 = 14;
							}
							continue;
						case 2:
							try
							{
								enumerator = slab.ListVatLieuCauTao.GetEnumerator();
								int num4 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
								{
									num4 = 0;
								}
								while (true)
								{
									int num6;
									switch (num4)
									{
									default:
										if (num5 != 13)
										{
											if (num5 == 993)
											{
												goto IL_0363;
											}
											goto case 1;
										}
										TaiTieuChuanTrenDienTich += current.TaiTieuChuan;
										num4 = 5;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
										{
											num4 = 7;
										}
										continue;
									case 0:
										if (!flag)
										{
											num4 = 3;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
											{
												num4 = 4;
											}
											continue;
										}
										goto case 1;
									case 5:
										TaiTinhToanTrenDienTich += current.TaiTinhToan;
										num6 = 2;
										goto IL_035f;
									case 2:
									case 3:
										flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
										num4 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
										{
											num4 = 5;
										}
										continue;
									case 1:
										current = enumerator.Current;
										num6 = 6;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
										{
											num6 = 13;
										}
										goto IL_035f;
									case 4:
										break;
										IL_035f:
										num5 = num6;
										goto IL_0363;
										IL_0363:
										num4 = num5;
										continue;
									}
									break;
								}
							}
							finally
							{
								int num7;
								if (enumerator == null)
								{
									num7 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
									{
										num7 = 1;
									}
									goto IL_04d5;
								}
								goto IL_051d;
								IL_04d5:
								while (true)
								{
									switch (num7)
									{
									default:
										if (num8 == 990)
										{
											goto IL_04d1;
										}
										goto end_IL_04d5;
									case 1:
										goto end_IL_04d5;
									case 0:
										break;
									case 2:
										goto end_IL_04d5;
									}
									goto IL_051d;
									IL_04d1:
									num7 = num8;
									continue;
									end_IL_04d5:
									break;
								}
								goto end_IL_049d;
								IL_051d:
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num7 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
								{
									num7 = 2;
								}
								goto IL_04d5;
								end_IL_049d:;
							}
							goto case 16;
						case 17:
							num3 = 2;
							continue;
						case 19:
							liveLoad = LoadCase as LiveLoad;
							num = 30;
							break;
						case 10:
						case 18:
							TaiTieuChuanTrenDienTich = liveLoad.TaiPhanBoTieuChuan;
							num3 = 13;
							continue;
						case 23:
							slab = (Slab)U9KrwwTof9FIhPfAtXpA.DwUTAOlWLtI(LoadCase as JObject, kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(Slab).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), U9KrwwTof9FIhPfAtXpA.lrXTosNT10L);
							num = 12;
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

		static TaiQuyDoi()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool Tjsx47TgURTGIMqqkgHE()
		{
			return SWMhG3Tg8xB2QYZBB29s == null;
		}

		internal static TaiQuyDoi NFvKrvTgLF1V2ASEyKeN()
		{
			return SWMhG3Tg8xB2QYZBB29s;
		}
	}

	public class LoadCase : PropertyChangedBase
	{
		private string _Name;

		private mol_SYS_Var.LoaiTaiTrong _Type;

		private double _HSDoTinCay;

		private string _TypeLabel;

		internal static LoadCase rLlxtcTgXYy5lWocUY8K;

		public string Name
		{
			get
			{
				int num = 2;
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
						case 1:
							return name;
						case 2:
							name = _Name;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
							{
								num2 = 6;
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
							_Name = value;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
							{
								num2 = 3;
							}
							continue;
						case 0:
							break;
						case 2:
							return;
						}
						goto IL_005f;
						IL_0025:
						if (num == 990)
						{
							break;
						}
						goto IL_005f;
						IL_005f:
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-274749178) ^ 0x4489F1B9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911));
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
						{
							num2 = 2;
						}
					}
				}
			}
		}

		public mol_SYS_Var.LoaiTaiTrong Type
		{
			get
			{
				int num = 1;
				mol_SYS_Var.LoaiTaiTrong type = default;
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
							return type;
						case 1:
							type = _Type;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
							{
								num2 = 4;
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
				mol_SYS_Var.LoaiTaiTrong type = default;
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
									goto IL_0173;
								}
								return;
							case 5:
								TypeLabel = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE97ED4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da);
								num3 = 11;
								continue;
							case 3:
								goto IL_00a0;
							case 12:
								return;
							case 11:
								return;
							case 9:
								switch (type)
								{
								case mol_SYS_Var.LoaiTaiTrong.TamThoiNganHan:
									break;
								case mol_SYS_Var.LoaiTaiTrong.DacBiet:
									goto IL_00a0;
								default:
									goto IL_0103;
								case mol_SYS_Var.LoaiTaiTrong.ThuongXuyen:
									goto IL_0173;
								case mol_SYS_Var.LoaiTaiTrong.TamThoiDaiHan:
									goto end_IL_0014_2;
								}
								goto case 5;
							case 8:
								return;
							case 0:
								OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B95314 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c));
								num3 = 2;
								continue;
							case 6:
								goto IL_0173;
							case 4:
								break;
							case 1:
								_Type = value;
								num3 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
								{
									num3 = 0;
								}
								continue;
							case 10:
								return;
							case 2:
								type = Type;
								num3 = 9;
								continue;
							case 7:
								return;
								IL_0173:
								TypeLabel = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BA3CBF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b);
								num3 = 8;
								continue;
								IL_0103:
								num3 = 10;
								continue;
								IL_00a0:
								TypeLabel = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BA3D55 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b);
								num3 = 12;
								continue;
								end_IL_0014_2:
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
					TypeLabel = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA0F2C5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379);
					num = 19;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
					{
						num = 5;
					}
				}
			}
		}

		public string TypeLabel
		{
			get
			{
				int num = 1;
				string typeLabel = default;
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
							return typeLabel;
						case 1:
							typeLabel = _TypeLabel;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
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
						case 1:
							_TypeLabel = value;
							num2 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
							{
								num2 = 0;
							}
							continue;
						case 2:
							return;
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
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0E76B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105));
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
						{
							num2 = 5;
						}
					}
				}
			}
		}

		public double HSDoTinCay
		{
			get
			{
				int num = 2;
				double hSDoTinCay = default;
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
								break;
							}
							goto case 2;
						case 2:
							hSDoTinCay = _HSDoTinCay;
							num2 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
							{
								num2 = 1;
							}
							continue;
						case 0:
						case 1:
							return hSDoTinCay;
						}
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
							goto case 1;
						case 1:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1B0E7F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15));
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
							{
								num2 = 7;
							}
							break;
						case 2:
							_HSDoTinCay = value;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
							{
								num2 = 1;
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

		public LoadCase(string _name, mol_SYS_Var.LoaiTaiTrong _type, double _hsDoTincay)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 != 10)
					{
						if (num2 == 990)
						{
							goto IL_003a;
						}
						goto case 2;
					}
					Type = _type;
					num = 10;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
					{
						num = 0;
					}
					break;
				case 2:
					Name = _name;
					num2 = 10;
					goto IL_003a;
				case 1:
					return;
				case 0:
					{
						HSDoTinCay = _hsDoTincay;
						num = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
						{
							num = 7;
						}
						break;
					}
					IL_003a:
					num = num2;
					break;
				}
			}
		}

		static LoadCase()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool Ce47mQTg6BLg6chf4eWn()
		{
			return rLlxtcTgXYy5lWocUY8K == null;
		}

		internal static LoadCase vqiK6RTgOUV0HbPZT1Iy()
		{
			return rLlxtcTgXYy5lWocUY8K;
		}
	}

	public class GroupLoadCase : PropertyChangedBase
	{
		private string _Name;

		private ObservableRangeCollection<LoadCase> _ListLoadCase;

		private string _StringLoadCase;

		private mol_SYS_Var.LoaiTaiTrong _NhomTaiTrong;

		private string _NhomTaiTrongLabel;

		internal static GroupLoadCase jKNtndTgQjteiI2c6TSY;

		public string Name
		{
			get
			{
				int num = 2;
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
						case 1:
							return name;
						case 2:
							name = _Name;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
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
						case 2:
							return;
						case 1:
							_Name = value;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
							{
								num2 = 4;
							}
							continue;
						case 0:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D8217 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc));
							num2 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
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
		}

		public mol_SYS_Var.LoaiTaiTrong NhomTaiTrong
		{
			get
			{
				int num = 1;
				mol_SYS_Var.LoaiTaiTrong nhomTaiTrong = default;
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
								break;
							}
							goto case 1;
						case 1:
							nhomTaiTrong = _NhomTaiTrong;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
							{
								num2 = 2;
							}
							continue;
						case 0:
						case 2:
							return nhomTaiTrong;
						}
						break;
					}
				}
			}
			set
			{
				int num = 2;
				mol_SYS_Var.LoaiTaiTrong nhomTaiTrong = default;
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
									goto end_IL_0014;
								}
								switch (nhomTaiTrong)
								{
								case mol_SYS_Var.LoaiTaiTrong.ThuongXuyen:
									break;
								case mol_SYS_Var.LoaiTaiTrong.TamThoiNganHan:
									goto IL_00ea;
								default:
									goto IL_012d;
								case mol_SYS_Var.LoaiTaiTrong.DacBiet:
									goto IL_016f;
								case mol_SYS_Var.LoaiTaiTrong.TamThoiDaiHan:
									goto IL_01ab;
								}
								goto case 6;
							case 3:
								return;
							case 10:
								return;
							case 6:
								NhomTaiTrongLabel = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755BA5F0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647);
								num3 = 10;
								continue;
							case 11:
								goto IL_00ea;
							case 12:
								break;
							case 7:
								return;
							case 4:
								goto IL_016f;
							case 0:
								return;
							case 8:
								goto IL_01ab;
							case 5:
								return;
							case 9:
								return;
							case 2:
								_NhomTaiTrong = value;
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
								{
									num3 = 2;
								}
								continue;
							case 1:
								{
									OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A50228 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c));
									num3 = 12;
									continue;
								}
								IL_012d:
								num3 = 7;
								continue;
								IL_00ea:
								NhomTaiTrongLabel = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDBD856 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27);
								num3 = 3;
								continue;
								IL_01ab:
								NhomTaiTrongLabel = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2115DB3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b);
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
								{
									num3 = 6;
								}
								continue;
								IL_016f:
								NhomTaiTrongLabel = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F4177 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106);
								num3 = 9;
								continue;
							}
							goto end_IL_0010;
							continue;
							end_IL_0014:
							break;
						}
						if (num2 != 1000)
						{
							return;
						}
						continue;
						end_IL_0010:
						break;
					}
					nhomTaiTrong = NhomTaiTrong;
					num = 19;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
					{
						num = 3;
					}
				}
			}
		}

		public string NhomTaiTrongLabel
		{
			get
			{
				int num = 1;
				string nhomTaiTrongLabel = default;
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
							nhomTaiTrongLabel = _NhomTaiTrongLabel;
							num2 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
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
						return nhomTaiTrongLabel;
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
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A696165 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31));
							num2 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
							{
								num2 = 7;
							}
							break;
						case 1:
							_NhomTaiTrongLabel = value;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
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

		public ObservableRangeCollection<LoadCase> ListLoadCase
		{
			get
			{
				int num = 2;
				ObservableRangeCollection<LoadCase> listLoadCase = default;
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
						goto IL_003b;
						IL_0025:
						if (num == 990)
						{
							break;
						}
						goto IL_003b;
						IL_003b:
						listLoadCase = _ListLoadCase;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
						{
							num2 = 6;
						}
					}
				}
			}
			set
			{
				int num = 4;
				checked
				{
					bool flag = default;
					int num4 = default;
					int num5 = default;
					string[] array = default;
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
								case 3:
									OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1540AFC3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566));
									num3 = 8;
									continue;
								case 12:
									goto end_IL_0014;
								case 8:
									StringLoadCase = "";
									num3 = 11;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
									{
										num3 = 13;
									}
									continue;
								case 13:
									return;
								case 11:
									flag = ListLoadCase.Count > 0;
									num3 = 2;
									continue;
								case 7:
								case 10:
									if (num4 <= num5)
									{
										num3 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
										{
											num3 = 20;
										}
										continue;
									}
									goto case 1;
								case 4:
									goto IL_016e;
								case 2:
									if (!flag)
									{
										return;
									}
									num3 = 5;
									continue;
								case 6:
									num4++;
									num3 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
									{
										num3 = 10;
									}
									continue;
								case 5:
									array = new string[ListLoadCase.Count - 1 + 1];
									num3 = 12;
									continue;
								case 0:
								case 9:
									array[num4] = ListLoadCase[num4].Name;
									num3 = 6;
									continue;
								case 1:
									StringLoadCase = EtylR6THLj11viDxGJTP.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E550F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), array, EtylR6THLj11viDxGJTP.Y1DTHXHGa7r);
									num3 = 13;
									continue;
								}
								switch (num2)
								{
								case 1001:
									break;
								default:
									return;
								case 20:
									num4 = 0;
									num3 = 7;
									continue;
								}
								goto IL_0010;
								continue;
								end_IL_0014:
								break;
							}
							num5 = ListLoadCase.Count - 1;
							num = 20;
							break;
							IL_016e:
							_ListLoadCase = value;
							num = 3;
							break;
						}
					}
				}
			}
		}

		public string StringLoadCase
		{
			get
			{
				int num = 1;
				string stringLoadCase = default;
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
							return stringLoadCase;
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
						stringLoadCase = _StringLoadCase;
						num2 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
						{
							num2 = 0;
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
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B7854 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647));
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
							{
								num2 = 5;
							}
							continue;
						case 0:
							return;
						case 2:
							_StringLoadCase = value;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
							{
								num2 = 1;
							}
							continue;
						}
						break;
					}
				}
				while (num == 990);
			}
		}

		public GroupLoadCase(string _name, mol_SYS_Var.LoaiTaiTrong _nhomTaiTrong, ObservableRangeCollection<LoadCase> _listLoadCase)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 2;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					switch (num3)
					{
					case 990:
						break;
					default:
						return;
					case 10:
						NhomTaiTrong = _nhomTaiTrong;
						num = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
						{
							num = 5;
						}
						goto end_IL_003e;
					}
					goto IL_003a;
				case 0:
					ListLoadCase = _listLoadCase;
					num = 1;
					break;
				case 1:
					return;
				case 2:
					{
						Name = _name;
						int num2 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
						{
							num2 = 5;
						}
						num3 = num2;
						goto IL_003a;
					}
					IL_003a:
					num = num3;
					break;
					end_IL_003e:
					break;
				}
			}
		}

		static GroupLoadCase()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool rKHjjyTgGsM3NOxhpeyd()
		{
			return jKNtndTgQjteiI2c6TSY == null;
		}

		internal static GroupLoadCase mheWbuTgJkcTnutW8TqA()
		{
			return jKNtndTgQjteiI2c6TSY;
		}
	}

	public class ComboItem : PropertyChangedBase
	{
		private double _HSToHop;

		private LoadCase _ItemLoadCase;

		private static ComboItem Mt2x1wTgF0eqymfZya5s;

		public LoadCase ItemLoadCase
		{
			get
			{
				int num = 2;
				LoadCase itemLoadCase = default;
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
							return itemLoadCase;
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
						itemLoadCase = _ItemLoadCase;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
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
							goto IL_0025;
						case 2:
							return;
						case 1:
							_ItemLoadCase = value;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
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
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB60522 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f));
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num2 = 3;
						}
					}
				}
			}
		}

		public double HSToHop
		{
			get
			{
				int num = 2;
				double hSToHop = default;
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
							hSToHop = _HSToHop;
							num2 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
							{
								num2 = 1;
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
						return hSToHop;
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
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21180EF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b));
							num2 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
							{
								num2 = 2;
							}
							continue;
						case 2:
							return;
						case 1:
							_HSToHop = value;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
							{
								num2 = 4;
							}
							continue;
						}
						break;
					}
				}
				while (num == 990);
			}
		}

		public ComboItem(LoadCase _itemGroup, double _hsToHop)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
			{
				num = 6;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 990)
					{
						num = num2;
						break;
					}
					goto case 1;
				case 1:
					ItemLoadCase = _itemGroup;
					num = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
					{
						num = 0;
					}
					break;
				case 2:
					return;
				case 0:
					HSToHop = _hsToHop;
					num = 2;
					break;
				}
			}
		}

		static ComboItem()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool X1hULKTgli4aCWgZfjPh()
		{
			return Mt2x1wTgF0eqymfZya5s == null;
		}

		internal static ComboItem fcwwAcTgW4hY2Ca2Z5by()
		{
			return Mt2x1wTgF0eqymfZya5s;
		}
	}

	public class Combination : PropertyChangedBase
	{
		private ObservableRangeCollection<ComboItem> _ListComboItem;

		private string _ComboString;

		private string _Name;

		private static Combination s8MITATgPvUkvdL5pb1G;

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
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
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
							goto IL_0025;
						case 0:
							return;
						case 2:
							_Name = value;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
							{
								num2 = 0;
							}
							continue;
						case 1:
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
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171EFAF1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c));
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public ObservableRangeCollection<ComboItem> ListComboItem
		{
			get
			{
				int num = 1;
				ObservableRangeCollection<ComboItem> listComboItem = default;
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
							return listComboItem;
						case 1:
							listComboItem = _ListComboItem;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
							{
								num2 = 4;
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
				do
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						case 0:
							return;
						case 2:
							_ListComboItem = value;
							num2 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
							{
								num2 = 1;
							}
							continue;
						case 1:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B78E6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647));
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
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

		public string ComboString
		{
			get
			{
				int num = 1;
				string comboString = default;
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
							return comboString;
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
						comboString = _ComboString;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
						{
							num2 = 2;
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
							goto case 1;
						case 1:
							_ComboString = value;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
							{
								num2 = 0;
							}
							break;
						case 2:
							return;
						case 0:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BEB1E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290));
							num2 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
							{
								num2 = 3;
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

		public Combination(ObservableRangeCollection<ComboItem> _listComboItem)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 6;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
			{
				num = 0;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 990)
					{
						num = num2;
						break;
					}
					return;
				case 2:
					return;
				case 1:
					RenewComboString();
					num = 2;
					break;
				case 0:
					ListComboItem = _listComboItem;
					num = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
					{
						num = 5;
					}
					break;
				}
			}
		}

		public void RenewComboString()
		{
			int num = 8;
			checked
			{
				string[] array = default;
				int num4 = default;
				int num5 = default;
				ComboItem comboItem = default;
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
							case 8:
								array = new string[ListComboItem.Count - 1 + 1];
								num3 = 7;
								continue;
							case 0:
								return;
							case 4:
								num4++;
								num3 = 3;
								continue;
							case 1:
								num4 = 0;
								num3 = 2;
								continue;
							case 7:
								num5 = ListComboItem.Count - 1;
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
								{
									num3 = 1;
								}
								continue;
							case 2:
							case 3:
								if (num4 > num5)
								{
									num3 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
									{
										num3 = 0;
									}
									continue;
								}
								goto end_IL_0010;
							case 5:
								ComboString = EtylR6THLj11viDxGJTP.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8A6C5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), array, EtylR6THLj11viDxGJTP.Y1DTHXHGa7r);
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
								{
									num3 = 7;
								}
								continue;
							case 6:
								goto end_IL_0010;
							}
							switch (num2)
							{
							case 996:
								break;
							default:
								return;
							case 15:
								array[num4] = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(mVyJZ6ToQubwlMjMCENR.DwUTAOlWLtI(comboItem.HSToHop, mVyJZ6ToQubwlMjMCENR.zp5ToGXXe34), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x73010480 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), comboItem.ItemLoadCase.Name, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
								num3 = 4;
								continue;
							}
							break;
						}
						continue;
						end_IL_0010:
						break;
					}
					comboItem = ListComboItem[num4];
					num = 15;
				}
			}
		}

		static Combination()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool Q5lrVSTgSCX4wBUltvut()
		{
			return s8MITATgPvUkvdL5pb1G == null;
		}

		internal static Combination Js7IAmTgzVYNtGFFjM9l()
		{
			return s8MITATgPvUkvdL5pb1G;
		}
	}

	[Serializable]
	public class SaveData
	{
		public int SoftwareVersion;

		public int TinhId;

		public int HuyenId;

		public string KhuVuc;

		public int IdHSTamQTDongDat;

		public bool IsTinhHSTamQTDongDatTheoTang;

		public int IdSoTang;

		public bool IsKhongTinhDongDat;

		public int IdLoaiDat;

		public PropertyChangedBase.ObservableRangeCollection<Slab> ListSlab;

		public PropertyChangedBase.ObservableRangeCollection<Wall> ListWall;

		public PropertyChangedBase.ObservableRangeCollection<Story> ListStory;

		public PropertyChangedBase.ObservableRangeCollection<LiveLoad> ListLiveLoad;

		public PropertyChangedBase.ObservableRangeCollection<TaiQuyDoi> ListTaiQuyDoi;

		public bool Is4Den8Tang;

		public bool Is9Den24;

		public bool IsTren24;

		public bool IsLoaiA;

		public bool IsLoaiB;

		public bool IsLoaiC;

		public bool IsLoaiD;

		internal static SaveData jMq1YLTdAu8AdGNOt6Cb;

		public SaveData()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 4;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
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

		static SaveData()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool Fh4kXQTdTRRTBGjjkq63()
		{
			return jMq1YLTdAu8AdGNOt6Cb == null;
		}

		internal static SaveData BwJUhZTdwZBgmXh9mAdM()
		{
			return jMq1YLTdAu8AdGNOt6Cb;
		}
	}

	static mol_SYS_Type()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}
}
