using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using System;
using System.Collections.Generic;
using System.IO;

namespace HA_STK;

// Reconstructed from s5pLMNXC674X8JCFrhs:
// LmEX5xCRh8 creates a BlockReference in model space without changing scale;
// mYQXwuPwRR/hy1XJs8e4v create a BlockReference and then apply Scale3d.
// The block-definition name is deliberately supplied by the caller because
// the protected string resolver has not yielded a verified literal yet.
internal static class StkBlockInserter
{
    internal static bool EnsureDefinitionFromStyleDrawing(
        Database targetDatabase,
        string styleDrawingPath,
        string blockName,
        out bool imported,
        out string[] attributeTags,
        out string error)
    {
        imported = false;
        attributeTags = Array.Empty<string>();
        error = null;

        if (targetDatabase == null || string.IsNullOrWhiteSpace(blockName))
        {
            error = "Target drawing or block name is missing.";
            return false;
        }

        using (Transaction transaction = targetDatabase.TransactionManager.StartTransaction())
        {
            var targetBlocks = (BlockTable)transaction.GetObject(targetDatabase.BlockTableId, OpenMode.ForRead);
            if (TryResolve(targetBlocks, blockName, out ObjectId existingId))
            {
                var record = (BlockTableRecord)transaction.GetObject(existingId, OpenMode.ForRead);
                var tags = new List<string>();
                foreach (ObjectId entityId in record)
                    if (transaction.GetObject(entityId, OpenMode.ForRead) is AttributeDefinition definition)
                        tags.Add(definition.Tag);
                attributeTags = tags.ToArray();
                transaction.Commit();
                return true;
            }
        }

        if (string.IsNullOrWhiteSpace(styleDrawingPath) || !File.Exists(styleDrawingPath))
        {
            error = $"Style drawing is not present: {styleDrawingPath}";
            return false;
        }

        using (var styleDatabase = new Database(false, true))
        {
            styleDatabase.ReadDwgFile(
                styleDrawingPath,
                FileOpenMode.OpenForReadAndAllShare,
                false,
                null);
            styleDatabase.CloseInput(true);

            ObjectId sourceBlockId;
            using (Transaction transaction = styleDatabase.TransactionManager.StartTransaction())
            {
                BlockTable sourceBlocks = (BlockTable)transaction.GetObject(
                    styleDatabase.BlockTableId,
                    OpenMode.ForRead);
                if (!TryResolve(sourceBlocks, blockName, out sourceBlockId))
                {
                    error = $"Block '{blockName}' is not present in the style drawing.";
                    return false;
                }

                var tags = new List<string>();
                BlockTableRecord sourceRecord = (BlockTableRecord)transaction.GetObject(
                    sourceBlockId,
                    OpenMode.ForRead);
                foreach (ObjectId entityId in sourceRecord)
                {
                    if (transaction.GetObject(entityId, OpenMode.ForRead) is AttributeDefinition definition)
                        tags.Add(definition.Tag);
                }
                attributeTags = tags.ToArray();
            }

            var sourceIds = new ObjectIdCollection { sourceBlockId };
            styleDatabase.WblockCloneObjects(
                sourceIds,
                targetDatabase.BlockTableId,
                new IdMapping(),
                DuplicateRecordCloning.Ignore,
                false);
            imported = true;
        }

        if (HasDefinition(targetDatabase, blockName))
            return true;

        error = $"Block '{blockName}' could not be loaded from the style drawing.";
        return false;
    }

    private static bool HasDefinition(Database database, string blockName)
    {
        using (Transaction transaction = database.TransactionManager.StartTransaction())
        {
            BlockTable blocks = (BlockTable)transaction.GetObject(database.BlockTableId, OpenMode.ForRead);
            return TryResolve(blocks, blockName, out _);
        }
    }

    internal static bool TryResolve(BlockTable blocks, string blockName, out ObjectId blockDefinitionId)
    {
        if (blocks == null || string.IsNullOrWhiteSpace(blockName) || !blocks.Has(blockName))
        {
            blockDefinitionId = ObjectId.Null;
            return false;
        }

        blockDefinitionId = blocks[blockName];
        return !blockDefinitionId.IsNull;
    }

    internal static bool TryInsertNamed(
        Transaction transaction,
        BlockTable blocks,
        BlockTableRecord modelSpace,
        string blockName,
        Point3d position,
        decimal scale,
        out BlockReference blockReference)
    {
        if (!TryResolve(blocks, blockName, out ObjectId blockDefinitionId))
        {
            blockReference = null;
            return false;
        }

        blockReference = InsertScaled(transaction, modelSpace, blockDefinitionId, position, scale);
        return true;
    }

    internal static BlockReference InsertRoot(
        Transaction transaction,
        BlockTableRecord modelSpace,
        ObjectId blockDefinitionId,
        Point3d position)
    {
        BlockReference blockReference = new BlockReference(position, blockDefinitionId);
        modelSpace.AppendEntity(blockReference);
        transaction.AddNewlyCreatedDBObject(blockReference, true);
        return blockReference;
    }

    internal static BlockReference InsertScaled(
        Transaction transaction,
        BlockTableRecord modelSpace,
        ObjectId blockDefinitionId,
        Point3d position,
        decimal scale)
    {
        BlockReference blockReference = InsertRoot(transaction, modelSpace, blockDefinitionId, position);
        StkScale.Apply(blockReference, scale);
        return blockReference;
    }
}
