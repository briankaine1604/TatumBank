using Dapper;
using TatumBank.Api.Extensions;
using TatumBank.Api.Workers;
using TatumBank.BLL.Common;
using TatumBank.Infrastructure.Database;

var builder = WebApplication.CreateBuilder(args);
SqlMapper.AddTypeHandler(new UtcDateTimeHandler());

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(o =>
    {
        o.InvalidModelStateResponseFactory = ctx =>
        {
            var message = string.Join(" ", ctx.ModelState.Values
                .SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return Result<object>
                .Fail(new Error(ResultKind.Validation, "ValidationFailed", message))
                .ToActionResult();
        };
    });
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

app.UseExceptionHandler(a => a.Run(async ctx =>
{
    ctx.Response.StatusCode = 500;
    await ctx.Response.WriteAsJsonAsync(Result<object>
        .Fail(new Error(ResultKind.Failure, "ServerError", "An unexpected error occurred.")));
}));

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