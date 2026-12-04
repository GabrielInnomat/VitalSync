using VitalSync.People.Domain.Identities;
using VitalSync.People.Domain.Persons;

namespace VitalSync.People.Domain.Tests.Identities;

public sealed class AuthenticatedIdentityTests
{
    private static readonly AuthenticatedIdentityKey Pseudonym = new("1:3q2-7Pv0aZ");

    [Fact]
    public void Mapping_to_a_new_person_carries_the_display_name_for_creating_the_person()
    {
        var personId = PersonId.New();

        var identity = AuthenticatedIdentity.MapToNewPerson(Pseudonym, personId, DisplayName.From("Anna Muster"));

        Assert.Equal(Pseudonym, identity.Id);
        Assert.Equal(personId, identity.PersonId);
        Assert.Equal(
            new AuthenticatedIdentityMappedToNewPerson(Pseudonym, personId, "Anna Muster"),
            Assert.Single(identity.DomainEvents));
    }

    [Fact]
    public void Mapping_to_an_existing_person_names_only_the_person()
    {
        var personId = PersonId.New();

        var identity = AuthenticatedIdentity.MapToExistingPerson(Pseudonym, personId);

        Assert.Equal(personId, identity.PersonId);
        Assert.Equal(
            new AuthenticatedIdentityMappedToExistingPerson(Pseudonym, personId),
            Assert.Single(identity.DomainEvents));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("1:abc/def")]
    public void A_malformed_pseudonym_is_rejected(string value) =>
        Assert.Equal(
            "authenticated-identity.pseudonym.malformed",
            Violations.CodeOf(() => AuthenticatedIdentity.MapToExistingPerson(new AuthenticatedIdentityKey(value), PersonId.New())));

    [Fact]
    public void Every_broken_rule_is_reported_at_once() =>
        Assert.Equal(
            ["authenticated-identity.pseudonym.malformed", "person.id.empty"],
            Violations.CodesOf(() => AuthenticatedIdentity.MapToNewPerson(default, default, DisplayName.From("Anna"))));

    [Fact]
    public void Removing_an_identity_names_the_person_it_belonged_to()
    {
        var personId = PersonId.New();
        var identity = AuthenticatedIdentity.MapToExistingPerson(Pseudonym, personId);

        identity.Remove();

        Assert.Equal(new AuthenticatedIdentityRemoved(Pseudonym, personId), identity.DomainEvents.Last());
    }
}
