namespace JustPaint.Core.Popups;

public interface IPopupRegistry
{
    void Register(IPopup popup);

    bool Unregister(PopupId id);

    bool TryGet(PopupId id, out IPopup? popup);

    bool Contains(PopupId id);
}