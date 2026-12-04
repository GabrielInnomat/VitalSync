using GaWeCodes.Thessera.Domain.Rules;

namespace VitalSync.People.Domain.Persons;

public sealed record DisplayNameMustHaveOneToHundredCharacters(string? DisplayName) : IDomainValidationRule
{
    public string Code => "person.display-name.length";

    public string? Target => nameof(DisplayName);

    public string Message => "A display name needs 1 to 100 characters.";

    public bool IsInvalid() => (DisplayName ?? string.Empty).Trim().Length is < 1 or > 100;
}
