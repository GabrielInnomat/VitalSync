namespace VitalSync.Architecture.Tests;

internal sealed record PackageReference(string Name, bool BuildOnly);

internal sealed record ProjectFile(
    string Name,
    string Location,
    IReadOnlyList<string> ProjectReferences,
    IReadOnlyList<PackageReference> PackageReferences);
