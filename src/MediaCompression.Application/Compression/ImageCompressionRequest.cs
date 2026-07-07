using MediaCompression.Domain.Images;

namespace MediaCompression.Application.Compression;

/// <summary>
/// Describes an image compression job: where to read the source image from,
/// where to write the compressed result, and what format it is in.
/// </summary>
public record ImageCompressionRequest(string InputFilePath, string OutputFilePath, ImageFormat Format);
