namespace L2Viewer.SceneDomain.Models;

public enum SceneParticleDrawStyle : byte
{
    Regular = 0,
    AlphaBlend = 1,
    Modulated = 2,
    Translucent = 3,
    AlphaModulate = 4,
    Darken = 5,
    Brighten = 6
}

public static class SceneParticleDrawStyleInterpreter
{
    public static SceneParticleDrawStyle FromRaw(byte value) => value switch
    {
        0 => SceneParticleDrawStyle.Regular,
        1 => SceneParticleDrawStyle.AlphaBlend,
        2 => SceneParticleDrawStyle.Modulated,
        3 => SceneParticleDrawStyle.Translucent,
        4 => SceneParticleDrawStyle.AlphaModulate,
        5 => SceneParticleDrawStyle.Darken,
        6 => SceneParticleDrawStyle.Brighten,
        _ => throw new InvalidOperationException($"Unsupported Unreal EParticleDrawStyle value {value}.")
    };

    public static SceneParticleDrawStyle? FromRaw(byte? value) =>
        value.HasValue ? FromRaw(value.Value) : null;
}
