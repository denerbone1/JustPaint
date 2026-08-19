using System;
using System.Collections.Generic;
using Avalonia.Controls;
using JustPaint.Core.Popups;

namespace JustPaint.App.Popups;

public sealed class PopupHost
{
    private readonly Panel _container;
    private readonly Dictionary<string, Func<Control>> _views = new();

    public PopupHost(Panel container)
    {
        _container = container;
    }

    public void Register(
        string popupId,
        Func<Control> viewFactory)
    {
        if (string.IsNullOrWhiteSpace(popupId))
            throw new ArgumentException(
                "Popup ID cannot be empty.",
                nameof(popupId));

        if (viewFactory is null)
            throw new ArgumentNullException(nameof(viewFactory));

        if (!_views.TryAdd(popupId, viewFactory))
        {
            throw new InvalidOperationException(
                $"Popup view '{popupId}' is already registered.");
        }
    }

    public void Show(IPopup popup)
    {
        if (!_views.TryGetValue(popup.Id.Value, out var factory))
        {
            throw new InvalidOperationException(
                $"No view registered for popup '{popup.Id.Value}'.");
        }

        _container.Children.Clear();

        var view = factory();

        _container.Children.Add(view);
    }

    public void Hide()
    {
        _container.Children.Clear();
    }
}