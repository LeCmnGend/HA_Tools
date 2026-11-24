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
using NWJHUofTVclPeMHA6O2;
using SbudETorNaD1NcbNFmu;
using ji5qAtf3wRrWrpMtesq;

namespace TEgiIpq4XelSMI4I2c7;

internal class LetBIuqOruLeKeHSpX0
{
	private delegate void dxXJ9ooafKPWy97MKHT(object o);

	internal class GCUtbnoCNXIthXU0xiu : Attribute
	{
		internal class TNTZFgoGTFJI1XWg2MC<QLxkjwoRVoomFcFkwxb>
		{
			internal static object sNAnih7ynD0KaF3Na6RN;

			public TNTZFgoGTFJI1XWg2MC()
			{
				E3nqpVor3Y();
				v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
				// Constructor call supplied by C#.

			}

			static TNTZFgoGTFJI1XWg2MC()
			{
				vgMqY7qJ9n();
			}

			internal static bool macNJM7yBCPPCK3mJoWv()
			{
				return sNAnih7ynD0KaF3Na6RN == null;
			}

			internal static object WbOjAy7ykKS04CHirmsA()
			{
				return sNAnih7ynD0KaF3Na6RN;
			}
		}

		public GCUtbnoCNXIthXU0xiu(object P_0)
		{
		}
	}

	internal class RSTbALoLfSsdUEnFZrT
	{
		internal static string oTjoSeM90l(object P_0, object P_1)
		{
			byte[] bytes = Encoding.Unicode.GetBytes((string)P_0);
			byte[] key = new byte[32]
			{
				82, 102, 104, 110, 32, 77, 24, 34, 118, 181,
				51, 17, 18, 51, 12, 109, 10, 32, 77, 24,
				34, 158, 161, 41, 97, 28, 118, 181, 5, 25,
				1, 88
			};
			byte[] iV = YpEq5xwuBd(Encoding.Unicode.GetBytes((string)P_1));
			MemoryStream memoryStream = new MemoryStream();
			SymmetricAlgorithm symmetricAlgorithm = MiNqPvw8MC();
			symmetricAlgorithm.Key = key;
			symmetricAlgorithm.IV = iV;
			CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateEncryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(bytes, 0, bytes.Length);
			cryptoStream.Close();
			return Convert.ToBase64String(memoryStream.ToArray());
		}
	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate uint itOp0coVsD0nO3ctRab(IntPtr classthis, IntPtr comp, IntPtr info, [MarshalAs(UnmanagedType.U4)] uint flags, IntPtr nativeEntry, ref uint nativeSizeOfCode);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate IntPtr BvhS8soglk898DlRxNL();

	internal struct T2m0ugojdfG5XJylJAg
	{
		internal bool t2fotIcoEF;

		internal byte[] sT2ohF3ft5;
	}

	internal class Vgrhe1oX1Y51IgHaENU
	{
		private object x8YoeWYLbu;

		public Vgrhe1oX1Y51IgHaENU(Stream P_0)
		{
			x8YoeWYLbu = new BinaryReader(P_0);
		}

		[SpecialName]
		internal Stream mpep2xkqqr()
		{
			return ((BinaryReader)x8YoeWYLbu).BaseStream;
		}

		internal byte[] i6ZoEpJOm4(int P_0)
		{
			return ((BinaryReader)x8YoeWYLbu).ReadBytes(P_0);
		}

		internal int yKooiLFym4(byte[] P_0, int P_1, int P_2)
		{
			return ((BinaryReader)x8YoeWYLbu).Read(P_0, P_1, P_2);
		}

		internal int THhoUib5RT()
		{
			return ((BinaryReader)x8YoeWYLbu).ReadInt32();
		}

		internal void HLEo9XP593()
		{
			((BinaryReader)x8YoeWYLbu).Close();
		}
	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
	private delegate IntPtr IafB1uo1UGXh1GEA5Zs(IntPtr hModule, string lpName, uint lpType);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate IntPtr aJRlGPoq2b4vR5IGd03(IntPtr lpAddress, uint dwSize, uint flAllocationType, uint flProtect);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int vM1GXsoo5cjA6lo40Zc(IntPtr hProcess, IntPtr lpBaseAddress, [In][Out] byte[] buffer, uint size, out IntPtr lpNumberOfBytesWritten);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int XVlOlGofWrFENjHEob4(IntPtr lpAddress, int dwSize, int flNewProtect, ref int lpflOldProtect);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate IntPtr EUCYuWoukpgQmEcVnvC(uint dwDesiredAccess, int bInheritHandle, uint dwProcessId);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int zs6x81oAx8jiR6gBWl9(IntPtr ptr);

	[Flags]
	private enum RVvcp0oMMHN9XdXownI
	{

	}

	private static List<string> K9so8rLq55;

	private static IntPtr xvjoyJJ0EY;

	private static IafB1uo1UGXh1GEA5Zs cBioI163mU;

	private static vM1GXsoo5cjA6lo40Zc kgNodUeMPY;

	private static int mrSoZSJa5g;

	private static IntPtr rd9ok2liWA;

	private static object eFRqJ6ytKT;

	private static object d8UolPefMj;

	private static long IIjoKRlX3X;

	private static IntPtr gxro3oluja;

	private static object mY8o6Jum1C;

	private static int eVPoWVEU0X;

	internal static object A6OomlgufG;

	private static aJRlGPoq2b4vR5IGd03 gi1oshxS52;

	private static int WZKoBF03fh;

	internal static object HSFopOjagY;

	private static bool stuqwn25Xn;

	private static bool MvAqrs8tdW;

	private static object eCBovCxemo;

	internal static object bgoo5yNcwx;

	private static bool uSuqAymis2;

	private static long kXVocMCYfr;

	private static EUCYuWoukpgQmEcVnvC VkgobcRSwV;

	internal static object n3fqMgW9m7;

	private static bool zBEoNcSi20;

	private static zs6x81oAx8jiR6gBWl9 rv6o2toGJM;

	private static bool Q8RonUl7J7;

	private static List<int> qURoOMF4QZ;

	private static int iV2o7U8jK9;

	private static object ATZoHDYjsj;

	private static bool HAsoYEmk3R;

	internal static object BbJqzWGkO1;

	private static object DvEoDkHpQJ;

	private static object lKxo0PqvYq;

	private static object zKgo41pfMi;

	private static IntPtr gIDoFpCEAI;

	private static XVlOlGofWrFENjHEob4 H4RoxsA9sB;

	private static int i34oPp3FGM;

	[GCUtbnoCNXIthXU0xiu(typeof(GCUtbnoCNXIthXU0xiu.TNTZFgoGTFJI1XWg2MC<object>[]))]
	private static bool BDYoQP7Y4r;

	private static Dictionary<int, int> JW4oT2uGyP;

