using System.Text.RegularExpressions;
using TesteSanitizeLib.SanitizeRules.Context;
using TesteSanitizeLib.SanitizeRules.SanitizeContract;

namespace TesteSanitizeLib.SanitizeRules.Rules;

public class CepSanitizationRule : SanitizeRuleBase
{
    private readonly Regex _cepRegex = new Regex(@"\b\d{5}-?\d{3}\b");
    public override SanitizationContext Apply(SanitizationContext context)
    {
        var sanitized = _cepRegex.Replace(context.OriginalContent,
                                          match => SanitizeCep(match.Value));
        context.OriginalContent = sanitized;
        if(Next != null)
            return Next.Apply(context);
        return context;
    }

    private string SanitizeCep(string cep)
    {
        var cleaned = new string(cep.Where(char.IsDigit).ToArray());
        return "*****-***";
    }
}
