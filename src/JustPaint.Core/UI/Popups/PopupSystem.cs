namespace JustPaint.Core.Popups;

public sealed class PopupSystem
{
    private readonly Dictionary<string, IPopup> _popups = new();

    public IPopup? Current { get; private set; }

    public void Register(IPopup popup)
    {
        ArgumentNullException.ThrowIfNull(popup);

        var id = popup.Id.Value;

        if (string.IsNullOrWhiteSpace(id))
            throw new InvalidOperationException(
                "Popup ID cannot be empty.");

        if (!_popups.TryAdd(id, popup))
        {
            throw new InvalidOperationException(
                $"Popup '{id}' is already registered.");
        }
    }

    public IPopup Show(
        string popupId,
        PopupContext context)
    {
        if (!_popups.TryGetValue(popupId, out var popup))
        {
            throw new InvalidOperationException(
                $"Popup '{popupId}' is not registered.");
        }

        Current?.Close();

        popup.Open(context);

        Current = popup;

        return popup;
    }

    public void Close()
    {
        if (Current is null)
            return;

        Current.Close();
        Current = null;
    }

    public bool IsOpen(string popupId)
    {
        return Current?.Id.Value == popupId;
    }
}