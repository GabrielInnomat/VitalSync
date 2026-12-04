using System.Collections.Immutable;
using GaWeCodes.Thessera.Domain.Aggregates;
using GaWeCodes.Thessera.Domain.Events;
using VitalSync.People.Domain.Persons;

namespace VitalSync.People.Domain.Measurements;

public sealed record MeasurementHistoryState(
    PersonId Id,
    ImmutableSortedDictionary<DateOnly, decimal> BodyWeights,
    ImmutableSortedDictionary<DateOnly, int> Heights,
    ImmutableSortedDictionary<DateOnly, DailyActivityLevel> DailyActivityLevels)
    : AggregateState<MeasurementHistoryState, PersonId>
{
    public static MeasurementHistoryState Empty => new(
        default,
        ImmutableSortedDictionary<DateOnly, decimal>.Empty,
        ImmutableSortedDictionary<DateOnly, int>.Empty,
        ImmutableSortedDictionary<DateOnly, DailyActivityLevel>.Empty);

    public override MeasurementHistoryState Apply(IDomainEvent domainEvent) => domainEvent switch
    {
        BodyWeightRecorded recorded => this with
        {
            Id = recorded.PersonId,
            BodyWeights = BodyWeights.SetItem(recorded.Day, recorded.Kilograms),
        },
        BodyWeightCorrected corrected => this with
        {
            BodyWeights = BodyWeights.SetItem(corrected.Day, corrected.Kilograms),
        },
        BodyWeightRemoved removed => this with { BodyWeights = BodyWeights.Remove(removed.Day) },
        HeightRecorded recorded => this with
        {
            Id = recorded.PersonId,
            Heights = Heights.SetItem(recorded.Day, recorded.Centimetres),
        },
        HeightCorrected corrected => this with
        {
            Heights = Heights.SetItem(corrected.Day, corrected.Centimetres),
        },
        HeightRemoved removed => this with { Heights = Heights.Remove(removed.Day) },
        DailyActivityLevelRecorded recorded => this with
        {
            Id = recorded.PersonId,
            DailyActivityLevels = DailyActivityLevels.SetItem(recorded.Day, recorded.Level),
        },
        DailyActivityLevelCorrected corrected => this with
        {
            DailyActivityLevels = DailyActivityLevels.SetItem(corrected.Day, corrected.Level),
        },
        DailyActivityLevelRemoved removed => this with
        {
            DailyActivityLevels = DailyActivityLevels.Remove(removed.Day),
        },
        _ => this,
    };
}
