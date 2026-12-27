namespace L2Viewer.SceneDomain.Models;

public sealed class SceneMobSkillCatalogData
{
    public required IReadOnlyList<SceneMobSkillCatalogEntryData> Skills { get; init; }
}

public sealed class SceneMobSkillCatalogEntryData
{
    public required int SkillId { get; init; }
    public required string SkillName { get; init; }
    public required IReadOnlyList<SceneMobSkillTriggerData> Triggers { get; init; }
}
