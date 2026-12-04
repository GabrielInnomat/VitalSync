using System.Globalization;
using VitalSync.People.Domain.Measurements;

namespace VitalSync.People.Domain.Tests.Measurements;

public sealed class MeasurementValueTests
{
    private static readonly DateOnly Today = new(2026, 3, 15);

    [Theory]
    [InlineData("1")]
    [InlineData("72.5")]
    [InlineData("500")]
    public void A_body_weight_from_one_to_five_hundred_kilograms_is_accepted(string kilograms) =>
        Assert.Equal(decimal.Parse(kilograms, CultureInfo.InvariantCulture), Weight(kilograms).Kilograms);

    [Theory]
    [InlineData("0.9")]
    [InlineData("500.1")]
    public void A_body_weight_outside_the_range_is_rejected(string kilograms) =>
        Assert.Equal("measurement.body-weight.out-of-range", Violations.CodeOf(() => Weight(kilograms)));

    [Fact]
    public void A_body_weight_takes_at_most_one_decimal() =>
        Assert.Equal("measurement.body-weight.too-precise", Violations.CodeOf(() => Weight("72.55")));

    [Fact]
    public void A_body_weight_reports_every_broken_rule() =>
        Assert.Equal(
            ["measurement.body-weight.out-of-range", "measurement.body-weight.too-precise"],
            Violations.CodesOf(() => Weight("0.55")));

    [Theory]
    [InlineData(40)]
    [InlineData(250)]
    public void A_height_from_forty_to_two_hundred_fifty_centimetres_is_accepted(int centimetres) =>
        Assert.Equal(centimetres, Height.FromCentimetres(centimetres).Centimetres);

    [Theory]
    [InlineData(39)]
    [InlineData(251)]
    public void A_height_outside_the_range_is_rejected(int centimetres) =>
        Assert.Equal(
            "measurement.height.out-of-range",
            Violations.CodeOf(() => Height.FromCentimetres(centimetres)));

    [Fact]
    public void A_recorded_day_keeps_the_instant_in_utc()
    {
        var recordedAt = new DateTimeOffset(2026, 3, 15, 8, 30, 0, TimeSpan.FromHours(1));

        var day = RecordedDay.From(Today, recordedAt, Today);

        Assert.Equal(Today, day.Day);
        Assert.Equal(TimeSpan.Zero, day.RecordedAt.Offset);
        Assert.Equal(recordedAt, day.RecordedAt);
    }

    [Fact]
    public void A_day_in_the_future_is_rejected() =>
        Assert.Equal(
            "measurement.day.in-the-future",
            Violations.CodeOf(() => RecordedDay.From(Today.AddDays(1), DateTimeOffset.UnixEpoch, Today)));

    private static BodyWeight Weight(string kilograms) =>
        BodyWeight.FromKilograms(decimal.Parse(kilograms, CultureInfo.InvariantCulture));
}
