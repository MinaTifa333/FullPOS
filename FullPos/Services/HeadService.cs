namespace FullPos.Services
{
    using Microsoft.JSInterop;
    using System.Threading.Tasks;

    public class HeadService
    {
        private readonly IJSRuntime JS;

        public HeadService(IJSRuntime js)
        {
            JS = js;
        }

        public async Task UpdateTitle(string title)
        {
            await JS.InvokeVoidAsync("eval", $"document.title = '{title.Replace("'", "\\'")}';");
        }

        public async Task UpdateMeta(string name, string content)
        {
            await JS.InvokeVoidAsync("updateMetaTag", name, content);
        }

        public async Task UpdateOgProperty(string property, string content)
        {
            await JS.InvokeVoidAsync("updateMetaTag", property, content);
        }
    }
}
