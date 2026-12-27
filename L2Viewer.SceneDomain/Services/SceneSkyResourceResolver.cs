using L2Viewer.PackageCore;
using L2Viewer.SceneDomain.Models;
using L2Viewer.SceneDomain.Services.MaterialServices;
using L2Viewer.SceneDomain.Services.Utility;

namespace L2Viewer.SceneDomain.Services;

public sealed class SceneSkyMaterialResource
{
    public required SceneResourceLocation MaterialLocation { get; init; }
    public required SceneResourceLocation TextureLocation { get; init; }
    public required TextureData Texture { get; init; }
    public double? OutputBlending { get; init; }
    public double? PanRate { get; init; }
}

public sealed class SceneSkyResourceResolver
{
    public IReadOnlyDictionary<string, SceneSkyMaterialResource> ResolveMaterials(
        string clientRoot, string mapPath, IEnumerable<string> references)
    {
        var textureManager = new BspTextureManager(clientRoot);
        var resolver = new SceneMaterialResolver(clientRoot, textureManager);
        var ids = references.Select(SceneResourceId.Parse).Distinct().ToArray();
        var graphs = resolver.ResolveMany(mapPath,
            ids.Select(id => new SceneMaterialRequest(id.PackageName, id.ObjectPath)));
        var packages = ScenePackageIndexer.BuildResourcePackageIndex(clientRoot);
        var result = new Dictionary<string, SceneSkyMaterialResource>(StringComparer.OrdinalIgnoreCase);
        foreach (var id in ids)
        {
            var reference = id.ToString();
            if (!graphs.TryGetValue(reference, out var graph) || graph == null || graph.TextureSlots.Count == 0)
                throw new InvalidDataException($"Sky material has no resolved texture: {reference}");
            var materialPackage = string.Equals(id.PackageName, Path.GetFileNameWithoutExtension(mapPath), StringComparison.OrdinalIgnoreCase)
                ? mapPath
                : packages.TryGetValue(id.PackageName, out var indexedPackage)
                    ? indexedPackage
                    : throw new FileNotFoundException($"Sky material package was not found: {id.PackageName}");
            var slot = graph.TextureSlots[0];
            if (slot.Texture == null || slot.Texture.Width <= 0 || slot.Texture.Height <= 0)
                throw new InvalidDataException($"Sky texture could not be decoded: {slot.Reference}");
            var textureId = SceneResourceId.Parse(slot.Reference);
            var resolvedTexture = textureManager.ResolveMany([
                new SceneTextureRequest(textureId.PackageName, textureId.ObjectPath)]);
            if (!resolvedTexture.TryGetValue(textureId.ToString(), out var texture))
                throw new FileNotFoundException($"Sky texture was not found: {textureId}");
            var outputBlending = graph.Nodes
                .Where(node => string.Equals(node.ClassName, "Shader", StringComparison.OrdinalIgnoreCase))
                .SelectMany(node => node.NumericParameters)
                .Where(parameter => string.Equals(parameter.Name, "OutputBlending", StringComparison.OrdinalIgnoreCase))
                .Select(parameter => (double?)parameter.Value).FirstOrDefault();
            var panRate = graph.Nodes
                .Where(node => string.Equals(node.ClassName, "TexPanner", StringComparison.OrdinalIgnoreCase))
                .SelectMany(node => node.NumericParameters)
                .Where(parameter => string.Equals(parameter.Name, "PanRate", StringComparison.OrdinalIgnoreCase))
                .Select(parameter => (double?)parameter.Value).FirstOrDefault();
            result.Add(reference, new SceneSkyMaterialResource
            {
                MaterialLocation = SceneReferenceUtilities.BuildResourceLocation(
                    clientRoot, materialPackage, id.PackageName, id.ObjectPath, "Material"),
                TextureLocation = texture.Resource,
                Texture = slot.Texture,
                OutputBlending = outputBlending,
                PanRate = panRate
            });
        }
        return result;
    }
}
