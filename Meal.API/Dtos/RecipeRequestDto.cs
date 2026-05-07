using System.ComponentModel.DataAnnotations;

namespace Meal.API.Dtos;

public record RecipeRequestDto(
    [Required]
    List<string> Ingredients,
    [Required]
    int TimeInMinutes);