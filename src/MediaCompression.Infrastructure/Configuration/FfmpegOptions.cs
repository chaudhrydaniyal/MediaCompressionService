namespace MediaCompression.Infrastructure.Configuration;

/// <summary>
/// Binds to the "Ffmpeg" section of appsettings.json. Paths are relative to the
/// application's content root.
/// </summary>
public class FfmpegOptions
{
    public const string SectionName = "Ffmpeg";

    public string ExecutablePath { get; set; } = string.Empty;

    public string ProbePath { get; set; } = string.Empty;
}
