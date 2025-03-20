namespace GodApi.Domain.Models.Route;

public class RouteParameter
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public bool IsRequired { get; private set; }
    public string DefaultValue { get; private set; }
    public Guid DynamicRouteId { get; private set; }
    
    private RouteParameter() 
    {
        // For EF Core
    }
    
    public RouteParameter(string name, string description, bool isRequired, string defaultValue = null)
    {
        Id = Guid.NewGuid();
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description;
        IsRequired = isRequired;
        DefaultValue = defaultValue;
    }
} 