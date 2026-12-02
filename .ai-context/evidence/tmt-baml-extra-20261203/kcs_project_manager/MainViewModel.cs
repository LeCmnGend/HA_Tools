using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;

namespace kcs_project_manager;

public class MainViewModel : INotifyPropertyChanged
{
	public static MainViewModel vmMain;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChangedEvent;

	internal static MainViewModel mDHoMqw8lRLIcgTwmM4c;

	public ObservableCollection<mdProject> project_list
	{
		get;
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
					field = value;
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		add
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
								if (num2 == 992)
								{
									goto end_IL_0014;
								}
								goto case 0;
							}
							if ((object)propertyChangedEventHandler == propertyChangedEventHandler2)
							{
								num3 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
								{
									num3 = 1;
								}
								continue;
							}
							goto case 3;
						case 0:
							value2 = (PropertyChangedEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(propertyChangedEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
							{
								num3 = 2;
							}
							continue;
						case 3:
							propertyChangedEventHandler2 = propertyChangedEventHandler;
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
							{
								num3 = 0;
							}
							continue;
						case 2:
							break;
						case 1:
							return;
						case 4:
							propertyChangedEventHandler = PropertyChangedEvent;
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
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
				propertyChangedEventHandler = Interlocked.CompareExchange(ref PropertyChangedEvent, value2, propertyChangedEventHandler2);
				num = 11;
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 2;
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
								if (num2 == 992)
								{
									goto end_IL_0014;
								}
								goto case 1;
							}
							return;
						case 2:
							propertyChangedEventHandler = PropertyChangedEvent;
							num3 = 1;
							continue;
						case 3:
							if ((object)propertyChangedEventHandler == propertyChangedEventHandler2)
							{
								num = 11;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
								{
									num = 4;
								}
								break;
							}
							goto case 1;
						case 4:
							value2 = (PropertyChangedEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(propertyChangedEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
							{
								num3 = 0;
							}
							continue;
						case 0:
							propertyChangedEventHandler = Interlocked.CompareExchange(ref PropertyChangedEvent, value2, propertyChangedEventHandler2);
							num = 3;
							break;
						case 1:
							propertyChangedEventHandler2 = propertyChangedEventHandler;
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
							{
								num3 = 7;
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
							goto case 2;
						}
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						break;
					case 2:
						vmMain = new MainViewModel();
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
						{
							num3 = 8;
						}
						continue;
					case 3:
						return;
					case 0:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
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
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
			num = 7;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
			{
				num = 10;
			}
		}
	}

	protected void OnPropertyChanged([CallerMemberName] string name = null)
	{
		int num = 2;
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
							goto case 2;
						}
						return;
					case 1:
						if (propertyChangedEventHandler != null)
						{
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
							{
								num3 = 0;
							}
							continue;
						}
						return;
					case 0:
						break;
					case 2:
						propertyChangedEventHandler = PropertyChangedEvent;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
						{
							num3 = 1;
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
			propertyChangedEventHandler(this, new PropertyChangedEventArgs(name));
			num = 9;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
			{
				num = 2;
			}
		}
	}

	public MainViewModel()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 1;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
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
			case 0:
				return;
			case 1:
				project_list = new ObservableCollection<mdProject>();
				num = 2;
				break;
			case 2:
				VTFsyqm3Ft();
				num = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
				{
					num = 1;
				}
				break;
			}
		}
	}

	private void VTFsyqm3Ft()
	{
		int num = 3;
		bool flag = default;
		ICollectionViewLiveShaping collectionViewLiveShaping = default;
		ICollectionView collectionView = default;
		while (true)
		{
			int num2 = num;
			int num4;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					default:
						if (num2 != 18)
						{
							if (num2 == 999)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						if (!flag)
						{
							num3 = 8;
							continue;
						}
						break;
					case 6:
						T3NchcTtJMsy1SX8ZoeA.DwUTAOlWLtI(collectionViewLiveShaping, T3NchcTtJMsy1SX8ZoeA.qLuTtFIbF0i).Add(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AF6C6B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808));
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
						{
							num3 = 9;
						}
						continue;
					case 8:
						return;
					case 10:
						num4 = (gA4JpRTt6Kq71lwVPtrv.DwUTAOlWLtI(collectionViewLiveShaping, gA4JpRTt6Kq71lwVPtrv.kl9TtOnADAO) ? 1 : 0);
						goto end_IL_0010;
					case 2:
						oPVbJKTtLAuqJhXIOsCE.DwUTAOlWLtI(collectionView, oPVbJKTtLAuqJhXIOsCE.oGNTtX2ICXV).Clear();
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
						{
							num3 = 9;
						}
						continue;
					case 3:
						collectionView = n2RMYNTt8Aa4rUSgWoPS.DwUTAOlWLtI(project_list, n2RMYNTt8Aa4rUSgWoPS.u2vTtUdtHLQ);
						num3 = 2;
						continue;
					case 5:
						collectionViewLiveShaping = collectionView as ICollectionViewLiveShaping;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
						{
							num3 = 8;
						}
						continue;
					case 0:
						T3NchcTtJMsy1SX8ZoeA.DwUTAOlWLtI(collectionViewLiveShaping, T3NchcTtJMsy1SX8ZoeA.qLuTtFIbF0i).Clear();
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
						{
							num3 = 6;
						}
						continue;
					case 9:
						oPVbJKTtLAuqJhXIOsCE.DwUTAOlWLtI(collectionView, oPVbJKTtLAuqJhXIOsCE.oGNTtX2ICXV).Add(new SortDescription(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1449E1EC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), ListSortDirection.Descending));
						num3 = 5;
						continue;
					case 4:
						return;
					case 1:
						if (collectionViewLiveShaping == null)
						{
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
							{
								num3 = 6;
							}
							continue;
						}
						goto case 10;
					case 11:
						break;
					case 7:
						num4 = 0;
						goto end_IL_0010;
					}
					llXlL9TtQ5RTBB5tn3yf.DwUTAOlWLtI(collectionViewLiveShaping, true, llXlL9TtQ5RTBB5tn3yf.A2UTtGtZQLi);
					num3 = 8;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
					{
						num3 = 0;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			flag = (byte)num4 != 0;
			num = 18;
		}
	}

	internal static bool LFKUUew8W8rqenMwtj6W()
	{
		return mDHoMqw8lRLIcgTwmM4c == null;
	}

	internal static MainViewModel iSp311w8PxxstD3diQsS()
	{
		return mDHoMqw8lRLIcgTwmM4c;
	}
}
