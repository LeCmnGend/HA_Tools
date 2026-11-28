using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Web.Script.Serialization;

namespace HA_EQL;

[DataContract]
internal sealed class EqlProjectFile
{
    [DataMember(Name = "format", Order = 0)]
    public string Format { get; set; } = "EQL 2026";

    [DataMember(Name = "designConfig", Order = 1)]
    public EqlDesignConfig DesignConfig { get; set; } = new();

    [DataMember(Name = "generalInfo", Order = 2)]
    public EqlGeneralInfo GeneralInfo { get; set; } = new();

    [DataMember(Name = "structuralModel", Order = 3, EmitDefaultValue = false)]
    public EqlStructuralModel? StructuralModel { get; set; }

    [DataMember(Name = "lastCalculation", Order = 4, EmitDefaultValue = false)]
    public EqlCalculationSnapshot? LastCalculation { get; set; }

    [IgnoreDataMember]
    public List<EqlNativeTable>? NativeTables { get; set; }
}

internal sealed class EqlNativeTable
{
    public string Name { get; set; } = string.Empty;
    public List<string> Rows { get; set; } = new();
}

[DataContract]
internal sealed class EqlCalculationSnapshot
{
    [DataMember(Order = 0)]
    public string Method { get; set; } = string.Empty;

    [DataMember(Order = 1)]
    public List<EqlResponseSpectrumPoint> SpectrumPoints { get; set; } = new();

    [DataMember(Order = 2)]
    public List<EqlStructuralForceResult> StructuralForces { get; set; } = new();
}

[DataContract]
internal sealed class EqlDesignConfig
{
    [DataMember(Name = "buildingLocation", Order = 0)]
    public EqlBuildingLocation BuildingLocation { get; set; } = new();
}

[DataContract]
internal sealed class EqlBuildingLocation
{
    [DataMember(Name = "TinhThanh_ID", Order = 0)]
    public int ProvinceId { get; set; }

    [DataMember(Name = "TinhThanh_Label", Order = 1)]
    public string ProvinceLabel { get; set; } = string.Empty;

    [DataMember(Name = "QuanHuyen_ID", Order = 2)]
    public int DistrictId { get; set; }

    [DataMember(Name = "QuanHuyen_Label", Order = 3)]
    public string DistrictLabel { get; set; } = string.Empty;
}

[DataContract]
internal sealed class EqlGeneralInfo
{
    [DataMember(Name = "C_LoaiNenDat_ID", Order = 0)]
    public string SoilType { get; set; } = "C";

    [DataMember(Name = "D_Gamma_ID", Order = 1)]
    public string ConsequenceClass { get; set; } = "C1";

    [DataMember(Name = "E_CapDeo_ID", Order = 2)]
    public string DuctilityClass { get; set; } = "DCM";

    [DataMember(Name = "F_DacDiemKetCau_ID", Order = 3)]
    public string StructuralCharacteristicId { get; set; } = "HE_KHUNG";

    [DataMember(Name = "G_Kw", Order = 4)]
    public decimal Kw { get; set; } = 1.0m;

    [DataMember(Name = "K_Method_ID", Order = 5)]
    public string CalculationMethod { get; set; } = "GIA_TRI_PHO";

    [DataMember(Name = "H_Deudantheomatdung", Order = 6)]
    public bool RegularityByElevation { get; set; } = true;

    [DataMember(Name = "I_Deudantheomatbang", Order = 7)]
    public bool RegularityByPlan { get; set; } = true;

    [DataMember(Name = "L_TuyChonGiaToc", Order = 8)]
    public EqlAccelerationOption AccelerationOption { get; set; } = new();
}

[DataContract]
internal sealed class EqlAccelerationOption
{
    [DataMember(Name = "A_isDefault", Order = 0)]
    public bool UseDefaultByLocation { get; set; } = true;

    [DataMember(Name = "B_isRealValue", Order = 1)]
    public bool IsRealValue { get; set; }

