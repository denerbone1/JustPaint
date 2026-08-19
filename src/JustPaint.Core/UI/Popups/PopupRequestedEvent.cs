using JustPaint.Core.Events;

namespace JustPaint.Core.Popups;

public sealed class PopupRequestedEvent : IEvent
{
    public PopupId Id { get; }

    public PopupContext Context { get; }

    public PopupRequestedEvent(
        PopupId id,
        PopupContext context)
    {
        Id = id;
        Context = context;
    }
}