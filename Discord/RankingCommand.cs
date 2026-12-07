using Discord;
using Discord.Interactions;
using TFTBotDiscord.Services;

namespace TFTBotDiscord.Discord.Commands;

public class RankingCommand : InteractionModuleBase<SocketInteractionContext>
{
    private readonly RankingService _rankingService;

    public RankingCommand(RankingService rankingService)
    {
        _rankingService = rankingService;
    }

    [SlashCommand("ranking", "Wyświetla aktualny ranking TFT", runMode: RunMode.Async)]
    public async Task RankingAsync()
    {
        await DeferAsync();

        var players = await _rankingService.GetRankingAsync();

        var embed = new EmbedBuilder()
            .WithTitle("🏆 TFT Ranking")
            .WithDescription("Aktualny ranking graczy")
            .WithColor(Color.Gold)
            .WithCurrentTimestamp();

        if (players.Count == 0)
        {
            embed.WithDescription("Nie udało się pobrać żadnego gracza.");
        }
        else
        {
            for (int i = 0; i < players.Count; i++)
            {
                var player = players[i];

                embed.AddField(
                    $"{i + 1}. {player.GameName}#{player.TagLine}",
                    $"**{player.Tier} {player.Rank}** — {player.LeaguePoints} LP\n" +
                    $"Bilans: {player.Wins}W / {player.Losses}L",
                    false);
            }
        }

        await FollowupAsync(embed: embed.Build());
    }
}