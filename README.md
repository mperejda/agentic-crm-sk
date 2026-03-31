# Agentic CRM Assistant (Semantic Kernel POC)

## Overview
A modern CRM assistant powered by **Microsoft Semantic Kernel**, demonstrating advanced AI orchestration:
- **Natural Language Tooling**: Intelligent function calling using OpenAI Chat Completion.
- **RAG-lite Implementation**: Searchable internal knowledge base for company policies.
- **Multi-Plugin Architecture**: Separated concerns between CRM operations, KB access, and prompt management.
- **Persistent Memory**: CRM contacts are saved to `contacts.json`.
- **Chat Context**: Full conversation history for multi-turn tasks.

## Setup
1. **API Key**: Set your OpenAI API key as an environment variable:
   ```powershell
   $env:OPENAI_API_KEY="your-key-here"
   ```
2. **Model**: (Optional) Set `OPENAI_MODEL_ID` (defaults to `gpt-4o`).

## Run
```bash
dotnet run
```

## Features to Test
- **RAG**: "What is our follow-up policy?"
- **Memory**: "Add Bob Jones as a lead." -> "Actually, update Bob's notes to say he's from New York."
- **Reasoning**: "Search for Alice Smith and update her notes with our current follow-up policy."

## Folder Structure
- `CrmService.cs`: CRM Plugin (CRUD operations).
- `KnowledgeBasePlugin.cs`: RAG-lite Plugin (Policy search).
- `prompts/`: Externalized system prompts and configuration.
- `SimpleAgent.cs`: The SK orchestration layer.
