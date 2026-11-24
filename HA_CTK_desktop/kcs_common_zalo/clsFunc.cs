using Microsoft.VisualBasic.CompilerServices;
using GeneratedNamespace_0016;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using GeneratedNamespace_0028;
using kcs_common;

namespace kcs_common_zalo;

public class clsFunc
{
	public const int SYS_ID_Zalo_ZNS_Reponse_000_OK = 0;

	public const int SYS_ID_Zalo_ZNS_Reponse_108_SoDienThoaiKhongDung = -108;

	public const int SYS_ID_Zalo_ZNS_Reponse_118_SoDienThoaiChuaDangKyZalo = -118;

	public const int SYS_ID_Zalo_ZNS_Reponse_124_AccessTokenInvalid = -124;

	public const int SYS_ID_Zalo_ZNS_Reponse_999_Khong_Lay_Duoc_AccessToken = 999;

	public const string SYS_TEXT_Zalo_ZNS_Reponse_108_SoDienThoaiKhongDung = "Số điện thoại không tồn tại !";

	public const string SYS_TEXT_Zalo_ZNS_Reponse_118_SoDienThoaiChuaDangKyZalo = "Số điện thoại chưa đăng ký Zalo !";

	public const string SYS_TEXT_Zalo_ZNS_Reponse_124_AccessTokenInvalid = "Không kết nối được với Zalo !";

	public const string SYS_TEXT_Zalo_ZNS_Reponse_999_Khong_Lay_Duoc_AccessToken = "Mang đăng ký đang bị lỗi !";

	private static clsFunc fS7LyP77N20Wrn3kGQEn;

	public clsFunc()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static string Return_Zalo_Reponse_Error(int error_id)
	{
		return GeneratedType_0126.cmhVPaZJ8x(error_id);
	}

	public static int Zalo_Send_ZNS_OTP(string phone, string otp)
	{
		// Zalo transport is quarantined in archive/license-ipc-20261124.
		return SYS_ID_Zalo_ZNS_Reponse_999_Khong_Lay_Duoc_AccessToken;
	}

	static clsFunc()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool rcJYZ1770s7SkHnXbB9v()
	{
		return fS7LyP77N20Wrn3kGQEn == null;
	}

	internal static clsFunc FlK5vA77P4ICi1NkRC3R()
	{
		return fS7LyP77N20Wrn3kGQEn;
	}
}
