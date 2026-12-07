using RagCore;
using System.ComponentModel;

public class RagSearchTool
{
    private readonly SemanticSearch _semanticSearch;

    public RagSearchTool(SemanticSearch semanticSearch)
    {
        _semanticSearch = semanticSearch;
    }

   [Description(
    "Search the support knowledge base for information " +
    "about the user's specific technical problem. " +
    "Return only information relevant to that problem. " +
    "Never combine information from different error categories."
    )]
    public async Task<string> SearchKnowledgeBaseAsync(
        [Description("The user's technical question or problem.")]
        string question)
    {
         Console.WriteLine("[Tool called] Searching the support knowledge base...");
        var results = await _semanticSearch.SearchAsync(question, relevanceThreshold: 0.45, topK: 1);

        if (results.Count == 0)
        {
            return "No relevant information was found in the support knowledge base.";
        }

        Console.WriteLine($"[Retrieved Knowledge]: {string.Join("\n", results)}");
        return string.Join("\n\n", results);
    }
}