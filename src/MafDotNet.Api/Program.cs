
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using OllamaSharp;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddOpenApi();

var endpoint = builder.Configuration["Ollama:Endpoint"]
               ?? throw new InvalidOperationException("OLLAMA_ENDPOINT is not set.");
var modelName = builder.Configuration["Ollama:ModelName"]
                ?? throw new InvalidOperationException("OLLAMA_MODEL_NAME is not set.");

IChatClient chatClient = new OllamaApiClient(new Uri(endpoint), modelName);
builder.Services.AddKeyedSingleton("gandalf", chatClient);

builder.AddAIAgent("gandalf", instructions: "you are a helpful wizard", description: "an aggent called gandalf", chatClientServiceKey: "gandalf");

builder.Services.AddOpenAIResponses();
builder.Services.AddOpenAIConversations();

var app = builder.Build();

// Map Aspire default endpoints (/health, /alive) in development.
app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapOpenAIResponses();
app.MapOpenAIConversations();

app.UseHttpsRedirection();

app.Run();

