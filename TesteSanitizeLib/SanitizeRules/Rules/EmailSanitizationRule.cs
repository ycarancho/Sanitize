using System.Text.RegularExpressions;
using TesteSanitizeLib.Recognizers;
using TesteSanitizeLib.SanitizeRules.Context;
using TesteSanitizeLib.SanitizeRules.SanitizeContract;

namespace TesteSanitizeLib.SanitizeRules.Rules;

public class EmailSanitizationRule : SanitizeRuleBase
{
    private readonly Regex _emailRegex = new(@"\b[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}\b", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    public override SanitizationContext Apply(SanitizationContext context)
    {
        var sanitized = _emailRegex.Replace(context.OriginalContent,
                                            match => SanitizeEmail(match.Value));
        context.OriginalContent = sanitized;
        if(Next != null)
            return Next.Apply(context);
        return context;
    }

    private string SanitizeEmail(string email)
    {
        try
        {
            var parts = email.Split('@');
            string username = parts[0];
            string domain = parts[1];
            //Mantem a primeira e ultima letra do username
            var sanitizedUsername = username.Length > 2 ? $"{username[0]}***{username[^1]}" : "***";
            return $"{sanitizedUsername}@{domain}";
        }
        catch
        {
            return "***@****.***";
        }
    }
}
