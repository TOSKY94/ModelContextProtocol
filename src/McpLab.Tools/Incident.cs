using System.Text.Json.Serialization;

namespace McpLab.Tools;

public record Incident(string Id, string Title, string Service, Severity Severity, string Status);

[JsonConverter(typeof(JsonStringEnumConverter<Severity>))]
public enum Severity { Low, Medium, High, Critical }

// in-memory IncidentStore with three or four seeded incidents.
public class IncidentStore
{
    public readonly List<Incident> Incidents =
    [
        new Incident("INC-001", "Incident 1", "Service A", Severity.High, "Open"),
        new Incident("INC-002", "Incident 2", "Service B", Severity.Medium, "In Progress"),
        new Incident("INC-003", "Incident 3", "Service C", Severity.Low, "Resolved"),
        new Incident("INC-004", "Incident 4", "Service D", Severity.Critical, "Open")
    ];
}