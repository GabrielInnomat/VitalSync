using GaWeCodes.Thessera.Domain.Rules;

namespace VitalSync.People.Domain.Identities;

public sealed record AuthenticatedIdentityKeyMustBeWellFormed(AuthenticatedIdentityKey Pseudonym) : IDomainValidationRule
{
    public string Code => "authenticated-identity.pseudonym.malformed";

    public string? Target => nameof(Pseudonym);

    public string Message => "A pseudonym must not be empty and must not contain a slash.";

    public bool IsInvalid() =>
        string.IsNullOrWhiteSpace(Pseudonym.Value)
        || Pseudonym.Value.Contains('/', StringComparison.Ordinal);
}
