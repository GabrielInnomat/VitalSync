using GaWeCodes.Thessera.Domain.Aggregates;
using GaWeCodes.Thessera.Domain.Events;
using VitalSync.People.Domain.Identities;

namespace VitalSync.People.Domain.Persons;

public sealed record PersonState(
    PersonId Id,
    string DisplayName,
    DateOnly? DateOfBirth,
    BiologicalSex? BiologicalSex,
    string TimeZone,
    DayOfWeek FirstDayOfWeek,
    Guid? ProfilePictureId)
    : AggregateState<PersonState, PersonId>
{
    public IReadOnlyCollection<AuthenticatedIdentityKey> Pseudonyms { get; init; } = new List<AuthenticatedIdentityKey>();

    public static PersonState Empty =>
        new(default, string.Empty, null, null, TimeZoneId.Default.Value, DayOfWeek.Monday, null);

    public override PersonState Apply(IDomainEvent domainEvent) => domainEvent switch
    {
        PersonCreated created => this with
        {
            Id = created.PersonId,
            DisplayName = created.DisplayName,
            Pseudonyms = new List<AuthenticatedIdentityKey> { created.Pseudonym },
        },
        ProfileChanged changed => this with
        {
            DisplayName = changed.DisplayName,
            DateOfBirth = changed.DateOfBirth,
            BiologicalSex = changed.BiologicalSex,
        },
        TimeZoneChanged changed => this with { TimeZone = changed.TimeZone },
        FirstDayOfWeekChanged changed => this with { FirstDayOfWeek = changed.FirstDayOfWeek },
        ProfilePictureChanged changed => this with { ProfilePictureId = changed.ProfilePictureId },
        ProfilePictureRemoved => this with { ProfilePictureId = null },
        PseudonymAdded added => this with { Pseudonyms = Pseudonyms.Append(added.Pseudonym).ToList() },
        PseudonymRemoved removed => this with
        {
            Pseudonyms = Pseudonyms.Where(pseudonym => pseudonym != removed.Pseudonym).ToList(),
        },
        _ => this,
    };
}
