using GaWeCodes.Thessera.Domain.Rules;

namespace VitalSync.People.Domain.Tests;

internal static class Violations
{
    public static string CodeOf(Action action) =>
        Assert.Single(Assert.Throws<DomainValidationException>(action).Violations).Code;

    public static IReadOnlyList<string> CodesOf(Action action) =>
        [.. Assert.Throws<DomainValidationException>(action).Violations.Select(violation => violation.Code)];

    public static string BrokenRuleOf(Action action) =>
        Assert.Single(Assert.Throws<BusinessRuleViolationException>(action).Violations).Code;
}
