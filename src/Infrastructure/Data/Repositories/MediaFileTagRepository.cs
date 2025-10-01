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
/// MediaFileTag repository implementation
/// </summary>
public class MediaFileTagRepository : Repository<MediaFileTag>, IMediaFileTagRepository
{
    private readonly ILogger<MediaFileTagRepository> _logger;

    /// <summary>
    /// Initializes a new instance of the MediaFileTagRepository class
    /// </summary>
    /// <param name="dbContext">Database context</param>
    /// <param name="logger">Logger instance</param>
    public MediaFileTagRepository(GodApiDbContext dbContext, ILogger<MediaFileTagRepository> logger) : base(dbContext)
    {
        _logger = logger;
    }

    /// <summary>
    /// Gets all tags for a specific media file
    /// </summary>
    /// <param name="mediaFileId">ID of the media file</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of tags associated with the media file</returns>
    public async Task<IEnumerable<Tag>> GetTagsByMediaFileIdAsync(Guid mediaFileId, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _dbSet
                .Where(mft => mft.MediaFileId == mediaFileId)
                .Include(mft => mft.Tag)
                .Where(mft => mft.Tag != null && mft.Tag.IsActive)
                .Select(mft => mft.Tag!)
                .OrderBy(t => t.Name)
                .ToListAsync(cancellationToken);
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
    /// <param name="tagId">ID of the tag</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of media files associated with the tag</returns>
    public async Task<IEnumerable<MediaFile>> GetMediaFilesByTagIdAsync(Guid tagId, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _dbSet
                .Where(mft => mft.TagId == tagId)
                .Include(mft => mft.MediaFile)
                .Where(mft => mft.MediaFile != null && mft.MediaFile.IsActive)
                .Select(mft => mft.MediaFile!)
                .OrderBy(mf => mf.FileName)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting media files for tag: {TagId}", tagId);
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
            var tagIdList = tagIds.ToList();
            if (!tagIdList.Any())
                return Enumerable.Empty<MediaFile>();

            // Find media files that have associations with all required tags
            var mediaFileIds = await _dbSet
                .Where(mft => tagIdList.Contains(mft.TagId))
                .GroupBy(mft => mft.MediaFileId)
                .Where(g => g.Count() == tagIdList.Count)
                .Select(g => g.Key)
                .ToListAsync(cancellationToken);

            if (!mediaFileIds.Any())
                return Enumerable.Empty<MediaFile>();

            // Get the actual media files
            return await _dbContext.Set<MediaFile>()
                .Where(mf => mediaFileIds.Contains(mf.Id) && mf.IsActive)
                .OrderBy(mf => mf.FileName)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting media files with all tags: {TagIds}", string.Join(", ", tagIds));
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
            var tagIdList = tagIds.ToList();
            if (!tagIdList.Any())
                return Enumerable.Empty<MediaFile>();

            return await _dbSet
                .Where(mft => tagIdList.Contains(mft.TagId))
                .Include(mft => mft.MediaFile)
                .Where(mft => mft.MediaFile != null && mft.MediaFile.IsActive)
                .Select(mft => mft.MediaFile!)
                .Distinct()
                .OrderBy(mf => mf.FileName)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting media files with any tags: {TagIds}", string.Join(", ", tagIds));
            throw;
        }
    }

    /// <summary>
    /// Checks if a media file has a specific tag
    /// </summary>
    /// <param name="mediaFileId">ID of the media file</param>
    /// <param name="tagId">ID of the tag</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if the media file has the tag, false otherwise</returns>
    public async Task<bool> HasTagAsync(Guid mediaFileId, Guid tagId, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _dbSet
                .AnyAsync(mft => mft.MediaFileId == mediaFileId && mft.TagId == tagId, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while checking if media file has tag: MediaFile={MediaFileId}, Tag={TagId}", mediaFileId, tagId);
            throw;
        }
    }

    /// <summary>
    /// Gets the MediaFileTag relationship record
    /// </summary>
    /// <param name="mediaFileId">ID of the media file</param>
    /// <param name="tagId">ID of the tag</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>MediaFileTag relationship if exists, null otherwise</returns>
    public async Task<MediaFileTag?> GetMediaFileTagAsync(Guid mediaFileId, Guid tagId, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _dbSet
                .Include(mft => mft.MediaFile)
                .Include(mft => mft.Tag)
                .FirstOrDefaultAsync(mft => mft.MediaFileId == mediaFileId && mft.TagId == tagId, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting MediaFileTag: MediaFile={MediaFileId}, Tag={TagId}", mediaFileId, tagId);
            throw;
        }
    }

