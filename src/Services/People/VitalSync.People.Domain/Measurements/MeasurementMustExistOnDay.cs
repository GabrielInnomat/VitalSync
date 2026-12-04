using GaWeCodes.Thessera.Domain.Rules;

namespace VitalSync.People.Domain.Measurements;

public sealed record MeasurementMustExistOnDay(bool HasValueOnDay) : IBusinessRule
{
    public string Code => "measurement.day.no-value";

    public string Message => "The measurement has no value on this day.";

    public bool IsBroken() => !HasValueOnDay;
}
