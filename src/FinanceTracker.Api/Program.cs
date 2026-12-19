using System.Text.Json.Serialization;
using FinanceTracker.Api.Common.Extensions;
using FinanceTracker.Api.Common.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddAuthenticationAndAuthorization(builder.Configuration);
builder.Services.AddFrontendCors(builder.Configuration);
builder.Services.AddApiDocumentation();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddHealthChecks();

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

await app.ApplyMigrationsAndSeedAsync();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseApiDocumentation();
}

app.UseCors(CorsExtensions.FrontendPolicy);
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health").AllowAnonymous();

app.Run();
