using System.Diagnostics;
using System.Text;
using MediaCompression.Application.Compression;
using MediaCompression.Application.Ffmpeg;

namespace MediaCompression.Infrastructure.Compression;

/// <summary>
/// Compresses videos by invoking ffmpeg.exe directly as an external process.
/// Always transcodes to H.264 video + AAC audio in an MP4 container.
/// </summary>
public class FfmpegVideoCompressor : IVideoCompressor
{
    private readonly IFfmpegPathProvider _ffmpegPathProvider;

    public FfmpegVideoCompressor(IFfmpegPathProvider ffmpegPathProvider)
    {
        _ffmpegPathProvider = ffmpegPathProvider;
    }

    public async Task<VideoCompressionResult> CompressAsync(VideoCompressionRequest request, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(request.InputFilePath))
        {
            throw new FileNotFoundException("Input video file was not found.", request.InputFilePath);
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
        startInfo.ArgumentList.Add("-c:v");
        startInfo.ArgumentList.Add("libx264");
        startInfo.ArgumentList.Add("-preset");
        startInfo.ArgumentList.Add("veryfast");
        startInfo.ArgumentList.Add("-crf");
        startInfo.ArgumentList.Add("28");
        startInfo.ArgumentList.Add("-c:a");
        startInfo.ArgumentList.Add("aac");
        startInfo.ArgumentList.Add("-b:a");
        startInfo.ArgumentList.Add("128k");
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

        return new VideoCompressionResult(request.OutputFilePath, originalSizeBytes, compressedSizeBytes);
    }
}
