using Meal.AI.Agents;
using Meal.AI.Providers;
using Meal.AI.Providers.Abstractions;
using Meal.Core.Agents.Abstractions;
using Meal.Core.Enums;
using Meal.Core.Models;
using Microsoft.Extensions.DependencyInjection;

namespace Meal.AI;

public static class DependencyInjection
{
    public static IServiceCollection AddAgents(this IServiceCollection services)
    {
        services.AddKeyedScoped<IAgent<Recipe, string>, MealGeneratorAgent>(AgentType.MealGenerator);

        services.AddKeyedTransient<IPromptProvider, FilePromptProvider>(PromptProvider.File);

        return services;
    }
}