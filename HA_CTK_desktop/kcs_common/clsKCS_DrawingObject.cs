using System;
using System.Collections;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using XnDi3xYg1n66ap1DkkU;

namespace kcs_common;

public class clsKCS_DrawingObject
{
	public class clsKCS_DrawingObjectData
	{
		public clsKCS_Database xTable;

		internal static clsKCS_DrawingObjectData whwsuy6fPMGMhC9kjbEe;

		public clsKCS_DrawingObjectData()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			xTable = new clsKCS_Database(typeof(clsSYS_TYPE.cSTR_DrawingObject));
		}

		public void Clear()
		{
			xTable.Clear();
		}

		public ArrayList Select_All()
		{
			return xTable.Select_All();
		}

		public object Select_by_ID(int ID)
		{
			return xTable.Select_by_ID(ID);
		}

		public ArrayList Select_Row(string xQuery, string order_by = "")
		{
			return xTable.Select_Row(xQuery, order_by);
		}

		public object Select_Row_First(string xQuery, string order_by = "")
		{
			return xTable.Select_Row_First(xQuery, order_by);
		}

		public int Count()
		{
			return xTable.RowCount();
		}

		public void Add_Row(clsSYS_TYPE.cSTR_DrawingObject xobject)
		{
			xTable.Add_Row(xobject);
		}

		public void Delete_Row(clsSYS_TYPE.cSTR_DrawingObject xobject)
		{
			xTable.Delete_by_ID(xobject.id);
		}

		public void Add_ARC(decimal X, decimal Y, decimal R, decimal startAngle, decimal endAngle, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string XDATA_String = "", string indentify_data = "", bool is_ForSelectObject = false)
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.ARC;
			cSTR_DrawingObject2.layer = xlayer;
			cSTR_DrawingObject2.x1 = X;
			cSTR_DrawingObject2.y1 = Y;
			cSTR_DrawingObject2.r = R;
			cSTR_DrawingObject2.startAngle = startAngle;
			cSTR_DrawingObject2.endAngle = endAngle;
			cSTR_DrawingObject2.xdata = XDATA_String;
			cSTR_DrawingObject2.is_ForSelectObject = is_ForSelectObject;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject2.indentify_data = indentify_data;
				cSTR_DrawingObject2.order_id = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_Line(decimal X1, decimal Y1, decimal X2, decimal Y2, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string XDATA_String = "", string indentify_data = "", bool is_ForSelectObject = false)
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Line;
			cSTR_DrawingObject2.layer = xlayer;
			cSTR_DrawingObject2.x1 = X1;
			cSTR_DrawingObject2.y1 = Y1;
			cSTR_DrawingObject2.x2 = X2;
			cSTR_DrawingObject2.y2 = Y2;
			cSTR_DrawingObject2.xdata = XDATA_String;
			cSTR_DrawingObject2.is_ForSelectObject = is_ForSelectObject;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject2.indentify_data = indentify_data;
				cSTR_DrawingObject2.order_id = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_Line(clsSYS_TYPE.cSTR_Point P1, clsSYS_TYPE.cSTR_Point P2, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string XDATA_String = "", string indentify_data = "", bool is_ForSelectObject = false)
		{
			Add_Line(P1.X, P1.Y, P2.X, P2.Y, xlayer, XDATA_String, indentify_data, is_ForSelectObject);
		}

		public void Add_Line(clsSYS_TYPE.cSTR_Line xLine, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string XDATA_String = "", string indentify_data = "", bool is_ForSelectObject = false)
		{
			Add_Line(xLine.Get_P1(), xLine.Get_P2(), xlayer, XDATA_String, indentify_data, is_ForSelectObject);
		}

		public void Add_Rectangule(decimal X1, decimal Y1, decimal X2, decimal Y2, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string XDATA_String = "", string indentify_data = "")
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

