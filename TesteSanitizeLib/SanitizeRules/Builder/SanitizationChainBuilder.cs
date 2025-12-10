using TesteSanitizeLib.SanitizeRules.SanitizeContract;

namespace TesteSanitizeLib.SanitizeRules.Builder;

public class SanitizationChainBuilder
{
    private readonly List<ISanitizationRules> _rules = new();
    public SanitizationChainBuilder AddRule(ISanitizationRules rule)
    {
        _rules.Add(rule);
        return this;
    }

    public ISanitizationRules Build()
    {
        if (_rules.Count == 0) return null;

        for (int i = 0; i < _rules.Count - 1; i++)
        {
            _rules[i].SetNext(_rules[i + 1]);
        }
        return _rules[0];
    }
}
