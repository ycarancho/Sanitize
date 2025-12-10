using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TesteSanitizeLib.Recognizers;
using TesteSanitizeLib.SanitizeRules.Builder;
using TesteSanitizeLib.SanitizeRules.Rules;

namespace TesteSanitizeLib.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        private readonly ISanitizeEmail _sanitizer;
        public ValuesController(ISanitizeEmail sanitizer)
        {
            _sanitizer = sanitizer;
        }
        [HttpPost]
        public IActionResult Post([FromBody] string emailBody)
        {
            var chain = new SanitizationChainBuilder()
                .AddRule(new CpfSanitizationRule())
                .AddRule(new RgSanitizationRule())
                .AddRule(new CnpjSanitizationRule())
                .AddRule(new CepSanitizationRule())
                .AddRule(new PhoneNumberSanitizationRule())
                .AddRule(new CreditCardSanitizationRule())
                .AddRule(new CvvSanitizationRule())
                .AddRule(new CurrencySanitizationRule())
                .AddRule(new DateSanitizationRule())
                .AddRule(new EmailSanitizationRule())
                .Build();

            var sanitizedContent = _sanitizer.Sanitize(emailBody, chain);
            return Ok(sanitizedContent);

        }
    }
}
