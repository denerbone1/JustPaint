namespace JustPaint.Core.Shortcuts;

[Flags]
public enum ShortcutModifiers
{
    None = 0,
    Ctrl = 1,
    Shift = 2,
    Alt = 4,
    Meta = 8
}