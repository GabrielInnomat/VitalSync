using GaWeCodes.Thessera.Domain.Rules;

namespace VitalSync.People.Domain.Measurements;

public sealed record BodyWeightMustBeInRange(decimal Kilograms) : IDomainValidationRule
{
    public string Code => "measurement.body-weight.out-of-range";

    public string? Target => nameof(Kilograms);

    public string Message => "A body weight must lie between 1 and 500 kg.";

    public bool IsInvalid() => Kilograms is < 1m or > 500m;
}
