namespace JustPaint.Core.Shortcuts;

public interface IShortcutRegistry
{
    void Register(IShortcut shortcut);

    bool Unregister(string id);

    bool Contains(string id);

    IShortcut Get(string id);

    IEnumerable<IShortcut> GetAll();
}