using GaWeCodes.Thessera.Domain.Rules;

namespace VitalSync.People.Domain.Measurements;

public sealed record HeightMustBeInRange(int Centimetres) : IDomainValidationRule
{
    public string Code => "measurement.height.out-of-range";

    public string? Target => nameof(Centimetres);

    public string Message => "A height must lie between 40 and 250 cm.";

    public bool IsInvalid() => Centimetres is < 40 or > 250;
}
