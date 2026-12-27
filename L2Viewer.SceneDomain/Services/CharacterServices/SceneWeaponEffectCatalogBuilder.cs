using System.Globalization;
using L2Viewer.PackageCore;
using L2Viewer.SceneDomain.Models;

namespace L2Viewer.SceneDomain.Services.CharacterServices;

public sealed class SceneWeaponEffectCatalogBuilder
{
    public SceneWeaponEffectCatalogData Build(string clientRoot)
    {
        var env = Lineage2IniReader.Read(Path.Combine(clientRoot, "system", "env.int"));
        var shots = Lineage2IniReader.Read(Path.Combine(clientRoot, "system", "soulshot.int"));
        if (!env.Sections.TryGetValue("EnchantEffect", out var enchantEntries))
            throw new PackageReadException("Missing [EnchantEffect] in env.int.");

        var profiles = enchantEntries
            .Where(x => x.Key.StartsWith("Enchant", StringComparison.Ordinal) &&
                        int.TryParse(x.Key.AsSpan("Enchant".Length), NumberStyles.None, CultureInfo.InvariantCulture, out _))
            .Select(x => ParseProfile(x.Key, x.Value))
            .OrderBy(x => x.Level)
            .ToArray();
        if (profiles.Length == 0 || profiles.Select(x => x.Level).Distinct().Count() != profiles.Length)
            throw new PackageReadException("Invalid enchant profile levels in env.int.");

        return new SceneWeaponEffectCatalogData
        {
            CubeTextureReference = env.GetRequired("EnchantEffect", "CubeTexName"),
            HeroWeaponTextureReference = env.GetRequired("EnchantEffect", "HeroWeaponTex"),
            HeroAuraTextureReference = env.GetRequired("EnchantEffect", "HeroAuraTex"),
            HeroAuraMeshReference = env.GetRequired("EnchantEffect", "HeroAuraMesh"),
            EnchantMeshShow = int.Parse(env.GetRequired("EnchantEffect", "EnchantMeshShow"), CultureInfo.InvariantCulture),
            EnchantEffectShow = int.Parse(env.GetRequired("EnchantEffect", "EnchantEffectShow"), CultureInfo.InvariantCulture),
            EnchantProfiles = profiles,
            ShotSections = shots.Sections.Select(section => new SceneWeaponShotSectionData(
                section.Key,
                section.Value.Select(entry => new SceneWeaponShotEntryData(entry.Key, entry.Value)).ToArray())).ToArray()
        };
    }

    private static SceneWeaponEnchantProfileData ParseProfile(string key, string value)
    {
        var level = int.Parse(key.AsSpan("Enchant".Length), NumberStyles.None, CultureInfo.InvariantCulture);
        if (!value.StartsWith("(", StringComparison.Ordinal) || !value.EndsWith(")", StringComparison.Ordinal))
            throw new PackageReadException($"Invalid {key} in env.int.");
        var parts = value[1..^1].Split(',');
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var part in parts)
        {
            var pair = part.Split('=', 2);
            if (pair.Length != 2 || !values.TryAdd(pair[0].Trim(), pair[1].Trim()))
                throw new PackageReadException($"Invalid {key} in env.int.");
        }
        int Int(string name) => int.Parse(values[name], CultureInfo.InvariantCulture);
        float Float(string name) => float.Parse(values[name], CultureInfo.InvariantCulture);
        return new SceneWeaponEnchantProfileData(level, Int("R1"), Int("G1"), Int("B1"),
            Int("R2"), Int("G2"), Int("B2"), Float("Opacity"), Float("Num"));
    }
}
