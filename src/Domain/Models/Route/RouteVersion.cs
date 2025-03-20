namespace GodApi.Domain.Models.Route;

public class RouteVersion
{
    public Guid Id { get; private set; }
    public Guid DynamicRouteId { get; private set; }
    public string Path { get; private set; }
    public string HttpMethod { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public ResponseType ResponseType { get; private set; }
    public string ResponseTemplate { get; private set; }
    public int VersionNumber { get; private set; }
    public DateTime CreatedAt { get; private set; }
    
    private RouteVersion() 
    {
        // For EF Core
    }
    
    public RouteVersion(DynamicRoute route)
    {
        Id = Guid.NewGuid();
        DynamicRouteId = route.Id;
        Path = route.Path;
        HttpMethod = route.HttpMethod;
        Name = route.Name;
        Description = route.Description;
        ResponseType = route.ResponseType;
        ResponseTemplate = route.ResponseTemplate;
        VersionNumber = route.Versions.Count + 1;
        CreatedAt = DateTime.UtcNow;
    }
} 