using GaWeCodes.Thessera.Domain.Events;
using GaWeCodes.Thessera.Domain.Naming;
using VitalSync.People.Domain.Persons;

namespace VitalSync.People.Domain.Measurements;

[EventName("measurement-history-removed-v1")]
public sealed record MeasurementHistoryRemoved(PersonId PersonId) : DomainEvent;
