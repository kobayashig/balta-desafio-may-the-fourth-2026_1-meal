using Meal.Core.Enums;
using Meal.Core.Services.Abstractions;
using Meal.Infra.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Meal.Infra;

public static class DependencyInjection
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IMealService, MealService>();

        return services;
    }
}