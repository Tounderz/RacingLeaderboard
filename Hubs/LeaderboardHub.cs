using Microsoft.AspNetCore.SignalR;
using RacingLeaderboard.Services;

namespace RacingLeaderboard.Hubs;

public class LeaderboardHub(LiveRacingService liveService) : Hub
{
    public async Task StartLiveRaces()
    {
        await liveService.StartAsync();
    }
}
