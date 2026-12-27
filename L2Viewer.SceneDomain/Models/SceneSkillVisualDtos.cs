namespace L2Viewer.SceneDomain.Models;

public sealed class SceneSkillVisualData
{
    public required int SkillId { get; init; }
    public string? ResolvedEffectStem { get; init; }
    public required IReadOnlyList<string> ResolvedEffectStems { get; init; }
    public required IReadOnlyList<string> Warnings { get; init; }
    public required IReadOnlyList<SceneSkillNameEntryData> Names { get; init; }
    public required IReadOnlyList<SceneSkillLevelData> Levels { get; init; }
    public required IReadOnlyList<SceneSkillSoundData> Sounds { get; init; }
    public required IReadOnlyList<SceneMobSkillTriggerData> MobTriggers { get; init; }
    public required IReadOnlyList<SceneSkillVisualEffectData> Effects { get; init; }
    public required IReadOnlyList<SceneMobSkillVisualData> MobVisuals { get; init; }
    public required IReadOnlyList<SceneSkillVisualStageData> Stages { get; init; }
}

public sealed class SceneSkillVisualEffectData
{
    public required string Stem { get; init; }
    public required SceneSkillVisualPattern Pattern { get; init; }
    public required IReadOnlyList<SceneSkillVisualStageData> Stages { get; init; }
    public IReadOnlyList<SceneSkillVisualMechanismData> Mechanisms { get; init; } = [];
    public IReadOnlyList<SceneSkillVisualRibbonData> Ribbons { get; init; } = [];
}

public enum SceneSkillVisualMechanismKind
{
    // The same LineageEffect class is invoked several times; mb.5093 (Antharas Meteor)
    // and mb.5118 (Siren Cancel) use fixed offsets and delays, not random region spawns.
    RepeatedModuleInstances,
    // A SkillAction explicitly names a skeleton bone as the effect anchor.
    BoneAttachedEffect,
    // A SkillAction explicitly uses the Trail attachment method.
    TrailAttachedEffect,
    // The client's SkillAction has OnMultiTarget set; target selection remains game logic.
    MultiTargetAction,
    // A SkillAction specifies a nonzero SpawnDelay.
    DelayedAction,
    // The client places actions in the ChannelingActions phase.
    ChannelingAction,
    // The native skill-ID path creates a separate RibbonSet emitter on the caster weapon.
    NativeWeaponRibbon,
    // The native skill-ID path sends an NSkillProjectile back toward the caster.
    NativeReturningProjectile,
    // The native skill-ID path supplies a specific placement rule instead of SkillAction_LocateEffect.
    NativePlacementRule
}

public enum SceneSkillVisualMechanismOrigin
{
    SkillAction,
    NativeClientRule
}

public sealed record SceneSkillVisualMechanismData(
    SceneSkillVisualMechanismKind Kind,
    SceneSkillVisualMechanismOrigin Origin,
    string EffectReference,
    IReadOnlyList<int> StageOrders);

public enum SceneSkillVisualPattern
{
    ExplicitActionSequence,
    CasterOnly,
    CasterThenTarget,
    CasterThenTargets,
    TargetOnly,
    CasterProjectileImpact
}

public sealed class SceneSkillVisualRibbonData
{
    public required string EffectClassName { get; init; }
    public required SceneSkillVisualNativeRule Rule { get; init; }
    public required int AfterStageOrder { get; init; }
    public required float ScaleMultiplier { get; init; }
}

