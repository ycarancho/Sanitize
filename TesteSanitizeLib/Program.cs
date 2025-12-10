using TesteSanitizeLib.Recognizers;
using TesteSanitizeLib.SanitizeRules.Rules;
using TesteSanitizeLib.SanitizeRules.SanitizeContract;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
//builder.Services.AddSingleton<SanittizeEmail>();
//builder.Services.AddSingleton<ISanitizationRules, CpfSanitizationRule>(); //5
//builder.Services.AddSingleton<ISanitizationRules, RgSanitizationRule>(); //6
//builder.Services.AddSingleton<ISanitizationRules, CnpjSanitizationRule>(); //7
//builder.Services.AddSingleton<ISanitizationRules, CepSanitizationRule>(); //8
//builder.Services.AddSingleton<ISanitizationRules, PhoneNumberSanitizationRule>(); //10
//builder.Services.AddSingleton<ISanitizationRules, CreditCardSanitizationRule>(); //15
//builder.Services.AddSingleton<ISanitizationRules, CvvSanitizationRule>(); //20
//builder.Services.AddSingleton<ISanitizationRules, CurrencySanitizationRule>(); //25
//builder.Services.AddSingleton<ISanitizationRules, DateSanitizationRule>(); //30
////builder.Services.AddSingleton<ISanitizationRules, AddressSanitizationRule>(); //35
////builder.Services.AddSingleton<ISanitizationRules, SurnameSanitizationRule>(); //40
//builder.Services.AddSingleton<ISanitizationRules, EmailSanitizationRule>(); //45
//builder.Services.AddScoped<ISanitizationRules, SanitizeRuleBase>();
builder.Services.AddSingleton<ISanitizeEmail, SanittizeEmail>();




var app = builder.Build();

//var emailBody = "Assunto: Confirmação de Compra – Pedido #12345\r\n\r\nPrezado(a) Cliente,\r\n\r\n Agradecemos por sua compra em nossa loja! Seguem os detalhes do seu pedido para conferência:\r\n\r\nNúmero do Pedido: #12345\r\nData da Compra: 15/08/2024\r\nValor Total: R$ 499,90\r\nForma de Pagamento: Cartão de Crédito\r\n\r\nDados do Cartão (apresentados parcialmente para segurança):\r\n\r\nNome no Cartão: FULANO DA SILVA\r\n\r\nNúmero: 4111 1111 1111 1111\r\n\r\nValidade: 05/2028\r\n\r\nCVV: 9999\r\n\r\nDados Pessoais (fictícios):\r\n\r\nCPF: 123.456.789-00\r\n\r\nCNPJ (se aplicável): 12.345.678/0001-99\r\n\r\nTelefone/Celular: (11) 98765-4321\r\n\r\nEndereço de Entrega:\r\nRua Exemplo, 123 – Bairro Modelo\r\nSão Paulo/SP – CEP: 01234-567\r\n\r\nCaso não tenha reconhecido esta compra, entre em contato imediatamente pelo nosso SAC: (11) 1234-5678 ou responda este e-mail.\r\n\r\nAtenciosamente,\r\nEquipe Exemplo Ltda.\r\nwww.exemplo.com.br";
//var email2 = "O cliente João Silva, residente na Rua das Flores, 123 - Centro, " +
//                    "entrou em contato para solicitar suporte técnico. " +
//                    "A Sra. Maria Oliveira também reportou o mesmo problema.";

//var sanittize = scope.ServiceProvider.GetRequiredService<ISanitizeEmail>();
//var sanitizedEmailBody = sanittize.Sanitize(emailBody);
//Console.WriteLine(sanitizedEmailBody);
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
