using GaWeCodes.Thessera.Domain.Events;
using GaWeCodes.Thessera.Domain.Naming;
using GaWeCodes.Thessera.Domain.Privacy;
using VitalSync.People.Domain.Persons;

namespace VitalSync.People.Domain.Measurements;

[EventName("height-recorded-v1")]
public sealed record HeightRecorded(
    [property: DataSubject] PersonId PersonId,
    [property: PersonalData] DateOnly Day,
    [property: PersonalData] int Centimetres,
    DateTimeOffset RecordedAt) : DomainEvent;

[EventName("height-corrected-v1")]
public sealed record HeightCorrected(
    [property: DataSubject] PersonId PersonId,
    [property: PersonalData] DateOnly Day,
    [property: PersonalData] int Centimetres,
    DateTimeOffset RecordedAt) : DomainEvent;

[EventName("height-removed-v1")]
public sealed record HeightRemoved(
    [property: DataSubject] PersonId PersonId,
    [property: PersonalData] DateOnly Day) : DomainEvent;
