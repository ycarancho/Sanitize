using TesteSanitizeLib.SanitizeRules.SanitizeContract;

namespace TesteSanitizeLib.Recognizers;

public interface ISanitizeEmail
{
    public string Sanitize(string emailBody, ISanitizationRules handle);
}
