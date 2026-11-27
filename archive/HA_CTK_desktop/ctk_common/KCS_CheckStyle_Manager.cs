using System.Collections;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using kcs_common;

namespace ctk_common;

public class KCS_CheckStyle_Manager
{
	internal static KCS_CheckStyle_Manager S8dEpE6hrP1LQn0vaSaW;

	public KCS_CheckStyle_Manager(bool Clear_Array = true)
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		if (Clear_Array)
		{
			clsSYS_VAR.SYS_CAD_Style_CheckArray = new ArrayList();
		}
	}

	public void Add(kcs_common.clsSYS_TYPE.KCS_DrawingObjectType object_type, string type_value)
	{
		switch (object_type)
		{
		case kcs_common.clsSYS_TYPE.KCS_DrawingObjectType.Font:
			clsSYS_VAR.SYS_CAD_Style_CheckArray.Add(Conversions.ToString(3) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304) + type_value);
			break;
		case kcs_common.clsSYS_TYPE.KCS_DrawingObjectType.Layer:
			clsSYS_VAR.SYS_CAD_Style_CheckArray.Add(Conversions.ToString(1) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304) + type_value);
			break;
		case kcs_common.clsSYS_TYPE.KCS_DrawingObjectType.Dimension:
			clsSYS_VAR.SYS_CAD_Style_CheckArray.Add(Conversions.ToString(2) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304) + type_value);
			break;
		case kcs_common.clsSYS_TYPE.KCS_DrawingObjectType.Block:
			clsSYS_VAR.SYS_CAD_Style_CheckArray.Add(Conversions.ToString(4) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304) + type_value);
			break;
		}
	}

	public void Add_Layer(string type_value)
	{
		clsSYS_VAR.SYS_CAD_Style_CheckArray.Add(Conversions.ToString(1) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304) + type_value);
	}

	public void Add_Block(string type_value)
	{
		clsSYS_VAR.SYS_CAD_Style_CheckArray.Add(Conversions.ToString(4) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304) + type_value);
	}

	public void Add_FontStyle(string type_value)
	{
		clsSYS_VAR.SYS_CAD_Style_CheckArray.Add(Conversions.ToString(3) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304) + type_value);
	}

	public void Add_DimStyle(string type_value)
	{
		clsSYS_VAR.SYS_CAD_Style_CheckArray.Add(Conversions.ToString(2) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304) + type_value);
	}

	static KCS_CheckStyle_Manager()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool HAeqGM6hwWNZFZL4bV6p()
	{
		return S8dEpE6hrP1LQn0vaSaW == null;
	}

	internal static KCS_CheckStyle_Manager XUrvhU6hzyXCNFCkqlH2()
	{
		return S8dEpE6hrP1LQn0vaSaW;
	}
}
