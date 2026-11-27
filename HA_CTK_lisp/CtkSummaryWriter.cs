using System;
using System.Collections.Generic;
using System.Globalization;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Microsoft.VisualBasic.CompilerServices;

namespace HA_CTK
{
    internal static class CtkSummaryWriter
    {
        internal static int UpdateSummaries(Document document, ObjectId[] selected, HaCtkSettings settings)
        {
            var points = new List<Point3d>();
            var blockIds = new List<ObjectId>();
            var blockNames = new List<string>();
            decimal textHeight = 0m;
            using (var transaction = document.Database.TransactionManager.StartTransaction())
            {
                var first = (BlockReference)transaction.GetObject(selected[0], OpenMode.ForRead);
                foreach (ObjectId id in first.AttributeCollection)
                    textHeight = Convert.ToDecimal(((AttributeReference)transaction.GetObject(id, OpenMode.ForRead)).Height);

                foreach (ObjectId id in selected)
                {
                    var block = (BlockReference)transaction.GetObject(id, OpenMode.ForRead);
                    string name = block.Name;
                    if (name.StartsWith("TK_", StringComparison.Ordinal) || name.StartsWith("CTK_THKL", StringComparison.Ordinal))
                    {
                        points.Add(block.Position);
                        blockIds.Add(id);
                        blockNames.Add(name);
                    }
                }
                transaction.Commit();
            }
            var groups = GroupByPosition(points, textHeight);
            SortPositionGroups(groups, points);
            var ordered = new List<int>();
            foreach (var group in groups) ordered.AddRange(group);

            // C49 initializes the range at zero and resets it on the first row after a summary.
            int start = 0;
            bool afterSummary = false;
            int updated = 0;
            for (int index = 0; index < ordered.Count; index++)
            {
                int item = ordered[index];
                string name = blockNames[item];
                if (name == "CTK_THKL" || name == "CTK_THKL2")
                {
                    var masses = new SortedDictionary<int, decimal>();
                    using (var transaction = document.Database.TransactionManager.StartTransaction())
                    {
                        for (int row = start; row < index; row++)
                        {
                            var block = (BlockReference)transaction.GetObject(blockIds[ordered[row]], OpenMode.ForRead);
                            decimal diameter = 0m, mass = 0m;
                            foreach (ObjectId attributeId in block.AttributeCollection)
                            {
                                var attribute = (AttributeReference)transaction.GetObject(attributeId, OpenMode.ForRead);
                                if (attribute.Tag == "DK") diameter = Conversions.ToDecimal(attribute.TextString);
                                else if (attribute.Tag == "TL") mass = Conversions.ToDecimal(attribute.TextString);
                            }
                            int key = Convert.ToInt32(Math.Round(Convert.ToDouble(diameter)));
                            mass = new decimal(Convert.ToDouble(mass)); // C4E returns Point2d; C4A converts its Y back to decimal.
                            if (masses.TryGetValue(key, out decimal previous)) masses[key] = previous + mass;
                            else
                            {
                                // C4A uses slots 1 through 10 of arrays with length 11.
                                if (masses.Count == 10) throw new IndexOutOfRangeException();
                                masses.Add(key, mass);
                            }
                        }
                        transaction.Commit();
                    }
                    if (name == "CTK_THKL")
                    {
                        double low = 0, middle = 0, high = 0;
                        foreach (var pair in masses)
                        {
                            if (pair.Key <= 10) low += Convert.ToDouble(pair.Value);
                            else if (pair.Key <= 18) middle += Convert.ToDouble(pair.Value);
                            else high += Convert.ToDouble(pair.Value);
                        }
                        UpdateGrouped(document, blockIds[item], Convert.ToDecimal(low), Convert.ToDecimal(middle), Convert.ToDecimal(high), settings.SummaryRoundingDigits);
                    }
                    else
                    {
                        // REA 06000D18 proves Fi_Mass_Text is a caret-delimited
                        // concatenation of "symbol + diameter + ': ' + rounded mass".
                        var entries = new List<string>();
                        foreach (var pair in masses)
                            entries.Add(settings.DiameterSymbol + Conversions.ToString(pair.Key) + ": " + Math.Round(pair.Value, settings.SummaryRoundingDigits).ToString("F" + settings.SummaryRoundingDigits, CultureInfo.CurrentCulture));
                        UpdateByDiameter(document, blockIds[item], string.Join("^", entries));
                    }
                    updated++;
                    // Consecutive summaries keep the same start index (C49 states 76 and 78).
                    afterSummary = true;
                }
                else if (afterSummary)
                {
                    start = index;
                    afterSummary = false;
                }
            }
            return updated;
        }