	static LetBIuqOruLeKeHSpX0()
	{
		uSuqAymis2 = false;
		n3fqMgW9m7 = Type.GetTypeFromHandle(AOEn85ozL7BrGktu5AT.IlA7DQriZgc(33555047)).Assembly;
		eFRqJ6ytKT = new uint[64]
		{
			3614090360u, 3905402710u, 606105819u, 3250441966u, 4118548399u, 1200080426u, 2821735955u, 4249261313u, 1770035416u, 2336552879u,
			4294925233u, 2304563134u, 1804603682u, 4254626195u, 2792965006u, 1236535329u, 4129170786u, 3225465664u, 643717713u, 3921069994u,
			3593408605u, 38016083u, 3634488961u, 3889429448u, 568446438u, 3275163606u, 4107603335u, 1163531501u, 2850285829u, 4243563512u,
			1735328473u, 2368359562u, 4294588738u, 2272392833u, 1839030562u, 4259657740u, 2763975236u, 1272893353u, 4139469664u, 3200236656u,
			681279174u, 3936430074u, 3572445317u, 76029189u, 3654602809u, 3873151461u, 530742520u, 3299628645u, 4096336452u, 1126891415u,
			2878612391u, 4237533241u, 1700485571u, 2399980690u, 4293915773u, 2240044497u, 1873313359u, 4264355552u, 2734768916u, 1309151649u,
			4149444226u, 3174756917u, 718787259u, 3951481745u
		};
		MvAqrs8tdW = false;
		stuqwn25Xn = false;
		BbJqzWGkO1 = null;
		JW4oT2uGyP = null;
		mY8o6Jum1C = new object();
		iV2o7U8jK9 = 0;
		ATZoHDYjsj = new object();
		K9so8rLq55 = null;
		qURoOMF4QZ = null;
		zKgo41pfMi = new byte[0];
		d8UolPefMj = new byte[0];
		xvjoyJJ0EY = IntPtr.Zero;
		gIDoFpCEAI = IntPtr.Zero;
		eCBovCxemo = new string[0];
		DvEoDkHpQJ = new int[0];
		mrSoZSJa5g = 1;
		zBEoNcSi20 = false;
		lKxo0PqvYq = new SortedList();
		i34oPp3FGM = 0;
		IIjoKRlX3X = 0L;
		bgoo5yNcwx = null;
		A6OomlgufG = null;
		kXVocMCYfr = 0L;
		eVPoWVEU0X = 0;
		HAsoYEmk3R = false;
		Q8RonUl7J7 = false;
		WZKoBF03fh = 0;
		rd9ok2liWA = IntPtr.Zero;
		BDYoQP7Y4r = false;
		HSFopOjagY = new Hashtable();
		cBioI163mU = null;
		gi1oshxS52 = null;
		kgNodUeMPY = null;
		H4RoxsA9sB = null;
		VkgobcRSwV = null;
		rv6o2toGJM = null;
		gxro3oluja = IntPtr.Zero;
		try
		{
			RSACryptoServiceProvider.UseMachineKeyStore = true;
		}
		catch
		{
		}
	}

	private void KuN7DBoPwQH()
	{
	}

