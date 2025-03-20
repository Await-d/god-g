namespace GodApi.Domain.Models.Technical;

public class Deployment
{
    public Guid Id { get; private set; }
    public string Version { get; private set; }
    public string Environment { get; private set; }
    public string Status { get; private set; }
    public string CommitHash { get; private set; }
    public string DeployedBy { get; private set; }
    public DateTime StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public string Logs { get; private set; }
    
    private Deployment() 
    {
        // For EF Core
    }
    
    public Deployment(
        string version,
        string environment,
        string commitHash,
        string deployedBy)
    {
        Id = Guid.NewGuid();
        Version = version ?? throw new ArgumentNullException(nameof(version));
        Environment = environment ?? throw new ArgumentNullException(nameof(environment));
        Status = "Started";
        CommitHash = commitHash ?? throw new ArgumentNullException(nameof(commitHash));
        DeployedBy = deployedBy ?? throw new ArgumentNullException(nameof(deployedBy));
        StartedAt = DateTime.UtcNow;
    }
    
    public void Complete(string logs)
    {
        Status = "Completed";
        CompletedAt = DateTime.UtcNow;
        Logs = logs;
    }
    
    public void Fail(string logs)
    {
        Status = "Failed";
        CompletedAt = DateTime.UtcNow;
        Logs = logs;
    }
} 