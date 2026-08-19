using Avalonia;
using Avalonia.Input;
using JustPaint.Core.Input;

namespace JustPaint.App.Input;

public static class AvaloniaPointerMapper
{
    public static PointerButton MapButton(
        PointerUpdateKind updateKind)
    {
        return updateKind switch
        {
            PointerUpdateKind.LeftButtonPressed or
                PointerUpdateKind.LeftButtonReleased
                => PointerButton.Left,

            PointerUpdateKind.RightButtonPressed or
                PointerUpdateKind.RightButtonReleased
                => PointerButton.Right,

            PointerUpdateKind.MiddleButtonPressed or
                PointerUpdateKind.MiddleButtonReleased
                => PointerButton.Middle,

            _ => PointerButton.None
        };
    }

    public static PointerInput Map(
        PointerEventArgs e,
        Visual relativeTo,
        PointerButton button = PointerButton.None)
    {
        var point = e.GetCurrentPoint(relativeTo);

        return new PointerInput(
            (float)point.Position.X,
            (float)point.Position.Y,
            button,
            (float)point.Properties.Pressure);
    }
}
