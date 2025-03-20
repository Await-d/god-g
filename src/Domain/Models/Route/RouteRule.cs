namespace GodApi.Domain.Models.Route;

public class RouteRule
{
    public Guid Id { get; private set; }
    public string Condition { get; private set; }
    public string ResponseOverride { get; private set; }
    public Guid DynamicRouteId { get; private set; }
    
    private RouteRule() 
    {
        // For EF Core
    }
    
    public RouteRule(string condition, string responseOverride)
    {
        Id = Guid.NewGuid();
        Condition = condition ?? throw new ArgumentNullException(nameof(condition));
        ResponseOverride = responseOverride ?? throw new ArgumentNullException(nameof(responseOverride));
    }
} 