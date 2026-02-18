using System;
using System.Threading.Tasks;

namespace FullPos.Services.CartState
{
    public class CartStateService
    {
        public int CartQuantity { get; private set; } = 0;

        public event Func<Task>? OnChange;

        public void SetQuantity(int quantity)
        {
            CartQuantity = quantity;
            _ = NotifyStateChangedAsync();
        }

        private async Task NotifyStateChangedAsync()
        {
            if (OnChange != null)
            {
                foreach (var handler in OnChange.GetInvocationList())
                {
                    try
                    {
                        await ((Func<Task>)handler)();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[CartStateService] خطأ أثناء تنفيذ OnChange: {ex.Message}");
                    }
                }
            }
        }
    }
}
