using System;
using System.Collections.Generic;
using System.Windows;
using kcs_common;

namespace kcs_drawingvisual;

public interface KCS_Interface_CadObject
{
	public delegate void CADHOST_FileListChangedEventHandler(List<string> files);

	kcs_common.clsSYS_TYPE.STR_CAD_SelectConfig select_config { get; set; }

	event CADHOST_FileListChangedEventHandler CADHOST_FileListChanged;

	void CAD_ShowWindow<T>(KCS_Interface_CadObject CAD_Object = null) where T : Window, new();

	void CADHOST_Focus();

	void CADHOST_ZoomWindow(kcs_common.clsSYS_TYPE.cSTR_Line xLine);

	void Send_Command(string command);

	void Set_LTS(int lts_value = 0);

	void Set_CurrentLayer(string layer_name);

	void REGEN();

	bool Clone_Style(string dwg_path, string block_name_Contains);

	void AttachToAutoCAD(Window frm);

	void Reset_UCS();

	string Get_Current_Filename();

	clsSYS_TYPE.KCS_DrawingObjectData CADHOST_Extract_Object(kcs_common.clsSYS_TYPE.KCS_SelectMode selectMode, List<kcs_common.clsSYS_TYPE.cSTR_Point> List_Point = null, bool IsBlockInSection = false);

	bool CADHOST_Modify_Object(List<clsSYS_TYPE.cSTR_DrawingObject> xDrawingORG, List<clsSYS_TYPE.cSTR_DrawingObject> xDrawingNEW);

	kcs_common.clsSYS_TYPE.cSTR_Point Get_Point(string msg = "Chọn điểm: ", kcs_common.clsSYS_TYPE.cSTR_Point base_point = null);

	List<kcs_common.clsSYS_TYPE.cSTR_Point> Get_Window();

	void Draw(clsSYS_TYPE.KCS_DrawingObjectData drawingObjects, kcs_common.clsSYS_TYPE.cSTR_Point insertPoint = null);

	kcs_common.clsSYS_TYPE.cSTR_Point Draw_Jig(Func<List<kcs_common.clsSYS_TYPE.cSTR_Point>, kcs_common.clsSYS_TYPE.cSTR_Point, List<clsSYS_TYPE.cSTR_DrawingObject>> render_object_func, List<kcs_common.clsSYS_TYPE.cSTR_Point> list_of_point);

	kcs_common.clsSYS_TYPE.cSTR_Point Draw_Jig_with_Data(clsSYS_TYPE.KCS_DrawingObjectData xdata);

	void Add_CheckList_Layer(string layerName);

	void Add_CheckList_Layers(List<string> layerName_list);

	void Add_CheckList_Block(string blockName);

	void Add_CheckList_Blocks(List<string> blockName_list);

	void Add_CheckList_DimStyle(string blockName);

	void Load_Style_All();

	bool Khoi_Tao_Moi_Truong_Do_Hoa();

	string Create_Block(string block_name, clsSYS_TYPE.KCS_DrawingObjectData dataDrawingObject);

	bool Clone_Block_toNewFile(string block_handle, string new_file, decimal scale_factor = 0m, clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Object att = null);

	string Get_Layer_byEntity();

	List<string> Select_Layer_formCheckList(List<string> default_list);

	List<string> Get_Layer_List();

	void Draw_CTK(kcs_common.clsSYS_TYPE.cSTR_Point insertPoint = null, decimal Scale_Factor = 1m, bool isSplit = false);

	clsSYS_TYPE.KCS_DrawingObjectData Get_Object_Data_by_Handle(string handle);

	string Get_Layer_by_Handle(string handle);

	bool Set_Layer_by_Handle(string handle, string layer_name);

	bool Set_xData_by_Handle(string handle, string xdata);

	bool Replace_Block_Content(string block_name, clsSYS_TYPE.KCS_DrawingObjectData dataObjects);

	void Modify_DimStyle(string stylename, double newTextHeight);

	void SetCurrent_DimStyle(string stylename);

	void Layer_SetOff(string layer_name);

	void Layer_SetColor(string layer_name, int colorIndex);

	List<kcs_common.clsSYS_TYPE.cSTR_Grid> Find_GridSystem_Single(List<clsSYS_TYPE.cSTR_DrawingObject> drawingObjects, List<string> layerAxits, ref kcs_common.clsSYS_TYPE.cSTR_Point Mapping_Value);

	List<kcs_common.clsSYS_TYPE.STR_XDATA_COLUMN> Find_Column(List<string> xLayer_Axit, List<string> xLayer_Column, clsSYS_TYPE.KCS_DrawingObjectData All_Data_Object);

	void Init_AddHander_CommandWillStart(Action<string> action);

	void Init_RemoveHander_CommandWillStart(Action<string> action);

	void Init_AddHander_CommandEnded(Action action);

	void Init_RemoveHander_CommandEnded(Action action);

	void Init_AddHander_ObjectAppended(Action<string, kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType> action);

	void Init_RemoveHander_ObjectAppended(Action<string, kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType> action);

	void Init_AddHander_ObjectModified(Action<string> action);

	void Init_RemoveHander_ObjectModified(Action<string> action);

	void Init_AddHander_ObjectErased(Action<string> action);

	void Init_RemoveHander_ObjectErased(Action<string> action);

	List<string> CADHOST_Init();

	bool CADHOST_OpenFileCAD(string xFileName);

	bool CADHOST_ActiveFileCAD(string xFileName);

	string CADHOST_GetActiveDrawingName();

	bool CADHOST_CloseFileCAD(string xFileName);

	List<string> CADHOST_GetListFileCAD();

	void SaveAndClose();

	void Save_woutClose();

	void Attach_XREF(string xref_path);

	string CADHOST_Plot_Progress(string Ploter_Name, string Media_Name, string Style_Sheet_Name, kcs_common.clsSYS_TYPE.cSTR_Line windowArea, clsSYS_VAR.ENUM_HUONG_KHO_GIAY HuongkhoGiay);

	List<string> CADHOST_ReturnListLayout(bool SelectFirstLayout = true);

	List<string> CADHOST_Get_PlotterList();

	List<string> CADHOST_Get_Style_Sheet_List();

	List<List<string>> CADHOST_Get_Media_by_PlotterName(string Ploter_Name);

	bool CADHOST_IsInModelSpace();

	bool CADHOST_ActivateLayout(string xFileName, string layoutName);

	List<string> CADHOST_GetListLayouts(string xFileName);

	void CreateRibbon(List<kcs_common.clsSYS_TYPE.cSTR_Ribbon> List_Ribbon);
}
