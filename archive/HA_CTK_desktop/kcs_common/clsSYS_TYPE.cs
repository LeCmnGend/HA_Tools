using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using GeneratedNamespace_0006;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using GeneratedNamespace_0024;
using TEgiIpq4XelSMI4I2c7;
using GeneratedNamespace_0032;
using GeneratedNamespace_0041;

namespace kcs_common;

public class clsSYS_TYPE
{
	public class KCS_DrawingObjectData : KCS_Database<cSTR_DrawingObject>
	{
		internal static KCS_DrawingObjectData e3jRZX6f3sdOiPxVQIrV;

		public KCS_DrawingObjectData()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		public void Get_Boundary(ref decimal X_min, ref decimal Y_min, ref decimal X_max, ref decimal Y_max)
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = this.OrderBy([SpecialName] (cSTR_DrawingObject x) => x.boundary_x1).First();
			X_min = cSTR_DrawingObject2.boundary_x1;
			cSTR_DrawingObject2 = this.OrderByDescending([SpecialName] (cSTR_DrawingObject x) => x.boundary_x2).First();
			X_max = cSTR_DrawingObject2.boundary_x2;
			cSTR_DrawingObject2 = this.OrderBy([SpecialName] (cSTR_DrawingObject x) => x.boundary_y1).First();
			Y_min = cSTR_DrawingObject2.boundary_y1;
			cSTR_DrawingObject2 = this.OrderByDescending([SpecialName] (cSTR_DrawingObject x) => x.boundary_y2).First();
			Y_max = cSTR_DrawingObject2.boundary_y2;
		}

		public void Add_ARC(decimal X, decimal Y, decimal R, decimal startAngle, decimal endAngle, KCS_DrawingObjectLayer xlayer, string XDATA_String = "", string indentify_data = "", bool is_ForSelectObject = false)
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.ARC;
			cSTR_DrawingObject3.layer = xlayer;
			cSTR_DrawingObject3.x1 = X;
			cSTR_DrawingObject3.y1 = Y;
			cSTR_DrawingObject3.r = R;
			cSTR_DrawingObject3.startAngle = startAngle;
			cSTR_DrawingObject3.endAngle = endAngle;
			cSTR_DrawingObject3.xdata = XDATA_String;
			cSTR_DrawingObject3.is_ForSelectObject = is_ForSelectObject;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject3.indentify_data = indentify_data;
				cSTR_DrawingObject3.order_id = new STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject3.Set_Boundary();
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_Line(decimal X1, decimal Y1, decimal X2, decimal Y2, KCS_DrawingObjectLayer xlayer, string XDATA_String = "", string indentify_data = "", bool is_ForSelectObject = false)
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.Line;
			cSTR_DrawingObject3.layer = xlayer;
			cSTR_DrawingObject3.x1 = X1;
			cSTR_DrawingObject3.y1 = Y1;
			cSTR_DrawingObject3.x2 = X2;
			cSTR_DrawingObject3.y2 = Y2;
			cSTR_DrawingObject3.xdata = XDATA_String;
			cSTR_DrawingObject3.is_ForSelectObject = is_ForSelectObject;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject3.indentify_data = indentify_data;
				cSTR_DrawingObject3.order_id = new STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject3.Set_Boundary();
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_Line(cSTR_Point P1, cSTR_Point P2, KCS_DrawingObjectLayer xlayer, string XDATA_String = "", string indentify_data = "", bool is_ForSelectObject = false)
		{
			Add_Line(P1.X, P1.Y, P2.X, P2.Y, xlayer, XDATA_String, indentify_data, is_ForSelectObject);
		}

		public void Add_Line(cSTR_Line xLine, KCS_DrawingObjectLayer xlayer, string XDATA_String = "", string indentify_data = "", bool is_ForSelectObject = false)
		{
			Add_Line(xLine.Get_P1(), xLine.Get_P2(), xlayer, XDATA_String, indentify_data, is_ForSelectObject);
		}

		public void Add_Rectangule(decimal X1, decimal Y1, decimal X2, decimal Y2, KCS_DrawingObjectLayer xlayer, string XDATA_String = "", string indentify_data = "")
		{
			if (decimal.Compare(X1, X2) > 0)
			{
				object Value_ = X1;
				object Value_2 = X2;
				Helper_Func.Trao_Doi_Gia_Tri(ref Value_, ref Value_2);
				X2 = Conversions.ToDecimal(Value_2);
				X1 = Conversions.ToDecimal(Value_);
			}
			if (decimal.Compare(Y1, Y2) > 0)
			{
				object Value_2 = Y1;
				object Value_ = Y2;
				Helper_Func.Trao_Doi_Gia_Tri(ref Value_2, ref Value_);
				Y2 = Conversions.ToDecimal(Value_);
				Y1 = Conversions.ToDecimal(Value_2);
			}
			Add_Line(X1, Y1, X1, Y2, xlayer, XDATA_String, indentify_data);
			Add_Line(X2, Y1, X2, Y2, xlayer, XDATA_String, indentify_data);
			Add_Line(X1, Y1, X2, Y1, xlayer, XDATA_String, indentify_data);
			Add_Line(X1, Y2, X2, Y2, xlayer, XDATA_String, indentify_data);
		}

		public void Add_FillRectangule(decimal X1, decimal Y1, decimal X2, decimal Y2, KCS_DrawingObjectLayer xlayer, string indentify_data = "", bool is_ForSelectObject = false)
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.Rectangule;
			cSTR_DrawingObject3.layer = xlayer;
			cSTR_DrawingObject3.x1 = X1;
			cSTR_DrawingObject3.y1 = Y1;
			cSTR_DrawingObject3.x2 = X2;
			cSTR_DrawingObject3.y2 = Y2;
			cSTR_DrawingObject3.is_ForSelectObject = is_ForSelectObject;
			cSTR_DrawingObject3.is_filled = true;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject3.indentify_data = indentify_data;
				cSTR_DrawingObject3.order_id = new STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject3.Set_Boundary();
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_Circle(decimal X, decimal Y, decimal R, KCS_DrawingObjectLayer xlayer, string XDATA_String = "", string indentify_data = "")
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.Circle;
			cSTR_DrawingObject3.layer = xlayer;
			cSTR_DrawingObject3.x1 = X;
			cSTR_DrawingObject3.y1 = Y;
			cSTR_DrawingObject3.r = R;
			cSTR_DrawingObject3.xdata = XDATA_String;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject3.indentify_data = indentify_data;
				cSTR_DrawingObject3.order_id = new STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject3.Set_Boundary();
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_FillCircle(decimal X, decimal Y, decimal R, KCS_DrawingObjectLayer xlayer, string indentify_data = "", bool is_ForSelectObject = false)
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.Circle;
			cSTR_DrawingObject3.layer = xlayer;
			cSTR_DrawingObject3.x1 = X;
			cSTR_DrawingObject3.y1 = Y;
			cSTR_DrawingObject3.r = R;
			cSTR_DrawingObject3.is_filled = true;
			cSTR_DrawingObject3.is_ForSelectObject = is_ForSelectObject;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject3.indentify_data = indentify_data;
				cSTR_DrawingObject3.order_id = new STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject3.Set_Boundary();
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_Polyline(ArrayList point_array, KCS_DrawingObjectLayer xlayer, string XDATA_String = "", string indentify_data = "")
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.Polyline;
			cSTR_DrawingObject3.layer = xlayer;
			cSTR_DrawingObject3.coors = GeneratedType_0100.gSpY1JiAeI(point_array);
			cSTR_DrawingObject3.xdata = XDATA_String;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject3.indentify_data = indentify_data;
				cSTR_DrawingObject3.order_id = new STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject3.Set_Boundary();
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_Polyline(List<cSTR_Point> point_list, KCS_DrawingObjectLayer xlayer, string XDATA_String = "", string indentify_data = "")
		{
			ArrayList arrayList = new ArrayList();
			foreach (cSTR_Point item in point_list)
			{
				arrayList.Add(item);
			}
			Add_Polyline(arrayList, xlayer, XDATA_String, indentify_data);
		}

		public void Add_Polygon(ArrayList point_array, KCS_DrawingObjectLayer xlayer, string indentify_data = "", bool is_ForSelectObject = false)
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.Polygon;
			cSTR_DrawingObject3.layer = xlayer;
			cSTR_DrawingObject3.coors = GeneratedType_0100.gSpY1JiAeI(point_array);
			cSTR_DrawingObject3.is_filled = true;
			cSTR_DrawingObject3.is_ForSelectObject = is_ForSelectObject;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject3.indentify_data = indentify_data;
				cSTR_DrawingObject3.order_id = new STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject3.Set_Boundary();
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_Polygon(List<cSTR_Point> point_list, KCS_DrawingObjectLayer xlayer, string indentify_data = "", bool is_ForSelectObject = false)
		{
			ArrayList arrayList = new ArrayList();
			foreach (cSTR_Point item in point_list)
			{
				arrayList.Add(item);
			}
			Add_Polygon(arrayList, xlayer, indentify_data, is_ForSelectObject);
		}

		public void Add_Polygon(List<cSTR_Point> point_list, KCS_DrawingObjectLayer fill_layer, KCS_DrawingObjectLayer border_layer, string indentify_data = "", bool is_ForSelectObject = false)
		{
			Add_Polygon(point_list, fill_layer, indentify_data, is_ForSelectObject);
			List<cSTR_Point> list = new List<cSTR_Point>();
			list.AddRange(point_list);
			list.Add(list[0]);
			Add_Polyline(list, KCS_DrawingObjectLayer.BORDER);
		}

		public void Add_Leader(ArrayList point_array, KCS_DrawingObjectLayer xlayer, KCS_LeaderHeadType LeaderHearType, int draw_scale, string indentify_data = "")
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.Leader;
			cSTR_DrawingObject3.layer = xlayer;
			cSTR_DrawingObject3.coors = GeneratedType_0100.gSpY1JiAeI(point_array);
			cSTR_DrawingObject3.leader_head_type = LeaderHearType;
			cSTR_DrawingObject3.draw_scale = new decimal(draw_scale);
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject3.indentify_data = indentify_data;
				cSTR_DrawingObject3.order_id = new STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject3.Set_Boundary();
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_RegionForSelect(ArrayList point_array, KCS_DrawingObjectLayer xlayer, string indentify_data = "")
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.RegionForSelect;
			cSTR_DrawingObject3.layer = xlayer;
			cSTR_DrawingObject3.coors = GeneratedType_0100.gSpY1JiAeI(point_array);
			cSTR_DrawingObject3.is_filled = true;
			cSTR_DrawingObject3.is_ForSelectObject = true;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject3.indentify_data = indentify_data;
				cSTR_DrawingObject3.order_id = new STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject3.Set_Boundary();
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_DIM(decimal X1, decimal Y1, decimal X2, decimal Y2, decimal dim_foot, clsSYS_VAR.KCS_SideValue dim_sidevalue, int dim_scale, string dim_value = "")
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.Dimension;
			cSTR_DrawingObject3.layer = KCS_DrawingObjectLayer.DIM;
			cSTR_DrawingObject3.x1 = X1;
			cSTR_DrawingObject3.y1 = Y1;
			cSTR_DrawingObject3.x2 = X2;
			cSTR_DrawingObject3.y2 = Y2;
			cSTR_DrawingObject3.label = dim_value;
			cSTR_DrawingObject3.dim_foot = dim_foot;
			cSTR_DrawingObject3.draw_scale = new decimal(dim_scale);
			cSTR_DrawingObject3.dim_sidevalue = dim_sidevalue;
			cSTR_DrawingObject3.Set_Boundary();
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_Text(decimal X, decimal Y, string text_content, decimal text_height, decimal text_rotation_radian, KCS_TextAlignment text_alignment, string XDATA_String = "", KCS_DrawingObjectLayer xlayer = KCS_DrawingObjectLayer.TEXT, string indentify_data = "", ENUM_FontStyle text_style = ENUM_FontStyle.Regular, decimal text_widthfactor = 1m, bool is_ForSelectObject = false)
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.Text;
			cSTR_DrawingObject3.layer = xlayer;
			cSTR_DrawingObject3.label = text_content;
			cSTR_DrawingObject3.x1 = X;
			cSTR_DrawingObject3.y1 = Y;
			cSTR_DrawingObject3.text_height = text_height;
			cSTR_DrawingObject3.text_style = text_style;
			cSTR_DrawingObject3.rotation = text_rotation_radian;
			cSTR_DrawingObject3.text_alignment = text_alignment;
			cSTR_DrawingObject3.text_widthfactor = text_widthfactor;
			cSTR_DrawingObject3.xdata = XDATA_String;
			cSTR_DrawingObject3.indentify_data = indentify_data;
			cSTR_DrawingObject3.is_ForSelectObject = is_ForSelectObject;
			cSTR_DrawingObject3.Set_Boundary();
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_Hatch(ArrayList point_array, KCS_DrawingObjectLayer xlayer, string hatch_pattern, decimal hatch_scale, string indentify_data = "")
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.Hatch;
			cSTR_DrawingObject3.label = hatch_pattern;
			cSTR_DrawingObject3.layer = xlayer;
			cSTR_DrawingObject3.coors = GeneratedType_0100.gSpY1JiAeI(point_array);
			cSTR_DrawingObject3.draw_scale = hatch_scale;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject3.indentify_data = indentify_data;
				cSTR_DrawingObject3.order_id = new STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject3.Set_Boundary();
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_Block(string blockname, decimal Xo, decimal Yo, KCS_DrawingObjectLayer xlayer, decimal scale = 1m, decimal rotation = 0m, bool is_mirror = false)
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.Block;
			cSTR_DrawingObject3.label = blockname;
			cSTR_DrawingObject3.x1 = Xo;
			cSTR_DrawingObject3.y1 = Yo;
			cSTR_DrawingObject3.layer = xlayer;
			cSTR_DrawingObject3.draw_scale = scale;
			cSTR_DrawingObject3.rotation = rotation;
			cSTR_DrawingObject3.other_option = is_mirror;
			cSTR_DrawingObject3.Set_Boundary();
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_Bolt(decimal X1, decimal Y1, int Bolt_Diameter, decimal plate_thickness, decimal rotation, KCS_DrawingObjectLayer xlayer = KCS_DrawingObjectLayer.SSD)
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.Bolt;
			cSTR_DrawingObject3.x1 = X1;
			cSTR_DrawingObject3.y1 = Y1;
			cSTR_DrawingObject3.layer = xlayer;
			cSTR_DrawingObject3.rotation = rotation;
			cSTR_DrawingObject3.diameter = new decimal(Bolt_Diameter);
			cSTR_DrawingObject3.thickness = plate_thickness;
			cSTR_DrawingObject3.Set_Boundary();
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_BreakLine(decimal X1, decimal Y1, decimal X2, decimal Y2, int draw_scale, KCS_DrawingObjectLayer xlayer, string indentify_data = "", bool is_ForSelectObject = false)
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.BreakLine;
			cSTR_DrawingObject3.layer = xlayer;
			cSTR_DrawingObject3.x1 = X1;
			cSTR_DrawingObject3.y1 = Y1;
			cSTR_DrawingObject3.x2 = X2;
			cSTR_DrawingObject3.y2 = Y2;
			cSTR_DrawingObject3.draw_scale = new decimal(draw_scale);
			cSTR_DrawingObject3.is_ForSelectObject = is_ForSelectObject;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject3.indentify_data = indentify_data;
				cSTR_DrawingObject3.order_id = new STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject3.Set_Boundary();
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_Stick(decimal X, decimal Y, int draw_scale, KCS_DrawingObjectLayer xlayer = KCS_DrawingObjectLayer.DIM_STICK)
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.Stick;
			cSTR_DrawingObject3.layer = xlayer;
			cSTR_DrawingObject3.draw_scale = new decimal(draw_scale);
			cSTR_DrawingObject3.x1 = X;
			cSTR_DrawingObject3.y1 = Y;
			cSTR_DrawingObject3.Set_Boundary();
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_SectionSymbol(decimal X1, decimal Y1, decimal X2, decimal Y2, string xlabel, int draw_scale)
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.Section_Symbol;
			cSTR_DrawingObject3.label = xlabel;
			cSTR_DrawingObject3.draw_scale = new decimal(draw_scale);
			cSTR_DrawingObject3.x1 = X1;
			cSTR_DrawingObject3.y1 = Y1;
			cSTR_DrawingObject3.x2 = X2;
			cSTR_DrawingObject3.y2 = Y2;
			cSTR_DrawingObject3.Set_Boundary();
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_LevelSymbol(decimal X1, decimal Y1, decimal level_inMet, int draw_scale, bool isRightSide = true)
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.Level_Symbol;
			cSTR_DrawingObject3.label = Conversions.ToString(level_inMet);
			cSTR_DrawingObject3.draw_scale = new decimal(draw_scale);
			cSTR_DrawingObject3.x1 = X1;
			cSTR_DrawingObject3.y1 = Y1;
			cSTR_DrawingObject3.other_option = isRightSide;
			cSTR_DrawingObject3.Set_Boundary();
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_RebarNode(decimal X, decimal Y, string XDATA_String = "", decimal draw_scale = 1m)
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.Rebar_Node;
			cSTR_DrawingObject3.draw_scale = draw_scale;
			cSTR_DrawingObject3.x1 = X;
			cSTR_DrawingObject3.y1 = Y;
			cSTR_DrawingObject3.xdata = XDATA_String;
			cSTR_DrawingObject3.Set_Boundary();
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_Rebar_Type1(ArrayList point_array, KCS_DrawingObjectLayer xlayer = KCS_DrawingObjectLayer.STEEL, string XDATA_String = "", string indentify_data = "")
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.Rebar_Type1;
			cSTR_DrawingObject3.layer = xlayer;
			cSTR_DrawingObject3.coors = GeneratedType_0100.gSpY1JiAeI(point_array);
			cSTR_DrawingObject3.xdata = XDATA_String;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject3.indentify_data = indentify_data;
				cSTR_DrawingObject3.order_id = new STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject3.Set_Boundary();
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_RebarNotes_Type1(STR_BAR_INFO xBarInfo, ArrayList point_array, int draw_scale, KCS_LeaderHeadType LeaderHeadType = KCS_LeaderHeadType.Stick, string XDATA_String = "", string indentify_data = "")
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.RebarNotes_Type1;
			cSTR_DrawingObject3.label = xBarInfo.Get_to_String();
			cSTR_DrawingObject3.coors = GeneratedType_0100.gSpY1JiAeI(point_array);
			cSTR_DrawingObject3.draw_scale = new decimal(draw_scale);
			cSTR_DrawingObject3.leader_head_type = LeaderHeadType;
			cSTR_DrawingObject3.xdata = XDATA_String;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject3.indentify_data = indentify_data;
				cSTR_DrawingObject3.order_id = new STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject3.Set_Boundary();
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_Stirrup_Round(decimal X1, decimal Y1, decimal X2, decimal Y2, string XDATA_String = "", string indentify_data = "")
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.Stirrup_Round;
			cSTR_DrawingObject3.x1 = X1;
			cSTR_DrawingObject3.y1 = Y1;
			cSTR_DrawingObject3.x2 = X2;
			cSTR_DrawingObject3.y2 = Y2;
			cSTR_DrawingObject3.xdata = XDATA_String;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject3.indentify_data = indentify_data;
				cSTR_DrawingObject3.order_id = new STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject3.Set_Boundary();
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_CTK_Table(decimal X, decimal Y)
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.CTK_Table;
			cSTR_DrawingObject3.x1 = X;
			cSTR_DrawingObject3.y1 = Y;
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_SnapPoint(decimal X, decimal Y)
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.Snap_Point;
			cSTR_DrawingObject3.x1 = X;
			cSTR_DrawingObject3.y1 = Y;
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_Point(decimal X, decimal Y)
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.Snap_Point;
			cSTR_DrawingObject3.x1 = X;
			cSTR_DrawingObject3.y1 = Y;
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_StructureModelSymbol_Support(decimal X, decimal Y, int support_type)
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.StructureModelSymbol_Support;
			cSTR_DrawingObject3.label = Conversions.ToString(support_type);
			cSTR_DrawingObject3.x1 = X;
			cSTR_DrawingObject3.y1 = Y;
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_StructureModelSymbol_Point(decimal X, decimal Y)
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.StructureModelSymbol_Point;
			cSTR_DrawingObject3.x1 = X;
			cSTR_DrawingObject3.y1 = Y;
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_StructureModelSymbol_Joint(decimal X, decimal Y)
		{
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.StructureModelSymbol_Joint;
			cSTR_DrawingObject3.x1 = X;
			cSTR_DrawingObject3.y1 = Y;
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		public void Add_Steel_HSection(decimal X, decimal Y, decimal H, decimal B, decimal tw, decimal tf, decimal Dx, decimal Dy, decimal rotation, KCS_DrawingObjectLayer xlayer = KCS_DrawingObjectLayer.SSD)
		{
			cSTR_FrameSection xobject = new cSTR_FrameSection
			{
				t3 = H,
				t2 = B,
				tw = tw,
				tf = tf
			};
			cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
			cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
			cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.Steel_HSection;
			cSTR_DrawingObject3.x1 = X;
			cSTR_DrawingObject3.y1 = Y;
			cSTR_DrawingObject3.dx = Dx;
			cSTR_DrawingObject3.dy = Dy;
			cSTR_DrawingObject3.rotation = rotation;
			cSTR_DrawingObject3.attribute = clsFunc_JSON.JSON_Convert_Class_to_JSON(xobject);
			cSTR_DrawingObject3.layer = xlayer;
			cSTR_DrawingObject3 = null;
			Add(cSTR_DrawingObject2);
		}

		static KCS_DrawingObjectData()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool Wtjysm6faCIvtPrPE4hY()
		{
			return e3jRZX6f3sdOiPxVQIrV == null;
		}

		internal static KCS_DrawingObjectData r18T6H6fCO9inYxlE70V()
		{
			return e3jRZX6f3sdOiPxVQIrV;
		}
	}

	public class cSTR_DrawingObject
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int int32Field_0623;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private KCS_DrawingObjectType WItph24gyM;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int int32Field_0624;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private KCS_DrawingObjectLayer ogGpELWErc;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string EpepiJRRmT;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0625;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_0626;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal pEMpeavyn4;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0627;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0628;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0629;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0630;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal dlgpuS7rr3;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0631;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0632;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0633;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal bqNprJNUWE;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0634;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool UNDpzVZOkT;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool FXNIT8JQVR;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0635;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private clsSYS_VAR.KCS_SideValue kCS_SideValueField_0636;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private KCS_LeaderHeadType kCS_LeaderHeadTypeField_0637;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0638;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string xNQIOEYKq6;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0639;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private bool booleanField_0640;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0641;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private KCS_TextAlignment kCS_TextAlignmentField_0642;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0643;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ENUM_FontStyle WS1IDWBYtZ;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0644;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal LxkINTiKHM;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0645;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0646;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0647;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0648;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0649;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool booleanField_0650;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0651;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string mxuIYdTUVa;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ENUM_Selection_Status eNUM_Selection_StatusField_0652;

