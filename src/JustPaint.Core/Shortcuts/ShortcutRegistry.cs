namespace JustPaint.Core.Shortcuts;

public sealed class ShortcutRegistry : IShortcutRegistry
{
    private readonly Dictionary<string, IShortcut> _shortcuts = new();

    public void Register(IShortcut shortcut)
    {
        if (!_shortcuts.TryAdd(shortcut.Id, shortcut))
        {
            throw new InvalidOperationException(
                $"Shortcut '{shortcut.Id}' is already registered.");
        }
    }

    public bool Unregister(string id)
    {
        return _shortcuts.Remove(id);
    }

    public bool Contains(string id)
    {
        return _shortcuts.ContainsKey(id);
    }

    public IShortcut Get(string id)
    {
        if (!_shortcuts.TryGetValue(id, out var shortcut))
        {
            throw new KeyNotFoundException(
                $"Shortcut '{id}' is not registered.");
        }

        return shortcut;
    }
    
    public IEnumerable<IShortcut> GetAll()
    {
        return _shortcuts.Values;
    }
}
