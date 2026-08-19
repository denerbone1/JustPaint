using JustPaint.Core.Commands;
using JustPaint.Core.Events;
using JustPaint.Core.Popups;
using JustPaint.Core.Shortcuts;

namespace JustPaint.Core.Application;

public sealed class JustPaintApplication
{
    public IEventBus EventBus { get; }

    public CommandManager Commands { get; }

    public IShortcutRegistry Shortcuts { get; }

    public ShortcutManager ShortcutManager { get; }
    
    public ShortcutCommandHandler ShortcutCommandHandler { get; }
    
    public PopupSystem Popups { get; }

    public JustPaintApplication()
    {
        EventBus = new EventBus();

        Commands = new CommandManager();

        Shortcuts = new ShortcutRegistry();

        ShortcutManager = new ShortcutManager(
            EventBus,
            Shortcuts);
        
        ShortcutCommandHandler = new ShortcutCommandHandler(
            Commands,
            EventBus);
        
        Popups = new PopupSystem();
    }
}