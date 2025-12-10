using Microsoft.Recognizers.Text;
using Microsoft.Recognizers.Text.DateTime;
using System.Globalization;
using TesteSanitizeLib.SanitizeRules.Context;
using TesteSanitizeLib.SanitizeRules.SanitizeContract;

namespace TesteSanitizeLib.SanitizeRules.Rules;

public class DateSanitizationRule : SanitizeRuleBase
{
    private string culture = CultureInfo.GetCultureInfo("pt-BR").ToString();

    public override SanitizationContext Apply(SanitizationContext context)
    {
        var dates = DateTimeRecognizer.RecognizeDateTime(context.OriginalContent, culture);
        var emailBody = context.OriginalContent;
        foreach (var date in dates.OrderByDescending(p => p.Start))
        {
            var dateLenght = date.End - date.Start + 1;
            emailBody = emailBody.Remove(date.Start, dateLenght)
                                 .Insert(date.Start, "[DATA REDIGIDA]");
        }
        context.OriginalContent = emailBody;
        if (Next != null)
            return Next.Apply(context);
        return context;
    }
}
