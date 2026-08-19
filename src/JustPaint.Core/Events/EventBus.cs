namespace JustPaint.Core.Events;

public sealed class EventBus : IEventBus
{
    private readonly Dictionary<Type, List<Delegate>> _handlers = new();

    public void Subscribe<TEvent>(Action<TEvent> handler)
        where TEvent : IEvent
    {
        var type = typeof(TEvent);

        if (!_handlers.TryGetValue(type, out var handlers))
        {
            handlers = new List<Delegate>();
            _handlers[type] = handlers;
        }

        handlers.Add(handler);
    }

    public void Unsubscribe<TEvent>(Action<TEvent> handler)
        where TEvent : IEvent
    {
        var type = typeof(TEvent);

        if (!_handlers.TryGetValue(type, out var handlers))
            return;

        handlers.Remove(handler);

        if (handlers.Count == 0)
            _handlers.Remove(type);
    }

    public void Publish<TEvent>(TEvent @event)
        where TEvent : IEvent
    {
        var type = typeof(TEvent);

        if (!_handlers.TryGetValue(type, out var handlers))
            return;

        foreach (var handler in handlers.ToArray())
        {
            ((Action<TEvent>)handler)(@event);
        }
    }
}