	internal static byte[] YSZqlbNCTl(object P_0)
	{
		uint[] array = new uint[16];
		uint num = (uint)((448 - ((Array)P_0).Length * 8 % 512 + 512) % 512);
		if (num == 0)
		{
			num = 512u;
		}
		uint num2 = (uint)(((Array)P_0).Length + num / 8 + 8L);
		ulong num3 = (ulong)(((Array)P_0).Length * 8L);
		byte[] array2 = new byte[num2];
		for (int i = 0; i < ((Array)P_0).Length; i++)
		{
			array2[i] = ((byte[])P_0)[i];
		}
		array2[((Array)P_0).Length] |= 128;
		for (int num4 = 8; num4 > 0; num4--)
		{
			array2[num2 - num4] = (byte)((num3 >> (8 - num4) * 8) & 0xFFL);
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
			wV9qyVta1K(ref num6, num7, num8, num9, 0u, 7, 1u, array);
			wV9qyVta1K(ref num9, num6, num7, num8, 1u, 12, 2u, array);
			wV9qyVta1K(ref num8, num9, num6, num7, 2u, 17, 3u, array);
			wV9qyVta1K(ref num7, num8, num9, num6, 3u, 22, 4u, array);
			wV9qyVta1K(ref num6, num7, num8, num9, 4u, 7, 5u, array);
			wV9qyVta1K(ref num9, num6, num7, num8, 5u, 12, 6u, array);
			wV9qyVta1K(ref num8, num9, num6, num7, 6u, 17, 7u, array);
			wV9qyVta1K(ref num7, num8, num9, num6, 7u, 22, 8u, array);
			wV9qyVta1K(ref num6, num7, num8, num9, 8u, 7, 9u, array);
			wV9qyVta1K(ref num9, num6, num7, num8, 9u, 12, 10u, array);
			wV9qyVta1K(ref num8, num9, num6, num7, 10u, 17, 11u, array);
			wV9qyVta1K(ref num7, num8, num9, num6, 11u, 22, 12u, array);
			wV9qyVta1K(ref num6, num7, num8, num9, 12u, 7, 13u, array);
			wV9qyVta1K(ref num9, num6, num7, num8, 13u, 12, 14u, array);
			wV9qyVta1K(ref num8, num9, num6, num7, 14u, 17, 15u, array);
			wV9qyVta1K(ref num7, num8, num9, num6, 15u, 22, 16u, array);
			GHfqFnyrA8(ref num6, num7, num8, num9, 1u, 5, 17u, array);
			GHfqFnyrA8(ref num9, num6, num7, num8, 6u, 9, 18u, array);
			GHfqFnyrA8(ref num8, num9, num6, num7, 11u, 14, 19u, array);
			GHfqFnyrA8(ref num7, num8, num9, num6, 0u, 20, 20u, array);
			GHfqFnyrA8(ref num6, num7, num8, num9, 5u, 5, 21u, array);
			GHfqFnyrA8(ref num9, num6, num7, num8, 10u, 9, 22u, array);
			GHfqFnyrA8(ref num8, num9, num6, num7, 15u, 14, 23u, array);
			GHfqFnyrA8(ref num7, num8, num9, num6, 4u, 20, 24u, array);
			GHfqFnyrA8(ref num6, num7, num8, num9, 9u, 5, 25u, array);
			GHfqFnyrA8(ref num9, num6, num7, num8, 14u, 9, 26u, array);
			GHfqFnyrA8(ref num8, num9, num6, num7, 3u, 14, 27u, array);
			GHfqFnyrA8(ref num7, num8, num9, num6, 8u, 20, 28u, array);
			GHfqFnyrA8(ref num6, num7, num8, num9, 13u, 5, 29u, array);
			GHfqFnyrA8(ref num9, num6, num7, num8, 2u, 9, 30u, array);
			GHfqFnyrA8(ref num8, num9, num6, num7, 7u, 14, 31u, array);
			GHfqFnyrA8(ref num7, num8, num9, num6, 12u, 20, 32u, array);
			DTxqv2pYrX(ref num6, num7, num8, num9, 5u, 4, 33u, array);
			DTxqv2pYrX(ref num9, num6, num7, num8, 8u, 11, 34u, array);
			DTxqv2pYrX(ref num8, num9, num6, num7, 11u, 16, 35u, array);
			DTxqv2pYrX(ref num7, num8, num9, num6, 14u, 23, 36u, array);
			DTxqv2pYrX(ref num6, num7, num8, num9, 1u, 4, 37u, array);
			DTxqv2pYrX(ref num9, num6, num7, num8, 4u, 11, 38u, array);
			DTxqv2pYrX(ref num8, num9, num6, num7, 7u, 16, 39u, array);
			DTxqv2pYrX(ref num7, num8, num9, num6, 10u, 23, 40u, array);
			DTxqv2pYrX(ref num6, num7, num8, num9, 13u, 4, 41u, array);
			DTxqv2pYrX(ref num9, num6, num7, num8, 0u, 11, 42u, array);
			DTxqv2pYrX(ref num8, num9, num6, num7, 3u, 16, 43u, array);
			DTxqv2pYrX(ref num7, num8, num9, num6, 6u, 23, 44u, array);
			DTxqv2pYrX(ref num6, num7, num8, num9, 9u, 4, 45u, array);
			DTxqv2pYrX(ref num9, num6, num7, num8, 12u, 11, 46u, array);
			DTxqv2pYrX(ref num8, num9, num6, num7, 15u, 16, 47u, array);
			DTxqv2pYrX(ref num7, num8, num9, num6, 2u, 23, 48u, array);
			s03qDvtwnA(ref num6, num7, num8, num9, 0u, 6, 49u, array);
			s03qDvtwnA(ref num9, num6, num7, num8, 7u, 10, 50u, array);
			s03qDvtwnA(ref num8, num9, num6, num7, 14u, 15, 51u, array);
			s03qDvtwnA(ref num7, num8, num9, num6, 5u, 21, 52u, array);
			s03qDvtwnA(ref num6, num7, num8, num9, 12u, 6, 53u, array);
			s03qDvtwnA(ref num9, num6, num7, num8, 3u, 10, 54u, array);
			s03qDvtwnA(ref num8, num9, num6, num7, 10u, 15, 55u, array);
			s03qDvtwnA(ref num7, num8, num9, num6, 1u, 21, 56u, array);
			s03qDvtwnA(ref num6, num7, num8, num9, 8u, 6, 57u, array);
			s03qDvtwnA(ref num9, num6, num7, num8, 15u, 10, 58u, array);
			s03qDvtwnA(ref num8, num9, num6, num7, 6u, 15, 59u, array);
			s03qDvtwnA(ref num7, num8, num9, num6, 13u, 21, 60u, array);
			s03qDvtwnA(ref num6, num7, num8, num9, 4u, 6, 61u, array);
			s03qDvtwnA(ref num9, num6, num7, num8, 11u, 10, 62u, array);
			s03qDvtwnA(ref num8, num9, num6, num7, 2u, 15, 63u, array);
			s03qDvtwnA(ref num7, num8, num9, num6, 9u, 21, 64u, array);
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

	private static void wV9qyVta1K(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, object P_7)
	{
		P_0 = P_1 + PDRqZYrGjK(P_0 + ((P_1 & P_2) | (~P_1 & P_3)) + ((uint[])P_7)[P_4] + ((uint[])eFRqJ6ytKT)[P_6 - 1], P_5);
	}

	private static void GHfqFnyrA8(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, object P_7)
	{
		P_0 = P_1 + PDRqZYrGjK(P_0 + ((P_1 & P_3) | (P_2 & ~P_3)) + ((uint[])P_7)[P_4] + ((uint[])eFRqJ6ytKT)[P_6 - 1], P_5);
	}

	private static void DTxqv2pYrX(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, object P_7)
	{
		P_0 = P_1 + PDRqZYrGjK(P_0 + (P_1 ^ P_2 ^ P_3) + ((uint[])P_7)[P_4] + ((uint[])eFRqJ6ytKT)[P_6 - 1], P_5);
	}

	private static void s03qDvtwnA(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, object P_7)
	{
		P_0 = P_1 + PDRqZYrGjK(P_0 + (P_2 ^ (P_1 | ~P_3)) + ((uint[])P_7)[P_4] + ((uint[])eFRqJ6ytKT)[P_6 - 1], P_5);
	}

	private static uint PDRqZYrGjK(uint P_0, ushort P_1)
	{
		return (P_0 >> 32 - P_1) | (P_0 << (int)P_1);
	}

	internal static bool tU9qNe6nT1()
	{
		if (!MvAqrs8tdW)
		{
			u7EqKBlyJ4();
			MvAqrs8tdW = true;
		}
		return stuqwn25Xn;
	}

	internal LetBIuqOruLeKeHSpX0()
	{
	}

	private void U0vq0QJwrR(byte[] P_0, byte[] P_1, byte[] P_2)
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
					num6 |= P_2[P_2.Length - (1 + j)];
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
			uint num13 = 1850698335u;
			uint num14 = num12;
			uint num15 = 1029160744u;
			num14 = 762473 * (num14 & 0xFFF) + (num14 >> 12);
			num13 = 1543503315u;
			uint num16 = 1427456064u;
			uint num17 = 536904194u;
			num16 = 4278713098u;
			num13 = 1668908189 - num14;
			num16 = ((num14 << 13) | (num14 >> 19)) + num13;
			num17 = num16 & 0xFF00FF;
			num16 &= 0xFF00FF00u;
			num14 = (num16 >> 8) | (num17 << 8);
			num15 = 0x3D57BF28 ^ num13;
			num14 ^= num14 << 13;
			num14 += 261075760;
			num14 ^= num14 >> 3;
			num14 += num14;
			num14 ^= num14 << 17;
			num14 += num15;
			num14 = (0xE14B7B37u ^ num14) - num14;
			num4 = num12 + (uint)(double)num14;
			if (i == num2 - 1 && num > 0)
			{
				uint num18 = num4 ^ num6;
				for (int k = 0; k < num; k++)
				{
					if (k > 0)
					{
						num10 <<= 8;
						num11 += 8;
					}
					array[num9 + k] = (byte)((num18 & num10) >> num11);
				}
			}
			else
			{
				uint num19 = num4 ^ num6;
				array[num9] = (byte)(num19 & 0xFF);
				array[num9 + 1] = (byte)((num19 & 0xFF00) >> 8);
				array[num9 + 2] = (byte)((num19 & 0xFF0000) >> 16);
				array[num9 + 3] = (byte)((num19 & 0xFF000000u) >> 24);
			}
		}
		zKgo41pfMi = array;
	}

