using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Microsoft.SemanticKernel;

public class KnowledgeBasePlugin
{
    private readonly List<string> _kb = new()
    {
        "Our CRM supports automated follow-ups every 30 days.",
        "To delete a contact, you must have Administrator privileges.",
        "The CRM is currently in POC phase (Version 0.1).",
        "John Doe is our primary test contact for engineering roles.",
        "All contact notes are encrypted at rest."
    };

    [KernelFunction]
    [Description("Searches the internal knowledge base for company policies or general info")]
    public string SearchKnowledgeBase([Description("The search query")] string query)
    {
        // Improved 'RAG-lite' via keyword matching
        var keywords = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var matches = _kb.Where(entry => 
            keywords.Any(word => entry.Contains(word, StringComparison.OrdinalIgnoreCase))
        ).ToList();
        
        if (!matches.Any()) return "No specific information found in the knowledge base.";
        
        return "Knowledge Base results:\n" + string.Join("\n", matches);
    }
}