		public void Add_FillRectangule(decimal X1, decimal Y1, decimal X2, decimal Y2, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string indentify_data = "", bool is_ForSelectObject = false)
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Rectangule;
			cSTR_DrawingObject2.layer = xlayer;
			cSTR_DrawingObject2.x1 = X1;
			cSTR_DrawingObject2.y1 = Y1;
			cSTR_DrawingObject2.x2 = X2;
			cSTR_DrawingObject2.y2 = Y2;
			cSTR_DrawingObject2.is_ForSelectObject = is_ForSelectObject;
			cSTR_DrawingObject2.is_filled = true;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject2.indentify_data = indentify_data;
				cSTR_DrawingObject2.order_id = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_Circle(decimal X, decimal Y, decimal R, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string XDATA_String = "", string indentify_data = "")
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Circle;
			cSTR_DrawingObject2.layer = xlayer;
			cSTR_DrawingObject2.x1 = X;
			cSTR_DrawingObject2.y1 = Y;
			cSTR_DrawingObject2.r = R;
			cSTR_DrawingObject2.xdata = XDATA_String;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject2.indentify_data = indentify_data;
				cSTR_DrawingObject2.order_id = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_FillCircle(decimal X, decimal Y, decimal R, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string indentify_data = "", bool is_ForSelectObject = false)
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Circle;
			cSTR_DrawingObject2.layer = xlayer;
			cSTR_DrawingObject2.x1 = X;
			cSTR_DrawingObject2.y1 = Y;
			cSTR_DrawingObject2.r = R;
			cSTR_DrawingObject2.is_filled = true;
			cSTR_DrawingObject2.is_ForSelectObject = is_ForSelectObject;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject2.indentify_data = indentify_data;
				cSTR_DrawingObject2.order_id = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_Polyline(ArrayList point_array, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string XDATA_String = "", string indentify_data = "")
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Polyline;
			cSTR_DrawingObject2.layer = xlayer;
			cSTR_DrawingObject2.coors = c3hN5mYVF6imYj6Ma66.gSpY1JiAeI(point_array);
			cSTR_DrawingObject2.xdata = XDATA_String;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject2.indentify_data = indentify_data;
				cSTR_DrawingObject2.order_id = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_Polygon(ArrayList point_array, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string indentify_data = "", bool is_ForSelectObject = false)
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Polygon;
			cSTR_DrawingObject2.layer = xlayer;
			cSTR_DrawingObject2.coors = c3hN5mYVF6imYj6Ma66.gSpY1JiAeI(point_array);
			cSTR_DrawingObject2.is_filled = true;
			cSTR_DrawingObject2.is_ForSelectObject = is_ForSelectObject;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject2.indentify_data = indentify_data;
				cSTR_DrawingObject2.order_id = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_Leader(ArrayList point_array, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, clsSYS_TYPE.KCS_LeaderHeadType LeaderHearType, int draw_scale, string indentify_data = "")
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Leader;
			cSTR_DrawingObject2.layer = xlayer;
			cSTR_DrawingObject2.coors = c3hN5mYVF6imYj6Ma66.gSpY1JiAeI(point_array);
			cSTR_DrawingObject2.leader_head_type = LeaderHearType;
			cSTR_DrawingObject2.draw_scale = new decimal(draw_scale);
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject2.indentify_data = indentify_data;
				cSTR_DrawingObject2.order_id = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_RegionForSelect(ArrayList point_array, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string indentify_data = "")
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.RegionForSelect;
			cSTR_DrawingObject2.layer = xlayer;
			cSTR_DrawingObject2.coors = c3hN5mYVF6imYj6Ma66.gSpY1JiAeI(point_array);
			cSTR_DrawingObject2.is_filled = true;
			cSTR_DrawingObject2.is_ForSelectObject = true;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject2.indentify_data = indentify_data;
				cSTR_DrawingObject2.order_id = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_DIM(decimal X1, decimal Y1, decimal X2, decimal Y2, decimal dim_foot, clsSYS_VAR.KCS_SideValue dim_sidevalue, int dim_scale, string dim_value = "")
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Dimension;
			cSTR_DrawingObject2.layer = clsSYS_TYPE.KCS_DrawingObjectLayer.DIM;
			cSTR_DrawingObject2.x1 = X1;
			cSTR_DrawingObject2.y1 = Y1;
			cSTR_DrawingObject2.x2 = X2;
			cSTR_DrawingObject2.y2 = Y2;
			cSTR_DrawingObject2.label = dim_value;
			cSTR_DrawingObject2.dim_foot = dim_foot;
			cSTR_DrawingObject2.draw_scale = new decimal(dim_scale);
			cSTR_DrawingObject2.dim_sidevalue = dim_sidevalue;
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_Text(decimal X, decimal Y, string text_content, decimal text_height, decimal text_rotation, clsSYS_TYPE.KCS_TextAlignment text_alignment, string XDATA_String = "", clsSYS_TYPE.KCS_DrawingObjectLayer xlayer = clsSYS_TYPE.KCS_DrawingObjectLayer.TEXT, string indentify_data = "")
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Text;
			cSTR_DrawingObject2.layer = xlayer;
			cSTR_DrawingObject2.label = text_content;
			cSTR_DrawingObject2.x1 = X;
			cSTR_DrawingObject2.y1 = Y;
			cSTR_DrawingObject2.text_height = text_height;
			cSTR_DrawingObject2.rotation = text_rotation;
			cSTR_DrawingObject2.text_alignment = text_alignment;
			cSTR_DrawingObject2.xdata = XDATA_String;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject2.indentify_data = indentify_data;
				cSTR_DrawingObject2.order_id = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_Hatch(ArrayList point_array, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string hatch_pattern, decimal hatch_scale, string indentify_data = "")
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Hatch;
			cSTR_DrawingObject2.label = hatch_pattern;
			cSTR_DrawingObject2.layer = xlayer;
			cSTR_DrawingObject2.coors = c3hN5mYVF6imYj6Ma66.gSpY1JiAeI(point_array);
			cSTR_DrawingObject2.draw_scale = hatch_scale;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject2.indentify_data = indentify_data;
				cSTR_DrawingObject2.order_id = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_Block(string blockname, decimal Xo, decimal Yo, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, decimal scale = 1m, decimal rotation = 0m, bool is_mirror = false)
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Block;
			cSTR_DrawingObject2.label = blockname;
			cSTR_DrawingObject2.x1 = Xo;
			cSTR_DrawingObject2.y1 = Yo;
			cSTR_DrawingObject2.layer = xlayer;
			cSTR_DrawingObject2.draw_scale = scale;
			cSTR_DrawingObject2.rotation = rotation;
			cSTR_DrawingObject2.other_option = is_mirror;
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_Bolt(decimal X1, decimal Y1, int Bolt_Diameter, decimal plate_thickness, decimal rotation, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer = clsSYS_TYPE.KCS_DrawingObjectLayer.SSD)
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Bolt;
			cSTR_DrawingObject2.x1 = X1;
			cSTR_DrawingObject2.y1 = Y1;
			cSTR_DrawingObject2.layer = xlayer;
			cSTR_DrawingObject2.rotation = rotation;
			cSTR_DrawingObject2.diameter = new decimal(Bolt_Diameter);
			cSTR_DrawingObject2.thickness = plate_thickness;
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_BreakLine(decimal X1, decimal Y1, decimal X2, decimal Y2, int draw_scale, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer, string indentify_data = "", bool is_ForSelectObject = false)
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.BreakLine;
			cSTR_DrawingObject2.layer = xlayer;
			cSTR_DrawingObject2.x1 = X1;
			cSTR_DrawingObject2.y1 = Y1;
			cSTR_DrawingObject2.x2 = X2;
			cSTR_DrawingObject2.y2 = Y2;
			cSTR_DrawingObject2.draw_scale = new decimal(draw_scale);
			cSTR_DrawingObject2.is_ForSelectObject = is_ForSelectObject;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject2.indentify_data = indentify_data;
				cSTR_DrawingObject2.order_id = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_Stick(decimal X, decimal Y, int draw_scale, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer = clsSYS_TYPE.KCS_DrawingObjectLayer.DIM_STICK)
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Stick;
			cSTR_DrawingObject2.layer = xlayer;
			cSTR_DrawingObject2.draw_scale = new decimal(draw_scale);
			cSTR_DrawingObject2.x1 = X;
			cSTR_DrawingObject2.y1 = Y;
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_SectionSymbol(decimal X1, decimal Y1, decimal X2, decimal Y2, string xlabel, int draw_scale)
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Section_Symbol;
			cSTR_DrawingObject2.label = xlabel;
			cSTR_DrawingObject2.draw_scale = new decimal(draw_scale);
			cSTR_DrawingObject2.x1 = X1;
			cSTR_DrawingObject2.y1 = Y1;
			cSTR_DrawingObject2.x2 = X2;
			cSTR_DrawingObject2.y2 = Y2;
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_LevelSymbol(decimal X1, decimal Y1, decimal level_inMet, int draw_scale, bool isRightSide = true)
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Level_Symbol;
			cSTR_DrawingObject2.label = Conversions.ToString(level_inMet);
			cSTR_DrawingObject2.draw_scale = new decimal(draw_scale);
			cSTR_DrawingObject2.x1 = X1;
			cSTR_DrawingObject2.y1 = Y1;
			cSTR_DrawingObject2.other_option = isRightSide;
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_RebarNode(decimal X, decimal Y, string XDATA_String = "", decimal draw_scale = 1m)
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Rebar_Node;
			cSTR_DrawingObject2.draw_scale = draw_scale;
			cSTR_DrawingObject2.x1 = X;
			cSTR_DrawingObject2.y1 = Y;
			cSTR_DrawingObject2.xdata = XDATA_String;
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_Rebar_Type1(ArrayList point_array, clsSYS_TYPE.KCS_DrawingObjectLayer xlayer = clsSYS_TYPE.KCS_DrawingObjectLayer.STEEL, string XDATA_String = "", string indentify_data = "")
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Rebar_Type1;
			cSTR_DrawingObject2.layer = xlayer;
			cSTR_DrawingObject2.coors = c3hN5mYVF6imYj6Ma66.gSpY1JiAeI(point_array);
			cSTR_DrawingObject2.xdata = XDATA_String;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject2.indentify_data = indentify_data;
				cSTR_DrawingObject2.order_id = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_RebarNotes_Type1(clsSYS_TYPE.STR_BAR_INFO xBarInfo, ArrayList point_array, int draw_scale, clsSYS_TYPE.KCS_LeaderHeadType LeaderHeadType = clsSYS_TYPE.KCS_LeaderHeadType.Stick, string XDATA_String = "", string indentify_data = "")
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.RebarNotes_Type1;
			cSTR_DrawingObject2.label = xBarInfo.Get_to_String();
			cSTR_DrawingObject2.coors = c3hN5mYVF6imYj6Ma66.gSpY1JiAeI(point_array);
			cSTR_DrawingObject2.draw_scale = new decimal(draw_scale);
			cSTR_DrawingObject2.leader_head_type = LeaderHeadType;
			cSTR_DrawingObject2.xdata = XDATA_String;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject2.indentify_data = indentify_data;
				cSTR_DrawingObject2.order_id = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_Stirrup_Round(decimal X1, decimal Y1, decimal X2, decimal Y2, string XDATA_String = "", string indentify_data = "")
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Stirrup_Round;
			cSTR_DrawingObject2.x1 = X1;
			cSTR_DrawingObject2.y1 = Y1;
			cSTR_DrawingObject2.x2 = X2;
			cSTR_DrawingObject2.y2 = Y2;
			cSTR_DrawingObject2.xdata = XDATA_String;
			if (Operators.CompareString(indentify_data, "", TextCompare: false) != 0)
			{
				cSTR_DrawingObject2.indentify_data = indentify_data;
				cSTR_DrawingObject2.order_id = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(indentify_data).order_id;
			}
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_CTK_Table(decimal X, decimal Y)
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.CTK_Table;
			cSTR_DrawingObject2.x1 = X;
			cSTR_DrawingObject2.y1 = Y;
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_SnapPoint(decimal X, decimal Y)
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Snap_Point;
			cSTR_DrawingObject2.x1 = X;
			cSTR_DrawingObject2.y1 = Y;
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_Point(decimal X, decimal Y)
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.Snap_Point;
			cSTR_DrawingObject2.x1 = X;
			cSTR_DrawingObject2.y1 = Y;
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_StructureModelSymbol_Support(decimal X, decimal Y, int support_type)
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.StructureModelSymbol_Support;
			cSTR_DrawingObject2.label = Conversions.ToString(support_type);
			cSTR_DrawingObject2.x1 = X;
			cSTR_DrawingObject2.y1 = Y;
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_StructureModelSymbol_Point(decimal X, decimal Y)
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.StructureModelSymbol_Point;
			cSTR_DrawingObject2.x1 = X;
			cSTR_DrawingObject2.y1 = Y;
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		public void Add_StructureModelSymbol_Joint(decimal X, decimal Y)
		{
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = new clsSYS_TYPE.cSTR_DrawingObject();
			clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = cSTR_DrawingObject;
			cSTR_DrawingObject2.type_id = clsSYS_TYPE.KCS_DrawingObjectType.StructureModelSymbol_Joint;
			cSTR_DrawingObject2.x1 = X;
			cSTR_DrawingObject2.y1 = Y;
			cSTR_DrawingObject2 = null;
			xTable.Add_Row(cSTR_DrawingObject);
		}

