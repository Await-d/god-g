namespace GodApi.Domain.Models.Creative;

public class AbTestResult
{
    public Guid Id { get; private set; }
    public string UserId { get; private set; }
    public Guid VariantId { get; private set; }
    public bool IsSuccess { get; private set; }
    public DateTime Timestamp { get; private set; }
    
    private AbTestResult() 
    {
        // For EF Core
    }
    
    public AbTestResult(string userId, Guid variantId, bool isSuccess)
    {
        Id = Guid.NewGuid();
        UserId = userId ?? throw new ArgumentNullException(nameof(userId));
        VariantId = variantId;
        IsSuccess = isSuccess;
        Timestamp = DateTime.UtcNow;
    }
} 