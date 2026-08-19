namespace JustPaint.Core.Shortcuts;

public sealed class Shortcut : IShortcut
{
    public string Id { get; }

    public string CommandId { get; }

    public ShortcutKey Key { get; }

    public ShortcutModifiers Modifiers { get; }

    public Shortcut(
        string id,
        string commandId,
        ShortcutKey key,
        ShortcutModifiers modifiers = ShortcutModifiers.None)
    {
        Id = id;
        CommandId = commandId;
        Key = key;
        Modifiers = modifiers;
    }
}