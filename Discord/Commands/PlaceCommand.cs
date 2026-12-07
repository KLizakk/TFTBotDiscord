
using Discord;
using Discord.Interactions;
using Microsoft.Extensions.Options;
using TFTBotDiscord.Configuration;
using TFTBotDiscord.Services;

namespace TFTBotDiscord.Discord.Commands;

public class PlaceCommand : InteractionModuleBase<SocketInteractionContext>
{
    private readonly MetaTFTScraper _scraper;
    private readonly PlayerSettings _playerSettings;

    public PlaceCommand(
        MetaTFTScraper scraper,
        IOptions<PlayerSettings> playerSettings)
    {
        _scraper = scraper;
        _playerSettings = playerSettings.Value;
    }

    [SlashCommand("place", "Pokazuje statystyki MetaTFT pięciu graczy")]
    public async Task PlaceAsync()
    {
        await DeferAsync();

        var riotIds = _playerSettings.Players
            .Select(p => $"{p.GameName}#{p.TagLine}")
            .ToList();

        if (riotIds.Count == 0)
        {
            await FollowupAsync("Nie znaleziono graczy w konfiguracji.");
            return;
        }

        var stats = await _scraper.ReadPlayersAsync(riotIds);

        if (stats.Count == 0)
        {
            await FollowupAsync(
                "Nie udało się pobrać statystyk żadnego gracza.");
            return;
        }

        var sortedStats = stats
            .OrderBy(p => p.AveragePlace)
            .ToList();

        var embed = new EmbedBuilder()
            .WithTitle("📊 TFT – Average Placement")
            .WithColor(Color.Blue)
            .WithFooter("Źródło: MetaTFT");

        for (int i = 0; i < sortedStats.Count; i++)
        {
            var player = sortedStats[i];

            string medal = i switch
            {
                0 => "🥇",
                1 => "🥈",
                2 => "🥉",
                _ => $"{i + 1}."
            };

            embed.AddField(
                $"{medal} {player.RiotId}",
                $"**Avg Place:** {player.AveragePlace:F2}\n" +
                $"**Win Rate:** {player.FirstPlaceRate:F1}%\n" +
                $"**Top 4:** {player.Top4Rate:F1}%\n" +
                $"**Games:** {player.GamesPlayed}",
                false);
        }

        await FollowupAsync(embed: embed.Build());
    }
}
