using System.Numerics;
using L2Viewer.PackageCore;

namespace L2Viewer.SceneDomain.Models;

public sealed class SceneSkeletalAsset
{
    public required string PackagePath { get; init; }
    public required int MeshExportIndex { get; init; }
    public required string MeshObjectName { get; init; }
    public required string AnimationObjectName { get; init; }
    public required string Source { get; init; }
    public required string Details { get; init; }
    public required SceneSkeletalSkeleton Skeleton { get; init; }
    public required SceneSkeletalGeometry Mesh { get; init; }
    public required SceneSkeletalAnimationSet AnimationSet { get; init; }
    public required IReadOnlyList<SceneSkeletalMaterialBinding> MaterialBindings { get; init; }
    public string? PrimaryTextureReference { get; init; }
    public required IReadOnlyList<MaterialTextureInfo> UsedTextures { get; init; }
    public required IReadOnlyList<SceneSkeletalAnimationRoutingProfile> RoutingProfiles { get; init; }
    public required IReadOnlyList<string> ConsumerWarnings { get; init; }
    public required bool RequiresExplicitConsumerRouting { get; init; }
    public IReadOnlyList<SceneSurfaceResourceReference> SurfaceResourceReferences =>
        UsedTextures
            .Select(x => SceneSurfaceResourceReference.Parse(x.Reference))
            .Concat(MaterialBindings.Select(x => x.SurfaceResourceReference).OfType<SceneSurfaceResourceReference>())
            .Concat(string.IsNullOrWhiteSpace(PrimaryTextureReference)
                ? Array.Empty<SceneSurfaceResourceReference>()
                : new[] { SceneSurfaceResourceReference.Parse(PrimaryTextureReference) })
            .Distinct()
            .ToArray();
}

public sealed class SceneSkeletalMaterialBinding
{
    public required int MaterialId { get; init; }
    public string? PackageName { get; init; }
    public string? ObjectName { get; init; }
    public string? TextureReference { get; init; }
    public string? ResolvedPackagePath { get; init; }
    public SceneSurfaceResourceReference? SurfaceResourceReference =>
        !string.IsNullOrWhiteSpace(TextureReference)
            ? SceneSurfaceResourceReference.Parse(TextureReference)
            : !string.IsNullOrWhiteSpace(PackageName) && !string.IsNullOrWhiteSpace(ObjectName)
                ? SceneSurfaceResourceReference.Create(PackageName, ObjectName)
                : null;
}

public sealed class SceneSkeletalSkeleton
{
    public required string Name { get; init; }
    public required IReadOnlyList<SceneSkeletalBone> Bones { get; init; }
}

public sealed class SceneSkeletalBone
{
    public required int Index { get; init; }
    public required string Name { get; init; }
    public required int ParentIndex { get; init; }
    public required Vector3 RawBindPosition { get; init; }
    public required Quaternion RawBindRotation { get; init; }
    public required Vector3 StoredOrigLocation { get; init; }
    public required Quaternion StoredOrigQuaternion { get; init; }
    public required Quaternion PostQuaternion { get; init; }
    public required bool IsRoot { get; init; }
    public required bool DontInvertRoot { get; init; }
}

public sealed class SceneSkeletalGeometry
{
    public required string Name { get; init; }
    public required IReadOnlyList<SceneSkeletalPoint> Points { get; init; }
    public required IReadOnlyList<SceneSkeletalWedge> Wedges { get; init; }
    public required IReadOnlyList<SceneSkeletalFace> Faces { get; init; }
    public required IReadOnlyList<SceneSkeletalWeight> Weights { get; init; }
    public required IReadOnlyList<SceneSkeletalSubMesh> SubMeshes { get; init; }
    public required Vector3 BoundsMin { get; init; }
    public required Vector3 BoundsMax { get; init; }
}

public sealed class SceneSkeletalPoint
{
    public required Vector3 Position { get; init; }
}

