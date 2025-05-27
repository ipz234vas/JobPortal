using Microsoft.AspNetCore.SignalR;

namespace JobPortal.Hubs
{
    public class PortalHub : Hub
    {
        public async Task SendNewJobPosted(string job)
        {
            await Clients.All.SendAsync("ReceiveMessage", job);
        }
    }

}
