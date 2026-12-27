using L2Viewer.SceneDomain.Models;
using L2Viewer.PackageCore;
using L2Viewer.SceneDomain.Services.MaterialServices;
using L2Viewer.SceneDomain.Services.Utility;
using L2Viewer.UnrFile;

namespace L2Viewer.SceneDomain.Services.SkillServices;

internal static class SceneSkillEffectResolver
{
    public static IReadOnlyList<SceneSkillVisualEffectData> ResolveEffects(
        string clientRoot,
        string lineageEffectPath,
        string skillVisualPath,
        int skillId,
        IReadOnlyList<SceneSkillLevelData> levels,
        ICollection<string> warnings)
    {
        var visualTokens = levels.Select(x => x.DescriptionToken)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        var hasLegacyVisual = NativeLegacySkillVisualCatalog.TryGet(skillId, out var legacyStages) && visualTokens.Length == 0;
        if (visualTokens.Length == 0 && !hasLegacyVisual)
        {
            return [];
        }

        var rawStages = UnrSkillEffectPackageReader.ReadStages(lineageEffectPath);
        var stagesByClass = rawStages.ToDictionary(x => x.ObjectName, StringComparer.OrdinalIgnoreCase);
        var classSupers = UnrClassEffectPackageReader.ReadScriptClasses(lineageEffectPath)
            .Concat(UnrClassEffectPackageReader.ReadScriptClasses(Path.Combine(clientRoot, "system", "Engine.u")))
            .ToDictionary(x => x.ObjectName, x => x.SuperClassName, StringComparer.OrdinalIgnoreCase);
        var actionSets = UnrSkillVisualActionPackageReader.Read(skillVisualPath)
            .ToDictionary(x => (x.GroupName.ToLowerInvariant(), x.ObjectName.ToLowerInvariant()));
        var resourcePackageIndex = ScenePackageIndexer.BuildResourcePackageIndex(clientRoot);
        var staticMeshResolver = new SceneStaticMeshResolver(clientRoot, new BspTextureManager(clientRoot));

        if (hasLegacyVisual)
        {
            var legacyReference = $"native.skill.{skillId}";
            var legacyResolvedStages = new List<SceneSkillVisualStageData>();
            var legacyRibbons = new List<SceneSkillVisualRibbonData>();
            foreach (var legacyStage in legacyStages!)
            {
                if (legacyStage.Rule == SceneSkillVisualNativeRule.CasterRightHandRibbonSet)
                {
                    if (!legacyStage.ClassName.Equals("RibbonSet", StringComparison.Ordinal) ||
                        !classSupers.TryGetValue(legacyStage.ClassName, out var ribbonSuper) ||
                        !string.Equals(ribbonSuper, "Emitter", StringComparison.OrdinalIgnoreCase))
                    {
                        throw new PackageReadException($"Native ribbon class '{legacyStage.ClassName}' for skill {skillId} was not found as an Emitter in LineageEffect.u.");
                    }
                    legacyRibbons.Add(new SceneSkillVisualRibbonData
                    {
                        EffectClassName = legacyStage.ClassName,
                        Rule = legacyStage.Rule,
                        AfterStageOrder = legacyResolvedStages.Count - 1,
                        ScaleMultiplier = 0.8f
                    });
                    continue;
                }
                if (!stagesByClass.TryGetValue(legacyStage.ClassName, out var rawStage))
                {
                    throw new PackageReadException($"Native skill visual class '{legacyStage.ClassName}' for skill {skillId} was not found in LineageEffect.u.");
                }

                var isProjectile = IsProjectile(rawStage.ObjectName, classSupers);
                if (legacyStage.ReturnsToCaster && !isProjectile)
                {
                    throw new PackageReadException($"Native skill visual class '{legacyStage.ClassName}' for skill {skillId} is marked as a returning projectile but does not inherit NSkillProjectile.");
                }

                var placement = new SceneSkillVisualPlacementData
                {
                    NativeRule = legacyStage.Rule,
                    VisualReference = legacyReference,
                    Phase = legacyStage.Phase,
                    SpecificStage = 0,
                    AttachOn = SceneSkillEffectAttachMethod.None,
                    Offset = default,
                    SpawnOnTarget = legacyStage.SpawnOnTarget,
                    RelativeToCylinder = false,
                    UseCharacterRotation = legacyStage.Rule == SceneSkillVisualNativeRule.CasterForwardRadiusUpperThird,
                    Absolute = false,
                    OnMultiTarget = false,
                    SizeScale = false,
                    SpawnDelay = 0f,
                    ReturnsToCaster = legacyStage.ReturnsToCaster,
                    ProjectileMotion = isProjectile ? NativeProjectileMotionCatalog.Resolve(rawStage.ObjectName) : null
                };
                legacyResolvedStages.Add(AdaptStage(clientRoot, lineageEffectPath, rawStage, placement, legacyResolvedStages.Count, isProjectile, resourcePackageIndex, staticMeshResolver, warnings));
            }

            return [new SceneSkillVisualEffectData
            {
                Stem = legacyReference,
                Pattern = SceneSkillVisualPattern.ExplicitActionSequence,
                Stages = legacyResolvedStages,
                Ribbons = legacyRibbons,
                Mechanisms = DescribeMechanisms(legacyResolvedStages, legacyRibbons)
            }];
        }

        var effects = new List<SceneSkillVisualEffectData>();
        var nextStageOrder = 0;
        foreach (var token in visualTokens)
        {
            var parts = token!.Split('.');
            if (!parts[0].Is("skill"))
            {
                continue;
            }

            if (parts.Length != 3 || string.IsNullOrWhiteSpace(parts[1]) || string.IsNullOrWhiteSpace(parts[2]))
            {
                throw new PackageReadException($"Invalid skill visual reference '{token}' in skillgrp.dat.");
            }

            if (!actionSets.TryGetValue((parts[1].ToLowerInvariant(), parts[2].ToLowerInvariant()), out var actionSet))
            {
                throw new PackageReadException($"Skill visual '{token}' was not found in '{skillVisualPath}'.");
            }

            var stages = new List<SceneSkillVisualStageData>();
            foreach (var action in actionSet.Actions.OrderBy(x => ResolvePhase(x.Phase)).ThenBy(x => x.PhaseIndex))
            {
                stages.Add(ResolveActionStage(clientRoot, lineageEffectPath, token, action, actionSet.FlyingTime, nextStageOrder++, stagesByClass, classSupers, resourcePackageIndex, staticMeshResolver, warnings));
            }

            effects.Add(new SceneSkillVisualEffectData
            {
                Stem = $"{actionSet.GroupName}.{actionSet.ObjectName}",
                Pattern = ClassifyPattern(stages),
                Stages = stages,
                Mechanisms = DescribeMechanisms(stages, [])
            });
        }

        return effects;
    }

