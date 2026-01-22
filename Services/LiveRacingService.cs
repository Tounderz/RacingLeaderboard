using Microsoft.AspNetCore.SignalR;
using RacingLeaderboard.Hubs;

namespace RacingLeaderboard.Services;

public class LiveRacingService(IHubContext<LeaderboardHub> hubContext, MockDataService mockData)
{
    private readonly CancellationTokenSource _cts = new();

    public async Task StartAsync()
    {
        _ = Task.Run(async () => {
            while (!_cts.Token.IsCancellationRequested)
            {
                try {
                    var racer = mockData.GenerateLiveRacer();
                    await hubContext.Clients.All.SendAsync("UserUpdated", racer);
                    await Task.Delay(5000, _cts.Token);
                }
                catch (Exception ex) {
                    Console.WriteLine($"❌ {ex.Message}");
                }
            }
        });
    }
}