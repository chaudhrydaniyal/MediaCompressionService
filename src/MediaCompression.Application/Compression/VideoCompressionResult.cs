namespace MediaCompression.Application.Compression;

/// <summary>
/// The outcome of a successful video compression job.
/// </summary>
public record VideoCompressionResult(string OutputFilePath, long OriginalSizeBytes, long CompressedSizeBytes);
