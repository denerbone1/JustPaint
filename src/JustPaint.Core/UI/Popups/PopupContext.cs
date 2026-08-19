namespace JustPaint.Core.Popups;

public sealed class PopupContext
{
    private readonly Dictionary<string, object?> _values = new();

    public void Set<T>(string key, T value)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException(
                "Context key cannot be empty.",
                nameof(key));

        _values[key] = value;
    }

    public bool TryGet<T>(string key, out T? value)
    {
        if (_values.TryGetValue(key, out var raw) &&
            raw is T typed)
        {
            value = typed;
            return true;
        }

        value = default;
        return false;
    }

    public T Get<T>(string key)
    {
        if (!TryGet<T>(key, out var value))
        {
            throw new KeyNotFoundException(
                $"Popup context does not contain value '{key}'.");
        }

        return value!;
    }
}