using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using System.Threading.Tasks;

public class SimpleAgent
{
    private readonly Kernel _kernel;

    public SimpleAgent(Kernel kernel)
    {
        _kernel = kernel;
    }

    public async Task<string> Handle(string input)
    {
        var settings = new OpenAIPromptExecutionSettings 
        { 
            ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions 
        };
        
        var result = await _kernel.InvokePromptAsync(input, new KernelArguments(settings));
        return result.ToString();
    }
}
