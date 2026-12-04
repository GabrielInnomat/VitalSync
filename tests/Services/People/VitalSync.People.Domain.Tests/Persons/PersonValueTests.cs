using VitalSync.People.Domain.Persons;

namespace VitalSync.People.Domain.Tests.Persons;

public sealed class PersonValueTests
{
    private static readonly DateOnly Today = new(2026, 3, 15);

    [Fact]
    public void A_display_name_is_trimmed()
    {
        var name = DisplayName.From("  Anna  ");

        Assert.Equal("Anna", name.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void A_display_name_needs_at_least_one_character(string? value) =>
        Assert.Equal("person.display-name.length", Violations.CodeOf(() => DisplayName.From(value)));

    [Fact]
    public void A_display_name_takes_up_to_one_hundred_characters()
    {
        Assert.Equal(100, DisplayName.From(new string('a', 100)).Value.Length);
        Assert.Equal(
            "person.display-name.length",
            Violations.CodeOf(() => DisplayName.From(new string('a', 101))));
    }

    [Fact]
    public void A_date_of_birth_lies_before_today()
    {
        Assert.Equal(Today.AddDays(-1), DateOfBirth.From(Today.AddDays(-1), Today).Value);
        Assert.Equal(
            "person.date-of-birth.not-before-today",
            Violations.CodeOf(() => DateOfBirth.From(Today, Today)));
    }

    [Fact]
    public void An_undefined_biological_sex_is_rejected()
    {
        Assert.False(new BiologicalSexMustBeKnown(BiologicalSex.Diverse).IsInvalid());
        Assert.True(new BiologicalSexMustBeKnown((BiologicalSex)3).IsInvalid());
    }

    [Fact]
    public void A_time_zone_is_an_iana_time_zone()
    {
        Assert.Equal("Europe/Zurich", TimeZoneId.From("Europe/Zurich").Value);
        Assert.Equal("Europe/Zurich", TimeZoneId.Default.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Europe/Atlantis")]
    public void An_unknown_time_zone_is_rejected(string? value) =>
        Assert.Equal("person.time-zone.unknown", Violations.CodeOf(() => TimeZoneId.From(value)));
}
