using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Skia;
using JustPaint.Core.Document;
using JustPaint.Core.Input;
using JustPaint.Core.Logging;
using JustPaint.Rendering;
using JustPaint.Tools;

namespace JustPaint.App;

public sealed class CanvasView : Control
{
    private readonly SkiaRenderer _renderer = new();
    
    public Action? OpenBrushSettings { get; set; }

    private readonly Document _document;
    private readonly BrushTool _brush;

    public CanvasView()
    {
        _document = new Document(800, 600);
        _brush = new BrushTool(_document);

        AffectsRender<CanvasView>();

        PointerPressed += OnPointerPressed;
        PointerMoved += OnPointerMoved;
        PointerReleased += OnPointerReleased;
    }

    private void OnPointerPressed(
        object? sender,
        PointerPressedEventArgs e)
    {
        var point = e.GetPosition(this);

        if (e.GetCurrentPoint(this).Properties.PointerUpdateKind
            == PointerUpdateKind.RightButtonPressed)
        {
            OpenBrushSettings?.Invoke();
            return;
        }

        var bounds = GetDocumentBounds();

        var x = point.X - bounds.X;
        var y = point.Y - bounds.Y;

        _brush.Begin(new PointerInput(
            (float)x,
            (float)y,
            PointerButton.Left,
            1f));

        InvalidateVisual();
    }

    private void OnPointerMoved(object? sender, PointerEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        var point = e.GetPosition(this);

        if (!TryGetDocumentPoint(point, out var x, out var y))
            return;

        _brush.Move(new PointerInput(
            x,
            y,
            PointerButton.Left,
            1f));

        InvalidateVisual();
    }

    private void OnPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        var point = e.GetPosition(this);

        if (TryGetDocumentPoint(point, out var x, out var y))
        {
            _brush.End(new PointerInput(
                x,
                y,
                PointerButton.Left,
                1f));
        }
        else
        {
            _brush.End(new PointerInput(
                0,
                0,
                PointerButton.Left,
                1f));
        }

        InvalidateVisual();
    }
    
    private Rect GetDocumentBounds()
    {
        var x = (Bounds.Width - _document.Width) / 2;
        var y = (Bounds.Height - _document.Height) / 2;

        return new Rect(
            x,
            y,
            _document.Width,
            _document.Height);
    }

    private bool TryGetDocumentPoint(
        Point canvasPoint,
        out float x,
        out float y)
    {
        var documentBounds = GetDocumentBounds();

        if (!documentBounds.Contains(canvasPoint))
        {
            x = 0;
            y = 0;
            return false;
        }

        x = (float)(canvasPoint.X - documentBounds.X);
        y = (float)(canvasPoint.Y - documentBounds.Y);

        return true;
    }

    public override void Render(DrawingContext context)
    {
        var documentBounds = GetDocumentBounds();

        context.FillRectangle(
            Brushes.White,
            documentBounds);

        context.Custom(
            new CanvasDrawOperation(
                documentBounds,
                _renderer,
                _document.PixelBuffer));
    }
}