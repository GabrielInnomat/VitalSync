using GaWeCodes.Thessera.Domain.Rules;

namespace VitalSync.People.Domain.Persons;

public sealed record DateOfBirth
{
    private DateOfBirth(DateOnly value) => Value = value;

    public DateOnly Value { get; }

    public static DateOfBirth From(DateOnly value, DateOnly today)
    {
        RuleChecker.CheckValidationRule(new DateOfBirthMustBeBeforeToday(value, today));
        return new DateOfBirth(value);
    }
}
