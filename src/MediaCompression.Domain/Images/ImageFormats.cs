namespace MediaCompression.Domain.Images;

/// <summary>
/// Maps between <see cref="ImageFormat"/> and the MIME content types / file
/// extensions the API accepts and returns.
/// </summary>
public static class ImageFormats
{
    public static bool TryFromContentType(string? contentType, out ImageFormat format)
    {
        switch (contentType?.Trim().ToLowerInvariant())
        {
            case "image/jpeg":
            case "image/jpg":
                format = ImageFormat.Jpeg;
                return true;
            case "image/png":
                format = ImageFormat.Png;
                return true;
            case "image/webp":
                format = ImageFormat.WebP;
                return true;
            default:
                format = default;
                return false;
        }
    }

    public static string ToContentType(this ImageFormat format) => format switch
    {
        ImageFormat.Jpeg => "image/jpeg",
        ImageFormat.Png => "image/png",
        ImageFormat.WebP => "image/webp",
        _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Unsupported image format.")
    };

    public static string ToFileExtension(this ImageFormat format) => format switch
    {
        ImageFormat.Jpeg => ".jpg",
        ImageFormat.Png => ".png",
        ImageFormat.WebP => ".webp",
        _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Unsupported image format.")
    };
}