    private static IReadOnlyList<SceneSkillVisualMechanismData> DescribeMechanisms(
        IReadOnlyList<SceneSkillVisualStageData> stages,
        IReadOnlyList<SceneSkillVisualRibbonData> ribbons)
    {
        var mechanisms = new List<SceneSkillVisualMechanismData>();

        foreach (var group in stages.GroupBy(x => x.StageReference.Reference, StringComparer.OrdinalIgnoreCase))
        {
            var instances = group.ToArray();
            if (instances.Length > 1)
            {
                var origin = instances[0].Placement.VisualReference.StartsWith("native.skill.", StringComparison.Ordinal)
                    ? SceneSkillVisualMechanismOrigin.NativeClientRule
                    : SceneSkillVisualMechanismOrigin.SkillAction;
                mechanisms.Add(new SceneSkillVisualMechanismData(
                    SceneSkillVisualMechanismKind.RepeatedModuleInstances,
                    origin,
                    group.Key,
                    instances.Select(x => x.StageOrder).ToArray()));
            }
        }

        foreach (var stage in stages)
        {
            var placement = stage.Placement;
            var origin = placement.VisualReference.StartsWith("native.skill.", StringComparison.Ordinal)
                ? SceneSkillVisualMechanismOrigin.NativeClientRule
                : SceneSkillVisualMechanismOrigin.SkillAction;
            var reference = stage.StageReference.Reference;
            var order = new[] { stage.StageOrder };

            void Add(SceneSkillVisualMechanismKind kind) => mechanisms.Add(new SceneSkillVisualMechanismData(kind, origin, reference, order));

            if (placement.AttachOn == SceneSkillEffectAttachMethod.BoneSpecified && !string.IsNullOrWhiteSpace(placement.AttachBoneName))
                Add(SceneSkillVisualMechanismKind.BoneAttachedEffect);
            if (placement.AttachOn == SceneSkillEffectAttachMethod.Trail)
                Add(SceneSkillVisualMechanismKind.TrailAttachedEffect);
            if (placement.OnMultiTarget)
                Add(SceneSkillVisualMechanismKind.MultiTargetAction);
            if (placement.SpawnDelay > 0f)
                Add(SceneSkillVisualMechanismKind.DelayedAction);
            if (placement.Phase == SceneSkillVisualPhase.Channeling)
                Add(SceneSkillVisualMechanismKind.ChannelingAction);
            if (placement.ReturnsToCaster)
                Add(SceneSkillVisualMechanismKind.NativeReturningProjectile);
            if (placement.NativeRule != SceneSkillVisualNativeRule.None)
                Add(SceneSkillVisualMechanismKind.NativePlacementRule);
        }

        foreach (var ribbon in ribbons)
        {
            mechanisms.Add(new SceneSkillVisualMechanismData(
                SceneSkillVisualMechanismKind.NativeWeaponRibbon,
                SceneSkillVisualMechanismOrigin.NativeClientRule,
                ribbon.EffectClassName,
                []));
        }

        return mechanisms;
    }

