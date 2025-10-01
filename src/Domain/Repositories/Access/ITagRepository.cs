using GodApi.Domain.Models.Access;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace GodApi.Domain.Repositories.Access;

/// <summary>
/// Repository interface for Tag entity operations
/// </summary>
public interface ITagRepository : IRepository<Tag>
{
    /// <summary>
    /// Gets tags by category
    /// </summary>
    /// <param name="category">Tag category to filter by</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of tags in the specified category</returns>
    Task<IEnumerable<Tag>> GetByCategoryAsync(string category, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets system tags only
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of system tags</returns>
    Task<IEnumerable<Tag>> GetSystemTagsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets user-created tags only
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of user-created tags</returns>
    Task<IEnumerable<Tag>> GetUserTagsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches tags by name pattern
    /// </summary>
    /// <param name="namePattern">Pattern to search for in tag names</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of matching tags</returns>
    Task<IEnumerable<Tag>> SearchByNameAsync(string namePattern, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the most popular tags by usage count
    /// </summary>
    /// <param name="count">Number of tags to return</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of most used tags</returns>
    Task<IEnumerable<Tag>> GetMostPopularAsync(int count, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a tag name already exists
    /// </summary>
    /// <param name="name">Tag name to check</param>
    /// <param name="excludeId">Optional tag ID to exclude from check (for updates)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if name exists, false otherwise</returns>
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Increments the usage count for a tag
    /// </summary>
    /// <param name="tagId">ID of the tag to increment</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Task representing the operation</returns>
    Task IncrementUsageCountAsync(Guid tagId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Decrements the usage count for a tag
    /// </summary>
    /// <param name="tagId">ID of the tag to decrement</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Task representing the operation</returns>
    Task DecrementUsageCountAsync(Guid tagId, CancellationToken cancellationToken = default);
}