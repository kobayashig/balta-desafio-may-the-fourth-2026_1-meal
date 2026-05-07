using Meal.Core.Models;

namespace Meal.Core.Services.Abstractions;

public interface IMealService
{
    Task<string> SendAsync(Recipe recipe, CancellationToken ct);
}