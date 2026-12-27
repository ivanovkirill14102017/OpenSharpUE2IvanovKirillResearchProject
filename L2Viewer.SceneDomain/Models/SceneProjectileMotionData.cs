namespace L2Viewer.SceneDomain.Models;

public enum SceneProjectileMotionKind
{
    Timed,
    AcceleratedHoming
}

public sealed class SceneProjectileMotionData
{
    public required SceneProjectileMotionKind Kind { get; init; }
    public float Duration { get; init; }
    // Client units: UU/s, UU/s^2 and UU/s. Unity scales these in AdapterDomain.
    public float InitialSpeed { get; init; }
    public float Acceleration { get; init; }
    public float MaximumSpeed { get; init; }
}
