using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using JustPaint.App.Application;
using JustPaint.App.Input;
using JustPaint.App.Popups;
using JustPaint.Core.Application;
using JustPaint.Core.Logging;

namespace JustPaint.App;

public partial class MainWindow : Window
{
    private readonly ApplicationBootstrap _bootstrap;
    private readonly JustPaintApplication _application;

    private readonly PopupHost _popupHost;

    public MainWindow()
    {
        InitializeComponent();

        _bootstrap = new ApplicationBootstrap();
        _bootstrap.Initialize();

        _application = _bootstrap.Application;

        _popupHost = new PopupHost(PopupLayer);

        _popupHost.Register(
            "brush.settings",
            () => new Popups.Views.BrushSettingsPopupView());

        AddHandler(
            KeyDownEvent,
            OnKeyDown,
            RoutingStrategies.Tunnel);

        AddHandler(
            KeyUpEvent,
            OnKeyUp,
            RoutingStrategies.Tunnel);

        Log.Info("JustPaint started");
    }

    private void OnKeyDown(
        object? sender,
        KeyEventArgs e)
    {
        Log.Info($"KEY DOWN: {e.Key}");

        if (!AvaloniaShortcutMapper.TryMapKey(
                e.Key,
                out var key))
            return;

        var modifiers =
            AvaloniaShortcutMapper.GetModifiers(
                e.KeyModifiers);

        _application.ShortcutManager.ProcessKeyDown(
            key,
            modifiers);

        e.Handled = true;
    }

    private void OnKeyUp(
        object? sender,
        KeyEventArgs e)
    {
        if (!AvaloniaShortcutMapper.TryMapKey(
                e.Key,
                out var key))
            return;

        var modifiers =
            AvaloniaShortcutMapper.GetModifiers(
                e.KeyModifiers);

        _application.ShortcutManager.ProcessKeyUp(
            key,
            modifiers);

        e.Handled = true;
    }
}