    private static SceneSkillVisualPattern ClassifyPattern(IReadOnlyList<SceneSkillVisualStageData> stages)
    {
        static bool Caster(SceneSkillVisualStageData stage) => !stage.IsProjectile && !stage.Placement.SpawnOnTarget;
        static bool Target(SceneSkillVisualStageData stage) => !stage.IsProjectile && stage.Placement.SpawnOnTarget;

        if (stages.Count == 1 &&
            stages[0].Placement.Phase == SceneSkillVisualPhase.Casting && Caster(stages[0]))
            return SceneSkillVisualPattern.CasterOnly;

        if (stages.Count == 2 &&
            stages[0].Placement.Phase == SceneSkillVisualPhase.Casting && Caster(stages[0]) &&
            stages[1].Placement.Phase == SceneSkillVisualPhase.Shot && Target(stages[1]))
            return SceneSkillVisualPattern.CasterThenTarget;

        if (stages.Count > 2 &&
            stages[0].Placement.Phase == SceneSkillVisualPhase.Casting && Caster(stages[0]) &&
            stages.Skip(1).All(stage => stage.Placement.Phase == SceneSkillVisualPhase.Shot && Target(stage)))
            return SceneSkillVisualPattern.CasterThenTargets;

        if (stages.Count == 1 &&
            stages[0].Placement.Phase == SceneSkillVisualPhase.Casting && Target(stages[0]))
            return SceneSkillVisualPattern.TargetOnly;

        if (stages.Count == 3 &&
            stages[0].Placement.Phase == SceneSkillVisualPhase.Casting && Caster(stages[0]) &&
            stages[1].Placement.Phase == SceneSkillVisualPhase.Shot && stages[1].IsProjectile &&
            stages[2].Placement.Phase == SceneSkillVisualPhase.Explosion && Target(stages[2]))
            return SceneSkillVisualPattern.CasterProjectileImpact;

        return SceneSkillVisualPattern.ExplicitActionSequence;
    }

    private static SceneSkillVisualStageData ResolveActionStage(
        string clientRoot,
        string lineageEffectPath,
        string visualReference,
        UnrSkillVisualAction action,
        float? flyingTime,
        int stageOrder,
        IReadOnlyDictionary<string, UnrSkillEffectStageObject> stagesByClass,
        IReadOnlyDictionary<string, string?> classSupers,
        IReadOnlyDictionary<string, string> resourcePackageIndex,
        SceneStaticMeshResolver staticMeshResolver,
        ICollection<string> warnings)
    {
        if (!action.ActionClassName.Is("SkillAction_LocateEffect"))
        {
            throw new PackageReadException($"Unsupported skill action '{action.ActionClassName}' in '{visualReference}'.");
        }

        if (string.IsNullOrWhiteSpace(action.EffectClassName))
        {
            throw new PackageReadException($"Action {action.ExportIndex} in '{visualReference}' has no EffectClass.");
        }

        if (!action.EffectPackageName.Is("LineageEffect"))
        {
            throw new PackageReadException($"Effect class '{action.EffectPackageName}.{action.EffectClassName}' in '{visualReference}' is outside LineageEffect.u.");
        }

        if (!stagesByClass.TryGetValue(action.EffectClassName, out var rawStage))
        {
            throw new PackageReadException($"Effect class '{action.EffectClassName}' referenced by '{visualReference}' was not parsed from LineageEffect.u.");
        }

        var isProjectile = IsProjectile(rawStage.ObjectName, classSupers);
        var placement = new SceneSkillVisualPlacementData
        {
            VisualReference = visualReference,
            Phase = ResolvePhase(action.Phase),
            SpecificStage = action.SpecificStage,
            AttachOn = ResolveAttachMethod(action.AttachOn),
            AttachBoneName = action.AttachBoneName,
            Offset = action.Offset ?? default,
            SpawnOnTarget = action.SpawnOnTarget ?? false,
            RelativeToCylinder = action.RelativeToCylinder ?? false,
            UseCharacterRotation = action.UseCharacterRotation ?? false,
            Absolute = action.Absolute ?? false,
            OnMultiTarget = action.OnMultiTarget ?? false,
            SizeScale = action.SizeScale ?? false,
            SpawnDelay = action.SpawnDelay ?? 0f,
            ProjectileMotion = isProjectile && flyingTime.HasValue ? new SceneProjectileMotionData
            {
                Kind = SceneProjectileMotionKind.Timed,
                Duration = flyingTime.Value
            } : null
        };
        return AdaptStage(clientRoot, lineageEffectPath, rawStage, placement, stageOrder, isProjectile, resourcePackageIndex, staticMeshResolver, warnings);
    }

