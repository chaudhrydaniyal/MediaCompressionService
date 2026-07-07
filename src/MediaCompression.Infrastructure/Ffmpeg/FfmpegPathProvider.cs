using MediaCompression.Application.Ffmpeg;
using MediaCompression.Infrastructure.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace MediaCompression.Infrastructure.Ffmpeg;

/// <summary>
/// Resolves the ffmpeg/ffprobe relative paths from configuration into absolute paths,
/// anchored on the application's content root. Fails fast at startup if either
/// executable cannot be found.
/// </summary>
public class FfmpegPathProvider : IFfmpegPathProvider
{
    public string FfmpegExecutablePath { get; }

    public string FfprobeExecutablePath { get; }

    public FfmpegPathProvider(IOptions<FfmpegOptions> options, IHostEnvironment environment)
    {
        var config = options.Value;

        FfmpegExecutablePath = ResolveAndValidate(environment.ContentRootPath, config.ExecutablePath, "ffmpeg");
        FfprobeExecutablePath = ResolveAndValidate(environment.ContentRootPath, config.ProbePath, "ffprobe");
    }

    private static string ResolveAndValidate(string contentRootPath, string relativePath, string toolName)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            throw new InvalidOperationException(
                $"The path for '{toolName}' is not configured. Check the 'Ffmpeg' section in appsettings.json.");
        }

        var absolutePath = Path.GetFullPath(Path.Combine(contentRootPath, relativePath));

        if (!File.Exists(absolutePath))
        {
            throw new FileNotFoundException(
                $"Could not find the {toolName} executable at '{absolutePath}'. Check the 'Ffmpeg' section in appsettings.json.",
                absolutePath);
        }

        return absolutePath;
    }
}
