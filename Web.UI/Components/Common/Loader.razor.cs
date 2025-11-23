using Microsoft.AspNetCore.Components;

namespace Web.UI.Components.Common
{
    public partial class Loader : ComponentBase
    {
        [Parameter] public bool IsLoading { get; set; }
        [Parameter] public int Size { get; set; } = 40; // px
        [Parameter] public bool Fullscreen { get; set; } = false;
        [Parameter] public string? Text { get; set; }

        // computed helpers used by markup
        protected string SizePx => $"{Size}px";
        protected int BorderWidth => Math.Max(3, Size / 8);
        protected string BorderWidthPx => $"{BorderWidth}px";
    }
}