        // C49 compares X against the first block of every existing group.
        internal static List<List<int>> GroupByPosition(IReadOnlyList<Point3d> positions, decimal firstTextHeight)
        {
            var groups = new List<List<int>>();
            double tolerance = Convert.ToDouble(decimal.Divide(firstTextHeight, 3m));
            for (int index = 0; index < positions.Count; index++)
            {
                bool matched = false;
                foreach (var group in groups)
                {
                    if (Math.Abs(positions[index].X - positions[group[0]].X) <= tolerance)
                    {
                        group.Add(index);
                        matched = true;
                    }
                }
                if (!matched) groups.Add(new List<int> { index });
            }
            return groups;
        }

        // C49 sorts groups by their first X, then each group by descending Y.
        internal static void SortPositionGroups(List<List<int>> groups, IReadOnlyList<Point3d> positions)
        {
            for (int i = 0; i < groups.Count - 1; i++)
                for (int j = i + 1; j < groups.Count; j++)
                    if (positions[groups[i][0]].X > positions[groups[j][0]].X)
                    {
                        var group = groups[i];
                        groups[i] = groups[j];
                        groups[j] = group;
                    }

            foreach (var group in groups)
                for (int i = 0; i < group.Count - 1; i++)
                    for (int j = i + 1; j < group.Count; j++)
                        if (positions[group[i]].Y < positions[group[j]].Y)
                        {
                            int index = group[i];
                            group[i] = group[j];
                            group[j] = index;
                        }
        }

        // D01 writes the three precomputed masses into an existing CTK_THKL block.
        internal static void UpdateGrouped(Document document, ObjectId blockId, decimal mass1, decimal mass2, decimal mass3, int digits)
        {
            using (document.LockDocument())
            using (var transaction = document.Database.TransactionManager.StartTransaction())
            {
                var block = (BlockReference)transaction.GetObject(blockId, OpenMode.ForRead);
                foreach (ObjectId id in block.AttributeCollection)
                {
                    var attribute = (AttributeReference)transaction.GetObject(id, OpenMode.ForWrite);
                    switch (attribute.Tag)
                    {
                        case "TL1": attribute.TextString = Math.Round(mass1, digits).ToString("F" + digits, CultureInfo.CurrentCulture); break;
                        case "TL2": attribute.TextString = Math.Round(mass2, digits).ToString("F" + digits, CultureInfo.CurrentCulture); break;
                        case "TL3": attribute.TextString = Math.Round(mass3, digits).ToString("F" + digits, CultureInfo.CurrentCulture); break;
                    }
                }
                transaction.Commit();
            }
        }

        // D03 clears all attributes before writing the first ten diameter entries.
        internal static void UpdateByDiameter(Document document, ObjectId blockId, string diameterMassText)
        {
            string[] entries = diameterMassText.Split('^');
            using (document.LockDocument())
            using (var transaction = document.Database.TransactionManager.StartTransaction())
            {
                var block = (BlockReference)transaction.GetObject(blockId, OpenMode.ForRead);
                foreach (ObjectId id in block.AttributeCollection)
                    ((AttributeReference)transaction.GetObject(id, OpenMode.ForWrite)).TextString = "";
                foreach (ObjectId id in block.AttributeCollection)
                {
                    var attribute = (AttributeReference)transaction.GetObject(id, OpenMode.ForWrite);
                    for (int i = 0; i < 10 && i < entries.Length; i++)
                    {
                        if (attribute.Tag == "TL" + (i + 1).ToString())
                        {
                            attribute.TextString = entries[i];
                            break;
                        }
                    }
                }
                transaction.Commit();
            }
        }
    }
}
