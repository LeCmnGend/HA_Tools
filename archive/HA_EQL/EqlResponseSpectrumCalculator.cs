using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace HA_EQL;

internal sealed class EqlResponseSpectrumParameters
{
    public decimal AccelerationG { get; init; }
    public decimal GroundAcceleration { get; init; }
    public decimal ImportanceFactor { get; init; }
    public decimal DesignAcceleration { get; init; }
    public decimal S { get; init; }
    public decimal TB { get; init; }
    public decimal TC { get; init; }
    public decimal TD { get; init; }
    public decimal Q { get; init; }
}

[DataContract]
internal sealed class EqlResponseSpectrumPoint
{
    [DataMember(Order = 0)]
    public decimal Period { get; init; }

    [DataMember(Order = 1)]
    public decimal Sd { get; init; }
}

internal static class EqlResponseSpectrumCalculator
{
    private const decimal Gravity = 9.81m;

    public static EqlCalculationSnapshot CalculateSpectrum(EqlResponseSpectrumParameters p)
    {
        if (p.TB <= 0m || p.TC <= 0m || p.TD <= 0m || p.Q <= 0m)
            throw new InvalidOperationException("Thông số phổ không hợp lệ.");

        var result = new EqlCalculationSnapshot { Method = "GIA_TRI_PHO" };
        for (int i = 0; i <= 100; i++)
        {
            decimal period = i / 10m;
            decimal value;
            if (period < p.TB)
                value = p.DesignAcceleration * p.S * (2m / 3m + period / p.TB * (2.5m / p.Q - 2m / 3m));
            else if (period < p.TC)
                value = p.DesignAcceleration * p.S * 2.5m / p.Q;
            else if (period < p.TD)
                value = Math.Max(p.DesignAcceleration * p.S * 2.5m / p.Q * p.TC / period, 0.2m * p.DesignAcceleration);
            else
                value = Math.Max(p.DesignAcceleration * p.S * 2.5m / p.Q * p.TC * p.TD / (period * period), 0.2m * p.DesignAcceleration);
            result.SpectrumPoints.Add(new EqlResponseSpectrumPoint { Period = period, Sd = value });
        }
        return result;
    }

    public static EqlResponseSpectrumParameters CalculateParameters(
        EqlProvinceRecord province,
        EqlDistrictRecord district,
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
        decimal accelerationG = accelerationUseDefault
            ? district.AccelerationG
            : accelerationIsRealValue ? accelerationValue : accelerationValue / Gravity;
        decimal agR = accelerationG * Gravity;
        decimal gamma = GetImportanceFactor(consequenceClass);
        decimal ag = agR * gamma;
        (decimal s, decimal tb, decimal tc, decimal td) = GetSpectrumParameters(province.SpectrumType, soilType);
        decimal q = GetBehaviorFactor(ductilityClass, structuralCharacteristic, kw, regularityByElevation, regularityByPlan);

        return new EqlResponseSpectrumParameters
        {
            AccelerationG = accelerationG,
            GroundAcceleration = agR,
            ImportanceFactor = gamma,
            DesignAcceleration = ag,
            S = s,
            TB = tb,
            TC = tc,
            TD = td,
            Q = q
        };
    }

    private static decimal GetImportanceFactor(string consequenceClass)
    {
        return consequenceClass switch
        {
            "C1" => 0.8m,
            "C2" => 1m,
            "C3-a" => 1.2m,
            "C3-b" => 1.4m,
            _ => throw new InvalidOperationException("Cấp hậu quả công trình không hợp lệ.")
        };
    }

    private static (decimal S, decimal TB, decimal TC, decimal TD) GetSpectrumParameters(int spectrumType, string soilType)
    {
        return (spectrumType, soilType.ToUpper(CultureInfo.InvariantCulture)) switch
        {
            (1, "A") => (1.0m, 0.05m, 0.25m, 1.2m),
            (1, "B") => (1.35m, 0.05m, 0.25m, 1.2m),
            (1, "C") => (1.15m, 0.2m, 0.6m, 2.0m),
            (1, "D") => (1.8m, 0.1m, 0.3m, 2.0m),
            (1, "E") => (1.4m, 0.15m, 0.5m, 2.0m),
            (2, "A") => (1.0m, 0.05m, 0.25m, 1.2m),
            (2, "B") => (1.2m, 0.15m, 0.5m, 2.0m),
            (2, "C") => (1.15m, 0.2m, 0.8m, 2.0m),
            (2, "D") => (1.35m, 0.2m, 0.8m, 2.0m),
            (2, "E") => (1.6m, 0.05m, 0.25m, 1.2m),
            _ => throw new InvalidOperationException("Không có bộ thông số phổ cho loại phổ và nền đất đang chọn trong bảng gốc.")
        };
    }

    private static decimal GetBehaviorFactor(
        string ductilityClass,
        string structuralCharacteristic,
        decimal kw,
        bool regularityByElevation,
        bool regularityByPlan)
    {
        decimal alphaUAlpha1 = 1m;
        if (ductilityClass is "DCM" or "DCH")
        {
            alphaUAlpha1 = structuralCharacteristic switch
            {
                "Hệ khung, hoặc tương đương" => 1.3m,
                "Hệ tường, hoặc tương đương" => ductilityClass == "DCH" ? 1.1m : 1.2m,
                "Hệ tường không ghép" => ductilityClass == "DCH" ? 1.1m : 1m,
                _ => 1m
            };

            if (!regularityByPlan)
            {
                alphaUAlpha1 = (1m + alphaUAlpha1) / 2m;
            }
        }

        decimal q0 = ductilityClass switch
        {
            "DCL" => 1.5m,
            "DCM" => structuralCharacteristic switch
            {
                "Hệ khung, hoặc tương đương" => 3m * alphaUAlpha1,
                "Hệ tường, hoặc tương đương" => 3m * alphaUAlpha1,
                "Hệ tường không ghép" => 3m,
                "Hệ con lắc ngược" => 1.5m,
                "Hệ dễ xoắn" => 2m,
                _ => throw new InvalidOperationException("Đặc điểm hệ kết cấu không hợp lệ.")
            },
            "DCH" => structuralCharacteristic switch
            {
                "Hệ khung, hoặc tương đương" => 4.5m * alphaUAlpha1,
                "Hệ tường, hoặc tương đương" => 4.5m * alphaUAlpha1,
                "Hệ tường không ghép" => 4m * alphaUAlpha1,
                "Hệ con lắc ngược" => 2m,
                "Hệ dễ xoắn" => 3m,
                _ => throw new InvalidOperationException("Đặc điểm hệ kết cấu không hợp lệ.")
            },
            _ => throw new InvalidOperationException("Cấp dẻo công trình không hợp lệ.")
        };

        if ((ductilityClass is "DCM" or "DCH") && !regularityByElevation)
        {
            q0 *= 0.8m;
        }

        return Math.Max(q0 * kw, 1.5m);
    }
}
