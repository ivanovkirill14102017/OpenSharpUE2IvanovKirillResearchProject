using System.Numerics;

namespace L2Viewer.UnrFile;

public sealed class UnrBeamParameters
{
    public byte? DetermineEndPointBy { get; init; }
    public UnrBeamEndPoint[] EndPoints { get; init; } = [];
    public Vector3? StartLocationOffset { get; init; }
    public UnrRangeVector? StartVelocityRange { get; init; }
    public float? InitialParticlesPerSecond { get; init; }
    public bool? AutomaticInitialSpawning { get; init; }
    public bool? RespawnDeadParticles { get; init; }
    public float? BeamTextureUScale { get; init; }
    public float? BeamTextureVScale { get; init; }
}

public sealed record UnrBeamEndPoint(string? ActorTag, UnrRangeVector? Offset, float? Weight);
