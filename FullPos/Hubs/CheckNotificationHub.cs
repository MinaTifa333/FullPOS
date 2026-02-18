using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace FullPos.Hubs
{
    [Authorize]
    public class CheckNotificationHub : Hub
    {
        public const string HubUrl = "/checkNotificationHub";

        public async Task JoinChecksGroup()
        {
            // نضيف المستخدم إلى مجموعة "ChecksUsers" إذا كان لديه صلاحية View للشيكات
            // يمكن التحقق من الصلاحيات هنا إذا لزم، لكن الأبسط مجموعة واحدة لكل المستخدمين المصرحين
            await Groups.AddToGroupAsync(Context.ConnectionId, "ChecksUsers");
        }

        public async Task LeaveChecksGroup()
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, "ChecksUsers");
        }
    }
}