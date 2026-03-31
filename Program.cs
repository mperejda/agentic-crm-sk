
using System;
using System.Threading.Tasks;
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
        builder.Plugins.AddFromObject(new CrmService(), "CrmPlugin");
        
        var kernel = builder.Build();
        var agent = new SimpleAgent(kernel);

        Console.WriteLine("Agentic CRM Assistant (Semantic Kernel Powered)");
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
