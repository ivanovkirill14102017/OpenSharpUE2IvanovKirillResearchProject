namespace L2Viewer.SceneDomain.Models;

public sealed class SceneAbnormalEffectCatalogData
{
    public required IReadOnlyList<SceneAbnormalEffectData> Effects { get; init; }
}

public sealed class SceneAbnormalEffectData
{
    // Bit in the abnormal-effect mask received for a character or NPC.
    public required uint Mask { get; init; }
    public required string ClientClassName { get; init; }
    // Classes referenced directly by this client's FNAbnormalStat_*::Update.
    // An empty list does not imply that the native state has no visible behavior.
    public required IReadOnlyList<SceneAbnormalEmitterData> Emitters { get; init; }
}

public sealed class SceneAbnormalEmitterData
{
    public required SceneResourceLocation Resource { get; init; }
    public required SceneParticleEmitterData Emitter { get; init; }
}
