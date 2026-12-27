namespace L2Viewer.UnrFile;

internal static class UnrBeamEndPointReader
{
    public static UnrBeamEndPoint[] Read(PackageData package, BinaryReader reader,
        StreamPropertyTag tag, string className, int exportIndex, string objectName)
    {
        if (tag.Type != PackageReader.PropertyTypeArray)
            throw new PackageReadException($"{objectName}.{tag.Name} must be an array.");
        var payload = reader.SkipPropertyPayload(tag, className, exportIndex, objectName, package.Names);
        using var stream = new MemoryStream(payload, writable: false);
        using var entries = new BinaryReader(stream);
        var count = PackageReader.ReadCompactIndex(entries);
        if (count < 0 || count > payload.Length)
            throw new PackageReadException($"{objectName}.{tag.Name} has an invalid element count.");
        var result = new UnrBeamEndPoint[count];
        for (var index = 0; index < count; index++)
        {
            string? actorTag = null;
            UnrRangeVector? offset = null;
            float? weight = null;
            while (true)
            {
                var property = entries.ReadPropertyTag(package.Names, className, exportIndex, objectName);
                if (property.IsTerminator)
                    break;
                var start = stream.Position;
                switch (property.Name)
                {
                    case "ActorTag":
                        if (property.Type != PackageReader.PropertyTypeName)
                            throw new PackageReadException($"{objectName}.BeamEndPoints.ActorTag must be a name.");
                        var nameIndex = PackageReader.ReadCompactIndex(entries);
                        if (nameIndex < 0 || nameIndex >= package.Names.Count)
                            throw new PackageReadException($"{objectName}.BeamEndPoints has an invalid ActorTag.");
                        actorTag = package.Names[nameIndex];
                        break;
                    case "offset":
                    case "Offset":
                        offset = UnrStructPropertyReader.ReadRangeVectorProperty(package, entries,
                            property, className, exportIndex, objectName);
                        break;
                    case "Weight":
                        weight = entries.ReadFloatProperty(property, className, exportIndex, objectName);
                        break;
                    default:
                        throw new PackageReadException($"Unsupported {objectName}.BeamEndPoints field '{property.Name}'.");
                }
                property.EnsurePropertyFullyConsumed(stream.Position - start, className, exportIndex, objectName);
            }
            result[index] = new UnrBeamEndPoint(actorTag, offset, weight);
        }
        if (stream.Position != stream.Length)
            throw new PackageReadException($"{objectName}.BeamEndPoints has trailing bytes.");
        return result;
    }
}
