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

public class PropertyChangedBase_007B9CEB8AB6_002D3108_002DEB55_002DBD11_002D964412451E93_007D : INotifyPropertyChanged
{
	public class ObservableRangeCollection<T> : ObservableCollection<T>
	{
		internal static object nu3ThbwYet6GXND5X7Cb;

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
								goto case 5;
							}
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
							{
								num3 = 1;
							}
							continue;
						case 2:
							throw new ArgumentNullException(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C67C77 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e));
						case 3:
							return;
						case 1:
							try
							{
								enumerator = collection.GetEnumerator();
								int num4 = 12;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f != 0)
								{
									num4 = 3;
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
												goto IL_00da;
											}
											goto case 1;
										}
										goto case 3;
									case 1:
										if (!flag2)
										{
											num4 = 12;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
											{
												num4 = 2;
											}
											continue;
										}
										break;
									case 0:
									{
										Items.Add(current);
										int num5 = 12;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
										{
											num5 = 9;
										}
										num6 = num5;
										goto IL_00da;
									}
									case 3:
										flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
										num4 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
										{
											num4 = 10;
										}
										continue;
									case 4:
										break;
									case 2:
										goto end_IL_00de;
										IL_00da:
										num4 = num6;
										continue;
									}
									current = enumerator.Current;
									num4 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
									{
										num4 = 4;
									}
									continue;
									end_IL_00de:
									break;
								}
							}
							finally
							{
								int num7;
								if (enumerator == null)
								{
									num7 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
									{
										num7 = 3;
									}
									goto IL_0222;
								}
								goto IL_0246;
								IL_0222:
								while (true)
								{
									switch (num7)
									{
									default:
										if (num8 == 990)
										{
											goto IL_021e;
										}
										goto end_IL_0222;
									case 0:
										break;
									case 1:
										goto end_IL_0222;
									case 2:
										goto end_IL_0222;
									}
									goto IL_0246;
									IL_021e:
									num7 = num8;
									continue;
									end_IL_0222:
									break;
								}
								goto end_IL_01ea;
								IL_0246:
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num7 = 2;
								goto IL_0222;
								end_IL_01ea:;
							}
							goto case 0;
						case 4:
							if (!flag)
							{
								num = 12;
								break;
							}
							goto case 2;
						case 0:
							OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
							num3 = 3;
							continue;
						case 5:
							flag = collection == null;
							num = 4;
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

		public void RemoveRange(IEnumerable<T> collection)
		{
			int num = 4;
			IEnumerator<T> enumerator = default;
			int num5 = default;
			bool flag2 = default;
			T current = default;
			int num7 = default;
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
								goto case 4;
							}
							try
							{
								enumerator = collection.GetEnumerator();
								int num4 = 4;
								while (true)
								{
									switch (num4)
									{
									default:
										if (num5 == 12 || num5 != 992)
										{
											break;
										}
										goto IL_013c;
									case 2:
										if (!flag2)
										{
											num4 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
											{
												num4 = 6;
											}
											continue;
										}
										goto case 3;
									case 1:
										Items.Remove(current);
										num5 = 12;
										goto IL_013c;
									case 3:
										current = enumerator.Current;
										num4 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
										{
											num4 = 3;
										}
										continue;
									case 4:
										break;
									case 0:
										goto end_IL_0140;
										IL_013c:
										num4 = num5;
										continue;
									}
									flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
									{
										num4 = 2;
									}
									continue;
									end_IL_0140:
									break;
								}
							}
							finally
							{
								if (enumerator != null)
								{
									int num6 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
									{
										num6 = 1;
									}
									while (true)
									{
										switch (num6)
										{
										default:
											if (num7 == 989)
											{
												num6 = num7;
												continue;
											}
											break;
										case 1:
											cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
											num6 = 3;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
											{
												num6 = 0;
											}
											continue;
										case 0:
											break;
										}
										break;
									}
								}
							}
							goto case 2;
						case 2:
							OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
							num3 = 5;
							continue;
						case 4:
							flag = collection == null;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
							{
								num3 = 5;
							}
							continue;
						case 3:
							if (!flag)
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
								{
									num3 = 10;
								}
								continue;
							}
							goto case 1;
						case 1:
							throw new ArgumentNullException(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8A5DD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477));
						case 0:
							break;
						case 5:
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
				num = 12;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
				{
					num = 12;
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
			bool flag2 = default;
			IEnumerator<T> enumerator = default;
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
							if (num2 != 12)
							{
								if (num2 == 993)
								{
									goto end_IL_0014;
								}
								goto case 4;
							}
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
							{
								num3 = 8;
							}
							continue;
						case 0:
							break;
						case 4:
							throw new ArgumentNullException(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04A344 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb));
						case 5:
							OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
							num3 = 3;
							continue;
						case 1:
							flag2 = collection == null;
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
							{
								num3 = 0;
							}
							continue;
						case 2:
							try
							{
								enumerator = collection.GetEnumerator();
								int num4 = 4;
								while (true)
								{
									IL_0128:
									int num5 = num4;
									while (true)
									{
										IL_012c:
										int num6 = num5;
										while (true)
										{
											switch (num6)
											{
											default:
												if (num5 == 12)
												{
													goto case 4;
												}
												if (num5 == 992)
												{
													goto IL_012c;
												}
												goto case 0;
											case 4:
												flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
												num4 = 2;
												break;
											case 0:
												Items.Add(current);
												num4 = 2;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
												{
													num4 = 12;
												}
												break;
											case 1:
												current = enumerator.Current;
												num6 = 9;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
												{
													num6 = 0;
												}
												continue;
											case 2:
												if (!flag)
												{
													num6 = 3;
													continue;
												}
												goto case 1;
											case 3:
												goto end_IL_0130;
											}
											goto IL_0128;
											continue;
											end_IL_0130:
											break;
										}
										break;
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
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
									{
										num7 = 4;
									}
									goto IL_024a;
								}
								goto IL_026e;
								IL_024a:
								while (true)
								{
									switch (num7)
									{
									default:
										if (num8 == 990)
										{
											goto IL_0246;
										}
										break;
									case 2:
										break;
									case 1:
										goto end_IL_024a;
									case 0:
										goto end_IL_024a;
									}
									goto IL_026e;
									IL_0246:
									num7 = num8;
									continue;
									end_IL_024a:
									break;
								}
								goto end_IL_0212;
								IL_026e:
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num7 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
								{
									num7 = 8;
								}
								goto IL_024a;
								end_IL_0212:;
							}
							goto case 5;
						case 3:
							return;
						}
						if (!flag2)
						{
							goto end_IL_0010;
						}
						num3 = 4;
						continue;
						end_IL_0014:
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				Items.Clear();
				num = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
				{
					num = 12;
				}
			}
		}

		public ObservableRangeCollection()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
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

		public ObservableRangeCollection(IEnumerable<T> collection)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector(collection);
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
			{
				num = 6;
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

		internal static bool CrWJZBwYMhNOSXwcBZbD()
		{
			return nu3ThbwYet6GXND5X7Cb == null;
		}

		internal static object xC4ke9wYv92S5sgGGIKg()
		{
			return nu3ThbwYet6GXND5X7Cb;
		}
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private PropertyChangedEventHandler PropertyChangedEvent;

	internal static PropertyChangedBase_007B9CEB8AB6_002D3108_002DEB55_002DBD11_002D964412451E93_007D fFqQqewY0e7LlCPHI3Il;

	public event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		add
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
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
							{
								num3 = 8;
							}
							continue;
						case 3:
							propertyChangedEventHandler = PropertyChangedEvent;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
							{
								num3 = 1;
							}
							continue;
						case 1:
							return;
						case 2:
							propertyChangedEventHandler2 = propertyChangedEventHandler;
							num3 = 4;
							continue;
						case 4:
							break;
						case 0:
							if ((object)propertyChangedEventHandler == propertyChangedEventHandler2)
							{
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
								{
									num3 = 5;
								}
								continue;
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
				value2 = (PropertyChangedEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(propertyChangedEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
				{
					num = 10;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 3;
			PropertyChangedEventHandler value2 = default;
			PropertyChangedEventHandler propertyChangedEventHandler2 = default;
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
							if (num2 == 11)
							{
								return;
							}
							goto IL_003b;
						case 0:
							value2 = (PropertyChangedEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(propertyChangedEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
							{
								num3 = 7;
							}
							continue;
						case 2:
							propertyChangedEventHandler2 = propertyChangedEventHandler;
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
							{
								num3 = 0;
							}
							continue;
						case 4:
							if ((object)propertyChangedEventHandler == propertyChangedEventHandler2)
							{
								goto end_IL_0010;
							}
							goto case 2;
						case 1:
							propertyChangedEventHandler = Interlocked.CompareExchange(ref PropertyChangedEvent, value2, propertyChangedEventHandler2);
							num3 = 4;
							continue;
						case 3:
							break;
						}
						goto IL_00d3;
						IL_003b:
						if (num2 == 992)
						{
							break;
						}
						goto IL_00d3;
						IL_00d3:
						propertyChangedEventHandler = PropertyChangedEvent;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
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
	}

	public PropertyChangedBase_007B9CEB8AB6_002D3108_002DEB55_002DBD11_002D964412451E93_007D()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 6;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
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
							goto end_IL_0014;
						}
						if (propertyChangedEventHandler == null)
						{
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
							{
								num3 = 2;
							}
							continue;
						}
						break;
					case 3:
						goto end_IL_0010;
					case 0:
						return;
					case 2:
						return;
					case 1:
						break;
					}
					propertyChangedEventHandler(this, new PropertyChangedEventArgs(propName));
					num3 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
					{
						num3 = 3;
					}
					continue;
					end_IL_0014:
					break;
				}
				if (num2 != 991)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
			propertyChangedEventHandler = PropertyChangedEvent;
			num = 10;
		}
	}

	static PropertyChangedBase_007B9CEB8AB6_002D3108_002DEB55_002DBD11_002D964412451E93_007D()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool l77SwNwYcGJJdSaQvJMx()
	{
		return fFqQqewY0e7LlCPHI3Il == null;
	}

	internal static PropertyChangedBase_007B9CEB8AB6_002D3108_002DEB55_002DBD11_002D964412451E93_007D WDIIVxwYEqxGV5HCuS4B()
	{
		return fFqQqewY0e7LlCPHI3Il;
	}
}
