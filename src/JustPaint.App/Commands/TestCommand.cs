using JustPaint.Core.Commands;
using JustPaint.Core.Logging;

namespace JustPaint.App.Commands;

public sealed class TestCommand : ICommand
{
    public string Id => "test";

    public void Execute()
    {
        Log.Info($"Test command {Id}");
    }
}