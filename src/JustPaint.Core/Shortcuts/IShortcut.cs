namespace JustPaint.Core.Shortcuts;

public interface IShortcut
{
    string Id { get; }

    string CommandId { get; }

    ShortcutKey Key { get; }

    ShortcutModifiers Modifiers { get; }
}