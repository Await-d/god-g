using GodApi.Domain.Models.Access;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace GodApi.Domain.Repositories.Access;

/// <summary>
/// Repository interface for MediaFileTag entity operations
/// </summary>
public interface IMediaFileTagRepository : IRepository<MediaFileTag>
{
    /// <summary>
    /// Gets all tags for a specific media file
    /// </summary>
    /// <param name="mediaFileId">ID of the media file</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of tags associated with the media file</returns>
    Task<IEnumerable<Tag>> GetTagsByMediaFileIdAsync(Guid mediaFileId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all media files for a specific tag
    /// </summary>
    /// <param name="tagId">ID of the tag</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of media files associated with the tag</returns>
    Task<IEnumerable<MediaFile>> GetMediaFilesByTagIdAsync(Guid tagId, CancellationToken cancellationToken = default);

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
    /// Checks if a media file has a specific tag
    /// </summary>
    /// <param name="mediaFileId">ID of the media file</param>
    /// <param name="tagId">ID of the tag</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if the media file has the tag, false otherwise</returns>
    Task<bool> HasTagAsync(Guid mediaFileId, Guid tagId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the MediaFileTag relationship record
    /// </summary>
    /// <param name="mediaFileId">ID of the media file</param>
    /// <param name="tagId">ID of the tag</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>MediaFileTag relationship if exists, null otherwise</returns>
    Task<MediaFileTag?> GetMediaFileTagAsync(Guid mediaFileId, Guid tagId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a tag to a media file
    /// </summary>
    /// <param name="mediaFileId">ID of the media file</param>
    /// <param name="tagId">ID of the tag</param>
    /// <param name="userId">ID of the user creating the association</param>
    /// <param name="notes">Optional notes about the tag association</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The created MediaFileTag relationship</returns>
    Task<MediaFileTag> AddTagToMediaFileAsync(Guid mediaFileId, Guid tagId, Guid userId, string? notes = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a tag from a media file
    /// </summary>
    /// <param name="mediaFileId">ID of the media file</param>
    /// <param name="tagId">ID of the tag</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if removed, false if association didn't exist</returns>
    Task<bool> RemoveTagFromMediaFileAsync(Guid mediaFileId, Guid tagId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes all tags from a media file
    /// </summary>
    /// <param name="mediaFileId">ID of the media file</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Number of tags removed</returns>
    Task<int> RemoveAllTagsFromMediaFileAsync(Guid mediaFileId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the count of media files for each tag
    /// </summary>
    /// <param name="tagIds">List of tag IDs to get counts for</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Dictionary of tag ID to media file count</returns>
    Task<Dictionary<Guid, int>> GetMediaFileCountsByTagAsync(IEnumerable<Guid> tagIds, CancellationToken cancellationToken = default);
}