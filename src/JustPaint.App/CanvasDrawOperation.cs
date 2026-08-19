using Avalonia;
using Avalonia.Media;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using JustPaint.Core;
using JustPaint.Rendering;
using SkiaSharp;

namespace JustPaint.App;

public sealed class CanvasDrawOperation : ICustomDrawOperation
{
    private readonly SkiaRenderer _renderer;
    private readonly PixelBuffer _buffer;

    public CanvasDrawOperation(
        Rect bounds,
        SkiaRenderer renderer,
        PixelBuffer buffer)
    {
        Bounds = bounds;
        _renderer = renderer;
        _buffer = buffer;
    }

    public Rect Bounds { get; }

    public void Render(ImmediateDrawingContext context)
    {
        var feature = context.TryGetFeature<ISkiaSharpApiLeaseFeature>();

        if (feature is null)
            return;

        using var lease = feature.Lease();

        var canvas = lease.SkCanvas;

        canvas.Save();

        canvas.Translate(
            (float)Bounds.X,
            (float)Bounds.Y);

        _renderer.Render(_buffer, canvas);

        canvas.Restore();
    }

    public bool HitTest(Point p)
    {
        return Bounds.Contains(p);
    }

    public bool Equals(ICustomDrawOperation? other)
    {
        return ReferenceEquals(this, other);
    }

    public void Dispose()
    {
    }
}