using JustPaint.Core;
using SkiaSharp;

namespace JustPaint.Rendering;

public sealed class SkiaRenderer
{
    public void Render(PixelBuffer buffer, SKCanvas canvas)
    {
        var imageInfo = new SKImageInfo(
            buffer.Width,
            buffer.Height,
            SKColorType.Rgba8888,
            SKAlphaType.Unpremul);

        using var image = SKImage.FromPixelCopy(
            imageInfo,
            buffer.Data.ToArray(),
            imageInfo.RowBytes);

        canvas.DrawImage(
            image,
            0,
            0,
            new SKSamplingOptions(SKFilterMode.Nearest));
    }
}