using Microsoft.Recognizers.Text;
using Microsoft.Recognizers.Text.Sequence;
using Microsoft.Recognizers.Text.Utilities;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using TesteSanitizeLib.SanitizeRules.Context;
using TesteSanitizeLib.SanitizeRules.SanitizeContract;

namespace TesteSanitizeLib.SanitizeRules.Rules;

public class PhoneNumberSanitizationRule : SanitizeRuleBase
{
    private static readonly Regex _regexBrazilianPhones = new Regex(@"\b(?:\(?\d{2}\)?)?\s?(?:9\d{4}-\d{4}|\d{4}-\d{4})\b");
    //public SanitizationContext Apply(SanitizationContext context)
    //{
    //    //var phones = SequenceRecognizer.RecognizePhoneNumber(context.OriginalContent, culture);
    //    //var emailBody = context.OriginalContent;
    //    //foreach (var phone in phones.OrderByDescending(p => p.Start))
    //    //{
    //    //    var phoneLenght = phone.End - phone.Start + 1;
    //    //    emailBody = emailBody.Remove(phone.Start, phoneLenght)
    //    //        .Insert(phone.Start, "(XX) XXXX-XXXX)");
    //    //}
    //    var sanitized = _regexBrazilianPhones.Replace(context.OriginalContent,
    //                                                   match => SanitizePhoneNumber(match.Value)
    //                                      );
    //    context.OriginalContent = sanitized;
    //    return context;
    //}
    public override SanitizationContext Apply(SanitizationContext context)
    {
        var sanitized = _regexBrazilianPhones.Replace(context.OriginalContent,
            match => SanitizePhoneNumber(match.Value));

        context.OriginalContent = sanitized;
        if (Next != null)
            return Next.Apply(context);
        return context;
    }

    private string SanitizePhoneNumber(string phoneNumber)
    {
        var cleaned = new string(phoneNumber.Where(char.IsDigit).ToArray());
        return cleaned.Length == 11 ? "(XX) XXXXX-XXXX" : "XXXXX-XXXX";
    }


}
