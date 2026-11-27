using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using kcs_common;

namespace kcs_common_wpf;

public class mdSoftVersions
{
	private string stringField_1105;

	private string fwJCOuvdUK;

	private string stringField_1106;

	private bool booleanField_1107;

	internal static mdSoftVersions nKUIXk6zcAIGrJXmbfwg;

	public string version
	{
		get
		{
			return stringField_1105;
		}
		set
		{
			stringField_1105 = value;
		}
	}

	public string version_notes
	{
		get
		{
			return fwJCOuvdUK;
		}
		set
		{
			fwJCOuvdUK = value;
		}
	}

	public string version_org
	{
		get
		{
			return stringField_1106;
		}
		set
		{
			stringField_1106 = value;
		}
	}

	public bool is_current_version
	{
		get
		{
			return booleanField_1107;
		}
		set
		{
			booleanField_1107 = value;
		}
	}

	public mdSoftVersions(string _version, string _version_notes, bool _is_current_version)
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		version = kcs_common.clsFunc.Return_Version_format(_version);
		version_notes = _version_notes;
		version_org = _version;
		is_current_version = _is_current_version;
	}

	static mdSoftVersions()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool GVlhT06zWTihxJhtjoPl()
	{
		return nKUIXk6zcAIGrJXmbfwg == null;
	}

	internal static mdSoftVersions j64ABj6zYNF0fFrIh4QX()
	{
		return nKUIXk6zcAIGrJXmbfwg;
	}
}
