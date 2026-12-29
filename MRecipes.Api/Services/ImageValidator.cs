namespace MRecipes.Api.Services;

public static class ImageValidator
{
    private const int HeaderLength = 12;

    /// <summary>
    /// Checks the first bytes of the file, because the file name and content type can be faked.
    /// </summary>
    public static async Task<bool> IsImageAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var header = new byte[HeaderLength];

        await using var stream = file.OpenReadStream();
        var length = await stream.ReadAtLeastAsync(header, HeaderLength, throwOnEndOfStream: false, cancellationToken);

        return length == HeaderLength && HasImageSignature(header);
    }

    private static bool HasImageSignature(ReadOnlySpan<byte> header)
    {
        var isJpeg = header.StartsWith(new byte[] { 0xFF, 0xD8, 0xFF });
        var isPng = header.StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A });
        var isGif = header.StartsWith("GIF87a"u8) || header.StartsWith("GIF89a"u8);
        var isWebP = header.StartsWith("RIFF"u8) && header[8..].StartsWith("WEBP"u8);

        return isJpeg || isPng || isGif || isWebP;
    }
}
