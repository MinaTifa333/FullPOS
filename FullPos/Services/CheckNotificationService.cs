using System;

namespace FullPos.Services
{
    public class CheckNotificationService
    {
        public event Action<DueCheckNotification>? OnDueCheck;

        public void NotifyDueCheck(DueCheckNotification notification)
        {
            OnDueCheck?.Invoke(notification);
        }
    }

    public class DueCheckNotification
    {
        public int DueChecksCount { get; set; }
        public decimal DueChecksTotal { get; set; }
        public DateTime AlertDate { get; set; } = DateTime.Now;

        public string DisplayDate => AlertDate.ToString("yyyy/MM/dd HH:mm");
        public string Summary => $"شيكات مستحقة ({DueChecksCount})";
        public string Detail => $"إجمالي المبلغ: {DueChecksTotal:N2} ج.م";
    }
}