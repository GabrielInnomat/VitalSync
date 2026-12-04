using GaWeCodes.Thessera.Domain.Events;
using GaWeCodes.Thessera.Domain.Naming;
using GaWeCodes.Thessera.Domain.Privacy;
using VitalSync.People.Domain.Persons;

namespace VitalSync.People.Domain.Measurements;

[EventName("daily-activity-level-recorded-v1")]
public sealed record DailyActivityLevelRecorded(
    [property: DataSubject] PersonId PersonId,
    [property: PersonalData] DateOnly Day,
    [property: PersonalData] DailyActivityLevel Level,
    DateTimeOffset RecordedAt) : DomainEvent;

[EventName("daily-activity-level-corrected-v1")]
public sealed record DailyActivityLevelCorrected(
    [property: DataSubject] PersonId PersonId,
    [property: PersonalData] DateOnly Day,
    [property: PersonalData] DailyActivityLevel Level,
    DateTimeOffset RecordedAt) : DomainEvent;

[EventName("daily-activity-level-removed-v1")]
public sealed record DailyActivityLevelRemoved(
    [property: DataSubject] PersonId PersonId,
    [property: PersonalData] DateOnly Day) : DomainEvent;
