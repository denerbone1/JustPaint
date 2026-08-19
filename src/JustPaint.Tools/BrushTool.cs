using JustPaint.Core;
using JustPaint.Core.Document;
using JustPaint.Core.Input;

namespace JustPaint.Tools;

public sealed class BrushTool
{
    private readonly Document _document;
    
    public int Size { get; set; } = 1;

    private bool _isDrawing;
    private int _lastX;
    private int _lastY;

    public BrushTool(Document document)
    {
        _document = document;
    }

    public void Begin(PointerInput input)
    {
        if (input.Button != PointerButton.Left)
            return;

        _isDrawing = true;

        int x = (int)input.X;
        int y = (int)input.Y;

        DrawPixel(x, y);

        _lastX = x;
        _lastY = y;
    }

    public void Move(PointerInput input)
    {
        if (!_isDrawing)
            return;

        int x = (int)input.X;
        int y = (int)input.Y;

        DrawLine(_lastX, _lastY, x, y);

        _lastX = x;
        _lastY = y;
    }
    
    private bool IsInsideDocument(int x, int y)
    {
        return x >= 0 &&
               y >= 0 &&
               x < _document.Width &&
               y < _document.Height;
    }

    public void End(PointerInput input)
    {
        _isDrawing = false;
    }

    private void DrawPixel(int x, int y)
    {
        int radius = Size / 2;

        for (int offsetY = -radius; offsetY <= radius; offsetY++)
        {
            for (int offsetX = -radius; offsetX <= radius; offsetX++)
            {
                int pixelX = x + offsetX;
                int pixelY = y + offsetY;

                if (!IsInsideDocument(pixelX, pixelY))
                    continue;

                _document.PixelBuffer.SetPixel(
                    pixelX,
                    pixelY,
                    0,
                    0,
                    0,
                    255);
            }
        }
    }
    
    private void DrawLine(int x0, int y0, int x1, int y1)
    {
        int dx = Math.Abs(x1 - x0);
        int dy = Math.Abs(y1 - y0);

        int sx = x0 < x1 ? 1 : -1;
        int sy = y0 < y1 ? 1 : -1;

        int error = dx - dy;

        while (true)
        {
            DrawPixel(x0, y0);

            if (x0 == x1 && y0 == y1)
                break;

            int e2 = error * 2;

            if (e2 > -dy)
            {
                error -= dy;
                x0 += sx;
            }

            if (e2 < dx)
            {
                error += dx;
                y0 += sy;
            }
        }
    }
}