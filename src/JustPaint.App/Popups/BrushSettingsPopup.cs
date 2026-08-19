using JustPaint.Core.Popups;
using JustPaint.Tools;

namespace JustPaint.App.Popups;

public sealed class BrushSettingsPopup : BasePopup
{
    public const string BrushContextKey = "brush";

    public override PopupId Id => "brush.settings";

    public override string Title => "Brush Settings";

    public BrushTool Brush { get; private set; } = null!;

    protected override void OnOpen(PopupContext context)
    {
        Brush = context.Get<BrushTool>(BrushContextKey);
    }

    protected override void OnClose()
    {
        Brush = null!;
    }
}