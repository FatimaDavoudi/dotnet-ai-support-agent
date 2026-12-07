public class SupportConversationState
{
    public string? CurrentIssue { get; set; }

    public List<string> CompletedSteps { get; set; } = new List<string>();

    public bool IsResolved { get; set; }
}