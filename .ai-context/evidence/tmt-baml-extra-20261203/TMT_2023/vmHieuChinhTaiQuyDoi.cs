using CYJNnyMJ6nK08TNYbtw;
using TMT_2023.KCSLibrary;
using b3vSW1gwF4lElEDwdse;

namespace TMT_2023;

public class vmHieuChinhTaiQuyDoi : PropertyChangedBase
{
	public static vmHieuChinhTaiQuyDoi DcHieuChinhTaiQuyDoi;

	private ObservableRangeCollection<mol_SYS_Type.LiveLoad> _ListLiveLoad;

	private ObservableRangeCollection<mol_SYS_Type.Slab> _ListSlab;

	private bool _IsTinhTai;

	private bool _IsHoatTai;

	private bool _IsBeRong;

	private bool _IsChieuCao;

	private bool _IsDienTich;

	private double _GiaTriQuyDoi;

	private int _IndSelectedTaiTrong;

	private string _SelectedTaiTrong;

	private ObservableRangeCollection<string> _ListLoadName;

	private string _SelectedItemLoadName;

	internal static vmHieuChinhTaiQuyDoi zmjZJ0TeEiaOWTrkeMlt;

	public ObservableRangeCollection<mol_SYS_Type.LiveLoad> ListLiveLoad
	{
		get
		{
			int num = 1;
			ObservableRangeCollection<mol_SYS_Type.LiveLoad> listLiveLoad = default;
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
						listLiveLoad = _ListLiveLoad;
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f != 0)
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
					return listLiveLoad;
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
						_ListLiveLoad = value;
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
						{
							num2 = 1;
						}
						break;
					case 0:
						return;
					case 1:
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E03BA1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105));
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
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
	}

	public ObservableRangeCollection<mol_SYS_Type.Slab> ListSlab
	{
		get
		{
			int num = 2;
			ObservableRangeCollection<mol_SYS_Type.Slab> listSlab = default;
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
						return listSlab;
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
					listSlab = _ListSlab;
					num2 = 7;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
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
					case 0:
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D06D82 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763));
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
						{
							num2 = 2;
						}
						continue;
					case 1:
						break;
					}
					goto IL_0080;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0080;
					IL_0080:
					_ListSlab = value;
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	public bool IsTinhTai
	{
		get
		{
			int num = 1;
			bool isTinhTai = default;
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
						isTinhTai = _IsTinhTai;
						num2 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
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
					return isTinhTai;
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
						_IsTinhTai = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
						{
							num2 = 3;
						}
						break;
					case 0:
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31323701 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c));
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
						{
							num2 = 2;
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

	public bool IsHoatTai
	{
		get
		{
			int num = 2;
			bool isHoatTai = default;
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
						isHoatTai = _IsHoatTai;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num2 = 4;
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
					return isHoatTai;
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
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E6FE20 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9));
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
						{
							num2 = 2;
						}
						continue;
					case 2:
						return;
					case 1:
						_IsHoatTai = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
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

	public bool IsBeRong
	{
		get
		{
			int num = 2;
			bool isBeRong = default;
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
						isBeRong = _IsBeRong;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
						{
							num2 = 6;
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
					return isBeRong;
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
						_IsBeRong = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
						{
							num2 = 1;
						}
						continue;
					case 1:
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31323755 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c));
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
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

	public bool IsChieuCao
	{
		get
		{
			int num = 1;
			bool isChieuCao = default;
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
						return isChieuCao;
					case 1:
						isChieuCao = _IsChieuCao;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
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
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E03C11 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105));
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
						{
							num2 = 4;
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
					_IsChieuCao = value;
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	public bool IsDienTich
	{
		get
		{
			int num = 1;
			bool isDienTich = default;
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
						isDienTich = _IsDienTich;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
						{
							num2 = 3;
						}
						continue;
					case 0:
					case 2:
						return isDienTich;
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
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x29971A47 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc));
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
						{
							num2 = 6;
						}
						continue;
					case 2:
						return;
					case 1:
						_IsDienTich = value;
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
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

	public double GiaTriQuyDoi
	{
		get
		{
			int num = 2;
			double giaTriQuyDoi = default;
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
						giaTriQuyDoi = _GiaTriQuyDoi;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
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
					return giaTriQuyDoi;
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
						_GiaTriQuyDoi = value;
						num2 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
						{
							num2 = 1;
						}
						continue;
					case 1:
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE2C4D0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de));
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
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

	public int IndSelectedTaiTrong
	{
		get
		{
			int num = 1;
			int indSelectedTaiTrong = default;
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
						indSelectedTaiTrong = _IndSelectedTaiTrong;
						num2 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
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
					return indSelectedTaiTrong;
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
					case 0:
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BA3AC9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b));
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
						{
							num2 = 4;
						}
						continue;
					case 1:
						_IndSelectedTaiTrong = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
						{
							num2 = 2;
						}
						continue;
					}
					break;
				}
			}
			while (num == 990);
		}
	}

	public string SelectedTaiTrong
	{
		get
		{
			int num = 1;
			string selectedTaiTrong = default;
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
						selectedTaiTrong = _SelectedTaiTrong;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
						{
							num2 = 2;
						}
						continue;
					case 0:
					case 2:
						return selectedTaiTrong;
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
						goto case 1;
					case 1:
						_SelectedTaiTrong = value;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
						{
							num2 = 0;
						}
						break;
					case 2:
						return;
					case 0:
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1B0779 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15));
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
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
	}

	public ObservableRangeCollection<string> ListLoadName
	{
		get
		{
			int num = 1;
			ObservableRangeCollection<string> listLoadName = default;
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
						return listLoadName;
					case 1:
						listLoadName = _ListLoadName;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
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
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111B302E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290));
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
						{
							num2 = 6;
						}
						continue;
					case 1:
						break;
					case 2:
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
					_ListLoadName = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
					{
						num2 = 6;
					}
				}
			}
		}
	}

	public string SelectedItemLoadName
	{
		get
		{
			int num = 1;
			string selectedItemLoadName = default;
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
						return selectedItemLoadName;
					case 1:
						selectedItemLoadName = _SelectedItemLoadName;
						num2 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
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
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536E088D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b));
						num2 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
						{
							num2 = 2;
						}
						continue;
					case 1:
						break;
					}
					goto IL_0080;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0080;
					IL_0080:
					_SelectedItemLoadName = value;
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	static vmHieuChinhTaiQuyDoi()
	{
		int num = 3;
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
						if (num2 == 10)
						{
							DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
							{
								num3 = 8;
							}
							continue;
						}
						goto end_IL_0014;
					case 1:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
						{
							num3 = 2;
						}
						continue;
					case 3:
						break;
					case 2:
						DcHieuChinhTaiQuyDoi = new vmHieuChinhTaiQuyDoi();
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
						{
							num3 = 0;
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
			while (num2 == 991);
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
			num = 6;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
			{
				num = 10;
			}
		}
	}

	public vmHieuChinhTaiQuyDoi()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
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
					continue;
				}
				break;
			case 0:
				_ListSlab = vmMain.DcMain.ListSlab;
				num = 2;
				continue;
			case 1:
				break;
			case 2:
				return;
			}
			_ListLiveLoad = vmMain.DcMain.ListLiveLoad;
			num = 5;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
			{
				num = 0;
			}
		}
	}

	internal static bool XulFswTeDUSsnxuYSf5W()
	{
		return zmjZJ0TeEiaOWTrkeMlt == null;
	}

	internal static vmHieuChinhTaiQuyDoi AMvG56TeRAI0IKAC3nbI()
	{
		return zmjZJ0TeEiaOWTrkeMlt;
	}
}
