using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using b3vSW1gwF4lElEDwdse;
using lk9B9sg2RtsHEM1VxN8;
using udfRBQgIH1AQUYGXsRk;

namespace CYJNnyMJ6nK08TNYbtw;

internal class DxbEHgMG8cqVmv7r6Hn
{
	private delegate void qGUDZGvMop98Ir7Nlh8(object o);

	internal class wQGPCtvvYWdV6atkYgG : Attribute
	{
		internal class JncxD3vgVddAOVVyYCn<dqaNB8vdGt9PLNyVWuR>
		{
			internal static object p90cLWwOEvLb4SR1IsBM;

			public JncxD3vgVddAOVVyYCn()
			{
				F3SvxE6CVe();
				Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
				base._002Ector();
				int num = 0;
				if (0 == 0)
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

			static JncxD3vgVddAOVVyYCn()
			{
				NGdv5FppBs();
			}

			internal static bool z01uoVwODyj2diHVhweF()
			{
				return p90cLWwOEvLb4SR1IsBM == null;
			}

			internal static object fBJdMNwORV9BZ4OJRxCJ()
			{
				return p90cLWwOEvLb4SR1IsBM;
			}
		}

		public wQGPCtvvYWdV6atkYgG(object P_0)
		{
		}
	}

	internal class H0XiYbv8DhObXDHmoRu
	{
		internal static string HfYvUr8nl9(object P_0, object P_1)
		{
			byte[] bytes = Encoding.Unicode.GetBytes((string)P_0);
			byte[] key = new byte[32]
			{
				82, 102, 104, 110, 32, 77, 24, 34, 118, 181,
				51, 17, 18, 51, 12, 109, 10, 32, 77, 24,
				34, 158, 161, 41, 97, 28, 118, 181, 5, 25,
				1, 88
			};
			byte[] iV = NDZvI70lMd(Encoding.Unicode.GetBytes((string)P_1));
			MemoryStream memoryStream = new MemoryStream();
			SymmetricAlgorithm symmetricAlgorithm = ob4vwKa7jM();
			symmetricAlgorithm.Key = key;
			symmetricAlgorithm.IV = iV;
			CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateEncryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(bytes, 0, bytes.Length);
			cryptoStream.Close();
			return Convert.ToBase64String(memoryStream.ToArray());
		}
	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate uint mPbIUOvLwDBpp9KjLTh(IntPtr classthis, IntPtr comp, IntPtr info, uint flags, IntPtr nativeEntry, ref uint nativeSizeOfCode);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate IntPtr rpvwlnvXsDG7PAlw31A();

	internal struct rKQSD7v6d6sT9CYm38x
	{
		internal bool qP5lgnwPwb;

		internal byte[] MumlBExyIn;
	}

	internal class CiFTbZvOFKsrZEgKjdg
	{
		private BinaryReader PFPl7Aeqt3;

		public CiFTbZvOFKsrZEgKjdg(Stream P_0)
		{
			PFPl7Aeqt3 = new BinaryReader(P_0);
		}

		[SpecialName]
		internal Stream KCFlcDdR6L()
		{
			return PFPl7Aeqt3.BaseStream;
		}

		internal byte[] fqNvQ4pwlw(int P_0)
		{
			return PFPl7Aeqt3.ReadBytes(P_0);
		}

		internal int XoqvG1hLYL(byte[] P_0, int P_1, int P_2)
		{
			return PFPl7Aeqt3.Read(P_0, P_1, P_2);
		}

		internal int EMBvJaBOcW()
		{
			return PFPl7Aeqt3.ReadInt32();
		}

		internal void y1AvFq2V3N()
		{
			PFPl7Aeqt3.Close();
		}
	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
	private delegate IntPtr ruNgT7vloWhqr93Dedx(IntPtr hModule, string lpName, uint lpType);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate IntPtr vo2bsnvWUEFURXFTUGS(IntPtr lpAddress, uint dwSize, uint flAllocationType, uint flProtect);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int avTLgWvPWZZR79IAZYu(IntPtr hProcess, IntPtr lpBaseAddress, [In][Out] byte[] buffer, uint size, out IntPtr lpNumberOfBytesWritten);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int jClFQlvSVeKpAYBQVFV(IntPtr lpAddress, int dwSize, int flNewProtect, ref int lpflOldProtect);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate IntPtr NbdNgHvzRSeWG1vWe3G(uint dwDesiredAccess, int bInheritHandle, uint dwProcessId);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int fQLGEJgAUgJnQ7JNrbI(IntPtr ptr);

	[Flags]
	private enum H01xEau0uLCHv5J6mL
	{

	}

	private static bool Ml6NQ8hvh;

	private static Dictionary<int, int> QJNtqGM79;

	private static List<string> OrXPEocyeD;

	private static List<int> DmQPb4uNjQ;

	private static bool CuFPTI3PTL;

	private static object sLqzNpj06;

	private static int QmnPjtnVcO;

	private static uint[] zGjGt0SoX;

	private static SortedList MicP0fXN6k;

	private static long X64PhyBm7L;

	private static long L0uPHLCHv5;

	private static bool k4eP35JHer;

	private static ruNgT7vloWhqr93Dedx fWcPfMUwGT;

	private static object POEPMqhECZ;

	private static IntPtr lwKPS8JtqG;

	private static avTLgWvPWZZR79IAZYu ej8PnO0kc5;

	private static bool vugij62nD;

	private static vo2bsnvWUEFURXFTUGS vGMP9YHOqj;

	private static int BRxPOQbVnX;

	private static int[] aKTPwj44Yv;

	private static bool Vgg6J6Ktx;

	private static object DXvPPkVJKD;

	internal static mPbIUOvLwDBpp9KjLTh z6mPxLPEi9;

	private static bool VItPeLWOtP;

	private static IntPtr tErP2PIYje;

	private static IntPtr m7UPVHHdo3;

	internal static mPbIUOvLwDBpp9KjLTh cspPDJRuSU;

	private static byte[] ULmPlyDu5j;

	private static jClFQlvSVeKpAYBQVFV IAIPKG8aAW;

	internal static Assembly liEFV4Ewy;

	internal static RSACryptoServiceProvider dPnvO8vvu;

	private static NbdNgHvzRSeWG1vWe3G DRLPdkFaRb;

	private static fQLGEJgAUgJnQ7JNrbI u55PkS47OC;

	private static byte[] hYOPyTpkaC;

	internal static Hashtable U1lP8Be5s6;

	private static int eRsPXTKuMd;

	private static IntPtr VlWPJj7bc7;

	private static int bcEPW1F39N;

	[wQGPCtvvYWdV6atkYgG(typeof(wQGPCtvvYWdV6atkYgG.JncxD3vgVddAOVVyYCn<object>[]))]
	private static bool firstrundone;

	private static int xCZPA401xE;

	static DxbEHgMG8cqVmv7r6Hn()
	{
		vugij62nD = false;
		liEFV4Ewy = Type.GetTypeFromHandle(nNmijNgoAPR9SEgQ35W.RchwJEh9aPy(33555991)).Assembly;
		zGjGt0SoX = new uint[64]
		{
			3614090360u, 3905402710u, 606105819u, 3250441966u, 4118548399u, 1200080426u, 2821735955u, 4249261313u, 1770035416u, 2336552879u,
			4294925233u, 2304563134u, 1804603682u, 4254626195u, 2792965006u, 1236535329u, 4129170786u, 3225465664u, 643717713u, 3921069994u,
			3593408605u, 38016083u, 3634488961u, 3889429448u, 568446438u, 3275163606u, 4107603335u, 1163531501u, 2850285829u, 4243563512u,
			1735328473u, 2368359562u, 4294588738u, 2272392833u, 1839030562u, 4259657740u, 2763975236u, 1272893353u, 4139469664u, 3200236656u,
			681279174u, 3936430074u, 3572445317u, 76029189u, 3654602809u, 3873151461u, 530742520u, 3299628645u, 4096336452u, 1126891415u,
			2878612391u, 4237533241u, 1700485571u, 2399980690u, 4293915773u, 2240044497u, 1873313359u, 4264355552u, 2734768916u, 1309151649u,
			4149444226u, 3174756917u, 718787259u, 3951481745u
		};
		Vgg6J6Ktx = false;
		Ml6NQ8hvh = false;
		dPnvO8vvu = null;
		QJNtqGM79 = null;
		sLqzNpj06 = new object();
		bcEPW1F39N = 0;
		DXvPPkVJKD = new object();
		OrXPEocyeD = null;
		DmQPb4uNjQ = null;
		ULmPlyDu5j = new byte[0];
		hYOPyTpkaC = new byte[0];
		lwKPS8JtqG = IntPtr.Zero;
		m7UPVHHdo3 = IntPtr.Zero;
		POEPMqhECZ = new string[0];
		aKTPwj44Yv = new int[0];
		eRsPXTKuMd = 1;
		VItPeLWOtP = false;
		MicP0fXN6k = new SortedList();
		xCZPA401xE = 0;
		L0uPHLCHv5 = 0L;
		z6mPxLPEi9 = null;
		cspPDJRuSU = null;
		X64PhyBm7L = 0L;
		QmnPjtnVcO = 0;
		k4eP35JHer = false;
		CuFPTI3PTL = false;
		BRxPOQbVnX = 0;
		tErP2PIYje = IntPtr.Zero;
		firstrundone = false;
		U1lP8Be5s6 = new Hashtable();
		fWcPfMUwGT = null;
		vGMP9YHOqj = null;
		ej8PnO0kc5 = null;
		IAIPKG8aAW = null;
		DRLPdkFaRb = null;
		u55PkS47OC = null;
		VlWPJj7bc7 = IntPtr.Zero;
		try
		{
			RSACryptoServiceProvider.UseMachineKeyStore = true;
		}
		catch
		{
		}
	}

	private void bgswJ03uf7s()
	{
	}

