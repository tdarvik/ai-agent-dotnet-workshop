using System.ClientModel;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenAI;

namespace FinanceAssistant.Services;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddChatClient(this IServiceCollection services, IConfiguration config)
    {
        var endpoint = config["AzureOpenAI:Endpoint"]
            ?? throw new InvalidOperationException("Missing AzureOpenAI:Endpoint.");
        var apiKey = config["AzureOpenAI:ApiKey"]
            ?? throw new InvalidOperationException("Missing AzureOpenAI:ApiKey.");
        var deployment = config["AzureOpenAI:Deployment"]
            ?? throw new InvalidOperationException("Missing AzureOpenAI:Deployment.");

        // The endpoint is the full v1 base URL: Foundry's /openai/v1/ or OpenAI's /v1/.
        // The trailing slash is normalised, so a paste without one still works.
        var apiBase = new Uri(endpoint.TrimEnd('/') + "/");

        return services.AddSingleton<IChatClient>(_ =>
            new OpenAIClient(
                    new ApiKeyCredential(apiKey),
                    new OpenAIClientOptions { Endpoint = apiBase })
                .GetChatClient(deployment)
                .AsIChatClient()
                // No reasoning effort pinned here: the chat deployment runs gpt-4.1-mini,
                // which isn't a reasoning model and rejects reasoning_effort.
                // The builder stays so later steps can add stages to the pipeline.
                .AsBuilder()
                // .UseFunctionInvocation()
                .Build());
    }

    public static IServiceCollection AddEmbeddingGenerator(this IServiceCollection services, IConfiguration config)
    {
        var endpoint = config["AzureOpenAI:Endpoint"]
            ?? throw new InvalidOperationException("Missing AzureOpenAI:Endpoint.");
        var apiKey = config["AzureOpenAI:ApiKey"]
            ?? throw new InvalidOperationException("Missing AzureOpenAI:ApiKey.");
        var embeddingDeployment = config["AzureOpenAI:EmbeddingDeployment"]
            ?? throw new InvalidOperationException("Missing AzureOpenAI:EmbeddingDeployment.");

        var apiBase = new Uri(endpoint.TrimEnd('/') + "/");

        return services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(_ =>
            new OpenAIClient(
                    new ApiKeyCredential(apiKey),
                    new OpenAIClientOptions { Endpoint = apiBase })
                .GetEmbeddingClient(embeddingDeployment)
                .AsIEmbeddingGenerator());
    }
}