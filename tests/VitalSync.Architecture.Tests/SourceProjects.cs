using System.Xml.Linq;

namespace VitalSync.Architecture.Tests;

internal static class SourceProjects
{
    public static IReadOnlyList<ProjectFile> Load(string sourceRoot) =>
        [.. Directory
            .EnumerateFiles(sourceRoot, "*.csproj", SearchOption.AllDirectories)
            .Select(path => Read(sourceRoot, path))];

    private static ProjectFile Read(string sourceRoot, string path)
    {
        var document = XDocument.Load(path);
        var directory = Path.GetDirectoryName(path) ?? sourceRoot;

        return new ProjectFile(
            Path.GetFileNameWithoutExtension(path),
            Path.GetRelativePath(sourceRoot, directory).Replace('\\', '/'),
            [.. document.Descendants("ProjectReference").Select(ReferencedProjectName)],
            [.. document.Descendants("PackageReference").Select(Package)]);
    }

    private static string ReferencedProjectName(XElement reference) =>
        Path.GetFileNameWithoutExtension(Include(reference).Replace('\\', '/'));

    private static PackageReference Package(XElement reference)
    {
        var privateAssets = (string?)reference.Attribute("PrivateAssets") ?? (string?)reference.Element("PrivateAssets");

        return new PackageReference(
            Include(reference),
            string.Equals(privateAssets?.Trim(), "all", StringComparison.OrdinalIgnoreCase));
    }

    private static string Include(XElement reference) =>
        (string?)reference.Attribute("Include") ?? string.Empty;
}
