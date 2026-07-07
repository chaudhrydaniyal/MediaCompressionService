namespace MediaCompression.Application.Ffmpeg;

/// <summary>
/// Provides the resolved, absolute paths to the ffmpeg and ffprobe executables.
/// </summary>
public interface IFfmpegPathProvider
{
    string FfmpegExecutablePath { get; }

    string FfprobeExecutablePath { get; }
}
