using TesteSanitizeLib.SanitizeRules.Context;

namespace TesteSanitizeLib.SanitizeRules.SanitizeContract;

public abstract class SanitizeRuleBase : ISanitizationRules
{
    protected ISanitizationRules Next { get; private set; }
    public ISanitizationRules SetNext(ISanitizationRules next)
    {
        Next = next;
        return next;
    }
    public abstract SanitizationContext Apply(SanitizationContext context);

}
