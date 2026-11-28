using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;

namespace HA_EQL;

internal static class EqlOriginalCalculationBridge
{
    private const BindingFlags StaticMembers = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
    private const BindingFlags InstanceMembers = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private static readonly object InitializationLock = new object();
    private static bool _qc02Loaded;

    internal static EqlCalculationSnapshot Calculate(
        string method,
        EqlStructuralModel? model,
        int provinceId,
        int districtId,
        string soilType,
        string consequenceClass,
        string ductilityClass,
        string structuralCharacteristic,
        decimal kw,
        bool regularityByElevation,
        bool regularityByPlan,
        bool accelerationUseDefault,
        bool accelerationIsRealValue,
        decimal accelerationValue)
    {
        Type eqlTypes = EqlOriginalImportBridge.GetOriginalType("EQL_2026.clsSYS_TYPE");
        Type variables = EqlOriginalImportBridge.GetOriginalType("EQL_2026.molSYS_VAR");
        Type commonTypes = EqlOriginalImportBridge.GetOriginalType("kcs_common.clsSYS_TYPE");

        EnsureOriginalReferenceDataLoaded();
        SetGeneralInfo(eqlTypes, variables, commonTypes, method, provinceId, districtId, soilType, consequenceClass,
            ductilityClass, structuralCharacteristic, kw, regularityByElevation, regularityByPlan,
            accelerationUseDefault, accelerationIsRealValue, accelerationValue);
        SetSpectrumParameters(commonTypes, variables, soilType);

        int maxStoryId = 0;
        int maxModeId = 0;
        if (!string.Equals(method, "GIA_TRI_PHO", StringComparison.Ordinal))
        {
            if (model is null || model.Stories.Count == 0 || model.Modes.Count == 0)
                throw new InvalidOperationException("Dữ liệu ETABS/MDB gốc chưa có tầng, khối lượng và mode.");

            maxStoryId = model.Stories.Max(story => story.Id);
            maxModeId = model.Modes.Max(mode => mode.Id);
            if (model.Stories.Any(story => story.Id < 0) || model.Modes.Any(mode => mode.Id < 0))
                throw new InvalidDataException("ID tầng hoặc mode từ dữ liệu gốc không hợp lệ.");

            SetOriginalStructuralData(commonTypes, model);
        }

        ResetResults(variables, maxModeId, maxStoryId);
        Type calculation = EqlOriginalImportBridge.GetOriginalType("EQL_2026.molFunc_TinhToan");
        MethodInfo calculate = calculation.GetMethod("Tinh_Toan", StaticMembers)
            ?? throw new MissingMethodException(calculation.FullName, "Tinh_Toan");
        if (!Convert.ToBoolean(Invoke(calculate, null), CultureInfo.InvariantCulture))
            throw new InvalidOperationException("Bộ tính toán gốc không hoàn thành.");

        return ReadResults(variables, method, model);
    }

    internal static string ExportResult()
    {
        Type fileFunctions = EqlOriginalImportBridge.GetOriginalType("EQL_2026.molFunc_File");
        MethodInfo export = fileFunctions.GetMethod("Export_to_File", StaticMembers)
            ?? throw new MissingMethodException(fileFunctions.FullName, "Export_to_File");
        return Convert.ToString(Invoke(export, null), CultureInfo.InvariantCulture) ?? string.Empty;
    }

    private static void EnsureOriginalReferenceDataLoaded()
    {
        lock (InitializationLock)
        {
            if (_qc02Loaded) return;
            Type qc02 = EqlOriginalImportBridge.GetOriginalType("QC02_Plugin.molFile_QC02");
            MethodInfo defineTables = qc02.GetMethod("Define_Data_Table_QC02", StaticMembers)
                ?? throw new MissingMethodException(qc02.FullName, "Define_Data_Table_QC02");
            MethodInfo load = qc02.GetMethod("File_Load_New_QC022022", StaticMembers)
                ?? throw new MissingMethodException(qc02.FullName, "File_Load_New_QC022022");
            Invoke(defineTables, null);
            if (!Convert.ToBoolean(Invoke(load, null), CultureInfo.InvariantCulture))
                throw new InvalidDataException("Bộ gốc không nạp được bảng địa danh QC02.");
            _qc02Loaded = true;
        }
    }