	internal static SymmetricAlgorithm MiNqPvw8MC()
	{
		SymmetricAlgorithm symmetricAlgorithm = null;
		if (tU9qNe6nT1())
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

	internal static void u7EqKBlyJ4()
	{
		try
		{
			new MD5CryptoServiceProvider();
		}
		catch
		{
			stuqwn25Xn = true;
			return;
		}
		try
		{
			stuqwn25Xn = CryptoConfig.AllowOnlyFipsAlgorithms;
		}
		catch
		{
		}
	}

	internal static byte[] YpEq5xwuBd(object P_0)
	{
		if (!tU9qNe6nT1())
		{
			return new MD5CryptoServiceProvider().ComputeHash((byte[])P_0);
		}
		return YSZqlbNCTl(P_0);
	}

	internal static void LHbqmAOQYk(object P_0, object P_1, uint P_2, object P_3)
	{
		while (P_2 != 0)
		{
			int num = ((P_2 > (uint)((Array)P_3).Length) ? ((Array)P_3).Length : ((int)P_2));
			((Stream)P_1).Read((byte[])P_3, 0, num);
			Goxqcx9d19(P_0, P_3, 0, num);
			P_2 -= (uint)num;
		}
	}

	internal static void Goxqcx9d19(object P_0, object P_1, int P_2, int P_3)
	{
		((HashAlgorithm)P_0).TransformBlock((byte[])P_1, P_2, P_3, (byte[])P_1, P_2);
	}

	internal static uint QEWqW0FuND(uint P_0, int P_1, long P_2, object P_3)
	{
		int num = 0;
		uint num3;
		uint num4;
		while (true)
		{
			if (num < P_1)
			{
				((BinaryReader)P_3).BaseStream.Position = P_2 + (num * 40 + 8);
				uint num2 = ((BinaryReader)P_3).ReadUInt32();
				num3 = ((BinaryReader)P_3).ReadUInt32();
				((BinaryReader)P_3).ReadUInt32();
				num4 = ((BinaryReader)P_3).ReadUInt32();
				if (num3 <= P_0 && P_0 < num3 + num2)
				{
					break;
				}
				num++;
				continue;
			}
			return 0u;
		}
		return num4 + P_0 - num3;
	}

	internal static void vgMqY7qJ9n()
	{
		// HA_CTK is a rebuilt assembly and cannot match the original binary signature.
		if (typeof(LetBIuqOruLeKeHSpX0).Assembly.GetName().Name == "HA_CTK")
		{
			return;
		}
		if (BbJqzWGkO1 != null)
		{
			return;
		}
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		RSACryptoServiceProvider.UseMachineKeyStore = true;
		BbJqzWGkO1 = new RSACryptoServiceProvider();
		string location = typeof(LetBIuqOruLeKeHSpX0).Assembly.Location;
		if (location == null || location.Length == 0)
		{
			return;
		}
		HashAlgorithm hashAlgorithm = null;
		string text = null;
		try
		{
			hashAlgorithm = SHA1.Create();
			text = CryptoConfig.MapNameToOID("SHA1");
			if (!File.Exists(location))
			{
				return;
			}
		}
		catch
		{
			return;
		}
		bool flag = false;
		try
		{
			Vgrhe1oX1Y51IgHaENU vgrhe1oX1Y51IgHaENU = new Vgrhe1oX1Y51IgHaENU(((Assembly)n3fqMgW9m7).GetManifestResourceStream("SpJqY8OyYmIUpxx0mf.xECqZd4Bx9x782aiEh"));
			vgrhe1oX1Y51IgHaENU.mpep2xkqqr().Position = 0L;
			byte[] array = vgrhe1oX1Y51IgHaENU.i6ZoEpJOm4((int)vgrhe1oX1Y51IgHaENU.mpep2xkqqr().Length);
			byte[] array2 = new byte[32];
			array2[0] = 122;
			array2[0] = 68;
			array2[0] = 158;
			array2[1] = 96;
			array2[1] = 95;
			array2[1] = 209;
			array2[2] = 90;
			array2[2] = 113;
			array2[2] = 168;
			array2[2] = 85;
			array2[3] = 38;
			array2[3] = 42;
			array2[3] = 126;
			array2[3] = 141;
			array2[3] = 167;
			array2[3] = 170;
			array2[4] = 154;
			array2[4] = 146;
			array2[4] = 75;
			array2[4] = 165;
			array2[4] = 149;
			array2[5] = 83;
			array2[5] = 124;
			array2[5] = 134;
			array2[5] = 145;
			array2[6] = 130;
			array2[6] = 118;
			array2[6] = 83;
			array2[6] = 129;
			array2[6] = 226;
			array2[6] = 151;
			array2[7] = 88;
			array2[7] = 111;
			array2[7] = 84;
			array2[7] = 75;
			array2[7] = 167;
			array2[7] = 184;
			array2[8] = 132;
			array2[8] = 227;
			array2[8] = 131;
			array2[8] = 112;
			array2[8] = 1;
			array2[9] = 236;
			array2[9] = 152;
			array2[9] = 32;
			array2[10] = 154;
			array2[10] = 144;
			array2[10] = 163;
			array2[10] = 226;
			array2[10] = 150;
			array2[10] = 220;
			array2[11] = 73;
			array2[11] = 94;
			array2[11] = 96;
			array2[11] = 148;
			array2[11] = 111;
			array2[12] = 84;
			array2[12] = 135;
			array2[12] = 97;
			array2[12] = 37;
			array2[13] = 147;
			array2[13] = 164;
			array2[13] = 87;
			array2[13] = 87;
			array2[13] = 216;
			array2[14] = 125;
			array2[14] = 119;
			array2[14] = 124;
			array2[15] = 69;
			array2[15] = 91;
			array2[15] = 240;
			array2[16] = 124;
			array2[16] = 167;
			array2[16] = 61;
			array2[17] = 93;
			array2[17] = 164;
			array2[17] = 134;
			array2[17] = 173;
			array2[17] = 165;
			array2[17] = 140;
			array2[18] = 148;
			array2[18] = 99;
			array2[18] = 88;
			array2[18] = 39;
			array2[19] = 114;
			array2[19] = 114;
			array2[19] = 144;
			array2[19] = 172;
			array2[19] = 123;
			array2[19] = 59;
			array2[20] = 155;
			array2[20] = 85;
			array2[20] = 47;
			array2[21] = 170;
			array2[21] = 113;
			array2[21] = 158;
			array2[22] = 119;
			array2[22] = 96;
			array2[22] = 102;
			array2[22] = 68;
			array2[23] = 137;
			array2[23] = 121;
			array2[23] = 71;
			array2[23] = 24;
			array2[24] = 166;
			array2[24] = 124;
			array2[24] = 157;
			array2[24] = 103;
			array2[24] = 246;
			array2[25] = 94;
			array2[25] = 129;
			array2[25] = 156;
			array2[25] = 163;
			array2[25] = 143;
			array2[25] = 197;
			array2[26] = 144;
			array2[26] = 199;
			array2[26] = 140;
			array2[26] = 100;
			array2[26] = 50;
			array2[27] = 182;
			array2[27] = 175;
			array2[27] = 110;
			array2[27] = 173;
			array2[27] = 141;
			array2[27] = 178;
			array2[28] = 90;
			array2[28] = 84;
			array2[28] = 5;
			array2[28] = 123;
			array2[28] = 233;
			array2[29] = 91;
			array2[29] = 155;
			array2[29] = 121;
			array2[29] = 156;
			array2[29] = 224;
			array2[30] = 68;
			array2[30] = 90;
			array2[30] = 143;
			array2[30] = 144;
			array2[30] = 202;
			array2[31] = 34;
			array2[31] = 146;
			array2[31] = 50;
			array2[31] = 191;
			byte[] rgbKey = array2;
			byte[] array3 = new byte[16];
			array3[0] = 95;
			array3[0] = 53;
			array3[0] = 242;
			array3[0] = 148;
			array3[0] = 148;
			array3[0] = 122;
			array3[1] = 119;
			array3[1] = 204;
			array3[1] = 162;
			array3[1] = 109;
			array3[1] = 60;
			array3[2] = 109;
			array3[2] = 85;
			array3[2] = 55;
			array3[3] = 134;
			array3[3] = 123;
			array3[3] = 161;
			array3[3] = 107;
			array3[3] = 138;
			array3[3] = 225;
			array3[4] = 60;
			array3[4] = 55;
			array3[4] = 135;
			array3[4] = 41;
			array3[4] = 138;
			array3[4] = 234;
			array3[5] = 164;
			array3[5] = 139;
			array3[5] = 107;
			array3[5] = 144;
			array3[5] = 56;
			array3[6] = 100;
			array3[6] = 175;
			array3[6] = 46;
			array3[7] = 50;
			array3[7] = 114;
			array3[7] = 102;
			array3[7] = 120;
			array3[7] = 219;
			array3[8] = 92;
			array3[8] = 158;
			array3[8] = 134;
			array3[8] = 144;
			array3[8] = 61;
			array3[8] = 96;
			array3[9] = 156;
			array3[9] = 13;
			array3[9] = 186;
			array3[10] = 111;
			array3[10] = 166;
			array3[10] = 130;
			array3[10] = 135;
			array3[10] = 98;
			array3[10] = 166;
			array3[11] = 82;
			array3[11] = 167;
			array3[11] = 104;
			array3[11] = 69;
			array3[11] = 14;
			array3[11] = 7;
			array3[12] = 154;
			array3[12] = 71;
			array3[12] = 81;
			array3[13] = 127;
			array3[13] = 91;
			array3[13] = 136;
			array3[13] = 147;
			array3[13] = 227;
			array3[14] = 105;
			array3[14] = 178;
			array3[14] = 161;
			array3[14] = 101;
			array3[15] = 126;
			array3[15] = 89;
			array3[15] = 184;
			byte[] rgbIV = array3;
			SymmetricAlgorithm symmetricAlgorithm = MiNqPvw8MC();
			symmetricAlgorithm.Mode = CipherMode.CBC;
			ICryptoTransform transform = symmetricAlgorithm.CreateDecryptor(rgbKey, rgbIV);
			Stream stream = BXNqtXUjF1();
			CryptoStream cryptoStream = new CryptoStream(stream, transform, CryptoStreamMode.Write);
			cryptoStream.Write(array, 0, array.Length);
			cryptoStream.FlushFinalBlock();
			((AsymmetricAlgorithm)BbJqzWGkO1).FromXmlString(Encoding.UTF8.GetString(p2sqhbp6DR(stream)));
			stream.Close();
			cryptoStream.Close();
			vgrhe1oX1Y51IgHaENU.HLEo9XP593();
		}
		catch
		{
			flag = true;
		}
		if (!flag)
		{
			BinaryReader binaryReader = null;
			try
			{
				FileStream fileStream = new FileStream(location, FileMode.Open, FileAccess.Read, FileShare.Read);
				binaryReader = new BinaryReader(fileStream);
				byte[] array4 = new byte[65536];
				LHbqmAOQYk(hashAlgorithm, fileStream, 152u, array4);
				bool flag2 = binaryReader.ReadUInt16() != 523;
				int num = ((!flag2) ? 112 : 96);
				fileStream.Position = 152L;
				fileStream.Read(array4, 0, num);
				array4[64] = 0;
				array4[65] = 0;
				array4[66] = 0;
				array4[67] = 0;
				Goxqcx9d19(hashAlgorithm, array4, 0, num);
				fileStream.Read(array4, 0, 128);
				array4[32] = 0;
				array4[33] = 0;
				array4[34] = 0;
				array4[35] = 0;
				array4[36] = 0;
				array4[37] = 0;
				array4[38] = 0;
				array4[39] = 0;
				Goxqcx9d19(hashAlgorithm, array4, 0, 128);
				long position = fileStream.Position;
				fileStream.Position = 134L;
				int num2 = binaryReader.ReadUInt16();
				fileStream.Position = position;
				LHbqmAOQYk(hashAlgorithm, fileStream, (uint)(num2 * 40), array4);
				long position2 = fileStream.Position;
				if (flag2)
				{
					fileStream.Position = 360L;
				}
				else
				{
					fileStream.Position = 376L;
				}
				uint num3 = QEWqW0FuND(binaryReader.ReadUInt32(), num2, position, binaryReader);
				fileStream.Position = num3 + 32;
				uint num4 = binaryReader.ReadUInt32();
				uint num5 = binaryReader.ReadUInt32();
				long num6 = QEWqW0FuND(num4, num2, position, binaryReader);
				long num7 = num6 + num5;
				fileStream.Position = position2;
				for (int i = 0; i < num2; i++)
				{
					fileStream.Position = position + i * 40 + 16L;
					uint num8 = binaryReader.ReadUInt32();
					uint num9 = binaryReader.ReadUInt32();
					fileStream.Position = num9;
					while (num8 != 0)
					{
						long position3 = fileStream.Position;
						if (num6 <= position3 && position3 < num7)
						{
							uint num10 = (uint)(num7 - position3);
							if (num10 >= num8)
							{
								break;
							}
							num8 -= num10;
							fileStream.Position += num10;
							continue;
						}
						if (position3 < num7)
						{
							uint num11 = (uint)Math.Min(num6 - position3, num8);
							LHbqmAOQYk(hashAlgorithm, fileStream, num11, array4);
							num8 -= num11;
							continue;
						}
						LHbqmAOQYk(hashAlgorithm, fileStream, num8, array4);
						break;
					}
				}
				hashAlgorithm.TransformFinalBlock(new byte[0], 0, 0);
				fileStream.Position = num6;
				byte[] array5 = binaryReader.ReadBytes((int)num5);
				Array.Reverse(array5);
				flag = !((RSACryptoServiceProvider)BbJqzWGkO1).VerifyHash(hashAlgorithm.Hash, text, array5);
			}
			catch
			{
				flag = true;
			}
			try
			{
				binaryReader?.Close();
			}
			catch
			{
			}
		}
		if (flag)
		{
			throw new Exception(typeof(LetBIuqOruLeKeHSpX0).Assembly.GetName().Name + " is tampered.");
		}
		flag = false;
	}

	public static void lTuqnAyl8I(RuntimeTypeHandle P_0)
	{
		try
		{
			Type typeFromHandle = Type.GetTypeFromHandle(P_0);
			if (JW4oT2uGyP == null)
			{
				lock (mY8o6Jum1C)
				{
					Dictionary<int, int> dictionary = new Dictionary<int, int>();
					BinaryReader binaryReader = new BinaryReader(Type.GetTypeFromHandle(AOEn85ozL7BrGktu5AT.IlA7DQriZgc(33555047)).Assembly.GetManifestResourceStream("9oAigBDuS1W3BychLr.rQCVsKZC1HFjRse1uJ"));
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
									num4 |= array[array.Length - (1 + j)];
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
							uint num11 = 1850698335u;
							uint num12 = num10;
							uint num13 = 1029160744u;
							num12 = 762473 * (num12 & 0xFFF) + (num12 >> 12);
							num11 = 1543503315u;
							uint num14 = 1427456064u;
							uint num15 = 536904194u;
							num14 = 4278713098u;
							num11 = 1668908189 - num12;
							num14 = ((num12 << 13) | (num12 >> 19)) + num11;
							num15 = num14 & 0xFF00FF;
							num14 &= 0xFF00FF00u;
							num12 = (num14 >> 8) | (num15 << 8);
							num13 = 0x3D57BF28 ^ num11;
							num12 ^= num12 << 13;
							num12 += 261075760;
							num12 ^= num12 >> 3;
							num12 += num12;
							num12 ^= num12 << 17;
							num12 += num13;
							num12 = (0xE14B7B37u ^ num12) - num12;
							num3 = num9 + (uint)(double)num12;
							if (i == num2 - 1 && num > 0)
							{
								uint num16 = num3 ^ num4;
								for (int k = 0; k < num; k++)
								{
									if (k > 0)
									{
										num7 <<= 8;
										num8 += 8;
									}
									array2[num6 + k] = (byte)((num16 & num7) >> num8);
								}
							}
							else
							{
								uint num17 = num3 ^ num4;
								array2[num6] = (byte)(num17 & 0xFF);
								array2[num6 + 1] = (byte)((num17 & 0xFF00) >> 8);
								array2[num6 + 2] = (byte)((num17 & 0xFF0000) >> 16);
								array2[num6 + 3] = (byte)((num17 & 0xFF000000u) >> 24);
							}
						}
						array = array2;
						array2 = null;
						int num18 = array.Length / 8;
						Vgrhe1oX1Y51IgHaENU vgrhe1oX1Y51IgHaENU = new Vgrhe1oX1Y51IgHaENU(new MemoryStream(array));
						for (int l = 0; l < num18; l++)
						{
							int key = vgrhe1oX1Y51IgHaENU.THhoUib5RT();
							int value = vgrhe1oX1Y51IgHaENU.THhoUib5RT();
							dictionary.Add(key, value);
						}
						vgrhe1oX1Y51IgHaENU.HLEo9XP593();
					}
					JW4oT2uGyP = dictionary;
				}
			}
			FieldInfo[] fields = typeFromHandle.GetFields(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.GetField);
			for (int m = 0; m < fields.Length; m++)
			{
				try
				{
					FieldInfo fieldInfo = fields[m];
					int metadataToken = fieldInfo.MetadataToken;
					int num19 = JW4oT2uGyP[metadataToken];
					bool flag = (num19 & 0x40000000) > 0;
					num19 &= 0x3FFFFFFF;
					MethodInfo methodInfo = (MethodInfo)Type.GetTypeFromHandle(AOEn85ozL7BrGktu5AT.IlA7DQriZgc(33555047)).Module.ResolveMethod(num19, typeFromHandle.GetGenericArguments(), new Type[0]);
					if (methodInfo.IsStatic)
					{
						fieldInfo.SetValue(null, Delegate.CreateDelegate(fieldInfo.FieldType, methodInfo));
						continue;
					}
					ParameterInfo[] parameters = methodInfo.GetParameters();
					int num20 = parameters.Length + 1;
					Type[] array3 = new Type[num20];
					if (methodInfo.DeclaringType.IsValueType)
					{
						array3[0] = methodInfo.DeclaringType.MakeByRefType();
					}
					else
					{
						array3[0] = Type.GetTypeFromHandle(AOEn85ozL7BrGktu5AT.IlA7DQriZgc(16777239));
					}
					for (int n = 0; n < parameters.Length; n++)
					{
						array3[n + 1] = parameters[n].ParameterType;
					}
					DynamicMethod dynamicMethod = new DynamicMethod(string.Empty, methodInfo.ReturnType, array3, typeFromHandle, skipVisibility: true);
					ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
					for (int num21 = 0; num21 < num20; num21++)
					{
						switch (num21)
						{
						default:
							iLGenerator.Emit(OpCodes.Ldarg_S, num21);
							break;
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

	private static uint quNqkhoXjI(uint P_0)
	{
		return (uint)"FvZ8GIQ84AQt6Wqfb4h".Length;
	}

	internal static void E3nqpVor3Y()
	{
		if (Debugger.IsAttached)
		{
			throw new Exception("Debugger Detected");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void EGGqIGASvj(object P_0, int P_1)
	{
		tdBe8cf2Nr3CuPB5Lex.pvgfRgLW1r(0, new object[2] { P_0, P_1 }, null);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static string MWUqsW1pSe(int P_0)
	{
		if (typeof(LetBIuqOruLeKeHSpX0).Assembly.GetName().Name == "HA_CTK")
			return HA_Bootstrap.DecodeOriginalString(P_0);
		if (((Array)zKgo41pfMi).Length == 0)
		{
			K9so8rLq55 = new List<string>();
			qURoOMF4QZ = new List<int>();
			EGGqIGASvj(((Assembly)n3fqMgW9m7).GetManifestResourceStream("EqLrsC6TQ6japDIUa1.cI5BOT7A1dsOslIMjc"), P_0);
		}
		if (iV2o7U8jK9 < 75)
		{
			MethodBase method = new StackFrame(1).GetMethod();
			if ((Assembly)n3fqMgW9m7 != method.DeclaringType.Assembly)
			{
				bool flag = false;
				string name = method.DeclaringType.Assembly.GetName().Name;
				AssemblyName[] referencedAssemblies = ((Assembly)n3fqMgW9m7).GetReferencedAssemblies();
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
			iV2o7U8jK9++;
		}
		lock (ATZoHDYjsj)
		{
			int num = BitConverter.ToInt32((byte[])zKgo41pfMi, P_0);
			if (num < qURoOMF4QZ.Count && qURoOMF4QZ[num] == P_0)
			{
				return K9so8rLq55[num];
			}
			try
			{
				v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
				byte[] array = new byte[num];
				Array.Copy((Array)zKgo41pfMi, P_0 + 4, array, 0, num);
				string text = Encoding.Unicode.GetString(array, 0, array.Length);
				K9so8rLq55.Add(text);
				qURoOMF4QZ.Add(P_0);
				Array.Copy(BitConverter.GetBytes(K9so8rLq55.Count - 1), 0, (Array)zKgo41pfMi, P_0, 4);
				return text;
			}
			catch
			{
			}
		}
		return "";
	}

	internal static string jMAqdJvitf(object P_0)
	{
		"o8H54EEhBG3HzNF5".Trim();
		byte[] array = Convert.FromBase64String((string)P_0);
		return Encoding.Unicode.GetString(array, 0, array.Length);
	}

	private static int BWEqxfCuCJ()
	{
		return 5;
	}

	private static void TbEqbGAq66()
	{
		try
		{
			RSACryptoServiceProvider.UseMachineKeyStore = true;
		}
		catch
		{
		}
	}

	private static Delegate Vhcq2B9RKb(IntPtr P_0, Type P_1)
	{
		return (Delegate)Type.GetTypeFromHandle(AOEn85ozL7BrGktu5AT.IlA7DQriZgc(16777620)).GetMethod("GetDelegateForFunctionPointer", new Type[2]
		{
			Type.GetTypeFromHandle(AOEn85ozL7BrGktu5AT.IlA7DQriZgc(16777283)),
			Type.GetTypeFromHandle(AOEn85ozL7BrGktu5AT.IlA7DQriZgc(16777260))
		}).Invoke(null, new object[2] { P_0, P_1 });
	}

	internal static object utWq3KotT3(object P_0)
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
	public static extern IntPtr MqSqa8Jive(string P_0);

	[DllImport("kernel32", CharSet = CharSet.Ansi, EntryPoint = "GetProcAddress")]
	public static extern IntPtr mwrqChTQGq(IntPtr P_0, string P_1);

	private static IntPtr wxTqGx9Vmh(IntPtr P_0, object P_1, uint P_2)
	{
		if (cBioI163mU == null)
		{
			cBioI163mU = (IafB1uo1UGXh1GEA5Zs)Marshal.GetDelegateForFunctionPointer(mwrqChTQGq(BrtYkO4if(), "Find ".Trim() + "ResourceA"), Type.GetTypeFromHandle(AOEn85ozL7BrGktu5AT.IlA7DQriZgc(33555056)));
		}
		return cBioI163mU(P_0, (string)P_1, P_2);
	}

	private static IntPtr I51qRMLNOJ(IntPtr P_0, uint P_1, uint P_2, uint P_3)
	{
		if (gi1oshxS52 == null)
		{
			gi1oshxS52 = (aJRlGPoq2b4vR5IGd03)Marshal.GetDelegateForFunctionPointer(mwrqChTQGq(BrtYkO4if(), "Virtual ".Trim() + "Alloc"), Type.GetTypeFromHandle(AOEn85ozL7BrGktu5AT.IlA7DQriZgc(33555057)));
		}
		return gi1oshxS52(P_0, P_1, P_2, P_3);
	}

	private static int E0ZqL2xOB4(IntPtr P_0, IntPtr P_1, [In][Out] byte[] P_2, uint P_3, out IntPtr P_4)
	{
		if (kgNodUeMPY == null)
		{
			kgNodUeMPY = (vM1GXsoo5cjA6lo40Zc)Marshal.GetDelegateForFunctionPointer(mwrqChTQGq(BrtYkO4if(), "Write ".Trim() + "Process ".Trim() + "Memory"), Type.GetTypeFromHandle(AOEn85ozL7BrGktu5AT.IlA7DQriZgc(33555058)));
		}
		return kgNodUeMPY(P_0, P_1, P_2, P_3, out P_4);
	}

	private static int LscqS0iH0O(IntPtr P_0, int P_1, int P_2, ref int P_3)
	{
		if (H4RoxsA9sB == null)
		{
			H4RoxsA9sB = (XVlOlGofWrFENjHEob4)Marshal.GetDelegateForFunctionPointer(mwrqChTQGq(BrtYkO4if(), "Virtual ".Trim() + "Protect"), Type.GetTypeFromHandle(AOEn85ozL7BrGktu5AT.IlA7DQriZgc(33555059)));
		}
		return H4RoxsA9sB(P_0, P_1, P_2, ref P_3);
	}

	private static IntPtr WyvqVxusCy(uint P_0, int P_1, uint P_2)
	{
		if (VkgobcRSwV == null)
		{
			VkgobcRSwV = (EUCYuWoukpgQmEcVnvC)Marshal.GetDelegateForFunctionPointer(mwrqChTQGq(BrtYkO4if(), "Open ".Trim() + "Process"), Type.GetTypeFromHandle(AOEn85ozL7BrGktu5AT.IlA7DQriZgc(33555060)));
		}
		return VkgobcRSwV(P_0, P_1, P_2);
	}

	private static int FpNqgsRJrh(IntPtr P_0)
	{
		if (rv6o2toGJM == null)
		{
			rv6o2toGJM = (zs6x81oAx8jiR6gBWl9)Marshal.GetDelegateForFunctionPointer(mwrqChTQGq(BrtYkO4if(), "Close ".Trim() + "Handle"), Type.GetTypeFromHandle(AOEn85ozL7BrGktu5AT.IlA7DQriZgc(33555061)));
		}
		return rv6o2toGJM(P_0);
	}

	[SpecialName]
	private static IntPtr BrtYkO4if()
	{
		if (gxro3oluja == IntPtr.Zero)
		{
			gxro3oluja = MqSqa8Jive("kernel ".Trim() + "32.dll");
		}
		return gxro3oluja;
	}

	private static byte[] KycqjFtLlv(object P_0)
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

	internal static Stream BXNqtXUjF1()
	{
		return new MemoryStream();
	}

	internal static byte[] p2sqhbp6DR(object P_0)
	{
		return ((MemoryStream)P_0).ToArray();
	}

	private static byte[] vORqXRRDuF(object P_0)
	{
		Stream stream = BXNqtXUjF1();
		SymmetricAlgorithm symmetricAlgorithm = MiNqPvw8MC();
		symmetricAlgorithm.Key = new byte[32]
		{
			117, 198, 208, 177, 148, 131, 254, 203, 36, 73,
			111, 84, 73, 133, 254, 79, 236, 208, 194, 15,
			24, 184, 152, 234, 61, 117, 175, 41, 57, 197,
			75, 128
		};
		symmetricAlgorithm.IV = new byte[16]
		{
			110, 31, 237, 36, 2, 227, 57, 253, 56, 181,
			159, 56, 159, 56, 39, 199
		};
		CryptoStream cryptoStream = new CryptoStream(stream, symmetricAlgorithm.CreateDecryptor(), CryptoStreamMode.Write);
		cryptoStream.Write((byte[])P_0, 0, ((Array)P_0).Length);
		cryptoStream.Close();
		byte[] result = p2sqhbp6DR(stream);
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		return result;
	}

	private byte[] ugrqEyBH67()
	{
		return null;
	}

	private byte[] IiFqi5XNhY()
	{
		return null;
	}

	private byte[] JpLqU2HcvV()
	{
		return null;
	}

	private byte[] Ebhq9GL0wu()
	{
		return null;
	}

	private byte[] mdqqelAx5Y()
	{
		_ = "bk3bYb56dgjrW3D9FBn".Length;
		return new byte[2] { 1, 2 };
	}

	private byte[] q2tq1PLVvd()
	{
		_ = "uTYQxlOYZEBt45HCoFZHK".Length;
		return new byte[2] { 1, 2 };
	}

	internal byte[] VtTqqrak1q()
	{
		_ = "5RF7Mqh0eFND3JYQ9qNI".Length;
		return new byte[2] { 1, 2 };
	}

	internal byte[] AHdqoFdHbk()
	{
		_ = "buLRv01p3rywtzNbXQ".Length;
		return new byte[2] { 1, 2 };
	}

	internal byte[] jGLqfsqMpr()
	{
		_ = "c1XSYDGfmhphp3Bbx".Length;
		return new byte[2] { 1, 2 };
	}

	internal byte[] KT0quitqEe()
	{
		_ = "LTvSiPpzTYAsgWGGJMw8T".Length;
		return new byte[2] { 1, 2 };
	}

	internal static object cTWdwX6yUnuy8WEeA6Ap(object P_0)
	{
		return ((Vgrhe1oX1Y51IgHaENU)P_0).mpep2xkqqr();
	}

	internal static void zgo7Ee6y9fcjGCyASkF9(object P_0, long P_1)
	{
		((Stream)P_0).Position = P_1;
	}

	internal static long HKquPp6ye5pHmYnwTSXG(object P_0)
	{
		return ((Stream)P_0).Length;
	}

	internal static object d5ptT66y13KpLeGXkCoC(object P_0, int P_1)
	{
		return ((Vgrhe1oX1Y51IgHaENU)P_0).i6ZoEpJOm4(P_1);
	}

	internal static void srSPPp6yqjVZwQBLKlQp(object P_0)
	{
		((Vgrhe1oX1Y51IgHaENU)P_0).HLEo9XP593();
	}

	internal static void LSYELB6yoaOvKARyYEpw(object P_0)
	{
		Array.Reverse((Array)P_0);
	}

	internal static object nayoJB6yf27nCtIXjfn9(object P_0)
	{
		return ((Assembly)P_0).GetName();
	}

	internal static object VRl2SZ6yuGBxd1Kw1fY0(object P_0)
	{
		return ((AssemblyName)P_0).GetPublicKeyToken();
	}

	internal static object HhAgrT6yAZdKjZK6xn1d()
	{
		return MiNqPvw8MC();
	}

	internal static void wwNVa96yMAVLBUtyDqsS(object P_0, CipherMode P_1)
	{
		((SymmetricAlgorithm)P_0).Mode = P_1;
	}

	internal static object p1CRvF6yJ5gHABcbKq8u(object P_0, object P_1, object P_2)
	{
		return ((SymmetricAlgorithm)P_0).CreateDecryptor((byte[])P_1, (byte[])P_2);
	}

	internal static object DUfHB96yrqvddv852fjJ()
	{
		return BXNqtXUjF1();
	}

	internal static void YOGCjP6ywQBNCQxTFmIm(object P_0, object P_1, int P_2, int P_3)
	{
		((Stream)P_0).Write((byte[])P_1, P_2, P_3);
	}

	internal static void Pw9MBB6yz0FOCqiXDIji(object P_0)
	{
		((CryptoStream)P_0).FlushFinalBlock();
	}

	internal static object mN6ka06FTvWajBnchvwF(object P_0)
	{
		return p2sqhbp6DR(P_0);
	}

	internal static void Sc7Fy16F6HT7gAp4s7po(object P_0)
	{
		((Stream)P_0).Close();
	}

	internal static object nVcfUx6F7SmwdgEW9b5V(object P_0)
	{
		return ((Assembly)P_0).EntryPoint;
	}

	internal static bool o3BbcA6FHVYlJh0KCUvD(object P_0, object P_1)
	{
		return (MethodInfo)P_0 == (MethodInfo)P_1;
	}

	internal static bool u7fNTL6yEiY53DEL5V7y()
	{
		return null == null;
	}

	internal static object vAm9Rr6yiJpsXBfE4ZaI()
	{
		return null;
	}

	internal static void qfBSMr6F4cnEVZ2qWrlU()
	{
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
	}

	internal static void gppY7N6FlyXX4cupUg7V(bool P_0)
	{
		RSACryptoServiceProvider.UseMachineKeyStore = P_0;
	}

	internal static Type w4nfpp6Fyh80mP7LagLv(RuntimeTypeHandle P_0)
	{
		return Type.GetTypeFromHandle(P_0);
	}

	internal static object XPMwkQ6FFoBynggFubba(object P_0)
	{
		return ((Assembly)P_0).Location;
	}

	internal static int j3orbT6FvkF8UTbBpxsY(object P_0)
	{
		return ((string)P_0).Length;
	}

	internal static object g3ieeI6FD3o5sZmNoCLy()
	{
		return SHA1.Create();
	}

	internal static object u0dd9L6FZP3j1yR6TjPV(object P_0)
	{
		return CryptoConfig.MapNameToOID((string)P_0);
	}

	internal static bool eRTTZo6FNenlCnveqPKm(object P_0)
	{
		return File.Exists((string)P_0);
	}

	internal static object IKJ7Ey6F0jWo5aXFrUt9(object P_0, object P_1)
	{
		return ((Assembly)P_0).GetManifestResourceStream((string)P_1);
	}

	internal static object oHDq0s6FPo0A87jwR6Mj(object P_0)
	{
		return ((Vgrhe1oX1Y51IgHaENU)P_0).mpep2xkqqr();
	}

	internal static void tG8MSp6FKJGWEjuWnqD4(object P_0, long P_1)
	{
		((Stream)P_0).Position = P_1;
	}

	internal static long AD2rwq6F5GONPxAYbRyv(object P_0)
	{
		return ((Stream)P_0).Length;
	}

	internal static object s3IGug6FmrSBAf6fME69(object P_0, int P_1)
	{
		return ((Vgrhe1oX1Y51IgHaENU)P_0).i6ZoEpJOm4(P_1);
	}

	internal static object Pskpvc6Fc5FvYLg4OoG2()
	{
		return MiNqPvw8MC();
	}

	internal static void ygit516FWypxmJbpjd2a(object P_0, CipherMode P_1)
	{
		((SymmetricAlgorithm)P_0).Mode = P_1;
	}

	internal static object yQ81Z96FYnDxTPEmySSv(object P_0, object P_1, object P_2)
	{
		return ((SymmetricAlgorithm)P_0).CreateDecryptor((byte[])P_1, (byte[])P_2);
	}

	internal static object MQyexK6FnEL0D8i8adH4()
	{
		return BXNqtXUjF1();
	}

	internal static void sNLwBn6FBR6ItJt1EOLL(object P_0, object P_1, int P_2, int P_3)
	{
		((Stream)P_0).Write((byte[])P_1, P_2, P_3);
	}

	internal static void koSIQg6Fk7cCrHd3la5D(object P_0)
	{
		((CryptoStream)P_0).FlushFinalBlock();
	}

	internal static object iVE9nK6FQTgw36S1PERs()
	{
		return Encoding.UTF8;
	}

	internal static object MNPHTN6FpPeg0E4Uo0Zw(object P_0)
	{
		return p2sqhbp6DR(P_0);
	}

	internal static object y044wi6FIYTBxmhOUPUD(object P_0, object P_1)
	{
		return ((Encoding)P_0).GetString((byte[])P_1);
	}

	internal static void iNqwiG6FsFBrs8sJ1dHa(object P_0, object P_1)
	{
		((AsymmetricAlgorithm)P_0).FromXmlString((string)P_1);
	}

	internal static void jQNH186FdraqFcZKJcn1(object P_0)
	{
		((Stream)P_0).Close();
	}

	internal static void hhbHsd6Fxu0exxiod6rX(object P_0)
	{
		((Vgrhe1oX1Y51IgHaENU)P_0).HLEo9XP593();
	}

	internal static void epn2UQ6Fbr9PG8tLJp2w(object P_0, object P_1, uint P_2, object P_3)
	{
		LHbqmAOQYk(P_0, P_1, P_2, P_3);
	}

	internal static ushort LVItyi6F28CV3bvHjK2G(object P_0)
	{
		return ((BinaryReader)P_0).ReadUInt16();
	}

	internal static int UHEuq96F3vbs7eqPHRTl(object P_0, object P_1, int P_2, int P_3)
	{
		return ((Stream)P_0).Read((byte[])P_1, P_2, P_3);
	}

	internal static void ql6XGi6FaglWcH1RtgfR(object P_0, object P_1, int P_2, int P_3)
	{
		Goxqcx9d19(P_0, P_1, P_2, P_3);
	}

	internal static long MrbyX66FCk76JEjZSCOf(object P_0)
	{
		return ((Stream)P_0).Position;
	}

	internal static uint Dd9wy46FGUGQDrW618Sb(object P_0)
	{
		return ((BinaryReader)P_0).ReadUInt32();
	}

	internal static uint YYTMA36FRZNvWyfSH6ln(uint P_0, int P_1, long P_2, object P_3)
	{
		return QEWqW0FuND(P_0, P_1, P_2, P_3);
	}

	internal static long Kq5v2c6FLBq0Daf6XrvJ(long P_0, long P_1)
	{
		return Math.Min(P_0, P_1);
	}

	internal static object YqZkL36FS1LC5yjJNEKX(object P_0, object P_1, int P_2, int P_3)
	{
		return ((HashAlgorithm)P_0).TransformFinalBlock((byte[])P_1, P_2, P_3);
	}

	internal static object xwrRXd6FV7eied5bR9oj(object P_0, int P_1)
	{
		return ((BinaryReader)P_0).ReadBytes(P_1);
	}

	internal static void gD4VJi6FgKdwGB8TcUEg(object P_0)
	{
		Array.Reverse((Array)P_0);
	}

	internal static object BHPnbR6FjFbGx7vX4aYD(object P_0)
	{
		return ((HashAlgorithm)P_0).Hash;
	}

	internal static bool IWYAog6Ft26gio1jbgVT(object P_0, object P_1, object P_2, object P_3)
	{
		return ((RSACryptoServiceProvider)P_0).VerifyHash((byte[])P_1, (string)P_2, (byte[])P_3);
	}

	internal static void dRVDLi6FhjClQhG8sJpn(object P_0)
	{
		((BinaryReader)P_0).Close();
	}

	internal static object vD5VUt6FXpOTreG7bQSr(object P_0)
	{
		return ((Assembly)P_0).GetName();
	}

	internal static object Ur0YOV6FEYyoPVY3SiSb(object P_0)
	{
		return ((AssemblyName)P_0).Name;
	}

	internal static object Wx90c36FiGwwHSARdl5r(object P_0, object P_1)
	{
		return (string)P_0 + (string)P_1;
	}

	internal static bool jMmaaN6F8NWrKtYU1Ojv()
	{
		return null == null;
	}

	internal static object k9YPb76FOVkIeyAC9DOJ()
	{
		return null;
	}
}
