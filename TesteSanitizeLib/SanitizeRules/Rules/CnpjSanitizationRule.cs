using System.Text.RegularExpressions;
using TesteSanitizeLib.SanitizeRules.Context;
using TesteSanitizeLib.SanitizeRules.SanitizeContract;

namespace TesteSanitizeLib.SanitizeRules.Rules;

public class CnpjSanitizationRule : SanitizeRuleBase
{
    private static readonly Regex _cnpjRegex = new(@"\b\d{2}\.\d{3}\.\d{3}/\d{4}-\d{2}\b");
    public override SanitizationContext Apply(SanitizationContext context)
    {
        var sanitized = _cnpjRegex.Replace(context.OriginalContent,
                                           match => SanitizeCnpj(match.Value));
        context.OriginalContent = sanitized;
        //chama a proxima regra
        if (Next != null)
            return Next.Apply(context);

        return context;
    }

    private string SanitizeCnpj(string cnpj)
    {
        var cleaned = new string(cnpj.Where(char.IsDigit).ToArray());
        return cleaned.Length == 14 ? $"**.***.***/****-{cleaned.Substring(12, 2)}" : "**.***.***/****-**";
    }
}