    private static void SetGeneralInfo(
        Type eqlTypes,
        Type variables,
        Type commonTypes,
        string method,
        int provinceId,
        int districtId,
        string soilType,
        string consequenceClass,
        string ductilityClass,
        string structuralCharacteristic,
        decimal kw,
        bool regularityByElevation,
        bool regularityByPlan,
        bool accelerationUseDefault,
        bool accelerationIsRealValue,
        decimal accelerationValue)
    {
        FieldInfo generalField = RequireField(variables, "SYS_General");
        Type generalType = generalField.FieldType;
        object general = Activator.CreateInstance(generalType)!;
        generalType.GetMethod("Set_Default", InstanceMembers)?.Invoke(general, null);

        SetMember(general, "C_LoaiNenDat_ID", ParseEnum(commonTypes, "ENUM_LOAIDATNEN", "DAT_" + soilType.ToUpperInvariant()));
        SetMember(general, "D_Gamma_ID", ParseEnum(eqlTypes, "ENUM_CAPHAUQUACONGTRINH", consequenceClass.Replace('-', '_')));
        SetMember(general, "E_CapDeo_ID", ParseEnum(eqlTypes, "ENUM_CAPDODEO", ductilityClass));
        SetMember(general, "F_DacDiemKetCau_ID", ParseEnum(commonTypes, "ENUM_DacDiemKetCau", StructuralCharacteristicId(structuralCharacteristic)));
        SetMember(general, "G_Kw", Convert.ToDouble(kw, CultureInfo.InvariantCulture));
        SetMember(general, "K_Method_ID", ParseEnum(eqlTypes, "ENUM_PHUONGPHAPTINH", method));
        SetMember(general, "H_Deudantheomatdung", regularityByElevation);
        SetMember(general, "I_Deudantheomatbang", regularityByPlan);

        object accelerationOption = GetMember(general, "L_TuyChonGiaToc")!;
        SetMember(accelerationOption, "A_isDefault", accelerationUseDefault);
        SetMember(accelerationOption, "B_isRealValue", accelerationIsRealValue);
        SetMember(accelerationOption, "C_Value", accelerationValue);
        SetMember(general, "L_TuyChonGiaToc", accelerationOption);
        generalField.SetValue(null, general);

        FieldInfo designConfigField = RequireField(commonTypes, "SYS_Design_Config");
        object designConfig = designConfigField.GetValue(null) ?? Activator.CreateInstance(designConfigField.FieldType)!;
        object buildingLocation = GetMember(designConfig, "Building_Location")!;
        SetMember(buildingLocation, "TinhThanh_ID", provinceId);
        SetMember(buildingLocation, "QuanHuyen_ID", districtId);
        SetMember(designConfig, "Building_Location", buildingLocation);
        designConfigField.SetValue(null, designConfig);

        MethodInfo behaviorFactor = generalType.GetMethod("He_So_Ung_Xu", InstanceMembers)
            ?? throw new MissingMethodException(generalType.FullName, "He_So_Ung_Xu");
        Invoke(behaviorFactor, general);
    }

    private static void SetSpectrumParameters(Type commonTypes, Type variables, string soilType)
    {
        Type soilEnum = RequireNestedType(commonTypes, "ENUM_LOAIDATNEN");
        Type functions = EqlOriginalImportBridge.GetOriginalType("EQL_2026.molFunc");
        MethodInfo resolve = functions.GetMethod(
            "Return_Tham_So_Bieu_Dien_Pho",
            StaticMembers,
            binder: null,
            types: new[] { soilEnum },
            modifiers: null)
            ?? throw new MissingMethodException(functions.FullName, "Return_Tham_So_Bieu_Dien_Pho");
        Invoke(resolve, null, Enum.Parse(soilEnum, "DAT_" + soilType.ToUpperInvariant(), ignoreCase: false));

        foreach (string field in new[] { "SYS_DATA_PARAMETER_S", "SYS_DATA_PARAMETER_TB", "SYS_DATA_PARAMETER_TC", "SYS_DATA_PARAMETER_TD" })
        {
            if (Convert.ToDouble(GetStatic(variables, field), CultureInfo.InvariantCulture) <= 0d)
                throw new InvalidDataException($"Bộ gốc không tạo được thông số phổ {field}.");
        }
    }

