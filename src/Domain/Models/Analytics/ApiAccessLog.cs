namespace GodApi.Domain.Models.Analytics;

public class ApiAccessLog
{
    public Guid Id { get; private set; }
    public Guid? ApiTokenId { get; private set; }
    public string RoutePath { get; private set; }
    public string HttpMethod { get; private set; }
    public string IpAddress { get; private set; }
    public string UserAgent { get; private set; }
    public string Country { get; private set; }
    public string City { get; private set; }
    public int StatusCode { get; private set; }
    public long ResponseTime { get; private set; }
    public DateTime Timestamp { get; private set; }
    
    private ApiAccessLog() 
    {
        // For EF Core
    }
    
    public ApiAccessLog(
        Guid? apiTokenId,
        string routePath,
        string httpMethod,
        string ipAddress,
        string userAgent,
        string country,
        string city,
        int statusCode,
        long responseTime)
    {
        Id = Guid.NewGuid();
        ApiTokenId = apiTokenId;
        RoutePath = routePath ?? throw new ArgumentNullException(nameof(routePath));
        HttpMethod = httpMethod ?? throw new ArgumentNullException(nameof(httpMethod));
        IpAddress = ipAddress ?? throw new ArgumentNullException(nameof(ipAddress));
        UserAgent = userAgent;
        Country = country;
        City = city;
        StatusCode = statusCode;
        ResponseTime = responseTime;
        Timestamp = DateTime.UtcNow;
    }
} 