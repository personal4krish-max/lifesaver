using Microsoft.AspNetCore.SignalR;

namespace LifeSaver.Hubs
{
    public class NotificationHub : Hub
    {
        // Called by client on connect to join their role group
        public async Task JoinGroup(string role)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, role.ToLower());
        }

        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();
        }
    }
}
