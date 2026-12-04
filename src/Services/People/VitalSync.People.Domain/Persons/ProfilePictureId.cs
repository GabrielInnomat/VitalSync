namespace VitalSync.People.Domain.Persons;

public readonly record struct ProfilePictureId(Guid Value)
{
    public bool IsEmpty => Value == Guid.Empty;

    public static ProfilePictureId New() => new(Guid.NewGuid());
}
