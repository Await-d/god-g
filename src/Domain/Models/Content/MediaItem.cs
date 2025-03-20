namespace GodApi.Domain.Models.Content;

public class MediaItem
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public MediaType Type { get; private set; }
    public string ContentPath { get; private set; }
    public string MimeType { get; private set; }
    public long FileSize { get; private set; }
    public string Checksum { get; private set; }
    public bool IsActive { get; private set; }
    public DataSourceType SourceType { get; private set; }
    public string SourceId { get; private set; }
    public List<MediaTag> Tags { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    
    private MediaItem() 
    {
        // For EF Core
        Tags = new List<MediaTag>();
    }
    
    public MediaItem(
        string name, 
        string description, 
        MediaType type, 
        string contentPath, 
        string mimeType, 
        long fileSize,
        string checksum,
        DataSourceType sourceType,
        string sourceId)
    {
        Id = Guid.NewGuid();
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description;
        Type = type;
        ContentPath = contentPath ?? throw new ArgumentNullException(nameof(contentPath));
        MimeType = mimeType ?? throw new ArgumentNullException(nameof(mimeType));
        FileSize = fileSize;
        Checksum = checksum;
        IsActive = true;
        SourceType = sourceType;
        SourceId = sourceId;
        Tags = new List<MediaTag>();
        CreatedAt = DateTime.UtcNow;
    }
    
    public void Update(string name, string description)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void AddTag(string tag)
    {
        var mediaTag = new MediaTag(tag);
        Tags.Add(mediaTag);
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void RemoveTag(string tag)
    {
        var mediaTag = Tags.FirstOrDefault(t => t.Name == tag);
        if (mediaTag != null)
        {
            Tags.Remove(mediaTag);
            UpdatedAt = DateTime.UtcNow;
        }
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
} 