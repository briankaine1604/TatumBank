using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;
using TatumBank.BLL.Accounts;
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

namespace TatumBank.Api.Extensions;

// Groups the app's service registrations so Program.cs stays short.
// Each method registers one area and returns the collection so calls can be chained.
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services)
    {
        services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
        services.AddScoped<UnitOfWork>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<UnitOfWork>());
        services.AddScoped<IDbSession>(sp => sp.GetRequiredService<UnitOfWork>());
        services.AddScoped<ILedger, Ledger>();

        return services;
    }

    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IProviderSettingsRepository, ProviderSettingsRepository>();
        services.AddScoped<IProviderSwitchLogRepository, ProviderSwitchLogRepository>();
        services.AddScoped<ITransferRepository, TransferRepository>();
        services.AddScoped<IAdminRepository, AdminRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IBillPaymentRepository, BillPaymentRepository>();
        services.AddScoped<IAdminAccountRepository, AdminAccountRepository>();
        services.AddScoped<IAccountStatusLogRepository, AccountStatusLogRepository>();

        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Helpers
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IAccountNumberGenerator, AccountNumberGenerator>();

        // Services
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAdminAuthService, AdminAuthService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<ITransactionService, TransactionService>();
        services.AddScoped<ITransferService, TransferService>();
        services.AddScoped<IProviderSettingsService, ProviderSettingsService>();
        services.AddScoped<IPurchaseBillService, PurchaseBillService>();
        services.AddScoped<IAdminAccountService, AdminAccountService>();
        services.AddScoped<ITransactionHistoryService, TransactionHistoryService>();

        // Factory
        services.AddScoped<IBillProviderFactory, BillProviderFactory>();

        return services;
    }

    // Each provider gets its own HttpClient, and is registered under its
    // BillProvider key so the factory builds only the one it asks for.
    public static IServiceCollection AddBillProviders(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<VTpassSettings>(configuration.GetSection("Providers:VTpass"));
        services.AddHttpClient<VTpassBillProvider>((sp, client) =>
        {
            var settings = sp.GetRequiredService<IOptions<VTpassSettings>>().Value;
            client.BaseAddress = new Uri(settings.BaseUrl);
            client.DefaultRequestHeaders.Add("api-key", settings.ApiKey);
            client.DefaultRequestHeaders.Add("secret-key", settings.SecretKey);
            client.DefaultRequestHeaders.Add("public-key", settings.PublicKey);
            client.Timeout = TimeSpan.FromSeconds(30);
        });
        services.AddKeyedTransient<IBillProvider>(BillProvider.VTpass,
            (sp, _) => sp.GetRequiredService<VTpassBillProvider>());

        services.Configure<CoralPaySettings>(configuration.GetSection("Providers:CoralPay"));
        services.AddHttpClient<CoralPayBillProvider>((sp, client) =>
        {
            var settings = sp.GetRequiredService<IOptions<CoralPaySettings>>().Value;
            client.BaseAddress = new Uri(settings.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(30);
        });
        services.AddKeyedTransient<IBillProvider>(BillProvider.CoralPay,
            (sp, _) => sp.GetRequiredService<CoralPayBillProvider>());

        return services;
    }

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = configuration["Jwt:Issuer"],
                ValidAudience = configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!))
            };
        });

        return services;
    }

    public static IServiceCollection AddSwaggerWithJwt(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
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

        return services;
    }
}