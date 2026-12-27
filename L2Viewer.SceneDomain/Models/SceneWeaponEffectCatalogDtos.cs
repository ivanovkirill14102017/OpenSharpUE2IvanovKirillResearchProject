namespace L2Viewer.SceneDomain.Models;

public sealed class SceneWeaponEffectCatalogData
{
    public required string CubeTextureReference { get; init; }
    public required string HeroWeaponTextureReference { get; init; }
    public required string HeroAuraTextureReference { get; init; }
    public required string HeroAuraMeshReference { get; init; }
    public required int EnchantMeshShow { get; init; }
    public required int EnchantEffectShow { get; init; }
    public required IReadOnlyList<SceneWeaponEnchantProfileData> EnchantProfiles { get; init; }
    public required IReadOnlyList<SceneWeaponShotSectionData> ShotSections { get; init; }
}

public sealed record SceneWeaponEnchantProfileData(
    int Level, int R1, int G1, int B1, int R2, int G2, int B2, float Opacity, float Num);

public sealed record SceneWeaponShotSectionData(
    string Name, IReadOnlyList<SceneWeaponShotEntryData> Entries);

public sealed record SceneWeaponShotEntryData(string Key, string Value);
