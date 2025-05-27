using Microsoft.AspNetCore.SignalR;

namespace JobPortal.Hubs
{
    public class JobHub : Hub<IJobClient>
    {
        public override async Task OnConnectedAsync()
        {
            var user = Context.User;

            if (user?.Identity?.IsAuthenticated == true)
            {
                var categoryClaim = user.Claims.FirstOrDefault(c => c.Type == "Category");

                if (categoryClaim != null)
                {
                    var category = categoryClaim.Value;
                    await Groups.AddToGroupAsync(Context.ConnectionId, category);
                }
            }

            await base.OnConnectedAsync();
        }
    }
}