	internal static byte[] wsnMF1Ulgd(object P_0)
	{
		uint[] array = new uint[16];
		uint num = (uint)((448 - ((Array)P_0).Length * 8 % 512 + 512) % 512);
		if (num == 0)
		{
			num = 512u;
		}
		uint num2 = (uint)(((Array)P_0).Length + num / 8 + 8);
		ulong num3 = (ulong)((Array)P_0).Length * 8uL;
		byte[] array2 = new byte[num2];
		for (int i = 0; i < ((Array)P_0).Length; i++)
		{
			array2[i] = ((byte[])P_0)[i];
		}
		array2[((Array)P_0).Length] |= 128;
		for (int num4 = 8; num4 > 0; num4--)
		{
			array2[num2 - num4] = (byte)((num3 >> (8 - num4) * 8) & 0xFF);
		}
		uint num5 = (uint)(array2.Length * 8) / 32u;
		uint num6 = 1732584193u;
		uint num7 = 4023233417u;
		uint num8 = 2562383102u;
		uint num9 = 271733878u;
		for (uint num10 = 0u; num10 < num5 / 16; num10++)
		{
			uint num11 = num10 << 6;
			for (uint num12 = 0u; num12 < 61; num12 += 4)
			{
				array[num12 >> 2] = (uint)((array2[num11 + (num12 + 3)] << 24) | (array2[num11 + (num12 + 2)] << 16) | (array2[num11 + (num12 + 1)] << 8) | array2[num11 + num12]);
			}
			uint num13 = num6;
			uint num14 = num7;
			uint num15 = num8;
			uint num16 = num9;
			gkqMlb8rDM(ref num6, num7, num8, num9, 0u, 7, 1u, array);
			gkqMlb8rDM(ref num9, num6, num7, num8, 1u, 12, 2u, array);
			gkqMlb8rDM(ref num8, num9, num6, num7, 2u, 17, 3u, array);
			gkqMlb8rDM(ref num7, num8, num9, num6, 3u, 22, 4u, array);
			gkqMlb8rDM(ref num6, num7, num8, num9, 4u, 7, 5u, array);
			gkqMlb8rDM(ref num9, num6, num7, num8, 5u, 12, 6u, array);
			gkqMlb8rDM(ref num8, num9, num6, num7, 6u, 17, 7u, array);
			gkqMlb8rDM(ref num7, num8, num9, num6, 7u, 22, 8u, array);
			gkqMlb8rDM(ref num6, num7, num8, num9, 8u, 7, 9u, array);
			gkqMlb8rDM(ref num9, num6, num7, num8, 9u, 12, 10u, array);
			gkqMlb8rDM(ref num8, num9, num6, num7, 10u, 17, 11u, array);
			gkqMlb8rDM(ref num7, num8, num9, num6, 11u, 22, 12u, array);
			gkqMlb8rDM(ref num6, num7, num8, num9, 12u, 7, 13u, array);
			gkqMlb8rDM(ref num9, num6, num7, num8, 13u, 12, 14u, array);
			gkqMlb8rDM(ref num8, num9, num6, num7, 14u, 17, 15u, array);
			gkqMlb8rDM(ref num7, num8, num9, num6, 15u, 22, 16u, array);
			gQpMWnKXnj(ref num6, num7, num8, num9, 1u, 5, 17u, array);
			gQpMWnKXnj(ref num9, num6, num7, num8, 6u, 9, 18u, array);
			gQpMWnKXnj(ref num8, num9, num6, num7, 11u, 14, 19u, array);
			gQpMWnKXnj(ref num7, num8, num9, num6, 0u, 20, 20u, array);
			gQpMWnKXnj(ref num6, num7, num8, num9, 5u, 5, 21u, array);
			gQpMWnKXnj(ref num9, num6, num7, num8, 10u, 9, 22u, array);
			gQpMWnKXnj(ref num8, num9, num6, num7, 15u, 14, 23u, array);
			gQpMWnKXnj(ref num7, num8, num9, num6, 4u, 20, 24u, array);
			gQpMWnKXnj(ref num6, num7, num8, num9, 9u, 5, 25u, array);
			gQpMWnKXnj(ref num9, num6, num7, num8, 14u, 9, 26u, array);
			gQpMWnKXnj(ref num8, num9, num6, num7, 3u, 14, 27u, array);
			gQpMWnKXnj(ref num7, num8, num9, num6, 8u, 20, 28u, array);
			gQpMWnKXnj(ref num6, num7, num8, num9, 13u, 5, 29u, array);
			gQpMWnKXnj(ref num9, num6, num7, num8, 2u, 9, 30u, array);
			gQpMWnKXnj(ref num8, num9, num6, num7, 7u, 14, 31u, array);
			gQpMWnKXnj(ref num7, num8, num9, num6, 12u, 20, 32u, array);
			jKQMPue5m5(ref num6, num7, num8, num9, 5u, 4, 33u, array);
			jKQMPue5m5(ref num9, num6, num7, num8, 8u, 11, 34u, array);
			jKQMPue5m5(ref num8, num9, num6, num7, 11u, 16, 35u, array);
			jKQMPue5m5(ref num7, num8, num9, num6, 14u, 23, 36u, array);
			jKQMPue5m5(ref num6, num7, num8, num9, 1u, 4, 37u, array);
			jKQMPue5m5(ref num9, num6, num7, num8, 4u, 11, 38u, array);
			jKQMPue5m5(ref num8, num9, num6, num7, 7u, 16, 39u, array);
			jKQMPue5m5(ref num7, num8, num9, num6, 10u, 23, 40u, array);
			jKQMPue5m5(ref num6, num7, num8, num9, 13u, 4, 41u, array);
			jKQMPue5m5(ref num9, num6, num7, num8, 0u, 11, 42u, array);
			jKQMPue5m5(ref num8, num9, num6, num7, 3u, 16, 43u, array);
			jKQMPue5m5(ref num7, num8, num9, num6, 6u, 23, 44u, array);
			jKQMPue5m5(ref num6, num7, num8, num9, 9u, 4, 45u, array);
			jKQMPue5m5(ref num9, num6, num7, num8, 12u, 11, 46u, array);
			jKQMPue5m5(ref num8, num9, num6, num7, 15u, 16, 47u, array);
			jKQMPue5m5(ref num7, num8, num9, num6, 2u, 23, 48u, array);
			zEWMSxTbxM(ref num6, num7, num8, num9, 0u, 6, 49u, array);
			zEWMSxTbxM(ref num9, num6, num7, num8, 7u, 10, 50u, array);
			zEWMSxTbxM(ref num8, num9, num6, num7, 14u, 15, 51u, array);
			zEWMSxTbxM(ref num7, num8, num9, num6, 5u, 21, 52u, array);
			zEWMSxTbxM(ref num6, num7, num8, num9, 12u, 6, 53u, array);
			zEWMSxTbxM(ref num9, num6, num7, num8, 3u, 10, 54u, array);
			zEWMSxTbxM(ref num8, num9, num6, num7, 10u, 15, 55u, array);
			zEWMSxTbxM(ref num7, num8, num9, num6, 1u, 21, 56u, array);
			zEWMSxTbxM(ref num6, num7, num8, num9, 8u, 6, 57u, array);
			zEWMSxTbxM(ref num9, num6, num7, num8, 15u, 10, 58u, array);
			zEWMSxTbxM(ref num8, num9, num6, num7, 6u, 15, 59u, array);
			zEWMSxTbxM(ref num7, num8, num9, num6, 13u, 21, 60u, array);
			zEWMSxTbxM(ref num6, num7, num8, num9, 4u, 6, 61u, array);
			zEWMSxTbxM(ref num9, num6, num7, num8, 11u, 10, 62u, array);
			zEWMSxTbxM(ref num8, num9, num6, num7, 2u, 15, 63u, array);
			zEWMSxTbxM(ref num7, num8, num9, num6, 9u, 21, 64u, array);
			num6 += num13;
			num7 += num14;
			num8 += num15;
			num9 += num16;
		}
		byte[] array3 = new byte[16];
		Array.Copy(BitConverter.GetBytes(num6), 0, array3, 0, 4);
		Array.Copy(BitConverter.GetBytes(num7), 0, array3, 4, 4);
		Array.Copy(BitConverter.GetBytes(num8), 0, array3, 8, 4);
		Array.Copy(BitConverter.GetBytes(num9), 0, array3, 12, 4);
		return array3;
	}

	private static void gkqMlb8rDM(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, object P_7)
	{
		P_0 = P_1 + FNmMzIf4oq(P_0 + ((P_1 & P_2) | (~P_1 & P_3)) + ((uint[])P_7)[P_4] + zGjGt0SoX[P_6 - 1], P_5);
	}

	private static void gQpMWnKXnj(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, object P_7)
	{
		P_0 = P_1 + FNmMzIf4oq(P_0 + ((P_1 & P_3) | (P_2 & ~P_3)) + ((uint[])P_7)[P_4] + zGjGt0SoX[P_6 - 1], P_5);
	}

	private static void jKQMPue5m5(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, object P_7)
	{
		P_0 = P_1 + FNmMzIf4oq(P_0 + (P_1 ^ P_2 ^ P_3) + ((uint[])P_7)[P_4] + zGjGt0SoX[P_6 - 1], P_5);
	}

	private static void zEWMSxTbxM(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, object P_7)
	{
		P_0 = P_1 + FNmMzIf4oq(P_0 + (P_2 ^ (P_1 | ~P_3)) + ((uint[])P_7)[P_4] + zGjGt0SoX[P_6 - 1], P_5);
	}

	private static uint FNmMzIf4oq(uint P_0, ushort P_1)
	{
		return (P_0 >> 32 - P_1) | (P_0 << (int)P_1);
	}

	internal static bool OQ9vAvejlk()
	{
		if (!Vgg6J6Ktx)
		{
			nj3vo4GaGr();
			Vgg6J6Ktx = true;
		}
		return Ml6NQ8hvh;
	}

	internal DxbEHgMG8cqVmv7r6Hn()
	{
	}

