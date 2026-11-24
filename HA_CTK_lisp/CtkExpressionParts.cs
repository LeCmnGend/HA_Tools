using System;
using System.Globalization;
using Microsoft.VisualBasic.CompilerServices;

namespace HA_CTK
{
    internal static class CtkExpressionParts
    {
        // ctk_common 008AA reduces the innermost parentheses before its flat arithmetic stages.
        internal static decimal SolveQuick(string text)
        {
            string value = text.Replace(" ", "");
            for (int pass = 0; pass <= 1000; pass++)
            {
                int open = value.LastIndexOf('(');
                if (open < 0) return Sum(value);
                int close = value.IndexOf(')', open + 1);
                if (close < 0) return Sum(value);
                string left = value.Substring(0, open);
                string right = value.Substring(close + 1);
                string result = Sum(value.Substring(open + 1, close - open - 1)).ToString(CultureInfo.InvariantCulture);
                if (left.Length > 0 && (char.IsDigit(left[left.Length - 1]) || left[left.Length - 1] == ')')) left += "*";
                if (right.Length > 0 && (char.IsDigit(right[0]) || right[0] == '(')) right = "*" + right;
                value = left + result + right;
            }
            return Sum(value);
        }

        // CTK 06000C9A removes spaces and passes expressions without '(' to Math_Single.
        internal static string SolveFlat(string text)
        {
            string compact = text.Replace(" ", "");
            if (compact.IndexOf('(') >= 0) throw new NotSupportedException("Bieu thuc co ngoac chua duoc xac minh.");
            return Conversions.ToString(Sum(compact));
        }

        // The original Math_Single path first reduces innermost parentheses,
        // then re-enters the same flat arithmetic stages.  Expose that path
        // to the form instead of rejecting a valid expression at the UI edge.
        internal static string Solve(string text)
        {
            return Conversions.ToString(SolveQuick(text));
        }

        // CTK 06000C9D converts each division through Double before constructing Decimal.
        internal static decimal Divide(string text)
        {
            string[] values = text.Split('/');
            decimal result = new decimal(Conversions.ToDouble(values[0]));
            for (int i = 1; i < values.Length; i++)
                result = new decimal(Convert.ToDouble(result) / Conversions.ToDouble(values[i]));
            return result;
        }

        // CTK 06000C9C multiplies the results of the division stage as Decimal.
        internal static decimal Multiply(string text)
        {
            string[] values = text.Split('*');
            decimal result = Divide(values[0]);
            for (int i = 1; i < values.Length; i++)
                result = decimal.Multiply(result, Divide(values[i]));
            return result;
        }

        // CTK 06000C9B rewrites minus signs before splitting and adding Decimal terms.
        internal static decimal Sum(string text)
        {
            string[] values = text.Replace("-", "+-").Split('+');
            decimal result = decimal.Zero;
            foreach (string value in values)
                result = decimal.Add(result, Multiply(value));
            return result;
        }
    }
}