public sealed class SceneSkeletalWedge
{
    public required int PointIndex { get; init; }
    public required Vector2 UV { get; init; }
    public required int MaterialIndex { get; init; }
}

public sealed class SceneSkeletalFace
{
    public required int WedgeIndex0 { get; init; }
    public required int WedgeIndex1 { get; init; }
    public required int WedgeIndex2 { get; init; }
    public required int MaterialIndex { get; init; }
}

public sealed class SceneSkeletalWeight
{
    public required float Weight { get; init; }
    public required int PointIndex { get; init; }
    public required int BoneIndex { get; init; }
}

public sealed class SceneSkeletalSubMesh
{
    public required int MaterialId { get; init; }
    public required int FaceCount { get; init; }
}

public sealed class SceneSkeletalAnimationSet
{
    public required string Name { get; init; }
    public required IReadOnlyList<SceneSkeletalAnimationBone> Bones { get; init; }
    public required IReadOnlyList<SceneSkeletalAnimationSequence> Sequences { get; init; }
    public required IReadOnlyList<SceneSkeletalAnimationKey> Keys { get; init; }
}

public sealed class SceneSkeletalAnimationBone
{
    public required int Index { get; init; }
    public required string Name { get; init; }
    public required int ParentIndex { get; init; }
}

public sealed class SceneSkeletalAnimationSequence
{
    public required string Name { get; init; }
    public required string NormalizedName { get; init; }
    public required string Category { get; init; }
    public required int TotalBones { get; init; }
    public required float TrackTime { get; init; }
    public required float AnimRate { get; init; }
    public required int FirstRawFrame { get; init; }
    public required int NumRawFrames { get; init; }
    public required bool SuggestedLoop { get; init; }
    public required bool IsOneShot { get; init; }
    public required bool RequiresExplicitRouting { get; init; }
    public required IReadOnlyList<string> SuggestedNextSequenceNames { get; init; }
    public required IReadOnlyList<SceneSkeletalAnimationNotify> Notifies { get; init; }
}

public sealed class SceneSkeletalAnimationKey
{
    public required Vector3 Position { get; init; }
    public required Quaternion Orientation { get; init; }
    public required float Time { get; init; }
}

public sealed class SceneSkeletalAnimationNotify
{
    public required float Time { get; init; }
    public string? FunctionName { get; init; }
    public string? NotifyClassName { get; init; }
    public string? NotifyObjectName { get; init; }
    public string? ExtraText { get; init; }
    public string? EffectClassReference { get; init; }
    public string? EffectBone { get; init; }
    public bool? EffectAttach { get; init; }
    public Vector3? EffectOffsetLocation { get; init; }
    public Vector3? EffectOffsetRotation { get; init; }
    public required bool IsCombatImpact { get; init; }
    public required bool IsProjectileRelease { get; init; }
    public required bool IsSoundCue { get; init; }
}

public sealed class SceneSkeletalAnimationRoutingProfile
{
    public required int NpcId { get; init; }
    public string? NpcServerName { get; init; }
    public string? NpcDisplayName { get; init; }
    public required string NpcClass { get; init; }
    public required string MeshReference { get; init; }
    public float? NpcSpeed { get; init; }
    public required IReadOnlyList<string> SuggestedDefaultSequenceNames { get; init; }
    public required IReadOnlyList<string> SuggestedCombatIdleSequenceNames { get; init; }
    public required IReadOnlyList<string> SuggestedSkillIdleSequenceNames { get; init; }
    public required IReadOnlyList<SceneSkeletalSkillAnimationTrigger> SkillTriggers { get; init; }
}

public sealed class SceneSkeletalSkillAnimationTrigger
{
    public required int SkillId { get; init; }
    public required string SkillName { get; init; }
    public required string SequenceName { get; init; }
    public required string SequenceCategory { get; init; }
    public required bool IsSocialLikeSequence { get; init; }
}
