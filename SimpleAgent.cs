using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using System.Threading.Tasks;

public class SimpleAgent
{
    private readonly Kernel _kernel;
    private readonly IChatCompletionService _chat;
    private readonly ChatHistory _history;

    public SimpleAgent(Kernel kernel)
    {
        _kernel = kernel;
        _chat = kernel.GetRequiredService<IChatCompletionService>();
        _history = new ChatHistory();
    }

    public async Task<string> Handle(string input)
    {
        // On first run, load the system prompt from the plugin
        if (_history.Count == 0)
        {
            var systemPrompt = await _kernel.InvokeAsync<string>("CrmAssistant", "skprompt");
            _history.AddSystemMessage(systemPrompt ?? "You are a helpful CRM assistant.");
        }

        _history.AddUserMessage(input);

        var settings = new OpenAIPromptExecutionSettings 
        { 
            ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions 
        };
        
        var result = await _chat.GetChatMessageContentAsync(_history, settings, _kernel);
        
        _history.Add(result);
        
        return result.ToString();
    }
}