    private static SceneSkillVisualStageData AdaptStage(
        string clientRoot,
        string lineageEffectPath,
        UnrSkillEffectStageObject stage,
        SceneSkillVisualPlacementData placement,
        int stageOrder,
        bool isProjectile,
        IReadOnlyDictionary<string, string> resourcePackageIndex,
        SceneStaticMeshResolver staticMeshResolver,
        ICollection<string> warnings)
    {
        var packageName = Path.GetFileNameWithoutExtension(lineageEffectPath);
        var stageClassName = stage.SuperClassName ?? stage.DeclaredClassName;
        var stageReference = new SceneResourceReference
        {
            Reference = $"{packageName}.{stage.ObjectName}",
            ClassName = stageClassName,
            PackageName = packageName,
            ObjectName = stage.ObjectName
        };
        var stageResource = SceneReferenceUtilities.BuildResourceLocation(
            clientRoot,
            lineageEffectPath,
            packageName,
            stage.ObjectName,
            stageClassName);

        var layers = stage.Layers
            .Select(x => AdaptLayer(clientRoot, lineageEffectPath, x, resourcePackageIndex, staticMeshResolver, warnings))
            .ToArray();

        return new SceneSkillVisualStageData
        {
            StageOrder = stageOrder,
            ObjectName = stage.ObjectName,
            SuperClassName = stage.SuperClassName,
            IsProjectile = isProjectile,
            Placement = placement,
            StageReference = stageReference,
            StageResource = stageResource,
            EmitterReferences = layers.Select(x => x.LayerReference).ToArray(),
            EmitterResources = layers.Select(x => x.LayerResource).ToArray(),
            Layers = layers
        };
    }

