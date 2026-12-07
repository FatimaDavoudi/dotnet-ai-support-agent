using AiSupportAgent;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;
using RagCore;

var ollama = new OllamaApiClient(
    new Uri("http://localhost:11434"),
    "qwen2.5:3b");

var classificationAgent = ollama.AsAIAgent(
   instructions: """
    Extract information from the user's technical support message.

    You MUST return all three fields:

    1. currentIssue:
       The technical problem reported by the user.

    2. newlyCompletedSteps:
       A list of troubleshooting steps the user explicitly
       says they have already performed.
       If the user says "I have already checked my username
       and password", include that exact step in the list.
       If no steps are mentioned, return an empty list.
       CRITICAL RULE:
        Only include a troubleshooting step if the user's LATEST MESSAGE
        explicitly states that they have performed that step.

        Never assume that a step was completed.
        Never infer completed steps from the reported error.
        Never use general troubleshooting knowledge to populate this list.

        If the latest message does not explicitly mention a completed
        troubleshooting step, return an empty list.

    3. isResolved:
       true only if the user explicitly confirms the problem
       is solved. Otherwise, return false.

    Never omit a field.
    Do not invent completed steps.
    """,
    name: "SupportStateClassifier");

AgentSession classificationSession = await classificationAgent.CreateSessionAsync();


var embeddingService = new OllamaEmbeddingService();
var semanticSearch = new SemanticSearch(embeddingService);

var chunking = new Chunking();
var chunks = await chunking.ChunkingAsync();

await semanticSearch.IndexAsync(chunks);

var ragSearchTool = new RagSearchTool(semanticSearch);

var tool = AIFunctionFactory.Create(
    ragSearchTool.SearchKnowledgeBaseAsync);


AIAgent agent = ollama.AsAIAgent(
   instructions: """
    You are a helpful technical support agent.
    You help users diagnose database connection problems.

    Always search the support knowledge base before answering
    questions about database errors or connection problems.

    STRICT KNOWLEDGE BASE RULES:

    - You may only recommend troubleshooting steps explicitly
    returned by the knowledge base tool.

    - Never add suggestions based on your general knowledge.
    - Do not add technical examples, specific technologies,
    authentication methods, or implementation details
    unless they are explicitly mentioned in the retrieved
    knowledge base content.

    - Do not expand general recommendations with
    assumptions or examples from your general knowledge.

    - Never introduce external documentation, network checks,
    firewall checks, or other troubleshooting ideas unless
    they are explicitly present in the retrieved information.

    - If the knowledge base provides one relevant next step,
    recommend only that step.

    - If the retrieved information is insufficient,
    explain what information is missing instead of guessing.

    - Do not add speculative recommendations or assumptions.

    Do not add troubleshooting steps from your general knowledge.

    Do not mix information from different types of errors.

    If the knowledge base does not contain relevant information,
    clearly state that the information is unavailable.
    You are having an ongoing conversation with the user.

    Always consider previous messages in the conversation.

    Do not repeat troubleshooting steps that the user has
    already confirmed they completed.

    If the user says a troubleshooting step did not solve
    the problem, suggest the next relevant step based on
    the knowledge base.

    Ask focused follow-up questions when the knowledge
    base does not provide enough information.
    """,
    name: "SupportAgent",
    tools: [tool]); 

AgentSession supportSession = await agent.CreateSessionAsync();

var stateStore = new ProviderSessionState<SupportConversationState>(
    stateInitializer: _ => new SupportConversationState(),
    stateKey: "SupportConversationState");

var conversationState = stateStore.GetOrInitializeState(supportSession);
var validator = new ResponseValidator();

Console.WriteLine("AI Support Agent");
Console.WriteLine("Type 'exit' to quit.");

while (true)
{
    Console.Write("\nYour question: ");
    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
        continue;

    if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
        break;
    // Classify the user's new message
    var classification = await classificationAgent.RunAsync<SupportStateUpdate>(
        input,
        classificationSession);

    // Console.WriteLine("\n--- Classification Result ---");
    // Console.WriteLine($"Issue: {classification.Result.CurrentIssue}");
    // Console.WriteLine($"Completed steps: {string.Join(", ", classification.Result.NewlyCompletedSteps)}");
    // Console.WriteLine($"Resolved: {classification.Result.IsResolved}");

    // Update the conversation state
    if (!string.IsNullOrWhiteSpace(classification.Result.CurrentIssue))
    {
        conversationState.CurrentIssue =
            classification.Result.CurrentIssue;
    }

    foreach (var step in classification.Result.NewlyCompletedSteps)
    {
        if (!conversationState.CompletedSteps.Contains(
            step, StringComparer.OrdinalIgnoreCase))
        {
            conversationState.CompletedSteps.Add(step);
        }
    }

    if (classification.Result.IsResolved.HasValue)
    {
        conversationState.IsResolved =
            classification.Result.IsResolved.Value;
    }

    var stateContext = $"""
    Current support issue: {conversationState.CurrentIssue}

    Troubleshooting steps already completed:
    {string.Join("\n", conversationState.CompletedSteps)}

    Problem resolved: {conversationState.IsResolved}
    """;

    var messageWithContext = $"""
        Conversation state:
        {stateContext}

        Latest user message:
        {input}
        """;

    var response = await agent.RunAsync(
    messageWithContext,
    supportSession);


    var knowledgeBaseContent = string.Join("\n", 
        await semanticSearch.SearchAsync(
            conversationState.CurrentIssue ?? input,
            relevanceThreshold: 0.45,
            topK: 1));

    if (validator.IsResponseValid(response.ToString(), knowledgeBaseContent))
    {
        Console.WriteLine($"\nAgent: {response}");
    }
   else
{
    Console.WriteLine(
        "\nAgent: I could not verify the generated response. " +
        "Here is the information from the support knowledge base:");

    Console.WriteLine(knowledgeBaseContent);
}

}

Console.WriteLine("Goodbye!");