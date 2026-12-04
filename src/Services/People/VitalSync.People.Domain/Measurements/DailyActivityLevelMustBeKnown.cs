using GaWeCodes.Thessera.Domain.Rules;

namespace VitalSync.People.Domain.Measurements;

public sealed record DailyActivityLevelMustBeKnown(DailyActivityLevel DailyActivityLevel) : IDomainValidationRule
{
    public string Code => "measurement.daily-activity-level.unknown";

    public string? Target => nameof(DailyActivityLevel);

    public string Message => "A daily activity level must be one of the four known levels.";

    public bool IsInvalid() => !Enum.IsDefined(DailyActivityLevel);
}
