namespace AiSupportAgent;

public class ResponseValidator
{
    public bool IsResponseValid(
    string response,
    string knowledgeBaseContent)
{
    if (string.IsNullOrWhiteSpace(response) ||
        string.IsNullOrWhiteSpace(knowledgeBaseContent))
    {
        return false;
    }

    var responseWords = response
        .ToLowerInvariant()
        .Split(' ', StringSplitOptions.RemoveEmptyEntries);

    var knowledgeWords = knowledgeBaseContent
        .ToLowerInvariant()
        .Split(' ', StringSplitOptions.RemoveEmptyEntries);

    return responseWords
        .Where(word => word.Length > 4)
        .All(word => knowledgeWords.Contains(word));
}
}

