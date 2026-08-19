namespace JustPaint.Core.Input;

public readonly record struct PointerInput(
    float X,
    float Y,
    PointerButton Button,
    float Pressure);