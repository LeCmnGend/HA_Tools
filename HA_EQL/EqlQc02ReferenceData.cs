using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace HA_EQL;

internal sealed class EqlProvinceRecord
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SpectrumType { get; set; }
}

internal sealed class EqlDistrictRecord
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string AdministrativeDescription { get; set; } = string.Empty;
    public decimal AccelerationG { get; set; }
    public string SeismicZone { get; set; } = string.Empty;
    public int ProvinceId { get; set; }
}

internal sealed class EqlQc02ReferenceData
{
    private EqlQc02ReferenceData(
        IReadOnlyList<EqlProvinceRecord> provinces,
        IReadOnlyList<EqlDistrictRecord> districts)
    {
        Provinces = provinces;
        Districts = districts;
    }

    public IReadOnlyList<EqlProvinceRecord> Provinces { get; }
    public IReadOnlyList<EqlDistrictRecord> Districts { get; }

    public static EqlQc02ReferenceData Load(string baseDirectory)
    {
        string path = Path.Combine(baseDirectory, "Assets", "original", "data", "QC022022 Default.txt");
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Không tìm thấy bảng địa danh QC02 gốc.", path);
        }

        var provinces = new List<EqlProvinceRecord>();
        var districts = new List<EqlDistrictRecord>();
        string section = string.Empty;

        foreach (string rawLine in File.ReadLines(path))
        {
            string line = rawLine.Trim();
            if (line.Length == 0)
            {
                continue;
            }

            if (line.StartsWith("TABLE*", StringComparison.Ordinal))
            {
                section = line.Substring("TABLE*".Length).Trim();
                continue;
            }

            string[] fields = line.Split('$');
            if (section.Equals("Tinh thanh", StringComparison.OrdinalIgnoreCase))
            {
                if (fields.Length < 3)
                {
                    continue;
                }

                provinces.Add(new EqlProvinceRecord
                {
                    Id = ParseInt(fields[0]),
                    Name = fields[1],
                    SpectrumType = ParseInt(fields[2])
                });
            }
            else if (section.Equals("Quan huyen", StringComparison.OrdinalIgnoreCase))
            {
                if (fields.Length < 6)
                {
                    continue;
                }

                districts.Add(new EqlDistrictRecord
                {
                    Id = ParseInt(fields[0]),
                    Name = fields[1],
                    AdministrativeDescription = fields[2],
                    AccelerationG = decimal.Parse(fields[3], NumberStyles.Number, CultureInfo.InvariantCulture),
                    SeismicZone = fields[4],
                    ProvinceId = ParseInt(fields[5])
                });
            }
        }

        if (provinces.Count == 0 || districts.Count == 0 ||
            provinces.Any(item => item.Id <= 0 || string.IsNullOrWhiteSpace(item.Name)) ||
            districts.Any(item => item.Id <= 0 || item.ProvinceId <= 0 || string.IsNullOrWhiteSpace(item.Name)) ||
            provinces.Select(item => item.Id).Distinct().Count() != provinces.Count ||
            districts.Select(item => item.Id).Distinct().Count() != districts.Count)
        {
            throw new InvalidDataException("Bảng địa danh QC02 gốc thiếu dữ liệu hoặc có mã trùng.");
        }

        return new EqlQc02ReferenceData(provinces, districts);
    }

    private static int ParseInt(string value) => int.Parse(value, NumberStyles.Integer, CultureInfo.InvariantCulture);
}
