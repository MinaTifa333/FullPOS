    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.SignalR;

namespace FullPos.Hubs
{
    [Authorize] // يتطلب تسجيل دخول
    public class OrderNotificationHub : Hub
    {
        public const string HubUrl = "/orderNotificationHub";

        public async Task JoinAdminGroup()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "Admins");
        }

        public async Task LeaveAdminGroup()
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, "Admins");
        }
    }
}
