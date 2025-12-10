namespace TesteSanitizeLib.Recognizers;
using Microsoft.Recognizers.Text;
using Microsoft.Recognizers.Text.DateTime;
using Microsoft.Recognizers.Text.NumberWithUnit;
using Microsoft.Recognizers.Text.Sequence;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using TesteSanitizeLib.SanitizeRules.Context;
using TesteSanitizeLib.SanitizeRules.Rules;
using TesteSanitizeLib.SanitizeRules.SanitizeContract;

public class SanittizeEmail : ISanitizeEmail
{
    public string Sanitize(string emailBody, ISanitizationRules handle)
    {
        SanitizationContext context = new SanitizationContext { OriginalContent = emailBody };
        context = handle.Apply(context);
        return context.OriginalContent;
    }
}
