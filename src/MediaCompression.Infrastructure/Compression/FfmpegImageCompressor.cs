using System.Diagnostics;
using System.Text;
using MediaCompression.Application.Compression;
using MediaCompression.Application.Ffmpeg;
using MediaCompression.Domain.Images;

namespace MediaCompression.Infrastructure.Compression;

/// <summary>
/// Compresses images by invoking ffmpeg.exe directly as an external process.
/// </summary>
public class FfmpegImageCompressor : IImageCompressor
{
    private readonly IFfmpegPathProvider _ffmpegPathProvider;

    public FfmpegImageCompressor(IFfmpegPathProvider ffmpegPathProvider)
    {
        _ffmpegPathProvider = ffmpegPathProvider;
    }

    public async Task<ImageCompressionResult> CompressAsync(ImageCompressionRequest request, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(request.InputFilePath))
        {
            throw new FileNotFoundException("Input image file was not found.", request.InputFilePath);
        }

        var startInfo = new ProcessStartInfo
        {
            FileName = _ffmpegPathProvider.FfmpegExecutablePath,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };

        startInfo.ArgumentList.Add("-y");
        startInfo.ArgumentList.Add("-i");
        startInfo.ArgumentList.Add(request.InputFilePath);

        foreach (var argument in BuildQualityArguments(request.Format))
        {
            startInfo.ArgumentList.Add(argument);
        }

        startInfo.ArgumentList.Add(request.OutputFilePath);

        using var process = new Process { StartInfo = startInfo };

        var standardError = new StringBuilder();
        process.ErrorDataReceived += (_, e) =>
        {
            if (e.Data is not null)
            {
                standardError.AppendLine(e.Data);
            }
        };

        process.Start();
        process.BeginErrorReadLine();

        await process.WaitForExitAsync(cancellationToken);

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException(
                $"ffmpeg exited with code {process.ExitCode} while compressing '{request.InputFilePath}'. Details: {standardError}");
        }

        if (!File.Exists(request.OutputFilePath))
        {
            throw new InvalidOperationException(
                $"ffmpeg reported success but no output file was created at '{request.OutputFilePath}'.");
        }

        var originalSizeBytes = new FileInfo(request.InputFilePath).Length;
        var compressedSizeBytes = new FileInfo(request.OutputFilePath).Length;

        return new ImageCompressionResult(request.OutputFilePath, originalSizeBytes, compressedSizeBytes);
    }

    private static IEnumerable<string> BuildQualityArguments(ImageFormat format) => format switch
    {
        ImageFormat.Jpeg => ["-q:v", "4"],
        ImageFormat.Png => ["-compression_level", "9"],
        ImageFormat.WebP => ["-q:v", "75"],
        _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Unsupported image format.")
    };
}
