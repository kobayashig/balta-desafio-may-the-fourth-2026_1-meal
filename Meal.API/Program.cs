using Meal.AI;
using Meal.API.Dtos;
using Meal.API.Extensions;
using Meal.Core;
using Meal.Core.Services.Abstractions;
using Meal.Infra;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

Configuration.OpenAi.ApiKey =
    builder.Configuration.GetValue<string>("OpenAi:ApiKey") ??
    throw new Exception("Open ai API Key not found in configuration");

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddAgents();
builder.Services.AddServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi("/openapi/{documentName}.json");
        app.MapScalarApiReference(options =>
        {
            options.WithOpenApiRoutePattern("/openapi/{documentName}.json");
            options.AddDocument("v1");
        });
    
        // Optional: Automatically redirect root URL to the Scalar UI
        app.MapGet("/", () => Results.Redirect("/scalar"));
}

app.UseHttpsRedirection();

app.MapPost("/Recipe", async (
       IMealService service,
       RecipeRequestDto request,
       CancellationToken ct) =>
   {
       var result = await service.SendAsync(request.ConvertDtoToObject(), ct);

       return result;
   })
.WithName("PostRecipe");

app.Run();