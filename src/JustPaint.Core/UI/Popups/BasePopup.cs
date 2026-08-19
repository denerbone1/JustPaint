namespace JustPaint.Core.Popups;

public abstract class BasePopup : IPopup
{
    public abstract PopupId Id { get; }

    public abstract string Title { get; }

    public bool IsOpen { get; private set; }

    public void Open(PopupContext context)
    {
        if (IsOpen)
            return;

        IsOpen = true;

        OnOpen(context);
    }

    public void Close()
    {
        if (!IsOpen)
            return;

        OnClose();

        IsOpen = false;
    }

    protected virtual void OnOpen(PopupContext context)
    {
    }

    protected virtual void OnClose()
    {
    }
}