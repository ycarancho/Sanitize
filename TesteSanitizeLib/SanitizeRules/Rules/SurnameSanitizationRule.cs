using TesteSanitizeLib.SanitizeRules.Context;
using TesteSanitizeLib.SanitizeRules.SanitizeContract;

namespace TesteSanitizeLib.SanitizeRules.Rules;

public class SurnameSanitizationRule : SanitizeRuleBase
{
    public int Priority => 40;

    public override SanitizationContext Apply(SanitizationContext context)
    {
        throw new NotImplementedException();
    }
}
