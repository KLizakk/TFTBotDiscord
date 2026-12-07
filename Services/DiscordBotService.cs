using Discord;
using Discord.Interactions;
using Discord.WebSocket;
using Microsoft.Extensions.Configuration;
using System.Reflection;

namespace TFTBotDiscord.Services;

public class DiscordBotService
{
    private readonly DiscordSocketClient _client;
    private readonly InteractionService _interactionService;
    private readonly IServiceProvider _services;
    private readonly IConfiguration _configuration;

    private bool _commandsRegistered;

    public DiscordBotService(
        DiscordSocketClient client,
        InteractionService interactionService,
        IServiceProvider services,
        IConfiguration configuration)
    {
        _client = client;
        _interactionService = interactionService;
        _services = services;
        _configuration = configuration;
    }

    public async Task StartAsync()
    {
        var token = _configuration["Discord:Token"]
            ?? throw new InvalidOperationException("Brak Discord:Token.");

        _client.Log += LogAsync;
        _interactionService.Log += LogAsync;

        _client.Ready += RegisterCommandsAsync;
        _client.InteractionCreated += HandleInteractionAsync;

        await _interactionService.AddModulesAsync(
            Assembly.GetEntryAssembly()!,
            _services);

        await _client.LoginAsync(TokenType.Bot, token);
        await _client.StartAsync();

        Console.WriteLine("Uruchomiono klienta Discord.");
    }

    private async Task RegisterCommandsAsync()
    {
        if (_commandsRegistered)
            return;

        var guildIdText = _configuration["Discord:GuildId"];

        if (!ulong.TryParse(guildIdText, out var guildId))
            throw new InvalidOperationException("Nieprawidłowe Discord:GuildId.");

        var commands = await _interactionService.RegisterCommandsToGuildAsync(guildId);

        _commandsRegistered = true;

        Console.WriteLine(
            $"Zarejestrowano {commands.Count} komend na serwerze {guildId}.");
    }

    private async Task HandleInteractionAsync(SocketInteraction interaction)
    {
        var context = new SocketInteractionContext(_client, interaction);

        var result = await _interactionService.ExecuteCommandAsync(
            context,
            _services);

        if (!result.IsSuccess)
        {
            Console.WriteLine($"Błąd komendy: {result.ErrorReason}");
        }
    }

    private Task LogAsync(LogMessage message)
    {
        Console.WriteLine(message);
        return Task.CompletedTask;
    }

    public async Task StopAsync()
    {
        await _client.StopAsync();
        await _client.LogoutAsync();
    }
}