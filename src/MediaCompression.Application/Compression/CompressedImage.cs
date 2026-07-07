namespace MediaCompression.Application.Compression;

/// <summary>
/// A compressed image loaded fully into memory, ready to be returned to a caller.
/// </summary>
public record CompressedImage(byte[] Content, string ContentType, string FileName);
