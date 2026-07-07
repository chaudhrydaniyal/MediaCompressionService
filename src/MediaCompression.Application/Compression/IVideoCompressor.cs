namespace MediaCompression.Application.Compression;

/// <summary>
/// Compresses a video file on disk into another video file on disk.
/// </summary>
public interface IVideoCompressor
{
    Task<VideoCompressionResult> CompressAsync(VideoCompressionRequest request, CancellationToken cancellationToken = default);
}
