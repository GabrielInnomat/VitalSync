using GaWeCodes.Thessera.Domain.Rules;

namespace VitalSync.People.Domain.Measurements;

public sealed record BodyWeightMustHaveAtMostOneDecimal(decimal Kilograms) : IDomainValidationRule
{
    public string Code => "measurement.body-weight.too-precise";

    public string? Target => nameof(Kilograms);

    public string Message => "A body weight is recorded to one decimal place.";

    public bool IsInvalid() => decimal.Round(Kilograms, 1) != Kilograms;
}
