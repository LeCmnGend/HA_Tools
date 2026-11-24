using PrhUVoLzlalykWCqh25;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common_wpf;

public class mdUserList
{
	private int int32Field_1108;

	private string stringField_1109;

	private string stringField_1110;

	private string stringField_1111;

	private string BDeCZpdryW;

	private static mdUserList Qd79B56znLS2hUlhr5V5;

	public int id
	{
		get
		{
			return int32Field_1108;
		}
		set
		{
			int32Field_1108 = value;
		}
	}

	public string name
	{
		get
		{
			return stringField_1109;
		}
		set
		{
			stringField_1109 = value;
		}
	}

	public string name_avatar
	{
		get
		{
			return stringField_1110;
		}
		set
		{
			stringField_1110 = value;
		}
	}

	public string slug
	{
		get
		{
			return stringField_1111;
		}
		set
		{
			stringField_1111 = value;
		}
	}

	public string image
	{
		get
		{
			return BDeCZpdryW;
		}
		set
		{
			BDeCZpdryW = value;
		}
	}

	public mdUserList(int _id, string _name, string _image)
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		id = _id;
		name = _name;
		name_avatar = Helper_Func.Get_Avatar_Name(name);
		slug = GeneratedType_0118.fo4S0K7ya4(name);
		image = _image;
	}

	static mdUserList()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool z255sw6zBRh3GmQa93ZB()
	{
		return Qd79B56znLS2hUlhr5V5 == null;
	}

	internal static mdUserList q7ycBT6zkLZwSp7NhBZ2()
	{
		return Qd79B56znLS2hUlhr5V5;
	}
}
