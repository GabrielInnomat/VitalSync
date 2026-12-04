using GaWeCodes.Thessera.Domain.Rules;

namespace VitalSync.People.Domain.Persons;

public sealed record DateOfBirthMustBeBeforeToday(DateOnly DateOfBirth, DateOnly Today) : IDomainValidationRule
{
    public string Code => "person.date-of-birth.not-before-today";

    public string? Target => nameof(DateOfBirth);

    public string Message => "A date of birth must lie before today.";

    public bool IsInvalid() => DateOfBirth >= Today;
}
