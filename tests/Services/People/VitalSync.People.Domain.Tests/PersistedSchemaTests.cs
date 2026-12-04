using System.Runtime.CompilerServices;
using GaWeCodes.Thessera.Testing;
using VitalSync.People.Domain.Persons;

namespace VitalSync.People.Domain.Tests;

public sealed class PersistedSchemaTests
{
    [Fact]
    public void The_persisted_event_schema_matches_the_approved_snapshot() =>
        PersistedSchema.Verify(ApprovedFilePath(), [typeof(PersonId).Assembly]);

    private static string ApprovedFilePath([CallerFilePath] string testFilePath = "") =>
        Path.Combine(Path.GetDirectoryName(testFilePath)!, "EventSchema.approved.txt");
}
