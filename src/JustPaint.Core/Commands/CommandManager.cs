namespace JustPaint.Core.Commands;

public sealed class CommandManager
{
    private readonly Dictionary<string, ICommand> _commands = new();

    public void Register(ICommand command)
    {
        if (!_commands.TryAdd(command.Id, command))
            throw new InvalidOperationException(
                $"Command '{command.Id}' is already registered.");
    }
    
    public bool Unregister(string id)
    {
        return _commands.Remove(id);
    }

    public bool Contains(string id)
    {
        return _commands.ContainsKey(id);
    }

    public ICommand Get(string id)
    {
        if (!_commands.TryGetValue(id, out var command))
            throw new KeyNotFoundException(
                $"Command '{id}' is not registered.");

        return command;
    }

    public void Execute(string id)
    {
        Get(id).Execute();
    }
}