public sealed class SceneSkillNameEntryData
{
    public required int SkillLevel { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public string? DescriptionAdd1 { get; init; }
    public string? DescriptionAdd2 { get; init; }
}

public sealed class SceneSkillLevelData
{
    public required int SkillLevel { get; init; }
    public required int OperType { get; init; }
    public required int MpConsume { get; init; }
    public required int CastRange { get; init; }
    public required int CastStyle { get; init; }
    public required float HitTime { get; init; }
    public required int IsMagic { get; init; }
    public string? AnimationCharacter { get; init; }
    public string? DescriptionToken { get; init; }
    public string? IconName { get; init; }
    public string? IconName2 { get; init; }
    public required int IsEnchanted { get; init; }
    public required int EnchantedSkillId { get; init; }
    public required int HpConsume { get; init; }
}

public sealed class SceneSkillSoundData
{
    public required int SkillLevel { get; init; }
    public required IReadOnlyList<string> SpellEffectSounds { get; init; }
    public required IReadOnlyList<string> ShotEffectSounds { get; init; }
    public required IReadOnlyList<string> ExpEffectSounds { get; init; }
    public required IReadOnlyList<string> CharacterSubSounds { get; init; }
    public required IReadOnlyList<string> CharacterThrowSounds { get; init; }
    public required float SoundVolume { get; init; }
    public required float SoundRadius { get; init; }
}

public sealed class SceneMobSkillTriggerData
{
    public required int NpcId { get; init; }
    public required int SkillId { get; init; }
    public required string SequenceName { get; init; }
    public required string SkillName { get; init; }
    public required string NpcName { get; init; }
    public required string NpcClass { get; init; }
}

public sealed class SceneMobSkillVisualData
{
    public required int NpcId { get; init; }
    public required string NpcClass { get; init; }
    public required string MeshReference { get; init; }
    public required string MeshPackagePath { get; init; }
    public required string SequenceName { get; init; }
    public required string SequenceCategory { get; init; }
    public required float SequenceDurationSeconds { get; init; }
    public required IReadOnlyList<SceneSkeletalAnimationNotify> Notifies { get; init; }
}

public sealed class SceneSkillVisualStageData
{
    public required int StageOrder { get; init; }
    public required string ObjectName { get; init; }
    public string? SuperClassName { get; init; }
    public required bool IsProjectile { get; init; }
    public required SceneSkillVisualPlacementData Placement { get; init; }
    public required SceneResourceReference StageReference { get; init; }
    public required SceneResourceLocation StageResource { get; init; }
    public required IReadOnlyList<SceneResourceReference> EmitterReferences { get; init; }
    public required IReadOnlyList<SceneResourceLocation> EmitterResources { get; init; }
    public required IReadOnlyList<SceneSkillVisualLayerData> Layers { get; init; }
}

public sealed class SceneSkillVisualPlacementData
{
    public SceneSkillVisualNativeRule NativeRule { get; init; }
    public required string VisualReference { get; init; }
    public required SceneSkillVisualPhase Phase { get; init; }
    public required int SpecificStage { get; init; }
    public required SceneSkillEffectAttachMethod AttachOn { get; init; }
    public string? AttachBoneName { get; init; }
    public required System.Numerics.Vector3 Offset { get; init; }
    public required bool SpawnOnTarget { get; init; }
    public bool ReturnsToCaster { get; init; }
    public required bool RelativeToCylinder { get; init; }
    public required bool UseCharacterRotation { get; init; }
    public required bool Absolute { get; init; }
    public required bool OnMultiTarget { get; init; }
    public required bool SizeScale { get; init; }
    public required float SpawnDelay { get; init; }
    public SceneProjectileMotionData? ProjectileMotion { get; init; }
}

public enum SceneSkillVisualNativeRule
{
    None,
    CasterRightHand,
    CasterLeftHand,
    TargetLeftArm,
    TargetOriginTowardCasterTwoRadii,
    CasterForwardRadiusOverOnePointFive,
    CasterRightHandRibbonSet,
    // engine.dll 0x104f7f24..0x104f8051: cylinder center + rotated X * radius + Z * half-height / 3.
    CasterForwardRadiusUpperThird
}

public enum SceneSkillVisualPhase
{
    Casting = 0,
    Channeling = 1,
    Preshot = 2,
    Shot = 3,
    Explosion = 4
}

public enum SceneSkillEffectAttachMethod : byte
{
    None = 0,
    RightHand = 1,
    LeftHand = 2,
    BoneSpecified = 3,
    AliasSpecified = 4,
    Trail = 5,
    RightFoot = 6,
    LeftFoot = 7
}

public sealed class SceneSkillVisualLayerData
{
    public required int ExportIndex { get; init; }
    public required string ObjectName { get; init; }
    public required string ClassName { get; init; }
    public string? LayerName { get; init; }
    public required SceneResourceReference LayerReference { get; init; }
    public required SceneResourceLocation LayerResource { get; init; }
    public string? StaticMeshReference { get; init; }
    public SceneResourceReference? StaticMeshResourceReference { get; init; }
    public SceneResourceLocation? StaticMeshResource { get; init; }
    public IReadOnlyList<SceneSkillVisualMeshPartData> MeshParts { get; init; } = [];
    public string? TextureReference { get; init; }
    public required SceneParticleLayerData Particle { get; init; }
    public SceneResourceReference? TextureResourceReference { get; init; }
    public SceneResourceLocation? TextureResource { get; init; }
}

public sealed class SceneSkillVisualMeshPartData
{
    public required int SubMeshIndex { get; init; }
    public required int MaterialId { get; init; }
    public required int TriangleCount { get; init; }
    public string? MaterialReference { get; init; }
    public SceneResourceLocation? MaterialResource { get; init; }
    public string? PrimaryTextureReference { get; init; }
    public SceneResourceLocation? PrimaryTextureResource { get; init; }
}

