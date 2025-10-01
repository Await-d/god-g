using GodApi.Domain.Models.Access;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace GodApi.Application.Content.Services;

/// <summary>
/// Tag service interface for tag management operations
/// </summary>
public interface ITagService
{
    /// <summary>
    /// Gets all active tags
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of active tags</returns>
    Task<IEnumerable<Tag>> GetAllTagsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a tag by its ID
    /// </summary>
    /// <param name="tagId">Tag ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Tag if found, null otherwise</returns>
    Task<Tag?> GetTagByIdAsync(Guid tagId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets tags by category
    /// </summary>
    /// <param name="category">Category name</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of tags in the category</returns>
    Task<IEnumerable<Tag>> GetTagsByCategoryAsync(string category, CancellationToken cancellationToken = default);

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
    /// <param name="namePattern">Search pattern</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of matching tags</returns>
    Task<IEnumerable<Tag>> SearchTagsAsync(string namePattern, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the most popular tags by usage count
    /// </summary>
    /// <param name="count">Number of tags to return</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of most popular tags</returns>
    Task<IEnumerable<Tag>> GetMostPopularTagsAsync(int count = 10, CancellationToken cancellationToken = default);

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
    Task<Tag> CreateTagAsync(string name, string description, string color, Guid userId, string? category = null, bool isSystem = false, CancellationToken cancellationToken = default);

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
    Task<Tag> UpdateTagAsync(Guid tagId, string name, string description, string color, string? category = null, bool? isActive = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft deletes a tag (marks as inactive)
    /// </summary>
    /// <param name="tagId">Tag ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if deleted successfully</returns>
    Task<bool> DeleteTagAsync(Guid tagId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Activates a tag
    /// </summary>
    /// <param name="tagId">Tag ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if activated successfully</returns>
    Task<bool> ActivateTagAsync(Guid tagId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a tag name already exists
    /// </summary>
    /// <param name="name">Tag name</param>
    /// <param name="excludeTagId">Optional tag ID to exclude from check</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if name exists</returns>
    Task<bool> TagNameExistsAsync(string name, Guid? excludeTagId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all tags for a specific media file
    /// </summary>
    /// <param name="mediaFileId">Media file ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of tags associated with the media file</returns>
    Task<IEnumerable<Tag>> GetTagsForMediaFileAsync(Guid mediaFileId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all media files for a specific tag
    /// </summary>
    /// <param name="tagId">Tag ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of media files associated with the tag</returns>
    Task<IEnumerable<MediaFile>> GetMediaFilesForTagAsync(Guid tagId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a tag to a media file
    /// </summary>
    /// <param name="mediaFileId">Media file ID</param>
    /// <param name="tagId">Tag ID</param>
    /// <param name="userId">User performing the operation</param>
    /// <param name="notes">Optional notes</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created MediaFileTag relationship</returns>
    Task<MediaFileTag> AddTagToMediaFileAsync(Guid mediaFileId, Guid tagId, Guid userId, string? notes = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a tag from a media file
    /// </summary>
    /// <param name="mediaFileId">Media file ID</param>
    /// <param name="tagId">Tag ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if removed successfully</returns>
    Task<bool> RemoveTagFromMediaFileAsync(Guid mediaFileId, Guid tagId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes all tags from a media file
    /// </summary>
    /// <param name="mediaFileId">Media file ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Number of tags removed</returns>
    Task<int> RemoveAllTagsFromMediaFileAsync(Guid mediaFileId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds multiple tags to a media file
    /// </summary>
    /// <param name="mediaFileId">Media file ID</param>
    /// <param name="tagIds">List of tag IDs</param>
    /// <param name="userId">User performing the operation</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of created MediaFileTag relationships</returns>
    Task<IEnumerable<MediaFileTag>> AddTagsToMediaFileAsync(Guid mediaFileId, IEnumerable<Guid> tagIds, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets media files that have all specified tags
    /// </summary>
    /// <param name="tagIds">List of tag IDs that must all be present</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of media files having all specified tags</returns>
    Task<IEnumerable<MediaFile>> GetMediaFilesWithAllTagsAsync(IEnumerable<Guid> tagIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets media files that have any of the specified tags
    /// </summary>
    /// <param name="tagIds">List of tag IDs</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of media files having any of the specified tags</returns>
    Task<IEnumerable<MediaFile>> GetMediaFilesWithAnyTagsAsync(IEnumerable<Guid> tagIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets usage statistics for tags
    /// </summary>
    /// <param name="tagIds">Optional list of specific tag IDs to get stats for</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Dictionary of tag ID to usage count</returns>
    Task<Dictionary<Guid, int>> GetTagUsageStatsAsync(IEnumerable<Guid>? tagIds = null, CancellationToken cancellationToken = default);
}