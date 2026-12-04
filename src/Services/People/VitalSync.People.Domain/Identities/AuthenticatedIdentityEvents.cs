using GaWeCodes.Thessera.Domain.Events;
using GaWeCodes.Thessera.Domain.Naming;
using GaWeCodes.Thessera.Domain.Privacy;
using VitalSync.People.Domain.Persons;

namespace VitalSync.People.Domain.Identities;

[EventName("authenticated-identity-mapped-to-new-person-v1")]
public sealed record AuthenticatedIdentityMappedToNewPerson(
    AuthenticatedIdentityKey Pseudonym,
    [property: DataSubject] PersonId PersonId,
    [property: PersonalData] string DisplayName) : DomainEvent;

[EventName("authenticated-identity-mapped-to-existing-person-v1")]
public sealed record AuthenticatedIdentityMappedToExistingPerson(AuthenticatedIdentityKey Pseudonym, PersonId PersonId) : DomainEvent;

[EventName("authenticated-identity-removed-v1")]
public sealed record AuthenticatedIdentityRemoved(AuthenticatedIdentityKey Pseudonym, PersonId PersonId) : DomainEvent;
