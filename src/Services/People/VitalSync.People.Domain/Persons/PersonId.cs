using GaWeCodes.Thessera.Domain.Entities;

namespace VitalSync.People.Domain.Persons;

public readonly record struct PersonId(Guid Value) : IEntityKey<Guid>
{
    public bool IsEmpty => Value == Guid.Empty;

    public static PersonId New() => new(Guid.NewGuid());
}
