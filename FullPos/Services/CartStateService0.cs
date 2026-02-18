// FullPos/Services/CartStateService.cs

using System;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace FullPos.Services
{
    public class CartStateService
    {
        private Func<Func<Task>, Task>? _invokeAsync;

        public void SetInvokeAsync(Func<Func<Task>, Task> invokeAsync)
        {
            _invokeAsync = invokeAsync;
        }

        public int CartQuantity { get; private set; }

        public HashSet<int> AddedProductIds { get; } = new HashSet<int>();

        public event Action? OnChange;

        public void SetQuantity(int quantity)
        {
            CartQuantity = quantity;
            NotifyStateChanged();
        }

        public void IncrementQuantity(int amount = 1)
        {
            CartQuantity += amount;
            NotifyStateChanged();
        }

        public void AddProductId(int id)
        {
            AddedProductIds.Add(id);
            NotifyStateChanged();
        }

        public void RemoveProductId(int id)
        {
            AddedProductIds.Remove(id);
            NotifyStateChanged();
        }

        public void Clear()
        {
            CartQuantity = 0;
            AddedProductIds.Clear();
            NotifyStateChanged();
        }

        // تم تغيير private إلى public
        public async void NotifyStateChanged()
        {
            if (OnChange != null)
            {
                if (_invokeAsync != null)
                {
                    await _invokeAsync(async () =>
                    {
                        OnChange.Invoke();
                        await Task.CompletedTask;
                    });
                }
                else
                {
                    OnChange.Invoke();
                }
            }
        }
    }
}