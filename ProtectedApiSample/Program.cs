using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Identity.Client;
using Microsoft.Identity.Web;
using System.Configuration;
using ProtectedApiSample.ChatServices;
using Microsoft.SemanticKernel;
using Microsoft.Extensions.DependencyInjection;
using ProtectedApiSample.Plugins.FlightTrackerPlugin;
using Microsoft.SemanticKernel.Plugins.Core;
using Microsoft.SemanticKernel.ChatCompletion;


var builder = WebApplication.CreateBuilder(args);

// 1. Pull in the Configuration for AAD Authentication
var allConfig = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false)
    .AddUserSecrets<Program>()
    .AddEnvironmentVariables()
    .AddCommandLine(args)
    .Build();

// 2. Apply it to the MiddleWare (Microsoft.Identity.Web)
builder.Services.AddMicrosoftIdentityWebApiAuthentication(allConfig, "AzureAd", "Bearer", true);
    
// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add semantic Kernle Config here
builder.Services.AddSingleton<ChatService>(serviceProvider =>
{
    // Build a semantic kernel
    var skBuilder = Kernel.CreateBuilder();
    // Add the Azure OpenAI Chat Completion
    
    skBuilder.AddAzureOpenAIChatCompletion(serviceId: "GPT4-COMPLETION" , deploymentName: "GPT4",
        endpoint: allConfig["AOI_ENDPOINT"] ?? string.Empty,
        apiKey: allConfig["AOI_KEY"] ?? string.Empty);
    // adding OOTB and Custom Plugins
    #pragma warning disable SKEXP0050
    skBuilder.Plugins.AddFromType<TimePlugin>();
    skBuilder.Plugins.AddFromObject(
        new FlightTrackerPlugin(
                allConfig["TRACKER_KEY"] ?? string.Empty), 
                nameof(FlightTrackerPlugin)
                );
    // Build the kernel
    var kernel = skBuilder.Build();
    // get the chatcompletion service by serviceID
    // Get chat completion service
    var skChatService = kernel.GetRequiredService<IChatCompletionService>();
    return new ChatService(kernel);
});
                    

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    
}

app.UseCertificateForwarding();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
