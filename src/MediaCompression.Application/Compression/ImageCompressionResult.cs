namespace MediaCompression.Application.Compression;

/// <summary>
/// The outcome of a successful compression job.
/// </summary>
public record ImageCompressionResult(string OutputFilePath, long OriginalSizeBytes, long CompressedSizeBytes);