		internal static cSTR_DrawingObject qEND2C6fGha4HG1SNvJ9;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0623;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0623 = value;
			}
		}

		public KCS_DrawingObjectType type_id
		{
			[CompilerGenerated]
			get
			{
				return WItph24gyM;
			}
			[CompilerGenerated]
			set
			{
				WItph24gyM = value;
			}
		}

		public int order_id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0624;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0624 = value;
			}
		}

		public KCS_DrawingObjectLayer layer
		{
			[CompilerGenerated]
			get
			{
				return ogGpELWErc;
			}
			[CompilerGenerated]
			set
			{
				ogGpELWErc = value;
			}
		}

		public string layer_cad
		{
			[CompilerGenerated]
			get
			{
				return EpepiJRRmT;
			}
			[CompilerGenerated]
			set
			{
				EpepiJRRmT = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0625;
			}
			[CompilerGenerated]
			set
			{
				stringField_0625 = value;
			}
		}

		public string attribute
		{
			[CompilerGenerated]
			get
			{
				return stringField_0626;
			}
			[CompilerGenerated]
			set
			{
				stringField_0626 = value;
			}
		}

		public decimal x1
		{
			[CompilerGenerated]
			get
			{
				return pEMpeavyn4;
			}
			[CompilerGenerated]
			set
			{
				pEMpeavyn4 = value;
			}
		}

		public decimal y1
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0627;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0627 = value;
			}
		}

		public decimal x2
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0628;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0628 = value;
			}
		}

		public decimal y2
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0629;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0629 = value;
			}
		}

		public decimal dx
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0630;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0630 = value;
			}
		}

		public decimal dy
		{
			[CompilerGenerated]
			get
			{
				return dlgpuS7rr3;
			}
			[CompilerGenerated]
			set
			{
				dlgpuS7rr3 = value;
			}
		}

		public decimal r
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0631;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0631 = value;
			}
		}

		public decimal diameter
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0632;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0632 = value;
			}
		}

		public decimal rotation
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0633;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0633 = value;
			}
		}

		public decimal startAngle
		{
			[CompilerGenerated]
			get
			{
				return bqNprJNUWE;
			}
			[CompilerGenerated]
			set
			{
				bqNprJNUWE = value;
			}
		}

		public decimal endAngle
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0634;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0634 = value;
			}
		}

		public bool is_filled
		{
			[CompilerGenerated]
			get
			{
				return UNDpzVZOkT;
			}
			[CompilerGenerated]
			set
			{
				UNDpzVZOkT = value;
			}
		}

		public bool is_ForSelectObject
		{
			[CompilerGenerated]
			get
			{
				return FXNIT8JQVR;
			}
			[CompilerGenerated]
			set
			{
				FXNIT8JQVR = value;
			}
		}

		public decimal dim_foot
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0635;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0635 = value;
			}
		}

		public clsSYS_VAR.KCS_SideValue dim_sidevalue
		{
			[CompilerGenerated]
			get
			{
				return kCS_SideValueField_0636;
			}
			[CompilerGenerated]
			set
			{
				kCS_SideValueField_0636 = value;
			}
		}

		public KCS_LeaderHeadType leader_head_type
		{
			[CompilerGenerated]
			get
			{
				return kCS_LeaderHeadTypeField_0637;
			}
			[CompilerGenerated]
			set
			{
				kCS_LeaderHeadTypeField_0637 = value;
			}
		}

		public decimal draw_scale
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0638;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0638 = value;
			}
		}

		public string line_type
		{
			[CompilerGenerated]
			get
			{
				return xNQIOEYKq6;
			}
			[CompilerGenerated]
			set
			{
				xNQIOEYKq6 = value;
			}
		}

		public string coors
		{
			[CompilerGenerated]
			get
			{
				return stringField_0639;
			}
			[CompilerGenerated]
			set
			{
				stringField_0639 = value;
			}
		}

		public bool is_closed
		{
			[CompilerGenerated]
			get
			{
				return booleanField_0640;
			}
			[CompilerGenerated]
			set
			{
				booleanField_0640 = value;
			}
		}

		public decimal text_height
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0641;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0641 = value;
			}
		}

		public KCS_TextAlignment text_alignment
		{
			[CompilerGenerated]
			get
			{
				return kCS_TextAlignmentField_0642;
			}
			[CompilerGenerated]
			set
			{
				kCS_TextAlignmentField_0642 = value;
			}
		}

		public decimal text_widthfactor
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0643;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0643 = value;
			}
		}

		public ENUM_FontStyle text_style
		{
			[CompilerGenerated]
			get
			{
				return WS1IDWBYtZ;
			}
			[CompilerGenerated]
			set
			{
				WS1IDWBYtZ = value;
			}
		}

		public decimal bar_space
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0644;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0644 = value;
			}
		}

		public decimal bar_fi
		{
			[CompilerGenerated]
			get
			{
				return LxkINTiKHM;
			}
			[CompilerGenerated]
			set
			{
				LxkINTiKHM = value;
			}
		}

		public decimal thickness
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0645;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0645 = value;
			}
		}

		public decimal boundary_x1
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0646;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0646 = value;
			}
		}

		public decimal boundary_y1
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0647;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0647 = value;
			}
		}

		public decimal boundary_x2
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0648;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0648 = value;
			}
		}

		public decimal boundary_y2
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0649;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0649 = value;
			}
		}

		public bool other_option
		{
			[CompilerGenerated]
			get
			{
				return booleanField_0650;
			}
			[CompilerGenerated]
			set
			{
				booleanField_0650 = value;
			}
		}

		public string indentify_data
		{
			[CompilerGenerated]
			get
			{
				return stringField_0651;
			}
			[CompilerGenerated]
			set
			{
				stringField_0651 = value;
			}
		}

		public string xdata
		{
			[CompilerGenerated]
			get
			{
				return mxuIYdTUVa;
			}
			[CompilerGenerated]
			set
			{
				mxuIYdTUVa = value;
			}
		}

		public ENUM_Selection_Status selection_status
		{
			[CompilerGenerated]
			get
			{
				return eNUM_Selection_StatusField_0652;
			}
			[CompilerGenerated]
			set
			{
				eNUM_Selection_StatusField_0652 = value;
			}
		}

		public cSTR_DrawingObject()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			selection_status = ENUM_Selection_Status.None;
		}

		public string Get_CAD_Layer()
		{
			return generatedMethod_0615(layer);
		}

		public cSTR_Point Get_P1()
		{
			return new cSTR_Point(x1, y1);
		}

		public cSTR_Point Get_P2()
		{
			return new cSTR_Point(x2, y2);
		}

		public void Set_P1(cSTR_Point xPoint)
		{
			x1 = xPoint.X;
			y1 = xPoint.Y;
		}

		public void Set_P2(cSTR_Point xPoint)
		{
			x2 = xPoint.X;
			y2 = xPoint.Y;
		}

		public cSTR_Line Get_Line()
		{
			return new cSTR_Line(Get_P1(), Get_P2());
		}

		public void Set_Boundary()
		{
			switch (type_id)
			{
			case KCS_DrawingObjectType.Line:
				boundary_x1 = Math.Min(x1, x2);
				boundary_x2 = Math.Max(x1, x2);
				boundary_y1 = Math.Min(y1, y2);
				boundary_y2 = Math.Max(y1, y2);
				break;
			case KCS_DrawingObjectType.Polyline:
			case KCS_DrawingObjectType.Polygon:
			{
				ArrayList arrayList = GeneratedType_0100.qFjYqF29pb(coors);
				if (arrayList.Count == 0)
				{
					break;
				}
				cSTR_Point cSTR_Point2 = (cSTR_Point)arrayList[0];
				boundary_x1 = cSTR_Point2.X;
				boundary_x2 = cSTR_Point2.X;
				boundary_y1 = cSTR_Point2.Y;
				boundary_y2 = cSTR_Point2.Y;
				{
					foreach (cSTR_Point item in arrayList)
					{
						boundary_x1 = Math.Min(boundary_x1, item.X);
						boundary_x2 = Math.Max(boundary_x2, item.X);
						boundary_y1 = Math.Min(boundary_y1, item.Y);
						boundary_y2 = Math.Max(boundary_y2, item.Y);
					}
					break;
				}
			}
			case KCS_DrawingObjectType.Circle:
				boundary_x1 = decimal.Subtract(x1, r);
				boundary_x2 = decimal.Add(x1, r);
				boundary_y1 = decimal.Subtract(y1, r);
				boundary_y2 = decimal.Add(y1, r);
				break;
			case KCS_DrawingObjectType.Rectangule:
				boundary_x1 = Math.Min(x1, x2);
				boundary_x2 = Math.Max(x1, x2);
				boundary_y1 = Math.Min(y1, y2);
				boundary_y2 = Math.Max(y1, y2);
				break;
			case KCS_DrawingObjectType.BlockATT:
			case KCS_DrawingObjectType.Block:
				boundary_x1 = x1;
				boundary_x2 = x1;
				boundary_y1 = y1;
				boundary_y2 = y1;
				break;
			case KCS_DrawingObjectType.Text:
			{
				decimal num = text_height;
				decimal num2 = decimal.Multiply(clsFunc.Get_TextAspectRatio(label), num);
				boundary_x1 = x1;
				boundary_x2 = decimal.Add(x1, num2);
				boundary_y1 = y1;
				boundary_y2 = decimal.Add(y1, num);
				switch (text_alignment)
				{
				case KCS_TextAlignment.BottomRight:
				case KCS_TextAlignment.MiddleRight:
				case KCS_TextAlignment.TopRight:
					boundary_x1 = decimal.Subtract(boundary_x1, num2);
					boundary_x2 = decimal.Subtract(boundary_x2, num2);
					break;
				case KCS_TextAlignment.BottomCenter:
				case KCS_TextAlignment.MiddleCenter:
				case KCS_TextAlignment.TopCenter:
					boundary_x1 = decimal.Subtract(boundary_x1, decimal.Divide(num2, 2m));
					boundary_x2 = decimal.Subtract(boundary_x2, decimal.Divide(num2, 2m));
					break;
				}
				switch (text_alignment)
				{
				case KCS_TextAlignment.TopLeft:
				case KCS_TextAlignment.TopCenter:
				case KCS_TextAlignment.TopRight:
					boundary_y1 = decimal.Subtract(boundary_y1, num);
					boundary_y2 = decimal.Subtract(boundary_y2, num);
					break;
				case KCS_TextAlignment.MiddleLeft:
				case KCS_TextAlignment.MiddleCenter:
				case KCS_TextAlignment.MiddleRight:
					boundary_y1 = decimal.Subtract(boundary_y1, decimal.Divide(num, 2m));
					boundary_y2 = decimal.Subtract(boundary_y2, decimal.Divide(num, 2m));
					break;
				}
				break;
			}
			case KCS_DrawingObjectType.ARC:
				break;
			}
		}

		public KCS_DrawingObjectData Explode_to_Lines()
		{
			KCS_DrawingObjectData kCS_DrawingObjectData = new KCS_DrawingObjectData();
			ArrayList arrayList = GeneratedType_0100.qFjYqF29pb(coors);
			if (arrayList.Count <= 1)
			{
				return kCS_DrawingObjectData;
			}
			if (is_closed)
			{
				arrayList.Add(RuntimeHelpers.GetObjectValue(arrayList[0]));
			}
			checked
			{
				int num = arrayList.Count - 1;
				for (int i = 1; i <= num; i++)
				{
					cSTR_Point cSTR_Point2 = (cSTR_Point)arrayList[i - 1];
					cSTR_Point cSTR_Point3 = (cSTR_Point)arrayList[i];
					cSTR_DrawingObject cSTR_DrawingObject2 = new cSTR_DrawingObject();
					cSTR_DrawingObject cSTR_DrawingObject3 = cSTR_DrawingObject2;
					cSTR_DrawingObject3.type_id = KCS_DrawingObjectType.Line;
					cSTR_DrawingObject3.layer = layer;
					cSTR_DrawingObject3.layer_cad = layer_cad;
					cSTR_DrawingObject3.line_type = line_type;
					cSTR_DrawingObject3.x1 = cSTR_Point2.X;
					cSTR_DrawingObject3.y1 = cSTR_Point2.Y;
					cSTR_DrawingObject3.x2 = cSTR_Point3.X;
					cSTR_DrawingObject3.y2 = cSTR_Point3.Y;
					cSTR_DrawingObject3.xdata = xdata;
					cSTR_DrawingObject3.is_ForSelectObject = is_ForSelectObject;
					cSTR_DrawingObject3.indentify_data = indentify_data;
					cSTR_DrawingObject3.order_id = order_id;
					cSTR_DrawingObject3 = null;
					kCS_DrawingObjectData.Add(cSTR_DrawingObject2);
				}
				return kCS_DrawingObjectData;
			}
		}

		public string Get_to_String()
		{
			return clsKCS_DATA_Tag_v2.DataTag_Class_to_String(this);
		}

		static cSTR_DrawingObject()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool uHXtVO6fRymTfgUB5hUJ()
		{
			return qEND2C6fGha4HG1SNvJ9 == null;
		}

		internal static cSTR_DrawingObject xfKoIZ6fLbfs3oTaopYk()
		{
			return qEND2C6fGha4HG1SNvJ9;
		}
	}

	public struct STR_DrawingObject_IndentifyData
	{
		public int object_id;

		public ENUM_ElementType object_type;

		public int object_part_id;

		public int order_id;

		private static object OEnaJy6fSiYDHBC9w7ji;

		public STR_DrawingObject_IndentifyData(string xText)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			this = default;
			Set_from_String(xText);
		}

		public string Get_to_String()
		{
			clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31764), Conversions.ToString(object_id));
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31786), Conversions.ToString((int)object_type));
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31812), Conversions.ToString(object_part_id));
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31844), Conversions.ToString(order_id));
			return kCS_DATA_Tag_Object.Get_to_String();
		}

		public void Set_from_String(string xText)
		{
			clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object(xText);
			object_id = Conversions.ToInteger(kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31764)));
			object_type = (ENUM_ElementType)Conversions.ToInteger(kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31786)));
			object_part_id = Conversions.ToInteger(kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31812)));
			order_id = Conversions.ToInteger(kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31844)));
		}

		static STR_DrawingObject_IndentifyData()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool FB2Tqc6fVEQbsfEjlaLF()
		{
			return OEnaJy6fSiYDHBC9w7ji == null;
		}

		internal static object ukToDw6fgAGwGXIkSnuk()
		{
			return OEnaJy6fSiYDHBC9w7ji;
		}
	}

	public class KCS_DrawingObjectData3D : KCS_Database<cSTR_DrawingObject3D>
	{
		private static KCS_DrawingObjectData3D MJyqmv6fjGO3lEWwLlY4;

		public KCS_DrawingObjectData3D()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		public void Add_Line(decimal X1, decimal Y1, decimal Z1, decimal X2, decimal Y2, decimal Z2, ENUM_Color xcolor, decimal _line_thickness = 1m)
		{
			cSTR_DrawingObject3D cSTR_DrawingObject3D2 = new cSTR_DrawingObject3D();
			cSTR_DrawingObject3D cSTR_DrawingObject3D3 = cSTR_DrawingObject3D2;
			cSTR_DrawingObject3D3.type_id = KCS_DrawingObjectType3D.Line;
			cSTR_DrawingObject3D3.x1 = X1;
			cSTR_DrawingObject3D3.y1 = Y1;
			cSTR_DrawingObject3D3.z1 = Z1;
			cSTR_DrawingObject3D3.x2 = X2;
			cSTR_DrawingObject3D3.y2 = Y2;
			cSTR_DrawingObject3D3.z2 = Z2;
			cSTR_DrawingObject3D3.color = xcolor;
			cSTR_DrawingObject3D3.line_thickness = _line_thickness;
			cSTR_DrawingObject3D3 = null;
			Add(cSTR_DrawingObject3D2);
		}

		public void Add_Line(cSTR_Point P1, cSTR_Point P2, ENUM_Color xcolor, decimal _line_thickness = 1m)
		{
			Add_Line(P1.X, P1.Y, P1.Z, P2.X, P2.Y, P2.Z, xcolor, _line_thickness);
		}

		public void Add_Sphere(decimal X, decimal Y, decimal Z, decimal diameter, ENUM_Color xcolor)
		{
			cSTR_DrawingObject3D cSTR_DrawingObject3D2 = new cSTR_DrawingObject3D();
			cSTR_DrawingObject3D cSTR_DrawingObject3D3 = cSTR_DrawingObject3D2;
			cSTR_DrawingObject3D3.type_id = KCS_DrawingObjectType3D.Sphere;
			cSTR_DrawingObject3D3.x1 = X;
			cSTR_DrawingObject3D3.y1 = Y;
			cSTR_DrawingObject3D3.z1 = Z;
			cSTR_DrawingObject3D3.diameter = diameter;
			cSTR_DrawingObject3D3.color = xcolor;
			cSTR_DrawingObject3D3 = null;
			Add(cSTR_DrawingObject3D2);
		}

		public void Add_Polygon(List<cSTR_Point> coors, ENUM_Color xcolor, decimal opacity)
		{
			cSTR_DrawingObject3D cSTR_DrawingObject3D2 = new cSTR_DrawingObject3D();
			cSTR_DrawingObject3D cSTR_DrawingObject3D3 = cSTR_DrawingObject3D2;
			cSTR_DrawingObject3D3.type_id = KCS_DrawingObjectType3D.Polygon;
			cSTR_DrawingObject3D3.coors.AddRange(coors);
			cSTR_DrawingObject3D3.color = xcolor;
			cSTR_DrawingObject3D3.opacity = opacity;
			cSTR_DrawingObject3D3 = null;
			Add(cSTR_DrawingObject3D2);
		}

		static KCS_DrawingObjectData3D()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool HQEHZU6ftaGyNBRguD15()
		{
			return MJyqmv6fjGO3lEWwLlY4 == null;
		}

		internal static KCS_DrawingObjectData3D plvR7E6fh5v1YGVOmedk()
		{
			return MJyqmv6fjGO3lEWwLlY4;
		}
	}

	public class cSTR_DrawingObject3D
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int int32Field_0653;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private KCS_DrawingObjectType3D kCS_DrawingObjectType3DField_0654;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int int32Field_0655;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal XKYIpLlHDQ;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0656;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0657;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0658;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0659;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0660;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<cSTR_Point> listField_0661;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0662;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ENUM_Color OJLIa6feYC;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal oyMICttjkk;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal upvIGRZq1k;

		private static cSTR_DrawingObject3D YS7see6fXg4JQaSUEBd5;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0653;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0653 = value;
			}
		}

		public KCS_DrawingObjectType3D type_id
		{
			[CompilerGenerated]
			get
			{
				return kCS_DrawingObjectType3DField_0654;
			}
			[CompilerGenerated]
			set
			{
				kCS_DrawingObjectType3DField_0654 = value;
			}
		}

		public int order_id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0655;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0655 = value;
			}
		}

		public decimal x1
		{
			[CompilerGenerated]
			get
			{
				return XKYIpLlHDQ;
			}
			[CompilerGenerated]
			set
			{
				XKYIpLlHDQ = value;
			}
		}

		public decimal y1
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0656;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0656 = value;
			}
		}

		public decimal z1
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0657;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0657 = value;
			}
		}

		public decimal x2
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0658;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0658 = value;
			}
		}

		public decimal y2
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0659;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0659 = value;
			}
		}

		public decimal z2
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0660;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0660 = value;
			}
		}

		public List<cSTR_Point> coors
		{
			[CompilerGenerated]
			get
			{
				return listField_0661;
			}
			[CompilerGenerated]
			set
			{
				listField_0661 = value;
			}
		}

		public decimal diameter
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0662;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0662 = value;
			}
		}

		public ENUM_Color color
		{
			[CompilerGenerated]
			get
			{
				return OJLIa6feYC;
			}
			[CompilerGenerated]
			set
			{
				OJLIa6feYC = value;
			}
		}

		public decimal opacity
		{
			[CompilerGenerated]
			get
			{
				return oyMICttjkk;
			}
			[CompilerGenerated]
			set
			{
				oyMICttjkk = value;
			}
		}

		public decimal line_thickness
		{
			[CompilerGenerated]
			get
			{
				return upvIGRZq1k;
			}
			[CompilerGenerated]
			set
			{
				upvIGRZq1k = value;
			}
		}

		public cSTR_DrawingObject3D()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			coors = new List<cSTR_Point>();
			opacity = 1m;
		}

		static cSTR_DrawingObject3D()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool Oe9f3F6fEjhZXbMZjm0a()
		{
			return YS7see6fXg4JQaSUEBd5 == null;
		}

		internal static cSTR_DrawingObject3D qf8wDn6fi2RIeLBRw1W3()
		{
			return YS7see6fXg4JQaSUEBd5;
		}
	}

	public enum KCS_DrawingObjectType
	{
		Line,
		Polyline,
		Polygon,
		Circle,
		ARC,
		Rectangule,
		BlockATT,
		Block,
		Text,
		Hatch,
		Dimension,
		Stick,
		Leader,
		BreakLine,
		Stirrup_Round,
		Bolt,
		Rebar_Group,
		Rebar_Node,
		Rebar_Type1,
		RebarNotes_Type1,
		RegionForSelect,
		Section_Symbol,
		Steel_HSection,
		Level_Symbol,
		Layer,
		Font,
		CTK_Table,
		Snap_Point,
		StructureModelSymbol_Support,
		StructureModelSymbol_Point,
		StructureModelSymbol_Joint
	}

	public enum KCS_DrawingObjectType3D
	{
		Line,
		Sphere,
		Polygon
	}

	public enum KCS_TextAlignment
	{
		BottomLeft = 11,
		BottomCenter = 12,
		BottomRight = 13,
		MiddleLeft = 21,
		MiddleCenter = 22,
		MiddleRight = 23,
		TopLeft = 31,
		TopCenter = 32,
		TopRight = 33
	}

	public enum KCS_DrawingObjectLayer
	{
		AXIS,
		AXIS_CIRCLE,
		AXIS_LABEL,
		AXIS_SUB,
		BEAM,
		BORDER,
		CHI,
		COLUMN,
		COLUMN_FINISH,
		Concrete_Region,
		Hollow_Region,
		DIM,
		DIM_STICK,
		HATCH,
		HATCH_COLUMN,
		HATCH_PILE,
		HATCH_Selected,
		HIDDEN,
		KHONG_IN,
		LANH_TO,
		Mute,
		PILE,
		SOTHEP_CIRCLE,
		SOTHEP_TEXT,
		SSD,
		SSD_HIDDEN,
		STEEL,
		STEEL_BOTTOM,
		STEEL_HIDDEN,
		STEEL_SNODE,
		STEEL_TOP,
		STIRRUP,
		TEXT,
		TEXT_SLCK,
		TEXT_TCK,
		TEXT_THCT,
		TEXT_TMC,
		TEXT_TMCS,
		THONGKE,
		THONGKE_THIN,
		WALL,
		TEXT_BANVE_SO,
		TEXT_BANVE_TEN,
		XREF,
		XREF_LOCK,
		Plotter_Block,
		Plotter,
		Color_Red,
		Color_Green,
		Color_Blue,
		Color_Gray,
		Color_DimGray,
		Color_Black
	}

	public enum KCS_LeaderHeadType
	{
		None,
		Stick,
		Arrow,
		Dot,
		DotBlank
	}

	public enum ENUM_Color
	{
		None,
		Black,
		White,
		Green,
		Blue,
		Red,
		Yelow,
		LightYelow,
		Gray,
		DimGray
	}

	public enum ENUM_FontStyle
	{
		Regular,
		Bold,
		Italic,
		BoldItalic,
		StrikeOut,
		Underline
	}

	public class cSTR_Point
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int int32Field_0663;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_0664;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0665;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal pACIVfLARx;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0666;

		private static cSTR_Point cZeZUv6ul9P4YXvvufXW;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0663;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0663 = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0664;
			}
			[CompilerGenerated]
			set
			{
				stringField_0664 = value;
			}
		}

		public decimal X
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0665;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0665 = value;
			}
		}

		public decimal Y
		{
			[CompilerGenerated]
			get
			{
				return pACIVfLARx;
			}
			[CompilerGenerated]
			set
			{
				pACIVfLARx = value;
			}
		}

		public decimal Z
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0666;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0666 = value;
			}
		}

		public cSTR_Point()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		public cSTR_Point(decimal _x1, decimal _y1)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			X = _x1;
			Y = _y1;
		}

		public cSTR_Point(decimal _x1, decimal _y1, decimal _z1)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			X = _x1;
			Y = _y1;
			Z = _z1;
		}

		public cSTR_Point(string xText)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			Set_from_String(xText);
		}

		public bool Check_Equals(cSTR_Point P2, decimal Tolerance = 0m)
		{
			if (decimal.Compare(Tolerance, 0m) == 0)
			{
				Tolerance = new decimal(1.0 / Math.Pow(10.0, Helper_Math.SYS_MATH_LAM_TRON_SO));
			}
			if (!(GeneratedType_0102.hjQBThVfiq(X, P2.X, Tolerance) & GeneratedType_0102.hjQBThVfiq(Y, P2.Y, Tolerance)))
			{
				return false;
			}
			return true;
		}

		public cSTR_Point Copy(decimal DX, decimal DY)
		{
			return new cSTR_Point(decimal.Add(X, DX), decimal.Add(Y, DY));
		}

		public void Move(decimal DX, decimal DY)
		{
			X = decimal.Add(X, DX);
			Y = decimal.Add(Y, DY);
		}

		public void Move(cSTR_Point Po)
		{
			X = decimal.Add(X, Po.X);
			Y = decimal.Add(Y, Po.Y);
		}

		public void Rotate(cSTR_Point Po, decimal anfa_radian)
		{
			cSTR_Point cSTR_Point2 = Helper_Math.Return_Xoay_Diem(new cSTR_Point(X, Y), Po, anfa_radian);
			X = cSTR_Point2.X;
			Y = cSTR_Point2.Y;
		}

		public decimal Get_KhoangCach_to_Point(cSTR_Point P1)
		{
			return Helper_Math.Return_Khoang_Cach(X, Y, P1.X, P1.Y);
		}

		public decimal Get_KhoangCach_to_Line(cSTR_Line xline, bool isABS = true)
		{
			decimal num = Helper_Math.Return_Khoang_Cach_Point_To_Line(this, xline, isABS);
			if (!isABS)
			{
				num = decimal.Multiply(-1m, num);
			}
			return num;
		}

		public string Get_to_String()
		{
			clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310), Conversions.ToString(id));
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416), label);
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31864), Conversions.ToString(X));
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31870), Conversions.ToString(Y));
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31876), Conversions.ToString(Z));
			return kCS_DATA_Tag_Object.Get_to_String();
		}

		public void Set_from_String(string xText)
		{
			try
			{
				clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object(xText);
				id = Conversions.ToInteger(kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)));
				label = kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416));
				X = Conversions.ToDecimal(kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31864)));
				Y = Conversions.ToDecimal(kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31870)));
				try
				{
					Z = Conversions.ToDecimal(kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31876)));
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					Z = 0m;
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception projectError2)
			{
				ProjectData.SetProjectError(projectError2);
				ProjectData.ClearProjectError();
			}
		}

		static cSTR_Point()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool GVmLal6uylfhbFNseE14()
		{
			return cZeZUv6ul9P4YXvvufXW == null;
		}

		internal static cSTR_Point tnErsl6uFZTKCOaCXnR5()
		{
			return cZeZUv6ul9P4YXvvufXW;
		}
	}

	public class cSTR_Line
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int int32Field_0667;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0668;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0669;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal L2IIXaaDYT;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal QavIEhMJVU;

		internal static cSTR_Line ey4iXO6uvmlxZ9QKyRDI;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0667;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0667 = value;
			}
		}

		public decimal X1
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0668;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0668 = value;
			}
		}

		public decimal Y1
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0669;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0669 = value;
			}
		}

		public decimal X2
		{
			[CompilerGenerated]
			get
			{
				return L2IIXaaDYT;
			}
			[CompilerGenerated]
			set
			{
				L2IIXaaDYT = value;
			}
		}

		public decimal Y2
		{
			[CompilerGenerated]
			get
			{
				return QavIEhMJVU;
			}
			[CompilerGenerated]
			set
			{
				QavIEhMJVU = value;
			}
		}

		public cSTR_Line()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		public cSTR_Line(decimal _x1, decimal _y1, decimal _x2, decimal _y2)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			X1 = _x1;
			Y1 = _y1;
			X2 = _x2;
			Y2 = _y2;
		}

		public cSTR_Line(decimal Xo, decimal Yo, decimal Anfa)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			X1 = Xo;
			Y1 = Yo;
			if (Helper_Math.Check_Equal(Anfa, 1.5707963267949m))
			{
				X2 = X1;
				Y2 = decimal.Add(Y1, 100m);
			}
			else if (Helper_Math.Check_Equal(Anfa, -1.5707963267949m))
			{
				X2 = X1;
				Y2 = decimal.Subtract(Y1, 100m);
			}
			else
			{
				X2 = new decimal(Convert.ToDouble(X1) + 100.0 * Math.Cos(Convert.ToDouble(Anfa)));
				Y2 = new decimal(Convert.ToDouble(Y1) + 100.0 * Math.Sin(Convert.ToDouble(Anfa)));
			}
		}

		public cSTR_Line(string xText)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			Set_from_String(xText);
		}

		public cSTR_Line(cSTR_Point P1, cSTR_Point P2)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			Set_P1(P1);
			Set_P2(P2);
		}

		public string Get_to_String()
		{
			clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31882), Conversions.ToString(X1));
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31890), Conversions.ToString(Y1));
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(13364), Conversions.ToString(X2));
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31898), Conversions.ToString(Y2));
			return kCS_DATA_Tag_Object.Get_to_String();
		}

		public void Set_from_String(string xText)
		{
			clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object(xText);
			X1 = Conversions.ToDecimal(kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31882)));
			Y1 = Conversions.ToDecimal(kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31890)));
			X2 = Conversions.ToDecimal(kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(13364)));
			Y2 = Conversions.ToDecimal(kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31898)));
		}

		public decimal Get_Y_by_X(decimal X)
		{
			if (decimal.Compare(X1, X2) != 0)
			{
				return decimal.Add(decimal.Multiply(decimal.Divide(decimal.Subtract(X, X1), decimal.Subtract(X2, X1)), decimal.Subtract(Y2, Y1)), Y1);
			}
			return Y1;
		}

		public void Set_P1(cSTR_Point P1)
		{
			X1 = P1.X;
			Y1 = P1.Y;
		}

		public cSTR_Point Get_P1()
		{
			return new cSTR_Point(X1, Y1);
		}

		public void Set_P2(cSTR_Point P2)
		{
			X2 = P2.X;
			Y2 = P2.Y;
		}

		public cSTR_Point Get_P2()
		{
			return new cSTR_Point(X2, Y2);
		}

		public cSTR_Point Get_MinPoint()
		{
			if (Math.Pow(Convert.ToDouble(X1), 2.0) + Math.Pow(Convert.ToDouble(Y1), 2.0) <= Math.Pow(Convert.ToDouble(X2), 2.0) + Math.Pow(Convert.ToDouble(Y2), 2.0))
			{
				return Get_P1();
			}
			return Get_P2();
		}

		public cSTR_Point Get_MaxPoint()
		{
			if (!(Math.Pow(Convert.ToDouble(X1), 2.0) + Math.Pow(Convert.ToDouble(Y1), 2.0) <= Math.Pow(Convert.ToDouble(X2), 2.0) + Math.Pow(Convert.ToDouble(Y2), 2.0)))
			{
				return Get_P1();
			}
			return Get_P2();
		}

		public cSTR_Point Get_MidPoint()
		{
			return new cSTR_Point(decimal.Add(decimal.Divide(X1, 2m), decimal.Divide(X2, 2m)), decimal.Add(decimal.Divide(Y1, 2m), decimal.Divide(Y2, 2m)));
		}

		public decimal Get_L()
		{
			return Helper_Math.Return_Khoang_Cach(X1, Y1, X2, Y2);
		}

		public decimal Get_Anfa()
		{
			return Helper_Math.Get_Atan(decimal.Subtract(Y2, Y1), decimal.Subtract(X2, X1));
		}

		public bool Check_SongSong(cSTR_Line Line2)
		{
			decimal anfa = Get_Anfa();
			decimal anfa2 = Line2.Get_Anfa();
			if (!(GeneratedType_0102.hjQBThVfiq(anfa, anfa2) | GeneratedType_0102.hjQBThVfiq(Math.Abs(decimal.Subtract(anfa, anfa2)), 3.14159265358979m)))
			{
				return false;
			}
			return true;
		}

		public bool Check_SongSong_Trung(cSTR_Line Line2)
		{
			if (Check_SongSong(Line2))
			{
				cSTR_Point cSTR_Point2 = Helper_Math.Return_Doi_He_Toa_Do(Get_P1(), Get_P1(), Get_Anfa());
				cSTR_Point cSTR_Point3 = Helper_Math.Return_Doi_He_Toa_Do(Line2.Get_P1(), Get_P1(), Get_Anfa());
				return GeneratedType_0102.hjQBThVfiq(cSTR_Point2.Y, cSTR_Point3.Y);
			}
			return false;
		}

		public bool Check_GiaoNhau(cSTR_Line Line2, bool isWithEnd = true)
		{
			if (!Check_SongSong(Line2))
			{
				cSTR_Point po = Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(new cSTR_Line(Get_P1(), Get_P2()), Line2);
				if (Helper_Math.Check_Point_In_Line(po, new cSTR_Line(Get_P1(), Get_P2()), isWithEnd) & Helper_Math.Check_Point_In_Line(po, Line2, isWithEnd))
				{
					return true;
				}
				return false;
			}
			return false;
		}

		public cSTR_Line Doi_Chieu()
		{
			return new cSTR_Line(X1, Y1, X2, Y2);
		}

		public void Chuan_Hoa_Phuong_Chieu()
		{
			decimal anfa = Get_Anfa();
			if ((Convert.ToDouble(Math.Round(anfa, 4)) > Math.Round(Math.PI / 2.0, 4)) | (Convert.ToDouble(Math.Round(anfa, 4)) <= Math.Round(-Math.PI / 2.0, 4)))
			{
				object Value_ = X1;
				object Value_2 = X2;
				Helper_Func.Trao_Doi_Gia_Tri(ref Value_, ref Value_2);
				X2 = Conversions.ToDecimal(Value_2);
				X1 = Conversions.ToDecimal(Value_);
				Value_2 = Y1;
				Value_ = Y2;
				Helper_Func.Trao_Doi_Gia_Tri(ref Value_2, ref Value_);
				Y2 = Conversions.ToDecimal(Value_);
				Y1 = Conversions.ToDecimal(Value_2);
			}
		}

		static cSTR_Line()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool zYKLfw6uDS41djM1asAe()
		{
			return ey4iXO6uvmlxZ9QKyRDI == null;
		}

		internal static cSTR_Line Q71kUQ6uZjQEc3u3olZN()
		{
			return ey4iXO6uvmlxZ9QKyRDI;
		}
	}

	public class cSTR_Layer
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int int32Field_0670;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0671;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_0672;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_0673;

		internal static cSTR_Layer tT0Kyl6uNW9doeTFTtyU;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0670;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0670 = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0671;
			}
			[CompilerGenerated]
			set
			{
				stringField_0671 = value;
			}
		}

		public string color
		{
			[CompilerGenerated]
			get
			{
				return stringField_0672;
			}
			[CompilerGenerated]
			set
			{
				stringField_0672 = value;
			}
		}

		public string linetype
		{
			[CompilerGenerated]
			get
			{
				return stringField_0673;
			}
			[CompilerGenerated]
			set
			{
				stringField_0673 = value;
			}
		}

		public cSTR_Layer()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		static cSTR_Layer()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool hW1Kiw6u0OREvjdIDaqH()
		{
			return tT0Kyl6uNW9doeTFTtyU == null;
		}

		internal static cSTR_Layer cue0vH6uP6i3pEdmkcAQ()
		{
			return tT0Kyl6uNW9doeTFTtyU;
		}
	}

	public struct STR_BAR_INFO
	{
		public int N;

		public int Fi;

		public int A;

		public string SH;

		private static object J3XCpb6uKmkKqWYmtjsy;

		public STR_BAR_INFO(string xText)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			this = default;
			Set_from_String(xText);
		}

		public STR_BAR_INFO(int new_n, int new_fi, int new_a)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			this = default;
			N = new_n;
			Fi = new_fi;
			A = new_a;
		}

		public string Get_to_String()
		{
			clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4190), Conversions.ToString(N));
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11920), Conversions.ToString(Fi));
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4112), Conversions.ToString(A));
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11904), SH);
			return kCS_DATA_Tag_Object.Get_to_String();
		}

		public void Set_from_String(string xText)
		{
			try
			{
				clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object(xText);
				N = Conversions.ToInteger(kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4190)));
				Fi = Conversions.ToInteger(kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11920)));
				A = Conversions.ToInteger(kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4112)));
				SH = kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11904));
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
		}

		public decimal Get_As()
		{
			decimal num = Helper_Math.Return_As_by_Fi(new decimal(Fi));
			if (N > 0)
			{
				num = decimal.Multiply(new decimal(N), num);
			}
			return num;
		}

		public int Get_Quantity(int L, bool isWithEnd = true)
		{
			checked
			{
				int num = (int)Math.Round((double)L / (double)A);
				if (isWithEnd)
				{
					num++;
				}
				return num;
			}
		}

		public bool isNull()
		{
			if ((N == 0) & (A == 0))
			{
				return true;
			}
			return false;
		}

		public STR_BAR_INFO Get_Null()
		{
			return new STR_BAR_INFO(0, 0, 0);
		}

		public string Get_TextNotes()
		{
			if (N > 0)
			{
				return clsFunc.Return_Bar_Notes_N_Fi(N, Fi);
			}
			if (A <= 0)
			{
				return clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh + Conversions.ToString(Fi);
			}
			return clsFunc.Return_Bar_Notes_Fi_A(Fi, A);
		}

		public string Get_to_ShowText()
		{
			if (N > 0)
			{
				return Conversions.ToString(N) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4130) + Conversions.ToString(Fi);
			}
			return LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4130) + Conversions.ToString(Fi) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31906) + Conversions.ToString(A);
		}

		public void Set_from_ShowText(string xText)
		{
			try
			{
				if (Operators.CompareString(Strings.Left(xText, 1).ToUpper(), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4130), TextCompare: false) == 0)
				{
					string text = Strings.Mid(xText, 2);
					string[] array = text.ToLower().Split('a');
					Fi = Conversions.ToInteger(array[0]);
					A = Conversions.ToInteger(array[1]);
				}
				else
				{
					string[] array2 = xText.ToUpper().Split('D');
					N = Conversions.ToInteger(array2[0]);
					Fi = Conversions.ToInteger(array2[1]);
				}
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				Fi = 0;
				ProjectData.ClearProjectError();
			}
		}

		static STR_BAR_INFO()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool m90V766u59Rf5CiK1Th6()
		{
			return J3XCpb6uKmkKqWYmtjsy == null;
		}

		internal static object JUAR5u6umwK0hBQAUphV()
		{
			return J3XCpb6uKmkKqWYmtjsy;
		}
	}

	public struct STR_TIME_Info
	{
		public string time;

		public string passcode;

		internal static object LlRD5w6ucI1BYqKLEUiw;

		public STR_TIME_Info(string New_Time, string New_Passcode)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			this = default;
			time = New_Time;
			passcode = New_Passcode;
		}

		public bool Check_PassCode()
		{
			string data = time + clsSYS_VAR.SYS_Protect_Key_v3;
			if (Operators.CompareString(Helper_Func.md5(data), passcode, TextCompare: false) == 0)
			{
				return true;
			}
			return false;
		}

		public void Set_from_string(string xText)
		{
			time = "";
			passcode = "";
			if (Operators.CompareString(xText, "", TextCompare: false) == 0)
			{
				return;
			}
			string[] array = xText.Split('^');
			try
			{
				string[] array2 = array;
				foreach (string text in array2)
				{
					string[] array3 = text.Split(':');
					string text2 = GeneratedType_0103.jXBBG88abw(array3, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10062));
					string left = array3[0];
					if (Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(16202), TextCompare: false) != 0)
					{
						if (Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(16210), TextCompare: false) == 0)
						{
							passcode = text2;
						}
					}
					else
					{
						time = text2;
					}
				}
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
		}

		static STR_TIME_Info()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool pujuP16uWejo115Jgyhn()
		{
			return LlRD5w6ucI1BYqKLEUiw == null;
		}

		internal static object znDFe06uYimT3WGtxThD()
		{
			return LlRD5w6ucI1BYqKLEUiw;
		}
	}

	public struct STR_ViewConfig
	{
		public ENUM_ViewObject ViewObject;

		public ENUM_ViewMode ViewMode;
	}

	public struct STR_XDATA_Object
	{
		public ENUM_ElementType object_type;

		public string object_data;

		private static object vwF0Kk6uQ8uDPtPGqWWC;

		public STR_XDATA_Object(string xText)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			this = default;
			Set_from_String(xText);
		}

		public STR_XDATA_Object(ENUM_ElementType _object_type, string _object_data)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			this = default;
			object_type = _object_type;
			object_data = _object_data;
		}

		public string Get_to_String()
		{
			return clsFunc_JSON.JSON_Convert_Class_to_JSON(this);
		}

		public void Set_from_String(string xText)
		{
			STR_XDATA_Object sTR_XDATA_Object = clsFunc_JSON.JSON_Convert_StringToClass<STR_XDATA_Object>(xText);
			object_type = sTR_XDATA_Object.object_type;
			object_data = sTR_XDATA_Object.object_data;
		}

		static STR_XDATA_Object()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool bMUa1H6upyR6wdGRJi8K()
		{
			return vwF0Kk6uQ8uDPtPGqWWC == null;
		}

		internal static object Sc4Icj6uIkduhUScRlFS()
		{
			return vwF0Kk6uQ8uDPtPGqWWC;
		}
	}

	public struct STR_XDATA_Univesal
	{
		public ENUM_ElementType object_type;

		public string object_data;

		internal static object NNlraH6usR5YC4AOpB56;

		public STR_XDATA_Univesal(string xText)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			this = default;
			Set_from_String(xText);
		}

		public STR_XDATA_Univesal(ENUM_ElementType _object_type, string _object_data)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			this = default;
			object_type = _object_type;
			object_data = _object_data;
		}

		public string Get_to_String()
		{
			clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31786), Conversions.ToString((int)object_type));
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31912), object_data);
			return kCS_DATA_Tag_Object.Get_to_String();
		}

		public void Set_from_String(string xText)
		{
			try
			{
				clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object(xText);
				object_type = (ENUM_ElementType)Conversions.ToInteger(kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31786)));
				object_data = kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31912));
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
		}

		static STR_XDATA_Univesal()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool lB8aab6udch75Ej5GhEi()
		{
			return NNlraH6usR5YC4AOpB56 == null;
		}

		internal static object jVtoAi6ux2ouT5BNdH4E()
		{
			return NNlraH6usR5YC4AOpB56;
		}
	}

	public struct STR_XDATA_AXIS
	{
		public int id;

		public string label;

		public int dir;

		public int ordinate;

		private static object PyuYxo6ubUvZBy7TOBaj;

		public STR_XDATA_AXIS(string xText)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			this = default;
			Set_from_String(xText);
		}

		public string Get_to_String()
		{
			clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310), Conversions.ToString(id));
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416), label);
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31938), Conversions.ToString(dir));
			kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31948), Conversions.ToString(ordinate));
			return kCS_DATA_Tag_Object.Get_to_String();
		}

		public void Set_from_String(string xText)
		{
			try
			{
				clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object(xText);
				id = Conversions.ToInteger(kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)));
				label = kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416));
				dir = Conversions.ToInteger(kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31938)));
				ordinate = Conversions.ToInteger(kCS_DATA_Tag_Object.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31948)));
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
		}

		static STR_XDATA_AXIS()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool jJjpna6u2ZmMsfH41YLe()
		{
			return PyuYxo6ubUvZBy7TOBaj == null;
		}

		internal static object zKJSoZ6u3Ermapo695oc()
		{
			return PyuYxo6ubUvZBy7TOBaj;
		}
	}

	public struct STR_OpenAI_Result
	{
		public bool status;

		public bool connection_status;

		public string msg;

		public int input_tokens;

		public int output_tokens;
	}

	public struct STR_OpenAI_ChatRequest
	{
		public string system_rule;

		public string user_request;
	}

	public enum ENUM_SideValue
	{
		TopLeft = 1,
		BottomRight = -1
	}

	public enum ENUM_SelectMode
	{
		None,
		byWindow,
		byPick
	}

	public enum ENUM_ViewObject
	{
		COC = 11,
		MB_MONG = 12,
		MB_COT = 21,
		MBKC = 31,
		MB_GiangMai = 32,
		MB_XaGo = 33,
		MB_XaGo_SkyDoor = 34,
		MB_GiangXaGo = 35,
		FRAME = 41,
		FRAME_JOINT = 42,
		MB_ThepSan = 51,
		Model3D = 81,
		Form_Editor = 91
	}

	public enum ENUM_ViewMode
	{
		None = 1,
		Analysis = 11,
		Check_Result = 21
	}

	public enum ENUM_MouseEvent
	{
		None,
		Select,
		Pick,
		Drag,
		Draw_Point,
		Draw_Line,
		Draw_Rec
	}

	public enum ENUM_Selection_Status
	{
		None = 1,
		Preview,
		Selected
	}

	public enum ENUM_Direction
	{
		X = 1,
		Y,
		General
	}

	public enum ENUM_DownloadFile_Status
	{
		Done = 1,
		False,
		FileNotExits
	}

	public enum Enum_LineType
	{
		Continuous,
		Dash,
		DashDot,
		Dot
	}

	public enum ENUM_Language
	{
		Vietnamese = 1,
		English
	}

	public enum ENUM_Program_KCS
	{
		Foundation = 1,
		Column = 2,
		Wall = 3,
		Beam = 4,
		Slab = 5,
		KSP_Building_Design = 11
	}

	public enum ENUM_StartMode
	{
		None = 0,
		NEW = 1,
		OPEN_PROJECT = 11,
		OPEN_MDB = 12,
		API_Etabs = 21,
		OPEN_FILE_LAST = 31,
		OPTION_1 = 91
	}

	public enum ENUM_Shape
	{
		RECT = 1,
		CIRCLE = 2,
		I = 3,
		C = 4,
		Pile = 5,
		Polygon = 11
	}

	public enum ENUM_Design_CODE
	{
		TCVN = 11,
		EC = 21,
		USA = 31
	}

	public enum ENUM_MAT_Type
	{
		Concrete = 11,
		Rebar = 21,
		Steel = 31,
		Bolt = 41
	}

	public class clsKCS_MAT
	{
		[CompilerGenerated]
		internal sealed class _Closure_0024__2_002D0
		{
			public int _0024VB_0024Local_code_id;

			public string _0024VB_0024Local_mat_label;

			private static _Closure_0024__2_002D0 NsQpwe6rWMuIGxdLBufh;

			public _Closure_0024__2_002D0()
			{
				LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
				v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
				// Constructor call supplied by C#.

			}

			[SpecialName]
			internal bool _Lambda_0024__0(cSTR_MAT_Unit x)
			{
				return (x.code_id == (ENUM_Design_CODE)_0024VB_0024Local_code_id) & (Operators.CompareString(x.label, _0024VB_0024Local_mat_label, TextCompare: false) == 0);
			}

			static _Closure_0024__2_002D0()
			{
				LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
			}

			internal static bool UAsnYF6rY4bYdVAl3ZDg()
			{
				return NsQpwe6rWMuIGxdLBufh == null;
			}

			internal static _Closure_0024__2_002D0 yarUCb6rn14GbPGYtCPZ()
			{
				return NsQpwe6rWMuIGxdLBufh;
			}
		}

		[CompilerGenerated]
		internal sealed class _Closure_0024__3_002D0
		{
			public ENUM_Design_CODE _0024VB_0024Local_design_code;

			public ENUM_MAT_Type _0024VB_0024Local_mat_type;

			internal static _Closure_0024__3_002D0 osQhiP6rBmaWVw8D4kuD;

			public _Closure_0024__3_002D0()
			{
				LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
				v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
				// Constructor call supplied by C#.

			}

			[SpecialName]
			internal bool _Lambda_0024__0(cSTR_MAT_Unit x)
			{
				return (x.code_id == _0024VB_0024Local_design_code) & (x.type_id == _0024VB_0024Local_mat_type);
			}

			static _Closure_0024__3_002D0()
			{
				LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
			}

			internal static bool GTViey6rkuJGmKu9tCyc()
			{
				return osQhiP6rBmaWVw8D4kuD == null;
			}

			internal static _Closure_0024__3_002D0 CTpDXE6rQraVfGqN800d()
			{
				return osQhiP6rBmaWVw8D4kuD;
			}
		}

		[CompilerGenerated]
		internal sealed class _Closure_0024__4_002D0
		{
			public ENUM_Design_CODE _0024VB_0024Local_design_code;

			public ENUM_MAT_Type _0024VB_0024Local_mat_type;

			internal static _Closure_0024__4_002D0 VsshWK6rpGnJrGcLTWfS;

			public _Closure_0024__4_002D0()
			{
				LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
				v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
				// Constructor call supplied by C#.

			}

			[SpecialName]
			internal bool _Lambda_0024__0(cSTR_MAT_Unit x)
			{
				return (x.code_id == _0024VB_0024Local_design_code) & (x.type_id == _0024VB_0024Local_mat_type);
			}

			static _Closure_0024__4_002D0()
			{
				LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
			}

			internal static bool I2kPED6rIcXj0SwDLWmZ()
			{
				return VsshWK6rpGnJrGcLTWfS == null;
			}

			internal static _Closure_0024__4_002D0 qVpjXK6rsTDNahxxYDMi()
			{
				return VsshWK6rpGnJrGcLTWfS;
			}
		}

		private static clsKCS_MAT JFupHY6ABAYuTqC1ZlBl;

		public clsKCS_MAT()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			generatedMethod_0617();
		}

		public cSTR_MAT_Unit Get_Mat_Info(int mat_id)
		{
			return WvSWilmroO.Select_by_ID(mat_id);
		}

		public cSTR_MAT_Unit Get_Mat_Info(string mat_label, int code_id)
		{
			_Closure_0024__2_002D0 CS_0024_003C_003E8__locals4 = new _Closure_0024__2_002D0();
			CS_0024_003C_003E8__locals4._0024VB_0024Local_mat_label = mat_label;
			CS_0024_003C_003E8__locals4._0024VB_0024Local_code_id = code_id;
			return WvSWilmroO.Where([SpecialName] (cSTR_MAT_Unit x) => (x.code_id == (ENUM_Design_CODE)CS_0024_003C_003E8__locals4._0024VB_0024Local_code_id) & (Operators.CompareString(x.label, CS_0024_003C_003E8__locals4._0024VB_0024Local_mat_label, TextCompare: false) == 0)).FirstOrDefault();
		}

		public List<cSTR_MAT_Unit> Get_MAT_Array(ENUM_Design_CODE design_code, ENUM_MAT_Type mat_type)
		{
			_Closure_0024__3_002D0 CS_0024_003C_003E8__locals4 = new _Closure_0024__3_002D0();
			CS_0024_003C_003E8__locals4._0024VB_0024Local_design_code = design_code;
			CS_0024_003C_003E8__locals4._0024VB_0024Local_mat_type = mat_type;
			return WvSWilmroO.Where([SpecialName] (cSTR_MAT_Unit x) => (x.code_id == CS_0024_003C_003E8__locals4._0024VB_0024Local_design_code) & (x.type_id == CS_0024_003C_003E8__locals4._0024VB_0024Local_mat_type)).ToList();
		}

		public ArrayList Get_MAT_Label_Array(ENUM_Design_CODE design_code, ENUM_MAT_Type mat_type)
		{
			_Closure_0024__4_002D0 CS_0024_003C_003E8__locals4 = new _Closure_0024__4_002D0();
			CS_0024_003C_003E8__locals4._0024VB_0024Local_design_code = design_code;
			CS_0024_003C_003E8__locals4._0024VB_0024Local_mat_type = mat_type;
			return GeneratedType_0100.Mm5YekFs4P((from x in WvSWilmroO
				where (x.code_id == CS_0024_003C_003E8__locals4._0024VB_0024Local_design_code) & (x.type_id == CS_0024_003C_003E8__locals4._0024VB_0024Local_mat_type)
				select x.label).ToArray());
		}

		public void Add_New(cSTR_MAT_Unit xobject)
		{
			WvSWilmroO.AddCopy(xobject);
			h9ZWXLnelt();
		}

		static clsKCS_MAT()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool RRMuFi6AkNZEwKnLWiun()
		{
			return JFupHY6ABAYuTqC1ZlBl == null;
		}

		internal static clsKCS_MAT NN1TXv6AQvhiKIeuTE73()
		{
			return JFupHY6ABAYuTqC1ZlBl;
		}
	}

	public class cSTR_MAT_Unit
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int int32Field_0678;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private ENUM_Design_CODE eNUM_Design_CODEField_0679;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private ENUM_MAT_Type eNUM_MAT_TypeField_0680;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_0681;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0682;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal evQIAlWMZw;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal hvMIMUKkqv;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0683;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0684;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0685;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0686;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0687;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0688;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0689;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal OadsHH53WU;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0690;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal pxvsObmKMo;

		private static cSTR_MAT_Unit k4iLg66AppBQRy8jObj6;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0678;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0678 = value;
			}
		}

		public ENUM_Design_CODE code_id
		{
			[CompilerGenerated]
			get
			{
				return eNUM_Design_CODEField_0679;
			}
			[CompilerGenerated]
			set
			{
				eNUM_Design_CODEField_0679 = value;
			}
		}

		public ENUM_MAT_Type type_id
		{
			[CompilerGenerated]
			get
			{
				return eNUM_MAT_TypeField_0680;
			}
			[CompilerGenerated]
			set
			{
				eNUM_MAT_TypeField_0680 = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0681;
			}
			[CompilerGenerated]
			set
			{
				stringField_0681 = value;
			}
		}

		public decimal rb
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0682;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0682 = value;
			}
		}

		public decimal rbt
		{
			[CompilerGenerated]
			get
			{
				return evQIAlWMZw;
			}
			[CompilerGenerated]
			set
			{
				evQIAlWMZw = value;
			}
		}

		public decimal rbser
		{
			[CompilerGenerated]
			get
			{
				return hvMIMUKkqv;
			}
			[CompilerGenerated]
			set
			{
				hvMIMUKkqv = value;
			}
		}

		public decimal rbtser
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0683;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0683 = value;
			}
		}

		public decimal fcu
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0684;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0684 = value;
			}
		}

		public decimal fck
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0685;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0685 = value;
			}
		}

		public decimal e_cu
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0686;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0686 = value;
			}
		}

		public decimal rs
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0687;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0687 = value;
			}
		}

		public decimal rsc
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0688;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0688 = value;
			}
		}

		public decimal rsw
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0689;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0689 = value;
			}
		}

		public decimal fyk
		{
			[CompilerGenerated]
			get
			{
				return OadsHH53WU;
			}
			[CompilerGenerated]
			set
			{
				OadsHH53WU = value;
			}
		}

		public decimal f
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0690;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0690 = value;
			}
		}

		public decimal E
		{
			[CompilerGenerated]
			get
			{
				return pxvsObmKMo;
			}
			[CompilerGenerated]
			set
			{
				pxvsObmKMo = value;
			}
		}

		public cSTR_MAT_Unit()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		public cSTR_MAT_Unit(int mat_id)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			generatedMethod_0617();
			cSTR_MAT_Unit cSTR_MAT_Unit2 = WvSWilmroO.Select_by_ID(mat_id);
			cSTR_MAT_Unit cSTR_MAT_Unit3 = cSTR_MAT_Unit2;
			id = cSTR_MAT_Unit3.id;
			code_id = cSTR_MAT_Unit3.code_id;
			type_id = cSTR_MAT_Unit3.type_id;
			label = cSTR_MAT_Unit3.label;
			rb = cSTR_MAT_Unit3.rb;
			rbt = cSTR_MAT_Unit3.rbt;
			rbser = cSTR_MAT_Unit3.rbser;
			rbtser = cSTR_MAT_Unit3.rbtser;
			fcu = cSTR_MAT_Unit3.fcu;
			fck = cSTR_MAT_Unit3.fck;
			e_cu = cSTR_MAT_Unit3.e_cu;
			rs = cSTR_MAT_Unit3.rs;
			rsc = cSTR_MAT_Unit3.rsc;
			rsw = cSTR_MAT_Unit3.rsw;
			fyk = cSTR_MAT_Unit3.fyk;
			f = cSTR_MAT_Unit3.f;
			E = cSTR_MAT_Unit3.E;
			cSTR_MAT_Unit3 = null;
		}

		public decimal Get_fcd()
		{
			return new decimal(Convert.ToDouble(decimal.Multiply(fck, SYS_Design_Config.HesoTinhtoan_EC2_AnfaC)) / 1.5);
		}

		public decimal Get_fyd()
		{
			return decimal.Divide(fyk, SYS_Design_Config.HesoTinhtoan_EC2_GammaS);
		}

		static cSTR_MAT_Unit()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool Cl9kZV6AIK72LSGJPh8F()
		{
			return k4iLg66AppBQRy8jObj6 == null;
		}

		internal static cSTR_MAT_Unit eiuxbU6AshoAPsGN2k04()
		{
			return k4iLg66AppBQRy8jObj6;
		}
	}

	public struct STR_Construction_Info
	{
		public int Location_TinhThanh_ID;

		public int Location_QuanHuyen_ID;

		public string Location_TenPhanVung;

		public string Location_DangDiaHinh;

		public decimal Load_Roof_SDEAD;

		public decimal Load_Roof_LIVE;

		public decimal BuildingSize_Zo;

		public string BuildingMAT_Steel;

		public string BuildingMAT_Concrete;

		public string BuildingMAT_Bolt;

		public string BuildingMAT_BoltAnchor;

		public decimal Base_Level;

		internal static object JgN4cB6AdiNqQK9ZrPoO;

		public void Set_Default()
		{
			Location_TinhThanh_ID = 1;
			Location_QuanHuyen_ID = 1;
			Location_TenPhanVung = "";
			Location_DangDiaHinh = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4118);
			Load_Roof_SDEAD = MvwyNTYflgEGawpMKQg.i1qnZYgBOJ(0.5m);
			Load_Roof_LIVE = MvwyNTYflgEGawpMKQg.i1qnZYgBOJ(0.3m);
			BuildingSize_Zo = 12000m;
			BuildingMAT_Steel = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31968);
			BuildingMAT_Concrete = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31980);
			BuildingMAT_Bolt = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31990);
			BuildingMAT_BoltAnchor = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32000);
			Base_Level = 0m;
		}

		static STR_Construction_Info()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool YpPxlT6AxFrsjr2Nn8bc()
		{
			return JgN4cB6AdiNqQK9ZrPoO == null;
		}

		internal static object YgKsKe6Ab027LwcorLr4()
		{
			return JgN4cB6AdiNqQK9ZrPoO;
		}
	}

	public struct STR_Design_Config
	{
		public ENUM_Design_CODE Design_CODE;

		public int mat_concrete_id;

		public cSTR_MAT_Unit mat_concrete;

		public int mat_rebar_id;

		public cSTR_MAT_Unit mat_rebar;

		public decimal HesoTinhtoan_EC2_AnfaC;

		public decimal HesoTinhtoan_EC2_GammaS;

		public decimal HeSoTuBien;

		public bool UonDoc_isHave;

		public bool UonDoc_KL_isDefault;

		public decimal UonDoc_KL_Value;

		internal static object K6vBE86A2UWMVHKQ5Tkb;

		public void Set_Default()
		{
			Design_CODE = ENUM_Design_CODE.EC;
			mat_concrete_id = 8;
			mat_rebar_id = 4;
			HesoTinhtoan_EC2_AnfaC = 1m;
			HesoTinhtoan_EC2_GammaS = 1.15m;
			HeSoTuBien = 2m;
			UonDoc_isHave = false;
			UonDoc_KL_isDefault = true;
			UonDoc_KL_Value = 0.8m;
			Set_MAT();
		}

		public void Set_MAT()
		{
			clsKCS_MAT clsKCS_MAT2 = new clsKCS_MAT();
			mat_concrete = clsKCS_MAT2.Get_Mat_Info(mat_concrete_id);
			mat_rebar = clsKCS_MAT2.Get_Mat_Info(mat_rebar_id);
		}

		public decimal Get_He_So_Chieu_Dai_Lam_Viec()
		{
			if (UonDoc_KL_isDefault)
			{
				return 0.8m;
			}
			return UonDoc_KL_Value;
		}

		public void Load(string file_name)
		{
			Set_Default();
			string text = Helper_File.Load_File_Ex_to_String(file_name);
			if (Operators.CompareString(text, "", TextCompare: false) != 0)
			{
				try
				{
					STR_Design_Config sTR_Design_Config = clsFunc_JSON.JSON_Convert_StringToClass<STR_Design_Config>(text);
					Design_CODE = sTR_Design_Config.Design_CODE;
					mat_concrete_id = sTR_Design_Config.mat_concrete_id;
					mat_rebar_id = sTR_Design_Config.mat_rebar_id;
					HesoTinhtoan_EC2_AnfaC = sTR_Design_Config.HesoTinhtoan_EC2_AnfaC;
					HesoTinhtoan_EC2_GammaS = sTR_Design_Config.HesoTinhtoan_EC2_GammaS;
					HeSoTuBien = sTR_Design_Config.HeSoTuBien;
					UonDoc_isHave = sTR_Design_Config.UonDoc_isHave;
					UonDoc_KL_isDefault = sTR_Design_Config.UonDoc_KL_isDefault;
					UonDoc_KL_Value = sTR_Design_Config.UonDoc_KL_Value;
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					ProjectData.ClearProjectError();
				}
			}
		}

		public void Save(string file_name)
		{
			string xText = clsFunc_JSON.JSON_Convert_Class_to_JSON(this);
			Helper_File.Save_File_Ex(file_name, xText);
		}

		static STR_Design_Config()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool r3TgaS6A3pIQ6Z5mKt2j()
		{
			return K6vBE86A2UWMVHKQ5Tkb == null;
		}

		internal static object yTq0AR6AaQfZF7ZyI8pP()
		{
			return K6vBE86A2UWMVHKQ5Tkb;
		}
	}

	public class cSTR_LoadCase
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int int32Field_0691;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0692;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private ENUM_LoadType eNUM_LoadTypeField_0693;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0694;

		internal static cSTR_LoadCase C1AB7a6AClE2xKTje3Y0;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0691;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0691 = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0692;
			}
			[CompilerGenerated]
			set
			{
				stringField_0692 = value;
			}
		}

		public ENUM_LoadType load_type
		{
			[CompilerGenerated]
			get
			{
				return eNUM_LoadTypeField_0693;
			}
			[CompilerGenerated]
			set
			{
				eNUM_LoadTypeField_0693 = value;
			}
		}

		public decimal safe_factor
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0694;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0694 = value;
			}
		}

		public cSTR_LoadCase()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		static cSTR_LoadCase()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool wvSHA06AGyj8cYBWSqWw()
		{
			return C1AB7a6AClE2xKTje3Y0 == null;
		}

		internal static cSTR_LoadCase hWUY6h6ARI7V5BfFJygW()
		{
			return C1AB7a6AClE2xKTje3Y0;
		}
	}

	public class cSTR_LoadCombo
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int sjasv6qSZN;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_0695;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0696;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private ENUM_ComboType eNUM_ComboTypeField_0697;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ENUM_LoadProperties eNUM_LoadPropertiesField_0698;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0699;

		private static cSTR_LoadCombo JI2bwL6ALILCk4Xodrrl;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return sjasv6qSZN;
			}
			[CompilerGenerated]
			set
			{
				sjasv6qSZN = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0695;
			}
			[CompilerGenerated]
			set
			{
				stringField_0695 = value;
			}
		}

		public string loads
		{
			[CompilerGenerated]
			get
			{
				return stringField_0696;
			}
			[CompilerGenerated]
			set
			{
				stringField_0696 = value;
			}
		}

		public ENUM_ComboType type
		{
			[CompilerGenerated]
			get
			{
				return eNUM_ComboTypeField_0697;
			}
			[CompilerGenerated]
			set
			{
				eNUM_ComboTypeField_0697 = value;
			}
		}

		public ENUM_LoadProperties load_properties
		{
			[CompilerGenerated]
			get
			{
				return eNUM_LoadPropertiesField_0698;
			}
			[CompilerGenerated]
			set
			{
				eNUM_LoadPropertiesField_0698 = value;
			}
		}

		public decimal safe_factor
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0699;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0699 = value;
			}
		}

		public cSTR_LoadCombo()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		static cSTR_LoadCombo()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool SMXgZJ6AS2qZaM3aEc1K()
		{
			return JI2bwL6ALILCk4Xodrrl == null;
		}

		internal static cSTR_LoadCombo JTRa4K6AV8lTZ3o30pu8()
		{
			return JI2bwL6ALILCk4Xodrrl;
		}
	}

	public class cSTR_Grid
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int int32Field_0700;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0701;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool booleanField_0702;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ENUM_Direction eNUM_DirectionField_0703;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0704;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0705;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal Wqgsnrgwue;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal Sf5sBCWIHH;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0706;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private bool booleanField_0707;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int int32Field_0708;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private bool booleanField_0709;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int int32Field_0710;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool GcasdkQIYj;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool cwwsx4BEjD;

		private static cSTR_Grid AMLfFu6Agsu0fJjT8hhD;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0700;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0700 = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0701;
			}
			[CompilerGenerated]
			set
			{
				stringField_0701 = value;
			}
		}

		public bool primary
		{
			[CompilerGenerated]
			get
			{
				return booleanField_0702;
			}
			[CompilerGenerated]
			set
			{
				booleanField_0702 = value;
			}
		}

		public ENUM_Direction dir
		{
			[CompilerGenerated]
			get
			{
				return eNUM_DirectionField_0703;
			}
			[CompilerGenerated]
			set
			{
				eNUM_DirectionField_0703 = value;
			}
		}

		public decimal ordinate
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0704;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0704 = value;
			}
		}

		public decimal x1
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0705;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0705 = value;
			}
		}

		public decimal y1
		{
			[CompilerGenerated]
			get
			{
				return Wqgsnrgwue;
			}
			[CompilerGenerated]
			set
			{
				Wqgsnrgwue = value;
			}
		}

		public decimal x2
		{
			[CompilerGenerated]
			get
			{
				return Sf5sBCWIHH;
			}
			[CompilerGenerated]
			set
			{
				Sf5sBCWIHH = value;
			}
		}

		public decimal y2
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0706;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0706 = value;
			}
		}

		public bool cut_leftbottom_ishave
		{
			[CompilerGenerated]
			get
			{
				return booleanField_0707;
			}
			[CompilerGenerated]
			set
			{
				booleanField_0707 = value;
			}
		}

		public int cut_leftbottom_cutat
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0708;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0708 = value;
			}
		}

		public bool cut_righttop_ishave
		{
			[CompilerGenerated]
			get
			{
				return booleanField_0709;
			}
			[CompilerGenerated]
			set
			{
				booleanField_0709 = value;
			}
		}

		public int cut_righttop_cutat
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0710;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0710 = value;
			}
		}

		public bool showlabel_leftbottom
		{
			[CompilerGenerated]
			get
			{
				return GcasdkQIYj;
			}
			[CompilerGenerated]
			set
			{
				GcasdkQIYj = value;
			}
		}

		public bool showlabel_righttop
		{
			[CompilerGenerated]
			get
			{
				return cwwsx4BEjD;
			}
			[CompilerGenerated]
			set
			{
				cwwsx4BEjD = value;
			}
		}

		public cSTR_Grid()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		public int Get_Space()
		{
			string text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27462) + Conversions.ToString((int)dir);
			text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32010) + Conversions.ToString(ordinate);
			cSTR_Grid cSTR_Grid2 = (from x in Data_Grid
				where (x.dir == dir) & (decimal.Compare(x.ordinate, ordinate) < 0)
				orderby x.ordinate descending
				select x).FirstOrDefault();
			if (cSTR_Grid2 != null)
			{
				return Convert.ToInt32(decimal.Subtract(ordinate, cSTR_Grid2.ordinate));
			}
			return 0;
		}

		public ENUM_Direction Get_GridDirection_VuongGoc()
		{
			if (dir == ENUM_Direction.X)
			{
				return ENUM_Direction.Y;
			}
			if (dir == ENUM_Direction.Y)
			{
				return ENUM_Direction.X;
			}
			return ENUM_Direction.General;
		}

		public int Get_NextID()
		{
			return Get_Grid_NextID(id);
		}

		public int Get_LastID()
		{
			string text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27462) + Conversions.ToString((int)dir);
			text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32010) + Conversions.ToString(ordinate);
			return (from x in Data_Grid
				where (x.dir == dir) & (decimal.Compare(x.ordinate, ordinate) < 0)
				orderby x.ordinate descending
				select x).FirstOrDefault()?.id ?? 0;
		}

		static cSTR_Grid()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool CRU0df6AjEswjSeWOGsQ()
		{
			return AMLfFu6Agsu0fJjT8hhD == null;
		}

		internal static cSTR_Grid APMx3j6AtC71R9tHXZjm()
		{
			return AMLfFu6Agsu0fJjT8hhD;
		}
	}

	public class cSTR_Point_Connectivity
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int cwssbPYq4w;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_0715;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0716;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string NGOsaZNoXI;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0717;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0718;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0719;

		private static cSTR_Point_Connectivity uMx2ej6Aht768y7I3F5h;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return cwssbPYq4w;
			}
			[CompilerGenerated]
			set
			{
				cwssbPYq4w = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0715;
			}
			[CompilerGenerated]
			set
			{
				stringField_0715 = value;
			}
		}

		public string story
		{
			[CompilerGenerated]
			get
			{
				return stringField_0716;
			}
			[CompilerGenerated]
			set
			{
				stringField_0716 = value;
			}
		}

		public string unique_name
		{
			[CompilerGenerated]
			get
			{
				return NGOsaZNoXI;
			}
			[CompilerGenerated]
			set
			{
				NGOsaZNoXI = value;
			}
		}

		public decimal x
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0717;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0717 = value;
			}
		}

		public decimal y
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0718;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0718 = value;
			}
		}

		public decimal z
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0719;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0719 = value;
			}
		}

		public cSTR_Point_Connectivity()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		static cSTR_Point_Connectivity()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool JCjUco6AXQT6QDEtBuZQ()
		{
			return uMx2ej6Aht768y7I3F5h == null;
		}

		internal static cSTR_Point_Connectivity yvpYkr6AEVj4PP6vCUHl()
		{
			return uMx2ej6Aht768y7I3F5h;
		}
	}

	public class cSTR_Story
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int int32Field_0720;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_0721;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal BnksVChdBT;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0722;

		internal static cSTR_Story oXypiR6AikEFU15MSJyt;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0720;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0720 = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0721;
			}
			[CompilerGenerated]
			set
			{
				stringField_0721 = value;
			}
		}

		public decimal height
		{
			[CompilerGenerated]
			get
			{
				return BnksVChdBT;
			}
			[CompilerGenerated]
			set
			{
				BnksVChdBT = value;
			}
		}

		public decimal level
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0722;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0722 = value;
			}
		}

		public cSTR_Story()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		public decimal Get_StoryHeight()
		{
			cSTR_Story cSTR_Story2 = (from x in Data_Story
				where decimal.Compare(x.level, level) < 0
				orderby x.level descending
				select x).FirstOrDefault();
			if (cSTR_Story2 != null)
			{
				return decimal.Subtract(level, cSTR_Story2.level);
			}
			return 0m;
		}

		public int Get_BaseLevel()
		{
			cSTR_Story cSTR_Story2 = (from x in Data_Story
				where decimal.Compare(x.level, level) < 0
				orderby x.level
				select x).FirstOrDefault();
			return Convert.ToInt32(cSTR_Story2.level);
		}

		static cSTR_Story()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool GPHIMa6AU0h2of1phSvP()
		{
			return oXypiR6AikEFU15MSJyt == null;
		}

		internal static cSTR_Story w4eevU6A9Cb6bDTyFKHv()
		{
			return oXypiR6AikEFU15MSJyt;
		}
	}

	public class cSTR_Support_Point
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int NCVsjMmfev;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string pdsstgid0d;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal OsyshwMNJs;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0727;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int int32Field_0728;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool gEMsiWJsjm;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool booleanField_0729;

		private static cSTR_Support_Point mXbyNe6AeXVxk9QpdAou;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return NCVsjMmfev;
			}
			[CompilerGenerated]
			set
			{
				NCVsjMmfev = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return pdsstgid0d;
			}
			[CompilerGenerated]
			set
			{
				pdsstgid0d = value;
			}
		}

		public decimal x
		{
			[CompilerGenerated]
			get
			{
				return OsyshwMNJs;
			}
			[CompilerGenerated]
			set
			{
				OsyshwMNJs = value;
			}
		}

		public decimal y
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0727;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0727 = value;
			}
		}

		public int region_id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0728;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0728 = value;
			}
		}

		public bool enable
		{
			[CompilerGenerated]
			get
			{
				return gEMsiWJsjm;
			}
			[CompilerGenerated]
			set
			{
				gEMsiWJsjm = value;
			}
		}

		public bool selected
		{
			[CompilerGenerated]
			get
			{
				return booleanField_0729;
			}
			[CompilerGenerated]
			set
			{
				booleanField_0729 = value;
			}
		}

		public cSTR_Support_Point()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		static cSTR_Support_Point()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool wsQj1g6A1R31bvRrUAhE()
		{
			return mXbyNe6AeXVxk9QpdAou == null;
		}

		internal static cSTR_Support_Point F7Pi1R6AqZRfcbuo364O()
		{
			return mXbyNe6AeXVxk9QpdAou;
		}
	}

	public class cSTR_Support_Force
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int int32Field_0730;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string RCmseqmrsS;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string omns1abQKP;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0731;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0732;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0733;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0734;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0735;

		private static cSTR_Support_Force yHF6FA6AoQCJ45GspTN8;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0730;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0730 = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return RCmseqmrsS;
			}
			[CompilerGenerated]
			set
			{
				RCmseqmrsS = value;
			}
		}

		public string load
		{
			[CompilerGenerated]
			get
			{
				return omns1abQKP;
			}
			[CompilerGenerated]
			set
			{
				omns1abQKP = value;
			}
		}

		public decimal fx
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0731;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0731 = value;
			}
		}

		public decimal fy
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0732;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0732 = value;
			}
		}

		public decimal fz
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0733;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0733 = value;
			}
		}

		public decimal mx
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0734;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0734 = value;
			}
		}

		public decimal my
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0735;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0735 = value;
			}
		}

		public cSTR_Support_Force()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		static cSTR_Support_Force()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool FMnSS76AfTy9IAhmQWr7()
		{
			return yHF6FA6AoQCJ45GspTN8 == null;
		}

		internal static cSTR_Support_Force npjJNv6AuRjs0sQZMYIO()
		{
			return yHF6FA6AoQCJ45GspTN8;
		}
	}

	public class cSTR_FrameSection
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int int32Field_0736;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_0737;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ENUM_Shape bKWsr3KCMM;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private ENUM_MAT_Type eNUM_MAT_TypeField_0738;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0739;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0740;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0741;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0742;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ENUM_BoTriThep_Column generatedField_0743;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool vSJd8NGURV;

		internal static cSTR_FrameSection cXmcKE6AAmtHq2aJCNdR;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0736;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0736 = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0737;
			}
			[CompilerGenerated]
			set
			{
				stringField_0737 = value;
			}
		}

		public ENUM_Shape shape
		{
			[CompilerGenerated]
			get
			{
				return bKWsr3KCMM;
			}
			[CompilerGenerated]
			set
			{
				bKWsr3KCMM = value;
			}
		}

		public ENUM_MAT_Type mat
		{
			[CompilerGenerated]
			get
			{
				return eNUM_MAT_TypeField_0738;
			}
			[CompilerGenerated]
			set
			{
				eNUM_MAT_TypeField_0738 = value;
			}
		}

		public decimal t2
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0739;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0739 = value;
			}
		}

		public decimal t3
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0740;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0740 = value;
			}
		}

		public decimal tw
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0741;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0741 = value;
			}
		}

		public decimal tf
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0742;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0742 = value;
			}
		}

		public ENUM_BoTriThep_Column botrithep_id
		{
			[CompilerGenerated]
			get
			{
				return generatedField_0743;
			}
			[CompilerGenerated]
			set
			{
				generatedField_0743 = value;
			}
		}

		public bool visible
		{
			[CompilerGenerated]
			get
			{
				return vSJd8NGURV;
			}
			[CompilerGenerated]
			set
			{
				vSJd8NGURV = value;
			}
		}

		public cSTR_FrameSection()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		public decimal Get_Area()
		{
			decimal num = default;
			return shape switch
			{
				ENUM_Shape.CIRCLE => Helper_Math.Return_As_by_Fi(t2), 
				ENUM_Shape.RECT => decimal.Multiply(t2, t3), 
				_ => num, 
			};
		}

		public decimal Get_Ir2()
		{
			decimal result = default;
			switch (shape)
			{
			case ENUM_Shape.CIRCLE:
				result = new decimal(Math.PI * Math.Pow(Convert.ToDouble(t2), 4.0) / 64.0);
				break;
			case ENUM_Shape.RECT:
				result = new decimal(Convert.ToDouble(t2) * Math.Pow(Convert.ToDouble(t3), 3.0) / 12.0);
				break;
			}
			return result;
		}

		public decimal Get_Ir3()
		{
			decimal result = default;
			switch (shape)
			{
			case ENUM_Shape.CIRCLE:
				return Get_Ir2();
			case ENUM_Shape.RECT:
				result = new decimal(Convert.ToDouble(t3) * Math.Pow(Convert.ToDouble(t2), 3.0) / 12.0);
				break;
			}
			return result;
		}

		public STR_ColumnRebar_INFO Get_Temp_Rebar()
		{
			return Get_Temp_Rebar(20, 0);
		}

		public STR_ColumnRebar_INFO Get_Temp_Rebar(int Fi1, int Fi2)
		{
			int a_Ns_t = Helper_Math.Return_BarNum_Max(Convert.ToInt32(t2));
			int num = Helper_Math.Return_BarNum_Max(Convert.ToInt32(t3));
			STR_ColumnRebar_INFO result = default;
			switch (botrithep_id)
			{
			case ENUM_BoTriThep_Column.DEU:
				result.A_Ns_t2 = a_Ns_t;
				result.B_Ns_t3 = num;
				result.D_Fi1 = Fi1;
				result.E_Fi2 = Fi2;
				if (Fi2 <= 0)
				{
					result.F_IsHaveFi2 = false;
				}
				else
				{
					result.F_IsHaveFi2 = true;
				}
				break;
			case ENUM_BoTriThep_Column.TAP_TRUNG_THEO_PHUONG_T2:
				result.A_Ns_t2 = num;
				result.B_Ns_t3 = 2;
				result.D_Fi1 = Fi1;
				result.F_IsHaveFi2 = false;
				break;
			case ENUM_BoTriThep_Column.TAP_TRUNG_THEO_PHUONG_T3:
				result.A_Ns_t2 = a_Ns_t;
				result.B_Ns_t3 = 2;
				result.D_Fi1 = Fi1;
				result.F_IsHaveFi2 = false;
				break;
			}
			return result;
		}

		public bool Compare_B(decimal B)
		{
			if (decimal.Compare(Math.Abs(decimal.Subtract(t2, B)), 50m) > 0)
			{
				return false;
			}
			return true;
		}

		static cSTR_FrameSection()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool IbpfsS6AMNx5h2Ls0R3E()
		{
			return cXmcKE6AAmtHq2aJCNdR == null;
		}

		internal static cSTR_FrameSection m0ZWUQ6AJJGsWDIRbqVs()
		{
			return cXmcKE6AAmtHq2aJCNdR;
		}
	}

	public class cSTR_AreaSection
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int int32Field_0744;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0745;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0746;

		internal static cSTR_AreaSection FhgFRY6Ar4fRFFLn6DAK;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0744;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0744 = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0745;
			}
			[CompilerGenerated]
			set
			{
				stringField_0745 = value;
			}
		}

		public decimal t
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0746;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0746 = value;
			}
		}

		public cSTR_AreaSection()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		static cSTR_AreaSection()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool pjuZsc6AwA506nq0Bbve()
		{
			return FhgFRY6Ar4fRFFLn6DAK == null;
		}

		internal static cSTR_AreaSection Qj2Mq56AzpBbxmYKBPwo()
		{
			return FhgFRY6Ar4fRFFLn6DAK;
		}
	}

	public class cSTR_FrameAssignment
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int HXsdymF8WQ;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0747;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0748;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0749;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal gMKdZGWJbe;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ENUM_Frame_Type eNUM_Frame_TypeField_0750;

		internal static cSTR_FrameAssignment gBxUsN6MTtERHwnG9Isd;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return HXsdymF8WQ;
			}
			[CompilerGenerated]
			set
			{
				HXsdymF8WQ = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0747;
			}
			[CompilerGenerated]
			set
			{
				stringField_0747 = value;
			}
		}

		public string story
		{
			[CompilerGenerated]
			get
			{
				return stringField_0748;
			}
			[CompilerGenerated]
			set
			{
				stringField_0748 = value;
			}
		}

		public string section
		{
			[CompilerGenerated]
			get
			{
				return stringField_0749;
			}
			[CompilerGenerated]
			set
			{
				stringField_0749 = value;
			}
		}

		public decimal axis_angle
		{
			[CompilerGenerated]
			get
			{
				return gMKdZGWJbe;
			}
			[CompilerGenerated]
			set
			{
				gMKdZGWJbe = value;
			}
		}

		public ENUM_Frame_Type type
		{
			[CompilerGenerated]
			get
			{
				return eNUM_Frame_TypeField_0750;
			}
			[CompilerGenerated]
			set
			{
				eNUM_Frame_TypeField_0750 = value;
			}
		}

		public cSTR_FrameAssignment()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		static cSTR_FrameAssignment()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool pm3Swb6M6IEqG5WGn75p()
		{
			return gBxUsN6MTtERHwnG9Isd == null;
		}

		internal static cSTR_FrameAssignment lRg6lk6M7ksWwJFh6iEQ()
		{
			return gBxUsN6MTtERHwnG9Isd;
		}
	}

	public class cSTR_Column
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int qeud0oQZ80;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_0751;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0752;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0753;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int int32Field_0754;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool yogdcjfy1a;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool booleanField_0755;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0756;

		internal static cSTR_Column KAA0XC6MHaMXiN91f9af;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return qeud0oQZ80;
			}
			[CompilerGenerated]
			set
			{
				qeud0oQZ80 = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0751;
			}
			[CompilerGenerated]
			set
			{
				stringField_0751 = value;
			}
		}

		public decimal x
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0752;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0752 = value;
			}
		}

		public decimal y
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0753;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0753 = value;
			}
		}

		public int group_id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0754;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0754 = value;
			}
		}

		public bool isAsError
		{
			[CompilerGenerated]
			get
			{
				return yogdcjfy1a;
			}
			[CompilerGenerated]
			set
			{
				yogdcjfy1a = value;
			}
		}

		public bool isNError
		{
			[CompilerGenerated]
			get
			{
				return booleanField_0755;
			}
			[CompilerGenerated]
			set
			{
				booleanField_0755 = value;
			}
		}

		public string all_label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0756;
			}
			[CompilerGenerated]
			set
			{
				stringField_0756 = value;
			}
		}

		public cSTR_Column()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		static cSTR_Column()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool TFdZfM6M8Vd603UOip2M()
		{
			return KAA0XC6MHaMXiN91f9af == null;
		}

		internal static cSTR_Column K1SBck6MOIL2dWsLMCcR()
		{
			return KAA0XC6MHaMXiN91f9af;
		}
	}

	public class cSTR_Column_Connectivity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int Hwldn9wkWX;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0757;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_0758;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_0759;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string mxpdpyx6df;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string aASdIGDlqv;

		internal static cSTR_Column_Connectivity NCHx8e6M4B89HARnxxSB;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return Hwldn9wkWX;
			}
			[CompilerGenerated]
			set
			{
				Hwldn9wkWX = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0757;
			}
			[CompilerGenerated]
			set
			{
				stringField_0757 = value;
			}
		}

		public string unique_name
		{
			[CompilerGenerated]
			get
			{
				return stringField_0758;
			}
			[CompilerGenerated]
			set
			{
				stringField_0758 = value;
			}
		}

		public string story
		{
			[CompilerGenerated]
			get
			{
				return stringField_0759;
			}
			[CompilerGenerated]
			set
			{
				stringField_0759 = value;
			}
		}

		public string spoint
		{
			[CompilerGenerated]
			get
			{
				return mxpdpyx6df;
			}
			[CompilerGenerated]
			set
			{
				mxpdpyx6df = value;
			}
		}

		public string epoint
		{
			[CompilerGenerated]
			get
			{
				return aASdIGDlqv;
			}
			[CompilerGenerated]
			set
			{
				aASdIGDlqv = value;
			}
		}

		public cSTR_Column_Connectivity()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		static cSTR_Column_Connectivity()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool fJdmU26MlKIlgcuQfh9c()
		{
			return NCHx8e6M4B89HARnxxSB == null;
		}

		internal static cSTR_Column_Connectivity xOXSZN6My3Ic2d7FCImK()
		{
			return NCHx8e6M4B89HARnxxSB;
		}
	}

	public class cSTR_Column_Line
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int int32Field_0760;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int evxddrFUvD;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int int32Field_0761;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int int32Field_0762;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0763;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal jrfd39CO6B;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0764;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0765;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0766;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_0767;

		private static cSTR_Column_Line bExXPN6MF06Ng2tHMgwL;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0760;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0760 = value;
			}
		}

		public int column_id
		{
			[CompilerGenerated]
			get
			{
				return evxddrFUvD;
			}
			[CompilerGenerated]
			set
			{
				evxddrFUvD = value;
			}
		}

		public int story_id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0761;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0761 = value;
			}
		}

		public int section_id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0762;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0762 = value;
			}
		}

		public decimal axis_angle
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0763;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0763 = value;
			}
		}

		public decimal dx
		{
			[CompilerGenerated]
			get
			{
				return jrfd39CO6B;
			}
			[CompilerGenerated]
			set
			{
				jrfd39CO6B = value;
			}
		}

		public decimal dy
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0764;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0764 = value;
			}
		}

		public decimal l2
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0765;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0765 = value;
			}
		}

		public decimal l3
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0766;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0766 = value;
			}
		}

		public string org_label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0767;
			}
			[CompilerGenerated]
			set
			{
				stringField_0767 = value;
			}
		}

		public cSTR_Column_Line()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		static cSTR_Column_Line()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool FFa58v6Mvp3d8liote5J()
		{
			return bExXPN6MF06Ng2tHMgwL == null;
		}

		internal static cSTR_Column_Line Ucjq2i6MDxORmGNBG6Gw()
		{
			return bExXPN6MF06Ng2tHMgwL;
		}
	}

	public class cSTR_Column_Force
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int ymvdL82sWH;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string rvkdSMMLFv;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int int32Field_0768;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int int32Field_0769;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal nqsdj489uk;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0770;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0771;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0772;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0773;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal d2ndiqUIM8;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0774;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal yigd9NVfqN;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal IGwdeIYP1m;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_0775;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string Qn8dqvobWL;

		internal static cSTR_Column_Force OM62xD6MZAOOXJBE2njq;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return ymvdL82sWH;
			}
			[CompilerGenerated]
			set
			{
				ymvdL82sWH = value;
			}
		}

		public string load
		{
			[CompilerGenerated]
			get
			{
				return rvkdSMMLFv;
			}
			[CompilerGenerated]
			set
			{
				rvkdSMMLFv = value;
			}
		}

		public int column_id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0768;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0768 = value;
			}
		}

		public int story_id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0769;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0769 = value;
			}
		}

		public decimal loc
		{
			[CompilerGenerated]
			get
			{
				return nqsdj489uk;
			}
			[CompilerGenerated]
			set
			{
				nqsdj489uk = value;
			}
		}

		public decimal n
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0770;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0770 = value;
			}
		}

		public decimal m2
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0771;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0771 = value;
			}
		}

		public decimal m3
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0772;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0772 = value;
			}
		}

		public decimal v2
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0773;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0773 = value;
			}
		}

		public decimal v3
		{
			[CompilerGenerated]
			get
			{
				return d2ndiqUIM8;
			}
			[CompilerGenerated]
			set
			{
				d2ndiqUIM8 = value;
			}
		}

		public decimal @as
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0774;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0774 = value;
			}
		}

		public decimal cf
		{
			[CompilerGenerated]
			get
			{
				return yigd9NVfqN;
			}
			[CompilerGenerated]
			set
			{
				yigd9NVfqN = value;
			}
		}

		public decimal tsn
		{
			[CompilerGenerated]
			get
			{
				return IGwdeIYP1m;
			}
			[CompilerGenerated]
			set
			{
				IGwdeIYP1m = value;
			}
		}

		public string buckling_info
		{
			[CompilerGenerated]
			get
			{
				return stringField_0775;
			}
			[CompilerGenerated]
			set
			{
				stringField_0775 = value;
			}
		}

		public string org_label
		{
			[CompilerGenerated]
			get
			{
				return Qn8dqvobWL;
			}
			[CompilerGenerated]
			set
			{
				Qn8dqvobWL = value;
			}
		}

		public cSTR_Column_Force()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			buckling_info = "";
			org_label = "";
		}

		static cSTR_Column_Force()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool AiEycU6MNRlmFuL2XkCT()
		{
			return OM62xD6MZAOOXJBE2njq == null;
		}

		internal static cSTR_Column_Force NoxeAU6M0RZ2NY8xTnUA()
		{
			return OM62xD6MZAOOXJBE2njq;
		}
	}

	public struct STR_ColumnRebar_INFO
	{
		public int A_Ns_t2;

		public int B_Ns_t3;

		public int C_BarNum;

		public int D_Fi1;

		public int E_Fi2;

		public bool F_IsHaveFi2;

		internal static object RpZOnS6MPKdwLUH4OQ28;

		public int Get_BarNum(ENUM_Shape Shape_ID, ENUM_BoTriThep_Column Botri_ID)
		{
			checked
			{
				if (Shape_ID == ENUM_Shape.RECT)
				{
					if (Botri_ID == ENUM_BoTriThep_Column.DEU)
					{
						return 2 * A_Ns_t2 + 2 * B_Ns_t3 - 4;
					}
					if (!F_IsHaveFi2)
					{
						return 2 * A_Ns_t2;
					}
					return 2 * A_Ns_t2 + 2 * B_Ns_t3;
				}
				return A_Ns_t2;
			}
		}

		public decimal Get_As_tk(ENUM_Shape Shape_ID, ENUM_BoTriThep_Column Botri_ID)
		{
			if ((Botri_ID == ENUM_BoTriThep_Column.DEU) | (Shape_ID == ENUM_Shape.CIRCLE))
			{
				if (F_IsHaveFi2)
				{
					return decimal.Divide(decimal.Multiply(new decimal(Get_BarNum(Shape_ID, Botri_ID)), decimal.Add(Helper_Math.Return_As_by_Fi(new decimal(D_Fi1)), Helper_Math.Return_As_by_Fi(new decimal(E_Fi2)))), 2m);
				}
				return decimal.Multiply(new decimal(Get_BarNum(Shape_ID, Botri_ID)), Helper_Math.Return_As_by_Fi(new decimal(D_Fi1)));
			}
			return decimal.Multiply(new decimal(Get_BarNum(Shape_ID, Botri_ID)), Helper_Math.Return_As_by_Fi(new decimal(D_Fi1)));
		}

		public string Get_to_ShowText(ENUM_Shape Shape_ID, ENUM_BoTriThep_Column Botri_ID, string Fi_Symbol = "F")
		{
			string text = "";
			if ((Shape_ID == ENUM_Shape.CIRCLE) | (Botri_ID == ENUM_BoTriThep_Column.DEU))
			{
				if (!F_IsHaveFi2)
				{
					return Conversions.ToString(Get_BarNum(Shape_ID, Botri_ID)) + Fi_Symbol + Conversions.ToString(D_Fi1);
				}
				return Conversions.ToString((double)Get_BarNum(Shape_ID, Botri_ID) / 2.0) + Fi_Symbol + Conversions.ToString(D_Fi1) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9560) + Conversions.ToString((double)C_BarNum / 2.0) + Fi_Symbol + Conversions.ToString(E_Fi2);
			}
			return Conversions.ToString(Get_BarNum(Shape_ID, Botri_ID)) + Fi_Symbol + Conversions.ToString(D_Fi1);
		}

		public decimal Get_Ham_Luong(int Section_ID)
		{
			cSTR_FrameSection cSTR_FrameSection2 = Data_FrameSection.Select_by_ID(Section_ID);
			decimal d = Get_As_tk(cSTR_FrameSection2.shape, cSTR_FrameSection2.botrithep_id);
			return decimal.Divide(d, cSTR_FrameSection2.Get_Area());
		}

		public string Get_Ham_Luong_Text(int Section_ID)
		{
			string text = "";
			return Conversions.ToString(Math.Round(decimal.Multiply(Get_Ham_Luong(Section_ID), 100m), 2)) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9984);
		}

		static STR_ColumnRebar_INFO()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool YBNNtu6MKQGqrWLqaCKy()
		{
			return RpZOnS6MPKdwLUH4OQ28 == null;
		}

		internal static object tNUHgj6M5kJMx49mE476()
		{
			return RpZOnS6MPKdwLUH4OQ28;
		}
	}

	public class cSTR_Beam_Connectivity
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int int32Field_0776;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_0777;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_0778;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_0779;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0780;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_0781;

		internal static cSTR_Beam_Connectivity iElKxU6Mmqid3h9HCBMf;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0776;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0776 = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0777;
			}
			[CompilerGenerated]
			set
			{
				stringField_0777 = value;
			}
		}

		public string unique_name
		{
			[CompilerGenerated]
			get
			{
				return stringField_0778;
			}
			[CompilerGenerated]
			set
			{
				stringField_0778 = value;
			}
		}

		public string story
		{
			[CompilerGenerated]
			get
			{
				return stringField_0779;
			}
			[CompilerGenerated]
			set
			{
				stringField_0779 = value;
			}
		}

		public string spoint
		{
			[CompilerGenerated]
			get
			{
				return stringField_0780;
			}
			[CompilerGenerated]
			set
			{
				stringField_0780 = value;
			}
		}

		public string epoint
		{
			[CompilerGenerated]
			get
			{
				return stringField_0781;
			}
			[CompilerGenerated]
			set
			{
				stringField_0781 = value;
			}
		}

		public cSTR_Beam_Connectivity()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		static cSTR_Beam_Connectivity()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool LlGki96McAUgoErabkFR()
		{
			return iElKxU6Mmqid3h9HCBMf == null;
		}

		internal static cSTR_Beam_Connectivity IBPY2K6MW5hQAJim3Crl()
		{
			return iElKxU6Mmqid3h9HCBMf;
		}
	}

	public class cSTR_Beam_Line
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int FiqdrnF9TG;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string lkqdw2lhJi;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0782;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string GixxTCAHW9;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0783;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private cSTR_Point cSTR_PointField_0784;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ENUM_Support_Type eNUM_Support_TypeField_0785;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0786;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private cSTR_Point D20xOFBlss;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private ENUM_Support_Type eNUM_Support_TypeField_0787;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int OQcxl5qyBZ;

		private static cSTR_Beam_Line BiRmiQ6MYmjmNmdjCH04;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return FiqdrnF9TG;
			}
			[CompilerGenerated]
			set
			{
				FiqdrnF9TG = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return lkqdw2lhJi;
			}
			[CompilerGenerated]
			set
			{
				lkqdw2lhJi = value;
			}
		}

		public string unique_name
		{
			[CompilerGenerated]
			get
			{
				return stringField_0782;
			}
			[CompilerGenerated]
			set
			{
				stringField_0782 = value;
			}
		}

		public string story
		{
			[CompilerGenerated]
			get
			{
				return GixxTCAHW9;
			}
			[CompilerGenerated]
			set
			{
				GixxTCAHW9 = value;
			}
		}

		public string spoint_label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0783;
			}
			[CompilerGenerated]
			set
			{
				stringField_0783 = value;
			}
		}

		public cSTR_Point spoint
		{
			[CompilerGenerated]
			get
			{
				return cSTR_PointField_0784;
			}
			[CompilerGenerated]
			set
			{
				cSTR_PointField_0784 = value;
			}
		}

		public ENUM_Support_Type spoint_jointType
		{
			[CompilerGenerated]
			get
			{
				return eNUM_Support_TypeField_0785;
			}
			[CompilerGenerated]
			set
			{
				eNUM_Support_TypeField_0785 = value;
			}
		}

		public string epoint_label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0786;
			}
			[CompilerGenerated]
			set
			{
				stringField_0786 = value;
			}
		}

		public cSTR_Point epoint
		{
			[CompilerGenerated]
			get
			{
				return D20xOFBlss;
			}
			[CompilerGenerated]
			set
			{
				D20xOFBlss = value;
			}
		}

		public ENUM_Support_Type epoint_jointType
		{
			[CompilerGenerated]
			get
			{
				return eNUM_Support_TypeField_0787;
			}
			[CompilerGenerated]
			set
			{
				eNUM_Support_TypeField_0787 = value;
			}
		}

		public int section_id
		{
			[CompilerGenerated]
			get
			{
				return OQcxl5qyBZ;
			}
			[CompilerGenerated]
			set
			{
				OQcxl5qyBZ = value;
			}
		}

		public cSTR_Beam_Line()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		static cSTR_Beam_Line()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool HIvTTM6Mn4XIcO426mdT()
		{
			return BiRmiQ6MYmjmNmdjCH04 == null;
		}

		internal static cSTR_Beam_Line BgODpD6MBfVajpnXj8j2()
		{
			return BiRmiQ6MYmjmNmdjCH04;
		}
	}

	public class cSTR_Beam_Force
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int int32Field_0788;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0789;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string KGCxvROLuH;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0790;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0791;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0792;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0793;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0794;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0795;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0796;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0797;

		internal static cSTR_Beam_Force Sj8UKf6MkpXsqRw1I44s;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0788;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0788 = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0789;
			}
			[CompilerGenerated]
			set
			{
				stringField_0789 = value;
			}
		}

		public string story
		{
			[CompilerGenerated]
			get
			{
				return KGCxvROLuH;
			}
			[CompilerGenerated]
			set
			{
				KGCxvROLuH = value;
			}
		}

		public string load
		{
			[CompilerGenerated]
			get
			{
				return stringField_0790;
			}
			[CompilerGenerated]
			set
			{
				stringField_0790 = value;
			}
		}

		public decimal loc
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0791;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0791 = value;
			}
		}

		public decimal n
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0792;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0792 = value;
			}
		}

		public decimal v2
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0793;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0793 = value;
			}
		}

		public decimal v3
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0794;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0794 = value;
			}
		}

		public decimal m2
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0795;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0795 = value;
			}
		}

		public decimal m3
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0796;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0796 = value;
			}
		}

		public decimal t
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0797;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0797 = value;
			}
		}

		public cSTR_Beam_Force()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		static cSTR_Beam_Force()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool fZNR6c6MQZ0N6GGb3aiW()
		{
			return Sj8UKf6MkpXsqRw1I44s == null;
		}

		internal static cSTR_Beam_Force yMGXmi6MpDDlVOwaXrMi()
		{
			return Sj8UKf6MkpXsqRw1I44s;
		}
	}

	public class cSTR_Area_Assignment
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int int32Field_0798;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0799;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0800;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0801;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string dkuxBdFYM5;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ENUM_AREA_Type eNUM_AREA_TypeField_0802;

		internal static cSTR_Area_Assignment amdrYd6MIbql6iC1ppKh;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0798;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0798 = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0799;
			}
			[CompilerGenerated]
			set
			{
				stringField_0799 = value;
			}
		}

		public string unique_name
		{
			[CompilerGenerated]
			get
			{
				return stringField_0800;
			}
			[CompilerGenerated]
			set
			{
				stringField_0800 = value;
			}
		}

		public string story
		{
			[CompilerGenerated]
			get
			{
				return stringField_0801;
			}
			[CompilerGenerated]
			set
			{
				stringField_0801 = value;
			}
		}

		public string section
		{
			[CompilerGenerated]
			get
			{
				return dkuxBdFYM5;
			}
			[CompilerGenerated]
			set
			{
				dkuxBdFYM5 = value;
			}
		}

		public ENUM_AREA_Type type
		{
			[CompilerGenerated]
			get
			{
				return eNUM_AREA_TypeField_0802;
			}
			[CompilerGenerated]
			set
			{
				eNUM_AREA_TypeField_0802 = value;
			}
		}

		public cSTR_Area_Assignment()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		static cSTR_Area_Assignment()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool WVsnBZ6MsQoqqxbHmd5q()
		{
			return amdrYd6MIbql6iC1ppKh == null;
		}

		internal static cSTR_Area_Assignment Iiirgu6MdRoS2ptyDEIt()
		{
			return amdrYd6MIbql6iC1ppKh;
		}
	}

	public class cSTR_Slab_Connectivity
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int imkxQtomkm;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0803;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private List<string> listField_0804;

		internal static cSTR_Slab_Connectivity zBlYRS6Mxc7UDyIO4Xhu;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return imkxQtomkm;
			}
			[CompilerGenerated]
			set
			{
				imkxQtomkm = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return stringField_0803;
			}
			[CompilerGenerated]
			set
			{
				stringField_0803 = value;
			}
		}

		public List<string> points
		{
			[CompilerGenerated]
			get
			{
				return listField_0804;
			}
			[CompilerGenerated]
			set
			{
				listField_0804 = value;
			}
		}

		public cSTR_Slab_Connectivity()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			label = "";
			points = new List<string>();
		}

		static cSTR_Slab_Connectivity()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool TjoJhc6Mb3oJG9K6xsIL()
		{
			return zBlYRS6Mxc7UDyIO4Xhu == null;
		}

		internal static cSTR_Slab_Connectivity xAALio6M2KFQhkUrQrPj()
		{
			return zBlYRS6Mxc7UDyIO4Xhu;
		}
	}

	public class cSTR_Slab_Object
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int int32Field_0805;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string iltxdASCi6;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0806;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string Frnxbbl7aU;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<string> listField_0807;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<cSTR_Point> listField_0808;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int int32Field_0809;

		internal static cSTR_Slab_Object SvPDet6M3beTKBgw2VJ5;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0805;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0805 = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return iltxdASCi6;
			}
			[CompilerGenerated]
			set
			{
				iltxdASCi6 = value;
			}
		}

		public string unique_name
		{
			[CompilerGenerated]
			get
			{
				return stringField_0806;
			}
			[CompilerGenerated]
			set
			{
				stringField_0806 = value;
			}
		}

		public string story
		{
			[CompilerGenerated]
			get
			{
				return Frnxbbl7aU;
			}
			[CompilerGenerated]
			set
			{
				Frnxbbl7aU = value;
			}
		}

		public List<string> points_label
		{
			[CompilerGenerated]
			get
			{
				return listField_0807;
			}
			[CompilerGenerated]
			set
			{
				listField_0807 = value;
			}
		}

		public List<cSTR_Point> points
		{
			[CompilerGenerated]
			get
			{
				return listField_0808;
			}
			[CompilerGenerated]
			set
			{
				listField_0808 = value;
			}
		}

		public int section_id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0809;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0809 = value;
			}
		}

		public cSTR_Slab_Object()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			points_label = new List<string>();
			points = new List<cSTR_Point>();
		}

		static cSTR_Slab_Object()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool A8EhMI6MaWGHnoK0JyQg()
		{
			return SvPDet6M3beTKBgw2VJ5 == null;
		}

		internal static cSTR_Slab_Object EKbY7I6MCX4ldFBNWXHt()
		{
			return SvPDet6M3beTKBgw2VJ5;
		}
	}

	public class cSTR_Wall_Connectivity
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int int32Field_0810;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string mqxxGSGgwN;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0811;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string stringField_0812;

		internal static cSTR_Wall_Connectivity jAE5tg6MG0bjAhYIm7Vt;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0810;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0810 = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return mqxxGSGgwN;
			}
			[CompilerGenerated]
			set
			{
				mqxxGSGgwN = value;
			}
		}

		public string spoint
		{
			[CompilerGenerated]
			get
			{
				return stringField_0811;
			}
			[CompilerGenerated]
			set
			{
				stringField_0811 = value;
			}
		}

		public string epoint
		{
			[CompilerGenerated]
			get
			{
				return stringField_0812;
			}
			[CompilerGenerated]
			set
			{
				stringField_0812 = value;
			}
		}

		public cSTR_Wall_Connectivity()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		static cSTR_Wall_Connectivity()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool vH21L26MRJLSthFSMTtb()
		{
			return jAE5tg6MG0bjAhYIm7Vt == null;
		}

		internal static cSTR_Wall_Connectivity OpsZq06MLbGFE88uJJ8Y()
		{
			return jAE5tg6MG0bjAhYIm7Vt;
		}
	}

	public class cSTR_Wall_Line
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int int32Field_0813;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string GuqxVNI832;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string LOqxgWPsWV;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_0814;

		internal static cSTR_Wall_Line tYKByo6MSI5Ct2KsvC3b;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0813;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0813 = value;
			}
		}

		public string label
		{
			[CompilerGenerated]
			get
			{
				return GuqxVNI832;
			}
			[CompilerGenerated]
			set
			{
				GuqxVNI832 = value;
			}
		}

		public string story
		{
			[CompilerGenerated]
			get
			{
				return LOqxgWPsWV;
			}
			[CompilerGenerated]
			set
			{
				LOqxgWPsWV = value;
			}
		}

		public string section
		{
			[CompilerGenerated]
			get
			{
				return stringField_0814;
			}
			[CompilerGenerated]
			set
			{
				stringField_0814 = value;
			}
		}

		public cSTR_Wall_Line()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		static cSTR_Wall_Line()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool sZQXuY6MVhSMMJsco5Y6()
		{
			return tYKByo6MSI5Ct2KsvC3b == null;
		}

		internal static cSTR_Wall_Line isahKl6MgbvMDCGlfK5Y()
		{
			return tYKByo6MSI5Ct2KsvC3b;
		}
	}

	public enum ENUM_Support_Type
	{
		Pin = 1,
		Fix
	}

	public enum ENUM_Frame_Type
	{
		COLUMN = 1,
		BEAM,
		BEAM_Single
	}

	public enum ENUM_AREA_Type
	{
		SLAB = 1,
		WALL
	}

	public enum ENUM_LoadProperties
	{
		TTGH1 = 1,
		TTGH2 = 2,
		TTTX = 11,
		TTTT = 12,
		TTTT_DH = 13,
		vLoad = 21,
		hLoad = 22
	}

	public enum ENUM_LoadType
	{
		Dead = 1,
		SDead = 2,
		Live = 11,
		Wind = 21,
		Crane = 31,
		Earthquake = 81
	}

	public enum ENUM_ComboType
	{
		Add = 1,
		Enve,
		SRSS
	}

	public enum ENUM_BoTriThep_Column
	{
		DEU = 1,
		TAP_TRUNG_THEO_PHUONG_T2,
		TAP_TRUNG_THEO_PHUONG_T3
	}

	public enum ENUM_ElementType
	{
		Truc = 1,
		SupportPoint = 11,
		Mong = 100,
		Coc = 110,
		DaiCoc = 111,
		MongDon = 121,
		MongBang = 122,
		Column = 201,
		Beam = 301
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__130_002D0
	{
		public string _0024VB_0024Local_xText;

		internal static _Closure_0024__130_002D0 aaFuCm6JlG4Xh4vU64vX;

		public _Closure_0024__130_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal bool _Lambda_0024__0(KeyValuePair<ENUM_BoTriThep_Column, string> kvp)
		{
			return Operators.CompareString(kvp.Value, _0024VB_0024Local_xText, TextCompare: false) == 0;
		}

		static _Closure_0024__130_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool wvUcRn6JyqeJeLINJg1f()
		{
			return aaFuCm6JlG4Xh4vU64vX == null;
		}

		internal static _Closure_0024__130_002D0 T8eyif6JFjSZKMtfjd9h()
		{
			return aaFuCm6JlG4Xh4vU64vX;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__135_002D0
	{
		public string _0024VB_0024Local_label;

		private static _Closure_0024__135_002D0 t6xVP96Jv8eosrKip4cv;

		public _Closure_0024__135_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal bool _Lambda_0024__0(cSTR_Grid x)
		{
			return Operators.CompareString(x.label, _0024VB_0024Local_label, TextCompare: false) == 0;
		}

		static _Closure_0024__135_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool BN29Mu6JDctqtKI6ek3O()
		{
			return t6xVP96Jv8eosrKip4cv == null;
		}

		internal static _Closure_0024__135_002D0 sRnkDK6JZacZ1wZnNjGY()
		{
			return t6xVP96Jv8eosrKip4cv;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__136_002D0
	{
		public cSTR_Grid _0024VB_0024Local_xobject;

		internal static _Closure_0024__136_002D0 xWXVnp6JNTFthrUF6vmk;

		public _Closure_0024__136_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal bool _Lambda_0024__0(cSTR_Grid x)
		{
			return (x.dir == _0024VB_0024Local_xobject.dir) & (decimal.Compare(x.ordinate, _0024VB_0024Local_xobject.ordinate) > 0);
		}

		static _Closure_0024__136_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool zTUuWE6J0ipfMwP2othC()
		{
			return xWXVnp6JNTFthrUF6vmk == null;
		}

		internal static _Closure_0024__136_002D0 dhQ0j76JPl5D6K6JVQFS()
		{
			return xWXVnp6JNTFthrUF6vmk;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__137_002D0
	{
		public ENUM_Direction _0024VB_0024Local_dir;

		public int _0024VB_0024Local_ordinate;

		private static _Closure_0024__137_002D0 duyHBg6JKNy87qksoGgs;

		public _Closure_0024__137_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal bool _Lambda_0024__1(cSTR_Grid x)
		{
			return (x.dir == _0024VB_0024Local_dir) & (decimal.Compare(x.ordinate, new decimal(_0024VB_0024Local_ordinate)) > 0) & (Operators.CompareString(x.label, "", TextCompare: false) != 0);
		}

		static _Closure_0024__137_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool UMcimJ6J5KbAVhgyhfo3()
		{
			return duyHBg6JKNy87qksoGgs == null;
		}

		internal static _Closure_0024__137_002D0 CDpUny6JmN4Kl6Bkmc7x()
		{
			return duyHBg6JKNy87qksoGgs;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__140_002D0
	{
		public string _0024VB_0024Local_label;

		internal static _Closure_0024__140_002D0 qjmNZJ6Jcje3rcahroli;

		public _Closure_0024__140_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal bool _Lambda_0024__0(cSTR_Point x)
		{
			return Operators.CompareString(x.label, _0024VB_0024Local_label, TextCompare: false) == 0;
		}

		static _Closure_0024__140_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool bIhVqo6JWZKDMMm1UvoU()
		{
			return qjmNZJ6Jcje3rcahroli == null;
		}

		internal static _Closure_0024__140_002D0 lVDgfs6JYg7ermOZoMiS()
		{
			return qjmNZJ6Jcje3rcahroli;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__141_002D0
	{
		public string _0024VB_0024Local_unique_name;

		internal static _Closure_0024__141_002D0 XHkhDF6Jn8U3iBC7N1Vb;

		public _Closure_0024__141_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal bool _Lambda_0024__0(cSTR_Point_Connectivity x)
		{
			return Operators.CompareString(x.unique_name, _0024VB_0024Local_unique_name, TextCompare: false) == 0;
		}

		static _Closure_0024__141_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool vchdG56JBjqXN5gUDHXw()
		{
			return XHkhDF6Jn8U3iBC7N1Vb == null;
		}

		internal static _Closure_0024__141_002D0 iN3bDm6JkuTtGOREX8TN()
		{
			return XHkhDF6Jn8U3iBC7N1Vb;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__142_002D0
	{
		public string _0024VB_0024Local_unique_name;

		internal static _Closure_0024__142_002D0 tePc5C6JQhSAOxQ4FJFn;

		public _Closure_0024__142_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal bool _Lambda_0024__0(cSTR_Point_Connectivity x)
		{
			return Operators.CompareString(x.unique_name, _0024VB_0024Local_unique_name, TextCompare: false) == 0;
		}

		static _Closure_0024__142_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool BufA6K6Jpx1s1pGgDOuq()
		{
			return tePc5C6JQhSAOxQ4FJFn == null;
		}

		internal static _Closure_0024__142_002D0 X2sbxf6JIFykPGIXO9Uc()
		{
			return tePc5C6JQhSAOxQ4FJFn;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__144_002D0
	{
		public string _0024VB_0024Local_label;

		internal static _Closure_0024__144_002D0 VLUMn56JsGWOf9yvj97Q;

		public _Closure_0024__144_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal bool _Lambda_0024__0(cSTR_Story x)
		{
			return Operators.CompareString(x.label, _0024VB_0024Local_label, TextCompare: false) == 0;
		}

		static _Closure_0024__144_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool HJJRFw6JdSx5kAkuKbH0()
		{
			return VLUMn56JsGWOf9yvj97Q == null;
		}

		internal static _Closure_0024__144_002D0 jH6RIY6JxG64fgjSGxOJ()
		{
			return VLUMn56JsGWOf9yvj97Q;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__145_002D0
	{
		public string _0024VB_0024Local_label;

		internal static _Closure_0024__145_002D0 i1t4ff6JbVOrLBF0uXuy;

		public _Closure_0024__145_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal bool _Lambda_0024__0(cSTR_Story x)
		{
			return Operators.CompareString(x.label, _0024VB_0024Local_label, TextCompare: false) == 0;
		}

		static _Closure_0024__145_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool y9O5rH6J2eSyojBCdAnZ()
		{
			return i1t4ff6JbVOrLBF0uXuy == null;
		}

		internal static _Closure_0024__145_002D0 kgRvui6J3INKO5AUjl5G()
		{
			return i1t4ff6JbVOrLBF0uXuy;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__146_002D0
	{
		public string _0024VB_0024Local_load_label;

		private static _Closure_0024__146_002D0 fqkBAt6JadRpSe5Oo2Rt;

		public _Closure_0024__146_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal bool _Lambda_0024__0(cSTR_LoadCase x)
		{
			return Operators.CompareString(x.label, _0024VB_0024Local_load_label, TextCompare: false) == 0;
		}

		static _Closure_0024__146_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool qXxynd6JCD3EspnoeUvA()
		{
			return fqkBAt6JadRpSe5Oo2Rt == null;
		}

		internal static _Closure_0024__146_002D0 oMOyRG6JGDqYEQtuqw4B()
		{
			return fqkBAt6JadRpSe5Oo2Rt;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__147_002D0
	{
		public string _0024VB_0024Local_load_label;

		private static _Closure_0024__147_002D0 ttviFN6JRqBQo53CXZwj;

		public _Closure_0024__147_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal bool _Lambda_0024__0(cSTR_LoadCombo x)
		{
			return Operators.CompareString(x.label, _0024VB_0024Local_load_label, TextCompare: false) == 0;
		}

		static _Closure_0024__147_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool pgOTcC6JLt4xqMKJDhR1()
		{
			return ttviFN6JRqBQo53CXZwj == null;
		}

		internal static _Closure_0024__147_002D0 RZXc5j6JSRHbPtfmxvjD()
		{
			return ttviFN6JRqBQo53CXZwj;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__148_002D0
	{
		public string _0024VB_0024Local_Section_label;

		internal static _Closure_0024__148_002D0 vsdGhY6JVamLWE9CHj0L;

		public _Closure_0024__148_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal bool _Lambda_0024__0(cSTR_FrameSection x)
		{
			return Operators.CompareString(x.label, _0024VB_0024Local_Section_label, TextCompare: false) == 0;
		}

		static _Closure_0024__148_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool fQ6Kek6JgTP9bRdRfLwb()
		{
			return vsdGhY6JVamLWE9CHj0L == null;
		}

		internal static _Closure_0024__148_002D0 GmE1qt6JjLeQeNwFUyIW()
		{
			return vsdGhY6JVamLWE9CHj0L;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__149_002D0
	{
		public string _0024VB_0024Local_Section_label;

		internal static _Closure_0024__149_002D0 KWILGF6JtwvTrNZADmWq;

		public _Closure_0024__149_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal bool _Lambda_0024__0(cSTR_AreaSection x)
		{
			return Operators.CompareString(x.label, _0024VB_0024Local_Section_label, TextCompare: false) == 0;
		}

		static _Closure_0024__149_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool evLiFQ6JhWijZfI63c9V()
		{
			return KWILGF6JtwvTrNZADmWq == null;
		}

		internal static _Closure_0024__149_002D0 j2mbfW6JX2XrCVcXLXK3()
		{
			return KWILGF6JtwvTrNZADmWq;
		}
	}

	public static KCS_DrawingObjectData Data_DrawingObject_v2;

	public static int SYS_DrawScale;

	public static KCS_DrawingObjectData3D Data_DrawingObject3D;

	public static string SYS_TEXT_Design_CODE_TCVN;

	public static string SYS_TEXT_Design_CODE_EC;

	public static string SYS_TEXT_Design_CODE_USA;

	public static string SYS_TEXT_MAT_Type_Concrete;

	public static string SYS_TEXT_MAT_Type_Rebar;

	public static string SYS_TEXT_MAT_Type_Steel;

	public static string SYS_TEXT_MAT_Type_Bolt;

	private static KCS_Database<cSTR_MAT_Unit> WvSWilmroO;

	private static string DSbWUFUE7H;

	private static string stringField_0613;

	public static STR_Construction_Info SYS_Construction_Info;

	public static STR_Design_Config SYS_Design_Config;

	public static KCS_Database<cSTR_LoadCase> Data_LoadCase;

	public static KCS_Database<cSTR_LoadCombo> Data_LoadCombo;

	public static KCS_Database<cSTR_Grid> Data_Grid;

	public static KCS_Database<cSTR_Point> Data_Point;

	public static KCS_Database<cSTR_Point_Connectivity> Data_Point_Connectivity;

	public static KCS_Database<cSTR_Support_Point> Data_Support_Point;

	public static KCS_Database<cSTR_Support_Force> Data_Support_Force;

	public static KCS_Database<cSTR_Story> Data_Story;

	public static KCS_Database<cSTR_Column> Data_Column;

	public static KCS_Database<cSTR_Column_Connectivity> Data_Column_Connectivity;

	public static KCS_Database<cSTR_Column_Line> Data_Column_Line;

	public static KCS_Database<cSTR_Column_Force> Data_Column_Force;

	public static KCS_Database<cSTR_FrameSection> Data_FrameSection;

	public static KCS_Database<cSTR_FrameAssignment> Data_FrameAssignment;

	public static KCS_Database<cSTR_AreaSection> Data_AreaSection;

	public static KCS_Database<cSTR_Area_Assignment> Data_AreaAssignment;

	public static KCS_Database<cSTR_Beam_Line> Data_Beam_Line;

	public static KCS_Database<cSTR_Beam_Connectivity> Data_Beam_Connectivity;

	public static KCS_Database<cSTR_Beam_Force> Data_Beam_Force;

	public static KCS_Database<cSTR_Slab_Connectivity> Data_Slab_Connectivity;

	public static KCS_Database<cSTR_Slab_Object> Data_Slab_Object;

	public static KCS_Database<cSTR_Wall_Connectivity> Data_Wall_Connectivity;

	public static KCS_Database<cSTR_Wall_Line> Data_Wall_Line;

	public const string SYS_TEXT_Support_Type_01_Pin = "Khớp";

	public const string SYS_TEXT_Support_Type_02_Fix = "Ngàm";

	private static readonly Dictionary<ENUM_BoTriThep_Column, string> dictionaryField_0614;

	internal static clsSYS_TYPE oXUqko6eCLaAYMAdA30o;

	static clsSYS_TYPE()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		Data_DrawingObject_v2 = new KCS_DrawingObjectData();
		SYS_DrawScale = 50;
		Data_DrawingObject3D = new KCS_DrawingObjectData3D();
		SYS_TEXT_Design_CODE_TCVN = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26946);
		SYS_TEXT_Design_CODE_EC = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26978);
		SYS_TEXT_Design_CODE_USA = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27016);
		SYS_TEXT_MAT_Type_Concrete = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27048);
		SYS_TEXT_MAT_Type_Rebar = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27068);
		SYS_TEXT_MAT_Type_Steel = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27082);
		SYS_TEXT_MAT_Type_Bolt = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27096);
		WvSWilmroO = new KCS_Database<cSTR_MAT_Unit>();
		DSbWUFUE7H = clsSYS_VAR.SYS_Path_COM_vStructure + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27108);
		stringField_0613 = clsSYS_VAR.SYS_Path_COM_vStructure + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27134);
		Data_LoadCase = new KCS_Database<cSTR_LoadCase>();
		Data_LoadCombo = new KCS_Database<cSTR_LoadCombo>();
		Data_Grid = new KCS_Database<cSTR_Grid>();
		Data_Point = new KCS_Database<cSTR_Point>();
		Data_Point_Connectivity = new KCS_Database<cSTR_Point_Connectivity>();
		Data_Support_Point = new KCS_Database<cSTR_Support_Point>();
		Data_Support_Force = new KCS_Database<cSTR_Support_Force>();
		Data_Story = new KCS_Database<cSTR_Story>();
		Data_Column = new KCS_Database<cSTR_Column>();
		Data_Column_Connectivity = new KCS_Database<cSTR_Column_Connectivity>();
		Data_Column_Line = new KCS_Database<cSTR_Column_Line>();
		Data_Column_Force = new KCS_Database<cSTR_Column_Force>();
		Data_FrameSection = new KCS_Database<cSTR_FrameSection>();
		Data_FrameAssignment = new KCS_Database<cSTR_FrameAssignment>();
		Data_AreaSection = new KCS_Database<cSTR_AreaSection>();
		Data_AreaAssignment = new KCS_Database<cSTR_Area_Assignment>();
		Data_Beam_Line = new KCS_Database<cSTR_Beam_Line>();
		Data_Beam_Connectivity = new KCS_Database<cSTR_Beam_Connectivity>();
		Data_Beam_Force = new KCS_Database<cSTR_Beam_Force>();
		Data_Slab_Connectivity = new KCS_Database<cSTR_Slab_Connectivity>();
		Data_Slab_Object = new KCS_Database<cSTR_Slab_Object>();
		Data_Wall_Connectivity = new KCS_Database<cSTR_Wall_Connectivity>();
		Data_Wall_Line = new KCS_Database<cSTR_Wall_Line>();
		dictionaryField_0614 = new Dictionary<ENUM_BoTriThep_Column, string>
		{
			{
				ENUM_BoTriThep_Column.DEU,
				LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27176)
			},
			{
				ENUM_BoTriThep_Column.TAP_TRUNG_THEO_PHUONG_T2,
				LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27200)
			},
			{
				ENUM_BoTriThep_Column.TAP_TRUNG_THEO_PHUONG_T3,
				LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27252)
			}
		};
	}

	public clsSYS_TYPE()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	private static string generatedMethod_0615(KCS_DrawingObjectLayer P_0)
	{
		string result = clsSYS_VAR.SYS_L_AXIS;
		switch (P_0)
		{
		case KCS_DrawingObjectLayer.AXIS:
			result = clsSYS_VAR.SYS_L_AXIS;
			break;
		case KCS_DrawingObjectLayer.AXIS_CIRCLE:
			result = clsSYS_VAR.SYS_L_AXIS_CIRCLE;
			break;
		case KCS_DrawingObjectLayer.AXIS_LABEL:
			result = clsSYS_VAR.SYS_L_AXIS_LABEL;
			break;
		case KCS_DrawingObjectLayer.BEAM:
			result = clsSYS_VAR.SYS_L_BEAM;
			break;
		case KCS_DrawingObjectLayer.BORDER:
			result = clsSYS_VAR.SYS_L_BORDER;
			break;
		case KCS_DrawingObjectLayer.CHI:
			result = clsSYS_VAR.SYS_L_CHI;
			break;
		case KCS_DrawingObjectLayer.DIM:
			result = clsSYS_VAR.SYS_L_DIM;
			break;
		case KCS_DrawingObjectLayer.HATCH:
			result = clsSYS_VAR.SYS_L_HATCH;
			break;
		case KCS_DrawingObjectLayer.HATCH_COLUMN:
			result = clsSYS_VAR.SYS_L_HATCH_COLUMN;
			break;
		case KCS_DrawingObjectLayer.HATCH_PILE:
			result = clsSYS_VAR.SYS_L_HATCH_PILE;
			break;
		case KCS_DrawingObjectLayer.HIDDEN:
			result = clsSYS_VAR.SYS_L_HIDDEN;
			break;
		case KCS_DrawingObjectLayer.KHONG_IN:
			result = clsSYS_VAR.SYS_L_KHONG_IN;
			break;
		case KCS_DrawingObjectLayer.SSD:
			result = clsSYS_VAR.SYS_L_SSD;
			break;
		case KCS_DrawingObjectLayer.SSD_HIDDEN:
			result = clsSYS_VAR.SYS_L_SSD_HIDDEN;
			break;
		case KCS_DrawingObjectLayer.STEEL:
			result = clsSYS_VAR.SYS_L_STEEL;
			break;
		case KCS_DrawingObjectLayer.STEEL_HIDDEN:
			result = clsSYS_VAR.SYS_L_STEEL_HIDDEN;
			break;
		case KCS_DrawingObjectLayer.STIRRUP:
			result = clsSYS_VAR.SYS_L_STIRRUP;
			break;
		case KCS_DrawingObjectLayer.TEXT:
			result = clsSYS_VAR.SYS_L_TEXT;
			break;
		case KCS_DrawingObjectLayer.TEXT_TCK:
			result = clsSYS_VAR.SYS_L_TEXT_TCK;
			break;
		case KCS_DrawingObjectLayer.TEXT_TMC:
			result = clsSYS_VAR.SYS_L_TEXT_TMC;
			break;
		}
		return result;
	}

	public static STR_XDATA_Univesal Create_XDATA_for_Axis(int id, string label, int dir, int ordinate)
	{
		STR_XDATA_AXIS sTR_XDATA_AXIS = new STR_XDATA_AXIS
		{
			id = id,
			label = Conversions.ToString(id),
			ordinate = ordinate,
			dir = dir
		};
		return new STR_XDATA_Univesal
		{
			object_type = ENUM_ElementType.Truc,
			object_data = sTR_XDATA_AXIS.Get_to_String()
		};
	}

	public static ENUM_Shape Return_Shape_ID_by_Text(string Shape_Text)
	{
		if (Operators.CompareString(Shape_Text, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27304), TextCompare: false) == 0)
		{
			return ENUM_Shape.RECT;
		}
		if (Operators.CompareString(Shape_Text, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27334), TextCompare: false) == 0)
		{
			return ENUM_Shape.CIRCLE;
		}
		if (Operators.CompareString(Shape_Text, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27356), TextCompare: false) == 0)
		{
			return ENUM_Shape.I;
		}
		if (Operators.CompareString(Shape_Text, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27370), TextCompare: false) == 0)
		{
			return ENUM_Shape.C;
		}
		if (Operators.CompareString(Shape_Text, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27384), TextCompare: false) == 0)
		{
			return ENUM_Shape.Pile;
		}
		if (Operators.CompareString(Shape_Text, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27404), TextCompare: false) == 0)
		{
			return ENUM_Shape.Polygon;
		}
		ENUM_Shape result = default;
		return result;
	}

	public static string Return_Shape_Text_by_ID(ENUM_Shape Shape_ID)
	{
		string result = "";
		switch (Shape_ID)
		{
		case ENUM_Shape.RECT:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27304);
			break;
		case ENUM_Shape.CIRCLE:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27334);
			break;
		case ENUM_Shape.I:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27356);
			break;
		case ENUM_Shape.C:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27370);
			break;
		case ENUM_Shape.Pile:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27384);
			break;
		case ENUM_Shape.Polygon:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27404);
			break;
		}
		return result;
	}

	public static ENUM_Design_CODE Return_Design_CODE_ID_by_Label(string label)
	{
		ENUM_Design_CODE result = ENUM_Design_CODE.TCVN;
		if (Operators.CompareString(label, SYS_TEXT_Design_CODE_TCVN, TextCompare: false) != 0)
		{
			if (Operators.CompareString(label, SYS_TEXT_Design_CODE_EC, TextCompare: false) != 0)
			{
				if (Operators.CompareString(label, SYS_TEXT_Design_CODE_USA, TextCompare: false) == 0)
				{
					result = ENUM_Design_CODE.USA;
				}
			}
			else
			{
				result = ENUM_Design_CODE.EC;
			}
		}
		else
		{
			result = ENUM_Design_CODE.TCVN;
		}
		return result;
	}

	public static string Return_Design_CODE_Label_by_ID(ENUM_Design_CODE id)
	{
		string result = SYS_TEXT_Design_CODE_TCVN;
		switch (id)
		{
		case ENUM_Design_CODE.USA:
			result = SYS_TEXT_Design_CODE_USA;
			break;
		case ENUM_Design_CODE.EC:
			result = SYS_TEXT_Design_CODE_EC;
			break;
		case ENUM_Design_CODE.TCVN:
			result = SYS_TEXT_Design_CODE_TCVN;
			break;
		}
		return result;
	}

	public static ArrayList Get_DesignCODE_Array()
	{
		ArrayList arrayList = new ArrayList();
		arrayList.Add(SYS_TEXT_Design_CODE_TCVN);
		arrayList.Add(SYS_TEXT_Design_CODE_EC);
		arrayList.Add(SYS_TEXT_Design_CODE_USA);
		return arrayList;
	}

	public static ENUM_MAT_Type Return_MAT_Type_ID_by_Label(string label)
	{
		ENUM_MAT_Type result = ENUM_MAT_Type.Concrete;
		if (Operators.CompareString(label, SYS_TEXT_MAT_Type_Concrete, TextCompare: false) == 0)
		{
			result = ENUM_MAT_Type.Concrete;
		}
		else if (Operators.CompareString(label, SYS_TEXT_MAT_Type_Rebar, TextCompare: false) == 0)
		{
			result = ENUM_MAT_Type.Rebar;
		}
		else if (Operators.CompareString(label, SYS_TEXT_MAT_Type_Steel, TextCompare: false) == 0)
		{
			result = ENUM_MAT_Type.Steel;
		}
		else if (Operators.CompareString(label, SYS_TEXT_MAT_Type_Bolt, TextCompare: false) == 0)
		{
			result = ENUM_MAT_Type.Bolt;
		}
		return result;
	}

	public static string Return_MAT_Type_Label_by_ID(ENUM_MAT_Type id)
	{
		string result = SYS_TEXT_Design_CODE_TCVN;
		switch (id)
		{
		case ENUM_MAT_Type.Rebar:
			result = SYS_TEXT_MAT_Type_Rebar;
			break;
		case ENUM_MAT_Type.Concrete:
			result = SYS_TEXT_MAT_Type_Concrete;
			break;
		case ENUM_MAT_Type.Bolt:
			result = SYS_TEXT_MAT_Type_Bolt;
			break;
		case ENUM_MAT_Type.Steel:
			result = SYS_TEXT_MAT_Type_Steel;
			break;
		}
		return result;
	}

	public static ArrayList Get_MatType_Array()
	{
		ArrayList arrayList = new ArrayList();
		arrayList.Add(SYS_TEXT_MAT_Type_Concrete);
		arrayList.Add(SYS_TEXT_MAT_Type_Rebar);
		arrayList.Add(SYS_TEXT_MAT_Type_Steel);
		arrayList.Add(SYS_TEXT_MAT_Type_Bolt);
		return arrayList;
	}

	private static void generatedMethod_0616()
	{
		WvSWilmroO.Clear();
		cSTR_MAT_Unit cSTR_MAT_Unit2 = new cSTR_MAT_Unit();
		cSTR_MAT_Unit cSTR_MAT_Unit3 = cSTR_MAT_Unit2;
		cSTR_MAT_Unit3.code_id = ENUM_Design_CODE.EC;
		cSTR_MAT_Unit3.type_id = ENUM_MAT_Type.Concrete;
		cSTR_MAT_Unit3.label = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27422);
		cSTR_MAT_Unit3.fck = 16m;
		cSTR_MAT_Unit3.fcu = 20m;
		cSTR_MAT_Unit3.E = 29000m;
		cSTR_MAT_Unit3.e_cu = 0.0035m;
		cSTR_MAT_Unit3 = null;
		WvSWilmroO.Add(cSTR_MAT_Unit2);
	}

	private static void generatedMethod_0617()
	{
		ArrayList arrayList = Helper_File.Load_File_Ex(DSbWUFUE7H, isWithMsg: false, stringField_0613);
		if (arrayList != null)
		{
			WvSWilmroO.Clear();
			{
				foreach (object item2 in arrayList)
				{
					string xText = Conversions.ToString(item2);
					cSTR_MAT_Unit item = (cSTR_MAT_Unit)clsKCS_DATA_Tag_v2.DataTag_String_to_Class<cSTR_MAT_Unit>(xText);
					WvSWilmroO.Add(item);
				}
				return;
			}
		}
		generatedMethod_0616();
	}

	private static void h9ZWXLnelt()
	{
		ArrayList arrayList = new ArrayList();
		foreach (cSTR_MAT_Unit item in WvSWilmroO)
		{
			arrayList.Add(clsKCS_DATA_Tag_v2.DataTag_Class_to_String(item));
		}
		Helper_File.Save_File_Ex(DSbWUFUE7H, arrayList);
	}

	public ENUM_Support_Type Return_Support_Type_ID_by_Text(string xText)
	{
		if (Operators.CompareString(xText, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27438), TextCompare: false) != 0)
		{
			if (Operators.CompareString(xText, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27450), TextCompare: false) == 0)
			{
				return ENUM_Support_Type.Fix;
			}
			int result = default;
			return (ENUM_Support_Type)result;
		}
		return ENUM_Support_Type.Pin;
	}

	public string Return_Support_Type_Text_by_ID(string xID)
	{
		string result = "";
		if (Operators.CompareString(xID, Conversions.ToString(1), TextCompare: false) == 0)
		{
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27438);
		}
		else if (Operators.CompareString(xID, Conversions.ToString(2), TextCompare: false) == 0)
		{
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27450);
		}
		return result;
	}

	public ENUM_BoTriThep_Column Return_BotrithepCot_ID_by_Text(string xText)
	{
		_Closure_0024__130_002D0 CS_0024_003C_003E8__locals2 = new _Closure_0024__130_002D0();
		CS_0024_003C_003E8__locals2._0024VB_0024Local_xText = xText;
		return dictionaryField_0614.FirstOrDefault([SpecialName] (KeyValuePair<ENUM_BoTriThep_Column, string> kvp) => Operators.CompareString(kvp.Value, CS_0024_003C_003E8__locals2._0024VB_0024Local_xText, TextCompare: false) == 0).Key;
	}

	public string Return_BotrithepCot_Text_by_ID(ENUM_BoTriThep_Column xID)
	{
		if (!dictionaryField_0614.ContainsKey(xID))
		{
			return "";
		}
		return dictionaryField_0614[xID];
	}

	public static decimal Get_Grid_Coor_by_ID(int id)
	{
		return Data_Grid.Select_by_ID(id)?.ordinate ?? 0m;
	}

	public static string Get_Grid_Label_by_ID(int id)
	{
		cSTR_Grid cSTR_Grid2 = Data_Grid.Select_by_ID(id);
		if (cSTR_Grid2 != null)
		{
			return cSTR_Grid2.label;
		}
		return "";
	}

	public static int Get_Grid_ID_by_Label(string label)
	{
		_Closure_0024__135_002D0 CS_0024_003C_003E8__locals2 = new _Closure_0024__135_002D0();
		CS_0024_003C_003E8__locals2._0024VB_0024Local_label = label;
		return Data_Grid.Where([SpecialName] (cSTR_Grid x) => Operators.CompareString(x.label, CS_0024_003C_003E8__locals2._0024VB_0024Local_label, TextCompare: false) == 0).FirstOrDefault()?.id ?? 0;
	}

	public static int Get_Grid_NextID(int id)
	{
		_Closure_0024__136_002D0 CS_0024_003C_003E8__locals8 = new _Closure_0024__136_002D0();
		CS_0024_003C_003E8__locals8._0024VB_0024Local_xobject = Data_Grid.Select_by_ID(id);
		string text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27462) + Conversions.ToString((int)CS_0024_003C_003E8__locals8._0024VB_0024Local_xobject.dir);
		text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27474) + Conversions.ToString(CS_0024_003C_003E8__locals8._0024VB_0024Local_xobject.ordinate);
		CS_0024_003C_003E8__locals8._0024VB_0024Local_xobject = (from x in Data_Grid
			where (x.dir == CS_0024_003C_003E8__locals8._0024VB_0024Local_xobject.dir) & (decimal.Compare(x.ordinate, CS_0024_003C_003E8__locals8._0024VB_0024Local_xobject.ordinate) > 0)
			orderby x.ordinate
			select x).FirstOrDefault();
		if (CS_0024_003C_003E8__locals8._0024VB_0024Local_xobject != null)
		{
			return CS_0024_003C_003E8__locals8._0024VB_0024Local_xobject.id;
		}
		return 0;
	}

	public static ArrayList Get_Grid_Label_Array(ENUM_Direction dir, int ordinate = -99999999)
	{
		_Closure_0024__137_002D0 CS_0024_003C_003E8__locals4 = new _Closure_0024__137_002D0();
		CS_0024_003C_003E8__locals4._0024VB_0024Local_dir = dir;
		CS_0024_003C_003E8__locals4._0024VB_0024Local_ordinate = ordinate;
		return GeneratedType_0100.Mm5YekFs4P(Data_Grid.GetArrayOf([SpecialName] (cSTR_Grid x) => x.label, [SpecialName] (cSTR_Grid x) => (x.dir == CS_0024_003C_003E8__locals4._0024VB_0024Local_dir) & (decimal.Compare(x.ordinate, new decimal(CS_0024_003C_003E8__locals4._0024VB_0024Local_ordinate)) > 0) & (Operators.CompareString(x.label, "", TextCompare: false) != 0)));
	}

	public static KCS_DrawingObjectData Render_Grid(int draw_scale, bool isForSelect = false)
	{
		KCS_DrawingObjectData kCS_DrawingObjectData = new KCS_DrawingObjectData();
		Helper_KCSConfig.File_Load_KCS_Config();
		decimal num = new decimal(Helper_KCSConfig.Get_DimFoot(draw_scale));
		decimal d = new decimal(Helper_KCSConfig.Get_DimExt(draw_scale));
		decimal num2 = Helper_KCSConfig.Get_TextHeight(draw_scale);
		List<cSTR_Grid> list = (from cSTR_Grid6 in Data_Grid
			where cSTR_Grid6.dir == ENUM_Direction.X
			orderby cSTR_Grid6.ordinate
			select cSTR_Grid6).ToList();
		checked
		{
			decimal ordinate = default;
			decimal ordinate2 = default;
			if (list.Count > 0)
			{
				cSTR_Grid cSTR_Grid2 = list[0];
				cSTR_Grid cSTR_Grid3 = list[list.Count - 1];
				ordinate = cSTR_Grid2.ordinate;
				ordinate2 = cSTR_Grid3.ordinate;
			}
			list = (from cSTR_Grid6 in Data_Grid
				where cSTR_Grid6.dir == ENUM_Direction.Y
				orderby cSTR_Grid6.ordinate
				select cSTR_Grid6).ToList();
			decimal ordinate3 = default;
			decimal ordinate4 = default;
			if (list.Count > 0)
			{
				cSTR_Grid cSTR_Grid4 = list[0];
				cSTR_Grid cSTR_Grid5 = list[list.Count - 1];
				ordinate3 = cSTR_Grid4.ordinate;
				ordinate4 = cSTR_Grid5.ordinate;
			}
			int value = Helper_KCSConfig.Get_BorderGap(draw_scale);
			ordinate = decimal.Subtract(ordinate, new decimal(value));
			ordinate2 = decimal.Add(ordinate2, new decimal(value));
			ordinate3 = decimal.Subtract(ordinate3, new decimal(value));
			ordinate4 = decimal.Add(ordinate4, new decimal(value));
			decimal d2 = decimal.Multiply(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot, new decimal(draw_scale));
			decimal d3 = new decimal(1.5 * Convert.ToDouble(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot) * (double)draw_scale);
			kCS_DrawingObjectData.Add_Rectangule(ordinate, ordinate3, ordinate2, ordinate4, KCS_DrawingObjectLayer.KHONG_IN);
			kCS_DrawingObjectData.Add_Rectangule(decimal.Subtract(ordinate, d2), decimal.Subtract(ordinate3, d2), decimal.Add(ordinate2, d2), decimal.Add(ordinate4, d2), KCS_DrawingObjectLayer.KHONG_IN);
			kCS_DrawingObjectData.Add_Rectangule(decimal.Subtract(ordinate, decimal.Multiply(2m, d2)), decimal.Subtract(ordinate3, decimal.Multiply(2m, d2)), decimal.Add(ordinate2, decimal.Multiply(2m, d2)), decimal.Add(ordinate4, decimal.Multiply(2m, d2)), KCS_DrawingObjectLayer.KHONG_IN);
			kCS_DrawingObjectData.Add_Rectangule(decimal.Subtract(decimal.Subtract(ordinate, decimal.Multiply(2m, d2)), d3), decimal.Subtract(decimal.Subtract(ordinate3, decimal.Multiply(2m, d2)), d3), decimal.Add(decimal.Add(ordinate2, decimal.Multiply(2m, d2)), d3), decimal.Add(decimal.Add(ordinate4, decimal.Multiply(2m, d2)), d3), KCS_DrawingObjectLayer.KHONG_IN);
			list = (from cSTR_Grid6 in Data_Grid
				where cSTR_Grid6.dir == ENUM_Direction.X
				orderby cSTR_Grid6.ordinate
				select cSTR_Grid6).ToList();
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			foreach (cSTR_Grid item in list)
			{
				decimal ordinate5 = item.ordinate;
				decimal y = ordinate3;
				decimal y2 = ordinate4;
				string label = item.label;
				if (item.cut_leftbottom_ishave)
				{
					y = Get_Grid_Coor_by_ID(item.cut_leftbottom_cutat);
				}
				else
				{
					arrayList2.Add(ordinate5);
					if (Operators.CompareString(label, "", TextCompare: false) != 0)
					{
						generatedMethod_0618(ref kCS_DrawingObjectData, ordinate5, decimal.Subtract(decimal.Subtract(decimal.Subtract(ordinate3, decimal.Multiply(2m, num)), d), decimal.Multiply(2m, num2)), item.label, 0m, new decimal(Convert.ToDouble(decimal.Multiply(num2, 4m)) / 2.5), decimal.Multiply(2m, num2));
						decimal num3 = decimal.Subtract(ordinate3, decimal.Multiply(2m, num));
						kCS_DrawingObjectData.Add_Line(ordinate5, num3, ordinate5, decimal.Subtract(num3, d), KCS_DrawingObjectLayer.AXIS_CIRCLE);
					}
				}
				if (!item.cut_righttop_ishave)
				{
					arrayList.Add(ordinate5);
					if (Operators.CompareString(label, "", TextCompare: false) != 0)
					{
						generatedMethod_0618(ref kCS_DrawingObjectData, ordinate5, decimal.Add(decimal.Add(decimal.Add(ordinate4, decimal.Multiply(2m, num)), d), decimal.Multiply(2m, num2)), item.label, 0m, new decimal(Convert.ToDouble(decimal.Multiply(num2, 4m)) / 2.5), decimal.Multiply(2m, num2));
						decimal num4 = decimal.Add(ordinate4, decimal.Multiply(2m, num));
						kCS_DrawingObjectData.Add_Line(ordinate5, num4, ordinate5, decimal.Add(num4, d), KCS_DrawingObjectLayer.AXIS_CIRCLE);
					}
				}
				else
				{
					y2 = Get_Grid_Coor_by_ID(item.cut_righttop_cutat);
				}
				STR_XDATA_Object sTR_XDATA_Object = new STR_XDATA_Object
				{
					object_type = ENUM_ElementType.Truc,
					object_data = clsFunc_JSON.JSON_Convert_Class_to_JSON(item)
				};
				STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = new STR_DrawingObject_IndentifyData
				{
					object_id = item.id,
					object_type = ENUM_ElementType.Truc
				};
				if (!isForSelect)
				{
					kCS_DrawingObjectData.Add_Line(ordinate5, y, ordinate5, y2, KCS_DrawingObjectLayer.AXIS, sTR_XDATA_Object.Get_to_String());
				}
				else
				{
					kCS_DrawingObjectData.Add_Line(ordinate5, y, ordinate5, y2, KCS_DrawingObjectLayer.AXIS, sTR_XDATA_Object.Get_to_String(), sTR_DrawingObject_IndentifyData.Get_to_String(), is_ForSelectObject: true);
				}
			}
			if (arrayList2.Count > 2)
			{
				int num5 = arrayList2.Count - 1;
				for (int num6 = 1; num6 <= num5; num6++)
				{
					decimal x = Conversions.ToDecimal(arrayList2[num6 - 1]);
					decimal x2 = Conversions.ToDecimal(arrayList2[num6]);
					kCS_DrawingObjectData.Add_DIM(x, ordinate3, x2, ordinate3, num, clsSYS_VAR.KCS_SideValue.BottomRight, draw_scale);
				}
			}
			if (arrayList2.Count > 1)
			{
				decimal x3 = Conversions.ToDecimal(arrayList2[0]);
				decimal x4 = Conversions.ToDecimal(arrayList2[arrayList2.Count - 1]);
				kCS_DrawingObjectData.Add_DIM(x3, ordinate3, x4, ordinate3, decimal.Multiply(num, 2m), clsSYS_VAR.KCS_SideValue.BottomRight, draw_scale);
			}
			if (arrayList.Count > 2)
			{
				int num7 = arrayList.Count - 1;
				for (int num8 = 1; num8 <= num7; num8++)
				{
					decimal x5 = Conversions.ToDecimal(arrayList[num8 - 1]);
					decimal x6 = Conversions.ToDecimal(arrayList[num8]);
					kCS_DrawingObjectData.Add_DIM(x5, ordinate4, x6, ordinate4, num, clsSYS_VAR.KCS_SideValue.TopLeft, draw_scale);
				}
			}
			if (arrayList.Count > 1)
			{
				decimal x7 = Conversions.ToDecimal(arrayList[0]);
				decimal x8 = Conversions.ToDecimal(arrayList[arrayList.Count - 1]);
				kCS_DrawingObjectData.Add_DIM(x7, ordinate4, x8, ordinate4, decimal.Multiply(num, 2m), clsSYS_VAR.KCS_SideValue.TopLeft, draw_scale);
			}
			ArrayList arrayList3 = new ArrayList();
			ArrayList arrayList4 = new ArrayList();
			list = (from cSTR_Grid6 in Data_Grid
				where cSTR_Grid6.dir == ENUM_Direction.Y
				orderby cSTR_Grid6.ordinate
				select cSTR_Grid6).ToList();
			foreach (cSTR_Grid item2 in list)
			{
				decimal x9 = ordinate;
				decimal x10 = ordinate2;
				decimal ordinate6 = item2.ordinate;
				string label2 = item2.label;
				if (item2.cut_leftbottom_ishave)
				{
					x9 = Get_Grid_Coor_by_ID(item2.cut_leftbottom_cutat);
				}
				else
				{
					arrayList3.Add(ordinate6);
					if (Operators.CompareString(label2, "", TextCompare: false) != 0)
					{
						generatedMethod_0618(ref kCS_DrawingObjectData, decimal.Subtract(decimal.Subtract(decimal.Subtract(ordinate, decimal.Multiply(2m, num)), d), decimal.Multiply(2m, num2)), ordinate6, item2.label, 0m, new decimal(Convert.ToDouble(decimal.Multiply(num2, 4m)) / 2.5), decimal.Multiply(2m, num2));
						decimal num9 = decimal.Subtract(ordinate, decimal.Multiply(2m, num));
						kCS_DrawingObjectData.Add_Line(num9, ordinate6, decimal.Subtract(num9, d), ordinate6, KCS_DrawingObjectLayer.AXIS_CIRCLE);
					}
				}
				if (!item2.cut_righttop_ishave)
				{
					arrayList4.Add(ordinate6);
					if (Operators.CompareString(label2, "", TextCompare: false) != 0)
					{
						generatedMethod_0618(ref kCS_DrawingObjectData, decimal.Add(decimal.Add(decimal.Add(ordinate2, decimal.Multiply(2m, num)), d), decimal.Multiply(2m, num2)), ordinate6, item2.label, 0m, new decimal(Convert.ToDouble(decimal.Multiply(num2, 4m)) / 2.5), decimal.Multiply(2m, num2));
						decimal num10 = decimal.Add(ordinate2, decimal.Multiply(2m, num));
						kCS_DrawingObjectData.Add_Line(num10, ordinate6, decimal.Add(num10, d), ordinate6, KCS_DrawingObjectLayer.AXIS_CIRCLE);
					}
				}
				else
				{
					x10 = Get_Grid_Coor_by_ID(item2.cut_righttop_cutat);
				}
				STR_XDATA_Object sTR_XDATA_Object2 = new STR_XDATA_Object
				{
					object_type = ENUM_ElementType.Truc,
					object_data = clsFunc_JSON.JSON_Convert_Class_to_JSON(item2)
				};
				STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData2 = new STR_DrawingObject_IndentifyData
				{
					object_id = item2.id,
					object_type = ENUM_ElementType.Truc
				};
				if (isForSelect)
				{
					kCS_DrawingObjectData.Add_Line(x9, ordinate6, x10, ordinate6, KCS_DrawingObjectLayer.AXIS, sTR_XDATA_Object2.Get_to_String(), sTR_DrawingObject_IndentifyData2.Get_to_String(), is_ForSelectObject: true);
				}
				else
				{
					kCS_DrawingObjectData.Add_Line(x9, ordinate6, x10, ordinate6, KCS_DrawingObjectLayer.AXIS, sTR_XDATA_Object2.Get_to_String());
				}
			}
			if (arrayList3.Count > 2)
			{
				int num11 = arrayList3.Count - 1;
				for (int num12 = 1; num12 <= num11; num12++)
				{
					decimal y3 = Conversions.ToDecimal(arrayList3[num12 - 1]);
					decimal y4 = Conversions.ToDecimal(arrayList3[num12]);
					kCS_DrawingObjectData.Add_DIM(ordinate, y3, ordinate, y4, num, clsSYS_VAR.KCS_SideValue.TopLeft, draw_scale);
				}
			}
			if (arrayList3.Count > 1)
			{
				decimal y5 = Conversions.ToDecimal(arrayList3[0]);
				decimal y6 = Conversions.ToDecimal(arrayList3[arrayList3.Count - 1]);
				kCS_DrawingObjectData.Add_DIM(ordinate, y5, ordinate, y6, decimal.Multiply(num, 2m), clsSYS_VAR.KCS_SideValue.TopLeft, draw_scale);
			}
			if (arrayList4.Count > 2)
			{
				int num13 = arrayList4.Count - 1;
				for (int num14 = 1; num14 <= num13; num14++)
				{
					decimal y7 = Conversions.ToDecimal(arrayList4[num14 - 1]);
					decimal y8 = Conversions.ToDecimal(arrayList4[num14]);
					kCS_DrawingObjectData.Add_DIM(ordinate2, y7, ordinate2, y8, num, clsSYS_VAR.KCS_SideValue.BottomRight, draw_scale);
				}
			}
			if (arrayList4.Count > 1)
			{
				decimal y9 = Conversions.ToDecimal(arrayList4[0]);
				decimal y10 = Conversions.ToDecimal(arrayList4[arrayList4.Count - 1]);
				kCS_DrawingObjectData.Add_DIM(ordinate2, y9, ordinate2, y10, decimal.Multiply(num, 2m), clsSYS_VAR.KCS_SideValue.BottomRight, draw_scale);
			}
			return kCS_DrawingObjectData;
		}
	}

	private static void generatedMethod_0618(ref KCS_DrawingObjectData P_0, decimal P_1, decimal P_2, object P_3, decimal P_4, decimal P_5, decimal P_6)
	{
		P_0.Add_Circle(P_1, P_2, P_6, KCS_DrawingObjectLayer.AXIS_CIRCLE);
		P_0.Add_Text(P_1, P_2, (string)P_3, P_5, P_4, KCS_TextAlignment.MiddleCenter, "", KCS_DrawingObjectLayer.AXIS_LABEL);
	}

	public static cSTR_Point Return_Point_Info_by_Label(string label)
	{
		_Closure_0024__140_002D0 CS_0024_003C_003E8__locals2 = new _Closure_0024__140_002D0();
		CS_0024_003C_003E8__locals2._0024VB_0024Local_label = label;
		return Data_Point.FirstOrDefault([SpecialName] (cSTR_Point x) => Operators.CompareString(x.label, CS_0024_003C_003E8__locals2._0024VB_0024Local_label, TextCompare: false) == 0);
	}

	public static cSTR_Point Return_Point_Info_by_UniqueName(string unique_name)
	{
		_Closure_0024__141_002D0 CS_0024_003C_003E8__locals2 = new _Closure_0024__141_002D0();
		CS_0024_003C_003E8__locals2._0024VB_0024Local_unique_name = unique_name;
		cSTR_Point_Connectivity cSTR_Point_Connectivity2 = Data_Point_Connectivity.FirstOrDefault([SpecialName] (cSTR_Point_Connectivity x) => Operators.CompareString(x.unique_name, CS_0024_003C_003E8__locals2._0024VB_0024Local_unique_name, TextCompare: false) == 0);
		if (cSTR_Point_Connectivity2 != null)
		{
			return Return_Point_Info_by_Label(cSTR_Point_Connectivity2.label);
		}
		return null;
	}

	public static string Return_Point_Label_by_UniqueName(string unique_name)
	{
		_Closure_0024__142_002D0 CS_0024_003C_003E8__locals2 = new _Closure_0024__142_002D0();
		CS_0024_003C_003E8__locals2._0024VB_0024Local_unique_name = unique_name;
		return Data_Point_Connectivity.FirstOrDefault([SpecialName] (cSTR_Point_Connectivity x) => Operators.CompareString(x.unique_name, CS_0024_003C_003E8__locals2._0024VB_0024Local_unique_name, TextCompare: false) == 0)?.label;
	}

	public static decimal Get_Story_Height_by_ID(int id)
	{
		return Data_Story.Select_by_ID(id)?.height ?? 0m;
	}

	public static decimal Get_Story_Height_by_Label(string label)
	{
		_Closure_0024__144_002D0 CS_0024_003C_003E8__locals2 = new _Closure_0024__144_002D0();
		CS_0024_003C_003E8__locals2._0024VB_0024Local_label = label;
		return Data_Story.Where([SpecialName] (cSTR_Story x) => Operators.CompareString(x.label, CS_0024_003C_003E8__locals2._0024VB_0024Local_label, TextCompare: false) == 0).FirstOrDefault()?.height ?? 0m;
	}

	public static cSTR_Story Return_Story_Info_by_Label(string label)
	{
		_Closure_0024__145_002D0 CS_0024_003C_003E8__locals2 = new _Closure_0024__145_002D0();
		CS_0024_003C_003E8__locals2._0024VB_0024Local_label = label;
		return Data_Story.FirstOrDefault([SpecialName] (cSTR_Story x) => Operators.CompareString(x.label, CS_0024_003C_003E8__locals2._0024VB_0024Local_label, TextCompare: false) == 0);
	}

	public static object Return_LoadCase_ID_by_Label(string load_label)
	{
		_Closure_0024__146_002D0 CS_0024_003C_003E8__locals2 = new _Closure_0024__146_002D0();
		CS_0024_003C_003E8__locals2._0024VB_0024Local_load_label = load_label;
		cSTR_LoadCase cSTR_LoadCase2 = Data_LoadCase.Where([SpecialName] (cSTR_LoadCase x) => Operators.CompareString(x.label, CS_0024_003C_003E8__locals2._0024VB_0024Local_load_label, TextCompare: false) == 0).FirstOrDefault();
		if (cSTR_LoadCase2 == null)
		{
			return 0;
		}
		return cSTR_LoadCase2.id;
	}

	public static object Return_LoadCombo_ID_by_Label(string load_label)
	{
		_Closure_0024__147_002D0 CS_0024_003C_003E8__locals2 = new _Closure_0024__147_002D0();
		CS_0024_003C_003E8__locals2._0024VB_0024Local_load_label = load_label;
		cSTR_LoadCombo cSTR_LoadCombo2 = Data_LoadCombo.Where([SpecialName] (cSTR_LoadCombo x) => Operators.CompareString(x.label, CS_0024_003C_003E8__locals2._0024VB_0024Local_load_label, TextCompare: false) == 0).FirstOrDefault();
		if (cSTR_LoadCombo2 == null)
		{
			return 0;
		}
		return cSTR_LoadCombo2.id;
	}

	public static cSTR_FrameSection Return_FrameSection_Info_by_Label(string Section_label)
	{
		_Closure_0024__148_002D0 CS_0024_003C_003E8__locals2 = new _Closure_0024__148_002D0();
		CS_0024_003C_003E8__locals2._0024VB_0024Local_Section_label = Section_label;
		return Data_FrameSection.FirstOrDefault([SpecialName] (cSTR_FrameSection x) => Operators.CompareString(x.label, CS_0024_003C_003E8__locals2._0024VB_0024Local_Section_label, TextCompare: false) == 0);
	}

	public static cSTR_AreaSection Return_AreaSection_Info_by_Label(string Section_label)
	{
		_Closure_0024__149_002D0 CS_0024_003C_003E8__locals2 = new _Closure_0024__149_002D0();
		CS_0024_003C_003E8__locals2._0024VB_0024Local_Section_label = Section_label;
		return Data_AreaSection.FirstOrDefault([SpecialName] (cSTR_AreaSection x) => Operators.CompareString(x.label, CS_0024_003C_003E8__locals2._0024VB_0024Local_Section_label, TextCompare: false) == 0);
	}

	public static cSTR_Point Get_Column_Location_by_ID(int column_id)
	{
		cSTR_Column cSTR_Column2 = Data_Column.Select_by_ID(column_id);
		return new cSTR_Point(cSTR_Column2.x, cSTR_Column2.y);
	}

	public static KCS_DrawingObjectData Render_Unit_Section_H(decimal H, decimal B, decimal Tw, decimal Tf, decimal Xo, decimal Yo, decimal Dx, decimal Dy, decimal anfa_radian)
	{
		KCS_DrawingObjectData kCS_DrawingObjectData = new KCS_DrawingObjectData();
		cSTR_Point po = new cSTR_Point(Xo, Yo);
		cSTR_Point cSTR_Point2 = new cSTR_Point(decimal.Divide(decimal.Negate(H), 2m), decimal.Divide(decimal.Negate(B), 2m));
		cSTR_Point2.Move(po);
		cSTR_Point2.Move(Dx, Dy);
		cSTR_Point2.Rotate(po, anfa_radian);
		cSTR_Point cSTR_Point3 = new cSTR_Point(decimal.Divide(decimal.Negate(H), 2m), decimal.Divide(B, 2m));
		cSTR_Point3.Move(po);
		cSTR_Point3.Move(Dx, Dy);
		cSTR_Point3.Rotate(po, anfa_radian);
		cSTR_Point cSTR_Point4 = new cSTR_Point(decimal.Add(decimal.Divide(decimal.Negate(H), 2m), Tf), decimal.Divide(B, 2m));
		cSTR_Point4.Move(po);
		cSTR_Point4.Move(Dx, Dy);
		cSTR_Point4.Rotate(po, anfa_radian);
		cSTR_Point cSTR_Point5 = new cSTR_Point(decimal.Add(decimal.Divide(decimal.Negate(H), 2m), Tf), decimal.Divide(decimal.Negate(B), 2m));
		cSTR_Point5.Move(po);
		cSTR_Point5.Move(Dx, Dy);
		cSTR_Point5.Rotate(po, anfa_radian);
		ArrayList arrayList = new ArrayList();
		arrayList.Add(cSTR_Point2);
		arrayList.Add(cSTR_Point3);
		arrayList.Add(cSTR_Point4);
		arrayList.Add(cSTR_Point5);
		arrayList.Add(cSTR_Point2);
		kCS_DrawingObjectData.Add_Polygon(arrayList, KCS_DrawingObjectLayer.HATCH);
		kCS_DrawingObjectData.Add_Polyline(arrayList, KCS_DrawingObjectLayer.SSD);
		cSTR_Point cSTR_Point6 = new cSTR_Point(decimal.Divide(H, 2m), decimal.Divide(decimal.Negate(B), 2m));
		cSTR_Point6.Move(po);
		cSTR_Point6.Move(Dx, Dy);
		cSTR_Point6.Rotate(po, anfa_radian);
		cSTR_Point cSTR_Point7 = new cSTR_Point(decimal.Divide(H, 2m), decimal.Divide(B, 2m));
		cSTR_Point7.Move(po);
		cSTR_Point7.Move(Dx, Dy);
		cSTR_Point7.Rotate(po, anfa_radian);
		cSTR_Point cSTR_Point8 = new cSTR_Point(decimal.Subtract(decimal.Divide(H, 2m), Tf), decimal.Divide(B, 2m));
		cSTR_Point8.Move(po);
		cSTR_Point8.Move(Dx, Dy);
		cSTR_Point8.Rotate(po, anfa_radian);
		cSTR_Point cSTR_Point9 = new cSTR_Point(decimal.Subtract(decimal.Divide(H, 2m), Tf), decimal.Divide(decimal.Negate(B), 2m));
		cSTR_Point9.Move(po);
		cSTR_Point9.Move(Dx, Dy);
		cSTR_Point9.Rotate(po, anfa_radian);
		ArrayList arrayList2 = new ArrayList();
		arrayList2.Add(cSTR_Point6);
		arrayList2.Add(cSTR_Point7);
		arrayList2.Add(cSTR_Point8);
		arrayList2.Add(cSTR_Point9);
		arrayList2.Add(cSTR_Point6);
		kCS_DrawingObjectData.Add_Polygon(arrayList2, KCS_DrawingObjectLayer.HATCH);
		kCS_DrawingObjectData.Add_Polyline(arrayList2, KCS_DrawingObjectLayer.SSD);
		cSTR_Point cSTR_Point10 = new cSTR_Point(decimal.Add(decimal.Divide(decimal.Negate(H), 2m), Tf), decimal.Divide(decimal.Negate(Tw), 2m));
		cSTR_Point10.Move(po);
		cSTR_Point10.Move(Dx, Dy);
		cSTR_Point10.Rotate(po, anfa_radian);
		cSTR_Point cSTR_Point11 = new cSTR_Point(decimal.Add(decimal.Divide(decimal.Negate(H), 2m), Tf), decimal.Divide(Tw, 2m));
		cSTR_Point11.Move(po);
		cSTR_Point11.Move(Dx, Dy);
		cSTR_Point11.Rotate(po, anfa_radian);
		cSTR_Point cSTR_Point12 = new cSTR_Point(decimal.Subtract(decimal.Divide(H, 2m), Tf), decimal.Divide(Tw, 2m));
		cSTR_Point12.Move(po);
		cSTR_Point12.Move(Dx, Dy);
		cSTR_Point12.Rotate(po, anfa_radian);
		cSTR_Point cSTR_Point13 = new cSTR_Point(decimal.Subtract(decimal.Divide(H, 2m), Tf), decimal.Divide(decimal.Negate(Tw), 2m));
		cSTR_Point13.Move(po);
		cSTR_Point13.Move(Dx, Dy);
		cSTR_Point13.Rotate(po, anfa_radian);
		ArrayList arrayList3 = new ArrayList();
		arrayList3.Add(cSTR_Point10);
		arrayList3.Add(cSTR_Point11);
		arrayList3.Add(cSTR_Point12);
		arrayList3.Add(cSTR_Point13);
		arrayList3.Add(cSTR_Point10);
		kCS_DrawingObjectData.Add_Polygon(arrayList3, KCS_DrawingObjectLayer.HATCH);
		kCS_DrawingObjectData.Add_Polyline(arrayList3, KCS_DrawingObjectLayer.SSD);
		return kCS_DrawingObjectData;
	}

	public static KCS_DrawingObjectData Render_Unit_Dimention(decimal X1, decimal Y1, decimal X2, decimal Y2, decimal dim_foot, clsSYS_VAR.KCS_SideValue dim_sidevalue, int draw_scale, string dim_label = "")
	{
		KCS_DrawingObjectData kCS_DrawingObjectData = new KCS_DrawingObjectData();
		if (draw_scale == 0)
		{
			draw_scale = SYS_DrawScale;
		}
		decimal num = new decimal(Helper_KCSConfig.Get_DimExt(draw_scale));
		decimal delta = Helper_KCSConfig.Get_TextSpace(draw_scale);
		decimal text_height = Helper_KCSConfig.Get_TextHeight(draw_scale);
		cSTR_Point p = new cSTR_Point(X1, Y1);
		cSTR_Point cSTR_Point2 = new cSTR_Point(X2, Y2);
		cSTR_Line cSTR_Line2 = Helper_Math.Return_Offset_Line(p, cSTR_Point2, decimal.Multiply(dim_foot, new decimal((int)dim_sidevalue)));
		kCS_DrawingObjectData.Add_Line(cSTR_Line2, KCS_DrawingObjectLayer.DIM);
		cSTR_Point p2 = Helper_Math.Return_Point_In_Line(p, cSTR_Line2.Get_P1(), decimal.Add(dim_foot, num));
		cSTR_Point p3 = Helper_Math.Return_Point_In_Line(cSTR_Point2, cSTR_Line2.Get_P2(), decimal.Add(dim_foot, num));
		kCS_DrawingObjectData.Add_Line(p, p2, KCS_DrawingObjectLayer.DIM);
		kCS_DrawingObjectData.Add_Line(cSTR_Point2, p3, KCS_DrawingObjectLayer.DIM);
		decimal d = num;
		cSTR_Point p4 = new cSTR_Point(decimal.Add(cSTR_Line2.X1, d), cSTR_Line2.Y1);
		cSTR_Point p5 = Helper_Math.Return_Xoay_Diem(p4, cSTR_Line2.Get_P1(), new decimal(Convert.ToDouble(cSTR_Line2.Get_Anfa()) + Math.PI / 4.0));
		cSTR_Point p6 = Helper_Math.Return_Xoay_Diem(p4, cSTR_Line2.Get_P1(), new decimal(Convert.ToDouble(cSTR_Line2.Get_Anfa()) + 3.9269908169872414));
		kCS_DrawingObjectData.Add_Line(p5, p6, KCS_DrawingObjectLayer.DIM_STICK);
		cSTR_Point p7 = new cSTR_Point(decimal.Add(cSTR_Line2.X2, d), cSTR_Line2.Y2);
		cSTR_Point p8 = Helper_Math.Return_Xoay_Diem(p7, cSTR_Line2.Get_P2(), new decimal(Convert.ToDouble(cSTR_Line2.Get_Anfa()) + Math.PI / 4.0));
		cSTR_Point p9 = Helper_Math.Return_Xoay_Diem(p7, cSTR_Line2.Get_P2(), new decimal(Convert.ToDouble(cSTR_Line2.Get_Anfa()) + 3.9269908169872414));
		kCS_DrawingObjectData.Add_Line(p8, p9, KCS_DrawingObjectLayer.DIM_STICK);
		int num2 = Convert.ToInt32(Helper_Math.Return_Khoang_Cach(X1, Y1, X2, Y2));
		if (Operators.CompareString(dim_label, "", TextCompare: false) != 0)
		{
			num2 = Conversions.ToInteger(dim_label);
		}
		cSTR_Point midPoint = cSTR_Line2.Get_MidPoint();
		cSTR_Point cSTR_Point3 = Helper_Math.Return_Offset_Point(cSTR_Line2.Get_Anfa(), midPoint, delta);
		kCS_DrawingObjectData.Add_Text(cSTR_Point3.X, cSTR_Point3.Y, Conversions.ToString(num2), text_height, cSTR_Line2.Get_Anfa(), KCS_TextAlignment.BottomCenter);
		return kCS_DrawingObjectData;
	}

	internal static bool lDUmv56eGQHRrCvhHaNU()
	{
		return oXUqko6eCLaAYMAdA30o == null;
	}

	internal static clsSYS_TYPE hafBPX6eRqDdUKCPquD6()
	{
		return oXUqko6eCLaAYMAdA30o;
	}
}
