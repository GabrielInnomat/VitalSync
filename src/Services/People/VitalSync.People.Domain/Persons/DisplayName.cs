using GaWeCodes.Thessera.Domain.Rules;

namespace VitalSync.People.Domain.Persons;

public sealed record DisplayName
{
    private DisplayName(string value) => Value = value;

    public string Value { get; }

    public static DisplayName From(string? value)
    {
        RuleChecker.CheckValidationRule(new DisplayNameMustHaveOneToHundredCharacters(value));
        return new DisplayName((value ?? string.Empty).Trim());
    }
}
