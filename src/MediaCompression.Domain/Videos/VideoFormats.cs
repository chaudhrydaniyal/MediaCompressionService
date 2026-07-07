namespace MediaCompression.Domain.Videos;

/// <summary>
/// Maps between <see cref="VideoFormat"/> and the MIME content types / file
/// extensions the API accepts on upload. Output is always transcoded to H.264/MP4,
/// regardless of the input format, so there is no reverse mapping like there is
/// for images.
/// </summary>
public static class VideoFormats
{
    public static bool TryFromContentType(string? contentType, out VideoFormat format)
    {
        switch (contentType?.Trim().ToLowerInvariant())
        {
            case "video/mp4":
                format = VideoFormat.Mp4;
                return true;
            case "video/quicktime":
                format = VideoFormat.Mov;
                return true;
            case "video/x-msvideo":
            case "video/avi":
                format = VideoFormat.Avi;
                return true;
            case "video/x-matroska":
                format = VideoFormat.Mkv;
                return true;
            default:
                format = default;
                return false;
        }
    }

    public static string ToFileExtension(this VideoFormat format) => format switch
    {
        VideoFormat.Mp4 => ".mp4",
        VideoFormat.Mov => ".mov",
        VideoFormat.Avi => ".avi",
        VideoFormat.Mkv => ".mkv",
        _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Unsupported video format.")
    };
}
