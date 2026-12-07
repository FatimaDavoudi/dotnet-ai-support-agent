# AI Support Agent – C# / .NET

An AI-powered technical support agent built with C#, .NET 10, Ollama, and Retrieval-Augmented Generation (RAG).

The agent helps users troubleshoot database-related issues by retrieving relevant information from a local knowledge base, maintaining conversation state, and generating context-aware responses.

The project demonstrates practical AI engineering concepts such as RAG, AI agents, tool calling, structured output, conversation state management, and deterministic response validation.

## Features

- **AI Support Agent:** Answers technical support questions using a locally running language model.
- **Retrieval-Augmented Generation (RAG):** Retrieves relevant information from a support knowledge base using semantic search.
- **Semantic Search:** Uses embeddings and cosine similarity to find relevant document chunks.
- **Tool Calling:** Allows the AI agent to search the knowledge base through a dedicated C# tool.
- **Structured Output:** Uses a classification agent to extract the current issue, completed troubleshooting steps, and resolution status.
- **Conversation State Management:** Tracks the current support issue and troubleshooting steps already completed.
- **AI Guardrails:** Uses deterministic response validation to prevent unverified generated responses from being displayed.
- **Fallback Mechanism:** Displays the original knowledge base content when the generated response fails validation.
- **Unit Testing:** Tests core RAG functionality, including document indexing, semantic search, and input validation.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| .NET 10 | Application framework |
| Microsoft.Agents.AI | AI agent implementation |
| OllamaSharp | Integration with Ollama |
| Ollama | Local model execution |
| Qwen 2.5 3B | Language model |
| all-MiniLM | Embedding model |
| xUnit | Unit testing |

## Architecture

The application consists of several components:

### 1. Support State Classifier

A classification agent processes each user message and extracts structured information:

- Current technical issue
- Newly completed troubleshooting steps
- Whether the problem has been resolved

The extracted information updates the conversation state.

### 2. RAG Pipeline

The RAG pipeline prepares the support documentation for semantic retrieval.

1. Documents are split into smaller chunks.
2. Embeddings are generated using the local embedding model.
3. Document embeddings are indexed.
4. User questions are converted into embeddings.
5. Cosine similarity is used to retrieve relevant document chunks.

### 3. AI Support Agent

The support agent uses the retrieved knowledge through a dedicated tool.

It receives the conversation context and uses the knowledge base to generate troubleshooting responses.

### 4. Conversation State

The application maintains conversation information, including:

- Current support issue
- Previously completed troubleshooting steps
- Resolution status

This helps the agent avoid repeating troubleshooting steps already completed by the user.

### 5. Deterministic Response Validation

The `ResponseValidator` checks the generated response against the retrieved knowledge base content.

If the response passes validation, it is displayed.

If validation fails, the generated response is blocked and the original knowledge base content is displayed instead.

This provides a basic fail-closed mechanism for handling unsupported generated responses.

## Project Structure

```text
AiSupportSolution/
│
├── AiSupportAgent/
│   ├── Program.cs
│   ├── RagSearchTool.cs
│   ├── ResponseValidator.cs
│   ├── SupportConversationState.cs
│   └── SupportStateUpdate.cs
│
├── RagCore/
│   ├── Chunking.cs
│   ├── IEmbeddingService.cs
│   ├── OllamaEmbeddingService.cs
│   └── SemanticSearch.cs
│
├── AiSupportAgent.Tests/
│   ├── FakeEmbeddingService.cs
│   └── SemanticSearchTests.cs
│
├── RagDemo/
│
└── AiSupportSolution.slnx
```

## Prerequisites

Before running the application, install:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Ollama](https://ollama.com/)

Download the required models:

```bash
ollama pull qwen2.5:3b
ollama pull all-minilm:latest
```

Make sure Ollama is running locally.

## Getting Started

Clone the repository:

```bash
git clone https://github.com/FatimaDavoudi/dotnet-ai-support-agent.git
cd dotnet-ai-support-agent
```

Restore dependencies:

```bash
dotnet restore
```

Build the solution:

```bash
dotnet build
```

Run the AI Support Agent:

```bash
dotnet run --project AiSupportAgent
```

Type a technical support question to start a conversation.

Type `exit` to stop the application.

## Running Tests

Run the unit tests with:

```bash
dotnet test
```

The tests cover core functionality such as:

- Semantic search
- Relevance ordering
- Empty search results
- Invalid input handling
- Embedding dimension validation
- Document re-indexing
- Integration between document chunking and semantic search

## Example Interaction

**User:**

```text
I have an authentication failed error.
What should I do?
```

**Knowledge Base Retrieval:**

```text
Authentication Failed

Authentication fails when the provided credentials
are invalid or the database user cannot be authenticated.

Verify the username, password, and authentication configuration.
```

The agent uses the retrieved information to generate a troubleshooting response.

If the generated response contains information that fails the response validation, the fallback mechanism displays the original knowledge base content.

## Current Limitations

This project is a local AI engineering prototype.

- The application uses locally hosted models through Ollama.
- Response validation currently uses simple word-based matching rather than semantic fact verification.
- The validator can reject valid responses because of differences in wording.
- Conversation classification and response generation depend on the language model and may produce incorrect results.
- The knowledge base is intentionally small and focused on database troubleshooting.

The response validator is a basic deterministic guardrail, not a guarantee against all hallucinations.

## Future Improvements

Potential improvements include:

- More robust response validation.
- Expanded support documentation.
- Additional automated tests for agent behavior.
- Improved evaluation of retrieval and answer quality.

## Author

**Fatima Davoudi**

Junior AI Engineer Portfolio Project

Built with C#, .NET, Ollama, and Retrieval-Augmented Generation.
