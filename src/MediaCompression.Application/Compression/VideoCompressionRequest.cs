namespace MediaCompression.Application.Compression;

/// <summary>
/// Describes a video compression job. Unlike image compression, the output is
/// always H.264/MP4 regardless of the input container, so no format is needed here.
/// </summary>
public record VideoCompressionRequest(string InputFilePath, string OutputFilePath);
