using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using AoIBWWlDJbaf7LijnA;
using UWxvxUSU2ZrCqT9K8B;
using kcs_common;
using kcs_open_xml;

namespace EQL_2026;

internal sealed class EqlMdbReader
{
	private sealed class MdbUnits
	{
		internal readonly decimal LengthToMm;

		internal readonly decimal MassToTonnes;

		private static MdbUnits tMgrTYMKlD8io3wNAbcJ;

		internal MdbUnits(string value)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 11;
			int num5 = default;
			string text2 = default;
			uint num2 = default;
			string[] array = default;
			decimal num4 = default;
			string text = default;
			bool flag = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					if (num5 != 123)
					{
						if (num5 == 1103)
						{
							goto IL_003a;
						}
						goto case 87;
					}
					goto case 90;
				case 105:
					if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(-(-1358951997) ^ 0x739E367A ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
					{
						num = 7;
						break;
					}
					goto case 59;
				case 90:
					if (num2 != 4089894755u)
					{
						num = 42;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_75825a1123d44ff9880a1c310c7332c0 != 0)
						{
							num = 25;
						}
						break;
					}
					goto case 68;
				case 8:
				case 61:
					LengthToMm = 304.8m;
					num = 75;
					break;
				case 3:
				case 7:
				case 10:
				case 13:
				case 16:
				case 21:
				case 27:
				case 38:
				case 69:
				case 94:
				case 95:
					throw new InvalidDataException(Niq57rMycE4JFdwxcJa.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x202D3B63 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_654cdb41185e4b38b04079f7e9ca8239), array[1], oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C982BC2 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8388acb74f9246a6a712ab3e081058f6), Niq57rMycE4JFdwxcJa.LEeM75EXwO));
				case 37:
				case 67:
				case 75:
				case 100:
				case 113:
					MassToTonnes = nYCZUYl4aG8lmqOFhCQ.a2IMAhKXy5(num4, LengthToMm, nYCZUYl4aG8lmqOFhCQ.oTQlPLHgUA);
					num3 = 22;
					goto IL_0036;
				case 31:
				case 92:
					if (num2 != 552511116)
					{
						num = 66;
						break;
					}
					goto case 34;
				case 68:
					if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(-(-794673654) ^ 0x87CC2DC ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26d23ec0038b40e0a064a0c5ed4238b2), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
					{
						num = 24;
						break;
					}
					goto case 26;
				case 14:
					if (num2 != 3356228888u)
					{
						num = 40;
						break;
					}
					goto case 87;
				case 110:
					if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x42681EB4 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0)
					{
						num = 58;
						break;
					}
					goto case 0;
				case 0:
				case 6:
				case 12:
				case 17:
				case 24:
				case 30:
				case 36:
				case 42:
				case 47:
				case 63:
				case 65:
				case 76:
				case 78:
				case 83:
				case 84:
				case 96:
					throw new InvalidDataException(Niq57rMycE4JFdwxcJa.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x50ACEB58 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8af411ee5dde433481c130fc196fad5d), array[0], oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1458EFBA ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_85137e03914d4dd5bf2d9ef114cdf75e), Niq57rMycE4JFdwxcJa.LEeM75EXwO));
				case 29:
				case 44:
				case 45:
				case 99:
				case 101:
				case 103:
					text2 = UjHgXxWvoTThPXM5Z83.a2IMAhKXy5(hIAvwCwpxAjaN1kAUUo.a2IMAhKXy5(array[1], hIAvwCwpxAjaN1kAUUo.uaJwWPoxc9), UjHgXxWvoTThPXM5Z83.NnkWnAi3t4);
					num = 97;
					break;
				case 64:
				case 98:
					if (num2 != 477708296)
					{
						num = 72;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8ee95593b2424788b47a9f3cd62deb3f == 0)
						{
							num = 12;
						}
						break;
					}
					goto case 56;
				case 11:
				{
					char[] array2 = new char[3];
					NK6cKXIpjBWbHPp5OSh.a2IMAhKXy5(array2, __ldtoken(<PrivateImplementationDetails>.C015EAF4772EB1BC6DC782EDF33AC4B42C70EBB8226AEC4EF9E7E3F0BAAF8C76), NK6cKXIpjBWbHPp5OSh.cbZIWprifT);
					array = luNYh5IFSb5TDbOggsJ.a2IMAhKXy5(value, array2, StringSplitOptions.RemoveEmptyEntries, luNYh5IFSb5TDbOggsJ.I6cIllgKey);
					num = 79;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7adcbeb817fa4929853fb37f8f592444 == 0)
					{
						num = 77;
					}
					break;
				}
				case 114:
					if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x6033FE5E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_727a9d69a74141748dd8c564832171c8), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
					{
						num = 48;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74 != 0)
						{
							num = 96;
						}
						break;
					}
					goto case 115;
				case 41:
					throw new InvalidDataException(Niq57rMycE4JFdwxcJa.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5DB02918 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b), value, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x59BE93C7 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_327032f8671f495893e5d2c8f584669f), Niq57rMycE4JFdwxcJa.LEeM75EXwO));
				case 62:
					text = UjHgXxWvoTThPXM5Z83.a2IMAhKXy5(hIAvwCwpxAjaN1kAUUo.a2IMAhKXy5(array[0], hIAvwCwpxAjaN1kAUUo.uaJwWPoxc9), UjHgXxWvoTThPXM5Z83.NnkWnAi3t4);
					num = 52;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5bbeb146c5f64295a6992e07dad8c234 == 0)
					{
						num = 112;
					}
					break;
				case 32:
				case 81:
					LengthToMm = 1m;
					num = 67;
					break;
				case 54:
					if (!flag)
					{
						num = 62;
						break;
					}
					goto case 41;
				case 97:
					num2 = <PrivateImplementationDetails>.ComputeStringHash(text2);
					num = 85;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_21bed68c0002435fb65b58aacd1f19d5 != 0)
					{
						num = 26;
					}
					break;
				case 77:
					flag = array.Length < 2;
					num = 54;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_654cdb41185e4b38b04079f7e9ca8239 == 0)
					{
						num = 97;
					}
					break;
				case 104:
				case 109:
					if (num2 <= 2201499127u)
					{
						num = 38;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5e1365de87204464bacf07d3d8e66ce5 == 0)
						{
							num = 82;
						}
						break;
					}
					goto case 93;
				case 59:
					LengthToMm = 25.4m;
					num = 37;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_92152a77b07a4a0ab56f5c69b2c26222 != 0)
					{
						num = 23;
					}
					break;
				case 15:
				case 53:
					if (num2 != 1410536189)
					{
						num = 74;
						break;
					}
					goto case 105;
				case 5:
				case 25:
					if (num2 != 2142014600)
					{
						num = 20;
						break;
					}
					goto case 48;
				case 40:
				case 57:
					if (num2 != 4179985685u)
					{
						num = 38;
						break;
					}
					goto case 46;
				case 72:
					num4 = 4448.2216152605m;
					num = 45;
					break;
				case 2:
				case 19:
					num4 = 4.4482216152605m;
					num = 62;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e9bd07a0a41c49f5839ecb9b9e9a0320 == 0)
					{
						num = 101;
					}
					break;
				case 22:
					return;
				case 93:
					if (num2 != 3406561745u)
					{
						num = 33;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_39a7700ff60d4b8d94cfd3ef07b35e35 == 0)
						{
							num = 4;
						}
						break;
					}
					goto case 114;
				case 86:
					num4 = 1000m;
					num = 80;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1412cd9ee91b49159eadee5aaf0cc73e != 0)
					{
						num = 103;
					}
					break;
				case 55:
					if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C2FD67F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fc3e359f329e4c488e7c2640cbf74e4a), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0)
					{
						num = 81;
						break;
					}
					goto case 3;
				case 39:
					if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3560EACA ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
					{
						num3 = 47;
						goto IL_0036;
					}
					goto case 23;
				case 108:
					if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5DB02860 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
					{
						num = 36;
						break;
					}
					goto case 2;
				case 48:
					if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x58FC2D6E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
					{
						num = 65;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1742c1afb37b430aa0b0be238f8c0c66 != 0)
						{
							num = 85;
						}
						break;
					}
					goto case 72;
				case 56:
					if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x58FC2D9E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
					{
						goto case 0;
					}
					num = 23;
					break;
				case 43:
					if (num2 <= 477708296)
					{
						num = 107;
						break;
					}
					goto case 73;
				case 85:
					if (num2 > 1625881374)
					{
						num = 100;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8ee95593b2424788b47a9f3cd62deb3f == 0)
						{
							num = 89;
						}
						break;
					}
					goto case 79;
				case 1:
					if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x42681E4E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
					{
						num = 30;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_43fcd0acff5f407b8a6902bd157cd1d7 == 0)
						{
							num = 83;
						}
						break;
					}
					goto case 72;
				case 28:
				case 74:
					if (num2 != 1625881374)
					{
						num = 95;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_412fb95ee2a4497c999dbb37319dd133 != 0)
						{
							num = 19;
						}
						break;
					}
					goto case 80;
				case 4:
					if (num2 > 703509687)
					{
						num = 109;
						break;
					}
					goto case 43;
				case 34:
					if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x406A974 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f38bb77b0d0142a394e80370db1355b1), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
					{
						num = 63;
						break;
					}
					goto case 86;
				case 87:
					if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x143B604F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_381ce62cb14c42989d04430588000eb5), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
					{
						num3 = 27;
						goto IL_0036;
					}
					goto case 52;
				case 88:
					if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1857C473 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_542d3ac68f3d4952ba7ad9a9b017747a), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
					{
						num = 6;
						break;
					}
					goto case 26;
				case 18:
				case 70:
					LengthToMm = 10m;
					num3 = 113;
					goto IL_0036;
				case 52:
					LengthToMm = 1000m;
					num3 = 100;
					goto IL_0036;
				case 80:
					if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x2361C05F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
					{
						num = 13;
						break;
					}
					goto case 59;
				case 20:
				case 106:
					if (num2 != 2201499127u)
					{
						num = 78;
						break;
					}
					goto case 108;
				case 73:
					if (num2 != 525067422)
					{
						num = 92;
						break;
					}
					goto case 39;
				case 66:
				case 102:
					if (num2 != 703509687)
					{
						num = 76;
						break;
					}
					goto case 88;
				case 51:
					if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x14588886 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_85137e03914d4dd5bf2d9ef114cdf75e), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
					{
						goto case 3;
					}
					num = 18;
					break;
				case 60:
					if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x59C4127B ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
					{
						goto case 3;
					}
					num = 8;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8 == 0)
					{
						num = 84;
					}
					break;
				case 33:
				case 91:
					if (num2 != 3987551755u)
					{
						num3 = 123;
						goto IL_0036;
					}
					goto case 1;
				case 50:
				case 111:
					if (num2 != 2212112301u)
					{
						num = 10;
						break;
					}
					goto case 51;
				case 115:
					num4 = 1m;
					num = 13;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0e9df7fe458843499d5917e26bbfb230 == 0)
					{
						num = 99;
					}
					break;
				case 71:
				case 89:
					if (num2 <= 2212112301u)
					{
						num = 109;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_43fcd0acff5f407b8a6902bd157cd1d7 == 0)
						{
							num = 35;
						}
						break;
					}
					goto case 14;
				case 79:
					if (num2 != 1071631567)
					{
						num = 53;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5471f14101f5445fbfa95043d395d85c != 0)
						{
							num = 118;
						}
						break;
					}
					goto case 55;
				case 26:
					num4 = 9.80665m;
					num3 = 29;
					goto IL_0036;
				case 35:
					if (num2 != 2027117207)
					{
						num = 50;
						break;
					}
					goto case 60;
				case 82:
					if (num2 != 1726105803)
					{
						num = 25;
						break;
					}
					goto case 9;
				case 46:
					if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x60B93696 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c85998cf6154dcc9ae7714457b48572), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
					{
						num = 16;
						break;
					}
					goto case 8;
				case 23:
				case 49:
				case 58:
					num4 = 9806.65m;
					num3 = 44;
					goto IL_0036;
				case 9:
					if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x57C89B2B ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fd481fd2908a406cb19d32969bd32d3f), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
					{
						goto case 0;
					}
					num3 = 19;
					goto IL_0036;
				case 107:
					if (num2 != 452286687)
					{
						num3 = 98;
						goto IL_0036;
					}
					goto case 110;
				case 112:
					{
						num2 = <PrivateImplementationDetails>.ComputeStringHash(text);
						num = 16;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_654cdb41185e4b38b04079f7e9ca8239 != 0)
						{
							num = 4;
						}
						break;
					}
					IL_003a:
					num = num5;
					break;
					IL_0036:
					num5 = num3;
					goto IL_003a;
				}
			}
		}

		static MdbUnits()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool EWuQFEMKR9atawoltugp()
		{
			return tMgrTYMKlD8io3wNAbcJ == null;
		}

		internal static MdbUnits YgOqnPMKsomsPIxqjC1s()
		{
			return tMgrTYMKlD8io3wNAbcJ;
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _Closure$__
	{
		public static readonly _Closure$__ $I;

		public static Func<IGrouping<string, DataRow>, string> $I6-1;

		public static Func<IGrouping<string, DataRow>, List<DataRow>> $I6-2;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Story_byMass, int> $I6-9;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info_3D, int> $I7-1;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Building_Mode_3D, int> $I8-3;

		public static Func<string, string> $I9-1;

		public static Func<DataTable, string> $I11-0;

		public static Func<DataColumn, string> $I13-0;

		public static Func<char, bool> $I15-0;

		private static _Closure$__ PXxaAfMKYAR3d0QNRxaD;

		public _Closure$__()
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 0;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a103df5f23084bee91990aeb0194f533 != 0)
			{
				num = 5;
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

		static _Closure$__()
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
						case 0:
							return;
						case 3:
							goto end_IL_0010;
						case 1:
							oMu6jVbdhHEH79DDhU.u1hOixwpQ();
							num3 = 3;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9f98c0f835634307bd118b6568f50285 == 0)
							{
								num3 = 8;
							}
							continue;
						case 2:
							oMu6jVbdhHEH79DDhU.n8kD0qL3P();
							num3 = 1;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_652718453af2435f971874d64c44ff51 == 0)
							{
								num3 = 1;
							}
							continue;
						}
						switch (num2)
						{
						case 991:
							break;
						default:
							return;
						case 10:
							$I = new _Closure$__();
							num3 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5471f14101f5445fbfa95043d395d85c != 0)
							{
								num3 = 0;
							}
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				gttro5yuWySr2hbdEM.kAA5ah4jrN0();
				num = 10;
				if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147 == 0)
				{
					num = 3;
				}
			}
		}

		[SpecialName]
		internal string _Lambda$__6-1(IGrouping<string, DataRow> group)
		{
			int num = 1;
			string key = default;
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
						key = group.Key;
						num2 = 4;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a8cbbfb863c64346bfaf20e80aac45e3 != 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
						return key;
					}
					break;
				}
			}
		}

		[SpecialName]
		internal List<DataRow> _Lambda$__6-2(IGrouping<string, DataRow> group)
		{
			int num = 2;
			List<DataRow> result = default;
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
						result = group.ToList();
						num2 = 5;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5471f14101f5445fbfa95043d395d85c == 0)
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
					return result;
				}
			}
		}

		[SpecialName]
		internal int _Lambda$__6-9(kcs_common.clsSYS_TYPE.cSTR_Story_byMass story)
		{
			int num = 2;
			int level = default;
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
						level = story.level;
						num2 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_178f8207b4514341a032bc8eb1342574 != 0)
						{
							num2 = 6;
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
					return level;
				}
			}
		}

		[SpecialName]
		internal int _Lambda$__7-1(kcs_common.clsSYS_TYPE.cSTR_Mode_Info_3D mode)
		{
			int num = 2;
			int mode_id = default;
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
						mode_id = mode.mode_id;
						num2 = 3;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_97762fe2c96f485ab539132782a3e7b9 == 0)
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
					return mode_id;
				}
			}
		}

		[SpecialName]
		internal int _Lambda$__8-3(kcs_common.clsSYS_TYPE.cSTR_Building_Mode_3D shape)
		{
			int num = 2;
			int order_id = default;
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
						order_id = shape.order_id;
						num2 = 7;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8476d5bd7b7a4f95b9278cbf5abf9d5a == 0)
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
					return order_id;
				}
			}
		}

		[SpecialName]
		internal string _Lambda$__9-1(string value)
		{
			int num = 1;
			string result = default;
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
						result = value;
						num2 = 6;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_56157d04da3845d19c8f556c82ee3a1b == 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
						break;
					}
					goto IL_007f;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_007f;
					IL_007f:
					return result;
				}
			}
		}

		[SpecialName]
		internal string _Lambda$__11-0(DataTable item)
		{
			int num = 2;
			string result = default;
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
						return result;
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
					result = NCjiOelC3LPLjxvXN2y.a2IMAhKXy5(item, NCjiOelC3LPLjxvXN2y.fIDlaVe3Ws);
					num2 = 1;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1742c1afb37b430aa0b0be238f8c0c66 != 0)
					{
						num2 = 7;
					}
				}
			}
		}

		[SpecialName]
		internal string _Lambda$__13-0(DataColumn column)
		{
			int num = 2;
			string result = default;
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
						result = aOEUEbR66hQ8iJsRTqn.a2IMAhKXy5(column, aOEUEbR66hQ8iJsRTqn.MO4RUxpG86);
						num2 = 2;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_83afcf83167f4b21a52c8dfb0b67367d != 0)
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

		[SpecialName]
		internal bool _Lambda$__15-0(char character)
		{
			int num = 2;
			bool result = default;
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
						result = X3MZj7IR2bAbIqN4qZg.a2IMAhKXy5(character, X3MZj7IR2bAbIqN4qZg.fD2IsSFL7q);
						num2 = 3;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b60e4da72d1a4e7c8c828c8a979a382a == 0)
						{
							num2 = 1;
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

		internal static bool wLdLgPMKtEt8wOhV1XX9()
		{
			return PXxaAfMKYAR3d0QNRxaD == null;
		}

		internal static _Closure$__ bBS3GEMKiqaDvTEFmmdh()
		{
			return PXxaAfMKYAR3d0QNRxaD;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__14-0
	{
		public string $VB$Local_aliasName;

		private static _Closure$__14-0 flHW88MKxSe0H1jASRdQ;

		public _Closure$__14-0(_Closure$__14-0 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 2;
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
					$VB$Local_aliasName = arg0.$VB$Local_aliasName;
					num = 4;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1742c1afb37b430aa0b0be238f8c0c66 == 0)
					{
						num = 1;
					}
					break;
				case 2:
					if (arg0 != null)
					{
						num = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09e685c7661a4b979c0e96f1c3bca162 == 0)
						{
							num = 6;
						}
						break;
					}
					return;
				case 1:
					return;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__0(string name)
		{
			int num = 1;
			bool result = default;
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
						return result;
					case 1:
						result = vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(Key(name), Key($VB$Local_aliasName), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0;
						num2 = 4;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5da19d49f2824fb9abc69b0ba18b61ec == 0)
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

		static _Closure$__14-0()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool Ig4eHmMKOeNA0R1KYywc()
		{
			return flHW88MKxSe0H1jASRdQ == null;
		}

		internal static _Closure$__14-0 fQGt0MMKAZxb13kUEYpG()
		{
			return flHW88MKxSe0H1jASRdQ;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__6-0
	{
		public string $VB$Local_pointStory;

		public string $VB$Local_storyCol;

		public string $VB$Local_massXCol;

		public string $VB$Local_massYCol;

		public string $VB$Local_pointX;

		public string $VB$Local_pointY;

		public Func<DataRow, string> $I3;

		public Func<DataRow, bool> $I4;

		public Func<DataRow, decimal> $I5;

		public Func<DataRow, decimal> $I6;

		public Func<DataRow, decimal> $I7;

		public Func<DataRow, decimal> $I8;

		internal static _Closure$__6-0 JH7YIKMKIY9YjNG1FJfG;

		public _Closure$__6-0(_Closure$__6-0 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 7;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272 != 0)
			{
				num = 7;
			}
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num3 != 15)
					{
						if (num3 == 995)
						{
							goto IL_004e;
						}
						goto case 4;
					}
					return;
				case 1:
					$VB$Local_storyCol = arg0.$VB$Local_storyCol;
					num = 4;
					break;
				case 7:
					if (arg0 == null)
					{
						int num2 = 15;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc == 0)
						{
							num2 = 15;
						}
						num3 = num2;
						goto IL_004e;
					}
					goto case 5;
				case 5:
					$VB$Local_pointStory = arg0.$VB$Local_pointStory;
					num = 1;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc == 0)
					{
						num = 4;
					}
					break;
				case 0:
					$VB$Local_massYCol = arg0.$VB$Local_massYCol;
					num = 6;
					break;
				case 4:
					$VB$Local_massXCol = arg0.$VB$Local_massXCol;
					num = 14;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e83583ff7cc54e158aa39b5aee0d65ef == 0)
					{
						num = 0;
					}
					break;
				case 3:
					$VB$Local_pointY = arg0.$VB$Local_pointY;
					num = 2;
					break;
				case 6:
					$VB$Local_pointX = arg0.$VB$Local_pointX;
					num = 3;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1def323183e1423981730eef514abc0c == 0)
					{
						num = 12;
					}
					break;
				case 2:
					return;
					IL_004e:
					num = num3;
					break;
				}
			}
		}

		[SpecialName]
		internal string _Lambda$__0(DataRow row)
		{
			int num = 1;
			string result = default;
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
						result = Text(row, $VB$Local_pointStory);
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6b61ab3c28a4400d8bbbbf5e85402711 != 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
						break;
					}
					goto IL_008a;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_008a;
					IL_008a:
					return result;
				}
			}
		}

		[SpecialName]
		internal string _Lambda$__3(DataRow row)
		{
			int num = 2;
			string result = default;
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
						result = Text(row, $VB$Local_storyCol);
						num2 = 5;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_92152a77b07a4a0ab56f5c69b2c26222 == 0)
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

		[SpecialName]
		internal bool _Lambda$__4(DataRow item)
		{
			int num = 3;
			bool result = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3;
					switch (num2)
					{
					default:
						if (num == 991)
						{
							goto end_IL_0014;
						}
						goto case 0;
					case 0:
					case 1:
						return result;
					case 3:
						if (qgeFBnwOMjUiYwnybUD.a2IMAhKXy5(Number(item, $VB$Local_massXCol), 0m, qgeFBnwOMjUiYwnybUD.zQdwA9oUix) == 0)
						{
							num2 = 2;
							continue;
						}
						num3 = 1;
						break;
					case 2:
						num3 = ((qgeFBnwOMjUiYwnybUD.a2IMAhKXy5(Number(item, $VB$Local_massYCol), 0m, qgeFBnwOMjUiYwnybUD.zQdwA9oUix) != 0) ? 1 : 0);
						break;
					}
					result = (byte)num3 != 0;
					num2 = 5;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1b383844e0d14de78f5fdc9953ffb536 == 0)
					{
						num2 = 0;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		[SpecialName]
		internal decimal _Lambda$__5(DataRow p)
		{
			int num = 2;
			decimal result = default;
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
						result = Number(p, $VB$Local_pointX);
						num2 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fd481fd2908a406cb19d32969bd32d3f == 0)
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

		[SpecialName]
		internal decimal _Lambda$__6(DataRow p)
		{
			int num = 2;
			decimal result = default;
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
						result = Number(p, $VB$Local_pointX);
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a3d4f0fea2d7489187312f773a1e509c == 0)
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

		[SpecialName]
		internal decimal _Lambda$__7(DataRow p)
		{
			int num = 1;
			decimal result = default;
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
						result = Number(p, $VB$Local_pointY);
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a7bdd8476e62492491219ccc9fb0d106 != 0)
						{
							num2 = 4;
						}
						continue;
					case 0:
					case 2:
						break;
					}
					goto IL_0066;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0066;
					IL_0066:
					return result;
				}
			}
		}

		[SpecialName]
		internal decimal _Lambda$__8(DataRow p)
		{
			int num = 2;
			decimal result = default;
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
						result = Number(p, $VB$Local_pointY);
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_21bed68c0002435fb65b58aacd1f19d5 == 0)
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

		static _Closure$__6-0()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool hwXldqMKrZoFYpTFJYP9()
		{
			return JH7YIKMKIY9YjNG1FJfG == null;
		}

		internal static _Closure$__6-0 uHYHD2MKefo5bZ7vvaB1()
		{
			return JH7YIKMKIY9YjNG1FJfG;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__7-0
	{
		public int $VB$Local_id;

		internal static _Closure$__7-0 CeA3odMKhDEstiAVQbGR;

		public _Closure$__7-0(_Closure$__7-0 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 1;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e072410bf60c4cac9be6a9a3dee5bd0b != 0)
			{
				num = 4;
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
				case 1:
					if (arg0 != null)
					{
						num = 7;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_bb3caa27be0b4e91a58cc9d67f6ce8d7 == 0)
						{
							num = 0;
						}
						break;
					}
					return;
				case 0:
					$VB$Local_id = arg0.$VB$Local_id;
					num = 2;
					break;
				case 2:
					return;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__0(kcs_common.clsSYS_TYPE.cSTR_Mode_Info_3D mode)
		{
			int num = 2;
			bool result = default;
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
						return result;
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
					result = mode.mode_id == $VB$Local_id;
					num2 = 7;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c6ab011f0c3e4c3a9a38042f8a20a556 != 0)
					{
						num2 = 1;
					}
				}
			}
		}

		static _Closure$__7-0()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool sZ9OekMKVW7NB2rZELdX()
		{
			return CeA3odMKhDEstiAVQbGR == null;
		}

		internal static _Closure$__7-0 SsTc7HMKJmsfhJesGQe2()
		{
			return CeA3odMKhDEstiAVQbGR;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__8-0
	{
		public string $VB$Local_caseCol;

		public EqlMdbModel $VB$Local_result;

		public string $VB$Local_stepTypeCol;

		public string $VB$Local_storyCol;

		public string $VB$Local_diaphragmCol;

		public string $VB$Local_stepCol;

		private static _Closure$__8-0 LirS1KMKvdpn3fAVS54b;

		public _Closure$__8-0(_Closure$__8-0 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 2;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc == 0)
			{
				num = 4;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					switch (num2)
					{
					case 994:
						break;
					default:
						return;
					case 14:
						$VB$Local_stepTypeCol = arg0.$VB$Local_stepTypeCol;
						num = 6;
						goto end_IL_0052;
					}
					goto IL_004e;
				case 3:
					$VB$Local_caseCol = arg0.$VB$Local_caseCol;
					num = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b4dec0fece9d45a0a21461b8fd92feff == 0)
					{
						num = 6;
					}
					break;
				case 4:
					$VB$Local_diaphragmCol = arg0.$VB$Local_diaphragmCol;
					num = 5;
					break;
				case 0:
					$VB$Local_result = arg0.$VB$Local_result;
					num2 = 14;
					goto IL_004e;
				case 6:
					$VB$Local_storyCol = arg0.$VB$Local_storyCol;
					num = 4;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_39a7700ff60d4b8d94cfd3ef07b35e35 == 0)
					{
						num = 1;
					}
					break;
				case 2:
					if (arg0 != null)
					{
						num = 3;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e306c584a5494ba5a54ede7ceadbc1c8 != 0)
						{
							num = 3;
						}
						break;
					}
					return;
				case 5:
					$VB$Local_stepCol = arg0.$VB$Local_stepCol;
					num = 1;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_92152a77b07a4a0ab56f5c69b2c26222 != 0)
					{
						num = 12;
					}
					break;
				case 1:
					return;
					IL_004e:
					num = num2;
					break;
					end_IL_0052:
					break;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__0(DataRow row)
		{
			int num = 4;
			bool result = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3;
					switch (num2)
					{
					default:
						if (num == 992)
						{
							goto end_IL_0014;
						}
						goto case 0;
					case 0:
					case 1:
						return result;
					case 4:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(Text(row, $VB$Local_caseCol), $VB$Local_result.ModalCase, false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							num2 = 3;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6311a989405e498db2a770e107dfd326 != 0)
							{
								num2 = 1;
							}
							continue;
						}
						goto case 2;
					case 2:
						num3 = (cI0ZbCwkwGagGoDHF7K.a2IMAhKXy5(Text(row, $VB$Local_stepTypeCol), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x763969F5 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09a053cee5894480b61e164087000041), StringComparison.OrdinalIgnoreCase, cI0ZbCwkwGagGoDHF7K.kmnw0hDXbk) ? 1 : 0);
						break;
					case 3:
						num3 = 0;
						break;
					}
					result = (byte)num3 != 0;
					num2 = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_39a7700ff60d4b8d94cfd3ef07b35e35 == 0)
					{
						num2 = 3;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		static _Closure$__8-0()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool fPM0EeMKnxNXQaip8ilF()
		{
			return LirS1KMKvdpn3fAVS54b == null;
		}

		internal static _Closure$__8-0 iP0QUYMKSV6aS3cNLi5B()
		{
			return LirS1KMKvdpn3fAVS54b;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__8-1
	{
		public kcs_common.clsSYS_TYPE.cSTR_Story_byMass $VB$Local_story;

		public _Closure$__8-2 $VB$NonLocal_$VB$Closure_3;

		internal static _Closure$__8-1 fnwSvMMKbs44BsoFt2vA;

		public _Closure$__8-1(_Closure$__8-1 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 1;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89d60ce94234429f9b84e9139496c063 != 0)
			{
				num = 0;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 991)
					{
						num = num2;
						continue;
					}
					return;
				case 1:
					return;
				case 0:
					if (arg0 == null)
					{
						num = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0e9df7fe458843499d5917e26bbfb230 == 0)
						{
							num = 1;
						}
						continue;
					}
					break;
				case 3:
					return;
				case 2:
					break;
				}
				$VB$Local_story = arg0.$VB$Local_story;
				num = 3;
			}
		}

		[SpecialName]
		internal bool _Lambda$__1(DataRow row)
		{
			int num = 1;
			bool result = default;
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
							if (num2 != 12)
							{
								if (num2 == 993)
								{
									goto end_IL_0014;
								}
								goto case 3;
							}
							goto case 0;
						case 4:
							if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(Text(row, $VB$NonLocal_$VB$Closure_3.$VB$NonLocal_$VB$Closure_2.$VB$Local_diaphragmCol), $VB$NonLocal_$VB$Closure_3.$VB$NonLocal_$VB$Closure_2.$VB$Local_result.Diaphragms[$VB$Local_story.label], false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
							{
								goto end_IL_0010;
							}
							goto case 3;
						case 1:
							if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(Text(row, $VB$NonLocal_$VB$Closure_3.$VB$NonLocal_$VB$Closure_2.$VB$Local_storyCol), $VB$Local_story.label, false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
							{
								num3 = 0;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a7e93f140e34f2f9bb4d953918927ba == 0)
								{
									num3 = 7;
								}
								continue;
							}
							goto case 4;
						case 3:
							num4 = ((ModeNumber(row, $VB$NonLocal_$VB$Closure_3.$VB$NonLocal_$VB$Closure_2.$VB$Local_stepCol) == $VB$NonLocal_$VB$Closure_3.$VB$Local_mode.mode_id) ? 1 : 0);
							break;
						case 2:
						case 5:
							return result;
						case 0:
							num4 = 0;
							break;
						}
						result = (byte)num4 != 0;
						num3 = 2;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_60c27996954b47b3b7fee9a886c389f7 == 0)
						{
							num3 = 3;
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

		static _Closure$__8-1()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool bF2rShMKkZg9npRnfFiJ()
		{
			return fnwSvMMKbs44BsoFt2vA == null;
		}

		internal static _Closure$__8-1 wEGwd5MK0VxNpoEveio8()
		{
			return fnwSvMMKbs44BsoFt2vA;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__8-2
	{
		public kcs_common.clsSYS_TYPE.cSTR_Mode_Info_3D $VB$Local_mode;

		public _Closure$__8-0 $VB$NonLocal_$VB$Closure_2;

		internal static _Closure$__8-2 n9ibHjMK4hYCnEfA5Ugf;

		public _Closure$__8-2(_Closure$__8-2 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 0;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_55668c2deeea46a4b83d17b48b2b82e0 == 0)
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
					goto case 2;
				case 2:
					$VB$Local_mode = arg0.$VB$Local_mode;
					num = 2;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_edd4e2176d4848c0a1ef66ee0bd153a2 == 0)
					{
						num = 1;
					}
					break;
				case 0:
					if (arg0 != null)
					{
						num = 2;
						break;
					}
					return;
				case 1:
					return;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__2(kcs_common.clsSYS_TYPE.cSTR_Building_Mode_3D shape)
		{
			int num = 2;
			bool result = default;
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
						result = shape.mode_id == $VB$Local_mode.mode_id;
						num2 = 4;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e9bd07a0a41c49f5839ecb9b9e9a0320 == 0)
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

		static _Closure$__8-2()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool uKUp1aMKPuoqjxIy6wqF()
		{
			return n9ibHjMK4hYCnEfA5Ugf == null;
		}

		internal static _Closure$__8-2 juf3YpMK6uHCU2ZjkbRl()
		{
			return n9ibHjMK4hYCnEfA5Ugf;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__9-0
	{
		public string $VB$Local_name;

		internal static _Closure$__9-0 onfdqwMKU8Ddo0aBBLVx;

		public _Closure$__9-0()
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 4;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fd481fd2908a406cb19d32969bd32d3f != 0)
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

		[SpecialName]
		internal string _Lambda$__0(DataRow row)
		{
			int num = 1;
			string result = default;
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
						result = Text(row, $VB$Local_name);
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9b5794dd1dd046a89132681b412df2f4 == 0)
						{
							num2 = 7;
						}
						continue;
					case 0:
					case 2:
						return result;
					}
					break;
				}
			}
		}

		static _Closure$__9-0()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool sv6stVMKCZu0Jjqy13nq()
		{
			return onfdqwMKU8Ddo0aBBLVx == null;
		}

		internal static _Closure$__9-0 jNh2s6MKauZNZ10C2uG8()
		{
			return onfdqwMKU8Ddo0aBBLVx;
		}
	}

	private static readonly string[][] TableAliases;

	private static EqlMdbReader agiJVmM8Ik3E3P9doNLH;

	static EqlMdbReader()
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
					case 0:
						gttro5yuWySr2hbdEM.kAA5ah4jrN0();
						num3 = 4;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_edd4e2176d4848c0a1ef66ee0bd153a2 == 0)
						{
							num3 = 1;
						}
						continue;
					case 2:
						return;
					case 1:
						TableAliases = new string[7][]
						{
							new string[2]
							{
								oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x385388A ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_652718453af2435f971874d64c44ff51),
								oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x521B4C49 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74)
							},
							new string[3]
							{
								oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7AA2C44C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_ca35b23a1907459f88d853b297d9f394),
								oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7F03888B ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89d60ce94234429f9b84e9139496c063),
								oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7F0388CD ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89d60ce94234429f9b84e9139496c063)
							},
							new string[1] { oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x6FB3FC76 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_923d79ee7015433cb891f259df2e6387) },
							new string[1] { oMu6jVbdhHEH79DDhU.iX38Xvt6D(-(-1237679591) ^ 0x4BB51037 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9b5794dd1dd046a89132681b412df2f4) },
							new string[1] { oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x143B15DD ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_381ce62cb14c42989d04430588000eb5) },
							new string[1] { oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5FD2ED5C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1412cd9ee91b49159eadee5aaf0cc73e) },
							new string[2]
							{
								oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3FAC43D6 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111),
								oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x59BE8053 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_327032f8671f495893e5d2c8f584669f)
							}
						};
						num3 = 2;
						continue;
					case 3:
						goto end_IL_0010;
					}
					switch (num2)
					{
					case 991:
						break;
					default:
						return;
					case 10:
						oMu6jVbdhHEH79DDhU.u1hOixwpQ();
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_92152a77b07a4a0ab56f5c69b2c26222 != 0)
						{
							num3 = 0;
						}
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
			num = 10;
		}
	}

	private EqlMdbReader()
	{
		oMu6jVbdhHEH79DDhU.u1hOixwpQ();
		gttro5yuWySr2hbdEM.kAA5ah4jrN0();
		base..ctor();
		int num = 1;
		if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_90c834698b324b3b90fd024759a1054b == 0)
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

	internal static List<string> ListModalCases(string filePath)
	{
		int num = 1;
		List<string> result = default;
		KCS_MDB_Reader kCS_MDB_Reader = default;
		int num4 = default;
		int num6 = default;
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
					return result;
				case 0:
					try
					{
						DataTable table = ReadTable(kCS_MDB_Reader, TableAliases[5], required: true);
						int num3 = 3;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5e0c81ae8a9647dcb11a784af88818d1 == 0)
						{
							num3 = 0;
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
								result = Cases(table);
								num3 = 1;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_327032f8671f495893e5d2c8f584669f == 0)
								{
									num3 = 5;
								}
								continue;
							case 1:
								break;
							}
							break;
						}
					}
					finally
					{
						int num5;
						if (kCS_MDB_Reader == null)
						{
							num5 = 2;
							goto IL_00ef;
						}
						goto IL_0137;
						IL_0137:
						bMGivKwoMtiCo7Sxhhv.a2IMAhKXy5(kCS_MDB_Reader, bMGivKwoMtiCo7Sxhhv.FpewMLvYT4);
						num5 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e35f85127ba7437ea90d0fda1f236a3d != 0)
						{
							num5 = 1;
						}
						goto IL_00ef;
						IL_00ef:
						while (true)
						{
							switch (num5)
							{
							default:
								if (num6 == 990)
								{
									goto IL_00eb;
								}
								break;
							case 2:
								goto end_IL_00ef;
							case 0:
								break;
							case 1:
								goto end_IL_00ef;
							}
							goto IL_0137;
							IL_00eb:
							num5 = num6;
							continue;
							end_IL_00ef:
							break;
						}
					}
					goto case 2;
				case 1:
					kCS_MDB_Reader = KCS_MDB_Service.Open_File(filePath);
					num2 = 2;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8476d5bd7b7a4f95b9278cbf5abf9d5a == 0)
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

	internal static EqlMdbModel Read(string filePath, string modalCase = null)
	{
		int num = 2;
		checked
		{
			KCS_MDB_Reader kCS_MDB_Reader = default;
			int num4 = default;
			DataTable dataTable = default;
			int num6 = default;
			bool flag = default;
			int num5 = default;
			EqlMdbModel result = default;
			int num8 = default;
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
						kCS_MDB_Reader = KCS_MDB_Service.Open_File(filePath);
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6cfd6be1ac264d5983517ff5154e5865 != 0)
						{
							num2 = 1;
						}
						continue;
					case 1:
						try
						{
							DataSet dataSet = new DataSet();
							int num3 = 7;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8388acb74f9246a6a712ab3e081058f6 == 0)
							{
								num3 = 14;
							}
							while (true)
							{
								switch (num3)
								{
								default:
									if (num4 != 18)
									{
										if (num4 == 998)
										{
											goto IL_0097;
										}
										goto case 4;
									}
									goto end_IL_009b;
								case 1:
									Dqeq9klwAJGj29fl3o2.a2IMAhKXy5(zaRFIkloKdgtt0TsNxs.a2IMAhKXy5(dataSet, zaRFIkloKdgtt0TsNxs.H6OlMduwff), dataTable, Dqeq9klwAJGj29fl3o2.IqWl5J8xRK);
									num3 = 5;
									break;
								case 7:
									num6 = TableAliases.Length - 1;
									num3 = 4;
									break;
								case 2:
									flag = dataTable != null;
									num3 = 6;
									break;
								case 9:
									dataTable = ReadTable(kCS_MDB_Reader, TableAliases[num5], num5 != 2);
									num3 = 2;
									break;
								case 4:
									num5 = 0;
									num3 = 10;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09e685c7661a4b979c0e96f1c3bca162 != 0)
									{
										num3 = 0;
									}
									break;
								case 3:
								case 5:
									num5++;
									num3 = 10;
									break;
								case 0:
								case 10:
									if (num5 > num6)
									{
										num3 = 12;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_21bed68c0002435fb65b58aacd1f19d5 == 0)
										{
											num3 = 8;
										}
										break;
									}
									goto case 9;
								case 6:
									if (!flag)
									{
										num3 = 3;
										break;
									}
									goto case 1;
								case 8:
									{
										result = Read(dataSet, modalCase);
										num4 = 18;
										goto IL_0097;
									}
									IL_0097:
									num3 = num4;
									break;
								}
								continue;
								end_IL_009b:
								break;
							}
						}
						finally
						{
							int num7;
							if (kCS_MDB_Reader == null)
							{
								num7 = 0;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8 == 0)
								{
									num7 = 8;
								}
								goto IL_025e;
							}
							goto IL_0282;
							IL_025e:
							while (true)
							{
								switch (num7)
								{
								default:
									if (num8 == 990)
									{
										goto IL_025a;
									}
									goto end_IL_025e;
								case 1:
									break;
								case 0:
									goto end_IL_025e;
								case 2:
									goto end_IL_025e;
								}
								goto IL_0282;
								IL_025a:
								num7 = num8;
								continue;
								end_IL_025e:
								break;
							}
							goto end_IL_0225;
							IL_0282:
							bMGivKwoMtiCo7Sxhhv.a2IMAhKXy5(kCS_MDB_Reader, bMGivKwoMtiCo7Sxhhv.FpewMLvYT4);
							num7 = 2;
							goto IL_025e;
							end_IL_0225:;
						}
						break;
					case 0:
						break;
					}
					goto IL_02dd;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_02dd;
					IL_02dd:
					return result;
				}
			}
		}
	}

	internal static EqlMdbModel Read(DataSet data, string modalCase = null)
	{
		int num = 7;
		bool flag6 = default;
		KCS_MDB_CsiSource kCS_MDB_CsiSource = default;
		DataTable table = default;
		EqlMdbModel eqlMdbModel = default;
		bool flag4 = default;
		EqlMdbModel result = default;
		bool flag3 = default;
		bool flag2 = default;
		bool flag5 = default;
		MdbUnits units = default;
		DataTable dataTable = default;
		List<string> list = default;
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
						if (num2 != 33)
						{
							if (num2 == 1014)
							{
								goto end_IL_0014;
							}
							goto case 17;
						}
						flag6 = kCS_MDB_CsiSource.Software != KCS_MDB_CsiSoftware.ETABS;
						num3 = 22;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_4c649538d6744a898af83b379297d154 != 0)
						{
							num3 = 11;
						}
						continue;
					case 22:
						if (!flag6)
						{
							num = 2;
							break;
						}
						goto case 3;
					case 24:
						ReadModes(table, eqlMdbModel);
						num3 = 19;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5471f14101f5445fbfa95043d395d85c != 0)
						{
							num3 = 2;
						}
						continue;
					case 13:
						throw new InvalidDataException(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3BFB0D38 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6faf29c64c974880a2c8f27709b908a8));
					case 7:
						flag4 = data == null;
						num = 6;
						break;
					case 16:
					case 20:
						return result;
					case 5:
						if (flag3)
						{
							num3 = 15;
							continue;
						}
						goto case 17;
					case 21:
						throw new InvalidDataException(oMu6jVbdhHEH79DDhU.iX38Xvt6D(-(-1237679591) ^ 0x6EE40993 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26d23ec0038b40e0a064a0c5ed4238b2));
					case 25:
						if (!flag2)
						{
							num3 = 14;
							continue;
						}
						goto case 12;
					case 4:
						if (!flag5)
						{
							units = new MdbUnits(Text(DEd8UxlRl5YgerPNgtx.a2IMAhKXy5(nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(dataTable, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn), 0, DEd8UxlRl5YgerPNgtx.Y3nls51W6i), Col(dataTable, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5436320C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_385c5aa80f8b4cf2b213f554b2cf9d73), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7F0385AD ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89d60ce94234429f9b84e9139496c063), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C983BBA ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8388acb74f9246a6a712ab3e081058f6))));
							num3 = 23;
						}
						else
						{
							num3 = 24;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e072410bf60c4cac9be6a9a3dee5bd0b == 0)
							{
								num3 = 21;
							}
						}
						continue;
					case 10:
						flag5 = SWyHr3lFeRDg0Pf5170.a2IMAhKXy5(nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(dataTable, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn), SWyHr3lFeRDg0Pf5170.rCfllqNiOW) != 1;
						num3 = 4;
						continue;
					case 17:
						flag2 = !list.Contains(modalCase, jYgHhyw2R5tjtREHaLd.a2IMAhKXy5(jYgHhyw2R5tjtREHaLd.Fc8wduTqcZ));
						num = 25;
						break;
					case 9:
						result = eqlMdbModel;
						num3 = 32;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7adcbeb817fa4929853fb37f8f592444 == 0)
						{
							num3 = 16;
						}
						continue;
					case 3:
						throw new InvalidDataException(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7B13E2E6 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_83afcf83167f4b21a52c8dfb0b67367d));
					case 2:
						dataTable = Table(data, TableAliases[0]);
						num = 10;
						break;
					case 12:
						throw new InvalidDataException(Niq57rMycE4JFdwxcJa.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1A28CD08 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9cbfc521bbeb4f5cbf98424c07bee62f), modalCase, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C2FB17B ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fc3e359f329e4c488e7c2640cbf74e4a), Niq57rMycE4JFdwxcJa.LEeM75EXwO));
					case 14:
						eqlMdbModel = new EqlMdbModel(modalCase);
						num3 = 11;
						continue;
					case 6:
						if (!flag4)
						{
							num3 = 26;
							continue;
						}
						goto case 0;
					case 0:
						throw new ArgumentNullException(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x321B7CB ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c6ab011f0c3e4c3a9a38042f8a20a556));
					case 26:
						kCS_MDB_CsiSource = KCS_MDB_CsiSource.Detect(data);
						num = 33;
						break;
					case 23:
						table = Table(data, TableAliases[5]);
						num3 = 8;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76 == 0)
						{
							num3 = 2;
						}
						continue;
					case 8:
						list = Cases(table);
						num3 = 18;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_90c834698b324b3b90fd024759a1054b != 0)
						{
							num3 = 7;
						}
						continue;
					case 1:
						if (!flag)
						{
							modalCase = list[0];
							num3 = 17;
						}
						else
						{
							num3 = 13;
						}
						continue;
					case 19:
						ReadShapes(Table(data, TableAliases[6]), eqlMdbModel);
						num3 = 9;
						continue;
					case 18:
						flag3 = Mpi9PXwVNwkigsjWHZc.a2IMAhKXy5(modalCase, Mpi9PXwVNwkigsjWHZc.rjSwJsuheq);
						num3 = 5;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a7e93f140e34f2f9bb4d953918927ba == 0)
						{
							num3 = 4;
						}
						continue;
					case 11:
						ReadStories(data, units, eqlMdbModel);
						num3 = 24;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_39a7700ff60d4b8d94cfd3ef07b35e35 == 0)
						{
							num3 = 15;
						}
						continue;
					case 15:
						flag = list.Count != 1;
						num3 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8 == 0)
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
		}
	}

	private static void ReadStories(DataSet data, MdbUnits units, EqlMdbModel result)
	{
		int num = 26;
		_Closure$__6-0 obj = default;
		DataTable dataTable = default;
		DataTable dataTable3 = default;
		IEnumerator<IGrouping<string, DataRow>> enumerator2 = default;
		int num17 = default;
		decimal num18 = default;
		DataRow row = default;
		bool flag9 = default;
		string key = default;
		IGrouping<string, DataRow> current2 = default;
		List<DataRow> source = default;
		Dictionary<string, List<DataRow>> dictionary = default;
		bool flag8 = default;
		decimal num15 = default;
		bool flag7 = default;
		Dictionary<string, decimal> dictionary3 = default;
		decimal num16 = default;
		bool flag14 = default;
		List<DataRow> list2 = default;
		bool flag10 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Story_byMass> list = default;
		Dictionary<string, decimal> dictionary2 = default;
		string name = default;
		string name3 = default;
		decimal num14 = default;
		bool flag12 = default;
		bool flag13 = default;
		bool flag11 = default;
		string name5 = default;
		int num22 = default;
		bool flag = default;
		bool flag3 = default;
		bool flag2 = default;
		decimal num4 = default;
		DataTable dataTable2 = default;
		string text = default;
		DataTable dataTable4 = default;
		IEnumerator<DataRow> enumerator = default;
		decimal num9 = default;
		DataRow current = default;
		string name4 = default;
		string text2 = default;
		bool flag6 = default;
		bool flag4 = default;
		bool flag5 = default;
		string name2 = default;
		int num11 = default;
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
						if (num2 != 40)
						{
							if (num2 == 1021)
							{
								goto end_IL_0014;
							}
							goto case 5;
						}
						obj.$VB$Local_pointX = Col(dataTable, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x72EF63F2 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_67ebf6c3f98547d1b456e89c60c8296e), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x42686E64 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x866A57F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4));
						num3 = 13;
						continue;
					case 30:
						obj.$VB$Local_pointStory = Col(dataTable, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x54338F77 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0cec58a8b38741c8a902061676e45951));
						num = 40;
						break;
					case 32:
						obj.$VB$Local_massXCol = Col(dataTable3, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x143B10E9 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_381ce62cb14c42989d04430588000eb5), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x27217322 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26d23ec0038b40e0a064a0c5ed4238b2));
						num3 = 29;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc == 0)
						{
							num3 = 15;
						}
						continue;
					case 27:
						try
						{
							enumerator2 = nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(dataTable3, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn).Cast<DataRow>().GroupBy(obj._Lambda$__3)
								.GetEnumerator();
							int num12 = 14;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_85137e03914d4dd5bf2d9ef114cdf75e == 0)
							{
								num12 = 37;
							}
							while (true)
							{
								int num19;
								int num13;
								int num20;
								switch (num12)
								{
								default:
									if (num17 != 41)
									{
										if (num17 == 1021)
										{
											goto IL_01f0;
										}
										goto case 29;
									}
									num18 = vM8cijlY1EsPtI8mWn2.a2IMAhKXy5(Number(row, obj.$VB$Local_massXCol), units.MassToTonnes, vM8cijlY1EsPtI8mWn2.kJ7lthJvZy);
									num12 = 28;
									continue;
								case 12:
									if (!flag9)
									{
										num12 = 32;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_923d79ee7015433cb891f259df2e6387 == 0)
										{
											num12 = 6;
										}
										continue;
									}
									goto case 25;
								case 10:
									key = current2.Key;
									num12 = 22;
									continue;
								case 4:
									throw new InvalidDataException(Niq57rMycE4JFdwxcJa.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x206312F5 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_93f7a42e9c8f45c5a7e39d7929ad4398), key, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5FD2FF36 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1412cd9ee91b49159eadee5aaf0cc73e), Niq57rMycE4JFdwxcJa.LEeM75EXwO));
								case 3:
								case 14:
								case 15:
									flag9 = zYM1mhwwowlkWMwtJyb.a2IMAhKXy5(enumerator2, zYM1mhwwowlkWMwtJyb.jqKw5smkOV);
									num12 = 12;
									continue;
								case 26:
									throw new InvalidDataException(Niq57rMycE4JFdwxcJa.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3F2A2EF4 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_55783360ae41487fb01511bfb5db5b2f), key, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5FD2FF36 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1412cd9ee91b49159eadee5aaf0cc73e), Niq57rMycE4JFdwxcJa.LEeM75EXwO));
								case 33:
									source = dictionary[key];
									num12 = 9;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_94137e5579974d488acf7d4fa8aa92f0 != 0)
									{
										num12 = 38;
									}
									continue;
								case 2:
									if (!flag8)
									{
										num12 = 33;
										continue;
									}
									goto case 26;
								case 28:
									num15 = vM8cijlY1EsPtI8mWn2.a2IMAhKXy5(Number(row, obj.$VB$Local_massYCol), units.MassToTonnes, vM8cijlY1EsPtI8mWn2.kJ7lthJvZy);
									num12 = 11;
									continue;
								case 22:
									flag7 = !dictionary3.ContainsKey(key);
									num12 = 18;
									continue;
								case 25:
									current2 = enumerator2.Current;
									num12 = 10;
									continue;
								case 19:
									if (qgeFBnwOMjUiYwnybUD.a2IMAhKXy5(num16, 0m, qgeFBnwOMjUiYwnybUD.zQdwA9oUix) <= 0)
									{
										num12 = 13;
										continue;
									}
									goto case 27;
								case 29:
									flag14 = list2.Count == 0;
									num12 = 36;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_60c27996954b47b3b7fee9a886c389f7 != 0)
									{
										num12 = 24;
									}
									continue;
								case 16:
									if (flag10)
									{
										num12 = 21;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9b5794dd1dd046a89132681b412df2f4 == 0)
										{
											num12 = 11;
										}
										continue;
									}
									list.Add(new kcs_common.clsSYS_TYPE.cSTR_Story_byMass
									{
										label = key,
										height = dictionary2[key],
										level = r8Cy3llVwkSiecaZsTU.a2IMAhKXy5(dictionary3[key], r8Cy3llVwkSiecaZsTU.y2WlJELsGa),
										Mass = num18,
										XCM = vM8cijlY1EsPtI8mWn2.a2IMAhKXy5(Number(row, name), units.LengthToMm, vM8cijlY1EsPtI8mWn2.kJ7lthJvZy),
										YCM = vM8cijlY1EsPtI8mWn2.a2IMAhKXy5(Number(row, name3), units.LengthToMm, vM8cijlY1EsPtI8mWn2.kJ7lthJvZy),
										lx = num16,
										ly = num14
									});
									num12 = 39;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_75825a1123d44ff9880a1c310c7332c0 == 0)
									{
										num12 = 31;
									}
									continue;
								case 7:
									throw new InvalidDataException(Niq57rMycE4JFdwxcJa.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C983F36 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8388acb74f9246a6a712ab3e081058f6), key, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7B13E55C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_83afcf83167f4b21a52c8dfb0b67367d), Niq57rMycE4JFdwxcJa.LEeM75EXwO));
								case 17:
									row = list2[0];
									num19 = 41;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89b54afde62c49ef8668b01576eaee0b != 0)
									{
										num19 = 23;
									}
									goto IL_01ec;
								case 18:
									if (flag7)
									{
										num12 = 24;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a3d4f0fea2d7489187312f773a1e509c == 0)
										{
											num12 = 5;
										}
									}
									else
									{
										list2 = current2.Where(obj._Lambda$__4).ToList();
										num12 = 29;
									}
									continue;
								case 21:
									throw new InvalidDataException(Niq57rMycE4JFdwxcJa.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x321B191 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c6ab011f0c3e4c3a9a38042f8a20a556), key, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x37EA5015 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147), Niq57rMycE4JFdwxcJa.LEeM75EXwO));
								case 30:
									if (flag12)
									{
										num12 = 6;
										continue;
									}
									flag8 = !dictionary.ContainsKey(key);
									num12 = 2;
									continue;
								case 24:
									if (flag14)
									{
										num12 = 3;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e35f85127ba7437ea90d0fda1f236a3d == 0)
										{
											num12 = 27;
										}
										continue;
									}
									goto case 0;
								case 27:
									num13 = ((qgeFBnwOMjUiYwnybUD.a2IMAhKXy5(num14, 0m, qgeFBnwOMjUiYwnybUD.zQdwA9oUix) <= 0) ? 1 : 0);
									break;
								case 1:
									num20 = ((qgeFBnwOMjUiYwnybUD.a2IMAhKXy5(R20QnXlIfXy666aap1k.a2IMAhKXy5(HQpc7rlOsb7ZGvuoP0q.a2IMAhKXy5(num18, num15, HQpc7rlOsb7ZGvuoP0q.pFnlA2LDs4), R20QnXlIfXy666aap1k.Nellry4dxZ), vM8cijlY1EsPtI8mWn2.a2IMAhKXy5(wfnldFleFhmuGsKHSEV.a2IMAhKXy5(1m, R20QnXlIfXy666aap1k.a2IMAhKXy5(num18, R20QnXlIfXy666aap1k.Nellry4dxZ), wfnldFleFhmuGsKHSEV.Yedlh5k3qf), 0.000001m, vM8cijlY1EsPtI8mWn2.kJ7lthJvZy), qgeFBnwOMjUiYwnybUD.zQdwA9oUix) > 0) ? 1 : 0);
									goto IL_0964;
								case 0:
									flag13 = list2.Count != 1;
									num12 = 20;
									continue;
								case 20:
									if (!flag13)
									{
										num12 = 17;
										continue;
									}
									goto case 7;
								case 8:
									if (!flag11)
									{
										flag12 = qgeFBnwOMjUiYwnybUD.a2IMAhKXy5(dictionary2[key], 0m, qgeFBnwOMjUiYwnybUD.zQdwA9oUix) <= 0;
										num19 = 30;
										goto IL_01ec;
									}
									num12 = 4;
									continue;
								case 31:
									result.Diaphragms.Add(key, Text(row, name5));
									num12 = 15;
									continue;
								case 11:
									if (qgeFBnwOMjUiYwnybUD.a2IMAhKXy5(num18, 0m, qgeFBnwOMjUiYwnybUD.zQdwA9oUix) > 0)
									{
										num12 = 34;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9cbfc521bbeb4f5cbf98424c07bee62f != 0)
										{
											num12 = 1;
										}
										continue;
									}
									num20 = 1;
									goto IL_0964;
								case 6:
									throw new InvalidDataException(Niq57rMycE4JFdwxcJa.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x202D0E5F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_654cdb41185e4b38b04079f7e9ca8239), key, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3BFB1D56 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6faf29c64c974880a2c8f27709b908a8), Niq57rMycE4JFdwxcJa.LEeM75EXwO));
								case 5:
									throw new InvalidDataException(Niq57rMycE4JFdwxcJa.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x72EF639A ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_67ebf6c3f98547d1b456e89c60c8296e), key, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1E6735F5 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_03b4931334c542ab859cc953c92738bb), Niq57rMycE4JFdwxcJa.LEeM75EXwO));
								case 9:
									num16 = vM8cijlY1EsPtI8mWn2.a2IMAhKXy5(HQpc7rlOsb7ZGvuoP0q.a2IMAhKXy5(((IEnumerable<DataRow>)source).Max((Func<DataRow, decimal>)obj._Lambda$__5), ((IEnumerable<DataRow>)source).Min((Func<DataRow, decimal>)obj._Lambda$__6), HQpc7rlOsb7ZGvuoP0q.pFnlA2LDs4), units.LengthToMm, vM8cijlY1EsPtI8mWn2.kJ7lthJvZy);
									num12 = 23;
									continue;
								case 23:
									num14 = vM8cijlY1EsPtI8mWn2.a2IMAhKXy5(HQpc7rlOsb7ZGvuoP0q.a2IMAhKXy5(((IEnumerable<DataRow>)source).Max((Func<DataRow, decimal>)obj._Lambda$__7), ((IEnumerable<DataRow>)source).Min((Func<DataRow, decimal>)obj._Lambda$__8), HQpc7rlOsb7ZGvuoP0q.pFnlA2LDs4), units.LengthToMm, vM8cijlY1EsPtI8mWn2.kJ7lthJvZy);
									num12 = 19;
									continue;
								case 13:
									num13 = 1;
									break;
								case 32:
									goto end_IL_01f4;
									IL_01ec:
									num17 = num19;
									goto IL_01f0;
									IL_01f0:
									num12 = num17;
									continue;
									IL_0964:
									flag11 = (byte)num20 != 0;
									num12 = 8;
									continue;
								}
								flag10 = (byte)num13 != 0;
								num12 = 35;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_727a9d69a74141748dd8c564832171c8 != 0)
								{
									num12 = 16;
								}
								continue;
								end_IL_01f4:
								break;
							}
						}
						finally
						{
							int num21;
							if (enumerator2 == null)
							{
								num21 = 1;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_97762fe2c96f485ab539132782a3e7b9 != 0)
								{
									num21 = 5;
								}
								goto IL_0b05;
							}
							goto IL_0b4d;
							IL_0b05:
							while (true)
							{
								switch (num21)
								{
								default:
									if (num22 == 990)
									{
										goto IL_0b01;
									}
									goto end_IL_0b05;
								case 1:
									goto end_IL_0b05;
								case 0:
									break;
								case 2:
									goto end_IL_0b05;
								}
								goto IL_0b4d;
								IL_0b01:
								num21 = num22;
								continue;
								end_IL_0b05:
								break;
							}
							goto end_IL_0acd;
							IL_0b4d:
							bMGivKwoMtiCo7Sxhhv.a2IMAhKXy5(enumerator2, bMGivKwoMtiCo7Sxhhv.FpewMLvYT4);
							num21 = 2;
							goto IL_0b05;
							end_IL_0acd:;
						}
						goto case 1;
					case 17:
						if (flag)
						{
							num3 = 21;
							continue;
						}
						result.Stories.AddRange(list.OrderByDescending([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Story_byMass story) =>
						{
							int num23 = 2;
							int level = default;
							while (true)
							{
								int num24 = num23;
								while (true)
								{
									switch (num24)
									{
									default:
										goto IL_0025;
									case 2:
										level = story.level;
										num24 = 1;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_178f8207b4514341a032bc8eb1342574 != 0)
										{
											num24 = 6;
										}
										continue;
									case 0:
									case 1:
										break;
									}
									goto IL_0084;
									IL_0025:
									if (num23 == 990)
									{
										break;
									}
									goto IL_0084;
									IL_0084:
									return level;
								}
							}
						}));
						num3 = 18;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_381ce62cb14c42989d04430588000eb5 == 0)
						{
							num3 = 9;
						}
						continue;
					case 15:
						if (!flag3)
						{
							num3 = 22;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_01a39da6d6234183903e24404b50ff93 == 0)
							{
								num3 = 28;
							}
							continue;
						}
						goto case 7;
					case 0:
						dictionary2 = new Dictionary<string, decimal>(jYgHhyw2R5tjtREHaLd.a2IMAhKXy5(jYgHhyw2R5tjtREHaLd.Fc8wduTqcZ));
						num3 = 40;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_412fb95ee2a4497c999dbb37319dd133 == 0)
						{
							num3 = 24;
						}
						continue;
					case 19:
						if (flag2)
						{
							num3 = 11;
							continue;
						}
						goto case 12;
					case 24:
						num4 = 0m;
						num = 2;
						break;
					case 7:
						throw new InvalidDataException(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7F0384FD ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89d60ce94234429f9b84e9139496c063));
					case 28:
						num4 = vM8cijlY1EsPtI8mWn2.a2IMAhKXy5(Number(DEd8UxlRl5YgerPNgtx.a2IMAhKXy5(nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(dataTable2, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn), 0, DEd8UxlRl5YgerPNgtx.Y3nls51W6i), Col(dataTable2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5FD2E978 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1412cd9ee91b49159eadee5aaf0cc73e), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C983DBC ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8388acb74f9246a6a712ab3e081058f6))), units.LengthToMm, vM8cijlY1EsPtI8mWn2.kJ7lthJvZy);
						num3 = 25;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_39a7700ff60d4b8d94cfd3ef07b35e35 != 0)
						{
							num3 = 12;
						}
						continue;
					case 18:
						return;
					case 33:
						text = OptionalCol(dataTable4, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x57C8EDFF ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fd481fd2908a406cb19d32969bd32d3f), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x406DF8E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f38bb77b0d0142a394e80370db1355b1), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1E6724E3 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_03b4931334c542ab859cc953c92738bb));
						num3 = 4;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f7b3e1bdfdc742e5a8a88966a22c2600 != 0)
						{
							num3 = 14;
						}
						continue;
					case 16:
						list = new List<kcs_common.clsSYS_TYPE.cSTR_Story_byMass>();
						num3 = 27;
						continue;
					case 4:
						dictionary3 = new Dictionary<string, decimal>(jYgHhyw2R5tjtREHaLd.a2IMAhKXy5(jYgHhyw2R5tjtREHaLd.Fc8wduTqcZ));
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_55668c2deeea46a4b83d17b48b2b82e0 == 0)
						{
							num3 = 12;
						}
						continue;
					case 13:
						obj.$VB$Local_pointY = Col(dataTable, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x256C6632 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b4dec0fece9d45a0a21461b8fd92feff), oMu6jVbdhHEH79DDhU.iX38Xvt6D(-(-794673654) ^ 0x4EE6B76C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a6e0eaab819b4c69956cd4b98f27f7cc), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x37CC15C1 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_62d71b52078f49ffbcc8ebcdff5e0e81));
						num3 = 20;
						continue;
					case 12:
						num3 = 6;
						continue;
					case 14:
						name5 = Col(dataTable3, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x202D0C23 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_654cdb41185e4b38b04079f7e9ca8239));
						num3 = 32;
						continue;
					case 6:
						try
						{
							enumerator = nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(dataTable4, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn).Cast<DataRow>().Reverse()
								.GetEnumerator();
							int num5 = 13;
							while (true)
							{
								IL_0f24:
								int num6 = num5;
								while (true)
								{
									IL_0f28:
									int num7 = num6;
									while (true)
									{
										decimal num8;
										switch (num7)
										{
										default:
											if (num6 != 22)
											{
												if (num6 == 1002)
												{
													goto IL_0f28;
												}
												goto case 6;
											}
											goto end_IL_0f2c;
										case 11:
											num9 = vM8cijlY1EsPtI8mWn2.a2IMAhKXy5(Number(current, name4), units.LengthToMm, vM8cijlY1EsPtI8mWn2.kJ7lthJvZy);
											num7 = 0;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_923d79ee7015433cb891f259df2e6387 == 0)
											{
												num7 = 17;
											}
											continue;
										case 3:
											throw new InvalidDataException(Niq57rMycE4JFdwxcJa.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x866A5C9 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4), text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7AA2D918 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_ca35b23a1907459f88d853b297d9f394), Niq57rMycE4JFdwxcJa.LEeM75EXwO));
										case 7:
										case 13:
											flag6 = zYM1mhwwowlkWMwtJyb.a2IMAhKXy5(enumerator, zYM1mhwwowlkWMwtJyb.jqKw5smkOV);
											num7 = 12;
											continue;
										case 2:
											flag4 = dictionary3.ContainsKey(text2);
											num7 = 1;
											continue;
										case 0:
											flag5 = qgeFBnwOMjUiYwnybUD.a2IMAhKXy5(num9, 0m, qgeFBnwOMjUiYwnybUD.zQdwA9oUix) < 0;
											num7 = 4;
											continue;
										case 8:
											throw new InvalidDataException(Niq57rMycE4JFdwxcJa.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x866A40B ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4), text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(-1284400863 ^ -2067948578 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_62d71b52078f49ffbcc8ebcdff5e0e81), Niq57rMycE4JFdwxcJa.LEeM75EXwO));
										case 14:
											if (text != null)
											{
												num7 = 10;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_266248575c474cabb56d8b77e954773c != 0)
												{
													num7 = 21;
												}
												continue;
											}
											num8 = YqLPbDlinQLPaJTNtkc.a2IMAhKXy5(num4, num9, YqLPbDlinQLPaJTNtkc.oFjlxkQyQS);
											goto IL_11df;
										case 9:
											current = enumerator.Current;
											num7 = 6;
											continue;
										case 6:
											text2 = Text(current, name2);
											num7 = 11;
											continue;
										case 12:
											if (!flag6)
											{
												num5 = 22;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a6e0eaab819b4c69956cd4b98f27f7cc == 0)
												{
													num5 = 5;
												}
												break;
											}
											goto case 9;
										case 4:
											if (!flag5)
											{
												num7 = 14;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b60e4da72d1a4e7c8c828c8a979a382a != 0)
												{
													num7 = 4;
												}
												continue;
											}
											goto case 8;
										case 5:
											dictionary3.Add(text2, num4);
											num7 = 7;
											continue;
										case 1:
											if (!flag4)
											{
												dictionary2.Add(text2, num9);
												num7 = 5;
											}
											else
											{
												num7 = 3;
											}
											continue;
										case 10:
											{
												num8 = vM8cijlY1EsPtI8mWn2.a2IMAhKXy5(Number(current, text), units.LengthToMm, vM8cijlY1EsPtI8mWn2.kJ7lthJvZy);
												goto IL_11df;
											}
											IL_11df:
											num4 = num8;
											num7 = 1;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1b383844e0d14de78f5fdc9953ffb536 == 0)
											{
												num7 = 2;
											}
											continue;
										}
										goto IL_0f24;
										continue;
										end_IL_0f2c:
										break;
									}
									break;
								}
								break;
							}
						}
						finally
						{
							if (enumerator != null)
							{
								int num10 = 0;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1def323183e1423981730eef514abc0c != 0)
								{
									num10 = 0;
								}
								while (true)
								{
									switch (num10)
									{
									default:
										if (num11 == 989)
										{
											num10 = num11;
											continue;
										}
										break;
									case 0:
										break;
									case 1:
										goto end_IL_123d;
									}
									bMGivKwoMtiCo7Sxhhv.a2IMAhKXy5(enumerator, bMGivKwoMtiCo7Sxhhv.FpewMLvYT4);
									num10 = 1;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_727a9d69a74141748dd8c564832171c8 == 0)
									{
										num10 = 1;
									}
									continue;
									end_IL_123d:
									break;
								}
							}
						}
						goto case 22;
					case 26:
						obj = new _Closure$__6-0(obj);
						num3 = 25;
						continue;
					case 29:
						obj.$VB$Local_massYCol = Col(dataTable3, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x143B10CB ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_381ce62cb14c42989d04430588000eb5), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x58FC5D8C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc));
						num3 = 5;
						continue;
					case 1:
						flag = list.Count == 0;
						num3 = 17;
						continue;
					case 5:
						name = Col(dataTable3, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x6033E9E0 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_727a9d69a74141748dd8c564832171c8));
						num3 = 31;
						continue;
					case 25:
						dataTable4 = Table(data, TableAliases[1]);
						num3 = 22;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74 != 0)
						{
							num3 = 3;
						}
						continue;
					case 10:
						flag3 = SWyHr3lFeRDg0Pf5170.a2IMAhKXy5(nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(dataTable2, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn), SWyHr3lFeRDg0Pf5170.rCfllqNiOW) != 1;
						num3 = 15;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1def323183e1423981730eef514abc0c == 0)
						{
							num3 = 9;
						}
						continue;
					case 11:
						dataTable2 = Table(data, TableAliases[2]);
						num3 = 10;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c85998cf6154dcc9ae7714457b48572 == 0)
						{
							num3 = 28;
						}
						continue;
					case 23:
						name4 = Col(dataTable4, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7B13E016 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_83afcf83167f4b21a52c8dfb0b67367d), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3BA88E6A ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b));
						num3 = 33;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fe3d6d5eb03f4f5f86823afbaa74dd08 != 0)
						{
							num3 = 13;
						}
						continue;
					case 2:
						flag2 = text == null;
						num3 = 19;
						continue;
					case 22:
						dataTable3 = Table(data, TableAliases[4]);
						num = 8;
						break;
					case 31:
						name3 = Col(dataTable3, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5E0D889B ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1def323183e1423981730eef514abc0c));
						num3 = 9;
						continue;
					case 3:
						name2 = Col(dataTable4, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x521B404B ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x27217510 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26d23ec0038b40e0a064a0c5ed4238b2));
						num3 = 23;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9f98c0f835634307bd118b6568f50285 == 0)
						{
							num3 = 7;
						}
						continue;
					case 8:
						obj.$VB$Local_storyCol = Col(dataTable3, oMu6jVbdhHEH79DDhU.iX38Xvt6D(-1481754531 ^ -937572539 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_923d79ee7015433cb891f259df2e6387));
						num3 = 14;
						continue;
					case 9:
						dataTable = Table(data, TableAliases[3]);
						num3 = 30;
						continue;
					case 20:
						dictionary = nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(dataTable, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn).Cast<DataRow>().GroupBy(obj._Lambda$__0)
							.ToDictionary((_Closure$__.$I6-1 == null) ? (_Closure$__.$I6-1 = [SpecialName] (IGrouping<string, DataRow> group) =>
							{
								int num23 = 1;
								string key2 = default;
								while (true)
								{
									int num24 = num23;
									while (true)
									{
										switch (num24)
										{
										default:
											if (num23 == 990)
											{
												break;
											}
											goto case 1;
										case 1:
											key2 = group.Key;
											num24 = 4;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a8cbbfb863c64346bfaf20e80aac45e3 != 0)
											{
												num24 = 0;
											}
											continue;
										case 0:
										case 2:
											return key2;
										}
										break;
									}
								}
							}) : _Closure$__.$I6-1, (_Closure$__.$I6-2 == null) ? (_Closure$__.$I6-2 = [SpecialName] (IGrouping<string, DataRow> group) =>
							{
								int num23 = 2;
								List<DataRow> result2 = default;
								while (true)
								{
									int num24 = num23;
									while (true)
									{
										switch (num24)
										{
										default:
											goto IL_0025;
										case 2:
											result2 = group.ToList();
											num24 = 5;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5471f14101f5445fbfa95043d395d85c == 0)
											{
												num24 = 1;
											}
											continue;
										case 0:
										case 1:
											break;
										}
										goto IL_0060;
										IL_0025:
										if (num23 == 990)
										{
											break;
										}
										goto IL_0060;
										IL_0060:
										return result2;
									}
								}
							}) : _Closure$__.$I6-2, jYgHhyw2R5tjtREHaLd.a2IMAhKXy5(jYgHhyw2R5tjtREHaLd.Fc8wduTqcZ));
						num3 = 16;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7adcbeb817fa4929853fb37f8f592444 != 0)
						{
							num3 = 4;
						}
						continue;
					case 21:
						throw new InvalidDataException(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x61BB4B78 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a6e0eaab819b4c69956cd4b98f27f7cc));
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

	private static void ReadModes(DataTable table, EqlMdbModel result)
	{
		int num = 3;
		bool flag5 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Mode_Info_3D> list = default;
		string name2 = default;
		string name3 = default;
		string name = default;
		string name4 = default;
		string name5 = default;
		IEnumerator enumerator = default;
		int num9 = default;
		bool flag4 = default;
		decimal num6 = default;
		bool flag = default;
		DataRow row = default;
		decimal num7 = default;
		decimal num5 = default;
		bool flag3 = default;
		bool flag2 = default;
		_Closure$__7-0 obj = default;
		int num12 = default;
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
						if (num2 != 16)
						{
							if (num2 == 997)
							{
								goto end_IL_0014;
							}
							goto case 6;
						}
						if (flag5)
						{
							num3 = 1;
							continue;
						}
						result.Modes.AddRange(list.OrderBy([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info_3D mode) =>
						{
							int num13 = 2;
							int mode_id = default;
							while (true)
							{
								int num14 = num13;
								while (true)
								{
									switch (num14)
									{
									default:
										goto IL_0025;
									case 2:
										mode_id = mode.mode_id;
										num14 = 3;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_97762fe2c96f485ab539132782a3e7b9 == 0)
										{
											num14 = 1;
										}
										continue;
									case 0:
									case 1:
										break;
									}
									goto IL_0084;
									IL_0025:
									if (num13 == 990)
									{
										break;
									}
									goto IL_0084;
									IL_0084:
									return mode_id;
								}
							}
						}));
						num3 = 9;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_03b4931334c542ab859cc953c92738bb == 0)
						{
							num3 = 10;
						}
						continue;
					case 5:
						name2 = Col(table, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4387C54 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e35f85127ba7437ea90d0fda1f236a3d));
						num3 = 6;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76 == 0)
						{
							num3 = 6;
						}
						continue;
					case 7:
						flag5 = list.Count == 0;
						num = 16;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09a053cee5894480b61e164087000041 == 0)
						{
							num = 10;
						}
						break;
					case 2:
						name3 = Col(table, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x406E4E0 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f38bb77b0d0142a394e80370db1355b1), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x185789E3 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_542d3ac68f3d4952ba7ad9a9b017747a), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1458C592 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_85137e03914d4dd5bf2d9ef114cdf75e));
						num = 4;
						break;
					case 3:
						name = Col(table, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x72EF5EFE ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_67ebf6c3f98547d1b456e89c60c8296e), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7AA2F35A ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_ca35b23a1907459f88d853b297d9f394), oMu6jVbdhHEH79DDhU.iX38Xvt6D(-577369487 ^ -538550445 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9b5794dd1dd046a89132681b412df2f4));
						num3 = 3;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e306c584a5494ba5a54ede7ceadbc1c8 == 0)
						{
							num3 = 2;
						}
						continue;
					case 4:
						name4 = Col(table, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x58FC61F8 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc));
						num3 = 5;
						continue;
					case 8:
						list = new List<kcs_common.clsSYS_TYPE.cSTR_Mode_Info_3D>();
						num3 = 11;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_88133d26fb6c422abd68ff449fd28910 != 0)
						{
							num3 = 0;
						}
						continue;
					case 6:
						name5 = Col(table, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x23618C97 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8));
						num3 = 8;
						continue;
					case 9:
						return;
					case 0:
						try
						{
							enumerator = naMcdGlvxqRY7nliVU6.a2IMAhKXy5(nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(table, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn), naMcdGlvxqRY7nliVU6.LiWlnJyP3X);
							int num4 = 1;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f38bb77b0d0142a394e80370db1355b1 == 0)
							{
								num4 = 25;
							}
							while (true)
							{
								int num10;
								int num8;
								switch (num4)
								{
								default:
									if (num9 != 31)
									{
										if (num9 == 1011)
										{
											goto IL_02d0;
										}
										goto case 23;
									}
									if (!flag4)
									{
										num4 = 9;
										continue;
									}
									goto case 10;
								case 4:
									if (qgeFBnwOMjUiYwnybUD.a2IMAhKXy5(num6, 1m, qgeFBnwOMjUiYwnybUD.zQdwA9oUix) > 0)
									{
										num4 = 25;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_21bed68c0002435fb65b58aacd1f19d5 == 0)
										{
											num4 = 3;
										}
										continue;
									}
									goto case 17;
								case 0:
									flag = vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(Text(row, name), result.ModalCase, false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0;
									num4 = 6;
									continue;
								case 14:
									num10 = ((qgeFBnwOMjUiYwnybUD.a2IMAhKXy5(num7, 1m, qgeFBnwOMjUiYwnybUD.zQdwA9oUix) > 0) ? 1 : 0);
									break;
								case 1:
								case 18:
								case 22:
									flag4 = zYM1mhwwowlkWMwtJyb.a2IMAhKXy5(enumerator, zYM1mhwwowlkWMwtJyb.jqKw5smkOV);
									num8 = 31;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_43fcd0acff5f407b8a6902bd157cd1d7 != 0)
									{
										num8 = 5;
									}
									goto IL_02cc;
								case 10:
									row = (DataRow)rJkIPJlSg8vNi5GGgtf.a2IMAhKXy5(enumerator, rJkIPJlSg8vNi5GGgtf.Iahlbe6aFS);
									num4 = 7;
									continue;
								case 6:
									if (!flag)
									{
										num4 = 11;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9ec34aa28b824097bb04b97a72cf786b == 0)
										{
											num4 = 12;
										}
										continue;
									}
									goto case 1;
								case 20:
									num7 = Number(row, name5);
									num4 = 12;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8ee95593b2424788b47a9f3cd62deb3f == 0)
									{
										num4 = 8;
									}
									continue;
								case 17:
									if (qgeFBnwOMjUiYwnybUD.a2IMAhKXy5(num7, 0m, qgeFBnwOMjUiYwnybUD.zQdwA9oUix) >= 0)
									{
										num8 = 14;
										goto IL_02cc;
									}
									goto case 3;
								case 21:
									num5 = Number(row, name4);
									num4 = 11;
									continue;
								case 5:
									if (flag3)
									{
										num4 = 2;
										continue;
									}
									flag2 = list.Any(obj._Lambda$__0);
									num4 = 23;
									continue;
								case 7:
									obj = new _Closure$__7-0(obj);
									num4 = 7;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fd481fd2908a406cb19d32969bd32d3f != 0)
									{
										num4 = 0;
									}
									continue;
								case 23:
									if (!flag2)
									{
										num4 = 12;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147 != 0)
										{
											num4 = 15;
										}
										continue;
									}
									goto case 16;
								case 12:
								case 13:
									obj.$VB$Local_id = ModeNumber(row, name3);
									num4 = 21;
									continue;
								case 8:
									if (qgeFBnwOMjUiYwnybUD.a2IMAhKXy5(num5, 0m, qgeFBnwOMjUiYwnybUD.zQdwA9oUix) > 0)
									{
										num4 = 19;
										continue;
									}
									goto case 3;
								case 11:
									num6 = Number(row, name2);
									num4 = 20;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c85998cf6154dcc9ae7714457b48572 == 0)
									{
										num4 = 4;
									}
									continue;
								case 2:
									throw new InvalidDataException(Niq57rMycE4JFdwxcJa.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4F955A63 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_cb31d6d2ec0d4f619d837f290e71af02), xak9MowRHD75kFysc8E.a2IMAhKXy5(obj.$VB$Local_id, xak9MowRHD75kFysc8E.cwywsn5Tfk), oMu6jVbdhHEH79DDhU.iX38Xvt6D(-577369487 ^ -2144975543 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b), Niq57rMycE4JFdwxcJa.LEeM75EXwO));
								case 19:
									if (qgeFBnwOMjUiYwnybUD.a2IMAhKXy5(num6, 0m, qgeFBnwOMjUiYwnybUD.zQdwA9oUix) >= 0)
									{
										num8 = 4;
										goto IL_02cc;
									}
									goto case 3;
								case 16:
									throw new InvalidDataException(GNQEZxlksBaXHGNPb3E.a2IMAhKXy5(new string[5]
									{
										oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x39CB0C3D ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a8cbbfb863c64346bfaf20e80aac45e3),
										xak9MowRHD75kFysc8E.a2IMAhKXy5(obj.$VB$Local_id, xak9MowRHD75kFysc8E.cwywsn5Tfk),
										oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4F955AFF ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_cb31d6d2ec0d4f619d837f290e71af02),
										result.ModalCase,
										oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5CC50109 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_2990e3031b054af3a75b41dd5a8cf846)
									}, GNQEZxlksBaXHGNPb3E.NIol0wL48A));
								case 15:
									list.Add(new kcs_common.clsSYS_TYPE.cSTR_Mode_Info_3D
									{
										mode_id = obj.$VB$Local_id,
										period = num5,
										ux = num6,
										uy = num7
									});
									num4 = 18;
									continue;
								case 3:
									num10 = 1;
									break;
								case 9:
									goto end_IL_02d4;
									IL_02d0:
									num4 = num9;
									continue;
									IL_02cc:
									num9 = num8;
									goto IL_02d0;
								}
								flag3 = (byte)num10 != 0;
								num4 = 5;
								continue;
								end_IL_02d4:
								break;
							}
						}
						finally
						{
							if (enumerator is IDisposable)
							{
								int num11 = 3;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e83583ff7cc54e158aa39b5aee0d65ef == 0)
								{
									num11 = 1;
								}
								while (true)
								{
									switch (num11)
									{
									default:
										if (num12 == 989)
										{
											num11 = num12;
											continue;
										}
										break;
									case 1:
										bMGivKwoMtiCo7Sxhhv.a2IMAhKXy5(enumerator as IDisposable, bMGivKwoMtiCo7Sxhhv.FpewMLvYT4);
										num11 = 0;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_ca35b23a1907459f88d853b297d9f394 == 0)
										{
											num11 = 4;
										}
										continue;
									case 0:
										break;
									}
									break;
								}
							}
						}
						goto case 7;
					case 1:
						throw new InvalidDataException(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4268521A ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76));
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

	private static void ReadShapes(DataTable table, EqlMdbModel result)
	{
		int num = 6;
		string name2 = default;
		_Closure$__8-0 obj = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Mode_Info_3D>.Enumerator enumerator = default;
		_Closure$__8-2 obj2 = default;
		bool flag3 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Building_Mode_3D>.Enumerator enumerator3 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Building_Mode_3D> list = default;
		int num19 = default;
		kcs_common.clsSYS_TYPE.cSTR_Building_Mode_3D current = default;
		decimal num20 = default;
		bool flag6 = default;
		decimal num15 = default;
		int num22 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Story_byMass>.Enumerator enumerator2 = default;
		int num11 = default;
		List<DataRow> list2 = default;
		List<DataRow> source = default;
		_Closure$__8-1 obj3 = default;
		bool flag5 = default;
		bool flag4 = default;
		string name = default;
		int num14 = default;
		int num8 = default;
		int num16 = default;
		bool flag = default;
		bool flag2 = default;
		int num24 = default;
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
							name2 = Col(table, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3218F6D ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c6ab011f0c3e4c3a9a38042f8a20a556));
							num3 = 10;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a103df5f23084bee91990aeb0194f533 != 0)
							{
								num3 = 10;
							}
							continue;
						}
						goto end_IL_0014;
					case 2:
						obj.$VB$Local_stepTypeCol = Col(table, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7F03BD37 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89d60ce94234429f9b84e9139496c063), oMu6jVbdhHEH79DDhU.iX38Xvt6D(-577369487 ^ -1414569614 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09a053cee5894480b61e164087000041));
						num3 = 9;
						continue;
					case 8:
						checked
						{
							try
							{
								enumerator = obj.$VB$Local_result.Modes.GetEnumerator();
								int num4 = 10;
								while (true)
								{
									int num5 = num4;
									while (true)
									{
										int num6 = num5;
										while (true)
										{
											decimal num9;
											decimal num7;
											switch (num6)
											{
											default:
												if (num5 != 35)
												{
													if (num5 == 1015)
													{
														goto end_IL_00f0;
													}
													goto case 14;
												}
												obj2.$VB$Local_mode.yid++;
												num6 = 1;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c85998cf6154dcc9ae7714457b48572 == 0)
												{
													num6 = 25;
												}
												continue;
											case 4:
												if (!flag3)
												{
													num6 = 24;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5e0c81ae8a9647dcb11a784af88818d1 != 0)
													{
														num6 = 15;
													}
													continue;
												}
												goto case 9;
											case 18:
												obj2.$VB$Local_mode.yid = 1;
												num4 = 14;
												break;
											case 15:
												try
												{
													enumerator3 = list.GetEnumerator();
													int num17 = 4;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e83583ff7cc54e158aa39b5aee0d65ef != 0)
													{
														num17 = 10;
													}
													while (true)
													{
														int num18;
														switch (num17)
														{
														default:
														{
															if (num19 != 13)
															{
																if (num19 == 993)
																{
																	goto IL_01fb;
																}
																goto case 3;
															}
															kcs_common.clsSYS_TYPE.cSTR_Building_Mode_3D cSTR_Building_Mode_3D;
															(cSTR_Building_Mode_3D = current).uy = nYCZUYl4aG8lmqOFhCQ.a2IMAhKXy5(cSTR_Building_Mode_3D.uy, num20, nYCZUYl4aG8lmqOFhCQ.oTQlPLHgUA);
															num17 = 5;
															continue;
														}
														case 2:
															if (!flag6)
															{
																num17 = 0;
																if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_64938abc6b0747f2a89ae1b5e8ec1499 != 0)
																{
																	num17 = 2;
																}
																continue;
															}
															goto case 1;
														case 3:
														{
															kcs_common.clsSYS_TYPE.cSTR_Building_Mode_3D cSTR_Building_Mode_3D;
															(cSTR_Building_Mode_3D = current).ux = nYCZUYl4aG8lmqOFhCQ.a2IMAhKXy5(cSTR_Building_Mode_3D.ux, num15, nYCZUYl4aG8lmqOFhCQ.oTQlPLHgUA);
															num18 = 13;
															goto IL_01f7;
														}
														case 4:
														case 5:
															flag6 = enumerator3.MoveNext();
															num17 = 2;
															continue;
														case 1:
															current = enumerator3.Current;
															num18 = 3;
															goto IL_01f7;
														case 0:
															break;
															IL_01f7:
															num19 = num18;
															goto IL_01fb;
															IL_01fb:
															num17 = num19;
															continue;
														}
														break;
													}
												}
												finally
												{
													((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
													int num21 = 6;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_d19c230c6e664b5881dacee9acefaa24 != 0)
													{
														num21 = 0;
													}
													while (true)
													{
														switch (num21)
														{
														default:
															if (num22 == 988)
															{
																num21 = num22;
																continue;
															}
															break;
														case 0:
															break;
														}
														break;
													}
												}
												goto case 16;
											case 17:
												try
												{
													enumerator2 = obj2.$VB$NonLocal_$VB$Closure_2.$VB$Local_result.Stories.GetEnumerator();
													int num10 = 5;
													while (true)
													{
														int num12;
														switch (num10)
														{
														default:
															if (num11 != 18)
															{
																if (num11 == 998)
																{
																	goto IL_039a;
																}
																goto case 3;
															}
															list2 = source.Where(obj3._Lambda$__1).ToList();
															num12 = 2;
															goto IL_0396;
														case 3:
															obj3 = new _Closure$__8-1(obj3);
															num10 = 4;
															if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_56157d04da3845d19c8f556c82ee3a1b == 0)
															{
																num10 = 9;
															}
															continue;
														case 8:
															if (!flag5)
															{
																num10 = 1;
																if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_ca35b23a1907459f88d853b297d9f394 == 0)
																{
																	num10 = 9;
																}
																continue;
															}
															goto case 7;
														case 0:
															if (!flag4)
															{
																num10 = 6;
																continue;
															}
															goto case 3;
														case 10:
															obj3.$VB$Local_story = enumerator2.Current;
															num12 = 18;
															goto IL_0396;
														case 2:
															flag5 = list2.Count != 1;
															num10 = 8;
															continue;
														case 9:
															obj3.$VB$NonLocal_$VB$Closure_3 = obj2;
															num10 = 10;
															if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_37c1431ac69645beb68b4ce9f64b92a5 != 0)
															{
																num10 = 1;
															}
															continue;
														case 7:
															throw new InvalidDataException(GNQEZxlksBaXHGNPb3E.a2IMAhKXy5(new string[7]
															{
																oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x54360A42 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_385c5aa80f8b4cf2b213f554b2cf9d73),
																obj3.$VB$Local_story.label,
																oMu6jVbdhHEH79DDhU.iX38Xvt6D(unchecked(-1481754531) ^ -1672147639 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6faf29c64c974880a2c8f27709b908a8),
																xak9MowRHD75kFysc8E.a2IMAhKXy5(obj3.$VB$NonLocal_$VB$Closure_3.$VB$Local_mode.mode_id, xak9MowRHD75kFysc8E.cwywsn5Tfk),
																oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x57C8D4E7 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fd481fd2908a406cb19d32969bd32d3f),
																obj3.$VB$NonLocal_$VB$Closure_3.$VB$NonLocal_$VB$Closure_2.$VB$Local_result.ModalCase,
																oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5CC50109 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_2990e3031b054af3a75b41dd5a8cf846)
															}, GNQEZxlksBaXHGNPb3E.NIol0wL48A));
														case 1:
															obj3.$VB$NonLocal_$VB$Closure_3.$VB$NonLocal_$VB$Closure_2.$VB$Local_result.Shapes.Add(new kcs_common.clsSYS_TYPE.cSTR_Building_Mode_3D
															{
																mode_id = obj3.$VB$NonLocal_$VB$Closure_3.$VB$Local_mode.mode_id,
																story = obj3.$VB$Local_story.label,
																order_id = obj3.$VB$Local_story.id,
																ux = Number(list2[0], name),
																uy = Number(list2[0], name2)
															});
															num10 = 4;
															continue;
														case 4:
														case 5:
															flag4 = enumerator2.MoveNext();
															num10 = 11;
															if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_21bed68c0002435fb65b58aacd1f19d5 == 0)
															{
																num10 = 0;
															}
															continue;
														case 6:
															break;
															IL_0396:
															num11 = num12;
															goto IL_039a;
															IL_039a:
															num10 = num11;
															continue;
														}
														break;
													}
												}
												finally
												{
													((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
													int num13 = 4;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e9bd07a0a41c49f5839ecb9b9e9a0320 == 0)
													{
														num13 = 0;
													}
													while (true)
													{
														switch (num13)
														{
														default:
															if (num14 == 988)
															{
																num13 = num14;
																continue;
															}
															break;
														case 0:
															break;
														}
														break;
													}
												}
												goto case 8;
											case 26:
												obj2.$VB$Local_mode = enumerator.Current;
												num6 = 17;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a7bdd8476e62492491219ccc9fb0d106 != 0)
												{
													num6 = 7;
												}
												continue;
											case 5:
											case 25:
												if (num8 <= num16)
												{
													num6 = 22;
													continue;
												}
												goto case 7;
											case 23:
												if (qgeFBnwOMjUiYwnybUD.a2IMAhKXy5(list[0].uy, 0m, qgeFBnwOMjUiYwnybUD.zQdwA9oUix) != 0)
												{
													num6 = 1;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_246328409f6a4d9abcf76087939a00ae == 0)
													{
														num6 = 13;
													}
													continue;
												}
												num9 = 1m;
												goto IL_0a7a;
											case 2:
												if (qgeFBnwOMjUiYwnybUD.a2IMAhKXy5(list[0].ux, 0m, qgeFBnwOMjUiYwnybUD.zQdwA9oUix) != 0)
												{
													num6 = 2;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6cfd6be1ac264d5983517ff5154e5865 != 0)
													{
														num6 = 27;
													}
													continue;
												}
												num7 = 1m;
												goto IL_0a69;
											case 1:
												num8++;
												num4 = 5;
												break;
											case 9:
												obj2 = new _Closure$__8-2(obj2);
												num6 = 20;
												continue;
											case 7:
											case 10:
												flag3 = enumerator.MoveNext();
												num4 = 4;
												break;
											case 19:
												if (flag)
												{
													num4 = 33;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_652718453af2435f971874d64c44ff51 != 0)
													{
														num4 = 35;
													}
													break;
												}
												goto case 1;
											case 12:
												if (!flag2)
												{
													num6 = 6;
													continue;
												}
												goto case 21;
											case 21:
												obj2.$VB$Local_mode.xid++;
												num6 = 3;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_85137e03914d4dd5bf2d9ef114cdf75e == 0)
												{
													num6 = 13;
												}
												continue;
											case 14:
												num16 = list.Count - 2;
												num4 = 11;
												break;
											case 11:
												num8 = 1;
												num4 = 25;
												break;
											case 20:
												obj2.$VB$NonLocal_$VB$Closure_2 = obj;
												num6 = 26;
												continue;
											case 16:
												obj2.$VB$Local_mode.xid = 1;
												num6 = 20;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_2990e3031b054af3a75b41dd5a8cf846 != 0)
												{
													num6 = 18;
												}
												continue;
											case 13:
												num9 = list[0].uy;
												goto IL_0a7a;
											case 0:
											case 22:
												flag2 = qgeFBnwOMjUiYwnybUD.a2IMAhKXy5(vM8cijlY1EsPtI8mWn2.a2IMAhKXy5(list[num8 - 1].ux, list[num8].ux, vM8cijlY1EsPtI8mWn2.kJ7lthJvZy), 0m, qgeFBnwOMjUiYwnybUD.zQdwA9oUix) <= 0;
												num6 = 12;
												continue;
											case 3:
											case 6:
												flag = qgeFBnwOMjUiYwnybUD.a2IMAhKXy5(vM8cijlY1EsPtI8mWn2.a2IMAhKXy5(list[num8 - 1].uy, list[num8].uy, vM8cijlY1EsPtI8mWn2.kJ7lthJvZy), 0m, qgeFBnwOMjUiYwnybUD.zQdwA9oUix) <= 0;
												num6 = 19;
												continue;
											case 27:
												num7 = list[0].ux;
												goto IL_0a69;
											case 8:
												list = obj2.$VB$NonLocal_$VB$Closure_2.$VB$Local_result.Shapes.Where(obj2._Lambda$__2).OrderBy([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Building_Mode_3D shape) =>
												{
													int num25 = 2;
													int order_id = default;
													while (true)
													{
														int num26 = num25;
														while (true)
														{
															switch (num26)
															{
															default:
																goto IL_0025;
															case 2:
																order_id = shape.order_id;
																num26 = 7;
																if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8476d5bd7b7a4f95b9278cbf5abf9d5a == 0)
																{
																	num26 = 1;
																}
																continue;
															case 0:
															case 1:
																break;
															}
															goto IL_0060;
															IL_0025:
															if (num25 == 990)
															{
																break;
															}
															goto IL_0060;
															IL_0060:
															return order_id;
														}
													}
												}).ToList();
												num4 = 2;
												break;
											case 24:
												return;
												IL_0a69:
												num15 = num7;
												num4 = 23;
												break;
												IL_0a7a:
												num20 = num9;
												num6 = 15;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_64938abc6b0747f2a89ae1b5e8ec1499 != 0)
												{
													num6 = 32;
												}
												continue;
											}
											goto end_IL_00ec;
											continue;
											end_IL_00f0:
											break;
										}
										continue;
										end_IL_00ec:
										break;
									}
								}
							}
							finally
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								int num23 = 5;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5e0c81ae8a9647dcb11a784af88818d1 == 0)
								{
									num23 = 0;
								}
								while (true)
								{
									switch (num23)
									{
									default:
										if (num24 == 988)
										{
											num23 = num24;
											continue;
										}
										break;
									case 0:
										break;
									}
									break;
								}
							}
						}
					case 3:
						return;
					case 10:
						source = nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(table, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn).Cast<DataRow>().Where(obj._Lambda$__0)
							.ToList();
						num3 = 8;
						continue;
					case 0:
						obj.$VB$Local_diaphragmCol = Col(table, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x2A2E811 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_60c27996954b47b3b7fee9a886c389f7));
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_042e491122d848bea53d26f0829f4793 == 0)
						{
							num3 = 2;
						}
						continue;
					case 5:
						obj.$VB$Local_result = result;
						num3 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5 != 0)
						{
							num3 = 1;
						}
						continue;
					case 9:
						obj.$VB$Local_stepCol = Col(table, oMu6jVbdhHEH79DDhU.iX38Xvt6D(-1303764169 ^ -2053088990 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4F955BB9 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_cb31d6d2ec0d4f619d837f290e71af02), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x406E4E0 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f38bb77b0d0142a394e80370db1355b1));
						num3 = 4;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4 == 0)
						{
							num3 = 10;
						}
						continue;
					case 7:
						obj.$VB$Local_storyCol = Col(table, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x406DF5E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f38bb77b0d0142a394e80370db1355b1));
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147 == 0)
						{
							num3 = 4;
						}
						continue;
					case 6:
						obj = new _Closure$__8-0(obj);
						num3 = 5;
						continue;
					case 4:
						break;
					case 1:
						obj.$VB$Local_caseCol = Col(table, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x763969BB ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09a053cee5894480b61e164087000041), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x190C6F14 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_731e1d22e74c408ab14bc2200127637d), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5DB06576 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b));
						num3 = 7;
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
			name = Col(table, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x58FC61E8 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc));
			num = 17;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76 == 0)
			{
				num = 0;
			}
		}
	}

	private static List<string> Cases(DataTable table)
	{
		int num = 4;
		List<string> list = default;
		_Closure$__9-0 obj = default;
		List<string> result = default;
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
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 5;
						}
						list = nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(table, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn).Cast<DataRow>().Select(obj._Lambda$__0)
							.Distinct(jYgHhyw2R5tjtREHaLd.a2IMAhKXy5(jYgHhyw2R5tjtREHaLd.Fc8wduTqcZ))
							.OrderBy([SpecialName] (string value) =>
							{
								int num4 = 1;
								string result2 = default;
								while (true)
								{
									int num5 = num4;
									while (true)
									{
										switch (num5)
										{
										default:
											goto IL_0025;
										case 1:
											result2 = value;
											num5 = 6;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_56157d04da3845d19c8f556c82ee3a1b == 0)
											{
												num5 = 0;
											}
											continue;
										case 0:
										case 2:
											break;
										}
										goto IL_007f;
										IL_0025:
										if (num4 == 990)
										{
											break;
										}
										goto IL_007f;
										IL_007f:
										return result2;
									}
								}
							}, jYgHhyw2R5tjtREHaLd.a2IMAhKXy5(jYgHhyw2R5tjtREHaLd.Fc8wduTqcZ))
							.ToList();
						num = 5;
						break;
					case 2:
					case 6:
						return result;
					case 1:
						if (flag)
						{
							num3 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_60c27996954b47b3b7fee9a886c389f7 == 0)
							{
								num3 = 13;
							}
							continue;
						}
						result = list;
						num3 = 5;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9f98c0f835634307bd118b6568f50285 != 0)
						{
							num3 = 2;
						}
						continue;
					case 3:
						obj.$VB$Local_name = Col(table, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x52094BF1 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9f98c0f835634307bd118b6568f50285), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x2A2D5B7 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_60c27996954b47b3b7fee9a886c389f7), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3BA8B550 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b));
						num = 13;
						break;
					case 0:
						throw new InvalidDataException(oMu6jVbdhHEH79DDhU.iX38Xvt6D(-1481754531 ^ -1536731674 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f5b24db77c604927b4c6791f398aa5b7));
					case 5:
						flag = list.Count == 0;
						num3 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_97762fe2c96f485ab539132782a3e7b9 == 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
						obj = new _Closure$__9-0();
						num3 = 3;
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

	private static DataTable ReadTable(KCS_MDB_Reader reader, string[] aliases, bool required)
	{
		int num = 9;
		string text = default;
		bool flag = default;
		bool flag2 = default;
		DataTable result = default;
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
						if (num2 != 17)
						{
							if (num2 == 998)
							{
								goto end_IL_0014;
							}
							goto case 10;
						}
						goto case 1;
					case 10:
						throw new InvalidDataException(Niq57rMycE4JFdwxcJa.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x6FB3C714 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_923d79ee7015433cb891f259df2e6387), aliases[0], oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x39CB0E2F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a8cbbfb863c64346bfaf20e80aac45e3), Niq57rMycE4JFdwxcJa.LEeM75EXwO));
					case 6:
						break;
					case 9:
						text = FindName(reader.Get_Table_Names(), aliases);
						num3 = 8;
						continue;
					case 0:
					case 3:
						flag = required;
						num3 = 5;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_93f7a42e9c8f45c5a7e39d7929ad4398 == 0)
						{
							num3 = 11;
						}
						continue;
					case 4:
						if (!flag2)
						{
							num3 = 3;
							continue;
						}
						goto case 7;
					case 1:
					case 2:
						return result;
					case 7:
						result = reader.Read_Table(text);
						num3 = 4;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_923d79ee7015433cb891f259df2e6387 != 0)
						{
							num3 = 2;
						}
						continue;
					case 8:
						flag2 = text != null;
						num3 = 4;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a103df5f23084bee91990aeb0194f533 != 0)
						{
							num3 = 10;
						}
						continue;
					case 5:
						if (!flag)
						{
							num3 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_385c5aa80f8b4cf2b213f554b2cf9d73 != 0)
							{
								num3 = 6;
							}
							continue;
						}
						goto case 10;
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
			result = null;
			num = 16;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_327032f8671f495893e5d2c8f584669f != 0)
			{
				num = 17;
			}
		}
	}

	private static DataTable Table(DataSet data, string[] aliases)
	{
		int num = 2;
		DataTable result = default;
		bool flag = default;
		string text = default;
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
							throw new InvalidDataException(Niq57rMycE4JFdwxcJa.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3F2A1236 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_55783360ae41487fb01511bfb5db5b2f), aliases[0], oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7F03BCAF ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89d60ce94234429f9b84e9139496c063), Niq57rMycE4JFdwxcJa.LEeM75EXwO));
						}
						goto IL_003b;
					case 0:
						break;
					case 3:
					case 4:
						return result;
					case 1:
						flag = text == null;
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_412fb95ee2a4497c999dbb37319dd133 != 0)
						{
							num3 = 7;
						}
						continue;
					case 2:
						text = FindName(zaRFIkloKdgtt0TsNxs.a2IMAhKXy5(data, zaRFIkloKdgtt0TsNxs.H6OlMduwff).Cast<DataTable>().Select((_Closure$__.$I11-0 == null) ? (_Closure$__.$I11-0 = [SpecialName] (DataTable item) =>
						{
							int num4 = 2;
							string result2 = default;
							while (true)
							{
								int num5 = num4;
								while (true)
								{
									switch (num5)
									{
									default:
										goto IL_0025;
									case 0:
									case 1:
										return result2;
									case 2:
										break;
									}
									goto IL_005f;
									IL_0025:
									if (num4 == 990)
									{
										break;
									}
									goto IL_005f;
									IL_005f:
									result2 = NCjiOelC3LPLjxvXN2y.a2IMAhKXy5(item, NCjiOelC3LPLjxvXN2y.fIDlaVe3Ws);
									num5 = 1;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1742c1afb37b430aa0b0be238f8c0c66 != 0)
									{
										num5 = 7;
									}
								}
							}
						}) : _Closure$__.$I11-0), aliases);
						num3 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8af411ee5dde433481c130fc196fad5d == 0)
						{
							num3 = 11;
						}
						continue;
					}
					goto IL_004e;
					IL_003b:
					if (num2 == 992)
					{
						break;
					}
					goto IL_004e;
					IL_004e:
					if (flag)
					{
						goto end_IL_0010;
					}
					result = cpmw9Yl6e3FgLeT9aL2.a2IMAhKXy5(zaRFIkloKdgtt0TsNxs.a2IMAhKXy5(data, zaRFIkloKdgtt0TsNxs.H6OlMduwff), text, cpmw9Yl6e3FgLeT9aL2.HBYlUGivaY);
					num3 = 4;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_62d71b52078f49ffbcc8ebcdff5e0e81 == 0)
					{
						num3 = 4;
					}
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 5;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5da19d49f2824fb9abc69b0ba18b61ec == 0)
			{
				num = 11;
			}
		}
	}

	private static string Col(DataTable table, params string[] aliases)
	{
		int num = 2;
		string result = default;
		string text = default;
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
						result = text;
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a7e93f140e34f2f9bb4d953918927ba == 0)
						{
							num3 = 7;
						}
						break;
					case 1:
						flag = text == null;
						num3 = 5;
						break;
					case 0:
					case 4:
						return result;
					case 5:
						if (!flag)
						{
							goto end_IL_0010;
						}
						goto case 3;
					case 3:
						throw new InvalidDataException(GNQEZxlksBaXHGNPb3E.a2IMAhKXy5(new string[5]
						{
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1458C6B4 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_85137e03914d4dd5bf2d9ef114cdf75e),
							aliases[0],
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x6FB3C79C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_923d79ee7015433cb891f259df2e6387),
							NCjiOelC3LPLjxvXN2y.a2IMAhKXy5(table, NCjiOelC3LPLjxvXN2y.fIDlaVe3Ws),
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(-1303764169 ^ -1280050520 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a7e93f140e34f2f9bb4d953918927ba)
						}, GNQEZxlksBaXHGNPb3E.NIol0wL48A));
					case 2:
						text = OptionalCol(table, aliases);
						num3 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_46389cbced914d8aac0382eb8f9566b8 == 0)
						{
							num3 = 3;
						}
						break;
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

	private static string OptionalCol(DataTable table, params string[] aliases)
	{
		int num = 1;
		string result = default;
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
					return result;
				case 1:
					result = FindName(rQJorklGxE4S1jHN2vA.a2IMAhKXy5(table, rQJorklGxE4S1jHN2vA.rrTlf9kKB9).Cast<DataColumn>().Select((_Closure$__.$I13-0 == null) ? (_Closure$__.$I13-0 = [SpecialName] (DataColumn column) =>
					{
						int num3 = 2;
						string result2 = default;
						while (true)
						{
							int num4 = num3;
							while (true)
							{
								switch (num4)
								{
								default:
									if (num3 == 990)
									{
										goto end_IL_0014;
									}
									goto case 0;
								case 0:
								case 1:
									return result2;
								case 2:
									result2 = aOEUEbR66hQ8iJsRTqn.a2IMAhKXy5(column, aOEUEbR66hQ8iJsRTqn.MO4RUxpG86);
									num4 = 2;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_83afcf83167f4b21a52c8dfb0b67367d != 0)
									{
										num4 = 1;
									}
									break;
								}
								continue;
								end_IL_0014:
								break;
							}
						}
					}) : _Closure$__.$I13-0), aliases);
					num2 = 2;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b01903c93ddd45e3b820a98d3d5d110b == 0)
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

	private static string FindName(IEnumerable<string> names, string[] aliases)
	{
		int num = 4;
		List<string> list = default;
		_Closure$__14-0 obj = default;
		string[] array = default;
		int num4 = default;
		string result = default;
		bool flag2 = default;
		bool flag3 = default;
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
						if (num2 != 23)
						{
							if (num2 == 1004)
							{
								goto end_IL_0014;
							}
							goto case 12;
						}
						list = names.Where(obj._Lambda$__0).ToList();
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f40f2ee60d0640699790e519e463f371 != 0)
						{
							num3 = 4;
						}
						continue;
					case 4:
						array = aliases;
						num3 = 3;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6cfd6be1ac264d5983517ff5154e5865 == 0)
						{
							num3 = 10;
						}
						continue;
					case 8:
						obj.$VB$Local_aliasName = array[num4];
						num = 23;
						break;
					case 9:
						result = null;
						num = 15;
						break;
					case 0:
						flag2 = list.Count > 1;
						num3 = 17;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89d60ce94234429f9b84e9139496c063 != 0)
						{
							num3 = 1;
						}
						continue;
					case 14:
						num4 = checked(num4 + 1);
						num3 = 10;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4 == 0)
						{
							num3 = 18;
						}
						continue;
					case 3:
						num4 = 0;
						num3 = 16;
						continue;
					case 6:
						result = list[0];
						num3 = 2;
						continue;
					case 11:
						throw new InvalidDataException(Niq57rMycE4JFdwxcJa.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3F2A1552 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_55783360ae41487fb01511bfb5db5b2f), obj.$VB$Local_aliasName, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1857A3E3 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_542d3ac68f3d4952ba7ad9a9b017747a), Niq57rMycE4JFdwxcJa.LEeM75EXwO));
					case 1:
						if (!flag2)
						{
							flag3 = list.Count == 1;
							num3 = 12;
							continue;
						}
						num3 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fc3e359f329e4c488e7c2640cbf74e4a != 0)
						{
							num3 = 11;
						}
						continue;
					case 2:
					case 7:
					case 15:
						return result;
					case 5:
						obj = new _Closure$__14-0(obj);
						num3 = 8;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c1c6c8655874170a742ddf61d43490e != 0)
						{
							num3 = 2;
						}
						continue;
					case 10:
					case 16:
						flag = num4 < array.Length;
						num3 = 13;
						continue;
					case 13:
						if (!flag)
						{
							num3 = 9;
							continue;
						}
						goto case 5;
					case 12:
						if (flag3)
						{
							num3 = 16;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0cec58a8b38741c8a902061676e45951 != 0)
							{
								num3 = 6;
							}
							continue;
						}
						goto case 14;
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

	private static string Key(string value)
	{
		int num = 1;
		string result = default;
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
					return result;
				case 1:
					result = aCV8frlEXaYVlDkhbHB.a2IMAhKXy5(new string(value.Where([SpecialName] (char character) =>
					{
						int num3 = 2;
						bool result2 = default;
						while (true)
						{
							int num4 = num3;
							while (true)
							{
								switch (num4)
								{
								default:
									goto IL_0025;
								case 2:
									result2 = X3MZj7IR2bAbIqN4qZg.a2IMAhKXy5(character, X3MZj7IR2bAbIqN4qZg.fD2IsSFL7q);
									num4 = 3;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b60e4da72d1a4e7c8c828c8a979a382a == 0)
									{
										num4 = 1;
									}
									continue;
								case 0:
								case 1:
									break;
								}
								goto IL_0089;
								IL_0025:
								if (num3 == 990)
								{
									break;
								}
								goto IL_0089;
								IL_0089:
								return result2;
							}
						}
					}).ToArray()), aCV8frlEXaYVlDkhbHB.aEHlgN48GP);
					num2 = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_21bed68c0002435fb65b58aacd1f19d5 != 0)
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

	private static string Text(DataRow row, string name)
	{
		int num = 3;
		bool flag = default;
		string result = default;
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
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 5;
						}
						if (flag)
						{
							num3 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_d19c230c6e664b5881dacee9acefaa24 == 0)
							{
								num3 = 8;
							}
							break;
						}
						result = hIAvwCwpxAjaN1kAUUo.a2IMAhKXy5(ywbGyWwXXtgyOg2fBwi.a2IMAhKXy5(QCcGLnMkiHgfoYsEHL1.a2IMAhKXy5(jdHdovlcplHBMtwfmjv.a2IMAhKXy5(row, name, jdHdovlcplHBMtwfmjv.lSKl1qI1Lc), QCcGLnMkiHgfoYsEHL1.TpaM0FZM3c), ryk8GnwZxICNhaGkur5.a2IMAhKXy5(ryk8GnwZxICNhaGkur5.xhnwLnhEjE), ywbGyWwXXtgyOg2fBwi.ebTwjPea7h), hIAvwCwpxAjaN1kAUUo.uaJwWPoxc9);
						num3 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8476d5bd7b7a4f95b9278cbf5abf9d5a == 0)
						{
							num3 = 5;
						}
						break;
					case 1:
						num4 = (Mpi9PXwVNwkigsjWHZc.a2IMAhKXy5(ywbGyWwXXtgyOg2fBwi.a2IMAhKXy5(QCcGLnMkiHgfoYsEHL1.a2IMAhKXy5(jdHdovlcplHBMtwfmjv.a2IMAhKXy5(row, name, jdHdovlcplHBMtwfmjv.lSKl1qI1Lc), QCcGLnMkiHgfoYsEHL1.TpaM0FZM3c), ryk8GnwZxICNhaGkur5.a2IMAhKXy5(ryk8GnwZxICNhaGkur5.xhnwLnhEjE), ywbGyWwXXtgyOg2fBwi.ebTwjPea7h), Mpi9PXwVNwkigsjWHZc.rjSwJsuheq) ? 1 : 0);
						goto end_IL_0010;
					case 3:
						if (name != null)
						{
							num3 = 2;
							break;
						}
						goto case 4;
					case 5:
					case 6:
						return result;
					case 2:
						if (MSAEJ7lmU5127Ux6FrO.a2IMAhKXy5(row, name, MSAEJ7lmU5127Ux6FrO.ao2l8fsqhN))
						{
							num3 = 3;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f38bb77b0d0142a394e80370db1355b1 != 0)
							{
								num3 = 4;
							}
							break;
						}
						goto case 1;
					case 0:
						throw new InvalidDataException(GNQEZxlksBaXHGNPb3E.a2IMAhKXy5(new string[5]
						{
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(-1481754531 ^ -1872620484 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_62d71b52078f49ffbcc8ebcdff5e0e81),
							name,
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x54360B94 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_385c5aa80f8b4cf2b213f554b2cf9d73),
							NCjiOelC3LPLjxvXN2y.a2IMAhKXy5(roXlG0lKscwG0Po22wN.a2IMAhKXy5(row, roXlG0lKscwG0Po22wN.VLslNgw3aI), NCjiOelC3LPLjxvXN2y.fIDlaVe3Ws),
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x39CB2779 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a8cbbfb863c64346bfaf20e80aac45e3)
						}, GNQEZxlksBaXHGNPb3E.NIol0wL48A));
					case 4:
						num4 = 1;
						goto end_IL_0010;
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
			num = 13;
		}
	}

	private static decimal Number(DataRow row, string name)
	{
		int num = 5;
		bool flag2 = default;
		string text = default;
		bool flag = default;
		decimal result = default;
		decimal num4 = default;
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
						if (num2 != 15)
						{
							goto IL_004b;
						}
						if (flag2)
						{
							num3 = 6;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_4021cc0e7f5d4d6dac5a6743da9c132d != 0)
							{
								num3 = 3;
							}
							continue;
						}
						goto case 3;
					case 5:
						text = Text(row, name);
						num3 = 4;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6cfd6be1ac264d5983517ff5154e5865 != 0)
						{
							num3 = 4;
						}
						continue;
					case 7:
						if (flag)
						{
							num3 = 5;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e306c584a5494ba5a54ede7ceadbc1c8 == 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto end_IL_0010;
					case 3:
						throw new InvalidDataException(GNQEZxlksBaXHGNPb3E.a2IMAhKXy5(new string[7]
						{
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x521B7F4B ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74),
							NCjiOelC3LPLjxvXN2y.a2IMAhKXy5(roXlG0lKscwG0Po22wN.a2IMAhKXy5(row, roXlG0lKscwG0Po22wN.VLslNgw3aI), NCjiOelC3LPLjxvXN2y.fIDlaVe3Ws),
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x202D1BC7 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_654cdb41185e4b38b04079f7e9ca8239),
							name,
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x23618929 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8),
							text,
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x6FB3EEAA ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_923d79ee7015433cb891f259df2e6387)
						}, GNQEZxlksBaXHGNPb3E.NIol0wL48A));
					case 0:
					case 8:
						return result;
					case 1:
						result = num4;
						num3 = 8;
						continue;
					case 4:
						flag = nHehK9l9QopFaQZutoF.a2IMAhKXy5(text, NumberStyles.Float, ryk8GnwZxICNhaGkur5.a2IMAhKXy5(ryk8GnwZxICNhaGkur5.xhnwLnhEjE), ref num4, nHehK9l9QopFaQZutoF.sFUlu3Vn91);
						num3 = 7;
						continue;
					case 2:
						goto end_IL_0010;
					case 6:
						break;
					}
					goto IL_021e;
					IL_004b:
					if (num2 == 996)
					{
						break;
					}
					goto IL_021e;
					IL_021e:
					result = num4;
					num3 = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_64938abc6b0747f2a89ae1b5e8ec1499 != 0)
					{
						num3 = 13;
					}
				}
				continue;
				end_IL_0010:
				break;
			}
			flag2 = nHehK9l9QopFaQZutoF.a2IMAhKXy5(text, NumberStyles.Float, WpXe7jlZXYVFHObCnJj.a2IMAhKXy5(WpXe7jlZXYVFHObCnJj.tHllLGtEq8), ref num4, nHehK9l9QopFaQZutoF.sFUlu3Vn91);
			num = 15;
		}
	}

	private static int ModeNumber(DataRow row, string name)
	{
		int num = 2;
		decimal num5 = default;
		bool flag = default;
		int result = default;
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
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						if (qgeFBnwOMjUiYwnybUD.a2IMAhKXy5(num5, 0m, qgeFBnwOMjUiYwnybUD.zQdwA9oUix) > 0)
						{
							num3 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e9bd07a0a41c49f5839ecb9b9e9a0320 != 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto IL_01be;
					case 6:
						throw new InvalidDataException(Niq57rMycE4JFdwxcJa.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3F2A15F6 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_55783360ae41487fb01511bfb5db5b2f), Text(row, name), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5DB04F38 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b), Niq57rMycE4JFdwxcJa.LEeM75EXwO));
					case 0:
						if (qgeFBnwOMjUiYwnybUD.a2IMAhKXy5(num5, c6J6F2lXdSyGeKoPVVG.a2IMAhKXy5(num5, c6J6F2lXdSyGeKoPVVG.Ka0ljoMcXQ), qgeFBnwOMjUiYwnybUD.zQdwA9oUix) == 0)
						{
							num3 = 6;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1742c1afb37b430aa0b0be238f8c0c66 == 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto IL_01be;
					case 2:
						break;
					case 5:
						if (!flag)
						{
							result = r8Cy3llVwkSiecaZsTU.a2IMAhKXy5(num5, r8Cy3llVwkSiecaZsTU.y2WlJELsGa);
							num3 = 3;
						}
						else
						{
							num3 = 6;
						}
						continue;
					case 1:
						num4 = ((qgeFBnwOMjUiYwnybUD.a2IMAhKXy5(num5, 2147483647m, qgeFBnwOMjUiYwnybUD.zQdwA9oUix) > 0) ? 1 : 0);
						goto IL_01bf;
					case 3:
					case 4:
						{
							return result;
						}
						IL_01be:
						num4 = 1;
						goto IL_01bf;
						IL_01bf:
						flag = (byte)num4 != 0;
						num3 = 5;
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
			num5 = Number(row, name);
			num = 7;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e83583ff7cc54e158aa39b5aee0d65ef == 0)
			{
				num = 13;
			}
		}
	}

	internal static bool yPxhUJM8r48jMmv4PKEE()
	{
		return agiJVmM8Ik3E3P9doNLH == null;
	}

	internal static EqlMdbReader XBIcbRM8eRy6DkCipwmX()
	{
		return agiJVmM8Ik3E3P9doNLH;
	}
}
