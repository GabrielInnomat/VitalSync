using GaWeCodes.Thessera.Domain.Rules;

namespace VitalSync.People.Domain.Persons;

public sealed record ProfilePicture
{
    private ProfilePicture(ProfilePictureId id, ProfilePictureFormat format)
    {
        Id = id;
        Format = format;
    }

    public ProfilePictureId Id { get; }

    public ProfilePictureFormat Format { get; }

    public static ProfilePicture From(
        ProfilePictureId id,
        ProfilePictureFormat format,
        long sizeInBytes,
        int widthInPixels,
        int heightInPixels)
    {
        RuleChecker.CheckAllValidationRules(
            new ProfilePictureIdMustNotBeEmpty(id),
            new ProfilePictureFormatMustBeSupported(format),
            new ProfilePictureMustBeAtMostTwoMegabytes(sizeInBytes),
            new ProfilePictureMustBeSquare(widthInPixels, heightInPixels));
        return new ProfilePicture(id, format);
    }
}
