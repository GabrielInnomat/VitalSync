using GaWeCodes.Thessera.Domain.Rules;

namespace VitalSync.People.Domain.Persons;

public sealed record PersonIdMustNotBeEmpty(PersonId PersonId) : IDomainValidationRule
{
    public string Code => "person.id.empty";

    public string? Target => nameof(PersonId);

    public string Message => "A person identifier must not be empty.";

    public bool IsInvalid() => PersonId.IsEmpty;
}