    private static void SetOriginalStructuralData(Type commonTypes, EqlStructuralModel model)
    {
        Type storyType = RequireNestedType(commonTypes, "cSTR_Story_byMass");
        Type modeType = RequireNestedType(commonTypes, "cSTR_Mode_Info");
        Type shapeType = RequireNestedType(commonTypes, "cSTR_Building_Mode");

        IList stories = CreateOriginalList(commonTypes, "Data_Story_byMass", storyType);
        foreach (EqlStructuralStory source in model.Stories)
        {
            object story = Activator.CreateInstance(storyType)!;
            SetMember(story, "id", source.Id);
            SetMember(story, "label", source.Name);
            SetMember(story, "Mass", source.Mass);
            stories.Add(story);
        }

        IList modes = CreateOriginalList(commonTypes, "Data_Mode_Info", modeType);
        IList shapes = CreateOriginalList(commonTypes, "Data_Building_Mode", shapeType);
        foreach (EqlStructuralMode source in model.Modes)
        {
            object mode = Activator.CreateInstance(modeType)!;
            SetMember(mode, "id", source.Id);
            SetMember(mode, "mode_id", source.Id);
            SetMember(mode, "dir", ParseEnum(commonTypes, "ENUM_Direction", source.Direction));
            SetMember(mode, "period", source.Period);
            modes.Add(mode);

            foreach (EqlStructuralStory story in model.Stories)
            {
                if (!source.ShapeByStoryId.TryGetValue(story.Id, out decimal shapeValue))
                    throw new InvalidDataException($"Thiếu dạng dao động tầng {story.Name}, mode {source.Id}, phương {source.Direction}.");

                object shape = Activator.CreateInstance(shapeType)!;
                SetMember(shape, "id", shapes.Count + 1);
                SetMember(shape, "story", story.Name);
                SetMember(shape, "mode_id", source.Id);
                SetMember(shape, "dir", ParseEnum(commonTypes, "ENUM_Direction", source.Direction));
                SetMember(shape, "u", shapeValue);
                SetMember(shape, "order_id", story.Id);
                shapes.Add(shape);
            }
        }
    }

    private static IList CreateOriginalList(Type commonTypes, string fieldName, Type itemType)
    {
        FieldInfo field = RequireField(commonTypes, fieldName);
        if (field.GetValue(null) is IList existing)
        {
            existing.Clear();
            return existing;
        }

        object list = Activator.CreateInstance(field.FieldType)!;
        field.SetValue(null, list);
        return (IList)list;
    }

    private static void ResetResults(Type variables, int maxModeId, int maxStoryId)
    {
        SetStatic(variables, "List_Gia_Tri_Pho", Activator.CreateInstance(typeof(List<decimal>))!);
        SetStatic(variables, "List_Load_X", Array.CreateInstance(typeof(decimal), maxModeId + 1, maxStoryId + 1));
        SetStatic(variables, "List_Load_Y", Array.CreateInstance(typeof(decimal), maxModeId + 1, maxStoryId + 1));
    }

