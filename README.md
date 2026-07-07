# MediaCompressionService

A simple ASP.NET Core Web API (.NET 10) that compresses images and videos using FFmpeg, invoked directly via `System.Diagnostics.Process` (no wrapper libraries).

## Architecture

Clean architecture with four projects, one-way dependency flow: `Api → Infrastructure → Application → Domain`.

| Project | Responsibility |
|---|---|
| `MediaCompression.Domain` | Core concepts with no external dependencies: `ImageFormat`, `VideoFormat`, and their MIME-type/extension mappings. |
| `MediaCompression.Application` | Contracts and use-case orchestration: `IImageCompressor`/`IVideoCompressor` interfaces, `ImageCompressionService`/`VideoCompressionService` (temp-file lifecycle, cleanup). |
| `MediaCompression.Infrastructure` | Concrete implementations: `FfmpegImageCompressor`/`FfmpegVideoCompressor` invoke `ffmpeg.exe` as an external process; `FfmpegPathProvider` resolves the executable path from configuration. |
| `MediaCompression.Api` | ASP.NET Core minimal API endpoints, DI composition, configuration. |

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- FFmpeg binaries (**not included in this repo** — see below)

### Setting up FFmpeg

The FFmpeg executables are excluded from git (each is 200+ MB, over GitHub's 100 MB file limit). Download a Windows build (e.g. from [gyan.dev](https://www.gyan.dev/ffmpeg/builds/) or the [official FFmpeg site](https://ffmpeg.org/download.html)) and place the executables here:

```
MediaCompressionService/
└── ffmpeg/
    └── bin/
        ├── ffmpeg.exe
        └── ffprobe.exe
```

The paths are configured in [`src/MediaCompression.Api/appsettings.json`](src/MediaCompression.Api/appsettings.json) under the `Ffmpeg` section, resolved relative to the Api project's content root. If you place FFmpeg somewhere else, update that section accordingly.

## Running

```bash
cd src/MediaCompression.Api
dotnet run
```

The API listens on `http://localhost:5155` (see `Properties/launchSettings.json`; use `dotnet run --launch-profile https` for `https://localhost:7058`).

If the FFmpeg paths are misconfigured or the executables are missing, the app fails fast at startup with a clear error instead of failing on the first request.

## API

### `POST /api/images/compress`

Accepts `multipart/form-data` with a `file` field. Supported input types: `image/jpeg`, `image/png`, `image/webp`. Returns the compressed image with a matching content type.

### `POST /api/videos/compress`

Accepts `multipart/form-data` with a `file` field. Supported input types: `video/mp4`, `video/quicktime`, `video/x-msvideo`, `video/x-matroska`. Always transcodes to H.264/AAC in an MP4 container. Returns `video/mp4`.

Both endpoints:
- Reject empty uploads and unsupported content types with `400 Bad Request`.
- Save the upload to a temporary directory, compress it, and delete the temporary directory afterwards regardless of outcome.
- Return `500` with a problem-details body if FFmpeg fails.

### Testing with Postman

1. Method `POST`, URL `http://localhost:5155/api/images/compress` (or `/api/videos/compress`).
2. Body → `form-data` → key `file`, type **File**, pick an image/video.
3. Send. Don't set a `Content-Type` header manually — Postman sets the multipart boundary automatically.

## Notes

- Video uploads are capped at 500 MB (`Program.cs` configures Kestrel's `MaxRequestBodySize` and `FormOptions.MultipartBodyLengthLimit`); adjust if needed.
- Compression runs synchronously within the request — large videos will make the client wait for the full encode.
