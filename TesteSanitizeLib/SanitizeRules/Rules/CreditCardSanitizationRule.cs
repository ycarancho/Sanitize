using System.Text.RegularExpressions;
using TesteSanitizeLib.SanitizeRules.Context;
using TesteSanitizeLib.SanitizeRules.SanitizeContract;

namespace TesteSanitizeLib.SanitizeRules.Rules;

public class CreditCardSanitizationRule : SanitizeRuleBase
{
    private readonly Regex _creditCardRegex = new Regex(
        @"\b\d{4}[\s-]?\d{4}[\s-]?\d{4}[\s-]?\d{4}\b",
        RegexOptions.Compiled);
    public override SanitizationContext Apply(SanitizationContext context)
    {
        var sanitized = _creditCardRegex.Replace(context.OriginalContent,
                                                 match => SanitizeCreditCard(match.Value));
        context.OriginalContent = sanitized;
        if(Next != null)
            return Next.Apply(context);
        return context;
    }
    private string SanitizeCreditCard(string cardNumber)
    {
        var cleaned = new string(cardNumber.Where(char.IsDigit).ToArray());
        return cleaned.Length == 16 ? $"**** **** **** {cleaned.Substring(12, 4)}" : "**** **** **** ****";
    }
}
