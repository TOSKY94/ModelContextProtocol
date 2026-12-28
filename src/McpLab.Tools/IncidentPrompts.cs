using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpLab.Tools;

[McpServerPromptType]
public class IncidentPrompts
{
    [McpServerPrompt]
    [Description("Triage an incident")]
    public static string TriageIncident([Description("Incident ID, e.g. INC-001")] string id) =>
        $"Triage incident {id}. Fetch its details, then give the likely impact and the next three actions.";
}