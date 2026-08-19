using JustPaint.Core.Commands;
using JustPaint.Core.Events;
using JustPaint.Core.Logging;

namespace JustPaint.Core.Shortcuts;

public sealed class ShortcutCommandHandler
{
    private readonly CommandManager _commandManager;
    private readonly IEventBus _eventBus;

    public ShortcutCommandHandler(
        CommandManager commandManager,
        IEventBus eventBus)
    {
        _commandManager = commandManager;
        _eventBus = eventBus;

        _eventBus.Subscribe<ShortcutTriggeredEvent>(OnShortcutTriggered);
    }

    private void OnShortcutTriggered(ShortcutTriggeredEvent @event)
    {
        Log.Info(
            $"SHORTCUT HANDLER: {@event.Shortcut.Id} -> {@event.Shortcut.CommandId}");

        _commandManager.Execute(@event.Shortcut.CommandId);
    }
}