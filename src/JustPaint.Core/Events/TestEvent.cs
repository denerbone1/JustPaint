namespace JustPaint.Core.Events;

public readonly record struct TestEvent(string Message) : IEvent;