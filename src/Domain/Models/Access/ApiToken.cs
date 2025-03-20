namespace GodApi.Domain.Models.Access;

public class ApiToken
{
    public Guid Id { get; private set; }
    public string Token { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public int MaxRequestsPerDay { get; private set; }
    public int CurrentDailyRequests { get; private set; }
    public DateTime LastRequestAt { get; private set; }
    public bool IsActive { get; private set; }
    public List<ApiTokenPermission> Permissions { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    
    private ApiToken() 
    {
        // For EF Core
        Permissions = new List<ApiTokenPermission>();
    }
    
    public ApiToken(
        string name,
        string description,
        DateTime expiresAt,
        int maxRequestsPerDay)
    {
        Id = Guid.NewGuid();
        Token = GenerateSecureToken();
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description;
        ExpiresAt = expiresAt;
        MaxRequestsPerDay = maxRequestsPerDay;
        CurrentDailyRequests = 0;
        IsActive = true;
        Permissions = new List<ApiTokenPermission>();
        CreatedAt = DateTime.UtcNow;
    }
    
    public void AddPermission(string routePath, string httpMethod)
    {
        var permission = new ApiTokenPermission(routePath, httpMethod);
        Permissions.Add(permission);
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void RemovePermission(string routePath, string httpMethod)
    {
        var permission = Permissions.FirstOrDefault(p => 
            p.RoutePath == routePath && p.HttpMethod == httpMethod);
            
        if (permission != null)
        {
            Permissions.Remove(permission);
            UpdatedAt = DateTime.UtcNow;
        }
    }
    
    public bool CanAccess(string routePath, string httpMethod)
    {
        return IsActive && 
               DateTime.UtcNow <= ExpiresAt &&
               CurrentDailyRequests < MaxRequestsPerDay &&
               Permissions.Any(p => p.RoutePath == routePath && p.HttpMethod == httpMethod);
    }
    
    public void RecordRequest()
    {
        if (DateTime.UtcNow.Date != LastRequestAt.Date)
        {
            CurrentDailyRequests = 0;
        }
        
        CurrentDailyRequests++;
        LastRequestAt = DateTime.UtcNow;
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
    
    private string GenerateSecureToken()
    {
        var randomBytes = new byte[32];
        using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomBytes);
        }
        return Convert.ToBase64String(randomBytes);
    }
} 