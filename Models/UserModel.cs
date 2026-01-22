using System.Text.Json.Serialization;
using RacingLeaderboard.Models.Enums;

namespace RacingLeaderboard.Models;

public class UserModel
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ColorEnum Color { get; set; } 

    public string Name { get; set; } = "";

    public double Speed { get; set; }

    public int Time { get; set; }
}