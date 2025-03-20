namespace GodApi.Domain.Models.Creative;

public class AbTestVariant
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Content { get; private set; }
    public Guid AbTestId { get; private set; }
    
    private AbTestVariant() 
    {
        // For EF Core
    }
    
    public AbTestVariant(string name, string content)
    {
        Id = Guid.NewGuid();
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Content = content ?? throw new ArgumentNullException(nameof(content));
    }
} 