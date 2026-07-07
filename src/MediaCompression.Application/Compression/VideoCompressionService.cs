using MediaCompression.Domain.Videos;

namespace MediaCompression.Application.Compression;

/// <summary>
/// Orchestrates a single video compression job: saves the incoming stream to a
/// scratch directory, delegates the actual compression to <see cref="IVideoCompressor"/>,
/// reads the result into memory, and always deletes the scratch directory afterwards.
/// </summary>
public class VideoCompressionService : IVideoCompressionService
{
    private const string OutputContentType = "video/mp4";
    private const string OutputExtension = ".mp4";

    private readonly IVideoCompressor _videoCompressor;

    public VideoCompressionService(IVideoCompressor videoCompressor)
    {
        _videoCompressor = videoCompressor;
    }

    public async Task<CompressedVideo> CompressAsync(Stream inputStream, VideoFormat format, CancellationToken cancellationToken = default)
    {
        var workingDirectory = Path.Combine(Path.GetTempPath(), "MediaCompressionService", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workingDirectory);

        try
        {
            var inputFilePath = Path.Combine(workingDirectory, $"input{format.ToFileExtension()}");
            var outputFilePath = Path.Combine(workingDirectory, $"output{OutputExtension}");

            await using (var fileStream = File.Create(inputFilePath))
            {
                await inputStream.CopyToAsync(fileStream, cancellationToken);
            }

            var request = new VideoCompressionRequest(inputFilePath, outputFilePath);
            var result = await _videoCompressor.CompressAsync(request, cancellationToken);

            var compressedBytes = await File.ReadAllBytesAsync(result.OutputFilePath, cancellationToken);

            return new CompressedVideo(compressedBytes, OutputContentType, $"compressed{OutputExtension}");
        }
        finally
        {
            Directory.Delete(workingDirectory, recursive: true);
        }
    }
}