	private void NFovTInMY9(byte[] P_0, byte[] P_1, byte[] P_2)
	{
		int num = P_2.Length % 4;
		int num2 = P_2.Length / 4;
		byte[] array = new byte[P_2.Length];
		int num3 = P_0.Length / 4;
		uint num4 = 0u;
		uint num5 = 0u;
		uint num6 = 0u;
		if (num > 0)
		{
			num2++;
		}
		uint num7 = 0u;
		for (int i = 0; i < num2; i++)
		{
			int num8 = i % num3;
			int num9 = i * 4;
			num7 = (uint)(num8 * 4);
			num5 = (uint)((P_0[num7 + 3] << 24) | (P_0[num7 + 2] << 16) | (P_0[num7 + 1] << 8) | P_0[num7]);
			uint num10 = 255u;
			int num11 = 0;
			if (i == num2 - 1 && num > 0)
			{
				num6 = 0u;
				num4 += num5;
				for (int j = 0; j < num; j++)
				{
					if (j > 0)
					{
						num6 <<= 8;
					}
					num6 |= P_2[^(1 + j)];
				}
			}
			else
			{
				num4 += num5;
				num7 = (uint)num9;
				num6 = (uint)((P_2[num7 + 3] << 24) | (P_2[num7 + 2] << 16) | (P_2[num7 + 1] << 8) | P_2[num7]);
			}
			uint num12 = num4;
			num4 = 0u;
			uint num13 = 1104822335u;
			uint num14 = 350444761u;
			uint num15 = num12;
			uint num16 = 1883955988u;
			uint num17 = 2111898131u;
			num15 = 762473 * (num15 & 0xFFF) + (num15 >> 12);
			num14 = 581187 * (num14 & 0xFFF) + (num14 >> 12);
			num13 = 9034 * num13 + num16;
			uint num18 = num16 & 0x55555555;
			uint num19 = num16 & 0xAAAAAAAAu;
			num18 = ((num18 >> 1) | (num19 << 1)) ^ num13;
			num16 = (num16 << 5) | (num16 >> 27);
			num16 = 1942 * (num16 & 0x1FFFFF) + (num16 >> 21);
			num13 = 322 * (num13 & 0x1FFFFF) - (num13 >> 21);
			num14 = 15823 * num14 - num15;
			num18 = ((num15 << 13) | (num15 >> 19)) + num14;
			num19 = num18 & 0xFF00FF;
			num18 &= 0xFF00FF00u;
			num15 = (num18 >> 8) | (num19 << 8);
			num17 ^= num14;
			num15 ^= num15 << 13;
			num15 += num13;
			num15 ^= num15 >> 3;
			num15 += num15;
			num15 ^= num15 << 17;
			num15 += num17;
			num15 = (((num13 << 19) - num16) ^ num15) - num15;
			num4 = num12 + (uint)(double)num15;
			if (i == num2 - 1 && num > 0)
			{
				uint num20 = num4 ^ num6;
				for (int k = 0; k < num; k++)
				{
					if (k > 0)
					{
						num10 <<= 8;
						num11 += 8;
					}
					array[num9 + k] = (byte)((num20 & num10) >> num11);
				}
			}
			else
			{
				uint num21 = num4 ^ num6;
				array[num9] = (byte)(num21 & 0xFF);
				array[num9 + 1] = (byte)((num21 & 0xFF00) >> 8);
				array[num9 + 2] = (byte)((num21 & 0xFF0000) >> 16);
				array[num9 + 3] = (byte)((num21 & 0xFF000000u) >> 24);
			}
		}
		ULmPlyDu5j = array;
	}

	internal static SymmetricAlgorithm ob4vwKa7jM()
	{
		SymmetricAlgorithm symmetricAlgorithm = null;
		if (OQ9vAvejlk())
		{
			return new AesCryptoServiceProvider();
		}
		try
		{
			return new RijndaelManaged();
		}
		catch
		{
			try
			{
				return (SymmetricAlgorithm)Activator.CreateInstance("System.Core, Version=3.5.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.Security.Cryptography.AesCryptoServiceProvider").Unwrap();
			}
			catch
			{
				return (SymmetricAlgorithm)Activator.CreateInstance("System.Core, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.Security.Cryptography.AesCryptoServiceProvider").Unwrap();
			}
		}
	}

	internal static void nj3vo4GaGr()
	{
		try
		{
			new MD5CryptoServiceProvider();
		}
		catch
		{
			Ml6NQ8hvh = true;
			return;
		}
		try
		{
			Ml6NQ8hvh = CryptoConfig.AllowOnlyFipsAlgorithms;
		}
		catch
		{
		}
	}

	internal static byte[] NDZvI70lMd(object P_0)
	{
		if (!OQ9vAvejlk())
		{
			return new MD5CryptoServiceProvider().ComputeHash((byte[])P_0);
		}
		return wsnMF1Ulgd(P_0);
	}

	internal static void O2Vvh1b33s(object P_0, object P_1, uint P_2, object P_3)
	{
		while (P_2 != 0)
		{
			int num = ((P_2 > (uint)((Array)P_3).Length) ? ((Array)P_3).Length : ((int)P_2));
			((Stream)P_1).Read((byte[])P_3, 0, num);
			mIsv9iP1Bg(P_0, P_3, 0, num);
			P_2 -= (uint)num;
		}
	}

	internal static void mIsv9iP1Bg(object P_0, object P_1, int P_2, int P_3)
	{
		((HashAlgorithm)P_0).TransformBlock((byte[])P_1, P_2, P_3, (byte[])P_1, P_2);
	}

	internal static uint wh3vjftQjR(uint P_0, int P_1, long P_2, object P_3)
	{
		for (int i = 0; i < P_1; i++)
		{
			((BinaryReader)P_3).BaseStream.Position = P_2 + (i * 40 + 8);
			uint num = ((BinaryReader)P_3).ReadUInt32();
			uint num2 = ((BinaryReader)P_3).ReadUInt32();
			((BinaryReader)P_3).ReadUInt32();
			uint num3 = ((BinaryReader)P_3).ReadUInt32();
			if (num2 <= P_0 && P_0 < num2 + num)
			{
				return num3 + P_0 - num2;
			}
		}
		return 0u;
	}

