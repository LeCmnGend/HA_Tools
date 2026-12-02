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

namespace QC02_Plugin.KCSLibrary;

public class PropertyChangedBase : INotifyPropertyChanged
{
	public class ObservableRangeCollection<T> : ObservableCollection<T>
	{
		internal static object d7V4nrwxiKMDjJjeHqI1;

		public void AddRange(IEnumerable<T> collection)
		{
			int num = 3;
			bool flag2 = default;
			IEnumerator<T> enumerator = default;
			int num6 = default;
			bool flag = default;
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
							if (num2 == 11)
							{
								if (flag2)
								{
									num3 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
									{
										num3 = 0;
									}
								}
								else
								{
									num3 = 8;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
									{
										num3 = 4;
									}
								}
								continue;
							}
							goto IL_003b;
						case 3:
							goto end_IL_0010;
						case 1:
							return;
						case 0:
							throw new ArgumentNullException(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2194B4FD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad));
						case 4:
							try
							{
								enumerator = collection.GetEnumerator();
								int num4 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
								{
									num4 = 0;
								}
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
											goto IL_00ff;
										}
										if (!flag)
										{
											num5 = 3;
											goto IL_00fb;
										}
										goto case 2;
									case 2:
										current = enumerator.Current;
										num4 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
										{
											num4 = 3;
										}
										continue;
									case 1:
									case 4:
										flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
										num5 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
										{
											num5 = 12;
										}
										goto IL_00fb;
									case 0:
										Items.Add(current);
										num4 = 4;
										continue;
									case 3:
										break;
										IL_00fb:
										num6 = num5;
										goto IL_00ff;
										IL_00ff:
										num4 = num6;
										continue;
									}
									break;
								}
							}
							finally
							{
								if (enumerator != null)
								{
									int num7 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
									{
										num7 = 3;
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
											goto end_IL_021d;
										}
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num7 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
										{
											num7 = 3;
										}
										continue;
										end_IL_021d:
										break;
									}
								}
							}
							break;
						case 2:
							break;
						}
						goto IL_0274;
						IL_003b:
						if (num2 == 992)
						{
							break;
						}
						goto IL_0274;
						IL_0274:
						OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 != 0)
						{
							num3 = 1;
						}
					}
					continue;
					end_IL_0010:
					break;
				}
				flag2 = collection == null;
				num = 11;
			}
		}

		public void RemoveRange(IEnumerable<T> collection)
		{
			int num = 3;
			IEnumerator<T> enumerator = default;
			int num6 = default;
			T current = default;
			bool flag2 = default;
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
								goto IL_003b;
							}
							try
							{
								enumerator = collection.GetEnumerator();
								int num4 = 2;
								while (true)
								{
									int num5;
									switch (num4)
									{
									default:
										if (num6 != 12)
										{
											if (num6 == 992)
											{
												goto IL_00c0;
											}
											goto case 2;
										}
										Items.Remove(current);
										num4 = 4;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
										{
											num4 = 7;
										}
										continue;
									case 1:
										current = enumerator.Current;
										num5 = 12;
										goto IL_00bc;
									case 2:
									case 4:
										flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
										num4 = 2;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
										{
											num4 = 0;
										}
										continue;
									case 0:
										if (!flag2)
										{
											num5 = 3;
											goto IL_00bc;
										}
										goto case 1;
									case 3:
										break;
										IL_00bc:
										num6 = num5;
										goto IL_00c0;
										IL_00c0:
										num4 = num6;
										continue;
									}
									break;
								}
							}
							finally
							{
								if (enumerator != null)
								{
									int num7 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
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
										case 1:
											cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
											num7 = 2;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
											{
												num7 = 0;
											}
											continue;
										case 0:
											break;
										}
										break;
									}
								}
							}
							goto case 4;
						case 4:
							OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
							{
								num3 = 1;
							}
							continue;
						case 2:
							if (flag)
							{
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
								{
									num3 = 0;
								}
								continue;
							}
							goto end_IL_0010;
						case 0:
							throw new ArgumentNullException(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C67C77 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e));
						case 1:
							return;
						case 3:
							break;
						}
						goto IL_0278;
						IL_003b:
						if (num2 == 992)
						{
							break;
						}
						goto IL_0278;
						IL_0278:
						flag = collection == null;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
						{
							num3 = 2;
						}
					}
					continue;
					end_IL_0010:
					break;
				}
				num = 11;
			}
		}

		public void Replace(T item)
		{
			ReplaceRange(new T[1] { item });
		}

		public void ReplaceRange(IEnumerable<T> collection)
		{
			int num = 3;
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
								goto case 3;
							}
							return;
						case 5:
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
							{
								num3 = 9;
							}
							continue;
						case 4:
							break;
						case 0:
							try
							{
								enumerator = collection.GetEnumerator();
								int num4 = 9;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
								{
									num4 = 1;
								}
								while (true)
								{
									switch (num4)
									{
									default:
										if (num6 != 12)
										{
											if (num6 == 992)
											{
												goto IL_00be;
											}
										}
										else if (!flag2)
										{
											num4 = 2;
											continue;
										}
										goto case 0;
									case 3:
										Items.Add(current);
										num4 = 4;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
										{
											num4 = 11;
										}
										continue;
									case 0:
										current = enumerator.Current;
										num4 = 3;
										continue;
									case 1:
									case 4:
									{
										flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
										int num5 = 12;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
										{
											num5 = 0;
										}
										num6 = num5;
										goto IL_00be;
									}
									case 2:
										break;
										IL_00be:
										num4 = num6;
										continue;
									}
									break;
								}
							}
							finally
							{
								if (enumerator != null)
								{
									int num7 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
									{
										num7 = 1;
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
										case 1:
											cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
											num7 = 7;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
											{
												num7 = 0;
											}
											continue;
										case 0:
											break;
										}
										break;
									}
								}
							}
							break;
						case 1:
							throw new ArgumentNullException(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C9613 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c));
						case 2:
							if (!flag)
							{
								Items.Clear();
								num3 = 5;
								continue;
							}
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
							{
								num3 = 1;
							}
							continue;
						case 3:
							flag = collection == null;
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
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
				OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
				num = 12;
			}
		}

		public ObservableRangeCollection()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 5;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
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
			int num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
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

		static ObservableRangeCollection()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool RwkfMSwxrpNRMG77njj2()
		{
			return d7V4nrwxiKMDjJjeHqI1 == null;
		}

		internal static object v3SrmfwxkhWZkWypHw0c()
		{
			return d7V4nrwxiKMDjJjeHqI1;
		}
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private PropertyChangedEventHandler PropertyChangedEvent;

	internal static PropertyChangedBase Bo06uEw1l5IYAvlOprx0;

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
							switch (num2)
							{
							case 992:
								break;
							default:
								goto end_IL_0010;
							case 11:
								goto IL_005c;
							}
							break;
						case 3:
							goto end_IL_0010;
						case 0:
							if ((object)propertyChangedEventHandler == propertyChangedEventHandler2)
							{
								num3 = 2;
								continue;
							}
							goto end_IL_0010;
						case 1:
							propertyChangedEventHandler = Interlocked.CompareExchange(ref PropertyChangedEvent, value2, propertyChangedEventHandler2);
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
							{
								num3 = 0;
							}
							continue;
						case 4:
							propertyChangedEventHandler = PropertyChangedEvent;
							num3 = 3;
							continue;
						case 2:
							return;
							IL_005c:
							value2 = (PropertyChangedEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(propertyChangedEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
							{
								num3 = 3;
							}
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				num = 11;
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 3;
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
								if (num2 == 992)
								{
									goto end_IL_0014;
								}
								goto case 2;
							}
							propertyChangedEventHandler = Interlocked.CompareExchange(ref PropertyChangedEvent, value2, propertyChangedEventHandler2);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
							{
								num3 = 1;
							}
							continue;
						case 2:
							propertyChangedEventHandler2 = propertyChangedEventHandler;
							num3 = 1;
							continue;
						case 3:
							propertyChangedEventHandler = PropertyChangedEvent;
							num3 = 2;
							continue;
						case 1:
							value2 = (PropertyChangedEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(propertyChangedEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
							{
								num = 6;
							}
							break;
						case 4:
							return;
						case 0:
							if ((object)propertyChangedEventHandler == propertyChangedEventHandler2)
							{
								num = 4;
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
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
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

	public void OnPropertyChanged([CallerMemberName] string propName)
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
					case 2:
						goto end_IL_0010;
					case 0:
						propertyChangedEventHandler(this, new PropertyChangedEventArgs(propName));
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
						return;
					}
					switch (num2)
					{
					case 990:
						break;
					default:
						return;
					case 9:
						if (propertyChangedEventHandler != null)
						{
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						return;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			propertyChangedEventHandler = PropertyChangedEvent;
			num = 9;
		}
	}

	static PropertyChangedBase()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool Qkip6Cw1WiHAbKPUD3ki()
	{
		return Bo06uEw1l5IYAvlOprx0 == null;
	}

	internal static PropertyChangedBase nWF5APw1PYsXInNpmcYd()
	{
		return Bo06uEw1l5IYAvlOprx0;
	}
}
