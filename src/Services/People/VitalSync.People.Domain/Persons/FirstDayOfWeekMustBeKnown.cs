using GaWeCodes.Thessera.Domain.Rules;

namespace VitalSync.People.Domain.Persons;

public sealed record FirstDayOfWeekMustBeKnown(DayOfWeek FirstDayOfWeek) : IDomainValidationRule
{
    public string Code => "person.first-day-of-week.unknown";

    public string? Target => nameof(FirstDayOfWeek);

    public string Message => "A first day of the week must be a day from Sunday to Saturday.";

    public bool IsInvalid() => !Enum.IsDefined(FirstDayOfWeek);
}
