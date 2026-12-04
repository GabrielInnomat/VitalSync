using GaWeCodes.Thessera.Domain.Rules;

namespace VitalSync.People.Domain.Persons;

public sealed record BiologicalSexMustBeKnown(BiologicalSex BiologicalSex) : IDomainValidationRule
{
    public string Code => "person.biological-sex.unknown";

    public string? Target => nameof(BiologicalSex);

    public string Message => "A biological sex must be female, male or diverse.";

    public bool IsInvalid() => !Enum.IsDefined(BiologicalSex);
}
