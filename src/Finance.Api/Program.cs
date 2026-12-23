using Finance.Api.Infrastructure.Persistence;
using Finance.Api.Infrastructure.Mediator;
using FluentValidation;
using Finance.Api.Infrastructure.Validation;
using Finance.Api.Infrastructure.Endpoints;

var builder = WebApplication.CreateBuilder(args);
var assembly = typeof(Program).Assembly;

builder.Services.AddOpenApi();
builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddCustomMediator(assembly);
builder.Services.AddValidatorsFromAssembly(assembly);
builder.Services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
builder.Services.AddEndpoints(assembly);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapEndpoints();

app.Run();