using GaWeCodes.Thessera.Testing;
using VitalSync.People.Domain.Persons;

namespace VitalSync.People.Domain.Tests;

public sealed class AggregateConventionTests
{
    [Fact]
    public void Every_aggregate_and_domain_event_follows_the_storage_conventions() =>
        AggregateConventions.Verify([typeof(PersonId).Assembly]);
}
