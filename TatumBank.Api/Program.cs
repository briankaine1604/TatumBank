using TatumBank.BLL.Accounts.Interface;
using TatumBank.BLL.Accounts.Services;
using TatumBank.BLL.Auth.Interface;
using TatumBank.BLL.Auth.Services;
using TatumBank.BLL.BillPayments.Providers;
using TatumBank.BLL.BillPayments.ProviderSelection.Interface;
using TatumBank.BLL.BillPayments.ProviderSelection.Services;
using TatumBank.BLL.Common.Interface;
using TatumBank.BLL.Customers.Interface;
using TatumBank.Infrastructure.Database;
using TatumBank.Infrastructure.Repositories;
using TatumBank.Infrastructure.Security;
//using TatumBank.Infrastructure.Providers.VTpass;

var builder = WebApplication.CreateBuilder(args);
//var connectionString = builder.Configuration.GetConnectionString("Default");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHybridCache();

// Database plumbing
builder.Services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
builder.Services.AddScoped<UnitOfWork>();
builder.Services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<UnitOfWork>());
builder.Services.AddScoped<IDbSession>(sp => sp.GetRequiredService<UnitOfWork>());

// Repositories
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<IProviderSettingsRepository, ProviderSettingsRepository>();
builder.Services.AddScoped<IProviderSwitchLogRepository, ProviderSwitchLogRepository>();

// Helpers
builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();
builder.Services.AddSingleton<IAccountNumberGenerator, AccountNumberGenerator>();

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IProviderSettingsService, ProviderSettingsService>();


//Factory
builder.Services.AddScoped<IBillProviderFactory, BillProviderFactory>();

// Biller
//builder.Services.AddScoped<IBillProvider, VTpassBillProvider>();

var app = builder.Build();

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