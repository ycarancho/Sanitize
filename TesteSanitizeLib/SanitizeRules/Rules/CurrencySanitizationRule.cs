using Microsoft.Recognizers.Text.NumberWithUnit;
using System.Globalization;
using TesteSanitizeLib.SanitizeRules.Context;
using TesteSanitizeLib.SanitizeRules.SanitizeContract;

namespace TesteSanitizeLib.SanitizeRules.Rules;

public class CurrencySanitizationRule : SanitizeRuleBase
{
    private string culture = CultureInfo.GetCultureInfo("pt-BR").ToString();

    public override SanitizationContext Apply(SanitizationContext context)
    {
        var moneyValues = NumberWithUnitRecognizer.RecognizeCurrency(context.OriginalContent, culture);
        var emailBody = context.OriginalContent;
        foreach (var moneyValue in moneyValues.OrderByDescending(p => p.Start))
        {
            var moneyLenght = moneyValue.End - moneyValue.Start + 1;
            emailBody = emailBody.Remove(moneyValue.Start, moneyLenght)
                                 .Insert(moneyValue.Start, "[VALOR MONETARIO REDIGIDO]");
        }
        context.OriginalContent = emailBody;
        if(Next != null)
            return Next.Apply(context);
        return context;
    }
}
