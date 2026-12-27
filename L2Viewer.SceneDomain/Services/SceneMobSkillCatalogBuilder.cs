using L2Viewer.DatFile;
using L2Viewer.SceneDomain.Models;

namespace L2Viewer.SceneDomain.Services;

public sealed class SceneMobSkillCatalogBuilder
{
    public SceneMobSkillCatalogData Build(string clientRoot)
    {
        if (string.IsNullOrWhiteSpace(clientRoot))
        {
            throw new ArgumentException("Client root is required.", nameof(clientRoot));
        }

        var systemRoot = Path.Combine(Path.GetFullPath(clientRoot), "system");
        var mobPath = Path.Combine(systemRoot, "MobSkillAnimgrp.dat");
        var namePath = Path.Combine(systemRoot, "skillname-e.dat");
        var mobRows = DatFileReader.ReadDocument<MobSkillAnimGrpDatDocument>(mobPath).Entries;
        var names = DatFileReader.ReadDocument<SkillNameDatDocument>(namePath).Entries
            .GroupBy(x => x.SkillId)
            .ToDictionary(x => x.Key, x => x.OrderBy(y => y.SkillLevel).First().Name);

        return new SceneMobSkillCatalogData
        {
            Skills = mobRows.GroupBy(x => x.SkillId)
                .Select(group => new SceneMobSkillCatalogEntryData
                {
                    SkillId = group.Key,
                    SkillName = names.TryGetValue(group.Key, out var name) && !string.IsNullOrWhiteSpace(name)
                        ? name
                        : group.First().SkillName,
                    Triggers = group.OrderBy(x => x.NpcName, StringComparer.OrdinalIgnoreCase)
                        .ThenBy(x => x.NpcId)
                        .ThenBy(x => x.SequenceName, StringComparer.OrdinalIgnoreCase)
                        .Select(x => new SceneMobSkillTriggerData
                        {
                            NpcId = x.NpcId,
                            SkillId = x.SkillId,
                            SequenceName = x.SequenceName,
                            SkillName = x.SkillName,
                            NpcName = x.NpcName,
                            NpcClass = x.NpcClass
                        }).ToArray()
                })
                .OrderBy(x => x.SkillName, StringComparer.OrdinalIgnoreCase)
                .ThenBy(x => x.SkillId)
                .ToArray()
        };
    }
}
