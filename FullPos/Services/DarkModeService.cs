namespace FullPos.Services
{
    using Microsoft.JSInterop;
    using System.Threading.Tasks;

    public class DarkModeService
    {
        private readonly IJSRuntime _jsRuntime;

        public bool IsDarkMode { get; private set; } = false;
        public event Action? OnChange;

        public DarkModeService(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public async Task InitializeAsync()
        {
            var mode = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "isDarkMode");
            if (!string.IsNullOrEmpty(mode))
                IsDarkMode = mode == "true";
        }

        public async Task ToggleDarkMode()
        {
            IsDarkMode = !IsDarkMode;
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "isDarkMode", IsDarkMode.ToString().ToLower());
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }

}
