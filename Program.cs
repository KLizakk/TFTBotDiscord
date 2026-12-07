using Discord;
using Discord.Interactions;
using Discord.WebSocket;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TFTBotDiscord.Configuration;
using TFTBotDiscord.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration.AddUserSecrets(
    "59e98715-c145-458b-9e0a-1440dd71b264");

builder.Services.Configure<RiotSettings>(
    builder.Configuration.GetSection("Riot"));

builder.Services.Configure<PlayerSettings>(
    builder.Configuration.GetSection("Players"));

builder.Services.AddHttpClient<RiotApiService>();
builder.Services.AddTransient<RankingService>();
builder.Services.AddTransient<MetaTFTScraper>();
builder.Services.AddSingleton<DiscordSocketClient>(_ =>
    new DiscordSocketClient(
        new DiscordSocketConfig
        {
            GatewayIntents = GatewayIntents.Guilds
        }));

builder.Services.AddSingleton<InteractionService>(provider =>
    new InteractionService(
        provider.GetRequiredService<DiscordSocketClient>().Rest));

builder.Services.AddSingleton<DiscordBotService>();

using var host = builder.Build();

var discordBot = host.Services.GetRequiredService<DiscordBotService>();

await discordBot.StartAsync();

var lifetime = host.Services.GetRequiredService<IHostApplicationLifetime>();

try
{
    await Task.Delay(Timeout.Infinite, lifetime.ApplicationStopping);
}
catch (OperationCanceledException)
{
    // Normalne zamknięcie aplikacji.
}

await discordBot.StopAsync();

