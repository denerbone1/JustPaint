using Avalonia.Input;
using JustPaint.Core.Shortcuts;

namespace JustPaint.App.Input;

public static class AvaloniaShortcutMapper
{
    public static bool TryMapKey(
        Key key,
        out ShortcutKey shortcutKey)
    {
        shortcutKey = key switch
        {
            Key.A => ShortcutKey.A,
            Key.B => ShortcutKey.B,
            Key.C => ShortcutKey.C,
            Key.D => ShortcutKey.D,
            Key.E => ShortcutKey.E,
            Key.F => ShortcutKey.F,
            Key.G => ShortcutKey.G,
            Key.H => ShortcutKey.H,
            Key.I => ShortcutKey.I,
            Key.J => ShortcutKey.J,
            Key.K => ShortcutKey.K,
            Key.L => ShortcutKey.L,
            Key.M => ShortcutKey.M,
            Key.N => ShortcutKey.N,
            Key.O => ShortcutKey.O,
            Key.P => ShortcutKey.P,
            Key.Q => ShortcutKey.Q,
            Key.R => ShortcutKey.R,
            Key.S => ShortcutKey.S,
            Key.T => ShortcutKey.T,
            Key.U => ShortcutKey.U,
            Key.V => ShortcutKey.V,
            Key.W => ShortcutKey.W,
            Key.X => ShortcutKey.X,
            Key.Y => ShortcutKey.Y,
            Key.Z => ShortcutKey.Z,

            Key.Escape => ShortcutKey.Escape,
            Key.Enter => ShortcutKey.Enter,
            Key.Tab => ShortcutKey.Tab,
            Key.Back => ShortcutKey.Backspace,
            Key.Delete => ShortcutKey.Delete,
            Key.Space => ShortcutKey.Space,

            Key.F1 => ShortcutKey.F1,
            Key.F2 => ShortcutKey.F2,
            Key.F3 => ShortcutKey.F3,
            Key.F4 => ShortcutKey.F4,
            Key.F5 => ShortcutKey.F5,
            Key.F6 => ShortcutKey.F6,
            Key.F7 => ShortcutKey.F7,
            Key.F8 => ShortcutKey.F8,
            Key.F9 => ShortcutKey.F9,
            Key.F10 => ShortcutKey.F10,
            Key.F11 => ShortcutKey.F11,
            Key.F12 => ShortcutKey.F12,

            _ => default
        };

        return key switch
        {
            >= Key.A and <= Key.Z => true,

            Key.Escape or
            Key.Enter or
            Key.Tab or
            Key.Back or
            Key.Delete or
            Key.Space => true,

            >= Key.F1 and <= Key.F12 => true,

            _ => false
        };
    }

    public static ShortcutModifiers GetModifiers(KeyModifiers modifiers)
    {
        var result = ShortcutModifiers.None;

        if ((modifiers & KeyModifiers.Control) != 0)
            result |= ShortcutModifiers.Ctrl;

        if ((modifiers & KeyModifiers.Shift) != 0)
            result |= ShortcutModifiers.Shift;

        if ((modifiers & KeyModifiers.Alt) != 0)
            result |= ShortcutModifiers.Alt;

        if ((modifiers & KeyModifiers.Meta) != 0)
            result |= ShortcutModifiers.Meta;

        return result;
    }
}