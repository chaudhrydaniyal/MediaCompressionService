using MediaCompression.Domain.Images;

namespace MediaCompression.Application.Compression;

/// <summary>
/// Use-case entry point: compresses an uploaded image stream and returns the
/// result in memory. Implementations own the full temp-file lifecycle,
/// including cleanup.
/// </summary>
public interface IImageCompressionService
{
    Task<CompressedImage> CompressAsync(Stream inputStream, ImageFormat format, CancellationToken cancellationToken = default);
}
