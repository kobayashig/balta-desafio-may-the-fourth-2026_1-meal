using Meal.API.Dtos;
using Meal.Core.Models;

namespace Meal.API.Extensions;

public static class ConvertToObject
{
    public static Recipe ConvertDtoToObject(this RecipeRequestDto recipeRequestDto) => new()
    {
        Ingredients = recipeRequestDto.Ingredients,
        TimeInMinutes = recipeRequestDto.TimeInMinutes
    };
}