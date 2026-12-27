using L2Viewer.SceneDomain.Models;

namespace L2Viewer.SceneDomain.Services.SkillServices;

// Snapshot for the researched Interlude client, same engine.dll as NativeLegacySkillVisualCatalog.
// This is an explicit catalog entry, not a general UClass default-property reader.
internal static class NativeProjectileMotionCatalog
{
    public static SceneProjectileMotionData? Resolve(string className) => className switch
    {
        // LineageEffect.u m_u000_c has Speed=1000, AccSpeed=3000 and no Velocity override.
        // Nor do Engine.u NSkillProjectile/NProjectile/Emitter/Actor override Velocity.
        // ANProjectile::Tick 0x104e2746..0x104e2a9b replaces Speed with |Velocity|
        // for the ordinary path without FNMover; therefore class Speed is not initial velocity.
        // It writes Acceleration = direction * AccSpeed. physNProjectile (0x1063dd50)
        // integrates velocity then calls BoundProjectileVelocity (0x10633710), which
        // caps velocity by |Acceleration|. No fixed flight duration is supplied by this path.
        "m_u000_c" => new SceneProjectileMotionData
        {
            Kind = SceneProjectileMotionKind.AcceleratedHoming,
            InitialSpeed = 0f,
            Acceleration = 3000f,
            MaximumSpeed = 3000f
        },
        _ => null
    };
}
