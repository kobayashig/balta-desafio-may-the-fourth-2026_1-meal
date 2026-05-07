using Meal.Core.Agents.Abstractions;
using Meal.Core.Enums;
using Meal.Core.Models;
using Meal.Core.Services.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Meal.Infra.Services;

public class MealService(
    ILogger<MealService> logger,
    
    [FromKeyedServices(AgentType.MealGenerator)]
    IAgent<Recipe, string> mealGeneratorAgent) : IMealService
{
    public async Task<string> SendAsync(Recipe recipe, CancellationToken ct)
    {
        logger.LogInformation("Gerando receita...");
        var result = await mealGeneratorAgent.RunAsync(recipe, ct);

        return result;
    }
}