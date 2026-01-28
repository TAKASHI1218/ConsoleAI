using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.AzureOpenAI;

var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

var endpoint = config["AzureOpenAI:Endpoint"];
var apiKey = config["AzureOpenAI:ApiKey"];
var deployment = config["AzureOpenAI:DeploymentName"];

var builder = Kernel.CreateBuilder();
builder.AddAzureOpenAIChatCompletion(
    deploymentName: deployment,
    endpoint: endpoint,
    apiKey: apiKey
);

var kernel = builder.Build();

string prompt = """
あなたは優秀なAIアシスタントです。
ユーザーの質問に丁寧に答えてください。
質問：{{$input}}
""";

var ask = kernel.CreateFunctionFromPrompt(prompt);
var result = await kernel.InvokeAsync(ask, new()
{
    ["input"] = "AzureOpenAIについて教えて。"
});

Console.WriteLine(result);
