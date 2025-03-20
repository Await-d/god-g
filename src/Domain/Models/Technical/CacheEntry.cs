namespace GodApi.Domain.Models.Technical;

public class CacheEntry
{
    public Guid Id { get; private set; }
    public string Key { get; private set; }
    public string Value { get; private set; }
    public string ContentType { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? LastAccessedAt { get; private set; }
    
    private CacheEntry() 
    {
        // For EF Core
    }
    
    public CacheEntry(
        string key,
        string value,
        string contentType,
        DateTime expiresAt)
    {
        Id = Guid.NewGuid();
        Key = key ?? throw new ArgumentNullException(nameof(key));
        Value = value ?? throw new ArgumentNullException(nameof(value));
        ContentType = contentType ?? throw new ArgumentNullException(nameof(contentType));
        ExpiresAt = expiresAt;
        CreatedAt = DateTime.UtcNow;
    }
    
    public void RecordAccess()
    {
        LastAccessedAt = DateTime.UtcNow;
    }
    
    public bool IsExpired()
    {
        return DateTime.UtcNow > ExpiresAt;
    }
} 