
using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;

class Program
{
    static async Task Main(string[] args)
    {
        var modelId = Environment.GetEnvironmentVariable("OPENAI_MODEL_ID") ?? "gpt-4o";
        var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

        if (string.IsNullOrEmpty(apiKey))
        {
            Console.WriteLine("Error: OPENAI_API_KEY environment variable is not set.");
            return;
        }

        var builder = Kernel.CreateBuilder();
        builder.AddOpenAIChatCompletion(modelId, apiKey);
        
        // Register Plugins
        builder.Plugins.AddFromObject(new CrmService(), "CrmPlugin");
        builder.Plugins.AddFromObject(new KnowledgeBasePlugin(), "KBPlugin");
        
        // Load Prompts
        var promptsDir = Path.Combine(Directory.GetCurrentDirectory(), "prompts");
        builder.Plugins.AddFromPromptDirectory(Path.Combine(promptsDir, "CrmAssistant"), "CrmAssistant");

        var kernel = builder.Build();
        
        // Inject logger (optional but good practice for POC)
        using var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole().SetMinimumLevel(LogLevel.Warning));
        
        var agent = new SimpleAgent(kernel);

        Console.WriteLine("Agentic CRM Assistant (POC 0.1 - Semantic Kernel Powered)");
        Console.WriteLine("Type 'exit' to quit\n");

        while (true)
        {
            Console.Write("User: ");
            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input) || input == "exit") break;

            try
            {
                var response = await agent.Handle(input);
                Console.WriteLine($"Agent: {response}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}\n");
            }
        }
    }
}
