namespace GodApi.Domain.Models.Analytics;

public class SystemMetric
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Value { get; private set; }
    public string Unit { get; private set; }
    public string Category { get; private set; }
    public DateTime Timestamp { get; private set; }
    
    private SystemMetric() 
    {
        // For EF Core
    }
    
    public SystemMetric(
        string name,
        string value,
        string unit,
        string category)
    {
        Id = Guid.NewGuid();
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Value = value ?? throw new ArgumentNullException(nameof(value));
        Unit = unit;
        Category = category ?? throw new ArgumentNullException(nameof(category));
        Timestamp = DateTime.UtcNow;
    }
} 