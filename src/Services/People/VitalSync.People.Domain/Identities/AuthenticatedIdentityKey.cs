using GaWeCodes.Thessera.Domain.Entities;

namespace VitalSync.People.Domain.Identities;

public readonly record struct AuthenticatedIdentityKey(string Value) : IEntityKey<string>
{
    public bool IsEmpty => string.IsNullOrEmpty(Value);
}
