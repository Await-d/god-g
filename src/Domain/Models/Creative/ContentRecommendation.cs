namespace GodApi.Domain.Models.Creative;

public class ContentRecommendation
{
    public Guid Id { get; private set; }
    public Guid MediaItemId { get; private set; }
    public string UserId { get; private set; }
    public double RelevanceScore { get; private set; }
    public string RecommendationReason { get; private set; }
    public bool IsViewed { get; private set; }
    public DateTime ViewedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    
    private ContentRecommendation() 
    {
        // For EF Core
    }
    
    public ContentRecommendation(
        Guid mediaItemId,
        string userId,
        double relevanceScore,
        string recommendationReason)
    {
        Id = Guid.NewGuid();
        MediaItemId = mediaItemId;
        UserId = userId ?? throw new ArgumentNullException(nameof(userId));
        RelevanceScore = relevanceScore;
        RecommendationReason = recommendationReason;
        IsViewed = false;
        CreatedAt = DateTime.UtcNow;
    }
    
    public void MarkAsViewed()
    {
        IsViewed = true;
        ViewedAt = DateTime.UtcNow;
    }
} 