namespace L2Viewer.SceneDomain.Models;

public enum SceneMaterialBlendMode
{
    Opaque,
    AlphaBlend,
    Modulated,
    Additive,
    AlphaModulate,
    Darken
}

public static class SceneMaterialBlendModeInterpreter
{
    public static SceneMaterialBlendMode FromParticleDrawStyle(SceneParticleDrawStyle drawStyle)
    {
        return drawStyle switch
        {
            SceneParticleDrawStyle.Regular => SceneMaterialBlendMode.Opaque,
            SceneParticleDrawStyle.AlphaBlend => SceneMaterialBlendMode.AlphaBlend,
            SceneParticleDrawStyle.Modulated => SceneMaterialBlendMode.Modulated,
            SceneParticleDrawStyle.Translucent => SceneMaterialBlendMode.Additive,
            SceneParticleDrawStyle.AlphaModulate => SceneMaterialBlendMode.AlphaModulate,
            SceneParticleDrawStyle.Darken => SceneMaterialBlendMode.Darken,
            SceneParticleDrawStyle.Brighten => SceneMaterialBlendMode.Additive,
            _ => throw new InvalidOperationException($"Unsupported Unreal particle draw style '{drawStyle}'.")
        };
    }
}
