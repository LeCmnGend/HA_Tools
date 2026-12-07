using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace HA_STK;

// The field layout matches HA_STK/HA STK/StkFile.cs and the original CAD reader.
// Record kinds 1 and 2 are the component header and statistics rows consumed by
// StkTableDrawModule.olvX2WNMIW/BdtXUA1t1e in the original DLL.
internal sealed class StkRecord
{
    internal int RecordKind { get; }
    internal string Label { get; }
    internal int ElementTypeCode { get; }
    internal int Quantity { get; }
    internal decimal MoValue { get; }
    internal decimal Length1 { get; }
    internal decimal Length2 { get; }
    internal decimal Length3 { get; }
    internal decimal Length4 { get; }
    internal int LengthValue { get; }

    internal StkRecord(
        int recordKind,
        string label,
        int elementTypeCode,
        int quantity,
        decimal moValue,
        decimal length1,
        decimal length2,
        decimal length3,
        decimal length4,
        int lengthValue)
    {
        RecordKind = recordKind;
        Label = label;
        ElementTypeCode = elementTypeCode;
        Quantity = quantity;
        MoValue = moValue;
        Length1 = length1;
        Length2 = length2;
        Length3 = length3;
        Length4 = length4;
        LengthValue = lengthValue;
    }
}

internal sealed class StkComponentGroup
{
    internal StkRecord Header { get; }
    internal List<StkRecord> Details { get; } = new List<StkRecord>();

    internal StkComponentGroup(StkRecord header) => Header = header;
}

internal sealed class StkFileReadResult
{
    internal List<StkRecord> Records { get; }
    internal List<StkComponentGroup> Groups { get; }
    internal List<StkRecord> UngroupedRecords { get; }
    internal int RecordCount => Records.Count;

    internal StkFileReadResult(
        List<StkRecord> records,
        List<StkComponentGroup> groups,
        List<StkRecord> ungroupedRecords)
    {
        Records = records;
        Groups = groups;
        UngroupedRecords = ungroupedRecords;
    }
}

internal static class StkFileReader
{
    private const int RecordSize = 146;
    private const int NameSize = 50;
    private static readonly Encoding Ansi = CreateAnsiEncoding();

    private static Encoding CreateAnsiEncoding()
    {
#if NET10_0_OR_GREATER
        // Evidence: net10 requires the local CodePages provider before resolving Windows-1258.
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
#endif
        return Encoding.GetEncoding(1258);
    }

    public static StkFileReadResult Read(string path)
    {
        byte[] data = File.ReadAllBytes(path);
        if (data.Length % RecordSize != 0)
            throw new InvalidDataException("File .stk không đúng độ dài bản ghi 146 byte.");

        var records = new List<StkRecord>(data.Length / RecordSize);
        for (int offset = 0; offset < data.Length; offset += RecordSize)
        {
            records.Add(new StkRecord(
                ReadInt32(data, offset),
                ReadAnsiLabel(data, offset + 4),
                ReadInt32(data, offset + 54),
                ReadInt32(data, offset + 58),
                ReadDecimal(data, offset + 62),
                ReadDecimal(data, offset + 78),
                ReadDecimal(data, offset + 94),
                ReadDecimal(data, offset + 110),
                ReadDecimal(data, offset + 126),
                ReadInt32(data, offset + 142)));
        }

        return GroupRecords(records);
    }

    private static StkFileReadResult GroupRecords(List<StkRecord> records)
    {
        var groups = new List<StkComponentGroup>();
        var ungrouped = new List<StkRecord>();
        StkComponentGroup current = null;

        foreach (StkRecord record in records)
        {
            if (record.RecordKind == 1)
            {
                current = new StkComponentGroup(record);
                groups.Add(current);
            }
            else if (record.RecordKind == 2 && current != null)
            {
                current.Details.Add(record);
            }
            else
            {
                // Preserve rows the confirmed header/detail pattern cannot attach.
                ungrouped.Add(record);
            }
        }

        return new StkFileReadResult(records, groups, ungrouped);
    }

    private static int ReadInt32(byte[] data, int offset)
        => BitConverter.ToInt32(data, offset);

    private static string ReadAnsiLabel(byte[] data, int offset)
        => Ansi.GetString(data, offset, NameSize).TrimEnd(' ', '\0');

    private static decimal ReadDecimal(byte[] data, int offset)
    {
        int scale = data[offset + 2];
        if (scale > 28 || data[offset] != 0x0E)
            throw new InvalidDataException("Giá trị decimal không hợp lệ trong file .stk.");

        bool negative = (data[offset + 3] & 0x80) != 0;
        int hi = BitConverter.ToInt32(data, offset + 4);
        long lo = BitConverter.ToInt64(data, offset + 8);
        return new decimal(
            (int)(lo & 0xFFFFFFFF),
            (int)((lo >> 32) & 0xFFFFFFFF),
            hi,
            negative,
            (byte)scale);
    }
}