    /// <summary>
    /// Adds a tag to a media file
    /// </summary>
    /// <param name="mediaFileId">ID of the media file</param>
    /// <param name="tagId">ID of the tag</param>
    /// <param name="userId">ID of the user creating the association</param>
    /// <param name="notes">Optional notes about the tag association</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The created MediaFileTag relationship</returns>
    public async Task<MediaFileTag> AddTagToMediaFileAsync(Guid mediaFileId, Guid tagId, Guid userId, string? notes = null, CancellationToken cancellationToken = default)
    {
        try
        {
            // Check if the association already exists
            var existingRelation = await GetMediaFileTagAsync(mediaFileId, tagId, cancellationToken);
            if (existingRelation != null)
            {
                throw new InvalidOperationException($"Tag {tagId} is already associated with media file {mediaFileId}");
            }

            // Verify that both media file and tag exist
            var mediaFileExists = await _dbContext.Set<MediaFile>().AnyAsync(mf => mf.Id == mediaFileId, cancellationToken);
            if (!mediaFileExists)
            {
                throw new ArgumentException($"Media file with ID {mediaFileId} does not exist", nameof(mediaFileId));
            }

            var tagExists = await _dbContext.Set<Tag>().AnyAsync(t => t.Id == tagId && t.IsActive, cancellationToken);
            if (!tagExists)
            {
                throw new ArgumentException($"Tag with ID {tagId} does not exist or is not active", nameof(tagId));
            }

            // Create the association
            var mediaFileTag = new MediaFileTag(mediaFileId, tagId, userId, notes);
            await AddAsync(mediaFileTag, cancellationToken);
            
            _logger.LogInformation("Added tag {TagId} to media file {MediaFileId} by user {UserId}", tagId, mediaFileId, userId);
            return mediaFileTag;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while adding tag to media file: MediaFile={MediaFileId}, Tag={TagId}, User={UserId}", mediaFileId, tagId, userId);
            throw;
        }
    }

    /// <summary>
    /// Removes a tag from a media file
    /// </summary>
    /// <param name="mediaFileId">ID of the media file</param>
    /// <param name="tagId">ID of the tag</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if removed, false if association didn't exist</returns>
    public async Task<bool> RemoveTagFromMediaFileAsync(Guid mediaFileId, Guid tagId, CancellationToken cancellationToken = default)
    {
        try
        {
            var mediaFileTag = await GetMediaFileTagAsync(mediaFileId, tagId, cancellationToken);
            if (mediaFileTag == null)
            {
                return false;
            }

            Remove(mediaFileTag);
            _logger.LogInformation("Removed tag {TagId} from media file {MediaFileId}", tagId, mediaFileId);
            return true;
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
    /// <param name="mediaFileId">ID of the media file</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Number of tags removed</returns>
    public async Task<int> RemoveAllTagsFromMediaFileAsync(Guid mediaFileId, CancellationToken cancellationToken = default)
    {
        try
        {
            var mediaFileTags = await _dbSet
                .Where(mft => mft.MediaFileId == mediaFileId)
                .ToListAsync(cancellationToken);

            if (!mediaFileTags.Any())
                return 0;

            RemoveRange(mediaFileTags);
            
            var removedCount = mediaFileTags.Count;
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
    /// Gets the count of media files for each tag
    /// </summary>
    /// <param name="tagIds">List of tag IDs to get counts for</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Dictionary of tag ID to media file count</returns>
    public async Task<Dictionary<Guid, int>> GetMediaFileCountsByTagAsync(IEnumerable<Guid> tagIds, CancellationToken cancellationToken = default)
    {
        try
        {
            var tagIdList = tagIds.ToList();
            if (!tagIdList.Any())
                return new Dictionary<Guid, int>();

            return await _dbSet
                .Where(mft => tagIdList.Contains(mft.TagId))
                .Include(mft => mft.MediaFile)
                .Where(mft => mft.MediaFile != null && mft.MediaFile.IsActive)
                .GroupBy(mft => mft.TagId)
                .ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting media file counts by tag: {TagIds}", string.Join(", ", tagIds));
            throw;
        }
    }
}