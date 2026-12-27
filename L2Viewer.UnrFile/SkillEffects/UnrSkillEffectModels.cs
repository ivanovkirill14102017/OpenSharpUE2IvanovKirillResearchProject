namespace L2Viewer.UnrFile;

public sealed class UnrSkillEffectStageObject
{
    public required string ObjectName { get; init; }
    public required string DeclaredClassName { get; init; }
    public string? SuperClassName { get; init; }
    public required IReadOnlyList<UnrSkillEffectLayerObject> Layers { get; init; }
}

public sealed class UnrSkillEffectLayerObject
{
    public required int ExportIndex { get; init; }
    public required string ObjectName { get; init; }
    public required string ClassName { get; init; }
    public string? LayerName { get; init; }
    public UnrFileObjectReference? StaticMeshReference { get; init; }
    public UnrFileObjectReference? TextureReference { get; init; }
    public required UnrFileObject Particle { get; init; }
}
