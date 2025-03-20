namespace GodApi.Domain.Models.Technical;

public class SystemHealth
{
    public Guid Id { get; private set; }
    public string Component { get; private set; }
    public string Status { get; private set; }
    public string Message { get; private set; }
    public string Details { get; private set; }
    public DateTime Timestamp { get; private set; }
    
    private SystemHealth() 
    {
        // For EF Core
    }
    
    public SystemHealth(
        string component,
        string status,
        string message,
        string details)
    {
        Id = Guid.NewGuid();
        Component = component ?? throw new ArgumentNullException(nameof(component));
        Status = status ?? throw new ArgumentNullException(nameof(status));
        Message = message;
        Details = details;
        Timestamp = DateTime.UtcNow;
    }
} 