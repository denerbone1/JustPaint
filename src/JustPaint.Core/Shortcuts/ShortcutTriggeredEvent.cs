using JustPaint.Core.Events;

namespace JustPaint.Core.Shortcuts;

public readonly record struct ShortcutTriggeredEvent(
    IShortcut Shortcut) : IEvent;