    private static EqlCalculationSnapshot ReadResults(Type variables, string method, EqlStructuralModel? model)
    {
        var snapshot = new EqlCalculationSnapshot { Method = method };
        if (string.Equals(method, "GIA_TRI_PHO", StringComparison.Ordinal))
        {
            IList values = (IList)(GetStatic(variables, "List_Gia_Tri_Pho")
                ?? throw new InvalidDataException("Bộ tính gốc không trả danh sách giá trị phổ."));
            for (int index = 0; index < values.Count; index++)
            {
                snapshot.SpectrumPoints.Add(new EqlResponseSpectrumPoint
                {
                    Period = index / 10m,
                    Sd = Convert.ToDecimal(values[index], CultureInfo.InvariantCulture)
                });
            }

            if (snapshot.SpectrumPoints.Count != 101)
                throw new InvalidDataException($"Bộ tính phổ gốc trả {snapshot.SpectrumPoints.Count} điểm; cần 101 điểm từ chu kỳ 0 đến 10 giây.");

            return snapshot;
        }

        if (model is null) throw new InvalidDataException("Thiếu mô hình để đọc kết quả gốc.");
        Array loadX = (Array)(GetStatic(variables, "List_Load_X") ?? throw new InvalidDataException("Thiếu kết quả gốc phương X."));
        Array loadY = (Array)(GetStatic(variables, "List_Load_Y") ?? throw new InvalidDataException("Thiếu kết quả gốc phương Y."));
        bool equivalent = string.Equals(method, "TINH_LUC_NGANG_TUONG_DUONG", StringComparison.Ordinal);
        if (equivalent)
        {
            foreach (string direction in new[] { "X", "Y" })
            {
                Array loads = direction == "X" ? loadX : loadY;
                foreach (EqlStructuralStory story in model.Stories)
                {
                    if (loads.GetLength(0) <= 1 || story.Id >= loads.GetLength(1))
                        throw new InvalidDataException("Mảng lực ngang gốc không khớp ID tầng đã nạp.");

                    snapshot.StructuralForces.Add(new EqlStructuralForceResult
                    {
                        Story = story.Name,
                        Direction = direction,
                        Mode = "1",
                        Mass = story.Mass,
                        Force = Convert.ToDecimal(loads.GetValue(1, story.Id), CultureInfo.InvariantCulture)
                    });
                }
            }

            if (snapshot.StructuralForces.Count == 0)
                throw new InvalidDataException("Bộ tính gốc không trả kết quả lực ngang tương đương.");
            return snapshot;
        }

        foreach (string direction in new[] { "X", "Y" })
        {
            Array loads = direction == "X" ? loadX : loadY;
            IEnumerable<EqlStructuralMode> modes = model.Modes.Where(mode => mode.Direction == direction);
            foreach (EqlStructuralMode mode in modes)
            {
                foreach (EqlStructuralStory story in model.Stories)
                {
                    if (mode.Id >= loads.GetLength(0) || story.Id >= loads.GetLength(1))
                        throw new InvalidDataException("Mảng kết quả gốc không khớp ID tầng/mode đã nạp.");

                    snapshot.StructuralForces.Add(new EqlStructuralForceResult
                    {
                        Story = story.Name,
                        Direction = direction,
                        Mode = mode.Id.ToString(CultureInfo.InvariantCulture),
                        Mass = story.Mass,
                        Force = Convert.ToDecimal(loads.GetValue(mode.Id, story.Id), CultureInfo.InvariantCulture)
                    });
                }
            }
        }

        if (snapshot.StructuralForces.Count == 0)
            throw new InvalidDataException("Bộ tính phổ gốc không trả kết quả lực theo tầng và mode.");

        return snapshot;
    }

    private static string StructuralCharacteristicId(string text) => text switch
    {
        "Hệ khung, hoặc tương đương" => "HE_KHUNG",
        "Hệ tường, hoặc tương đương" => "HE_TUONG_GHEP",
        "Hệ tường không ghép" => "HE_TUONG_KHONG_GHEP",
        "Hệ dễ xoắn" => "HE_DE_XOAN",
        "Hệ con lắc ngược" => "HE_CON_LAC_NGUOC",
        _ => throw new InvalidOperationException("Đặc điểm hệ kết cấu không thuộc danh sách gốc.")
    };

    private static Type RequireNestedType(Type owner, string name) => owner.GetNestedType(name, BindingFlags.Public | BindingFlags.NonPublic)
        ?? throw new MissingMemberException(owner.FullName, name);

    private static object ParseEnum(Type owner, string name, string value) => Enum.Parse(RequireNestedType(owner, name), value, ignoreCase: false);
    private static void SetStatic(Type owner, string name, object value) => RequireField(owner, name).SetValue(null, value);
    private static object? GetStatic(Type owner, string name) => RequireField(owner, name).GetValue(null);
    private static FieldInfo RequireField(Type owner, string name) => owner.GetField(name, StaticMembers)
        ?? throw new MissingFieldException(owner.FullName, name);

    private static object? GetMember(object target, string name)
    {
        Type type = target.GetType();
        return type.GetProperty(name, InstanceMembers)?.GetValue(target)
            ?? type.GetField(name, InstanceMembers)?.GetValue(target);
    }

    private static void SetMember(object target, string name, object value)
    {
        Type type = target.GetType();
        PropertyInfo? property = type.GetProperty(name, InstanceMembers);
        if (property?.CanWrite == true)
        {
            property.SetValue(target, ConvertTo(value, property.PropertyType), null);
            return;
        }

        FieldInfo field = type.GetField(name, InstanceMembers)
            ?? throw new MissingMemberException(type.FullName, name);
        field.SetValue(target, ConvertTo(value, field.FieldType));
    }

    private static object ConvertTo(object value, Type targetType)
    {
        if (targetType.IsInstanceOfType(value)) return value;
        if (targetType.IsEnum) return Enum.ToObject(targetType, value);
        return Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);
    }

    private static object? Invoke(MethodInfo method, object? target, params object?[]? args)
    {
        try { return method.Invoke(target, args); }
        catch (TargetInvocationException exception) when (exception.InnerException is not null) { throw exception.InnerException; }
    }
}
