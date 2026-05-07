using System.Text.Json;
using Meal.AI.Models;
using Meal.AI.Providers.Abstractions;
using Meal.Core;
using Meal.Core.Agents.Abstractions;
using Meal.Core.Enums;
using Meal.Core.Models;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OpenAI.Chat;

namespace Meal.AI.Agents;

public class MealGeneratorAgent(
    ILogger<MealGeneratorAgent> logger,
    [FromKeyedServices(PromptProvider.File)]
    IPromptProvider promptProvider) : IAgent<Recipe, string>
{
    private const string AgentName = "MealGeneratorAgent";
    private const string Prompt = "Gere uma receita com base neste JSON: ";
    private const float Temperature = 0.7f;
    
    public async Task<string> RunAsync(
        Recipe data, 
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Gerando receita com os ingredientes solicitados.");

        var client = new OpenAI.OpenAIClient(Configuration.OpenAi.ApiKey);
        var instructions = await promptProvider.GetPromptAsync(AgentName, cancellationToken);

        var agent = client
                    .GetChatClient(AIModels.Gpt4OMini)
                    .AsAIAgent(new ChatClientAgentOptions
                    {
                        Name = AgentName,
                        Description = "Agente especialista em montar receitas.",
                        ChatOptions = new ChatOptions
                        {
                            ModelId = AIModels.Gpt4OMini,
                            Temperature = Temperature,
                            Instructions = instructions
                        }
                    });

        var prompt = $"{Prompt} {JsonSerializer.Serialize(data)}";
        var response = await agent.RunAsync<string>(prompt, cancellationToken: cancellationToken);
        
        logger.LogInformation("Receita gerada");
        logger.LogInformation(response.Result);
        
        return response.Result;
    }
}