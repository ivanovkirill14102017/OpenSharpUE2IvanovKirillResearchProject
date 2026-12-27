namespace L2Viewer.UnrFile;

public static class UnrSkillEffectPackageReader
{
    public static IReadOnlyList<UnrSkillEffectStageObject> ReadStages(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Path is empty.", nameof(path));
        }

        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Skill effect package was not found.", path);
        }

        var stages = new List<UnrSkillEffectStageObject>();
        foreach (var emitterClass in UnrClassEffectPackageReader.ReadEmitterClasses(path))
        {
            var childLayers = emitterClass.Layers
                .Select(TryAdaptLayer)
                .Where(static x => x is not null)
                .Cast<UnrSkillEffectLayerObject>()
                .ToArray();

            if (childLayers.Length == 0)
            {
                continue;
            }

            stages.Add(new UnrSkillEffectStageObject
            {
                ObjectName = emitterClass.ObjectName,
                DeclaredClassName = nameof(UnrEmitterClassObject),
                SuperClassName = emitterClass.SuperClassName,
                Layers = childLayers
            });
        }

        return stages.ToArray();
    }

    private static UnrSkillEffectLayerObject? TryAdaptLayer(UnrFileObject layer)
    {
        return layer switch
        {
            UnrSpriteEmitterObject sprite => FromSpriteEmitter(sprite),
            UnrMeshEmitterObject mesh => FromMeshEmitter(mesh),
            UnrBeamEmitterObject beam => FromBeamEmitter(beam),
            UnrVertMeshEmitterObject vertMesh => FromVertMeshEmitter(vertMesh),
            _ => null
        };
    }

    private static UnrSkillEffectLayerObject FromSpriteEmitter(UnrSpriteEmitterObject layer)
    {
        return new UnrSkillEffectLayerObject
        {
            Particle = layer,
            ExportIndex = layer.ExportIndex,
            ObjectName = layer.ObjectName,
            ClassName = layer.ClassName,
            LayerName = layer.NameValue,
            StaticMeshReference = null,
            TextureReference = layer.TextureReference,
        };
    }

    private static UnrSkillEffectLayerObject FromMeshEmitter(UnrMeshEmitterObject layer)
    {
        return new UnrSkillEffectLayerObject
        {
            Particle = layer,
            ExportIndex = layer.ExportIndex,
            ObjectName = layer.ObjectName,
            ClassName = layer.ClassName,
            LayerName = layer.NameValue,
            StaticMeshReference = layer.StaticMeshReference,
            TextureReference = null,
        };
    }

    private static UnrSkillEffectLayerObject FromBeamEmitter(UnrBeamEmitterObject layer)
    {
        return new UnrSkillEffectLayerObject
        {
            Particle = layer,
            ExportIndex = layer.ExportIndex,
            ObjectName = layer.ObjectName,
            ClassName = layer.ClassName,
            LayerName = layer.NameValue,
            StaticMeshReference = layer.StaticMeshReference,
            TextureReference = layer.TextureReference,
        };
    }

    private static UnrSkillEffectLayerObject FromVertMeshEmitter(UnrVertMeshEmitterObject layer)
    {
        return new UnrSkillEffectLayerObject
        {
            Particle = layer,
            ExportIndex = layer.ExportIndex,
            ObjectName = layer.ObjectName,
            ClassName = layer.ClassName,
            LayerName = layer.NameValue,
            StaticMeshReference = layer.StaticMeshReference,
            TextureReference = layer.TextureReference,
        };
    }

}
