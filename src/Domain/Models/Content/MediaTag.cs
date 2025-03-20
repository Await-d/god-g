namespace GodApi.Domain.Models.Content;

public class MediaTag
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public Guid MediaItemId { get; private set; }
    
    private MediaTag() 
    {
        // For EF Core
    }
    
    public MediaTag(string name)
    {
        Id = Guid.NewGuid();
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }
} 