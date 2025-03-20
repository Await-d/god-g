namespace GodApi.Domain.Models.Route;

public class DynamicRoute
{
    public Guid Id { get; private set; }
    public string Path { get; private set; }
    public string HttpMethod { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public bool IsActive { get; private set; }
    public ResponseType ResponseType { get; private set; }
    public string ResponseTemplate { get; private set; }
    public List<RouteParameter> Parameters { get; private set; }
    public List<RouteRule> Rules { get; private set; }
    public List<RouteVersion> Versions { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    
    private DynamicRoute() 
    {
        // For EF Core
        Parameters = new List<RouteParameter>();
        Rules = new List<RouteRule>();
        Versions = new List<RouteVersion>();
    }
    
    public DynamicRoute(
        string path, 
        string httpMethod, 
        string name, 
        string description, 
        ResponseType responseType,
        string responseTemplate)
    {
        Id = Guid.NewGuid();
        Path = path ?? throw new ArgumentNullException(nameof(path));
        HttpMethod = httpMethod ?? throw new ArgumentNullException(nameof(httpMethod));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description;
        IsActive = true;
        ResponseType = responseType;
        ResponseTemplate = responseTemplate ?? throw new ArgumentNullException(nameof(responseTemplate));
        Parameters = new List<RouteParameter>();
        Rules = new List<RouteRule>();
        Versions = new List<RouteVersion>();
        CreatedAt = DateTime.UtcNow;
    }
    
    public void Update(
        string path, 
        string httpMethod, 
        string name, 
        string description, 
        ResponseType responseType, 
        string responseTemplate)
    {
        Path = path ?? throw new ArgumentNullException(nameof(path));
        HttpMethod = httpMethod ?? throw new ArgumentNullException(nameof(httpMethod));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description;
        ResponseType = responseType;
        ResponseTemplate = responseTemplate ?? throw new ArgumentNullException(nameof(responseTemplate));
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void AddParameter(string name, string description, bool isRequired, string defaultValue = null)
    {
        var parameter = new RouteParameter(name, description, isRequired, defaultValue);
        Parameters.Add(parameter);
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void AddRule(string condition, string responseOverride)
    {
        var rule = new RouteRule(condition, responseOverride);
        Rules.Add(rule);
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void CreateNewVersion()
    {
        var version = new RouteVersion(this);
        Versions.Add(version);
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
} 