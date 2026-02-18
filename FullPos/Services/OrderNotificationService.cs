namespace FullPos.Services
{
    using Radzen;

    public class OrderNotificationService
    {
        public event Action<NewOrderNotification>? OnNewOrder;

        public void NotifyNewOrder(int orderId, string customerName, decimal total, string date)
        {
            OnNewOrder?.Invoke(new NewOrderNotification
            {
                OrderId = orderId,
                CustomerName = customerName,
                Total = total,
                Date = date
            });
        }
    }

    public class NewOrderNotification
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; } = "";
        public decimal Total { get; set; }
        public string Date { get; set; } = "";
    }
}
