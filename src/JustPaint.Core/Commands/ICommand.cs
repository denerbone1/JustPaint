namespace JustPaint.Core.Commands;

public interface ICommand
{
    string Id { get; }

    void Execute();
}