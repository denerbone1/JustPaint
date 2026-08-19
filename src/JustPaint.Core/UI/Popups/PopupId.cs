namespace JustPaint.Core.Popups;

public readonly record struct PopupId
{
    public string Value { get; }

    public PopupId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(
                "Popup id cannot be null or empty.",
                nameof(value));

        Value = value;
    }

    public override string ToString()
    {
        return Value;
    }

    public static implicit operator PopupId(string value)
    {
        return new PopupId(value);
    }

    public static implicit operator string(PopupId id)
    {
        return id.Value;
    }
}