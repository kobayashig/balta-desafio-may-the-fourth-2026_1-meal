namespace Meal.Core.Models;

public class Recipe
{
    public required List<string> Ingredients { get; set; }
    public int TimeInMinutes { get; set; }
}