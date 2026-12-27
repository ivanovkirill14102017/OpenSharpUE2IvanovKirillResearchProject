using System.Numerics;
using L2Viewer.SceneDomain.Models;

namespace L2Viewer.SceneDomain.Services;

internal static class SceneBeamInterpreter
{
    public static SceneBeamData Adapt(UnrBeamParameters source)
    {
        var rawMode = source.DetermineEndPointBy ?? 0;
        if (!Enum.IsDefined(typeof(SceneBeamEndPointMode), (int)rawMode))
            throw new PackageReadException($"Unknown BeamEmitter endpoint mode {rawMode}.");
        var points = source.EndPoints.Select(point =>
        {
            var weight = point.Weight ?? 0f;
            if (float.IsNaN(weight) || float.IsInfinity(weight) || weight < 0f)
                throw new PackageReadException("Beam endpoint weight must be finite and nonnegative.");
            return new SceneBeamEndPointData(point.ActorTag,
                point.Offset ?? new UnrRangeVector
                {
                    X = new UnrFloatRange { Min = 0f, Max = 0f },
                    Y = new UnrFloatRange { Min = 0f, Max = 0f },
                    Z = new UnrFloatRange { Min = 0f, Max = 0f }
                }, weight);
        }).ToArray();
        if (rawMode == (byte)SceneBeamEndPointMode.Offset && points.Length == 0)
            throw new PackageReadException("Offset BeamEmitter has no endpoints.");
        // engine.dll UBeamEmitter::SpawnParticle PTEP_Offset (0x10535d47):
        // endpoint = particle position + a sample of the selected endpoint's Offset.
        // If all weights are zero, the native path selects endpoint zero.
        return new SceneBeamData
        {
            EndPointMode = (SceneBeamEndPointMode)rawMode,
            EndPoints = points,
            StartLocationOffset = source.StartLocationOffset ?? Vector3.Zero,
            StartVelocityRange = source.StartVelocityRange,
            InitialParticlesPerSecond = source.InitialParticlesPerSecond,
            AutomaticInitialSpawning = source.AutomaticInitialSpawning,
            RespawnDeadParticles = source.RespawnDeadParticles,
            TextureUScale = source.BeamTextureUScale,
            TextureVScale = source.BeamTextureVScale
        };
    }
}
