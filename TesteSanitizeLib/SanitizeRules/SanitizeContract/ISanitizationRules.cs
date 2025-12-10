using TesteSanitizeLib.SanitizeRules.Context;

namespace TesteSanitizeLib.SanitizeRules.SanitizeContract;

public interface ISanitizationRules
{
    public ISanitizationRules SetNext(ISanitizationRules next);
    SanitizationContext Apply(SanitizationContext context);
}
