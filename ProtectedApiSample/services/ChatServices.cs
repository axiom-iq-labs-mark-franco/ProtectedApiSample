using System;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.ApiDescriptions;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Plugins.Core;
using ProtectedApiSample.Plugins.FlightTrackerPlugin;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Microsoft.SemanticKernel.ChatCompletion;
using ProtectedApiSample.models;


namespace ProtectedApiSample.ChatServices
{

public interface IChatService
{
    Task<string> GetChatResponse(string message);
}

public class ChatService : IChatService
{
    private readonly Kernel _kernel;
    ChatHistory history = [];

    public ChatService(Kernel kernel)
    {
        _kernel = kernel;
    }

    public async Task<string> GetChatResponse(string message)
    {
        
       // Add the message to the chat history
        history.AddUserMessage(message);
       
        OpenAIPromptExecutionSettings openAIPromptExecutionSettings = new()
        {
            MaxTokens = 800,
            ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions
        };

        // Get the response from the AI
        var response = await _kernel.GetRequiredService<IChatCompletionService>("GPT4-COMPLETION").GetChatMessageContentAsync(
                       history,
                       executionSettings: openAIPromptExecutionSettings
                    );

        return response.ToString();
    }

       
    }

}