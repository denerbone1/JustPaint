namespace JustPaint.Core;

public sealed class PixelBuffer
{
    public int Width { get; }
    public int Height { get; }

    public ReadOnlySpan<byte> Data => _data;

    private readonly byte[] _data;

    public PixelBuffer(int width, int height)
    {
        if (width <= 0)
            throw new ArgumentOutOfRangeException(nameof(width));

        if (height <= 0)
            throw new ArgumentOutOfRangeException(nameof(height));

        Width = width;
        Height = height;

        _data = new byte[width * height * 4];
    }

    public void SetPixel(int x, int y, byte r, byte g, byte b, byte a)
    {
        ValidateCoordinates(x, y);

        int index = (y * Width + x) * 4;

        _data[index] = r;
        _data[index + 1] = g;
        _data[index + 2] = b;
        _data[index + 3] = a;
    }

    public void GetPixel(
        int x,
        int y,
        out byte r,
        out byte g,
        out byte b,
        out byte a)
    {
        ValidateCoordinates(x, y);

        int index = (y * Width + x) * 4;

        r = _data[index];
        g = _data[index + 1];
        b = _data[index + 2];
        a = _data[index + 3];
    }

    private void ValidateCoordinates(int x, int y)
    {
        if (x < 0 || x >= Width)
            throw new ArgumentOutOfRangeException(nameof(x));

        if (y < 0 || y >= Height)
            throw new ArgumentOutOfRangeException(nameof(y));
    }
}