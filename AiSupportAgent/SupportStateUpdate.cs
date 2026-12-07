using System.ComponentModel;

public class SupportStateUpdate
{
     [Description("The technical problem the user is currently experiencing.")]
    public string? CurrentIssue { get; set; }

    [Description("A list of troubleshooting steps the user explicitly says they have already completed. Do not leave this empty if the user mentions completed steps.")]
    public List<string> NewlyCompletedSteps { get; set; } = [];

    [Description("True only if the user explicitly confirms that the problem is resolved. Otherwise false.")]
    public bool? IsResolved { get; set; }
}