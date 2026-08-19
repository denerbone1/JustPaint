using JustPaint.Core.Shortcuts;

namespace JustPaint.App.Shortcuts;

public sealed class TestShortcut : IShortcut
{
    public string Id => "test-shortcut";

    public string CommandId => "test";

    public ShortcutKey Key => ShortcutKey.F12;

    public ShortcutModifiers Modifiers => ShortcutModifiers.None;
}