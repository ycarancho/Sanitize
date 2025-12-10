using System.Text;
using System.Text.RegularExpressions;
using TesteSanitizeLib.SanitizeRules.Context;
using TesteSanitizeLib.SanitizeRules.SanitizeContract;

namespace TesteSanitizeLib.SanitizeRules.Rules;

public class CvvSanitizationRule : SanitizeRuleBase
{
    private static readonly Regex _cvvRegex = new Regex(@"\b\d{3,4}\b", RegexOptions.Compiled);
    public override SanitizationContext Apply(SanitizationContext context)
    {
        var stringBuilder = new StringBuilder(context.OriginalContent);

        var sanitized = SanitizeCvv(stringBuilder);

        context.OriginalContent = sanitized;
        if(Next != null)
            return Next.Apply(context);
        return context;
    }
    private string SanitizeCvv(StringBuilder originalContent)
    {
        var matches = _cvvRegex.Matches(originalContent.ToString());
        foreach (Match match in matches.Cast<Match>().OrderByDescending(m => m.Index)) {
            if(NearCvvKeyWords(originalContent.ToString(), match.Index)){
                originalContent.Remove(match.Index, match.Length)
                  .Insert(match.Index, "***");
            }
        }
        return originalContent.ToString();
    }
    private bool NearCvvKeyWords(string text, int cvvIndex)
    {
        string procedingText = text.Substring(Math.Max(0, cvvIndex - 10), 10);
        return Regex.IsMatch(procedingText, @"(CVV|CVC|CID|CVV2|Código|Cód|Security Code|Verificação)\b",
               RegexOptions.IgnoreCase);
    }
}
