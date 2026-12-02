using System;
using System.Collections;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;
using mSZSVZZ2O91kqVC2syn;

namespace kcs_common;

public class clsKCS_DrawingObject_v0
{
	public class clsKCS_DrawingObjectData
	{
		public clsKCS_Database xTable;

		internal static clsKCS_DrawingObjectData haT5dATWZrERaI9EJs2e;

		public clsKCS_DrawingObjectData()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
			{
				num = 4;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 989)
					{
						num = num2;
						break;
					}
					return;
				case 1:
					return;
				case 0:
					xTable = new clsKCS_Database(kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DrawingObject.cSTR_DrawingObject).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln));
					num = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
					{
						num = 2;
					}
					break;
				}
			}
		}

		public void Clear()
		{
			int num = 1;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						goto IL_0021;
					case 1:
						break;
					case 0:
						return;
					}
					goto IL_0034;
					IL_0021:
					if (num == 989)
					{
						break;
					}
					goto IL_0034;
					IL_0034:
					xTable.Clear();
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
					{
						num2 = 6;
					}
				}
			}
		}

		public ArrayList Select_All()
		{
			int num = 2;
			ArrayList result = default;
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
						result = xTable.Select_All();
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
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

		public object Select_by_ID(int ID)
		{
			int num = 2;
			object result = default;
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
						result = xTable.Select_by_ID(ID);
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num2 = 6;
						}
						continue;
					case 0:
					case 1:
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

		public ArrayList Select_Row(string xQuery, string order_by = "")
		{
			int num = 1;
			ArrayList result = default;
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
						result = xTable.Select_Row(xQuery, order_by);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
						{
							num2 = 3;
						}
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		public object Select_Row_First(string xQuery, string order_by = "")
		{
			int num = 2;
			object result = default;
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
					result = xTable.Select_Row_First(xQuery, order_by);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
					{
						num2 = 7;
					}
				}
			}
		}

		public int Count()
		{
			int num = 1;
			int result = default;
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
						result = xTable.RowCount();
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
						{
							num2 = 4;
						}
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		public void Add_Row(clsKCS_DrawingObject.cSTR_DrawingObject xobject)
		{
			int num = 1;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						goto IL_0021;
					case 0:
						return;
					case 1:
						break;
					}
					goto IL_0035;
					IL_0021:
					if (num == 989)
					{
						break;
					}
					goto IL_0035;
					IL_0035:
					xTable.Add_Row(xobject);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
					{
						num2 = 3;
					}
				}
			}
		}

		public void Delete_Row(clsKCS_DrawingObject.cSTR_DrawingObject xobject)
		{
			int num = 1;
			do
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					case 1:
						xTable.Delete_by_ID(xobject.id);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
						{
							num2 = 1;
						}
						continue;
					case 0:
						return;
					}
					break;
				}
			}
			while (num == 989);
		}

		public void Add_ARC(decimal X, decimal Y, decimal R, decimal startAngle, decimal endAngle, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string XDATA_String = "", string indentify_data = "", bool is_ForSelectObject = false)
		{
			int num = 11;
			clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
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
							if (num2 != 25)
							{
								if (num2 == 1006)
								{
									goto end_IL_0014;
								}
								goto case 15;
							}
							sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data);
							num3 = 5;
							continue;
						case 4:
							cSTR_DrawingObject.xdata = XDATA_String;
							num3 = 2;
							continue;
						case 14:
							cSTR_DrawingObject.layer = xlayer;
							num3 = 9;
							continue;
						case 1:
							xTable.Add_Row(cSTR_DrawingObject2);
							num3 = 17;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
							{
								num3 = 17;
							}
							continue;
						case 15:
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(indentify_data, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
							num3 = 21;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
							{
								num3 = 0;
							}
							continue;
						case 6:
							cSTR_DrawingObject.y1 = Y;
							num3 = 7;
							continue;
						case 9:
							cSTR_DrawingObject.x1 = X;
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
							{
								num3 = 15;
							}
							continue;
						case 2:
							cSTR_DrawingObject.is_ForSelectObject = is_ForSelectObject;
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
							{
								num3 = 15;
							}
							continue;
						case 10:
							cSTR_DrawingObject = cSTR_DrawingObject2;
							num3 = 3;
							continue;
						case 18:
							cSTR_DrawingObject.indentify_data = indentify_data;
							num = 25;
							break;
						case 13:
							cSTR_DrawingObject.endAngle = endAngle;
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
							{
								num3 = 21;
							}
							continue;
						case 7:
							cSTR_DrawingObject.r = R;
							num3 = 8;
							continue;
						case 8:
							cSTR_DrawingObject.startAngle = startAngle;
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
							{
								num3 = 0;
							}
							continue;
						case 17:
							return;
						case 12:
						case 16:
							cSTR_DrawingObject = null;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
							{
								num3 = 21;
							}
							continue;
						case 11:
							cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 10;
							continue;
						case 0:
							if (!flag)
							{
								num3 = 12;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
								{
									num3 = 19;
								}
								continue;
							}
							goto case 18;
						case 5:
							cSTR_DrawingObject.order_id = sTR_DrawingObject_IndentifyData.order_id;
							num = 16;
							break;
						case 3:
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.ARC;
							num = 14;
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

		public void Add_Line(decimal X1, decimal Y1, decimal X2, decimal Y2, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string XDATA_String = "", string indentify_data = "", bool is_ForSelectObject = false)
		{
			int num = 11;
			clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
			bool flag = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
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
							if (num2 != 24)
							{
								if (num2 == 1005)
								{
									goto end_IL_0014;
								}
								goto case 0;
							}
							sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
							{
								num3 = 8;
							}
							continue;
						case 13:
						case 14:
							cSTR_DrawingObject = null;
							num3 = 5;
							continue;
						case 4:
							return;
						case 16:
							cSTR_DrawingObject.layer = xlayer;
							num3 = 8;
							continue;
						case 2:
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(indentify_data, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
							num3 = 12;
							continue;
						case 9:
							cSTR_DrawingObject.xdata = XDATA_String;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
							{
								num3 = 4;
							}
							continue;
						case 1:
							cSTR_DrawingObject.order_id = sTR_DrawingObject_IndentifyData.order_id;
							num3 = 19;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
							{
								num3 = 13;
							}
							continue;
						case 7:
							cSTR_DrawingObject.indentify_data = indentify_data;
							num = 24;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
							{
								num = 13;
							}
							break;
						case 6:
							cSTR_DrawingObject.y2 = Y2;
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
							{
								num3 = 9;
							}
							continue;
						case 15:
							cSTR_DrawingObject.x2 = X2;
							num3 = 6;
							continue;
						case 3:
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Line;
							num3 = 16;
							continue;
						case 8:
							cSTR_DrawingObject.x1 = X1;
							num3 = 17;
							continue;
						case 0:
							cSTR_DrawingObject.is_ForSelectObject = is_ForSelectObject;
							num = 2;
							break;
						case 10:
							cSTR_DrawingObject = cSTR_DrawingObject2;
							num3 = 17;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
							{
								num3 = 3;
							}
							continue;
						case 5:
							xTable.Add_Row(cSTR_DrawingObject2);
							num3 = 4;
							continue;
						case 11:
							cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 10;
							continue;
						case 17:
							cSTR_DrawingObject.y1 = Y1;
							num3 = 15;
							continue;
						case 12:
							if (!flag)
							{
								num3 = 14;
								continue;
							}
							goto case 7;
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

		public void Add_Line(clsSYS_TYPE.cSTR_Point P1, clsSYS_TYPE.cSTR_Point P2, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string XDATA_String = "", string indentify_data = "", bool is_ForSelectObject = false)
		{
			int num = 1;
			do
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						Add_Line(P1.X, P1.Y, P2.X, P2.Y, xlayer, XDATA_String, indentify_data, is_ForSelectObject);
						num2 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
						{
							num2 = 0;
						}
						continue;
					}
					break;
				}
			}
			while (num == 989);
		}

		public void Add_Line(clsSYS_TYPE.cSTR_Line xLine, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string XDATA_String = "", string indentify_data = "", bool is_ForSelectObject = false)
		{
			int num = 1;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						goto IL_0021;
					case 1:
						break;
					case 0:
						return;
					}
					goto IL_0034;
					IL_0021:
					if (num == 989)
					{
						break;
					}
					goto IL_0034;
					IL_0034:
					Add_Line(xLine.Get_P1(), xLine.Get_P2(), xlayer, XDATA_String, indentify_data, is_ForSelectObject);
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
					{
						num2 = 0;
					}
				}
			}
		}

		public void Add_Rectangule(decimal X1, decimal Y1, decimal X2, decimal Y2, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string XDATA_String = "", string indentify_data = "")
		{
			int num = 2;
			bool flag = default;
			object Value_ = default;
			object Value_2 = default;
			bool flag2 = default;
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
							if (num2 != 24)
							{
								if (num2 == 1005)
								{
									goto end_IL_0014;
								}
								goto case 7;
							}
							if (!flag)
							{
								num3 = 24;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
								{
									num3 = 10;
								}
								continue;
							}
							goto case 0;
						case 7:
							Add_Line(X2, Y1, X2, Y2, xlayer, XDATA_String, indentify_data);
							num3 = 17;
							continue;
						case 14:
							Y1 = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(Value_, R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
							num3 = 3;
							continue;
						case 3:
						case 15:
							Add_Line(X1, Y1, X1, Y2, xlayer, XDATA_String, indentify_data);
							num = 7;
							break;
						case 13:
							Add_Line(X1, Y2, X2, Y2, xlayer, XDATA_String, indentify_data);
							num = 6;
							break;
						case 12:
							Value_ = X2;
							Helper_Func.Trao_Doi_Gia_Tri(ref Value_2, ref Value_);
							num3 = 8;
							continue;
						case 9:
							if (!flag2)
							{
								num3 = 15;
								continue;
							}
							goto case 16;
						case 16:
							Value_ = Y1;
							num3 = 5;
							continue;
						case 17:
							Add_Line(X1, Y1, X2, Y1, xlayer, XDATA_String, indentify_data);
							num3 = 13;
							continue;
						case 0:
							Value_2 = X1;
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
							{
								num3 = 12;
							}
							continue;
						case 8:
							X2 = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(Value_, R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
							{
								num3 = 9;
							}
							continue;
						case 5:
							Value_2 = Y2;
							Helper_Func.Trao_Doi_Gia_Tri(ref Value_, ref Value_2);
							num3 = 17;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
							{
								num3 = 4;
							}
							continue;
						case 1:
							X1 = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(Value_2, R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
							num = 11;
							break;
						case 4:
							Y2 = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(Value_2, R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
							num3 = 14;
							continue;
						case 10:
						case 11:
							flag2 = M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(Y1, Y2, M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) > 0;
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
							{
								num3 = 13;
							}
							continue;
						case 6:
							return;
						case 2:
							flag = M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(X1, X2, M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) > 0;
							num = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
							{
								num = 24;
							}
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

		public void Add_FillRectangule(decimal X1, decimal Y1, decimal X2, decimal Y2, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string indentify_data = "", bool is_ForSelectObject = false)
		{
			int num = 13;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
			bool flag = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
			clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = default;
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
								goto case 4;
							}
							cSTR_DrawingObject.x1 = X1;
							num3 = 15;
							continue;
						case 7:
							return;
						case 10:
							cSTR_DrawingObject.is_ForSelectObject = is_ForSelectObject;
							num3 = 4;
							continue;
						case 16:
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(indentify_data, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
							num3 = 11;
							continue;
						case 12:
							cSTR_DrawingObject = cSTR_DrawingObject2;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
							{
								num3 = 15;
							}
							continue;
						case 5:
							cSTR_DrawingObject.indentify_data = indentify_data;
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
							{
								num3 = 0;
							}
							continue;
						case 6:
							cSTR_DrawingObject.layer = xlayer;
							num = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
							{
								num = 23;
							}
							break;
						case 11:
							if (flag)
							{
								num3 = 5;
								continue;
							}
							goto case 2;
						case 1:
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Rectangule;
							num = 6;
							break;
						case 14:
							cSTR_DrawingObject.x2 = X2;
							num = 9;
							break;
						case 13:
							cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
							{
								num3 = 4;
							}
							continue;
						case 4:
							cSTR_DrawingObject.is_filled = true;
							num3 = 16;
							continue;
						case 9:
							cSTR_DrawingObject.y2 = Y2;
							num = 10;
							break;
						case 8:
							xTable.Add_Row(cSTR_DrawingObject2);
							num3 = 7;
							continue;
						case 2:
							cSTR_DrawingObject = null;
							num3 = 8;
							continue;
						case 3:
							cSTR_DrawingObject.order_id = sTR_DrawingObject_IndentifyData.order_id;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
							{
								num3 = 2;
							}
							continue;
						case 15:
							cSTR_DrawingObject.y1 = Y1;
							num3 = 14;
							continue;
						case 0:
							sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data);
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
							{
								num3 = 9;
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

		public void Add_Circle(decimal X, decimal Y, decimal R, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string XDATA_String = "", string indentify_data = "")
		{
			int num = 1;
			bool flag = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
			clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = default;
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
							if (num2 != 21)
							{
								if (num2 == 1002)
								{
									goto end_IL_0014;
								}
								goto case 7;
							}
							if (flag)
							{
								num3 = 19;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
								{
									num3 = 2;
								}
								continue;
							}
							goto case 13;
						case 6:
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Circle;
							num = 11;
							break;
						case 7:
							cSTR_DrawingObject.r = R;
							num3 = 12;
							continue;
						case 14:
							return;
						case 12:
							cSTR_DrawingObject.xdata = XDATA_String;
							num3 = 10;
							continue;
						case 4:
							cSTR_DrawingObject.y1 = Y;
							num = 7;
							break;
						case 10:
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(indentify_data, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
							num = 21;
							break;
						case 9:
							xTable.Add_Row(cSTR_DrawingObject2);
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
							{
								num3 = 14;
							}
							continue;
						case 13:
							cSTR_DrawingObject = null;
							num3 = 9;
							continue;
						case 3:
							cSTR_DrawingObject.x1 = X;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
							{
								num3 = 4;
							}
							continue;
						case 11:
							cSTR_DrawingObject.layer = xlayer;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
							{
								num3 = 16;
							}
							continue;
						case 0:
							cSTR_DrawingObject = cSTR_DrawingObject2;
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
							{
								num3 = 8;
							}
							continue;
						case 1:
							cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
							{
								num3 = 18;
							}
							continue;
						case 2:
							cSTR_DrawingObject.indentify_data = indentify_data;
							num3 = 8;
							continue;
						case 8:
							sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data);
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
							{
								num3 = 10;
							}
							continue;
						case 5:
							cSTR_DrawingObject.order_id = sTR_DrawingObject_IndentifyData.order_id;
							num3 = 13;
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

		public void Add_FillCircle(decimal X, decimal Y, decimal R, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string indentify_data = "", bool is_ForSelectObject = false)
		{
			int num = 5;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
			bool flag = default;
			clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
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
								goto case 8;
							}
							cSTR_DrawingObject.y1 = Y;
							num3 = 12;
							continue;
						case 3:
							cSTR_DrawingObject.layer = xlayer;
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
							{
								num3 = 22;
							}
							continue;
						case 7:
							cSTR_DrawingObject.x1 = X;
							num = 23;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
							{
								num = 13;
							}
							break;
						case 2:
							if (!flag)
							{
								num3 = 11;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
								{
									num3 = 5;
								}
								continue;
							}
							goto case 1;
						case 14:
							sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data);
							num3 = 10;
							continue;
						case 6:
							cSTR_DrawingObject.is_filled = true;
							num3 = 15;
							continue;
						case 15:
							cSTR_DrawingObject.is_ForSelectObject = is_ForSelectObject;
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
							{
								num3 = 7;
							}
							continue;
						case 8:
						case 11:
							cSTR_DrawingObject = null;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
							{
								num3 = 13;
							}
							continue;
						case 0:
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Circle;
							num = 3;
							break;
						case 10:
							cSTR_DrawingObject.order_id = sTR_DrawingObject_IndentifyData.order_id;
							num3 = 8;
							continue;
						case 16:
							return;
						case 12:
							cSTR_DrawingObject.r = R;
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
							{
								num3 = 8;
							}
							continue;
						case 4:
							cSTR_DrawingObject = cSTR_DrawingObject2;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
							{
								num3 = 10;
							}
							continue;
						case 13:
							xTable.Add_Row(cSTR_DrawingObject2);
							num3 = 16;
							continue;
						case 5:
							cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
							{
								num3 = 0;
							}
							continue;
						case 9:
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(indentify_data, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
							{
								num3 = 11;
							}
							continue;
						case 1:
							cSTR_DrawingObject.indentify_data = indentify_data;
							num3 = 14;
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

		public void Add_Polyline(ArrayList point_array, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string XDATA_String = "", string indentify_data = "")
		{
			int num = 9;
			clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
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
							if (num2 == 20)
							{
								break;
							}
							if (num2 == 1001)
							{
								goto end_IL_0014;
							}
							goto case 12;
						case 6:
							sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data);
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
							{
								num3 = 4;
							}
							continue;
						case 8:
							cSTR_DrawingObject = cSTR_DrawingObject2;
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
							{
								num3 = 17;
							}
							continue;
						case 10:
							cSTR_DrawingObject.coors = h25jtJZb7HgRp05x1wn.kopZRU57Zt(point_array);
							num3 = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
							{
								num3 = 0;
							}
							continue;
						case 12:
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(indentify_data, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
							{
								num3 = 10;
							}
							continue;
						case 7:
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Polyline;
							num3 = 13;
							continue;
						case 5:
							xTable.Add_Row(cSTR_DrawingObject2);
							num3 = 3;
							continue;
						case 3:
							return;
						case 2:
							if (!flag)
							{
								num3 = 9;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
								{
									num3 = 11;
								}
								continue;
							}
							goto case 1;
						case 4:
							goto end_IL_0010;
						case 13:
							cSTR_DrawingObject.layer = xlayer;
							num3 = 10;
							continue;
						case 1:
							cSTR_DrawingObject.indentify_data = indentify_data;
							num3 = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
							{
								num3 = 6;
							}
							continue;
						case 9:
							cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 8;
							continue;
						case 0:
							cSTR_DrawingObject.xdata = XDATA_String;
							num3 = 12;
							continue;
						case 11:
							break;
						}
						cSTR_DrawingObject = null;
						num3 = 5;
						continue;
						end_IL_0014:
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				cSTR_DrawingObject.order_id = sTR_DrawingObject_IndentifyData.order_id;
				num = 20;
			}
		}

		public void Add_Polygon(ArrayList point_array, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string indentify_data = "", bool is_ForSelectObject = false)
		{
			int num = 10;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
			bool flag = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
			clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = default;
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
							if (num2 == 20)
							{
								goto IL_019e;
							}
							if (num2 == 1001)
							{
								goto end_IL_0014;
							}
							goto case 7;
						case 6:
							cSTR_DrawingObject.is_filled = true;
							num3 = 3;
							continue;
						case 8:
							cSTR_DrawingObject.coors = h25jtJZb7HgRp05x1wn.kopZRU57Zt(point_array);
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
							{
								num3 = 6;
							}
							continue;
						case 12:
							if (flag)
							{
								num3 = 4;
								continue;
							}
							goto IL_019e;
						case 2:
							return;
						case 4:
							cSTR_DrawingObject.indentify_data = indentify_data;
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
							{
								num3 = 16;
							}
							continue;
						case 5:
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(indentify_data, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
							num3 = 12;
							continue;
						case 13:
							xTable.Add_Row(cSTR_DrawingObject2);
							num = 2;
							break;
						case 9:
							cSTR_DrawingObject = cSTR_DrawingObject2;
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
							{
								num3 = 17;
							}
							continue;
						case 11:
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Polygon;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
							{
								num3 = 18;
							}
							continue;
						case 1:
							cSTR_DrawingObject.order_id = sTR_DrawingObject_IndentifyData.order_id;
							num = 20;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
							{
								num = 12;
							}
							break;
						case 0:
							cSTR_DrawingObject.layer = xlayer;
							num3 = 8;
							continue;
						case 10:
							cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
							{
								num3 = 7;
							}
							continue;
						case 3:
							cSTR_DrawingObject.is_ForSelectObject = is_ForSelectObject;
							num3 = 5;
							continue;
						case 7:
							{
								sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data);
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
								{
									num3 = 10;
								}
								continue;
							}
							IL_019e:
							cSTR_DrawingObject = null;
							num3 = 13;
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

		public void Add_Leader(ArrayList point_array, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, clsSYS_TYPE.ENUM_LeaderHeadType LeaderHearType, int draw_scale, string indentify_data = "")
		{
			int num = 13;
			bool flag = default;
			clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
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
							if (num2 != 20)
							{
								if (num2 == 1001)
								{
									goto end_IL_0014;
								}
								goto case 0;
							}
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(indentify_data, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
							num3 = 11;
							continue;
						case 2:
							sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data);
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
							{
								num3 = 11;
							}
							continue;
						case 10:
							cSTR_DrawingObject.layer = xlayer;
							num3 = 3;
							continue;
						case 12:
							cSTR_DrawingObject = cSTR_DrawingObject2;
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
							{
								num3 = 0;
							}
							continue;
						case 6:
							cSTR_DrawingObject.order_id = sTR_DrawingObject_IndentifyData.order_id;
							num3 = 8;
							continue;
						case 8:
							cSTR_DrawingObject = null;
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
							{
								num3 = 4;
							}
							continue;
						case 1:
							return;
						case 5:
							cSTR_DrawingObject.indentify_data = indentify_data;
							num3 = 2;
							continue;
						case 13:
							cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num = 12;
							break;
						case 0:
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Leader;
							num3 = 19;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
							{
								num3 = 10;
							}
							continue;
						case 9:
							cSTR_DrawingObject.draw_scale = new decimal(draw_scale);
							num = 20;
							break;
						case 11:
							if (flag)
							{
								num3 = 11;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
								{
									num3 = 5;
								}
								continue;
							}
							goto case 8;
						case 7:
							cSTR_DrawingObject.leader_head_type = LeaderHearType;
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
							{
								num3 = 2;
							}
							continue;
						case 4:
							xTable.Add_Row(cSTR_DrawingObject2);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
							{
								num3 = 5;
							}
							continue;
						case 3:
							cSTR_DrawingObject.coors = h25jtJZb7HgRp05x1wn.kopZRU57Zt(point_array);
							num = 7;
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

		public void Add_RegionForSelect(ArrayList point_array, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string indentify_data = "")
		{
			int num = 3;
			bool flag = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
			clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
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
							if (num2 != 21)
							{
								if (num2 == 1002)
								{
									goto end_IL_0014;
								}
								goto case 5;
							}
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(indentify_data, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
							num = 11;
							break;
						case 11:
							if (!flag)
							{
								num3 = 14;
								continue;
							}
							goto case 6;
						case 12:
						case 14:
							cSTR_DrawingObject = null;
							num3 = 4;
							continue;
						case 0:
							sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data);
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
							{
								num3 = 18;
							}
							continue;
						case 2:
							cSTR_DrawingObject = cSTR_DrawingObject2;
							num3 = 7;
							continue;
						case 4:
							xTable.Add_Row(cSTR_DrawingObject2);
							num3 = 10;
							continue;
						case 10:
							return;
						case 3:
							cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 2;
							continue;
						case 9:
							cSTR_DrawingObject.order_id = sTR_DrawingObject_IndentifyData.order_id;
							num3 = 18;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
							{
								num3 = 12;
							}
							continue;
						case 7:
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.RegionForSelect;
							num3 = 13;
							continue;
						case 6:
							cSTR_DrawingObject.indentify_data = indentify_data;
							num3 = 17;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
							{
								num3 = 0;
							}
							continue;
						case 8:
							cSTR_DrawingObject.coors = h25jtJZb7HgRp05x1wn.kopZRU57Zt(point_array);
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
							{
								num3 = 21;
							}
							continue;
						case 13:
							cSTR_DrawingObject.layer = xlayer;
							num3 = 20;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
							{
								num3 = 8;
							}
							continue;
						case 1:
							cSTR_DrawingObject.is_ForSelectObject = true;
							num = 21;
							break;
						case 5:
							cSTR_DrawingObject.is_filled = true;
							num3 = 21;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
							{
								num3 = 1;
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

		public void Add_DIM(decimal X1, decimal Y1, decimal X2, decimal Y2, decimal dim_foot, clsSYS_TYPE.KCS_SideValue dim_sidevalue, int dim_scale, string dim_value = "")
		{
			int num = 11;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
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
							if (num2 != 20)
							{
								if (num2 == 1001)
								{
									goto end_IL_0014;
								}
								goto case 13;
							}
							xTable.Add_Row(cSTR_DrawingObject2);
							num3 = 8;
							continue;
						case 13:
							cSTR_DrawingObject.draw_scale = new decimal(dim_scale);
							num3 = 2;
							continue;
						case 3:
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Dimension;
							num3 = 17;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
							{
								num3 = 5;
							}
							continue;
						case 5:
							cSTR_DrawingObject.layer = clsSYS_TYPE.KCS_DrawingObjectLayer.DIM;
							num3 = 4;
							continue;
						case 9:
							cSTR_DrawingObject = null;
							num = 20;
							break;
						case 6:
							cSTR_DrawingObject.y1 = Y1;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
							{
								num3 = 19;
							}
							continue;
						case 4:
							cSTR_DrawingObject.x1 = X1;
							num = 6;
							break;
						case 0:
							cSTR_DrawingObject.label = dim_value;
							num3 = 12;
							continue;
						case 1:
							cSTR_DrawingObject.x2 = X2;
							num3 = 7;
							continue;
						case 8:
							return;
						case 2:
							cSTR_DrawingObject.dim_sidevalue = (clsSYS_TYPE.ENUM_SideValue)dim_sidevalue;
							num3 = 9;
							continue;
						case 12:
							cSTR_DrawingObject.dim_foot = dim_foot;
							num3 = 13;
							continue;
						case 11:
							cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
							{
								num3 = 1;
							}
							continue;
						case 10:
							cSTR_DrawingObject = cSTR_DrawingObject2;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
							{
								num3 = 8;
							}
							continue;
						case 7:
							cSTR_DrawingObject.y2 = Y2;
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
							{
								num3 = 0;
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

		public void Add_Text(decimal X, decimal Y, string text_content, decimal text_height, decimal text_rotation, clsSYS_TYPE.KCS_TextAlignment text_alignment, string XDATA_String = "", clsSYS_TYPE.KCS_DrawingObjectLayer xlayer = clsSYS_TYPE.KCS_DrawingObjectLayer.TEXT, string indentify_data = "")
		{
			int num = 6;
			bool flag = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
			clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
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
							if (num2 != 24)
							{
								if (num2 == 1005)
								{
									goto end_IL_0014;
								}
								goto case 13;
							}
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(indentify_data, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
							num3 = 11;
							continue;
						case 11:
							if (flag)
							{
								num3 = 2;
								continue;
							}
							goto case 17;
						case 14:
							cSTR_DrawingObject.rotation = text_rotation;
							num3 = 8;
							continue;
						case 3:
							sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data);
							num3 = 20;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
							{
								num3 = 9;
							}
							continue;
						case 8:
							cSTR_DrawingObject.text_alignment = text_alignment;
							num3 = 19;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
							{
								num3 = 7;
							}
							continue;
						case 12:
							cSTR_DrawingObject.x1 = X;
							num3 = 10;
							continue;
						case 2:
							cSTR_DrawingObject.indentify_data = indentify_data;
							num3 = 3;
							continue;
						case 17:
							cSTR_DrawingObject = null;
							num3 = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
							{
								num3 = 23;
							}
							continue;
						case 7:
							break;
						case 15:
							cSTR_DrawingObject.label = text_content;
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
							{
								num3 = 10;
							}
							continue;
						case 10:
							cSTR_DrawingObject.y1 = Y;
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
							{
								num3 = 2;
							}
							continue;
						case 6:
							cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 5;
							continue;
						case 9:
							cSTR_DrawingObject.order_id = sTR_DrawingObject_IndentifyData.order_id;
							num3 = 17;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
							{
								num3 = 13;
							}
							continue;
						case 13:
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Text;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
							{
								num3 = 4;
							}
							continue;
						case 4:
							cSTR_DrawingObject.text_height = text_height;
							num3 = 14;
							continue;
						case 0:
							cSTR_DrawingObject.layer = xlayer;
							num3 = 15;
							continue;
						case 16:
							xTable.Add_Row(cSTR_DrawingObject2);
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
							{
								num3 = 1;
							}
							continue;
						case 5:
							cSTR_DrawingObject = cSTR_DrawingObject2;
							num3 = 13;
							continue;
						case 1:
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
				cSTR_DrawingObject.xdata = XDATA_String;
				num = 24;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 != 0)
				{
					num = 17;
				}
			}
		}

		public void Add_Hatch(ArrayList point_array, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string hatch_pattern, decimal hatch_scale, string indentify_data = "")
		{
			int num = 1;
			bool flag = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
			clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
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
							if (num2 != 21)
							{
								if (num2 == 1002)
								{
									goto end_IL_0014;
								}
								goto case 3;
							}
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(indentify_data, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
							num3 = 8;
							continue;
						case 9:
							cSTR_DrawingObject.label = hatch_pattern;
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
							{
								num3 = 14;
							}
							continue;
						case 4:
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Hatch;
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
							{
								num3 = 9;
							}
							continue;
						case 7:
							cSTR_DrawingObject.coors = h25jtJZb7HgRp05x1wn.kopZRU57Zt(point_array);
							num3 = 6;
							continue;
						case 5:
							return;
						case 10:
							cSTR_DrawingObject.order_id = sTR_DrawingObject_IndentifyData.order_id;
							num3 = 17;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
							{
								num3 = 3;
							}
							continue;
						case 13:
							cSTR_DrawingObject.indentify_data = indentify_data;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
							{
								num3 = 2;
							}
							continue;
						case 12:
							xTable.Add_Row(cSTR_DrawingObject2);
							num3 = 5;
							continue;
						case 1:
							cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 17;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
							{
								num3 = 0;
							}
							continue;
						case 11:
							cSTR_DrawingObject.layer = xlayer;
							num3 = 7;
							continue;
						case 3:
						case 14:
							cSTR_DrawingObject = null;
							num3 = 12;
							continue;
						case 2:
							sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data);
							num3 = 10;
							continue;
						case 6:
							cSTR_DrawingObject.draw_scale = hatch_scale;
							num = 21;
							break;
						case 8:
							if (!flag)
							{
								num = 14;
								break;
							}
							goto case 13;
						case 0:
							cSTR_DrawingObject = cSTR_DrawingObject2;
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

		public void Add_Block(string blockname, decimal Xo, decimal Yo, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, decimal scale = 1m, decimal rotation = 0m, bool is_mirror = false)
		{
			int num = 1;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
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
							if (num2 != 18)
							{
								if (num2 == 999)
								{
									goto end_IL_0014;
								}
								goto case 7;
							}
							cSTR_DrawingObject2.draw_scale = scale;
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
							{
								num3 = 5;
							}
							continue;
						case 1:
							cSTR_DrawingObject = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
							{
								num3 = 0;
							}
							continue;
						case 6:
							cSTR_DrawingObject2.other_option = is_mirror;
							num3 = 9;
							continue;
						case 3:
							return;
						case 0:
							cSTR_DrawingObject2 = cSTR_DrawingObject;
							num3 = 10;
							continue;
						case 11:
							cSTR_DrawingObject2.x1 = Xo;
							num3 = 7;
							continue;
						case 9:
							cSTR_DrawingObject2 = null;
							num3 = 8;
							continue;
						case 10:
							cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Block;
							num = 2;
							break;
						case 4:
							cSTR_DrawingObject2.layer = xlayer;
							num = 18;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
							{
								num = 14;
							}
							break;
						case 5:
							cSTR_DrawingObject2.rotation = rotation;
							num3 = 6;
							continue;
						case 7:
							cSTR_DrawingObject2.y1 = Yo;
							num3 = 4;
							continue;
						case 2:
							cSTR_DrawingObject2.label = blockname;
							num = 11;
							break;
						case 8:
							xTable.Add_Row(cSTR_DrawingObject);
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
							{
								num3 = 3;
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

		public void Add_Bolt(decimal X1, decimal Y1, int Bolt_Diameter, decimal plate_thickness, decimal rotation, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer = clsSYS_TYPE.KCS_DrawingObjectLayer.SSD)
		{
			int num = 10;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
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
								goto case 1;
							}
							cSTR_DrawingObject.diameter = new decimal(Bolt_Diameter);
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
							{
								num3 = 14;
							}
							continue;
						case 1:
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Bolt;
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
							{
								num3 = 8;
							}
							continue;
						case 0:
							xTable.Add_Row(cSTR_DrawingObject2);
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
							{
								num3 = 11;
							}
							continue;
						case 7:
							return;
						case 5:
							cSTR_DrawingObject.thickness = plate_thickness;
							num3 = 6;
							continue;
						case 6:
							cSTR_DrawingObject = null;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
							{
								num3 = 16;
							}
							continue;
						case 3:
							cSTR_DrawingObject.y1 = Y1;
							num3 = 4;
							continue;
						case 10:
							cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 9;
							continue;
						case 8:
							cSTR_DrawingObject.x1 = X1;
							num3 = 3;
							continue;
						case 4:
							cSTR_DrawingObject.layer = xlayer;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
							{
								num3 = 3;
							}
							continue;
						case 9:
							cSTR_DrawingObject = cSTR_DrawingObject2;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
							{
								num3 = 13;
							}
							continue;
						case 2:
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
				cSTR_DrawingObject.rotation = rotation;
				num = 17;
			}
		}

		public void Add_BreakLine(decimal X1, decimal Y1, decimal X2, decimal Y2, int draw_scale, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string indentify_data = "", bool is_ForSelectObject = false)
		{
			int num = 11;
			bool flag = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
			clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = default;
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
								goto case 3;
							}
							if (flag)
							{
								num3 = 6;
								continue;
							}
							goto case 13;
						case 0:
							cSTR_DrawingObject.x2 = X2;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
							{
								num3 = 20;
							}
							continue;
						case 7:
							xTable.Add_Row(cSTR_DrawingObject2);
							num3 = 2;
							continue;
						case 14:
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(indentify_data, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
							num = 23;
							break;
						case 16:
							cSTR_DrawingObject.layer = xlayer;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
							{
								num3 = 23;
							}
							continue;
						case 4:
							cSTR_DrawingObject.draw_scale = new decimal(draw_scale);
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
							{
								num3 = 9;
							}
							continue;
						case 3:
							cSTR_DrawingObject.x1 = X1;
							num = 5;
							break;
						case 6:
							cSTR_DrawingObject.indentify_data = indentify_data;
							num3 = 8;
							continue;
						case 12:
							cSTR_DrawingObject.order_id = sTR_DrawingObject_IndentifyData.order_id;
							num3 = 13;
							continue;
						case 1:
							cSTR_DrawingObject.y2 = Y2;
							num = 4;
							break;
						case 15:
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.BreakLine;
							num3 = 16;
							continue;
						case 9:
							cSTR_DrawingObject.is_ForSelectObject = is_ForSelectObject;
							num3 = 14;
							continue;
						case 8:
							sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data);
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
							{
								num3 = 12;
							}
							continue;
						case 2:
							return;
						case 11:
							cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 10;
							continue;
						case 10:
							cSTR_DrawingObject = cSTR_DrawingObject2;
							num3 = 15;
							continue;
						case 13:
							cSTR_DrawingObject = null;
							num3 = 7;
							continue;
						case 5:
							cSTR_DrawingObject.y1 = Y1;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 != 0)
							{
								num3 = 1;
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

		public void Add_Stick(decimal X, decimal Y, int draw_scale, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer = clsSYS_TYPE.KCS_DrawingObjectLayer.DIM_STICK)
		{
			int num = 3;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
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
							if (num2 == 15)
							{
								xTable.Add_Row(cSTR_DrawingObject2);
								num3 = 10;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
								{
									num3 = 1;
								}
								continue;
							}
							goto IL_004b;
						case 3:
							cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 != 0)
							{
								num3 = 2;
							}
							continue;
						case 0:
							cSTR_DrawingObject.layer = xlayer;
							num3 = 8;
							continue;
						case 5:
							cSTR_DrawingObject.y1 = Y;
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
							{
								num3 = 4;
							}
							continue;
						case 8:
							cSTR_DrawingObject.draw_scale = new decimal(draw_scale);
							num3 = 6;
							continue;
						case 6:
							cSTR_DrawingObject.x1 = X;
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
							{
								num3 = 11;
							}
							continue;
						case 1:
							return;
						case 4:
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Stick;
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
							{
								num3 = 0;
							}
							continue;
						case 7:
							goto end_IL_0010;
						case 2:
							break;
						}
						goto IL_0166;
						IL_004b:
						if (num2 == 996)
						{
							break;
						}
						goto IL_0166;
						IL_0166:
						cSTR_DrawingObject = cSTR_DrawingObject2;
						num3 = 4;
					}
					continue;
					end_IL_0010:
					break;
				}
				cSTR_DrawingObject = null;
				num = 15;
			}
		}

		public void Add_SectionSymbol(decimal X1, decimal Y1, decimal X2, decimal Y2, string xlabel, int draw_scale)
		{
			int num = 4;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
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
							case 998:
								break;
							default:
								goto end_IL_0010;
							case 17:
								goto IL_01b1;
							}
							break;
						case 6:
							cSTR_DrawingObject.label = xlabel;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
							{
								num3 = 5;
							}
							continue;
						case 0:
							cSTR_DrawingObject.x2 = X2;
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
							{
								num3 = 7;
							}
							continue;
						case 5:
							cSTR_DrawingObject.draw_scale = new decimal(draw_scale);
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
							{
								num3 = 1;
							}
							continue;
						case 1:
							cSTR_DrawingObject.x1 = X1;
							num3 = 9;
							continue;
						case 9:
							cSTR_DrawingObject.y1 = Y1;
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
							{
								num3 = 0;
							}
							continue;
						case 3:
							xTable.Add_Row(cSTR_DrawingObject2);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
							{
								num3 = 10;
							}
							continue;
						case 2:
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Section_Symbol;
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
							{
								num3 = 6;
							}
							continue;
						case 10:
							return;
						case 7:
							cSTR_DrawingObject.y2 = Y2;
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
							{
								num3 = 8;
							}
							continue;
						case 4:
							goto end_IL_0010;
						case 8:
							{
								cSTR_DrawingObject = null;
								num3 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
								{
									num3 = 6;
								}
								continue;
							}
							IL_01b1:
							cSTR_DrawingObject = cSTR_DrawingObject2;
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
							{
								num3 = 2;
							}
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
				num = 17;
			}
		}

		public void Add_LevelSymbol(decimal X1, decimal Y1, decimal level_inMet, int draw_scale, bool isRightSide = true)
		{
			int num = 7;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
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
								goto case 3;
							}
							cSTR_DrawingObject = cSTR_DrawingObject2;
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
							{
								num3 = 8;
							}
							continue;
						case 4:
							cSTR_DrawingObject.label = mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(level_inMet, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq);
							num3 = 2;
							continue;
						case 2:
							cSTR_DrawingObject.draw_scale = new decimal(draw_scale);
							num3 = 3;
							continue;
						case 7:
							break;
						case 8:
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Level_Symbol;
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
							{
								num3 = 1;
							}
							continue;
						case 3:
							cSTR_DrawingObject.x1 = X1;
							num3 = 9;
							continue;
						case 5:
							cSTR_DrawingObject = null;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
							{
								num3 = 0;
							}
							continue;
						case 9:
							cSTR_DrawingObject.y1 = Y1;
							num3 = 6;
							continue;
						case 0:
							xTable.Add_Row(cSTR_DrawingObject2);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
							{
								num3 = 14;
							}
							continue;
						case 6:
							cSTR_DrawingObject.other_option = isRightSide;
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
							{
								num3 = 5;
							}
							continue;
						case 1:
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
				cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
				num = 16;
			}
		}

		public void Add_RebarNode(decimal X, decimal Y, string XDATA_String = "", decimal draw_scale = 1m)
		{
			int num = 1;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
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
								if (num2 == 996)
								{
									goto end_IL_0014;
								}
								goto case 3;
							}
							cSTR_DrawingObject.x1 = X;
							num3 = 6;
							continue;
						case 8:
							xTable.Add_Row(cSTR_DrawingObject2);
							num3 = 7;
							continue;
						case 2:
							break;
						case 5:
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Rebar_Node;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
							{
								num3 = 2;
							}
							continue;
						case 0:
							cSTR_DrawingObject = cSTR_DrawingObject2;
							num3 = 5;
							continue;
						case 4:
							cSTR_DrawingObject.xdata = XDATA_String;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
							{
								num3 = 7;
							}
							continue;
						case 3:
							cSTR_DrawingObject = null;
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
							{
								num3 = 6;
							}
							continue;
						case 1:
							cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
							{
								num3 = 9;
							}
							continue;
						case 6:
							cSTR_DrawingObject.y1 = Y;
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
							{
								num3 = 4;
							}
							continue;
						case 7:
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
				cSTR_DrawingObject.draw_scale = draw_scale;
				num = 15;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
				{
					num = 8;
				}
			}
		}

		public void Add_Rebar_Type1(ArrayList point_array, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer = clsSYS_TYPE.KCS_DrawingObjectLayer.STEEL, string XDATA_String = "", string indentify_data = "")
		{
			int num = 12;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
			clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = default;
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
							if (num2 != 19)
							{
								if (num2 == 1000)
								{
									goto end_IL_0014;
								}
								goto case 2;
							}
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Rebar_Type1;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
							{
								num3 = 0;
							}
							continue;
						case 2:
							cSTR_DrawingObject = null;
							num3 = 4;
							continue;
						case 11:
							break;
						case 4:
							xTable.Add_Row(cSTR_DrawingObject2);
							num3 = 9;
							continue;
						case 5:
							cSTR_DrawingObject.coors = h25jtJZb7HgRp05x1wn.kopZRU57Zt(point_array);
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
							{
								num3 = 7;
							}
							continue;
						case 12:
							cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 11;
							continue;
						case 6:
							sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b != 0)
							{
								num3 = 8;
							}
							continue;
						case 3:
							cSTR_DrawingObject.indentify_data = indentify_data;
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
							{
								num3 = 3;
							}
							continue;
						case 1:
							if (flag)
							{
								num3 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
								{
									num3 = 1;
								}
								continue;
							}
							goto case 2;
						case 0:
							cSTR_DrawingObject.layer = xlayer;
							num3 = 18;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
							{
								num3 = 5;
							}
							continue;
						case 8:
							cSTR_DrawingObject.order_id = sTR_DrawingObject_IndentifyData.order_id;
							num3 = 2;
							continue;
						case 10:
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(indentify_data, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
							num3 = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
							{
								num3 = 1;
							}
							continue;
						case 7:
							cSTR_DrawingObject.xdata = XDATA_String;
							num3 = 10;
							continue;
						case 9:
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
				cSTR_DrawingObject = cSTR_DrawingObject2;
				num = 19;
			}
		}

		public void Add_RebarNotes_Type1(clsSYS_TYPE.STR_BAR_INFO xBarInfo, ArrayList point_array, int draw_scale, clsSYS_TYPE.ENUM_LeaderHeadType LeaderHeadType = clsSYS_TYPE.ENUM_LeaderHeadType.Stick, string XDATA_String = "", string indentify_data = "")
		{
			int num = 7;
			bool flag = default;
			clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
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
							if (num2 != 21)
							{
								if (num2 == 1002)
								{
									goto end_IL_0014;
								}
								goto case 0;
							}
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(indentify_data, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
							{
								num3 = 6;
							}
							continue;
						case 13:
							sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data);
							num = 2;
							break;
						case 3:
							cSTR_DrawingObject2.coors = h25jtJZb7HgRp05x1wn.kopZRU57Zt(point_array);
							num3 = 10;
							continue;
						case 9:
							return;
						case 10:
							cSTR_DrawingObject2.draw_scale = new decimal(draw_scale);
							num3 = 8;
							continue;
						case 5:
							cSTR_DrawingObject2.xdata = XDATA_String;
							num = 21;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
							{
								num = 14;
							}
							break;
						case 1:
							cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.RebarNotes_Type1;
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb != 0)
							{
								num3 = 10;
							}
							continue;
						case 12:
							cSTR_DrawingObject2 = null;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
							{
								num3 = 4;
							}
							continue;
						case 8:
							cSTR_DrawingObject2.leader_head_type = LeaderHeadType;
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
							{
								num3 = 5;
							}
							continue;
						case 2:
							cSTR_DrawingObject2.order_id = sTR_DrawingObject_IndentifyData.order_id;
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
							{
								num3 = 12;
							}
							continue;
						case 14:
							cSTR_DrawingObject2.indentify_data = indentify_data;
							num3 = 21;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
							{
								num3 = 13;
							}
							continue;
						case 0:
							if (flag)
							{
								num3 = 14;
								continue;
							}
							goto case 12;
						case 7:
							cSTR_DrawingObject = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
							{
								num3 = 12;
							}
							continue;
						case 11:
							cSTR_DrawingObject2.label = xBarInfo.Get_to_String();
							num3 = 3;
							continue;
						case 6:
							cSTR_DrawingObject2 = cSTR_DrawingObject;
							num3 = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
							{
								num3 = 1;
							}
							continue;
						case 4:
							xTable.Add_Row(cSTR_DrawingObject);
							num3 = 20;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
							{
								num3 = 9;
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

		public void Add_Stirrup_Round(decimal X1, decimal Y1, decimal X2, decimal Y2, string XDATA_String = "", string indentify_data = "")
		{
			int num = 15;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
			bool flag = default;
			clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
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
							if (num2 != 22)
							{
								if (num2 == 1003)
								{
									goto end_IL_0014;
								}
								goto case 8;
							}
							xTable.Add_Row(cSTR_DrawingObject2);
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
							{
								num3 = 14;
							}
							continue;
						case 15:
							cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num = 14;
							break;
						case 1:
							if (!flag)
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
								{
									num3 = 13;
								}
								continue;
							}
							goto case 3;
						case 5:
							sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data);
							num3 = 4;
							continue;
						case 7:
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(indentify_data, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
							{
								num3 = 1;
							}
							continue;
						case 3:
							cSTR_DrawingObject.indentify_data = indentify_data;
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
							{
								num3 = 9;
							}
							continue;
						case 14:
							cSTR_DrawingObject = cSTR_DrawingObject2;
							num3 = 6;
							continue;
						case 12:
							cSTR_DrawingObject.x1 = X1;
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
							{
								num3 = 2;
							}
							continue;
						case 8:
							cSTR_DrawingObject.xdata = XDATA_String;
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
							{
								num3 = 6;
							}
							continue;
						case 11:
							cSTR_DrawingObject.y2 = Y2;
							num3 = 8;
							continue;
						case 9:
							cSTR_DrawingObject.x2 = X2;
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
							{
								num3 = 16;
							}
							continue;
						case 4:
							cSTR_DrawingObject.order_id = sTR_DrawingObject_IndentifyData.order_id;
							num3 = 13;
							continue;
						case 0:
						case 13:
							cSTR_DrawingObject = null;
							num = 22;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
							{
								num = 15;
							}
							break;
						case 6:
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Stirrup_Round;
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
							{
								num3 = 12;
							}
							continue;
						case 2:
							cSTR_DrawingObject.y1 = Y1;
							num3 = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
							{
								num3 = 9;
							}
							continue;
						case 10:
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
			}
		}

		public void Add_CTK_Table(decimal X, decimal Y)
		{
			int num = 5;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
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
								goto case 4;
							}
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.CTK_Table;
							num3 = 6;
							continue;
						case 0:
							cSTR_DrawingObject.y1 = Y;
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
							{
								num3 = 1;
							}
							continue;
						case 2:
							return;
						case 3:
							xTable.Add_Row(cSTR_DrawingObject2);
							num = 2;
							break;
						case 5:
							cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num = 4;
							break;
						case 6:
							cSTR_DrawingObject.x1 = X;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
							{
								num3 = 7;
							}
							continue;
						case 4:
							cSTR_DrawingObject = cSTR_DrawingObject2;
							num = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
							{
								num = 13;
							}
							break;
						case 1:
							cSTR_DrawingObject = null;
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

		public void Add_SnapPoint(decimal X, decimal Y)
		{
			int num = 1;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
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
								goto case 4;
							}
							return;
						case 0:
							cSTR_DrawingObject2 = cSTR_DrawingObject;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
							{
								num3 = 6;
							}
							continue;
						case 6:
							cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Snap_Point;
							num3 = 5;
							continue;
						case 2:
							break;
						case 4:
							cSTR_DrawingObject2.y1 = Y;
							num3 = 3;
							continue;
						case 3:
							cSTR_DrawingObject2 = null;
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
							{
								num3 = 2;
							}
							continue;
						case 5:
							cSTR_DrawingObject2.x1 = X;
							num3 = 4;
							continue;
						case 1:
							cSTR_DrawingObject = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f != 0)
							{
								num3 = 0;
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
				xTable.Add_Row(cSTR_DrawingObject);
				num = 13;
			}
		}

		public void Add_Point(decimal X, decimal Y)
		{
			int num = 4;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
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
								goto case 4;
							}
							cSTR_DrawingObject2.y1 = Y;
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
							{
								num3 = 1;
							}
							continue;
						case 2:
							cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Snap_Point;
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
							{
								num3 = 2;
							}
							continue;
						case 0:
							return;
						case 3:
							cSTR_DrawingObject2 = cSTR_DrawingObject;
							num3 = 2;
							continue;
						case 5:
							cSTR_DrawingObject2.x1 = X;
							num = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
							{
								num = 3;
							}
							break;
						case 4:
							cSTR_DrawingObject = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
							{
								num3 = 2;
							}
							continue;
						case 1:
							cSTR_DrawingObject2 = null;
							num = 6;
							break;
						case 6:
							xTable.Add_Row(cSTR_DrawingObject);
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
							{
								num3 = 0;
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

		public void Add_StructureModelSymbol_Support(decimal X, decimal Y, int support_type)
		{
			int num = 2;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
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
							if (num2 != 14)
							{
								if (num2 == 995)
								{
									goto end_IL_0014;
								}
								goto case 2;
							}
							cSTR_DrawingObject.label = HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(support_type, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
							{
								num3 = 5;
							}
							continue;
						case 1:
							cSTR_DrawingObject = cSTR_DrawingObject2;
							num3 = 6;
							continue;
						case 5:
							xTable.Add_Row(cSTR_DrawingObject2);
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
							{
								num3 = 7;
							}
							continue;
						case 2:
							cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
							{
								num3 = 1;
							}
							continue;
						case 7:
							return;
						case 4:
							cSTR_DrawingObject = null;
							num3 = 5;
							continue;
						case 0:
							cSTR_DrawingObject.x1 = X;
							num3 = 3;
							continue;
						case 3:
							cSTR_DrawingObject.y1 = Y;
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
							{
								num3 = 3;
							}
							continue;
						case 6:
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
				cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.StructureModelSymbol_Support;
				num = 14;
			}
		}

		public void Add_StructureModelSymbol_Point(decimal X, decimal Y)
		{
			int num = 6;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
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
								goto case 6;
							}
							xTable.Add_Row(cSTR_DrawingObject2);
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
							{
								num3 = 2;
							}
							continue;
						case 4:
							break;
						case 6:
							cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 5;
							continue;
						case 5:
							cSTR_DrawingObject = cSTR_DrawingObject2;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
							{
								num3 = 10;
							}
							continue;
						case 0:
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.StructureModelSymbol_Point;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
							{
								num3 = 11;
							}
							continue;
						case 2:
							return;
						case 1:
							cSTR_DrawingObject.x1 = X;
							num3 = 3;
							continue;
						case 3:
							cSTR_DrawingObject.y1 = Y;
							num3 = 4;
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
				cSTR_DrawingObject = null;
				num = 13;
			}
		}

		public void Add_StructureModelSymbol_Joint(decimal X, decimal Y)
		{
			int num = 2;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
			clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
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
								goto case 4;
							}
							cSTR_DrawingObject.type_id = clsSYS_TYPE.KCS_DrawingObjectType.StructureModelSymbol_Joint;
							num3 = 3;
							continue;
						case 2:
							cSTR_DrawingObject2 = new clsKCS_DrawingObject.cSTR_DrawingObject();
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
							{
								num3 = 2;
							}
							continue;
						case 0:
							return;
						case 6:
							cSTR_DrawingObject.y1 = Y;
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
							{
								num3 = 13;
							}
							continue;
						case 4:
							cSTR_DrawingObject = null;
							num3 = 5;
							continue;
						case 5:
							xTable.Add_Row(cSTR_DrawingObject2);
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
							{
								num3 = 0;
							}
							continue;
						case 3:
							cSTR_DrawingObject.x1 = X;
							num3 = 6;
							continue;
						case 1:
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
				cSTR_DrawingObject = cSTR_DrawingObject2;
				num = 5;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
				{
					num = 13;
				}
			}
		}

		static clsKCS_DrawingObjectData()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool zW2GRkTWxk2PmZ7IvxQc()
		{
			return haT5dATWZrERaI9EJs2e == null;
		}

		internal static clsKCS_DrawingObjectData l6SpgUTW4WSmqASV1sap()
		{
			return haT5dATWZrERaI9EJs2e;
		}
	}

	public static clsKCS_DrawingObjectData Data_DrawingObject;

	internal static clsKCS_DrawingObject_v0 SgEqKaTQy1QOM40ctLSe;

	static clsKCS_DrawingObject_v0()
	{
		int num = 3;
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
						if (num2 == 10)
						{
							return;
						}
						goto end_IL_0014;
					case 3:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
						{
							num3 = 2;
						}
						continue;
					case 1:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
						{
							num3 = 7;
						}
						continue;
					case 2:
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 1;
						continue;
					case 0:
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
			while (num2 == 991);
			Data_DrawingObject = new clsKCS_DrawingObjectData();
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
			{
				num = 5;
			}
		}
	}

	public clsKCS_DrawingObject_v0()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
		{
			num = 3;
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

	public static ArrayList Return_RegionPoints_for_Circle(decimal X, decimal Y, decimal R, int xStep = 16)
	{
		int num = 4;
		int num5 = default;
		decimal y = default;
		decimal num4 = default;
		ArrayList result = default;
		ArrayList arrayList = default;
		decimal x = default;
		decimal num7 = default;
		int num6 = default;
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
						if (num2 != 19)
						{
							if (num2 == 1000)
							{
								goto end_IL_0014;
							}
							goto case 12;
						}
						num5 = checked(num5 + 1);
						num3 = 11;
						continue;
					case 12:
						y = new decimal(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(Y, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) + OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(R, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) * SKdjXbT5D2wVa3TICYiP.DwUTAOlWLtI(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num4, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), SKdjXbT5D2wVa3TICYiP.YhAT5RRqc7p));
						num3 = 6;
						continue;
					case 7:
						result = arrayList;
						num3 = 8;
						continue;
					case 6:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_TYPE.cSTR_Point(x, y), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 19;
						break;
					case 0:
						num5 = 0;
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
						{
							num3 = 2;
						}
						continue;
					case 3:
						num7 = new decimal(Math.PI * 2.0 / (double)xStep);
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
						arrayList = new ArrayList();
						num3 = 3;
						continue;
					case 8:
					case 10:
						return result;
					case 1:
						num6 = xStep;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
						{
							num3 = 0;
						}
						continue;
					case 5:
						num4 = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(num7, new decimal(num5), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
						num3 = 9;
						continue;
					case 2:
					case 11:
						if (num5 > num6)
						{
							num = 7;
							break;
						}
						goto case 5;
					case 9:
						x = new decimal(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(X, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) + OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(R, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) * c99quUT5cjmQFxXK2gqy.DwUTAOlWLtI(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num4, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), c99quUT5cjmQFxXK2gqy.nOPT5ELkidi));
						num3 = 12;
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

	internal static bool rZs5sVTQi8CxAi27we10()
	{
		return SgEqKaTQy1QOM40ctLSe == null;
	}

	internal static clsKCS_DrawingObject_v0 fm6iibTQr5tkO6SaYTUj()
	{
		return SgEqKaTQy1QOM40ctLSe;
	}
}