	internal static void NGdv5FppBs()
	{
		int num = 4;
		string text2 = default;
		uint num31 = default;
		HashAlgorithm hashAlgorithm = default;
		uint num32 = default;
		byte[] array6 = default;
		uint num29 = default;
		byte[] array7 = default;
		BinaryReader binaryReader = default;
		uint num28 = default;
		int num35 = default;
		bool flag = default;
		string text = default;
		long num26 = default;
		uint num30 = default;
		long num27 = default;
		long num23 = default;
		long num33 = default;
		int num24 = default;
		uint num34 = default;
		long num25 = default;
		int num38 = default;
		int num16 = default;
		int num18 = default;
		int num9 = default;
		int num11 = default;
		int num5 = default;
		int num7 = default;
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
						if (num2 != 26)
						{
							if (num2 == 1007)
							{
								goto end_IL_000d;
							}
							goto case 15;
						}
						return;
					case 10:
						text2 = (string)gNK3TFTAxNSmwwNFHLJ2(c4WAiDTAZhUZMxkO7WDw(typeof(DxbEHgMG8cqVmv7r6Hn).TypeHandle).Assembly);
						num3 = 8;
						continue;
					case 17:
						return;
					case 7:
						try
						{
							FileStream fileStream = new FileStream(text2, FileMode.Open, FileAccess.Read, FileShare.Read);
							int num19 = 23;
							while (true)
							{
								IL_00c5:
								int num20 = num19;
								while (true)
								{
									IL_00c9:
									int num21 = num20;
									while (true)
									{
										switch (num21)
										{
										default:
											if (num20 != 51)
											{
												if (num20 == 1031)
												{
													goto IL_00c9;
												}
												goto case 17;
											}
											goto case 31;
										case 39:
											rfJJnuTA3lNZP4PCeSfp(fileStream, num31 + 32);
											num21 = 24;
											continue;
										case 12:
											JROZpXTAYiv1u1lJWkJ5(hashAlgorithm, fileStream, num32, array6);
											num21 = 17;
											continue;
										case 30:
											rfJJnuTA3lNZP4PCeSfp(fileStream, q1Q1rXTAfdHExm8MspxP(fileStream) + num29);
											num21 = 31;
											continue;
										case 29:
											array7 = (byte[])Q6BMecTAvJAde7nN8Eor(binaryReader, (int)num28);
											num21 = 27;
											if (bSBpJATAHuf5tmCS6Ya1() != null)
											{
												num21 = 35;
											}
											continue;
										case 15:
											num35 = 0;
											num21 = 9;
											if (bSBpJATAHuf5tmCS6Ya1() == null)
											{
												num21 = 0;
											}
											continue;
										case 32:
											flag = !kpH6KVTA8kC4EdWF8s93(dPnvO8vvu, dVyv4ETAdXrnHc3UnJrn(hashAlgorithm), text, array7);
											num21 = 0;
											if (bSBpJATAHuf5tmCS6Ya1() == null)
											{
												num21 = 20;
											}
											continue;
										case 1:
											num26 = q1Q1rXTAfdHExm8MspxP(fileStream);
											num21 = 21;
											continue;
										case 42:
											JROZpXTAYiv1u1lJWkJ5(hashAlgorithm, fileStream, 152u, array6);
											num21 = 5;
											continue;
										case 10:
											if (num29 < num30)
											{
												num21 = 10;
												if (uDLGZ4TA5oyEABjWZ3XJ())
												{
													num21 = 3;
												}
												continue;
											}
											goto case 34;
										case 23:
											binaryReader = new BinaryReader(fileStream);
											num19 = 11;
											break;
										case 16:
											if (num26 < num27)
											{
												num21 = 18;
												if (!uDLGZ4TA5oyEABjWZ3XJ())
												{
													num21 = 5;
												}
												continue;
											}
											goto case 2;
										case 2:
										case 8:
											if (num26 < num27)
											{
												num21 = 41;
												if (bSBpJATAHuf5tmCS6Ya1() == null)
												{
													num21 = 25;
												}
												continue;
											}
											goto case 9;
										case 38:
											rfJJnuTA3lNZP4PCeSfp(fileStream, num23 + num35 * 40 + 16);
											num21 = 28;
											continue;
										case 17:
											num30 -= num32;
											num21 = 5;
											if (bSBpJATAHuf5tmCS6Ya1() == null)
											{
												num21 = 37;
											}
											continue;
										case 11:
											array6 = new byte[65536];
											num21 = 50;
											if (uDLGZ4TA5oyEABjWZ3XJ())
											{
												num21 = 42;
											}
											continue;
										case 24:
										{
											uint num36 = aHjh6lTAsH0hy5dWGVtE(binaryReader);
											num28 = aHjh6lTAsH0hy5dWGVtE(binaryReader);
											num33 = KFpYhxTAaRNM19rXIZxL(num36, num24, num23, binaryReader);
											num21 = 43;
											if (!uDLGZ4TA5oyEABjWZ3XJ())
											{
												num21 = 25;
											}
											continue;
										}
										case 27:
											NTlA8OTAgyvUKWBaDhv3(array7);
											num21 = 32;
											continue;
										case 4:
										case 41:
											rfJJnuTA3lNZP4PCeSfp(fileStream, 376L);
											num21 = 14;
											continue;
										case 26:
											rfJJnuTA3lNZP4PCeSfp(fileStream, num33);
											num21 = 29;
											continue;
										case 28:
											num30 = aHjh6lTAsH0hy5dWGVtE(binaryReader);
											num21 = 33;
											continue;
										case 9:
											JROZpXTAYiv1u1lJWkJ5(hashAlgorithm, fileStream, num30, array6);
											num21 = 16;
											if (bSBpJATAHuf5tmCS6Ya1() == null)
											{
												num21 = 36;
											}
											continue;
										case 31:
										case 37:
											if (num30 == 0)
											{
												num21 = 34;
												continue;
											}
											goto case 1;
										case 7:
											rfJJnuTA3lNZP4PCeSfp(fileStream, 360L);
											num21 = 22;
											if (bSBpJATAHuf5tmCS6Ya1() == null)
											{
												num21 = 13;
											}
											continue;
										case 18:
											num29 = (uint)(num27 - num26);
											num21 = 10;
											continue;
										case 34:
										case 36:
											num35++;
											num19 = 40;
											break;
										case 0:
										case 40:
											if (num35 >= num24)
											{
												num21 = 39;
												if (bSBpJATAHuf5tmCS6Ya1() == null)
												{
													num21 = 35;
												}
												continue;
											}
											goto case 38;
										case 33:
											num34 = aHjh6lTAsH0hy5dWGVtE(binaryReader);
											num21 = 22;
											continue;
										case 22:
											rfJJnuTA3lNZP4PCeSfp(fileStream, num34);
											num19 = 51;
											break;
										case 35:
											mcYBSrTAMsP4RbtPedy4(hashAlgorithm, new byte[0], 0, 0);
											num21 = 26;
											continue;
										case 19:
										case 25:
											num32 = (uint)yIwFnsTAeoBsvJxxnohl(num33 - num26, num30);
											num21 = 12;
											if (bSBpJATAHuf5tmCS6Ya1() != null)
											{
												num21 = 32;
											}
											continue;
										case 3:
											num30 -= num29;
											num21 = 15;
											if (bSBpJATAHuf5tmCS6Ya1() == null)
											{
												num21 = 30;
											}
											continue;
										case 43:
											num27 = num33 + num28;
											num21 = 6;
											continue;
										case 21:
											if (num33 > num26)
											{
												num21 = 42;
												if (bSBpJATAHuf5tmCS6Ya1() == null)
												{
													num21 = 8;
												}
												continue;
											}
											goto case 16;
										case 13:
										case 14:
											num31 = KFpYhxTAaRNM19rXIZxL(aHjh6lTAsH0hy5dWGVtE(binaryReader), num24, num23, binaryReader);
											num21 = 23;
											if (bSBpJATAHuf5tmCS6Ya1() == null)
											{
												num21 = 39;
											}
											continue;
										case 6:
											rfJJnuTA3lNZP4PCeSfp(fileStream, num25);
											num21 = 15;
											if (!uDLGZ4TA5oyEABjWZ3XJ())
											{
												num21 = 40;
											}
											continue;
										case 5:
										{
											bool flag2 = Y0Ele4TAmLVodm44Ek9f(binaryReader) != 523;
											int num22 = (flag2 ? 96 : 112);
											rfJJnuTA3lNZP4PCeSfp(fileStream, 152L);
											tC1bysTAtSGHNIUgceHL(fileStream, array6, 0, num22);
											array6[64] = 0;
											array6[65] = 0;
											array6[66] = 0;
											array6[67] = 0;
											L9hsDhTAqJr8683ZQOcG(hashAlgorithm, array6, 0, num22);
											tC1bysTAtSGHNIUgceHL(fileStream, array6, 0, 128);
											array6[32] = 0;
											array6[33] = 0;
											array6[34] = 0;
											array6[35] = 0;
											array6[36] = 0;
											array6[37] = 0;
											array6[38] = 0;
											array6[39] = 0;
											L9hsDhTAqJr8683ZQOcG(hashAlgorithm, array6, 0, 128);
											num23 = q1Q1rXTAfdHExm8MspxP(fileStream);
											rfJJnuTA3lNZP4PCeSfp(fileStream, 134L);
											num24 = Y0Ele4TAmLVodm44Ek9f(binaryReader);
											rfJJnuTA3lNZP4PCeSfp(fileStream, num23);
											JROZpXTAYiv1u1lJWkJ5(hashAlgorithm, fileStream, (uint)(num24 * 40), array6);
											num25 = q1Q1rXTAfdHExm8MspxP(fileStream);
											if (!flag2)
											{
												num21 = 41;
												continue;
											}
											goto case 7;
										}
										case 20:
											goto end_IL_00cd;
										}
										goto IL_00c5;
										continue;
										end_IL_00cd:
										break;
									}
									break;
								}
								break;
							}
						}
						catch
						{
							int num37 = 0;
							if (bSBpJATAHuf5tmCS6Ya1() != null)
							{
								num37 = 0;
							}
							while (true)
							{
								switch (num37)
								{
								default:
									if (num38 == 989)
									{
										num37 = num38;
										continue;
									}
									break;
								case 0:
									break;
								case 1:
									goto end_IL_0786;
								}
								flag = true;
								num37 = 2;
								if (bSBpJATAHuf5tmCS6Ya1() == null)
								{
									num37 = 1;
								}
								continue;
								end_IL_0786:
								break;
							}
						}
						goto case 15;
					case 13:
						throw new Exception((string)FQ0liPTA6bYXE3Gsqhuj(uBfZ3DTAX3ykOeqNCqY7(qx5Z2aTALX0fuYGcxtnk(c4WAiDTAZhUZMxkO7WDw(typeof(DxbEHgMG8cqVmv7r6Hn).TypeHandle).Assembly)), " is tampered."));
					case 5:
						flag = false;
						num3 = 17;
						if (!uDLGZ4TA5oyEABjWZ3XJ())
						{
							num3 = 13;
						}
						continue;
					case 9:
						flag = false;
						num3 = 12;
						continue;
					case 19:
						wn1M4ETA1lDN8QylUYLx(true);
						num3 = 17;
						if (uDLGZ4TA5oyEABjWZ3XJ())
						{
							num3 = 16;
						}
						continue;
					case 15:
						num3 = 6;
						if (!uDLGZ4TA5oyEABjWZ3XJ())
						{
							num3 = 11;
						}
						continue;
					case 16:
						dPnvO8vvu = new RSACryptoServiceProvider();
						num3 = 7;
						if (bSBpJATAHuf5tmCS6Ya1() == null)
						{
							num3 = 10;
						}
						continue;
					case 14:
						if (!flag)
						{
							num3 = 0;
							if (bSBpJATAHuf5tmCS6Ya1() != null)
							{
								num3 = 12;
							}
							continue;
						}
						goto case 2;
					case 12:
						try
						{
							CiFTbZvOFKsrZEgKjdg ciFTbZvOFKsrZEgKjdg = new CiFTbZvOFKsrZEgKjdg((Stream)MRZcdJTAr82SueQFX8QF(liEFV4Ewy, "Cf0rdwh3XRgDiHTHlY.Mf8L3m9Yow1AttJmrG"));
							rfJJnuTA3lNZP4PCeSfp(OWplklTAkUVaO4FlDIjC(ciFTbZvOFKsrZEgKjdg), 0L);
							byte[] array = (byte[])Vrjm4LTACw8jIWpcGEhI(ciFTbZvOFKsrZEgKjdg, (int)hVF0r8TAu6aIMhWbob3L(OWplklTAkUVaO4FlDIjC(ciFTbZvOFKsrZEgKjdg)));
							byte[] array2 = new byte[32];
							int num12 = 124 + 31;
							array2[0] = (byte)num12;
							array2[0] = 136;
							num12 = 218 - 72;
							array2[0] = (byte)num12;
							array2[0] = 0;
							num12 = 6 + 64;
							array2[1] = (byte)num12;
							array2[1] = 216;
							num12 = 169 - 56;
							array2[1] = (byte)num12;
							array2[1] = 139;
							num12 = 80 + 85;
							array2[2] = (byte)num12;
							int num13 = 54 + 124;
							array2[2] = (byte)num13;
							num13 = 133 - 86;
							array2[2] = (byte)num13;
							array2[3] = 99;
							array2[3] = 158;
							num12 = 146 - 54;
							array2[3] = (byte)num12;
							array2[4] = 148;
							array2[4] = 7;
							num13 = 87 + 45;
							array2[4] = (byte)num13;
							num13 = 41 + 44;
							array2[4] = (byte)num13;
							array2[4] = 23;
							array2[4] = 221;
							num12 = 226 - 75;
							array2[5] = (byte)num12;
							num12 = 170 - 56;
							array2[5] = (byte)num12;
							num13 = 126 + 35;
							array2[5] = (byte)num13;
							num12 = 176 - 58;
							array2[6] = (byte)num12;
							num12 = 189 - 63;
							array2[6] = (byte)num12;
							num12 = 143 - 47;
							array2[6] = (byte)num12;
							array2[6] = 139;
							array2[6] = 241;
							num12 = 5 + 93;
							array2[7] = (byte)num12;
							array2[7] = 104;
							num13 = 144 - 48;
							array2[7] = (byte)num13;
							array2[7] = 122;
							array2[8] = 154;
							num12 = 89 + 32;
							array2[8] = (byte)num12;
							num13 = 123 + 48;
							array2[8] = (byte)num13;
							num12 = 0 + 44;
							array2[8] = (byte)num12;
							num12 = 201 - 67;
							array2[8] = (byte)num12;
							array2[8] = 33;
							array2[9] = 173;
							num13 = 32 + 35;
							array2[9] = (byte)num13;
							num12 = 178 - 59;
							array2[9] = (byte)num12;
							array2[9] = 252;
							num12 = 217 - 72;
							array2[10] = (byte)num12;
							array2[10] = 146;
							array2[10] = 107;
							num13 = 110 + 37;
							array2[10] = (byte)num13;
							array2[11] = 123;
							array2[11] = 88;
							array2[11] = 64;
							array2[11] = 121;
							array2[12] = 178;
							num12 = 239 - 79;
							array2[12] = (byte)num12;
							num12 = 50 + 79;
							array2[12] = (byte)num12;
							array2[12] = 153;
							array2[12] = 171;
							num13 = 163 - 55;
							array2[12] = (byte)num13;
							array2[13] = 166;
							num13 = 194 - 64;
							array2[13] = (byte)num13;
							num13 = 211 + 14;
							array2[13] = (byte)num13;
							array2[14] = 28;
							array2[14] = 156;
							num12 = 13 + 122;
							array2[14] = (byte)num12;
							num13 = 156 - 52;
							array2[14] = (byte)num13;
							num13 = 110 + 91;
							array2[14] = (byte)num13;
							array2[14] = 143;
							array2[15] = 120;
							array2[15] = 153;
							array2[15] = 147;
							array2[15] = 92;
							array2[15] = 147;
							num13 = 149 + 0;
							array2[15] = (byte)num13;
							num13 = 157 - 52;
							array2[16] = (byte)num13;
							array2[16] = 159;
							num13 = 28 + 26;
							array2[16] = (byte)num13;
							array2[16] = 93;
							array2[16] = 144;
							array2[17] = 173;
							array2[17] = 172;
							num12 = 147 - 49;
							array2[17] = (byte)num12;
							array2[17] = 131;
							array2[17] = 170;
							num12 = 146 - 27;
							array2[17] = (byte)num12;
							array2[18] = 96;
							array2[18] = 128;
							array2[18] = 154;
							num13 = 104 + 120;
							array2[18] = (byte)num13;
							array2[18] = 8;
							array2[19] = 169;
							num13 = 207 - 69;
							array2[19] = (byte)num13;
							num13 = 26 + 120;
							array2[19] = (byte)num13;
							num13 = 86 + 1;
							array2[19] = (byte)num13;
							array2[19] = 103;
							array2[19] = 48;
							num12 = 165 - 55;
							array2[20] = (byte)num12;
							num13 = 63 + 120;
							array2[20] = (byte)num13;
							num13 = 62 + 88;
							array2[20] = (byte)num13;
							array2[20] = 37;
							array2[20] = 249;
							num13 = 237 - 79;
							array2[21] = (byte)num13;
							num12 = 133 - 44;
							array2[21] = (byte)num12;
							array2[21] = 209;
							array2[21] = 155;
							array2[21] = 146;
							num12 = 159 + 4;
							array2[21] = (byte)num12;
							array2[22] = 99;
							num13 = 66 + 30;
							array2[22] = (byte)num13;
							num12 = 198 - 66;
							array2[22] = (byte)num12;
							num13 = 38 + 112;
							array2[22] = (byte)num13;
							array2[23] = 43;
							num12 = 126 - 42;
							array2[23] = (byte)num12;
							num12 = 94 + 49;
							array2[23] = (byte)num12;
							num13 = 28 + 82;
							array2[23] = (byte)num13;
							array2[23] = 112;
							num13 = 129 - 39;
							array2[23] = (byte)num13;
							num12 = 33 + 83;
							array2[24] = (byte)num12;
							array2[24] = 111;
							array2[24] = 151;
							array2[24] = 164;
							num12 = 130 - 43;
							array2[24] = (byte)num12;
							num13 = 216 - 94;
							array2[24] = (byte)num13;
							array2[25] = 126;
							num12 = 19 + 90;
							array2[25] = (byte)num12;
							num13 = 113 + 31;
							array2[25] = (byte)num13;
							array2[25] = 60;
							array2[25] = 194;
							array2[25] = 56;
							array2[26] = 136;
							num13 = 10 + 121;
							array2[26] = (byte)num13;
							num13 = 217 - 72;
							array2[26] = (byte)num13;
							num12 = 118 + 43;
							array2[26] = (byte)num12;
							array2[27] = 104;
							array2[27] = 136;
							num13 = 202 - 67;
							array2[27] = (byte)num13;
							num12 = 140 + 100;
							array2[27] = (byte)num12;
							array2[28] = 46;
							array2[28] = 100;
							num13 = 56 + 48;
							array2[28] = (byte)num13;
							num12 = 66 + 82;
							array2[28] = (byte)num12;
							array2[29] = 85;
							num12 = 136 - 45;
							array2[29] = (byte)num12;
							array2[29] = 114;
							array2[29] = 132;
							array2[29] = 103;
							num12 = 233 - 118;
							array2[29] = (byte)num12;
							array2[30] = 198;
							num12 = 191 - 63;
							array2[30] = (byte)num12;
							num13 = 103 + 28;
							array2[30] = (byte)num13;
							num13 = 179 - 59;
							array2[30] = (byte)num13;
							array2[30] = 248;
							array2[31] = 127;
							num13 = 245 - 81;
							array2[31] = (byte)num13;
							num13 = 70 + 12;
							array2[31] = (byte)num13;
							array2[31] = 126;
							num12 = 155 - 51;
							array2[31] = (byte)num12;
							array2[31] = 206;
							byte[] array3 = array2;
							byte[] array4 = new byte[16];
							array4[0] = 108;
							array4[0] = 163;
							int num14 = 172 - 57;
							array4[0] = (byte)num14;
							num14 = 215 - 71;
							array4[0] = (byte)num14;
							array4[0] = 125;
							num14 = 150 - 122;
							array4[0] = (byte)num14;
							array4[1] = 126;
							array4[1] = 124;
							num14 = 19 + 33;
							array4[1] = (byte)num14;
							array4[1] = 95;
							num14 = 21 + 118;
							array4[2] = (byte)num14;
							array4[2] = 80;
							array4[2] = 158;
							num14 = 163 - 54;
							array4[2] = (byte)num14;
							array4[2] = 47;
							num14 = 254 - 84;
							array4[3] = (byte)num14;
							num14 = 98 + 101;
							array4[3] = (byte)num14;
							array4[3] = 55;
							array4[4] = 127;
							num14 = 55 + 73;
							array4[4] = (byte)num14;
							num14 = 242 - 122;
							array4[4] = (byte)num14;
							num14 = 76 + 66;
							array4[5] = (byte)num14;
							array4[5] = 39;
							num14 = 206 - 68;
							array4[5] = (byte)num14;
							num14 = 210 - 70;
							array4[5] = (byte)num14;
							num14 = 214 + 23;
							array4[5] = (byte)num14;
							num14 = 136 - 45;
							array4[6] = (byte)num14;
							array4[6] = 177;
							array4[6] = 113;
							num14 = 120 + 109;
							array4[7] = (byte)num14;
							array4[7] = 226;
							array4[7] = 138;
							array4[7] = 90;
							array4[7] = 112;
							num14 = 160 - 55;
							array4[7] = (byte)num14;
							array4[8] = 173;
							num14 = 29 + 118;
							array4[8] = (byte)num14;
							array4[8] = 122;
							num14 = 44 - 9;
							array4[8] = (byte)num14;
							num14 = 57 + 34;
							array4[9] = (byte)num14;
							array4[9] = 88;
							array4[9] = 126;
							array4[9] = 114;
							array4[9] = 110;
							num14 = 218 - 72;
							array4[10] = (byte)num14;
							num14 = 40 + 54;
							array4[10] = (byte)num14;
							num14 = 60 + 94;
							array4[10] = (byte)num14;
							array4[10] = 77;
							array4[11] = 160;
							num14 = 137 - 45;
							array4[11] = (byte)num14;
							array4[11] = 176;
							array4[12] = 115;
							array4[12] = 154;
							array4[12] = 132;
							num14 = 222 - 74;
							array4[12] = (byte)num14;
							array4[12] = 185;
							array4[13] = 118;
							array4[13] = 158;
							num14 = 100 + 7;
							array4[13] = (byte)num14;
							num14 = 213 + 6;
							array4[13] = (byte)num14;
							array4[14] = 120;
							num14 = 179 - 59;
							array4[14] = (byte)num14;
							num14 = 177 - 61;
							array4[14] = (byte)num14;
							num14 = 88 + 48;
							array4[15] = (byte)num14;
							array4[15] = 169;
							array4[15] = 139;
							array4[15] = 146;
							byte[] array5 = array4;
							object obj3 = VnNVDuTABVIl0hIJjhlo();
							v4wkMqTAbrrh3wgxHbIH(obj3, CipherMode.CBC);
							ICryptoTransform transform = (ICryptoTransform)mCVEc9TA2PyrHZvh6Cr6(obj3, array3, array5);
							Stream stream = (Stream)LEqqD7TAKq6U5ErCSCAq();
							CryptoStream cryptoStream = new CryptoStream(stream, transform, CryptoStreamMode.Write);
							lsnqGETApEhqxKVMJnFm(cryptoStream, array, 0, array.Length);
							t6hoB4TAVsy8SZqNIqwG(cryptoStream);
							inKSTyTAE38wPF7clnnx(dPnvO8vvu, x61fFYTAclXG8QYZTK5h(Mi0LFBTAn55wu7GUZYuC(), KxqCn7TA0yDfjQsCOpMG(stream)));
							pbq0HXTADDPirTHi5ckW(stream);
							pbq0HXTADDPirTHi5ckW(cryptoStream);
							TCT1j5TARUGj3O57KS8h(ciFTbZvOFKsrZEgKjdg);
							int num15 = 6;
							if (uDLGZ4TA5oyEABjWZ3XJ())
							{
								num15 = 0;
							}
							while (true)
							{
								switch (num15)
								{
								default:
									if (num16 == 988)
									{
										num15 = num16;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						catch
						{
							int num17 = 1;
							if (bSBpJATAHuf5tmCS6Ya1() != null)
							{
								num17 = 5;
							}
							while (true)
							{
								switch (num17)
								{
								default:
									if (num18 == 989)
									{
										num17 = num18;
										continue;
									}
									break;
								case 1:
									flag = true;
									num17 = 3;
									if (bSBpJATAHuf5tmCS6Ya1() == null)
									{
										num17 = 0;
									}
									continue;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 14;
					case 8:
						if (text2 != null)
						{
							num3 = 11;
							continue;
						}
						return;
					case 4:
						if (dPnvO8vvu != null)
						{
							return;
						}
						num3 = 3;
						continue;
					case 1:
						text = null;
						num3 = 18;
						continue;
					case 18:
						try
						{
							hashAlgorithm = (HashAlgorithm)I1g7vCTA7df5793rR3lL();
							int num8 = 0;
							if (bSBpJATAHuf5tmCS6Ya1() != null)
							{
								num8 = 5;
							}
							while (true)
							{
								switch (num8)
								{
								case 4:
									return;
								default:
									if (num9 == 992)
									{
										num8 = num9;
										continue;
									}
									break;
								case 0:
									text = (string)qQAjECTAy44nkpMj6CRM("SHA1");
									num8 = 5;
									if (bSBpJATAHuf5tmCS6Ya1() == null)
									{
										num8 = 3;
									}
									continue;
								case 2:
									goto end_IL_204b;
								case 3:
									break;
								case 1:
									goto end_IL_204b;
								}
								if (!kphTBdTAiiWqekljEsSG(text2))
								{
									return;
								}
								num8 = 2;
								continue;
								end_IL_204b:
								break;
							}
						}
						catch
						{
							int num10 = 0;
							if (bSBpJATAHuf5tmCS6Ya1() != null)
							{
								num10 = 4;
							}
							while (true)
							{
								switch (num10)
								{
								case 0:
									return;
								}
								if (num11 != 988)
								{
									return;
								}
								num10 = num11;
							}
						}
						goto case 9;
					case 6:
						try
						{
							if (binaryReader != null)
							{
								int num4 = 3;
								if (bSBpJATAHuf5tmCS6Ya1() == null)
								{
									num4 = 1;
								}
								while (true)
								{
									switch (num4)
									{
									default:
										if (num5 == 989)
										{
											num4 = num5;
											continue;
										}
										break;
									case 1:
										break;
									case 0:
										goto end_IL_2182;
									}
									WhGxKNTAUD4SpkC5vMli(binaryReader);
									num4 = 0;
									if (bSBpJATAHuf5tmCS6Ya1() != null)
									{
										num4 = 3;
									}
									continue;
									end_IL_2182:
									break;
								}
							}
						}
						catch
						{
							int num6 = 0;
							if (bSBpJATAHuf5tmCS6Ya1() == null)
							{
								num6 = 0;
							}
							while (true)
							{
								switch (num6)
								{
								default:
									if (num7 == 988)
									{
										num6 = num7;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 2;
					case 2:
						if (!flag)
						{
							num3 = 5;
							continue;
						}
						goto case 13;
					case 0:
						binaryReader = null;
						num3 = 7;
						if (bSBpJATAHuf5tmCS6Ya1() != null)
						{
							num3 = 20;
						}
						continue;
					case 11:
						break;
					case 3:
						dQhpacTANIOfVewFSMWx();
						num3 = 19;
						if (bSBpJATAHuf5tmCS6Ya1() != null)
						{
							num3 = 22;
						}
						continue;
					}
					if (ivmcj9TA49q0tfuUd5xq(text2) == 0)
					{
						goto end_IL_0009;
					}
					hashAlgorithm = null;
					num3 = 21;
					if (bSBpJATAHuf5tmCS6Ya1() == null)
					{
						num3 = 1;
					}
					continue;
					end_IL_000d:
					break;
				}
				continue;
				end_IL_0009:
				break;
			}
			num = 5;
			if (uDLGZ4TA5oyEABjWZ3XJ())
			{
				num = 26;
			}
		}
	}

	public static void O08vH4QS8N(RuntimeTypeHandle P_0)
	{
		try
		{
			Type typeFromHandle = Type.GetTypeFromHandle(P_0);
			if (QJNtqGM79 == null)
			{
				lock (sLqzNpj06)
				{
					Dictionary<int, int> dictionary = new Dictionary<int, int>();
					BinaryReader binaryReader = new BinaryReader(Type.GetTypeFromHandle(nNmijNgoAPR9SEgQ35W.RchwJEh9aPy(33555991)).Assembly.GetManifestResourceStream("FnBmIT1hiHVNB4ErMo.ejifhgZxiBVwGQJUtB"));
					binaryReader.BaseStream.Position = 0L;
					byte[] array = binaryReader.ReadBytes((int)binaryReader.BaseStream.Length);
					binaryReader.Close();
					if (array.Length != 0)
					{
						int num = array.Length % 4;
						int num2 = array.Length / 4;
						byte[] array2 = new byte[array.Length];
						uint num3 = 0u;
						uint num4 = 0u;
						if (num > 0)
						{
							num2++;
						}
						uint num5 = 0u;
						for (int i = 0; i < num2; i++)
						{
							int num6 = i * 4;
							uint num7 = 255u;
							int num8 = 0;
							if (i == num2 - 1 && num > 0)
							{
								num4 = 0u;
								for (int j = 0; j < num; j++)
								{
									if (j > 0)
									{
										num4 <<= 8;
									}
									num4 |= array[^(1 + j)];
								}
							}
							else
							{
								num5 = (uint)num6;
								num4 = (uint)((array[num5 + 3] << 24) | (array[num5 + 2] << 16) | (array[num5 + 1] << 8) | array[num5]);
							}
							num3 = num3;
							uint num9 = num3;
							uint num10 = num3;
							uint num11 = 1104822335u;
							uint num12 = 350444761u;
							uint num13 = num10;
							uint num14 = 1883955988u;
							uint num15 = 2111898131u;
							num13 = 762473 * (num13 & 0xFFF) + (num13 >> 12);
							num12 = 581187 * (num12 & 0xFFF) + (num12 >> 12);
							num11 = 9034 * num11 + num14;
							uint num16 = num14 & 0x55555555;
							uint num17 = num14 & 0xAAAAAAAAu;
							num16 = ((num16 >> 1) | (num17 << 1)) ^ num11;
							num14 = (num14 << 5) | (num14 >> 27);
							num14 = 1942 * (num14 & 0x1FFFFF) + (num14 >> 21);
							num11 = 322 * (num11 & 0x1FFFFF) - (num11 >> 21);
							num12 = 15823 * num12 - num13;
							num16 = ((num13 << 13) | (num13 >> 19)) + num12;
							num17 = num16 & 0xFF00FF;
							num16 &= 0xFF00FF00u;
							num13 = (num16 >> 8) | (num17 << 8);
							num15 ^= num12;
							num13 ^= num13 << 13;
							num13 += num11;
							num13 ^= num13 >> 3;
							num13 += num13;
							num13 ^= num13 << 17;
							num13 += num15;
							num13 = (((num11 << 19) - num14) ^ num13) - num13;
							num3 = num9 + (uint)(double)num13;
							if (i == num2 - 1 && num > 0)
							{
								uint num18 = num3 ^ num4;
								for (int k = 0; k < num; k++)
								{
									if (k > 0)
									{
										num7 <<= 8;
										num8 += 8;
									}
									array2[num6 + k] = (byte)((num18 & num7) >> num8);
								}
							}
							else
							{
								uint num19 = num3 ^ num4;
								array2[num6] = (byte)(num19 & 0xFF);
								array2[num6 + 1] = (byte)((num19 & 0xFF00) >> 8);
								array2[num6 + 2] = (byte)((num19 & 0xFF0000) >> 16);
								array2[num6 + 3] = (byte)((num19 & 0xFF000000u) >> 24);
							}
						}
						array = array2;
						array2 = null;
						int num20 = array.Length / 8;
						CiFTbZvOFKsrZEgKjdg ciFTbZvOFKsrZEgKjdg = new CiFTbZvOFKsrZEgKjdg(new MemoryStream(array));
						for (int l = 0; l < num20; l++)
						{
							int key = ciFTbZvOFKsrZEgKjdg.EMBvJaBOcW();
							int value = ciFTbZvOFKsrZEgKjdg.EMBvJaBOcW();
							dictionary.Add(key, value);
						}
						ciFTbZvOFKsrZEgKjdg.y1AvFq2V3N();
					}
					QJNtqGM79 = dictionary;
				}
			}
			FieldInfo[] fields = typeFromHandle.GetFields(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.GetField);
			for (int m = 0; m < fields.Length; m++)
			{
				try
				{
					FieldInfo fieldInfo = fields[m];
					int metadataToken = fieldInfo.MetadataToken;
					int num21 = QJNtqGM79[metadataToken];
					bool flag = (num21 & 0x40000000) > 0;
					num21 &= 0x3FFFFFFF;
					MethodInfo methodInfo = (MethodInfo)Type.GetTypeFromHandle(nNmijNgoAPR9SEgQ35W.RchwJEh9aPy(33555991)).Module.ResolveMethod(num21, typeFromHandle.GetGenericArguments(), new Type[0]);
					if (methodInfo.IsStatic)
					{
						fieldInfo.SetValue(null, Delegate.CreateDelegate(fieldInfo.FieldType, methodInfo));
						continue;
					}
					ParameterInfo[] parameters = methodInfo.GetParameters();
					int num22 = parameters.Length + 1;
					Type[] array3 = new Type[num22];
					if (methodInfo.DeclaringType.IsValueType)
					{
						array3[0] = methodInfo.DeclaringType.MakeByRefType();
					}
					else
					{
						array3[0] = Type.GetTypeFromHandle(nNmijNgoAPR9SEgQ35W.RchwJEh9aPy(16777240));
					}
					for (int n = 0; n < parameters.Length; n++)
					{
						array3[n + 1] = parameters[n].ParameterType;
					}
					DynamicMethod dynamicMethod = new DynamicMethod(string.Empty, methodInfo.ReturnType, array3, typeFromHandle, skipVisibility: true);
					ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
					for (int num23 = 0; num23 < num22; num23++)
					{
						switch (num23)
						{
						case 0:
							iLGenerator.Emit(OpCodes.Ldarg_0);
							break;
						case 1:
							iLGenerator.Emit(OpCodes.Ldarg_1);
							break;
						case 2:
							iLGenerator.Emit(OpCodes.Ldarg_2);
							break;
						case 3:
							iLGenerator.Emit(OpCodes.Ldarg_3);
							break;
						default:
							iLGenerator.Emit(OpCodes.Ldarg_S, num23);
							break;
						}
					}
					iLGenerator.Emit(OpCodes.Tailcall);
					iLGenerator.Emit(flag ? OpCodes.Callvirt : OpCodes.Call, methodInfo);
					iLGenerator.Emit(OpCodes.Ret);
					fieldInfo.SetValue(null, dynamicMethod.CreateDelegate(typeFromHandle));
				}
				catch (Exception)
				{
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private static uint RKCv1YhKeb(uint P_0)
	{
		return (uint)"pswsfFY6jIfSTnwBV0".Length;
	}

	internal static void F3SvxE6CVe()
	{
		if (Debugger.IsAttached)
		{
			throw new Exception("Debugger Detected");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void dUtv43OVK6(object P_0, int P_1)
	{
		AD7942gbGwUVDTqnwlx.f4YgMt51UE(0, new object[2] { P_0, P_1 }, null);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static string XJfv7Mblqe(int P_0)
	{
		if (ULmPlyDu5j.Length == 0)
		{
			OrXPEocyeD = new List<string>();
			DmQPb4uNjQ = new List<int>();
			dUtv43OVK6(liEFV4Ewy.GetManifestResourceStream("u08qPTTCFLebgNQwe2.QmnoxQwxiLWWgDxiWD"), P_0);
		}
		if (bcEPW1F39N < 75)
		{
			MethodBase method = new StackFrame(1).GetMethod();
			if (liEFV4Ewy != method.DeclaringType.Assembly)
			{
				bool flag = false;
				string name = method.DeclaringType.Assembly.GetName().Name;
				AssemblyName[] referencedAssemblies = liEFV4Ewy.GetReferencedAssemblies();
				foreach (AssemblyName assemblyName in referencedAssemblies)
				{
					if (name == assemblyName.Name)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					throw new Exception();
				}
			}
			bcEPW1F39N++;
		}
		lock (DXvPPkVJKD)
		{
			int num = BitConverter.ToInt32(ULmPlyDu5j, P_0);
			if (num < DmQPb4uNjQ.Count && DmQPb4uNjQ[num] == P_0)
			{
				return OrXPEocyeD[num];
			}
			try
			{
				Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
				byte[] array = new byte[num];
				Array.Copy(ULmPlyDu5j, P_0 + 4, array, 0, num);
				string text = Encoding.Unicode.GetString(array, 0, array.Length);
				OrXPEocyeD.Add(text);
				DmQPb4uNjQ.Add(P_0);
				Array.Copy(BitConverter.GetBytes(OrXPEocyeD.Count - 1), 0, ULmPlyDu5j, P_0, 4);
				return text;
			}
			catch
			{
			}
		}
		return "";
	}

	internal static string IpmvyEomsh(object P_0)
	{
		"moX32YPAci1jrg8J".Trim();
		byte[] array = Convert.FromBase64String((string)P_0);
		return Encoding.Unicode.GetString(array, 0, array.Length);
	}

	private static int W5nvimy1B3()
	{
		return 5;
	}

	private static void CgpvrM4UpK()
	{
		try
		{
			RSACryptoServiceProvider.UseMachineKeyStore = true;
		}
		catch
		{
		}
	}

	private static Delegate bBrvkH7Oka(IntPtr P_0, Type P_1)
	{
		return (Delegate)Type.GetTypeFromHandle(nNmijNgoAPR9SEgQ35W.RchwJEh9aPy(16777708)).GetMethod("GetDelegateForFunctionPointer", new Type[2]
		{
			Type.GetTypeFromHandle(nNmijNgoAPR9SEgQ35W.RchwJEh9aPy(16777292)),
			Type.GetTypeFromHandle(nNmijNgoAPR9SEgQ35W.RchwJEh9aPy(16777265))
		}).Invoke(null, new object[2] { P_0, P_1 });
	}

	internal static object fdUv36BjjO(object P_0)
	{
		try
		{
			if (File.Exists(((Assembly)P_0).Location))
			{
				return ((Assembly)P_0).Location;
			}
		}
		catch
		{
		}
		try
		{
			if (File.Exists(((Assembly)P_0).GetName().CodeBase.ToString().Replace("file:///", "")))
			{
				return ((Assembly)P_0).GetName().CodeBase.ToString().Replace("file:///", "");
			}
		}
		catch
		{
		}
		try
		{
			if (File.Exists(P_0.GetType().GetProperty("Location").GetValue(P_0, new object[0])
				.ToString()))
			{
				return P_0.GetType().GetProperty("Location").GetValue(P_0, new object[0])
					.ToString();
			}
		}
		catch
		{
		}
		return "";
	}

	[DllImport("kernel32", EntryPoint = "LoadLibrary")]
	public static extern IntPtr kZNvuI6kTr(string P_0);

	[DllImport("kernel32", CharSet = CharSet.Ansi, EntryPoint = "GetProcAddress")]
	public static extern IntPtr WjBvCaB9pp(IntPtr P_0, string P_1);

	private static IntPtr TXIvBWg8vk(IntPtr P_0, object P_1, uint P_2)
	{
		if (fWcPfMUwGT == null)
		{
			fWcPfMUwGT = (ruNgT7vloWhqr93Dedx)Marshal.GetDelegateForFunctionPointer(WjBvCaB9pp(gEHrfEJaJ(), "Find ".Trim() + "ResourceA"), Type.GetTypeFromHandle(nNmijNgoAPR9SEgQ35W.RchwJEh9aPy(33556000)));
		}
		return fWcPfMUwGT(P_0, (string)P_1, P_2);
	}

	private static IntPtr JNFvb0splI(IntPtr P_0, uint P_1, uint P_2, uint P_3)
	{
		if (vGMP9YHOqj == null)
		{
			vGMP9YHOqj = (vo2bsnvWUEFURXFTUGS)Marshal.GetDelegateForFunctionPointer(WjBvCaB9pp(gEHrfEJaJ(), "Virtual ".Trim() + "Alloc"), Type.GetTypeFromHandle(nNmijNgoAPR9SEgQ35W.RchwJEh9aPy(33556001)));
		}
		return vGMP9YHOqj(P_0, P_1, P_2, P_3);
	}

	private static int amqv2XNJNP(IntPtr P_0, IntPtr P_1, [In][Out] byte[] P_2, uint P_3, out IntPtr P_4)
	{
		if (ej8PnO0kc5 == null)
		{
			ej8PnO0kc5 = (avTLgWvPWZZR79IAZYu)Marshal.GetDelegateForFunctionPointer(WjBvCaB9pp(gEHrfEJaJ(), "Write ".Trim() + "Process ".Trim() + "Memory"), Type.GetTypeFromHandle(nNmijNgoAPR9SEgQ35W.RchwJEh9aPy(33556002)));
		}
		return ej8PnO0kc5(P_0, P_1, P_2, P_3, out P_4);
	}

	private static int fvCvK9cRkW(IntPtr P_0, int P_1, int P_2, ref int P_3)
	{
		if (IAIPKG8aAW == null)
		{
			IAIPKG8aAW = (jClFQlvSVeKpAYBQVFV)Marshal.GetDelegateForFunctionPointer(WjBvCaB9pp(gEHrfEJaJ(), "Virtual ".Trim() + "Protect"), Type.GetTypeFromHandle(nNmijNgoAPR9SEgQ35W.RchwJEh9aPy(33556003)));
		}
		return IAIPKG8aAW(P_0, P_1, P_2, ref P_3);
	}

	private static IntPtr qfsvpaAeVa(uint P_0, int P_1, uint P_2)
	{
		if (DRLPdkFaRb == null)
		{
			DRLPdkFaRb = (NbdNgHvzRSeWG1vWe3G)Marshal.GetDelegateForFunctionPointer(WjBvCaB9pp(gEHrfEJaJ(), "Open ".Trim() + "Process"), Type.GetTypeFromHandle(nNmijNgoAPR9SEgQ35W.RchwJEh9aPy(33556004)));
		}
		return DRLPdkFaRb(P_0, P_1, P_2);
	}

	private static int QUqvVxhetN(IntPtr P_0)
	{
		if (u55PkS47OC == null)
		{
			u55PkS47OC = (fQLGEJgAUgJnQ7JNrbI)Marshal.GetDelegateForFunctionPointer(WjBvCaB9pp(gEHrfEJaJ(), "Close ".Trim() + "Handle"), Type.GetTypeFromHandle(nNmijNgoAPR9SEgQ35W.RchwJEh9aPy(33556005)));
		}
		return u55PkS47OC(P_0);
	}

	[SpecialName]
	private static IntPtr gEHrfEJaJ()
	{
		if (VlWPJj7bc7 == IntPtr.Zero)
		{
			VlWPJj7bc7 = kZNvuI6kTr("kernel ".Trim() + "32.dll");
		}
		return VlWPJj7bc7;
	}

	private static byte[] xLXvnfxMqg(object P_0)
	{
		using FileStream fileStream = new FileStream((string)P_0, FileMode.Open, FileAccess.Read, FileShare.Read);
		int num = 0;
		int num2 = (int)fileStream.Length;
		byte[] array = new byte[num2];
		while (num2 > 0)
		{
			int num3 = fileStream.Read(array, num, num2);
			num += num3;
			num2 -= num3;
		}
		return array;
	}

	internal static Stream FDRv0PO1kU()
	{
		return new MemoryStream();
	}

	internal static byte[] NNWvcsToWZ(object P_0)
	{
		return ((MemoryStream)P_0).ToArray();
	}

	private static byte[] Na1vE1RrSm(object P_0)
	{
		Stream stream = FDRv0PO1kU();
		SymmetricAlgorithm symmetricAlgorithm = ob4vwKa7jM();
		symmetricAlgorithm.Key = new byte[32]
		{
			61, 162, 0, 248, 3, 132, 147, 17, 128, 17,
			113, 178, 108, 5, 71, 57, 80, 57, 6, 63,
			65, 90, 131, 141, 160, 98, 250, 17, 152, 19,
			192, 94
		};
		symmetricAlgorithm.IV = new byte[16]
		{
			28, 115, 112, 96, 79, 145, 233, 220, 180, 65,
			147, 246, 202, 164, 27, 125
		};
		CryptoStream cryptoStream = new CryptoStream(stream, symmetricAlgorithm.CreateDecryptor(), CryptoStreamMode.Write);
		cryptoStream.Write((byte[])P_0, 0, ((Array)P_0).Length);
		cryptoStream.Close();
		byte[] result = NNWvcsToWZ(stream);
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		return result;
	}

	private byte[] ekpvDpP7AF()
	{
		return null;
	}

	private byte[] IgEvRDYjNt()
	{
		return null;
	}

	private byte[] QfGvY3am0Z()
	{
		return null;
	}

	private byte[] VKpvm0Ddbh()
	{
		return null;
	}

	private byte[] SeXvtOYBYY()
	{
		_ = "tmTqoU8ealqDYpeeCgde".Length;
		_ = 0;
		return new byte[2] { 1, 2 };
	}

	private byte[] msqvq0E2M6()
	{
		_ = "or3sr6TXaebxKHmzTaW".Length;
		_ = 0;
		return new byte[2] { 1, 2 };
	}

	internal byte[] dkxvfjLiCS()
	{
		_ = "xxV6gAKlHAzj63l".Length;
		_ = 0;
		return new byte[2] { 1, 2 };
	}

	internal byte[] TiAvsjiwbN()
	{
		_ = "3L9piOmjIx3gaucyEEA1".Length;
		_ = 0;
		return new byte[2] { 1, 2 };
	}

	internal byte[] ktgva5xBKf()
	{
		_ = "9LNGIevZFDUjy1e".Length;
		_ = 0;
		return new byte[2] { 1, 2 };
	}

	internal byte[] toJveTU4Tk()
	{
		_ = "Ee17SWMypGAEf87mjmy".Length;
		_ = 0;
		return new byte[2] { 1, 2 };
	}

	internal static object L5X75ozOZaV0T7qJAIq(object P_0)
	{
		return ((CiFTbZvOFKsrZEgKjdg)P_0).KCFlcDdR6L();
	}

	internal static void zMpxOYzQikVCc0UKAnH(object P_0, long P_1)
	{
		((Stream)P_0).Position = P_1;
	}

	internal static long A4WsVkzGfchUwa2wdCE(object P_0)
	{
		return ((Stream)P_0).Length;
	}

	internal static object i2H4MozJrksuyQs1cgb(object P_0, int P_1)
	{
		return ((CiFTbZvOFKsrZEgKjdg)P_0).fqNvQ4pwlw(P_1);
	}

	internal static void D7O3ghzFAwEZkPYM9vN(object P_0)
	{
		((CiFTbZvOFKsrZEgKjdg)P_0).y1AvFq2V3N();
	}

	internal static void MBjflozlxUYiPxtoeHj(object P_0)
	{
		Array.Reverse((Array)P_0);
	}

	internal static object E97gbPzWre6jSp2aqi3(object P_0)
	{
		return ((Assembly)P_0).GetName();
	}

	internal static object VAioICzPAnAe35NsK72(object P_0)
	{
		return ((AssemblyName)P_0).GetPublicKeyToken();
	}

	internal static object mwRV0JzSFdqkheJeYRa()
	{
		return ob4vwKa7jM();
	}

	internal static void HEhbW0zzpEWuA8vZreb(object P_0, CipherMode P_1)
	{
		((SymmetricAlgorithm)P_0).Mode = P_1;
	}

	internal static object U6C4CoTAAkNu6of5XUKN(object P_0, object P_1, object P_2)
	{
		return ((SymmetricAlgorithm)P_0).CreateDecryptor((byte[])P_1, (byte[])P_2);
	}

	internal static object BhOWKbTATdbLXeAOKers()
	{
		return FDRv0PO1kU();
	}

	internal static void Kv9XvDTAwJPf42XIyMYl(object P_0, object P_1, int P_2, int P_3)
	{
		((Stream)P_0).Write((byte[])P_1, P_2, P_3);
	}

	internal static void V5AvWeTAov1WQsMxqond(object P_0)
	{
		((CryptoStream)P_0).FlushFinalBlock();
	}

	internal static object ENBHldTAIk4M6Ea4AFHt(object P_0)
	{
		return NNWvcsToWZ(P_0);
	}

	internal static void SqAc2JTAhEckG66ZyawR(object P_0)
	{
		((Stream)P_0).Close();
	}

	internal static object YrY0WnTA9KEXu2gFkWs8(object P_0)
	{
		return ((Assembly)P_0).EntryPoint;
	}

	internal static bool acFRaLTAjeHB2CA39YHF(object P_0, object P_1)
	{
		return (MethodInfo)P_0 == (MethodInfo)P_1;
	}

	internal static bool jECh4lzXaieNYeEqXmd()
	{
		return null == null;
	}

	internal static object pwEo5Mz6DZT2Ehyysva()
	{
		return null;
	}

	internal static void dQhpacTANIOfVewFSMWx()
	{
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
	}

	internal static void wn1M4ETA1lDN8QylUYLx(bool P_0)
	{
		RSACryptoServiceProvider.UseMachineKeyStore = P_0;
	}

	internal static Type c4WAiDTAZhUZMxkO7WDw(RuntimeTypeHandle P_0)
	{
		return Type.GetTypeFromHandle(P_0);
	}

	internal static object gNK3TFTAxNSmwwNFHLJ2(object P_0)
	{
		return ((Assembly)P_0).Location;
	}

	internal static int ivmcj9TA49q0tfuUd5xq(object P_0)
	{
		return ((string)P_0).Length;
	}

	internal static object I1g7vCTA7df5793rR3lL()
	{
		return SHA1.Create();
	}

	internal static object qQAjECTAy44nkpMj6CRM(object P_0)
	{
		return CryptoConfig.MapNameToOID((string)P_0);
	}

	internal static bool kphTBdTAiiWqekljEsSG(object P_0)
	{
		return File.Exists((string)P_0);
	}

	internal static object MRZcdJTAr82SueQFX8QF(object P_0, object P_1)
	{
		return ((Assembly)P_0).GetManifestResourceStream((string)P_1);
	}

	internal static object OWplklTAkUVaO4FlDIjC(object P_0)
	{
		return ((CiFTbZvOFKsrZEgKjdg)P_0).KCFlcDdR6L();
	}

	internal static void rfJJnuTA3lNZP4PCeSfp(object P_0, long P_1)
	{
		((Stream)P_0).Position = P_1;
	}

	internal static long hVF0r8TAu6aIMhWbob3L(object P_0)
	{
		return ((Stream)P_0).Length;
	}

	internal static object Vrjm4LTACw8jIWpcGEhI(object P_0, int P_1)
	{
		return ((CiFTbZvOFKsrZEgKjdg)P_0).fqNvQ4pwlw(P_1);
	}

	internal static object VnNVDuTABVIl0hIJjhlo()
	{
		return ob4vwKa7jM();
	}

	internal static void v4wkMqTAbrrh3wgxHbIH(object P_0, CipherMode P_1)
	{
		((SymmetricAlgorithm)P_0).Mode = P_1;
	}

	internal static object mCVEc9TA2PyrHZvh6Cr6(object P_0, object P_1, object P_2)
	{
		return ((SymmetricAlgorithm)P_0).CreateDecryptor((byte[])P_1, (byte[])P_2);
	}

	internal static object LEqqD7TAKq6U5ErCSCAq()
	{
		return FDRv0PO1kU();
	}

	internal static void lsnqGETApEhqxKVMJnFm(object P_0, object P_1, int P_2, int P_3)
	{
		((Stream)P_0).Write((byte[])P_1, P_2, P_3);
	}

	internal static void t6hoB4TAVsy8SZqNIqwG(object P_0)
	{
		((CryptoStream)P_0).FlushFinalBlock();
	}

	internal static object Mi0LFBTAn55wu7GUZYuC()
	{
		return Encoding.UTF8;
	}

	internal static object KxqCn7TA0yDfjQsCOpMG(object P_0)
	{
		return NNWvcsToWZ(P_0);
	}

	internal static object x61fFYTAclXG8QYZTK5h(object P_0, object P_1)
	{
		return ((Encoding)P_0).GetString((byte[])P_1);
	}

	internal static void inKSTyTAE38wPF7clnnx(object P_0, object P_1)
	{
		((AsymmetricAlgorithm)P_0).FromXmlString((string)P_1);
	}

	internal static void pbq0HXTADDPirTHi5ckW(object P_0)
	{
		((Stream)P_0).Close();
	}

	internal static void TCT1j5TARUGj3O57KS8h(object P_0)
	{
		((CiFTbZvOFKsrZEgKjdg)P_0).y1AvFq2V3N();
	}

	internal static void JROZpXTAYiv1u1lJWkJ5(object P_0, object P_1, uint P_2, object P_3)
	{
		O2Vvh1b33s(P_0, P_1, P_2, P_3);
	}

	internal static ushort Y0Ele4TAmLVodm44Ek9f(object P_0)
	{
		return ((BinaryReader)P_0).ReadUInt16();
	}

	internal static int tC1bysTAtSGHNIUgceHL(object P_0, object P_1, int P_2, int P_3)
	{
		return ((Stream)P_0).Read((byte[])P_1, P_2, P_3);
	}

	internal static void L9hsDhTAqJr8683ZQOcG(object P_0, object P_1, int P_2, int P_3)
	{
		mIsv9iP1Bg(P_0, P_1, P_2, P_3);
	}

	internal static long q1Q1rXTAfdHExm8MspxP(object P_0)
	{
		return ((Stream)P_0).Position;
	}

	internal static uint aHjh6lTAsH0hy5dWGVtE(object P_0)
	{
		return ((BinaryReader)P_0).ReadUInt32();
	}

	internal static uint KFpYhxTAaRNM19rXIZxL(uint P_0, int P_1, long P_2, object P_3)
	{
		return wh3vjftQjR(P_0, P_1, P_2, P_3);
	}

	internal static long yIwFnsTAeoBsvJxxnohl(long P_0, long P_1)
	{
		return Math.Min(P_0, P_1);
	}

	internal static object mcYBSrTAMsP4RbtPedy4(object P_0, object P_1, int P_2, int P_3)
	{
		return ((HashAlgorithm)P_0).TransformFinalBlock((byte[])P_1, P_2, P_3);
	}

	internal static object Q6BMecTAvJAde7nN8Eor(object P_0, int P_1)
	{
		return ((BinaryReader)P_0).ReadBytes(P_1);
	}

	internal static void NTlA8OTAgyvUKWBaDhv3(object P_0)
	{
		Array.Reverse((Array)P_0);
	}

	internal static object dVyv4ETAdXrnHc3UnJrn(object P_0)
	{
		return ((HashAlgorithm)P_0).Hash;
	}

	internal static bool kpH6KVTA8kC4EdWF8s93(object P_0, object P_1, object P_2, object P_3)
	{
		return ((RSACryptoServiceProvider)P_0).VerifyHash((byte[])P_1, (string)P_2, (byte[])P_3);
	}

	internal static void WhGxKNTAUD4SpkC5vMli(object P_0)
	{
		((BinaryReader)P_0).Close();
	}

	internal static object qx5Z2aTALX0fuYGcxtnk(object P_0)
	{
		return ((Assembly)P_0).GetName();
	}

	internal static object uBfZ3DTAX3ykOeqNCqY7(object P_0)
	{
		return ((AssemblyName)P_0).Name;
	}

	internal static object FQ0liPTA6bYXE3Gsqhuj(object P_0, object P_1)
	{
		return (string)P_0 + (string)P_1;
	}

	internal static bool uDLGZ4TA5oyEABjWZ3XJ()
	{
		return null == null;
	}

	internal static object bSBpJATAHuf5tmCS6Ya1()
	{
		return null;
	}
}
