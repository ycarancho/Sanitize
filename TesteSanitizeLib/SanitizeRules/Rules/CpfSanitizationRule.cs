using System.Text.RegularExpressions;
using TesteSanitizeLib.SanitizeRules.Context;
using TesteSanitizeLib.SanitizeRules.SanitizeContract;

namespace TesteSanitizeLib.SanitizeRules.Rules;

public class CpfSanitizationRule : SanitizeRuleBase
{
    private static readonly Regex _cpfRegex = new Regex(@"\b\d{3}\.?\d{3}\.?\d{3}-?\d{2}\b",
        RegexOptions.Compiled);

    public override SanitizationContext Apply(SanitizationContext context)
    {
        var sanitized = _cpfRegex.Replace(context.OriginalContent, 
                                          match => SanitizeCpf(match.Value)
                                          );
        context.OriginalContent = sanitized;
        if(Next != null)
            return Next.Apply(context);

        return context;
    }

    private string SanitizeCpf(string cpf)
    {
        //captura apenas os números do CPF,transformando-os em array, depois em string
        var cleaned = new string(cpf.Where(char.IsDigit).ToArray());
        return cleaned.Length == 11 ? $"***.***.***-{cleaned.Substring(9, 2)}" : "***.***.***-**";
    }
}
