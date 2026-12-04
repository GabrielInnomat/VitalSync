using GaWeCodes.Thessera.Domain.Aggregates;
using GaWeCodes.Thessera.Domain.Naming;
using GaWeCodes.Thessera.Domain.Rules;
using VitalSync.People.Domain.Persons;

namespace VitalSync.People.Domain.Identities;

[AggregateName("authenticated-identity")]
public sealed class AuthenticatedIdentity : AggregateRoot<AuthenticatedIdentityKey, AuthenticatedIdentityState>
{
    private AuthenticatedIdentity() : base(AuthenticatedIdentityState.Empty)
    {
    }

    public PersonId PersonId => State.PersonId;

    public static AuthenticatedIdentity MapToNewPerson(AuthenticatedIdentityKey pseudonym, PersonId personId, DisplayName displayName)
    {
        ArgumentNullException.ThrowIfNull(displayName);
        var identity = Start(pseudonym, personId);
        identity.RaiseEvent(new AuthenticatedIdentityMappedToNewPerson(pseudonym, personId, displayName.Value));
        return identity;
    }

    public static AuthenticatedIdentity MapToExistingPerson(AuthenticatedIdentityKey pseudonym, PersonId personId)
    {
        var identity = Start(pseudonym, personId);
        identity.RaiseEvent(new AuthenticatedIdentityMappedToExistingPerson(pseudonym, personId));
        return identity;
    }

    public void Remove() => RaiseEvent(new AuthenticatedIdentityRemoved(Id, PersonId));

    private static AuthenticatedIdentity Start(AuthenticatedIdentityKey pseudonym, PersonId personId)
    {
        RuleChecker.CheckAllValidationRules(
            new AuthenticatedIdentityKeyMustBeWellFormed(pseudonym),
            new PersonIdMustNotBeEmpty(personId));
        return new AuthenticatedIdentity();
    }
}
