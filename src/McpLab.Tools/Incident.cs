namespace McpLab.Tools;

public record Incident(string Id, string Title, string Service, string Severity, string Status);

// in-memory IncidentStore with three or four seeded incidents.
public class IncidentStore
{
    public readonly List<Incident> Incidents =
    [
        new Incident("1", "Incident 1", "Service A", "High", "Open"),
        new Incident("2", "Incident 2", "Service B", "Medium", "In Progress"),
        new Incident("3", "Incident 3", "Service C", "Low", "Resolved"),
        new Incident("4", "Incident 4", "Service D", "Critical", "Open")
    ];
}