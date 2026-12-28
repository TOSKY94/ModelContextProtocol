using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace McpLab.Tools;

[McpServerResourceType]
public class IncidentResources(IncidentStore store)
{
    [McpServerResource(UriTemplate = "incident://{id}", Name = "incident", MimeType = "application/json")]
    [Description("A single incident as JSON")]
    public string GetIncident(string id)
    {
        var incident = store.Incidents.FirstOrDefault(i => i.Id == id)
            ?? throw new McpException($"Incident '{id}' not found");

        return JsonSerializer.Serialize(incident, JsonSerializerOptions.Web);
    }
}