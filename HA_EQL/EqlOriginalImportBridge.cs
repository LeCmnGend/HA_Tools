using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;

namespace HA_EQL;

internal static class EqlOriginalImportBridge
{
    private const string OriginalExecutable = @"C:\KetcauSoft\EQL 2026\EQL 2026.exe";
    private static readonly object AssemblyLock = new object();
    private static Assembly? _originalAssembly;

    static EqlOriginalImportBridge()
    {
        AppDomain.CurrentDomain.AssemblyResolve += ResolveOriginalDependency;
    }

    internal static IReadOnlyList<string> ListMdbModalCases(string filePath)
    {
        Type reader = GetOriginalType("EQL_2026.EqlMdbReader");
        MethodInfo listCases = FindStaticMethod(reader, "ListModalCases", typeof(string));
        object? result = Invoke(listCases, null, filePath);
        return ((IEnumerable)result!).Cast<object>().Select(value => Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty).ToArray();
    }

    internal static EqlStructuralModel ReadMdb(string filePath, string modalCase)
    {
        Type reader = GetOriginalType("EQL_2026.EqlMdbReader");
        MethodInfo read = FindStaticMethod(reader, "Read", typeof(string), typeof(string));
        object originalModel = Invoke(read, null, filePath, modalCase)!;
        return ConvertOriginalModel(originalModel);
    }

    internal static async Task<EqlStructuralModel> ReadEtabsAsync(Window owner)
    {
        Type importer = GetOriginalType("EQL_2026.EqlEtabsImport");
        MethodInfo readAsync = FindStaticMethod(importer, "ReadAsync", typeof(Window));
        object taskObject = Invoke(readAsync, null, owner)!;
        if (taskObject is not Task task)
        {
            throw new InvalidOperationException("Bộ đọc ETABS gốc không trả về tác vụ đọc dữ liệu.");
        }

        await task.ConfigureAwait(true);
        object originalModel = taskObject.GetType().GetProperty("Result")?.GetValue(taskObject)
            ?? throw new InvalidDataException("ETABS không trả về mô hình tầng và dao động.");
        return ConvertOriginalModel(originalModel);
    }

    private static EqlStructuralModel ConvertOriginalModel(object originalModel)
    {
        Type selection = GetOriginalType("EQL_2026.EqlMdbSelection");
        Type commonTypes = GetOriginalType("kcs_common.clsSYS_TYPE");
        Type modeInfoType = commonTypes.GetNestedType("cSTR_Mode_Info", BindingFlags.Public | BindingFlags.NonPublic)
            ?? throw new MissingMemberException(commonTypes.FullName, "cSTR_Mode_Info");
        Type buildingModeType = commonTypes.GetNestedType("cSTR_Building_Mode", BindingFlags.Public | BindingFlags.NonPublic)
            ?? throw new MissingMemberException(commonTypes.FullName, "cSTR_Building_Mode");

        IList modes = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(modeInfoType))!;
        IList shapes = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(buildingModeType))!;
        MethodInfo prepare = selection.GetMethod(
            "Prepare",
            BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
            binder: null,
            types: new[] { originalModel.GetType(), modes.GetType(), shapes.GetType() },
            modifiers: null)
            ?? throw new MissingMethodException(selection.FullName, "Prepare");
        Invoke(prepare, null, originalModel, modes, shapes);

        object storyDatabase = GetMember(originalModel, "Stories")!;
        var stories = ((IEnumerable)storyDatabase).Cast<object>()
            .Select(story => new EqlStructuralStory
            {
                Id = GetInt(story, "id"),
                Name = GetString(story, "label"),
                Mass = GetDecimal(story, "Mass")
            })
            .OrderBy(story => story.Id)
            .ToArray();

        var shapeRows = shapes.Cast<object>().ToArray();
        var structuralModes = modes.Cast<object>()
            .Select(mode =>
            {
                int modeId = GetInt(mode, "mode_id");
                string direction = GetString(mode, "dir");
                if (direction.EndsWith("X", StringComparison.OrdinalIgnoreCase)) direction = "X";
                else if (direction.EndsWith("Y", StringComparison.OrdinalIgnoreCase)) direction = "Y";
                else throw new InvalidDataException($"Hướng mode {modeId} từ dữ liệu gốc không phải X/Y.");

                var shapeByStoryId = shapeRows
                    .Where(shape => GetInt(shape, "mode_id") == modeId)
                    .ToDictionary(
                        shape => GetInt(shape, "order_id"),
                        shape => GetDecimal(shape, "u"));

                return new EqlStructuralMode
                {
                    Id = modeId,
                    Direction = direction,
                    Period = GetDecimal(mode, "period"),
                    ShapeByStoryId = shapeByStoryId
                };
            })
            .ToArray();

        if (stories.Length == 0 || structuralModes.Length == 0)
        {
            throw new InvalidDataException("Bộ đọc gốc không tạo được danh sách tầng, khối lượng và mode đã chọn.");
        }

        return new EqlStructuralModel { Stories = stories.ToList(), Modes = structuralModes.ToList() };
    }

    internal static Type GetOriginalType(string typeName)
    {
        Assembly assembly;
        lock (AssemblyLock)
        {
            if (_originalAssembly is null)
            {
                if (!File.Exists(OriginalExecutable))
                {
                    throw new FileNotFoundException(
                        "Không tìm thấy EQL 2026 gốc. Bộ đọc MDB/ETABS được lấy trực tiếp từ bản cài gốc.",
                        OriginalExecutable);
                }

                _originalAssembly = Assembly.LoadFrom(OriginalExecutable);
            }

            assembly = _originalAssembly;
        }

        Type? resolved = assembly.GetType(typeName, throwOnError: false, ignoreCase: false)
            ?? AppDomain.CurrentDomain.GetAssemblies()
                .Select(loaded => loaded.GetType(typeName, throwOnError: false, ignoreCase: false))
                .FirstOrDefault(type => type is not null);
        return resolved ?? throw new TypeLoadException($"Không tìm thấy kiểu {typeName} trong bộ EQL gốc.");
    }

    private static Assembly? ResolveOriginalDependency(object? sender, ResolveEventArgs args)
    {
        string? directory = Path.GetDirectoryName(OriginalExecutable);
        if (string.IsNullOrEmpty(directory))
        {
            return null;
        }

        string dependencyPath = Path.Combine(directory, new AssemblyName(args.Name).Name + ".dll");
        return File.Exists(dependencyPath) ? Assembly.LoadFrom(dependencyPath) : null;
    }

    private static MethodInfo FindStaticMethod(Type type, string name, params Type[] parameterTypes)
    {
        return type.GetMethod(
            name,
            BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
            binder: null,
            types: parameterTypes,
            modifiers: null)
            ?? throw new MissingMethodException(type.FullName, name);
    }

    private static object? Invoke(MethodInfo method, object? target, params object?[] arguments)
    {
        try
        {
            return method.Invoke(target, arguments);
        }
        catch (TargetInvocationException exception) when (exception.InnerException is not null)
        {
            throw exception.InnerException;
        }
    }

    private static object? GetMember(object target, string name)
    {
        Type type = target.GetType();
        return type.GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(target)
            ?? type.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(target);
    }

    private static int GetInt(object target, string name) => Convert.ToInt32(GetMember(target, name), CultureInfo.InvariantCulture);

    private static decimal GetDecimal(object target, string name) => Convert.ToDecimal(GetMember(target, name), CultureInfo.InvariantCulture);

    private static string GetString(object target, string name) => Convert.ToString(GetMember(target, name), CultureInfo.InvariantCulture) ?? string.Empty;
}
