using System.Collections.Generic;
using System.Runtime.Serialization;

namespace HA_EQL;

[DataContract]
internal sealed class EqlStructuralModel
{
    [DataMember(Order = 0)]
    public List<EqlStructuralStory> Stories { get; set; } = new();

    [DataMember(Order = 1)]
    public List<EqlStructuralMode> Modes { get; set; } = new();
}

[DataContract]
internal sealed class EqlStructuralStory
{
    [DataMember(Order = 0)]
    public int Id { get; set; }

    [DataMember(Order = 1)]
    public string Name { get; set; } = string.Empty;

    [DataMember(Order = 2)]
    public decimal Mass { get; set; }
}

[DataContract]
internal sealed class EqlStructuralMode
{
    [DataMember(Order = 0)]
    public int Id { get; set; }

    [DataMember(Order = 1)]
    public string Direction { get; set; } = string.Empty;

    [DataMember(Order = 2)]
    public decimal Period { get; set; }

    [DataMember(Order = 3)]
    public Dictionary<int, decimal> ShapeByStoryId { get; set; } = new();
}

[DataContract]
internal sealed class EqlStructuralForceResult
{
    [DataMember(Order = 0)]
    public string Story { get; set; } = string.Empty;

    [DataMember(Order = 1)]
    public string Direction { get; set; } = string.Empty;

    [DataMember(Order = 2)]
    public string Mode { get; set; } = string.Empty;

    [DataMember(Order = 3)]
    public decimal Mass { get; set; }

    [DataMember(Order = 4)]
    public decimal Force { get; set; }
}
