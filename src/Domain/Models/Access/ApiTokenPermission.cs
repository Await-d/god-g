namespace GodApi.Domain.Models.Access;

public class ApiTokenPermission
{
    public Guid Id { get; private set; }
    public string RoutePath { get; private set; }
    public string HttpMethod { get; private set; }
    public Guid ApiTokenId { get; private set; }
    
    private ApiTokenPermission() 
    {
        // For EF Core
    }
    
    public ApiTokenPermission(string routePath, string httpMethod)
    {
        Id = Guid.NewGuid();
        RoutePath = routePath ?? throw new ArgumentNullException(nameof(routePath));
        HttpMethod = httpMethod ?? throw new ArgumentNullException(nameof(httpMethod));
    }
} 