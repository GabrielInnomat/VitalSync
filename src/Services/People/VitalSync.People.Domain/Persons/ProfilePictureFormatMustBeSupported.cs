using GaWeCodes.Thessera.Domain.Rules;

namespace VitalSync.People.Domain.Persons;

public sealed record ProfilePictureFormatMustBeSupported(ProfilePictureFormat Format) : IDomainValidationRule
{
    public string Code => "person.profile-picture.format-unsupported";

    public string? Target => nameof(Format);

    public string Message => "A profile picture must be a JPEG, PNG or WebP image.";

    public bool IsInvalid() => !Enum.IsDefined(Format);
}
