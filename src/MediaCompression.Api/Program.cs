using MediaCompression.Application.Compression;
using MediaCompression.Application.Ffmpeg;
using MediaCompression.Domain.Images;
using MediaCompression.Domain.Videos;
using MediaCompression.Infrastructure.Compression;
using MediaCompression.Infrastructure.Configuration;
using MediaCompression.Infrastructure.Ffmpeg;
using Microsoft.AspNetCore.Http.Features;

var builder = WebApplication.CreateBuilder(args);

// Videos are much larger than images; Kestrel's default ~30 MB request body
// limit and the default 128 MB multipart form limit are both too small.
const long maxUploadSizeBytes = 500 * 1024 * 1024; // 500 MB

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = maxUploadSizeBytes;
});

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = maxUploadSizeBytes;
});

builder.Services.AddOpenApi();

builder.Services.Configure<FfmpegOptions>(builder.Configuration.GetSection(FfmpegOptions.SectionName));
builder.Services.AddSingleton<IFfmpegPathProvider, FfmpegPathProvider>();
builder.Services.AddScoped<IImageCompressor, FfmpegImageCompressor>();
builder.Services.AddScoped<IImageCompressionService, ImageCompressionService>();
builder.Services.AddScoped<IVideoCompressor, FfmpegVideoCompressor>();
builder.Services.AddScoped<IVideoCompressionService, VideoCompressionService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/api/images/compress", async (
    IFormFile file,
    IImageCompressionService compressionService,
    CancellationToken cancellationToken) =>
{
    if (file.Length == 0)
    {
        return Results.BadRequest("The uploaded file is empty.");
    }

    if (!ImageFormats.TryFromContentType(file.ContentType, out var format))
    {
        return Results.BadRequest(
            $"Unsupported content type '{file.ContentType}'. Supported types are image/jpeg, image/png, and image/webp.");
    }

    try
    {
        await using var stream = file.OpenReadStream();
        var compressed = await compressionService.CompressAsync(stream, format, cancellationToken);

        return Results.File(compressed.Content, compressed.ContentType, compressed.FileName);
    }
    catch (Exception ex)
    {
        return Results.Problem(
            title: "Image compression failed.",
            detail: ex.Message,
            statusCode: StatusCodes.Status500InternalServerError);
    }
})
.DisableAntiforgery()
.WithName("CompressImage");

app.MapPost("/api/videos/compress", async (
    IFormFile file,
    IVideoCompressionService compressionService,
    CancellationToken cancellationToken) =>
{
    if (file.Length == 0)
    {
        return Results.BadRequest("The uploaded file is empty.");
    }

    if (!VideoFormats.TryFromContentType(file.ContentType, out var format))
    {
        return Results.BadRequest(
            $"Unsupported content type '{file.ContentType}'. Supported types are video/mp4, video/quicktime, video/x-msvideo, and video/x-matroska.");
    }

    try
    {
        await using var stream = file.OpenReadStream();
        var compressed = await compressionService.CompressAsync(stream, format, cancellationToken);

        return Results.File(compressed.Content, compressed.ContentType, compressed.FileName);
    }
    catch (Exception ex)
    {
        return Results.Problem(
            title: "Video compression failed.",
            detail: ex.Message,
            statusCode: StatusCodes.Status500InternalServerError);
    }
})
.DisableAntiforgery()
.WithName("CompressVideo");

app.Run();
