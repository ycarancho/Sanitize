using System.Text.RegularExpressions;
using TesteSanitizeLib.SanitizeRules.Context;
using TesteSanitizeLib.SanitizeRules.SanitizeContract;

namespace TesteSanitizeLib.SanitizeRules.Rules;

public class RgSanitizationRule : SanitizeRuleBase
{
    //private static readonly Regex _rgRegex = new(@"\b\d{1,2}\.\d{3}\.\d{3}-[A-Za-z0-9]\b|\b\d{7,8}[A-Za-z0-9]\b");
    //private static readonly Regex _rgRegex = new(@"(^\d{1,2}).?(\d{3}).?(\d{3})-?(\d{1}|X|x$)");
    private static readonly Regex _rgRegex = new(@"\b(?:\d{1,2}\.)?\d{3}\.\d{3}-?\d{1}|\b\d{7,9}-?\d{1}\b");

    public override SanitizationContext Apply(SanitizationContext context)
    {
        var sanitized = _rgRegex.Replace(context.OriginalContent,
                                         match => SaniziteRg(match.Value));
        context.OriginalContent = sanitized;
        if (Next != null)
            return Next.Apply(context);
        return context;
    }

    private string SaniziteRg(string value)
    {
        var cleaned = new string(value.Where(char.IsLetterOrDigit).ToArray());
        return cleaned.Length >= 7 ? $"**.***.***-{cleaned.Substring(cleaned.Length - 1, 1)}" : "***.***.*";
    }
}
