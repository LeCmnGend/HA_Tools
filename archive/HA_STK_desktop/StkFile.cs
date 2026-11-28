using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace HA_STK
{
    // One .stk row. Field meaning from KCS_STK_FileService.cs (source_M): cSTR_STK_Info.
    internal sealed class StkRecord
    {
        public int DataType;      // 1 = Ten_Cau_Kien (component name row), 2 = Thong_Ke (statistic row)
        public string Label;      // type 1: component name; type 2: Số hiệu
        public int TypeId;        // steel type (typeid), type 2 only
        public int SL;            // Số lượng
        public decimal Mo;        // mo (kg/m)
        public decimal[] Sizes = new decimal[4];   // size1..size4 (S1..S4)
        public int L;             // L
    }

    // Binary .stk: VB Random file of struct STR_Thong_Ke_Info_Old_Binary (Import_from_stk, KCS_STK_FileService.cs).
    // Record of 146 bytes, little-endian:
    //   0   int32    A_Symbol -> DataType
    //   4   string50 B_Name   -> Label (space padded, ANSI cp1258)
    //   54  int32    C_Type   -> TypeId
    //   58  int32    D_SL     -> SL
    //   62  decimal  E_mo     -> Mo
    //   78  decimal  F_size1, 94 G_size2, 110 H_size3, 126 I_size4
    //   142 int32    J_L      -> L
    // VB DECIMAL (16 bytes): [0]=0x0E, [1]=0, [2]=scale, [3]=sign (0x80 = negative), [4..7]=hi32, [8..15]=lo64.
    // Verified: encoding the rows of sample sss.stk reproduces its 584 bytes exactly.
    internal static class StkFile
    {
        private const int RecordSize = 146;
        private const int NameSize = 50;
        private static readonly Encoding Ansi = Encoding.GetEncoding(1258);

        public static List<StkRecord> Read(string path)
        {
            var data = File.ReadAllBytes(path);
            if (data.Length % RecordSize != 0)
                throw new InvalidDataException("File .stk không đúng độ dài bản ghi (146 byte).");

            var list = new List<StkRecord>();
            for (int o = 0; o < data.Length; o += RecordSize)
            {
                var r = new StkRecord
                {
                    DataType = BitConverter.ToInt32(data, o),
                    Label = Ansi.GetString(data, o + 4, NameSize).TrimEnd(' ', '\0'),
                    TypeId = BitConverter.ToInt32(data, o + 54),
                    SL = BitConverter.ToInt32(data, o + 58),
                    Mo = ReadDecimal(data, o + 62),
                    L = BitConverter.ToInt32(data, o + 142),
                };
                r.Sizes[0] = ReadDecimal(data, o + 78);
                r.Sizes[1] = ReadDecimal(data, o + 94);
                r.Sizes[2] = ReadDecimal(data, o + 110);
                r.Sizes[3] = ReadDecimal(data, o + 126);
                list.Add(r);
            }
            return list;
        }

        public static void Write(string path, IList<StkRecord> records)
        {
            var data = new byte[records.Count * RecordSize];
            for (int i = 0; i < records.Count; i++)
            {
                var r = records[i];
                int o = i * RecordSize;
                WriteInt(data, o, r.DataType);

                var name = Ansi.GetBytes(r.Label ?? "");
                int n = Math.Min(name.Length, NameSize);
                Array.Copy(name, 0, data, o + 4, n);
                for (int k = n; k < NameSize; k++) data[o + 4 + k] = 0x20;

                WriteInt(data, o + 54, r.TypeId);
                WriteInt(data, o + 58, r.SL);
                WriteDecimal(data, o + 62, r.Mo);
                for (int k = 0; k < 4; k++) WriteDecimal(data, o + 78 + 16 * k, r.Sizes[k]);
                WriteInt(data, o + 142, r.L);
            }
            File.WriteAllBytes(path, data);
        }

        private static decimal ReadDecimal(byte[] d, int o)
        {
            int scale = d[o + 2];
            if (scale > 28) throw new InvalidDataException("Giá trị decimal không hợp lệ trong file .stk.");
            bool negative = (d[o + 3] & 0x80) != 0;
            int hi = BitConverter.ToInt32(d, o + 4);
            long lo = BitConverter.ToInt64(d, o + 8);
            return new decimal((int)(lo & 0xFFFFFFFF), (int)((lo >> 32) & 0xFFFFFFFF), hi, negative, (byte)scale);
        }

        private static void WriteDecimal(byte[] d, int o, decimal v)
        {
            int[] bits = decimal.GetBits(v);   // lo, mid, hi, flags (scale in bits 16..23, sign in bit 31)
            d[o] = 0x0E;
            d[o + 1] = 0;
            d[o + 2] = (byte)((bits[3] >> 16) & 0xFF);
            d[o + 3] = (byte)(bits[3] < 0 ? 0x80 : 0);
            Array.Copy(BitConverter.GetBytes(bits[2]), 0, d, o + 4, 4);
            long lo = (uint)bits[0] | ((long)(uint)bits[1] << 32);
            Array.Copy(BitConverter.GetBytes(lo), 0, d, o + 8, 8);
        }

        private static void WriteInt(byte[] d, int o, int v)
        {
            Array.Copy(BitConverter.GetBytes(v), 0, d, o, 4);
        }
    }
}
