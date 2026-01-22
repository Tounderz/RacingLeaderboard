using RacingLeaderboard.Hubs;
using RacingLeaderboard.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options => options.AddDefaultPolicy(p =>
    p.WithOrigins("http://localhost:4200", "https://localhost:4200") 
        .AllowAnyHeader().AllowAnyMethod()
        .AllowCredentials()));

builder.Services.AddSignalR();
builder.Services.AddSingleton<MockDataService>();
builder.Services.AddSingleton<LiveRacingService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseHttpsRedirection();
}

app.UseCors();
app.UseRouting();
app.MapHub<LeaderboardHub>("/leaderboardHub");
app.MapGet("/", () => "🏎️ OK");
app.Run("https://localhost:7000");