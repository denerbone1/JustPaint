namespace JustPaint.Core.Popups;

public sealed class PopupRegistry : IPopupRegistry
{
    private readonly Dictionary<PopupId, IPopup> _popups = new();

    public void Register(IPopup popup)
    {
        ArgumentNullException.ThrowIfNull(popup);

        if (_popups.ContainsKey(popup.Id))
        {
            throw new InvalidOperationException(
                $"Popup '{popup.Id}' is already registered.");
        }

        _popups.Add(popup.Id, popup);
    }

    public bool Unregister(PopupId id)
    {
        return _popups.Remove(id);
    }

    public bool TryGet(
        PopupId id,
        out IPopup? popup)
    {
        return _popups.TryGetValue(id, out popup);
    }

    public bool Contains(PopupId id)
    {
        return _popups.ContainsKey(id);
    }
}