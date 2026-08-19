using JustPaint.Core.Events;
using JustPaint.Core.Logging;

namespace JustPaint.Core.Shortcuts;

public sealed class ShortcutManager
{
    private readonly IEventBus _eventBus;
    private readonly IShortcutRegistry _registry;
    private readonly HashSet<string> _activeShortcuts = [];

    public ShortcutManager(
        IEventBus eventBus,
        IShortcutRegistry registry)
    {
        _eventBus = eventBus;
        _registry = registry;
    }

    public bool ProcessKeyDown(
        ShortcutKey key,
        ShortcutModifiers modifiers)
    {
        Log.Info($"PROCESS SHORTCUT: {key} + {modifiers}");

        foreach (var shortcut in _registry.GetAll())
        {
            Log.Info(
                $"CHECK: {shortcut.Id} = {shortcut.Key} + {shortcut.Modifiers}");

            if (shortcut.Key != key)
                continue;

            if (shortcut.Modifiers != modifiers)
                continue;

            Log.Info($"MATCH: {shortcut.Id}");

            if (!_activeShortcuts.Add(shortcut.Id))
            {
                Log.Info($"ALREADY ACTIVE: {shortcut.Id}");
                return false;
            }

            Log.Info($"PUBLISH: {shortcut.Id}");

            _eventBus.Publish(
                new ShortcutTriggeredEvent(shortcut));

            return true;
        }

        Log.Info("NO MATCH");

        return false;
    }

    public bool ProcessKeyUp(
        ShortcutKey key,
        ShortcutModifiers modifiers)
    {
        foreach (var shortcut in _registry.GetAll())
        {
            if (shortcut.Key != key)
                continue;

            if (shortcut.Modifiers != modifiers)
                continue;

            return _activeShortcuts.Remove(shortcut.Id);
        }

        return false;
    }
}