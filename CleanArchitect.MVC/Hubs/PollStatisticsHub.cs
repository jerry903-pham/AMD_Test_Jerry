using Microsoft.AspNetCore.SignalR;

namespace CleanArchitect.MVC.Hubs
{
    public class PollStatisticsHub : Hub
    {
        public async Task JoinPollStatisticsGroup(string pollId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"pollstats-{pollId}");
        }

        public async Task LeavePollStatisticsGroup(string pollId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"pollstats-{pollId}");
        }
    }
}
