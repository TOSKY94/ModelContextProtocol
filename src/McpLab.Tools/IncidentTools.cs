using System.ComponentModel;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace McpLab.Tools;

[McpServerToolType]
public class IncidentTools(IncidentStore incidentStore)
{
    [McpServerTool(ReadOnly = true)]
    [Description("Lists all incidents")]
    public IEnumerable<Incident> ListIncidents(string severity = "")
    {
        return string.IsNullOrEmpty(severity) 
            ? incidentStore.Incidents 
            : incidentStore.Incidents.Where(i => i.Severity == severity);
    }

    [McpServerTool(ReadOnly = true)]
    [Description("Gets a specific incident by ID, e.g., 'INC123456'")]
    public Incident? GetIncident(string id)
    {
        return incidentStore.Incidents?.FirstOrDefault(i => i.Id == id) 
            ?? throw new McpException($"Incident with ID '{id}' not found");
    }
}