using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;

namespace TMT_2023.KCSLibrary;

[Serializable]
public class PropertyChangedBase : INotifyPropertyChanged
{
	[Serializable]
	public class ObservableRangeCollection<T> : ObservableCollection<T>
	{
		internal static object hE9lVdTgwg6gEeQbpKyD;

		public void AddRange(IEnumerable<T> collection)
		{
			int num = 5;
			IEnumerator<T> enumerator = default;
			int num6 = default;
			bool flag2 = default;
			T current = default;
			int num8 = default;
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
							if (num2 != 12)
							{
								if (num2 == 993)
								{
									goto end_IL_0014;
								}
								goto case 1;
							}
							try
							{
								enumerator = collection.GetEnumerator();
								int num4 = 4;
								while (true)
								{
									int num5;
									switch (num4)
									{
									default:
										if (num6 != 12)
										{
											if (num6 != 992)
											{
												break;
											}
											goto IL_00fc;
										}
										if (flag2)
										{
											break;
										}
										num5 = 2;
										goto IL_00f8;
									case 1:
									case 4:
										flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
										num5 = 12;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
										{
											num5 = 12;
										}
										goto IL_00f8;
									case 0:
										Items.Add(current);
										num4 = 1;
										continue;
									case 3:
										break;
									case 2:
										goto end_IL_0100;
										IL_00f8:
										num6 = num5;
										goto IL_00fc;
										IL_00fc:
										num4 = num6;
										continue;
									}
									current = enumerator.Current;
									num4 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
									{
										num4 = 0;
									}
									continue;
									end_IL_0100:
									break;
								}
							}
							finally
							{
								if (enumerator != null)
								{
									int num7 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 != 0)
									{
										num7 = 0;
									}
									while (true)
									{
										switch (num7)
										{
										default:
											if (num8 == 989)
											{
												num7 = num8;
												continue;
											}
											break;
										case 0:
											break;
										case 1:
											goto end_IL_0205;
										}
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num7 = 5;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
										{
											num7 = 1;
										}
										continue;
										end_IL_0205:
										break;
									}
								}
							}
							break;
						case 1:
							throw new ArgumentNullException(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE95924 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060));
						case 3:
							goto end_IL_0010;
						case 2:
							return;
						case 4:
							if (!flag)
							{
								num3 = 11;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
								{
									num3 = 3;
								}
								continue;
							}
							goto case 1;
						case 5:
							flag = collection == null;
							num3 = 4;
							continue;
						case 0:
							break;
						}
						OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
						{
							num3 = 2;
						}
						continue;
						end_IL_0014:
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				num = 12;
			}
		}

		public void RemoveRange(IEnumerable<T> collection)
		{
			int num = 1;
			IEnumerator<T> enumerator = default;
			int num5 = default;
			bool flag2 = default;
			T current = default;
			int num8 = default;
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
							if (num2 != 11)
							{
								if (num2 == 992)
								{
									goto end_IL_0014;
								}
								goto case 0;
							}
							return;
						case 2:
							try
							{
								enumerator = collection.GetEnumerator();
								int num4 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
								{
									num4 = 2;
								}
								while (true)
								{
									switch (num4)
									{
									default:
										if (num5 != 12)
										{
											if (num5 != 992)
											{
												break;
											}
											goto IL_0084;
										}
										if (!flag2)
										{
											num4 = 4;
											continue;
										}
										goto case 1;
									case 0:
									case 2:
									{
										flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
										int num6 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
										{
											num6 = 12;
										}
										num5 = num6;
										goto IL_0084;
									}
									case 1:
										current = enumerator.Current;
										num4 = 3;
										continue;
									case 3:
										Items.Remove(current);
										num4 = 8;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
										{
											num4 = 0;
										}
										continue;
									case 4:
										break;
										IL_0084:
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
									num7 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
									{
										num7 = 1;
									}
									goto IL_01a2;
								}
								goto IL_01d5;
								IL_01a2:
								while (true)
								{
									switch (num7)
									{
									default:
										if (num8 == 990)
										{
											goto IL_019e;
										}
										goto end_IL_01a2;
									case 1:
										goto end_IL_01a2;
									case 2:
										break;
									case 0:
										goto end_IL_01a2;
									}
									goto IL_01d5;
									IL_019e:
									num7 = num8;
									continue;
									end_IL_01a2:
									break;
								}
								goto end_IL_016a;
								IL_01d5:
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num7 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
								{
									num7 = 2;
								}
								goto IL_01a2;
								end_IL_016a:;
							}
							break;
						case 1:
							flag = collection == null;
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
							{
								num3 = 0;
							}
							continue;
						case 3:
							break;
						case 0:
							if (flag)
							{
								num3 = 4;
								continue;
							}
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
							{
								num3 = 2;
							}
							continue;
						case 4:
							throw new ArgumentNullException(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B7BC6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647));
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
				OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
				{
					num = 7;
				}
			}
		}

		public void Replace(T item)
		{
			ReplaceRange(new T[1] { item });
		}

		public void ReplaceRange(IEnumerable<T> collection)
		{
			int num = 1;
			bool flag = default;
			IEnumerator<T> enumerator = default;
			int num6 = default;
			bool flag2 = default;
			T current = default;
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
							if (num2 != 12)
							{
								if (num2 == 993)
								{
									goto end_IL_0014;
								}
								goto case 4;
							}
							num = 4;
							break;
						case 3:
							OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
							{
								num3 = 0;
							}
							continue;
						case 5:
							throw new ArgumentNullException(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9BCCA3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54));
						case 0:
							if (!flag)
							{
								Items.Clear();
								num = 12;
								break;
							}
							num3 = 5;
							continue;
						case 1:
							flag = collection == null;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
							{
								num3 = 0;
							}
							continue;
						case 4:
							try
							{
								enumerator = collection.GetEnumerator();
								int num4 = 12;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
								{
									num4 = 1;
								}
								while (true)
								{
									switch (num4)
									{
									default:
										if (num6 == 12)
										{
											break;
										}
										if (num6 == 992)
										{
											goto IL_0122;
										}
										goto case 4;
									case 3:
										if (!flag2)
										{
											num4 = 1;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
											{
												num4 = 0;
											}
											continue;
										}
										goto case 4;
									case 2:
									{
										Items.Add(current);
										int num5 = 12;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
										{
											num5 = 4;
										}
										num6 = num5;
										goto IL_0122;
									}
									case 4:
										current = enumerator.Current;
										num4 = 2;
										continue;
									case 1:
										break;
									case 0:
										goto end_IL_0126;
										IL_0122:
										num4 = num6;
										continue;
									}
									flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 3;
									continue;
									end_IL_0126:
									break;
								}
							}
							finally
							{
								if (enumerator != null)
								{
									int num7 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
									{
										num7 = 7;
									}
									while (true)
									{
										switch (num7)
										{
										default:
											if (num8 == 989)
											{
												num7 = num8;
												continue;
											}
											break;
										case 0:
											break;
										case 1:
											goto end_IL_0240;
										}
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num7 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
										{
											num7 = 1;
										}
										continue;
										end_IL_0240:
										break;
									}
								}
							}
							goto case 3;
						case 2:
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

		public ObservableRangeCollection()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 2;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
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

		public ObservableRangeCollection(IEnumerable<T> collection)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector(collection);
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
			{
				num = 1;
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

		static ObservableRangeCollection()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool sAtsOjTgonXb02VTdZid()
		{
			return hE9lVdTgwg6gEeQbpKyD == null;
		}

		internal static object YjslU3TgIBnuVgoNTxov()
		{
			return hE9lVdTgwg6gEeQbpKyD;
		}
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private PropertyChangedEventHandler PropertyChangedEvent;

	private static PropertyChangedBase Qj7WjnTaOvhZ34Ckkl0S;

	public event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		add
		{
			int num = 4;
			PropertyChangedEventHandler propertyChangedEventHandler = default;
			PropertyChangedEventHandler value2 = default;
			PropertyChangedEventHandler propertyChangedEventHandler2 = default;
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
							goto IL_00c3;
						case 4:
							propertyChangedEventHandler = PropertyChangedEvent;
							num = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
							{
								num = 5;
							}
							break;
						case 3:
							value2 = (PropertyChangedEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(propertyChangedEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
							{
								num3 = 9;
							}
							continue;
						case 0:
							propertyChangedEventHandler = Interlocked.CompareExchange(ref PropertyChangedEvent, value2, propertyChangedEventHandler2);
							num = 2;
							break;
						case 1:
							return;
						case 2:
							{
								if ((object)propertyChangedEventHandler == propertyChangedEventHandler2)
								{
									num3 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
									{
										num3 = 9;
									}
									continue;
								}
								goto IL_00c3;
							}
							IL_00c3:
							propertyChangedEventHandler2 = propertyChangedEventHandler;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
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
					if (num2 != 992)
					{
						return;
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
			int num = 3;
			PropertyChangedEventHandler propertyChangedEventHandler2 = default;
			PropertyChangedEventHandler propertyChangedEventHandler = default;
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
								goto case 4;
							}
							return;
						case 2:
							propertyChangedEventHandler2 = propertyChangedEventHandler;
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
							{
								num3 = 0;
							}
							continue;
						case 3:
							propertyChangedEventHandler = PropertyChangedEvent;
							num = 2;
							break;
						case 0:
							value2 = (PropertyChangedEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(propertyChangedEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 4;
							continue;
						case 4:
							propertyChangedEventHandler = Interlocked.CompareExchange(ref PropertyChangedEvent, value2, propertyChangedEventHandler2);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
							{
								num3 = 9;
							}
							continue;
						case 1:
							if ((object)propertyChangedEventHandler == propertyChangedEventHandler2)
							{
								num = 11;
								break;
							}
							goto case 2;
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

	public PropertyChangedBase()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 5;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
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

	public void OnPropertyChanged([CallerMemberName] string propName = "")
	{
		int num = 3;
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
						if (num2 != 10)
						{
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 3;
						}
						return;
					case 0:
						return;
					case 3:
						propertyChangedEventHandler = PropertyChangedEvent;
						num3 = 2;
						continue;
					case 1:
						break;
					case 2:
						if (propertyChangedEventHandler == null)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
							{
								num3 = 6;
							}
							continue;
						}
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
			propertyChangedEventHandler(this, new PropertyChangedEventArgs(propName));
			num = 10;
		}
	}

	static PropertyChangedBase()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool GhsY4KTaQUu3hlPDfoUl()
	{
		return Qj7WjnTaOvhZ34Ckkl0S == null;
	}

	internal static PropertyChangedBase kaw3gtTaGj2wdNIFUiaM()
	{
		return Qj7WjnTaOvhZ34Ckkl0S;
	}
}
