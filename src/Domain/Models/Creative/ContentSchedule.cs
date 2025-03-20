namespace GodApi.Domain.Models.Creative;

public class ContentSchedule
{
    public Guid Id { get; private set; }
    public Guid MediaItemId { get; private set; }
    public string ScheduleType { get; private set; }
    public string ScheduleExpression { get; private set; }
    public string TargetRegion { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    
    private ContentSchedule() 
    {
        // For EF Core
    }
    
    public ContentSchedule(
        Guid mediaItemId,
        string scheduleType,
        string scheduleExpression,
        string targetRegion,
        DateTime startDate)
    {
        Id = Guid.NewGuid();
        MediaItemId = mediaItemId;
        ScheduleType = scheduleType ?? throw new ArgumentNullException(nameof(scheduleType));
        ScheduleExpression = scheduleExpression ?? throw new ArgumentNullException(nameof(scheduleExpression));
        TargetRegion = targetRegion;
        StartDate = startDate;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }
    
    public void End()
    {
        IsActive = false;
        EndDate = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public bool IsScheduledForNow()
    {
        if (!IsActive || DateTime.UtcNow < StartDate || (EndDate.HasValue && DateTime.UtcNow > EndDate.Value))
        {
            return false;
        }
        
        // TODO: Implement schedule expression evaluation
        return true;
    }
} 