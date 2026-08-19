using JustPaint.App.Commands;
using JustPaint.App.Popups;
using JustPaint.App.Shortcuts;
using JustPaint.Core.Application;
using JustPaint.Core.Logging;

namespace JustPaint.App.Application;

public sealed class ApplicationBootstrap
{
    public JustPaintApplication Application { get; }

    public ApplicationBootstrap()
    {
        Application = new JustPaintApplication();
    }

    public void Initialize()
    {
        RegisterCommands();
        RegisterShortcuts();

        Log.Info("Application initialized");
    }

    private void RegisterCommands()
    {
        Application.Commands.Register(
            new TestCommand());
    }
    
    private void RegisterPopups()
    {
        Application.Popups.Register(
            new BrushSettingsPopup());
    }

    private void RegisterShortcuts()
    {
        Application.Shortcuts.Register(
            new TestShortcut());
    }
}