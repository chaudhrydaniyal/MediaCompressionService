using MediaCompression.Domain.Videos;

namespace MediaCompression.Application.Compression;

/// <summary>
/// Use-case entry point: compresses an uploaded video stream and returns the
/// result in memory. Implementations own the full temp-file lifecycle,
/// including cleanup.
/// </summary>
public interface IVideoCompressionService
{
    Task<CompressedVideo> CompressAsync(Stream inputStream, VideoFormat format, CancellationToken cancellationToken = default);
}
