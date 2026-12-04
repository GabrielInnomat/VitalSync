using GaWeCodes.Thessera.Domain.Rules;

namespace VitalSync.People.Domain.Measurements;

public sealed record BodyWeight
{
    private BodyWeight(decimal kilograms) => Kilograms = kilograms;

    public decimal Kilograms { get; }

    public static BodyWeight FromKilograms(decimal kilograms)
    {
        RuleChecker.CheckAllValidationRules(
            new BodyWeightMustBeInRange(kilograms),
            new BodyWeightMustHaveAtMostOneDecimal(kilograms));
        return new BodyWeight(decimal.Round(kilograms, 1));
    }
}
