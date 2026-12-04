using GaWeCodes.Thessera.Domain.Rules;

namespace VitalSync.People.Domain.Persons;

public sealed record TimeZoneMustBeKnown(string? TimeZone) : IDomainValidationRule
{
    public string Code => "person.time-zone.unknown";

    public string? Target => nameof(TimeZone);

    public string Message => "A time zone must be a known IANA time zone, such as Europe/Zurich.";

    public bool IsInvalid() =>
        string.IsNullOrWhiteSpace(TimeZone)
        || !TimeZoneInfo.TryFindSystemTimeZoneById(TimeZone, out var zone)
        || !zone.HasIanaId;
}