		static clsKCS_DrawingObjectData()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool whOPRX6fK4kJHWRxVY5Q()
		{
			return whwsuy6fPMGMhC9kjbEe == null;
		}

		internal static clsKCS_DrawingObjectData SHW0wj6f5fckFHXrxBKa()
		{
			return whwsuy6fPMGMhC9kjbEe;
		}
	}

	public static clsKCS_DrawingObjectData Data_DrawingObject;

	internal static clsKCS_DrawingObject d8TtTw6eyOn09le2BGpA;

	static clsKCS_DrawingObject()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		Data_DrawingObject = new clsKCS_DrawingObjectData();
	}

	public clsKCS_DrawingObject()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static ArrayList Return_RegionPoints_for_Circle(decimal X, decimal Y, decimal R, int xStep = 16)
	{
		ArrayList arrayList = new ArrayList();
		decimal d = new decimal(Math.PI * 2.0 / (double)xStep);
		for (int i = 0; i <= xStep; i = checked(i + 1))
		{
			decimal value = decimal.Multiply(d, new decimal(i));
			decimal x = new decimal(Convert.ToDouble(X) + Convert.ToDouble(R) * Math.Cos(Convert.ToDouble(value)));
			decimal y = new decimal(Convert.ToDouble(Y) + Convert.ToDouble(R) * Math.Sin(Convert.ToDouble(value)));
			arrayList.Add(new clsSYS_TYPE.cSTR_Point(x, y));
		}
		return arrayList;
	}

	internal static bool XKV3TS6eFy3fu2AAA6HN()
	{
		return d8TtTw6eyOn09le2BGpA == null;
	}

	internal static clsKCS_DrawingObject TIDw8c6evHu4eADWgumG()
	{
		return d8TtTw6eyOn09le2BGpA;
	}
}
