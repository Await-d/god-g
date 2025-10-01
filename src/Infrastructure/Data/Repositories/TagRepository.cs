using GodApi.Domain.Models.Access;
using GodApi.Domain.Repositories.Access;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// Tag repository implementation
/// </summary>
public class TagRepository : Repository<Tag>, ITagRepository
{
    private readonly ILogger<TagRepository> _logger;

    /// <summary>
    /// Initializes a new instance of the TagRepository class
    /// </summary>
    /// <param name="dbContext">Database context</param>
    /// <param name="logger">Logger instance</param>
    public TagRepository(GodApiDbContext dbContext, ILogger<TagRepository> logger) : base(dbContext)
    {
        _logger = logger;
    }

    /// <summary>
    /// Gets tags by category
    /// </summary>
    /// <param name="category">Tag category to filter by</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of tags in the specified category</returns>
    public async Task<IEnumerable<Tag>> GetByCategoryAsync(string category, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _dbSet
                .Where(t => t.Category == category && t.IsActive)
                .OrderBy(t => t.Name)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting tags by category: {Category}", category);
            throw;
        }
    }

    /// <summary>
    /// Gets system tags only
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of system tags</returns>
    public async Task<IEnumerable<Tag>> GetSystemTagsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _dbSet
                .Where(t => t.IsSystem && t.IsActive)
                .OrderBy(t => t.Name)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting system tags");
            throw;
        }
    }

    /// <summary>
    /// Gets user-created tags only
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of user-created tags</returns>
    public async Task<IEnumerable<Tag>> GetUserTagsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _dbSet
                .Where(t => !t.IsSystem && t.IsActive)
                .OrderBy(t => t.Name)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting user tags");
            throw;
        }
    }

    /// <summary>
    /// Searches tags by name pattern
    /// </summary>
    /// <param name="namePattern">Pattern to search for in tag names</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of matching tags</returns>
    public async Task<IEnumerable<Tag>> SearchByNameAsync(string namePattern, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(namePattern))
            {
                return await GetAllAsync(cancellationToken);
            }

            return await _dbSet
                .Where(t => t.Name.Contains(namePattern) && t.IsActive)
                .OrderBy(t => t.Name)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while searching tags by name pattern: {Pattern}", namePattern);
            throw;
        }
    }

    /// <summary>
    /// Gets the most popular tags by usage count
    /// </summary>
    /// <param name="count">Number of tags to return</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of most used tags</returns>
    public async Task<IEnumerable<Tag>> GetMostPopularAsync(int count, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _dbSet
                .Where(t => t.IsActive)
                .OrderByDescending(t => t.UsageCount)
                .ThenBy(t => t.Name)
                .Take(count)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting most popular tags with count: {Count}", count);
            throw;
        }
    }

    /// <summary>
    /// Checks if a tag name already exists
    /// </summary>
    /// <param name="name">Tag name to check</param>
    /// <param name="excludeId">Optional tag ID to exclude from check (for updates)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if name exists, false otherwise</returns>
    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            var query = _dbSet.Where(t => t.Name.ToLower() == name.ToLower());

            if (excludeId.HasValue)
            {
                query = query.Where(t => t.Id != excludeId.Value);
            }

            return await query.AnyAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while checking if tag name exists: {Name}", name);
            throw;
        }
    }

    /// <summary>
    /// Increments the usage count for a tag
    /// </summary>
    /// <param name="tagId">ID of the tag to increment</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Task representing the operation</returns>
    public async Task IncrementUsageCountAsync(Guid tagId, CancellationToken cancellationToken = default)
    {
        try
        {
            var tag = await GetByIdAsync(tagId, cancellationToken);
            if (tag != null)
            {
                tag.IncrementUsageCount();
                Update(tag);
                await _dbContext.SaveChangesAsync(cancellationToken);
                
                _logger.LogDebug("Incremented usage count for tag: {TagId} ({TagName})", tagId, tag.Name);
            }
            else
            {
                _logger.LogWarning("Attempted to increment usage count for non-existent tag: {TagId}", tagId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while incrementing usage count for tag: {TagId}", tagId);
            throw;
        }
    }

    /// <summary>
    /// Decrements the usage count for a tag
    /// </summary>
    /// <param name="tagId">ID of the tag to decrement</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Task representing the operation</returns>
    public async Task DecrementUsageCountAsync(Guid tagId, CancellationToken cancellationToken = default)
    {
        try
        {
            var tag = await GetByIdAsync(tagId, cancellationToken);
            if (tag != null)
            {
                tag.DecrementUsageCount();
                Update(tag);
                await _dbContext.SaveChangesAsync(cancellationToken);
                
                _logger.LogDebug("Decremented usage count for tag: {TagId} ({TagName})", tagId, tag.Name);
            }
            else
            {
                _logger.LogWarning("Attempted to decrement usage count for non-existent tag: {TagId}", tagId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while decrementing usage count for tag: {TagId}", tagId);
            throw;
        }
    }

    /// <summary>
    /// Gets all active tags ordered by name
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of active tags</returns>
    public override async Task<List<Tag>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _dbSet
                .Where(t => t.IsActive)
                .OrderBy(t => t.Name)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting all active tags");
            throw;
        }
    }
}