    [DataMember(Name = "C_Value", Order = 2)]
    public decimal Value { get; set; } = 10.0m;
}

internal static class EqlProjectFileStore
{
    private const string NativeTablePrefix = "TABLE*";

    public static EqlProjectFile Load(string filePath)
    {
        string firstLine;
        using (var reader = new StreamReader(filePath, Encoding.UTF8, detectEncodingFromByteOrderMarks: true))
        {
            firstLine = reader.ReadLine()?.TrimStart('\uFEFF', ' ', '\t') ?? string.Empty;
        }

        if (firstLine.StartsWith(NativeTablePrefix, StringComparison.Ordinal))
        {
            List<EqlNativeTable> tables = ReadNativeTables(filePath);
            return MapNativeTables(tables);
        }

        using FileStream stream = File.OpenRead(filePath);
        var serializer = new DataContractJsonSerializer(typeof(EqlProjectFile));
        if (serializer.ReadObject(stream) is not EqlProjectFile document)
        {
            throw new InvalidDataException("Tệp EQL không chứa dữ liệu dự án hợp lệ.");
        }

        return document;
    }

    public static void Save(string filePath, EqlProjectFile document)
    {
        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string temporaryPath = filePath + ".tmp";
        try
        {
            if (string.Equals(Path.GetExtension(filePath), ".eql26", StringComparison.OrdinalIgnoreCase))
            {
                if (document.NativeTables is null)
                {
                    throw new InvalidOperationException("Chỉ có thể lưu .eql26 sau khi mở một dự án .eql26 gốc. Tạo dự án mới hiện dùng định dạng .eql.");
                }

                WriteNativeTables(temporaryPath, document);
            }
            else
            {
                using (FileStream stream = File.Create(temporaryPath))
                {
                    var serializer = new DataContractJsonSerializer(typeof(EqlProjectFile));
                    serializer.WriteObject(stream, document);
                }
            }

            if (File.Exists(filePath))
            {
                File.Replace(temporaryPath, filePath, null);
            }
            else
            {
                File.Move(temporaryPath, filePath);
            }
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }

    private static List<EqlNativeTable> ReadNativeTables(string filePath)
    {
        var tables = new List<EqlNativeTable>();
        EqlNativeTable? current = null;

        foreach (string line in File.ReadLines(filePath, Encoding.UTF8))
        {
            if (line.StartsWith(NativeTablePrefix, StringComparison.Ordinal))
            {
                string name = line.Substring(NativeTablePrefix.Length);
                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new InvalidDataException("Tệp EQL26 có tiêu đề bảng thiếu tên.");
                }

                current = new EqlNativeTable { Name = name };
                tables.Add(current);
                continue;
            }

            if (current is null)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    throw new InvalidDataException("Tệp EQL26 có dữ liệu trước tiêu đề TABLE* đầu tiên.");
                }

                continue;
            }

