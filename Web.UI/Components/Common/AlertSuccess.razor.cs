using Microsoft.AspNetCore.Components;

namespace Web.UI.Components.Common
{
    public partial class AlertSuccess : ComponentBase
    {
        private bool _visible;
        private string _message = string.Empty;

        [Parameter] public string Title { get; set; } = "Success";

        public string Message => _message;
        public string DisplayStyle => _visible ? "display:block" : "display:none";

        public void Show(string message)
        {
            _message = message ?? string.Empty;
            _visible = true;
            _ = InvokeAsync(StateHasChanged);
        }

        public void DismissAlert()
        {
            _visible = false;
            _ = InvokeAsync(StateHasChanged);
        }
    }
}
