namespace JustPaint.Core.Popups;

public interface IPopup
{
    PopupId Id { get; }

    string Title { get; }

    bool IsOpen { get; }

    void Open(PopupContext context);

    void Close();
}