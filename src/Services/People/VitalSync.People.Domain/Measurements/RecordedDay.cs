using GaWeCodes.Thessera.Domain.Rules;

namespace VitalSync.People.Domain.Measurements;

public sealed record RecordedDay
{
    private RecordedDay(DateOnly day, DateTimeOffset recordedAt)
    {
        Day = day;
        RecordedAt = recordedAt;
    }

    public DateOnly Day { get; }

    public DateTimeOffset RecordedAt { get; }

    public static RecordedDay From(DateOnly day, DateTimeOffset recordedAt, DateOnly today)
    {
        RuleChecker.CheckValidationRule(new DayMustNotBeInTheFuture(day, today));
        return new RecordedDay(day, recordedAt.ToUniversalTime());
    }
}
