using VitalSync.People.Domain.Persons;

namespace VitalSync.People.Domain.Tests.Persons;

public sealed class ProfilePictureTests
{
    private static readonly ProfilePictureId Id = ProfilePictureId.New();

    [Fact]
    public void A_square_picture_of_a_supported_format_up_to_two_megabytes_is_accepted()
    {
        var picture = ProfilePicture.From(Id, ProfilePictureFormat.Webp, 2_097_152, 512, 512);

        Assert.Equal(Id, picture.Id);
        Assert.Equal(ProfilePictureFormat.Webp, picture.Format);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2_097_153)]
    public void A_picture_is_neither_empty_nor_larger_than_two_megabytes(long sizeInBytes) =>
        Assert.Equal(
            "person.profile-picture.size",
            Violations.CodeOf(() => ProfilePicture.From(Id, ProfilePictureFormat.Jpeg, sizeInBytes, 512, 512)));

    [Theory]
    [InlineData(512, 511)]
    [InlineData(0, 0)]
    public void A_picture_is_square(int width, int height) =>
        Assert.Equal(
            "person.profile-picture.not-square",
            Violations.CodeOf(() => ProfilePicture.From(Id, ProfilePictureFormat.Png, 1000, width, height)));

    [Fact]
    public void Every_broken_rule_of_a_picture_is_reported_at_once() =>
        Assert.Equal(
            [
                "person.profile-picture.id-empty",
                "person.profile-picture.format-unsupported",
                "person.profile-picture.size",
                "person.profile-picture.not-square",
            ],
            Violations.CodesOf(() => ProfilePicture.From(default, (ProfilePictureFormat)3, 0, 400, 300)));
}
