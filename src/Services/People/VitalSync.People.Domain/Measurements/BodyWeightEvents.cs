using GaWeCodes.Thessera.Domain.Events;
using GaWeCodes.Thessera.Domain.Naming;
using GaWeCodes.Thessera.Domain.Privacy;
using VitalSync.People.Domain.Persons;

namespace VitalSync.People.Domain.Measurements;

[EventName("body-weight-recorded-v1")]
public sealed record BodyWeightRecorded(
    [property: DataSubject] PersonId PersonId,
    [property: PersonalData] DateOnly Day,
    [property: PersonalData] decimal Kilograms,
    DateTimeOffset RecordedAt) : DomainEvent;

[EventName("body-weight-corrected-v1")]
public sealed record BodyWeightCorrected(
    [property: DataSubject] PersonId PersonId,
    [property: PersonalData] DateOnly Day,
    [property: PersonalData] decimal Kilograms,
    DateTimeOffset RecordedAt) : DomainEvent;

[EventName("body-weight-removed-v1")]
public sealed record BodyWeightRemoved(
    [property: DataSubject] PersonId PersonId,
    [property: PersonalData] DateOnly Day) : DomainEvent;
