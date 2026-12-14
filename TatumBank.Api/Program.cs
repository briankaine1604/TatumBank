using Dapper;
using TatumBank.Api.Extensions;
using TatumBank.Api.Workers;
using TatumBank.Infrastructure.Database;

var builder = WebApplication.CreateBuilder(args);
SqlMapper.AddTypeHandler(new UtcDateTimeHandler());

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHybridCache();

// App registrations (see Extensions/ServiceCollectionExtensions.cs)
builder.Services
    .AddDatabase()
    .AddRepositories()
    .AddApplicationServices()
    .AddBillProviders(builder.Configuration)
    .AddJwtAuthentication(builder.Configuration)
    .AddSwaggerWithJwt();

// Re-checks pending and unknown bill payments every 5 minutes
builder.Services.AddHostedService<BillPaymentRecheckWorker>();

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