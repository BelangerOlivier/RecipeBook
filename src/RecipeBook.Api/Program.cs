using System;
using System.Text.Json.Serialization;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using RecipeBook.Api.Common;
using RecipeBook.Api.Common.Endpoints;
using RecipeBook.Api.Infrastructure;
using RecipeBook.Api.Infrastructure.Seeding;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
// Numbers must be JSON numbers, so the OpenAPI document does not also allow strings.
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddInfrastructure();
builder.Services.AddFeatures();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi(options =>
{
    options.CreateSchemaReferenceId = type =>
    {
        var id = OpenApiOptions.CreateDefaultSchemaReferenceId(type);
        return id is null ? null : type.Type.DeclaringType?.Name + id;
    };
});

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    await app.Services.ResetDatabaseAsync();
}

app.UseHttpsRedirection();

app.MapEndpoints("/api");

await app.RunAsync();