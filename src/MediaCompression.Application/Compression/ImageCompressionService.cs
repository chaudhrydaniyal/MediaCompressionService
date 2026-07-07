using MediaCompression.Domain.Images;

namespace MediaCompression.Application.Compression;

/// <summary>
/// Orchestrates a single compression job: saves the incoming stream to a
/// scratch directory, delegates the actual compression to <see cref="IImageCompressor"/>,
/// reads the result into memory, and always deletes the scratch directory afterwards.
/// </summary>
public class ImageCompressionService : IImageCompressionService
{
    private readonly IImageCompressor _imageCompressor;

    public ImageCompressionService(IImageCompressor imageCompressor)
    {
        _imageCompressor = imageCompressor;
    }

    public async Task<CompressedImage> CompressAsync(Stream inputStream, ImageFormat format, CancellationToken cancellationToken = default)
    {
        var workingDirectory = Path.Combine(Path.GetTempPath(), "MediaCompressionService", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workingDirectory);

        try
        {
            var extension = format.ToFileExtension();
            var inputFilePath = Path.Combine(workingDirectory, $"input{extension}");
            var outputFilePath = Path.Combine(workingDirectory, $"output{extension}");

            await using (var fileStream = File.Create(inputFilePath))
            {
                await inputStream.CopyToAsync(fileStream, cancellationToken);
            }

            var request = new ImageCompressionRequest(inputFilePath, outputFilePath, format);
            var result = await _imageCompressor.CompressAsync(request, cancellationToken);

            var compressedBytes = await File.ReadAllBytesAsync(result.OutputFilePath, cancellationToken);

            return new CompressedImage(compressedBytes, format.ToContentType(), $"compressed{extension}");
        }
        finally
        {
            Directory.Delete(workingDirectory, recursive: true);
        }
    }
}
