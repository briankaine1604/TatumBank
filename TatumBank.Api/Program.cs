using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;
using TatumBank.Api.Workers;
using TatumBank.BLL.Accounts.Interface;
using TatumBank.BLL.Accounts.Services;
using TatumBank.BLL.Admins.Interface;
using TatumBank.BLL.Admins.Services;
using TatumBank.BLL.Auth.Interface;
using TatumBank.BLL.Auth.Services;
using TatumBank.BLL.BillPayments.Interface;
using TatumBank.BLL.BillPayments.Providers;
using TatumBank.BLL.BillPayments.ProviderSelection.Interface;
using TatumBank.BLL.BillPayments.ProviderSelection.Services;
using TatumBank.BLL.BillPayments.Services;
using TatumBank.BLL.Common.Interface;
using TatumBank.BLL.Customers.Interface;
using TatumBank.BLL.Transactions.Interface;
using TatumBank.BLL.Transactions.Service;
using TatumBank.BLL.Transfers.Interface;
using TatumBank.BLL.Transfers.Service;
using TatumBank.Domain.Enums;
using TatumBank.Infrastructure.Database;
using TatumBank.Infrastructure.Providers.CoralPay;
using TatumBank.Infrastructure.Providers.VTpass;
using TatumBank.Infrastructure.Repositories;
using TatumBank.Infrastructure.Security;

var builder = WebApplication.CreateBuilder(args);
SqlMapper.AddTypeHandler(new UtcDateTimeHandler());
//var connectionString = builder.Configuration.GetConnectionString("Default");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHybridCache();

// Database plumbing
builder.Services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
builder.Services.AddScoped<UnitOfWork>();
builder.Services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<UnitOfWork>());
builder.Services.AddScoped<IDbSession>(sp => sp.GetRequiredService<UnitOfWork>());
builder.Services.AddScoped<ILedger, Ledger>();

// Repositories
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<IProviderSettingsRepository, ProviderSettingsRepository>();
builder.Services.AddScoped<IProviderSwitchLogRepository, ProviderSwitchLogRepository>();
builder.Services.AddScoped<ITransferRepository, TransferRepository>();
builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<IBillPaymentRepository, BillPaymentRepository>();
builder.Services.AddScoped<IAdminAccountRepository, AdminAccountRepository>();
builder.Services.AddScoped<IAccountStatusLogRepository, AccountStatusLogRepository>();


// Helpers
builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();
builder.Services.AddSingleton<IAccountNumberGenerator, AccountNumberGenerator>();

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IProviderSettingsService, ProviderSettingsService>();
builder.Services.AddScoped<IAdminAuthService, AdminAuthService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<IPurchaseBillService, PurchaseBillService>();
builder.Services.AddHostedService<BillPaymentRecheckWorker>();
builder.Services.AddScoped<IAdminAccountService, AdminAccountService>();

//Factory
builder.Services.AddScoped<IBillProviderFactory, BillProviderFactory>();
builder.Services.AddScoped<ITransferService, TransferService>();
builder.Services.AddScoped<ITokenService, TokenService>();

//providers
builder.Services.Configure<VTpassSettings>(builder.Configuration.GetSection("Providers:VTpass"));
builder.Services.AddHttpClient<VTpassBillProvider>((sp,client) => { 

    var settings = sp.GetRequiredService<IOptions<VTpassSettings>>().Value;
    client.BaseAddress = new Uri(settings.BaseUrl);
    client.DefaultRequestHeaders.Add("api-key", settings.ApiKey);
    client.DefaultRequestHeaders.Add("secret-key", settings.SecretKey);
    client.DefaultRequestHeaders.Add("public-key", settings.PublicKey);
    client.Timeout = TimeSpan.FromSeconds(30);
});
builder.Services.AddKeyedTransient<IBillProvider>(BillProvider.VTpass,
    (sp, _) => sp.GetRequiredService<VTpassBillProvider>());

builder.Services.Configure<CoralPaySettings>(builder.Configuration.GetSection("Providers:CoralPay"));
builder.Services.AddHttpClient<CoralPayBillProvider>((sp, client) =>
{
    var settings = sp.GetRequiredService<IOptions<CoralPaySettings>>().Value;
    client.BaseAddress = new Uri(settings.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddKeyedTransient<IBillProvider>(BillProvider.CoralPay,
    (sp, _) => sp.GetRequiredService<CoralPayBillProvider>());

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
});

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste your JWT here (no need to type 'Bearer ')."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();