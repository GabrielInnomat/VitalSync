using GaWeCodes.Thessera.Domain.Rules;

namespace VitalSync.People.Domain.Measurements;

public sealed record DayMustNotBeInTheFuture(DateOnly Day, DateOnly Today) : IDomainValidationRule
{
    public string Code => "measurement.day.in-the-future";

    public string? Target => nameof(Day);

    public string Message => "A measurement cannot be recorded for a day in the future.";

    public bool IsInvalid() => Day > Today;
}