            current.Rows.Add(line);
        }

        if (tables.Count == 0)
        {
            throw new InvalidDataException("Không tìm thấy bảng TABLE* trong tệp EQL26.");
        }

        return tables;
    }

    private static EqlProjectFile MapNativeTables(List<EqlNativeTable> tables)
    {
        EqlNativeTable designTable = GetSingleTable(tables, "DESIGN CONFIG");
        EqlNativeTable projectTable = GetSingleTable(tables, "PROJECT CONFIG");
        Dictionary<string, object> design = ReadSingleRow(designTable);
        Dictionary<string, object> project = ReadSingleRow(projectTable);

        Dictionary<string, object> location = GetObject(design, "Building_Location");
        object? accelerationObject = GetOptionalObject(project, "L_TuyChonGiaToc");
        Dictionary<string, object> acceleration = accelerationObject as Dictionary<string, object>
            ?? new Dictionary<string, object>();

        EqlStructuralModel? structuralModel = MapNativeStructuralModel(tables);

        return new EqlProjectFile
        {
            NativeTables = tables,
            StructuralModel = structuralModel,
            DesignConfig = new EqlDesignConfig
            {
                BuildingLocation = new EqlBuildingLocation
                {
                    ProvinceId = GetInt(location, "TinhThanh_ID"),
                    DistrictId = GetInt(location, "QuanHuyen_ID")
                }
            },
            GeneralInfo = new EqlGeneralInfo
            {
                SoilType = SoilLabel(GetInt(project, "C_LoaiNenDat_ID")),
                ConsequenceClass = ConsequenceLabel(GetInt(project, "D_Gamma_ID")),
                DuctilityClass = DuctilityLabel(GetInt(project, "E_CapDeo_ID")),
                StructuralCharacteristicId = StructuralCharacteristicId(GetInt(project, "F_DacDiemKetCau_ID")),
                Kw = GetDecimal(project, "G_Kw"),
                CalculationMethod = CalculationMethodId(GetInt(project, "K_Method_ID")),
                RegularityByElevation = GetBool(project, "H_Deudantheomatdung"),
                RegularityByPlan = GetBool(project, "I_Deudantheomatbang"),
                AccelerationOption = new EqlAccelerationOption
                {
                    UseDefaultByLocation = GetBoolOrDefault(acceleration, "A_isDefault", true),
                    IsRealValue = GetBoolOrDefault(acceleration, "B_isRealValue", false),
                    Value = GetDecimalOrDefault(acceleration, "C_Value", 10m)
                }
            }
        };
    }

    private static EqlStructuralModel? MapNativeStructuralModel(List<EqlNativeTable> tables)
    {
        EqlNativeTable? storiesTable = FindTable(tables, "cSTR_Story_byMass");
        EqlNativeTable? modesTable = FindTable(tables, "cSTR_Mode_Info");
        EqlNativeTable? shapesTable = FindTable(tables, "cSTR_Building_Mode");
        if (storiesTable is null || modesTable is null || shapesTable is null)
        {
            return null;
        }

        Dictionary<string, object>[] storyRows = ReadRows(storiesTable);
        Dictionary<string, object>[] modeRows = ReadRows(modesTable);
        Dictionary<string, object>[] shapeRows = ReadRows(shapesTable);
        if (storyRows.Length == 0 && modeRows.Length == 0 && shapeRows.Length == 0)
        {
            return null;
        }

        if (storyRows.Length == 0 || modeRows.Length == 0 || shapeRows.Length == 0)
        {
            throw new InvalidDataException("Các bảng tầng, mode và dạng dao động trong EQL26 không đầy đủ.");
        }

        var stories = storyRows.Select(row => new EqlStructuralStory
        {
            Id = GetInt(row, "id"),
            Name = GetString(row, "label"),
            Mass = GetDecimal(row, "Mass")
        }).OrderBy(story => story.Id).ToList();

        var shapesByMode = shapeRows
            .GroupBy(row => GetInt(row, "mode_id"))
            .ToDictionary(
                group => group.Key,
                group => group.ToDictionary(
                    row => GetInt(row, "order_id"),
                    row => GetDecimal(row, "u")));

        var modes = modeRows.Select(row =>
        {
            int modeId = GetInt(row, "mode_id");
            if (!shapesByMode.TryGetValue(modeId, out Dictionary<int, decimal>? shapeByStoryId))
            {
                throw new InvalidDataException($"Không tìm thấy dạng dao động cho mode {modeId} trong EQL26.");
            }

            return new EqlStructuralMode
            {
                Id = modeId,
                Direction = DirectionLabel(row, "dir"),
                Period = GetDecimal(row, "period"),
                ShapeByStoryId = shapeByStoryId
            };
        }).OrderBy(mode => mode.Id).ToList();

        if (stories.Any(story => story.Id <= 0) || modes.Count == 0 ||
            modes.Any(mode => mode.ShapeByStoryId.Count != stories.Count || stories.Any(story => !mode.ShapeByStoryId.ContainsKey(story.Id))))
        {
            throw new InvalidDataException("Dữ liệu tầng hoặc dạng dao động trong EQL26 không khớp nhau.");
        }

        return new EqlStructuralModel { Stories = stories, Modes = modes };
    }

    private static EqlNativeTable? FindTable(List<EqlNativeTable> tables, string name) =>
        tables.FirstOrDefault(table => string.Equals(table.Name, name, StringComparison.OrdinalIgnoreCase));

    private static Dictionary<string, object>[] ReadRows(EqlNativeTable table)
    {
        var serializer = new JavaScriptSerializer();
        return table.Rows
            .Where(row => !string.IsNullOrWhiteSpace(row))
            .Select(row => serializer.Deserialize<Dictionary<string, object>>(row)
                ?? throw new InvalidDataException($"Một dòng trong bảng {table.Name} không phải JSON object."))
            .ToArray();
    }

    private static string GetString(Dictionary<string, object> source, string key) =>
        Convert.ToString(GetValue(source, key), System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty;

    private static string DirectionLabel(Dictionary<string, object> source, string key)
    {
        object value = GetValue(source, key);
        if (value is string text && !int.TryParse(text, out _))
        {
            if (string.Equals(text, "X", StringComparison.OrdinalIgnoreCase)) return "X";
            if (string.Equals(text, "Y", StringComparison.OrdinalIgnoreCase)) return "Y";
        }

        return Convert.ToInt32(value, System.Globalization.CultureInfo.InvariantCulture) switch
        {
            1 => "X",
            2 => "Y",
            int id => throw new InvalidDataException($"Hướng dao động EQL26 không hợp lệ: {id}.")
        };
    }

    private static void WriteNativeTables(string filePath, EqlProjectFile document)
    {
        List<EqlNativeTable> tables = document.NativeTables!;
        EqlNativeTable designTable = GetSingleTable(tables, "DESIGN CONFIG");
        EqlNativeTable projectTable = GetSingleTable(tables, "PROJECT CONFIG");
        Dictionary<string, object> design = ReadSingleRow(designTable);
        Dictionary<string, object> project = ReadSingleRow(projectTable);
        EqlGeneralInfo general = document.GeneralInfo ?? new EqlGeneralInfo();
        EqlBuildingLocation locationValue = document.DesignConfig?.BuildingLocation ?? new EqlBuildingLocation();

        Dictionary<string, object> location = GetObject(design, "Building_Location");
        Set(location, "TinhThanh_ID", locationValue.ProvinceId);
        Set(location, "QuanHuyen_ID", locationValue.DistrictId);

        Set(project, "C_LoaiNenDat_ID", SoilId(general.SoilType));
        Set(project, "D_Gamma_ID", ConsequenceId(general.ConsequenceClass));
        Set(project, "E_CapDeo_ID", DuctilityId(general.DuctilityClass));
        Set(project, "F_DacDiemKetCau_ID", StructuralCharacteristicId(general.StructuralCharacteristicId));
        Set(project, "G_Kw", (double)general.Kw);
        Set(project, "K_Method_ID", CalculationMethodNumericId(general.CalculationMethod));
        Set(project, "H_Deudantheomatdung", general.RegularityByElevation);
        Set(project, "I_Deudantheomatbang", general.RegularityByPlan);

        Dictionary<string, object> acceleration = GetObject(project, "L_TuyChonGiaToc");
        EqlAccelerationOption option = general.AccelerationOption ?? new EqlAccelerationOption();
        Set(acceleration, "A_isDefault", option.UseDefaultByLocation);
        Set(acceleration, "B_isRealValue", option.IsRealValue);
        Set(acceleration, "C_Value", (double)option.Value);
        Set(project, "L_TuyChonGiaToc", acceleration);

        Dictionary<string, object> earthquake = GetObject(design, "EarthQuake_Info");
        Set(earthquake, "CapDeo", EarthquakeDuctilityId(general.DuctilityClass));
        Set(earthquake, "DacDiemKetCau", StructuralCharacteristicId(general.StructuralCharacteristicId));
        Set(earthquake, "kw", (double)general.Kw);
        Set(earthquake, "isDeuDan_theoMatDung", general.RegularityByElevation);
        Set(earthquake, "isDeuDan_theoMatBang", general.RegularityByPlan);
        Set(earthquake, "LoaiNenDat", SoilId(general.SoilType));
        decimal accelerationG = option.UseDefaultByLocation
            ? 0m
            : option.IsRealValue ? option.Value / 9.81m : option.Value;
        Set(earthquake, "Input_Ag", (double)accelerationG);
        Set(design, "EarthQuake_Info", earthquake);

        ReplaceSingleRow(designTable, design);
        ReplaceSingleRow(projectTable, project);

        using var writer = new StreamWriter(filePath, false, new UTF8Encoding(false));
        foreach (EqlNativeTable table in tables)
        {
            writer.WriteLine(NativeTablePrefix + table.Name);
            foreach (string row in table.Rows)
            {
                writer.WriteLine(row);
            }
        }
    }

    private static EqlNativeTable GetSingleTable(List<EqlNativeTable> tables, string name)
    {
        EqlNativeTable[] matches = tables.Where(table => string.Equals(table.Name, name, StringComparison.OrdinalIgnoreCase)).ToArray();
        if (matches.Length != 1)
        {
            throw new InvalidDataException($"Tệp EQL26 cần đúng một bảng {name}; tìm thấy {matches.Length}.");
        }

        return matches[0];
    }

    private static Dictionary<string, object> ReadSingleRow(EqlNativeTable table)
    {
        string[] rows = table.Rows.Where(row => !string.IsNullOrWhiteSpace(row)).ToArray();
        if (rows.Length != 1)
        {
            throw new InvalidDataException($"Bảng {table.Name} cần đúng một dòng JSON cấu hình; tìm thấy {rows.Length}.");
        }

        var serializer = new JavaScriptSerializer();
        return serializer.Deserialize<Dictionary<string, object>>(rows[0])
            ?? throw new InvalidDataException($"Dòng cấu hình của bảng {table.Name} không phải JSON object.");
    }

    private static void ReplaceSingleRow(EqlNativeTable table, Dictionary<string, object> value)
    {
        int rowIndex = table.Rows.FindIndex(row => !string.IsNullOrWhiteSpace(row));
        if (rowIndex < 0 || table.Rows.Count(row => !string.IsNullOrWhiteSpace(row)) != 1)
        {
            throw new InvalidDataException($"Bảng {table.Name} cần đúng một dòng JSON cấu hình để lưu.");
        }

        table.Rows[rowIndex] = new JavaScriptSerializer().Serialize(value);
    }

    private static Dictionary<string, object> GetObject(Dictionary<string, object> source, string key)
    {
        if (GetOptionalObject(source, key) is Dictionary<string, object> value)
        {
            return value;
        }

        throw new InvalidDataException($"Thiếu object '{key}' trong cấu hình EQL26.");
    }

    private static object? GetOptionalObject(Dictionary<string, object> source, string key) =>
        source.TryGetValue(key, out object? value) ? value : null;

    private static int GetInt(Dictionary<string, object> source, string key) =>
        Convert.ToInt32(GetValue(source, key), System.Globalization.CultureInfo.InvariantCulture);

    private static decimal GetDecimal(Dictionary<string, object> source, string key) =>
        Convert.ToDecimal(GetValue(source, key), System.Globalization.CultureInfo.InvariantCulture);

    private static bool GetBool(Dictionary<string, object> source, string key) =>
        Convert.ToBoolean(GetValue(source, key), System.Globalization.CultureInfo.InvariantCulture);

    private static bool GetBoolOrDefault(Dictionary<string, object> source, string key, bool defaultValue) =>
        source.TryGetValue(key, out object? value)
            ? Convert.ToBoolean(value, System.Globalization.CultureInfo.InvariantCulture)
            : defaultValue;

    private static decimal GetDecimalOrDefault(Dictionary<string, object> source, string key, decimal defaultValue) =>
        source.TryGetValue(key, out object? value)
            ? Convert.ToDecimal(value, System.Globalization.CultureInfo.InvariantCulture)
            : defaultValue;

    private static object GetValue(Dictionary<string, object> source, string key) =>
        source.TryGetValue(key, out object? value) && value is not null
            ? value
            : throw new InvalidDataException($"Thiếu trường '{key}' trong cấu hình EQL26.");

    private static void Set(Dictionary<string, object> target, string key, object value) => target[key] = value;

    private static string SoilLabel(int id) => id switch
    {
        1 => "A", 2 => "B", 3 => "C", 4 => "D", 5 => "E",
        _ => throw new InvalidDataException($"Mã loại nền đất EQL26 không hợp lệ: {id}.")
    };

    private static int SoilId(string label) => label switch
    {
        "A" => 1, "B" => 2, "C" => 3, "D" => 4, "E" => 5,
        _ => throw new InvalidDataException($"Loại nền đất không được hỗ trợ: {label}.")
    };

    private static string ConsequenceLabel(int id) => id switch
    {
        0 => "C1", 1 => "C2", 2 => "C3-a", 3 => "C3-b",
        _ => throw new InvalidDataException($"Mã cấp hậu quả EQL26 không hợp lệ: {id}.")
    };

    private static int ConsequenceId(string label) => label switch
    {
        "C1" => 0, "C2" => 1, "C3-a" => 2, "C3-b" => 3,
        _ => throw new InvalidDataException($"Cấp hậu quả không được hỗ trợ: {label}.")
    };

    private static string DuctilityLabel(int id) => id switch
    {
        1 => "DCM", 2 => "DCH", 3 => "DCL",
        _ => throw new InvalidDataException($"Mã cấp dẻo EQL26 không hợp lệ: {id}.")
    };

    private static int DuctilityId(string label) => label switch
    {
        "DCM" => 1, "DCH" => 2, "DCL" => 3,
        _ => throw new InvalidDataException($"Cấp dẻo không được hỗ trợ: {label}.")
    };

    private static int EarthquakeDuctilityId(string label) => label switch
    {
        "DCL" => 0, "DCM" => 1, "DCH" => 2,
        _ => throw new InvalidDataException($"Cấp dẻo không được hỗ trợ: {label}.")
    };

    private static string StructuralCharacteristicId(int id) => id switch
    {
        1 => "HE_KHUNG", 2 => "HE_TUONG_GHEP", 3 => "HE_TUONG_KHONG_GHEP",
        4 => "HE_DE_XOAN", 5 => "HE_CON_LAC_NGUOC",
        _ => throw new InvalidDataException($"Mã đặc điểm kết cấu EQL26 không hợp lệ: {id}.")
    };

    private static int StructuralCharacteristicId(string id) => id switch
    {
        "HE_KHUNG" => 1, "HE_TUONG_GHEP" => 2, "HE_TUONG_KHONG_GHEP" => 3,
        "HE_DE_XOAN" => 4, "HE_CON_LAC_NGUOC" => 5,
        _ => throw new InvalidDataException($"Đặc điểm hệ kết cấu không được hỗ trợ: {id}.")
    };

    private static string CalculationMethodId(int id) => id switch
    {
        0 => "GIA_TRI_PHO", 1 => "TINH_LUC_NGANG_TUONG_DUONG", 2 => "PHAN_TICH_PHO_PHAN_UNG",
        _ => throw new InvalidDataException($"Mã phương pháp tính EQL26 không hợp lệ: {id}.")
    };

    private static int CalculationMethodNumericId(string id) => id switch
    {
        "GIA_TRI_PHO" => 0, "TINH_LUC_NGANG_TUONG_DUONG" => 1, "PHAN_TICH_PHO_PHAN_UNG" => 2,
        _ => throw new InvalidDataException($"Phương pháp tính không được hỗ trợ: {id}.")
    };
}
