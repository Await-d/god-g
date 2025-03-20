namespace GodApi.Domain.Models.Technical;

public class Alert
{
    public Guid Id { get; private set; }
    public string Title { get; private set; }
    public string Message { get; private set; }
    public string Severity { get; private set; }
    public string Source { get; private set; }
    public bool IsResolved { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ResolvedAt { get; private set; }
    public string Resolution { get; private set; }
    
    private Alert() 
    {
        // For EF Core
    }
    
    public Alert(
        string title,
        string message,
        string severity,
        string source)
    {
        Id = Guid.NewGuid();
        Title = title ?? throw new ArgumentNullException(nameof(title));
        Message = message ?? throw new ArgumentNullException(nameof(message));
        Severity = severity ?? throw new ArgumentNullException(nameof(severity));
        Source = source ?? throw new ArgumentNullException(nameof(source));
        IsResolved = false;
        CreatedAt = DateTime.UtcNow;
    }
    
    public void Resolve(string resolution)
    {
        IsResolved = true;
        ResolvedAt = DateTime.UtcNow;
        Resolution = resolution;
    }
} 