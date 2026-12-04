using GaWeCodes.Thessera.Domain.Rules;

namespace VitalSync.People.Domain.Measurements;

public sealed record Height
{
    private Height(int centimetres) => Centimetres = centimetres;

    public int Centimetres { get; }

    public static Height FromCentimetres(int centimetres)
    {
        RuleChecker.CheckValidationRule(new HeightMustBeInRange(centimetres));
        return new Height(centimetres);
    }
}
