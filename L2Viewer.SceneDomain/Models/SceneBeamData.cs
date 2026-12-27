using System.Numerics;
using L2Viewer.UnrFile;

namespace L2Viewer.SceneDomain.Models;

// Values match Engine.u BeamEmitter.EBeamEndPointType.
public enum SceneBeamEndPointMode
{
    Velocity = 0,
    Distance = 1,
    Offset = 2,
    Actor = 3,
    TraceOffset = 4,
    OffsetAsAbsolute = 5
}

public sealed class SceneBeamData
{
    public required SceneBeamEndPointMode EndPointMode { get; init; }
    public required IReadOnlyList<SceneBeamEndPointData> EndPoints { get; init; }
    public required Vector3 StartLocationOffset { get; init; }
    public UnrRangeVector? StartVelocityRange { get; init; }
    public float? InitialParticlesPerSecond { get; init; }
    public bool? AutomaticInitialSpawning { get; init; }
    public bool? RespawnDeadParticles { get; init; }
    public float? TextureUScale { get; init; }
    public float? TextureVScale { get; init; }
}

public sealed record SceneBeamEndPointData(string? ActorTag, UnrRangeVector Offset, float Weight);
