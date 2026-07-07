namespace MediaCompression.Application.Compression;

/// <summary>
/// A compressed video loaded fully into memory, ready to be returned to a caller.
/// </summary>
public record CompressedVideo(byte[] Content, string ContentType, string FileName);