    private static bool IsProjectile(string className, IReadOnlyDictionary<string, string?> classSupers)
    {
        var current = className;
        for (var i = 0; i < 64; i++)
        {
            if (current.Equals("NSkillProjectile", StringComparison.OrdinalIgnoreCase) ||
                current.Equals("NProjectile", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (!classSupers.TryGetValue(current, out var parent) || string.IsNullOrWhiteSpace(parent))
            {
                return false;
            }

            current = parent;
        }

        throw new PackageReadException($"Skill class inheritance cycle near '{className}'.");
    }

    private static SceneSkillVisualPhase ResolvePhase(UnrSkillVisualActionPhase phase)
    {
        return phase switch
        {
            UnrSkillVisualActionPhase.CastingActions => SceneSkillVisualPhase.Casting,
            UnrSkillVisualActionPhase.ChannelingActions => SceneSkillVisualPhase.Channeling,
            UnrSkillVisualActionPhase.PreshotActions => SceneSkillVisualPhase.Preshot,
            UnrSkillVisualActionPhase.ShotActions => SceneSkillVisualPhase.Shot,
            UnrSkillVisualActionPhase.ExplosionActions => SceneSkillVisualPhase.Explosion,
            _ => throw new PackageReadException($"Unsupported skill visual action phase '{phase}'.")
        };
    }

    private static SceneSkillEffectAttachMethod ResolveAttachMethod(byte? raw)
    {
        var value = raw ?? 0;
        if (value > (byte)SceneSkillEffectAttachMethod.LeftFoot)
        {
            throw new PackageReadException($"Unsupported SkillAction AttachOn={value}.");
        }

        return (SceneSkillEffectAttachMethod)value;
    }

    private static SceneSkillVisualLayerData AdaptLayer(
        string clientRoot,
        string lineageEffectPath,
        UnrSkillEffectLayerObject layer,
        IReadOnlyDictionary<string, string> resourcePackageIndex,
        SceneStaticMeshResolver staticMeshResolver,
        ICollection<string> warnings)
    {
        var packageName = Path.GetFileNameWithoutExtension(lineageEffectPath);
        var layerReference = new SceneResourceReference
        {
            Reference = $"{packageName}.{layer.ObjectName}",
            ClassName = layer.ClassName,
            PackageName = packageName,
            ObjectName = layer.ObjectName
        };
        var layerResource = SceneReferenceUtilities.BuildResourceLocation(
            clientRoot,
            lineageEffectPath,
            packageName,
            layer.ObjectName,
            layer.ClassName);

        var staticMeshReference = ToReferenceText(layer.StaticMeshReference);
        var textureReference = ToReferenceText(layer.TextureReference);
        var staticMeshResourceReference = TryBuildResourceReference(staticMeshReference, UnrealClassNames.StaticMesh);
        var meshParts = BuildMeshParts(lineageEffectPath, layer.StaticMeshReference, staticMeshResolver);
        var textureResourceReference = TryBuildResourceReference(textureReference, UnrealClassNames.Texture);

        return new SceneSkillVisualLayerData
        {
            ExportIndex = layer.ExportIndex,
            ObjectName = layer.ObjectName,
            ClassName = layer.ClassName,
            LayerName = layer.LayerName,
            LayerReference = layerReference,
            LayerResource = layerResource,
            StaticMeshReference = staticMeshReference,
            StaticMeshResourceReference = staticMeshResourceReference,
            StaticMeshResource = TryResolveResourceLocation(staticMeshResourceReference, resourcePackageIndex, clientRoot, warnings),
            MeshParts = meshParts,
            TextureReference = textureReference,
            Particle = SceneParticleBuilder.BuildLayer(lineageEffectPath, layer.Particle),
            TextureResourceReference = textureResourceReference,
            TextureResource = TryResolveResourceLocation(textureResourceReference, resourcePackageIndex, clientRoot, warnings)
        };
    }

    private static IReadOnlyList<SceneSkillVisualMeshPartData> BuildMeshParts(
        string lineageEffectPath,
        UnrFileObjectReference? staticMeshReference,
        SceneStaticMeshResolver staticMeshResolver)
    {
        if (staticMeshReference is null)
        {
            return [];
        }

        var meshReferenceKey = SceneReferenceUtilities.BuildReference(lineageEffectPath, staticMeshReference);
        var resolved = staticMeshResolver.ResolveMany(lineageEffectPath, [staticMeshReference]);
        if (!resolved.TryGetValue(meshReferenceKey, out var meshDefinition))
        {
            throw new PackageReadException($"Static mesh '{meshReferenceKey}' was not resolved for skill mesh emitter.");
        }

        return meshDefinition.SubMeshes
            .OrderBy(x => x.SubMeshIndex)
            .Select(x => new SceneSkillVisualMeshPartData
            {
                SubMeshIndex = x.SubMeshIndex,
                MaterialId = x.MaterialId,
                TriangleCount = x.TriangleCount,
                MaterialReference = x.MaterialReference,
                MaterialResource = x.MaterialResource,
                PrimaryTextureReference = x.PrimaryTextureReference,
                PrimaryTextureResource = x.PrimaryTextureResource
            })
            .ToArray();
    }
    private static string? ToReferenceText(UnrFileObjectReference? reference)
    {
        if (reference is null)
        {
            return null;
        }

        return string.IsNullOrWhiteSpace(reference.PackageName)
            ? reference.ObjectName
            : $"{reference.PackageName}.{reference.ObjectName}";
    }

    private static SceneResourceReference? TryBuildResourceReference(string? reference, string className)
    {
        return string.IsNullOrWhiteSpace(reference)
            ? null
            : SceneReferenceUtilities.BuildFromDbResourceReference(reference, className);
    }

    private static SceneResourceLocation? TryResolveResourceLocation(
        SceneResourceReference? reference,
        IReadOnlyDictionary<string, string> resourcePackageIndex,
        string clientRoot,
        ICollection<string> warnings)
    {
        if (reference is null)
        {
            return null;
        }

        if (!resourcePackageIndex.TryGetValue(reference.PackageName, out var packagePath))
        {
            warnings.Add($"Package '{reference.PackageName}' was not found while resolving '{reference.Reference}'.");
            return null;
        }

        return SceneReferenceUtilities.BuildResourceLocation(
            clientRoot,
            packagePath,
            reference.PackageName,
            reference.ObjectName,
            reference.ClassName);
    }
}

