using GaWeCodes.Thessera.Domain.Rules;

namespace VitalSync.People.Domain.Persons;

public sealed record ProfilePictureIdMustNotBeEmpty(ProfilePictureId ProfilePictureId) : IDomainValidationRule
{
    public string Code => "person.profile-picture.id-empty";

    public string? Target => nameof(ProfilePictureId);

    public string Message => "A profile picture identifier must not be empty.";

    public bool IsInvalid() => ProfilePictureId.IsEmpty;
}
