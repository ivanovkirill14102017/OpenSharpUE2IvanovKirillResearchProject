using L2Viewer.PackageCore;
using L2Viewer.SceneDomain.Models;
using L2Viewer.SceneDomain.Services.Utility;
using L2Viewer.UnrFile;

namespace L2Viewer.SceneDomain.Services;

public sealed class SceneAbnormalEffectCatalogBuilder
{
    // Offline transcription of FNAbnormalStat_* constructors and Update methods in
    // Interlude engine.dll, SHA-256 0C8D338A06A62B57A47E19067A526FA52E5C2C87E30227163EB8168B12D1DC71.
    // Import does not inspect engine.dll. Effect references are direct native string operands.
    private static readonly (uint Mask, string ClassName, string[] EffectClasses)[] NativeStates =
    [
        (1, "DOT_BLEEDING", ["a_u001_a"]),
        (2, "DOT_POISON", ["a_u000_a"]),
        (4, "DOT_FIRE", ["a_u001_a"]),
        (8, "DOT_WATER", ["a_u001_a"]),
        (16, "DOT_WIND", ["a_u001_a"]),
        (32, "DOT_SOIL", ["a_u008_a"]),
        (64, "STUN", ["a_u002_a"]),
        (128, "SLEEP", ["a_u004_a"]),
        (256, "SILENCE", ["a_u005_a"]),
        (512, "ROOT", ["a_u006_a"]),
        (1024, "PARALYZE", []),
        (2048, "FLESH_STONE", []),
        (4096, "DOT_MP", []),
        (8192, "BIGHEAD", []),
        (16384, "DOT_FIRE_AREA", ["a_u007_a"]),
        (32768, "CHANGE_TEXTURE", []),
        (65536, "BIGBODY", []),
        (131072, "FLOATING_ROOT", ["mb_frintessa_trance_a_tc"]),
        (262144, "DANCE_ROOT", ["a_u002_a"]),
        (524288, "GHOST_STUN", ["a_u002_a", "mb_frintessa_ghost_clamp_cs"]),
        (1048576, "STEALTH", []),
        (2097152, "SEIZURE1", ["s_u805_ta"]),
        (4194304, "SEIZURE2", ["s_u805_ta"]),
        (8388608, "MAGIC_SQUARE", ["m_u020_long_ta"])
    ];

    public SceneAbnormalEffectCatalogData Build(string clientRoot)
    {
        if (string.IsNullOrWhiteSpace(clientRoot))
            throw new ArgumentException("Client root is required.", nameof(clientRoot));

        var fullRoot = Path.GetFullPath(clientRoot);
        var packagePath = Path.Combine(fullRoot, "system", "lineageeffect.u");
        if (!File.Exists(packagePath))
            throw new FileNotFoundException("Abnormal effect package was not found.", packagePath);

        var byClass = UnrClassEffectPackageReader.ReadEmitterClasses(packagePath)
            .ToDictionary(x => x.ObjectName, StringComparer.OrdinalIgnoreCase);
        var particleBuilder = new SceneParticleBuilder();
        var emitters = new Dictionary<string, SceneAbnormalEmitterData>(StringComparer.OrdinalIgnoreCase);
        foreach (var className in NativeStates.SelectMany(x => x.EffectClasses).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!byClass.TryGetValue(className, out var emitterClass))
                throw new PackageReadException($"Native abnormal effect class 'LineageEffect.{className}' was not found as an Emitter in '{packagePath}'.");

            emitters.Add(className, new SceneAbnormalEmitterData
            {
                Resource = SceneReferenceUtilities.BuildResourceLocation(fullRoot, packagePath, "LineageEffect", className, "Emitter"),
                Emitter = particleBuilder.BuildEmitterClass(packagePath, emitterClass)
            });
        }

        return new SceneAbnormalEffectCatalogData
        {
            Effects = NativeStates.Select(x => new SceneAbnormalEffectData
            {
                Mask = x.Mask,
                ClientClassName = $"FNAbnormalStat_{x.ClassName}",
                Emitters = x.EffectClasses.Select(name => emitters[name]).ToArray()
            }).ToArray()
        };
    }
}
