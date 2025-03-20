namespace GodApi.Domain.Models.Creative;

public class AbTest
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }
    public bool IsActive { get; private set; }
    public List<AbTestVariant> Variants { get; private set; }
    public List<AbTestResult> Results { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    
    private AbTest() 
    {
        // For EF Core
        Variants = new List<AbTestVariant>();
        Results = new List<AbTestResult>();
    }
    
    public AbTest(
        string name,
        string description,
        DateTime startDate)
    {
        Id = Guid.NewGuid();
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description;
        StartDate = startDate;
        IsActive = true;
        Variants = new List<AbTestVariant>();
        Results = new List<AbTestResult>();
        CreatedAt = DateTime.UtcNow;
    }
    
    public void AddVariant(string name, string content)
    {
        var variant = new AbTestVariant(name, content);
        Variants.Add(variant);
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void RecordResult(string userId, Guid variantId, bool isSuccess)
    {
        var result = new AbTestResult(userId, variantId, isSuccess);
        Results.Add(result);
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void End()
    {
        IsActive = false;
        EndDate = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
} 