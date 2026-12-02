using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;

namespace TMT_2023;

public class clsMVVM_Func
{
	internal static clsMVVM_Func QB3JwgTaJAbsfaYHXDqP;

	public clsMVVM_Func()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 6;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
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

	public static T Clone<T>(T source)
	{
		if (!rvCiMoTTiRa9yyILrrJc.DwUTAOlWLtI(kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(T).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), rvCiMoTTiRa9yyILrrJc.AyBTTr7BAjf))
		{
			throw new ArgumentException(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C0391 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7DAF86 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea));
		}
		if (EQJtxyTAliBaYMIdmZRc.DwUTAOlWLtI(source, null, EQJtxyTAliBaYMIdmZRc.ok2TAW5MI4m))
		{
			return default;
		}
		Stream stream = new MemoryStream();
		IFormatter formatter = new BinaryFormatter();
		tSf7ZPTTkte2ogbVoXpa.DwUTAOlWLtI(formatter, stream, source, tSf7ZPTTkte2ogbVoXpa.HsqTT3ykKKL);
		OO8Z0gTTucad2FQgPpct.DwUTAOlWLtI(stream, 0L, SeekOrigin.Begin, OO8Z0gTTucad2FQgPpct.FfKTTCBD5q0);
		return Conversions.ToGenericParameter<T>(rttIBbTTBgixD70rELXT.DwUTAOlWLtI(formatter, stream, rttIBbTTBgixD70rELXT.GFiTTbCkuH1));
	}

	public static byte[] ObjectToByteArray(object obj)
	{
		int num = 2;
		BinaryFormatter binaryFormatter = default;
		MemoryStream memoryStream = default;
		int num4 = default;
		byte[] result = default;
		int num6 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					if (num == 991)
					{
						goto end_IL_0014;
					}
					goto case 3;
				case 2:
					binaryFormatter = new BinaryFormatter();
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
					{
						num2 = 3;
					}
					continue;
				case 1:
					memoryStream = new MemoryStream();
					num2 = 3;
					continue;
				case 3:
					try
					{
						shOuIdTTpEAQxf2daTkk.DwUTAOlWLtI(binaryFormatter, memoryStream, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), shOuIdTTpEAQxf2daTkk.X46TTVwdIXc);
						int num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
						{
							num3 = 2;
						}
						while (true)
						{
							switch (num3)
							{
							default:
								if (num4 == 989)
								{
									num3 = num4;
									continue;
								}
								break;
							case 0:
								break;
							case 1:
								goto end_IL_00c0;
							}
							result = RnBrKTTTn7XSu1FBw1fX.DwUTAOlWLtI(memoryStream, RnBrKTTTn7XSu1FBw1fX.PxZTT0ObbFq);
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
							{
								num3 = 1;
							}
							continue;
							end_IL_00c0:
							break;
						}
					}
					finally
					{
						int num5;
						if (memoryStream == null)
						{
							num5 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
							{
								num5 = 0;
							}
							goto IL_014c;
						}
						goto IL_0170;
						IL_014c:
						while (true)
						{
							switch (num5)
							{
							default:
								if (num6 == 990)
								{
									goto IL_0148;
								}
								goto end_IL_014c;
							case 2:
								break;
							case 0:
								goto end_IL_014c;
							case 1:
								goto end_IL_014c;
							}
							goto IL_0170;
							IL_0148:
							num5 = num6;
							continue;
							end_IL_014c:
							break;
						}
						goto end_IL_0113;
						IL_0170:
						cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(memoryStream, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
						num5 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
						{
							num5 = 1;
						}
						goto IL_014c;
						end_IL_0113:;
					}
					break;
				case 0:
					break;
				}
				return result;
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public static object ByteArrayToObject(byte[] arrBytes)
	{
		int num = 1;
		int num4 = default;
		object result = default;
		object obj = default;
		MemoryStream memoryStream = default;
		int num6 = default;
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
					try
					{
						BinaryFormatter binaryFormatter = new BinaryFormatter();
						int num3 = 2;
						while (true)
						{
							switch (num3)
							{
							default:
								if (num4 != 11)
								{
									if (num4 != 991)
									{
										break;
									}
									goto IL_0058;
								}
								goto end_IL_005c;
							case 0:
								result = obj;
								num4 = 11;
								goto IL_0058;
							case 1:
								HXfUk1TTYWPXhlCFla1Z.DwUTAOlWLtI(memoryStream, 0L, SeekOrigin.Begin, HXfUk1TTYWPXhlCFla1Z.q7yTTmG8toF);
								num3 = 3;
								continue;
							case 2:
								cYvjMfTTDO14m4mxeCRq.DwUTAOlWLtI(memoryStream, arrBytes, 0, arrBytes.Length, cYvjMfTTDO14m4mxeCRq.NMoTTR35MQV);
								num3 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
								{
									num3 = 1;
								}
								continue;
							case 3:
								break;
								IL_0058:
								num3 = num4;
								continue;
							}
							obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(qVt4hMTTtJtcfbNTWUjo.DwUTAOlWLtI(binaryFormatter, memoryStream, qVt4hMTTtJtcfbNTWUjo.reoTTqUAO26), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
							{
								num3 = 1;
							}
							continue;
							end_IL_005c:
							break;
						}
					}
					finally
					{
						int num5;
						if (memoryStream == null)
						{
							num5 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
							{
								num5 = 0;
							}
							goto IL_0162;
						}
						goto IL_0186;
						IL_0162:
						while (true)
						{
							switch (num5)
							{
							default:
								if (num6 == 990)
								{
									goto IL_015e;
								}
								goto end_IL_0162;
							case 1:
								break;
							case 0:
								goto end_IL_0162;
							case 2:
								goto end_IL_0162;
							}
							goto IL_0186;
							IL_015e:
							num5 = num6;
							continue;
							end_IL_0162:
							break;
						}
						goto end_IL_0129;
						IL_0186:
						cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(memoryStream, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
						num5 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
						{
							num5 = 7;
						}
						goto IL_0162;
						end_IL_0129:;
					}
					goto case 2;
				case 2:
					return result;
				case 1:
					break;
				}
				goto IL_01f9;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_01f9;
				IL_01f9:
				memoryStream = new MemoryStream();
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
				{
					num2 = 7;
				}
			}
		}
	}

	static clsMVVM_Func()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool nW3NDKTaFc3hTT7peWk2()
	{
		return QB3JwgTaJAbsfaYHXDqP == null;
	}

	internal static clsMVVM_Func pyBjmoTalw7lxknaE6I4()
	{
		return QB3JwgTaJAbsfaYHXDqP;
	}
}
