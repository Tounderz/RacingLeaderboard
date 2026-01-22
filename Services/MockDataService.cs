using Bogus;
using RacingLeaderboard.Models;
using RacingLeaderboard.Models.Enums;

namespace RacingLeaderboard.Services;

public class MockDataService
{
    public UserModel GenerateLiveRacer()
    {
        var random = new Random();
        return new UserModel
        {
            Name = $"🏎️ LIVE гонщик {random.Next(1000, 9999)}",
            Time = 80000 + random.Next(15000),
            Speed = 190 + random.NextDouble() * 40,
            Color = (ColorEnum)random.Next(0, 3)
        };
    }
}