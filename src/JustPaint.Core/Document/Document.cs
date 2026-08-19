namespace JustPaint.Core.Document;

public class Document
{
    public int Width { get; }
    public int Height { get; }
    public PixelBuffer PixelBuffer { get; }

    public Document(int width, int height)
    {
        Width = width;
        Height = height;
        PixelBuffer = new PixelBuffer(width, height);
    }
}