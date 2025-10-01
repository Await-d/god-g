using GodApi.Application.Content.Services;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Repositories;
using GodApi.Domain.Repositories.Access;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace GodApi.Application.Content.Services;

/// <summary>
/// Tag service implementation for tag management operations
/// </summary>
public class TagService : ITagService
{
    private readonly ITagRepository _tagRepository;
    private readonly IMediaFileTagRepository _mediaFileTagRepository;
    private readonly IMediaFileRepository _mediaFileRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<TagService> _logger;

    /// <summary>
    /// Initializes a new instance of the TagService class
    /// </summary>
    /// <param name="tagRepository">Tag repository</param>
    /// <param name="mediaFileTagRepository">MediaFileTag repository</param>
    /// <param name="mediaFileRepository">MediaFile repository</param>
    /// <param name="unitOfWork">Unit of work</param>
    /// <param name="logger">Logger instance</param>
    public TagService(
        ITagRepository tagRepository,
        IMediaFileTagRepository mediaFileTagRepository,
        IMediaFileRepository mediaFileRepository,
        IUnitOfWork unitOfWork,
        ILogger<TagService> logger)
    {
        _tagRepository = tagRepository;
        _mediaFileTagRepository = mediaFileTagRepository;
        _mediaFileRepository = mediaFileRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    /// <summary>
    /// Gets all active tags
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of active tags</returns>
    public async Task<IEnumerable<Tag>> GetAllTagsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var tags = await _tagRepository.GetAllAsync(cancellationToken);
            _logger.LogDebug("Retrieved {Count} active tags", tags.Count);
            return tags;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting all tags");
            throw;
        }
    }

    /// <summary>
    /// Gets a tag by its ID
    /// </summary>
    /// <param name="tagId">Tag ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Tag if found, null otherwise</returns>
    public async Task<Tag?> GetTagByIdAsync(Guid tagId, CancellationToken cancellationToken = default)
    {
        try
        {
            if (tagId == Guid.Empty)
            {
                _logger.LogWarning("Attempted to get tag with empty ID");
                return null;
            }

            var tag = await _tagRepository.GetByIdAsync(tagId, cancellationToken);
            
            if (tag == null)
            {
                _logger.LogDebug("Tag not found: {TagId}", tagId);
            }
            else if (!tag.IsActive)
            {
                _logger.LogDebug("Tag found but inactive: {TagId}", tagId);
                return null;
            }

            return tag;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting tag by ID: {TagId}", tagId);
            throw;
        }
    }

    /// <summary>
    /// Gets tags by category
    /// </summary>
    /// <param name="category">Category name</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of tags in the category</returns>
    public async Task<IEnumerable<Tag>> GetTagsByCategoryAsync(string category, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                _logger.LogWarning("Attempted to get tags with null or empty category");
                return Enumerable.Empty<Tag>();
            }

            var tags = await _tagRepository.GetByCategoryAsync(category, cancellationToken);
            _logger.LogDebug("Retrieved {Count} tags for category: {Category}", tags.Count(), category);
            return tags;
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
            var tags = await _tagRepository.GetSystemTagsAsync(cancellationToken);
            _logger.LogDebug("Retrieved {Count} system tags", tags.Count());
            return tags;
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
            var tags = await _tagRepository.GetUserTagsAsync(cancellationToken);
            _logger.LogDebug("Retrieved {Count} user tags", tags.Count());
            return tags;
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
    /// <param name="namePattern">Search pattern</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of matching tags</returns>
    public async Task<IEnumerable<Tag>> SearchTagsAsync(string namePattern, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(namePattern))
            {
                return await GetAllTagsAsync(cancellationToken);
            }

            var tags = await _tagRepository.SearchByNameAsync(namePattern, cancellationToken);
            _logger.LogDebug("Found {Count} tags matching pattern: {Pattern}", tags.Count(), namePattern);
            return tags;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while searching tags: {Pattern}", namePattern);
            throw;
        }
    }

    /// <summary>
    /// Gets the most popular tags by usage count
    /// </summary>
    /// <param name="count">Number of tags to return</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of most popular tags</returns>
    public async Task<IEnumerable<Tag>> GetMostPopularTagsAsync(int count = 10, CancellationToken cancellationToken = default)
    {
        try
        {
            if (count <= 0)
            {
                _logger.LogWarning("Invalid count for popular tags: {Count}", count);
                return Enumerable.Empty<Tag>();
            }

            var tags = await _tagRepository.GetMostPopularAsync(count, cancellationToken);
            _logger.LogDebug("Retrieved {Count} most popular tags", tags.Count());
            return tags;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting most popular tags with count: {Count}", count);
            throw;
        }
    }

    /// <summary>
    /// Creates a new tag
    /// </summary>
    /// <param name="name">Tag name</param>
    /// <param name="description">Tag description</param>
    /// <param name="color">Tag color</param>
    /// <param name="userId">Creator user ID</param>
    /// <param name="category">Optional category</param>
    /// <param name="isSystem">Whether this is a system tag</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created tag</returns>
    public async Task<Tag> CreateTagAsync(string name, string description, string color, Guid userId, string? category = null, bool isSystem = false, CancellationToken cancellationToken = default)
    {
        try
        {
            // Validate input parameters
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Tag name cannot be null or empty", nameof(name));

            if (userId == Guid.Empty)
                throw new ArgumentException("User ID cannot be empty", nameof(userId));

            // Check if tag name already exists
            var nameExists = await _tagRepository.ExistsByNameAsync(name, cancellationToken: cancellationToken);
            if (nameExists)
            {
                throw new InvalidOperationException($"A tag with the name '{name}' already exists");
            }

            // Create the tag
            var tag = new Tag(name, description ?? string.Empty, color ?? "#1890ff", userId, category, isSystem);

            // Validate the tag
            var validationResult = tag.Validate();
            if (validationResult.HasErrors)
            {
                var errorMessages = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new ArgumentException($"Tag validation failed: {errorMessages}");
            }

            // Save to repository
            await _tagRepository.AddAsync(tag, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Created new tag: {TagId} ({TagName}) by user {UserId}", tag.Id, tag.Name, userId);
            return tag;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating tag: {Name}", name);
            throw;
        }
    }

    /// <summary>
    /// Updates an existing tag
    /// </summary>
    /// <param name="tagId">Tag ID</param>
    /// <param name="name">New tag name</param>
    /// <param name="description">New tag description</param>
    /// <param name="color">New tag color</param>
    /// <param name="category">New category</param>
    /// <param name="isActive">Whether tag is active</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated tag</returns>
    public async Task<Tag> UpdateTagAsync(Guid tagId, string name, string description, string color, string? category = null, bool? isActive = null, CancellationToken cancellationToken = default)
    {
        try
        {
            // Validate input
            if (tagId == Guid.Empty)
                throw new ArgumentException("Tag ID cannot be empty", nameof(tagId));

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Tag name cannot be null or empty", nameof(name));

            // Get existing tag
            var tag = await _tagRepository.GetByIdAsync(tagId, cancellationToken);
            if (tag == null)
            {
                throw new ArgumentException($"Tag with ID {tagId} not found", nameof(tagId));
            }

            // Check if new name conflicts with existing tags
            var nameExists = await _tagRepository.ExistsByNameAsync(name, tagId, cancellationToken);
            if (nameExists)
            {
                throw new InvalidOperationException($"A tag with the name '{name}' already exists");
            }

            // Update tag information
            tag.UpdateInfo(name, description ?? string.Empty, color ?? "#1890ff", category, isActive);

            // Validate the updated tag
            var validationResult = tag.Validate();
            if (validationResult.HasErrors)
            {
                var errorMessages = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new ArgumentException($"Tag validation failed: {errorMessages}");
            }

            // Save changes
            _tagRepository.Update(tag);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Updated tag: {TagId} ({TagName})", tag.Id, tag.Name);
            return tag;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating tag: {TagId}", tagId);
            throw;
        }
    }

    /// <summary>
    /// Soft deletes a tag (marks as inactive)
    /// </summary>
    /// <param name="tagId">Tag ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if deleted successfully</returns>
    public async Task<bool> DeleteTagAsync(Guid tagId, CancellationToken cancellationToken = default)
    {
        try
        {
            if (tagId == Guid.Empty)
            {
                _logger.LogWarning("Attempted to delete tag with empty ID");
                return false;
            }

            var tag = await _tagRepository.GetByIdAsync(tagId, cancellationToken);
            if (tag == null)
            {
                _logger.LogWarning("Attempted to delete non-existent tag: {TagId}", tagId);
                return false;
            }

            // Check if it's a system tag
            if (tag.IsSystem)
            {
                _logger.LogWarning("Attempted to delete system tag: {TagId} ({TagName})", tagId, tag.Name);
                throw new InvalidOperationException("System tags cannot be deleted");
            }

            // Soft delete the tag
            tag.SoftDelete();
            _tagRepository.Update(tag);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Soft deleted tag: {TagId} ({TagName})", tag.Id, tag.Name);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting tag: {TagId}", tagId);
            throw;
        }
    }

    /// <summary>
    /// Activates a tag
    /// </summary>
    /// <param name="tagId">Tag ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if activated successfully</returns>
    public async Task<bool> ActivateTagAsync(Guid tagId, CancellationToken cancellationToken = default)
    {
        try
        {
            if (tagId == Guid.Empty)
            {
                _logger.LogWarning("Attempted to activate tag with empty ID");
                return false;
            }

            var tag = await _tagRepository.GetByIdAsync(tagId, cancellationToken);
            if (tag == null)
            {
                _logger.LogWarning("Attempted to activate non-existent tag: {TagId}", tagId);
                return false;
            }

            if (tag.IsActive)
            {
                _logger.LogDebug("Tag is already active: {TagId} ({TagName})", tagId, tag.Name);
                return true;
            }

            // Activate the tag
            tag.Activate();
            _tagRepository.Update(tag);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Activated tag: {TagId} ({TagName})", tag.Id, tag.Name);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while activating tag: {TagId}", tagId);
            throw;
        }
    }

    /// <summary>
    /// Checks if a tag name already exists
    /// </summary>
    /// <param name="name">Tag name</param>
    /// <param name="excludeTagId">Optional tag ID to exclude from check</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if name exists</returns>
    public async Task<bool> TagNameExistsAsync(string name, Guid? excludeTagId = null, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            return await _tagRepository.ExistsByNameAsync(name, excludeTagId, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while checking if tag name exists: {Name}", name);
            throw;
        }
    }

    /// <summary>
    /// Gets all tags for a specific media file
    /// </summary>
    /// <param name="mediaFileId">Media file ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of tags associated with the media file</returns>
    public async Task<IEnumerable<Tag>> GetTagsForMediaFileAsync(Guid mediaFileId, CancellationToken cancellationToken = default)
    {
        try
        {
            if (mediaFileId == Guid.Empty)
            {
                _logger.LogWarning("Attempted to get tags for media file with empty ID");
                return Enumerable.Empty<Tag>();
            }

            var tags = await _mediaFileTagRepository.GetTagsByMediaFileIdAsync(mediaFileId, cancellationToken);
            _logger.LogDebug("Retrieved {Count} tags for media file: {MediaFileId}", tags.Count(), mediaFileId);
            return tags;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting tags for media file: {MediaFileId}", mediaFileId);
            throw;
        }
    }

    /// <summary>
    /// Gets all media files for a specific tag
    /// </summary>
    /// <param name="tagId">Tag ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of media files associated with the tag</returns>
    public async Task<IEnumerable<MediaFile>> GetMediaFilesForTagAsync(Guid tagId, CancellationToken cancellationToken = default)
    {
        try
        {
            if (tagId == Guid.Empty)
            {
                _logger.LogWarning("Attempted to get media files for tag with empty ID");
                return Enumerable.Empty<MediaFile>();
            }

            var mediaFiles = await _mediaFileTagRepository.GetMediaFilesByTagIdAsync(tagId, cancellationToken);
            _logger.LogDebug("Retrieved {Count} media files for tag: {TagId}", mediaFiles.Count(), tagId);
            return mediaFiles;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting media files for tag: {TagId}", tagId);
            throw;
        }
    }

    /// <summary>
    /// Adds a tag to a media file
    /// </summary>
    /// <param name="mediaFileId">Media file ID</param>
    /// <param name="tagId">Tag ID</param>
    /// <param name="userId">User performing the operation</param>
    /// <param name="notes">Optional notes</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created MediaFileTag relationship</returns>
    public async Task<MediaFileTag> AddTagToMediaFileAsync(Guid mediaFileId, Guid tagId, Guid userId, string? notes = null, CancellationToken cancellationToken = default)
    {
        try
        {
            // Validate input
            if (mediaFileId == Guid.Empty)
                throw new ArgumentException("Media file ID cannot be empty", nameof(mediaFileId));

            if (tagId == Guid.Empty)
                throw new ArgumentException("Tag ID cannot be empty", nameof(tagId));

            if (userId == Guid.Empty)
                throw new ArgumentException("User ID cannot be empty", nameof(userId));

            // Check if association already exists
            var existingAssociation = await _mediaFileTagRepository.HasTagAsync(mediaFileId, tagId, cancellationToken);
            if (existingAssociation)
            {
                throw new InvalidOperationException($"Tag {tagId} is already associated with media file {mediaFileId}");
            }

            // Add the association
            var mediaFileTag = await _mediaFileTagRepository.AddTagToMediaFileAsync(mediaFileId, tagId, userId, notes, cancellationToken);

            // Increment tag usage count
            await _tagRepository.IncrementUsageCountAsync(tagId, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Added tag {TagId} to media file {MediaFileId} by user {UserId}", tagId, mediaFileId, userId);
            return mediaFileTag;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while adding tag to media file: MediaFile={MediaFileId}, Tag={TagId}", mediaFileId, tagId);
            throw;
        }
    }

    /// <summary>
    /// Removes a tag from a media file
    /// </summary>
    /// <param name="mediaFileId">Media file ID</param>
    /// <param name="tagId">Tag ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if removed successfully</returns>
    public async Task<bool> RemoveTagFromMediaFileAsync(Guid mediaFileId, Guid tagId, CancellationToken cancellationToken = default)
    {
        try
        {
            if (mediaFileId == Guid.Empty || tagId == Guid.Empty)
            {
                _logger.LogWarning("Attempted to remove tag with empty MediaFileId or TagId");
                return false;
            }

            var removed = await _mediaFileTagRepository.RemoveTagFromMediaFileAsync(mediaFileId, tagId, cancellationToken);
            
            if (removed)
            {
                // Decrement tag usage count
                await _tagRepository.DecrementUsageCountAsync(tagId, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Removed tag {TagId} from media file {MediaFileId}", tagId, mediaFileId);
            }

            return removed;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while removing tag from media file: MediaFile={MediaFileId}, Tag={TagId}", mediaFileId, tagId);
            throw;
        }
    }

    /// <summary>
    /// Removes all tags from a media file
    /// </summary>
    /// <param name="mediaFileId">Media file ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Number of tags removed</returns>
    public async Task<int> RemoveAllTagsFromMediaFileAsync(Guid mediaFileId, CancellationToken cancellationToken = default)
    {
        try
        {
            if (mediaFileId == Guid.Empty)
            {
                _logger.LogWarning("Attempted to remove all tags from media file with empty ID");
                return 0;
            }

            // Get all current tags to decrement their usage counts
            var currentTags = await _mediaFileTagRepository.GetTagsByMediaFileIdAsync(mediaFileId, cancellationToken);
            var tagIds = currentTags.Select(t => t.Id).ToList();

            // Remove all associations
            var removedCount = await _mediaFileTagRepository.RemoveAllTagsFromMediaFileAsync(mediaFileId, cancellationToken);

            // Decrement usage counts for all removed tags
            foreach (var tagId in tagIds)
            {
                await _tagRepository.DecrementUsageCountAsync(tagId, cancellationToken);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Removed {Count} tags from media file {MediaFileId}", removedCount, mediaFileId);
            return removedCount;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while removing all tags from media file: {MediaFileId}", mediaFileId);
            throw;
        }
    }

    /// <summary>
    /// Adds multiple tags to a media file
    /// </summary>
    /// <param name="mediaFileId">Media file ID</param>
    /// <param name="tagIds">List of tag IDs</param>
    /// <param name="userId">User performing the operation</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of created MediaFileTag relationships</returns>
    public async Task<IEnumerable<MediaFileTag>> AddTagsToMediaFileAsync(Guid mediaFileId, IEnumerable<Guid> tagIds, Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            if (mediaFileId == Guid.Empty)
                throw new ArgumentException("Media file ID cannot be empty", nameof(mediaFileId));

            if (userId == Guid.Empty)
                throw new ArgumentException("User ID cannot be empty", nameof(userId));

            var tagIdList = tagIds?.ToList() ?? new List<Guid>();
            if (!tagIdList.Any())
            {
                _logger.LogDebug("No tags provided to add to media file {MediaFileId}", mediaFileId);
                return Enumerable.Empty<MediaFileTag>();
            }

            var createdAssociations = new List<MediaFileTag>();

            foreach (var tagId in tagIdList)
            {
                try
                {
                    var association = await AddTagToMediaFileAsync(mediaFileId, tagId, userId, cancellationToken: cancellationToken);
                    createdAssociations.Add(association);
                }
                catch (InvalidOperationException ex) when (ex.Message.Contains("already associated"))
                {
                    // Skip tags that are already associated
                    _logger.LogDebug("Skipping tag {TagId} - already associated with media file {MediaFileId}", tagId, mediaFileId);
                    continue;
                }
            }

            _logger.LogInformation("Added {Count} tags to media file {MediaFileId}", createdAssociations.Count, mediaFileId);
            return createdAssociations;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while adding multiple tags to media file: {MediaFileId}", mediaFileId);
            throw;
        }
    }

    /// <summary>
    /// Gets media files that have all specified tags
    /// </summary>
    /// <param name="tagIds">List of tag IDs that must all be present</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of media files having all specified tags</returns>
    public async Task<IEnumerable<MediaFile>> GetMediaFilesWithAllTagsAsync(IEnumerable<Guid> tagIds, CancellationToken cancellationToken = default)
    {
        try
        {
            var tagIdList = tagIds?.ToList() ?? new List<Guid>();
            if (!tagIdList.Any())
            {
                _logger.LogDebug("No tag IDs provided for media file search");
                return Enumerable.Empty<MediaFile>();
            }

            var mediaFiles = await _mediaFileTagRepository.GetMediaFilesWithAllTagsAsync(tagIdList, cancellationToken);
            _logger.LogDebug("Found {Count} media files with all specified tags", mediaFiles.Count());
            return mediaFiles;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting media files with all tags: {TagIds}", string.Join(", ", tagIds ?? Enumerable.Empty<Guid>()));
            throw;
        }
    }

    /// <summary>
    /// Gets media files that have any of the specified tags
    /// </summary>
    /// <param name="tagIds">List of tag IDs</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of media files having any of the specified tags</returns>
    public async Task<IEnumerable<MediaFile>> GetMediaFilesWithAnyTagsAsync(IEnumerable<Guid> tagIds, CancellationToken cancellationToken = default)
    {
        try
        {
            var tagIdList = tagIds?.ToList() ?? new List<Guid>();
            if (!tagIdList.Any())
            {
                _logger.LogDebug("No tag IDs provided for media file search");
                return Enumerable.Empty<MediaFile>();
            }

            var mediaFiles = await _mediaFileTagRepository.GetMediaFilesWithAnyTagsAsync(tagIdList, cancellationToken);
            _logger.LogDebug("Found {Count} media files with any of the specified tags", mediaFiles.Count());
            return mediaFiles;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting media files with any tags: {TagIds}", string.Join(", ", tagIds ?? Enumerable.Empty<Guid>()));
            throw;
        }
    }

    /// <summary>
    /// Gets usage statistics for tags
    /// </summary>
    /// <param name="tagIds">Optional list of specific tag IDs to get stats for</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Dictionary of tag ID to usage count</returns>
    public async Task<Dictionary<Guid, int>> GetTagUsageStatsAsync(IEnumerable<Guid>? tagIds = null, CancellationToken cancellationToken = default)
    {
        try
        {
            if (tagIds == null)
            {
                // Get stats for all tags
                var allTags = await _tagRepository.GetAllAsync(cancellationToken);
                return allTags.ToDictionary(t => t.Id, t => t.UsageCount);
            }
            else
            {
                var tagIdList = tagIds.ToList();
                if (!tagIdList.Any())
                    return new Dictionary<Guid, int>();

                // Get media file counts from the repository
                var mediaFileCounts = await _mediaFileTagRepository.GetMediaFileCountsByTagAsync(tagIdList, cancellationToken);
                
                _logger.LogDebug("Retrieved usage stats for {Count} tags", mediaFileCounts.Count);
                return mediaFileCounts;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting tag usage statistics");
            throw;
        }
    }
}