namespace MediaCompression.Application.Compression;

/// <summary>
/// Compresses an image file on disk into another image file on disk.
/// </summary>
public interface IImageCompressor
{
    Task<ImageCompressionResult> CompressAsync(ImageCompressionRequest request, CancellationToken cancellationToken = default);
}
