using Microsoft.Extensions.Options;
using TFTBotDiscord.Configuration;
using TFTBotDiscord.Models;

namespace TFTBotDiscord.Services;

public class RankingService
{
    private readonly RiotApiService _riotApi;
    private readonly PlayerSettings _settings;

    private static readonly Dictionary<string, int> TierOrder = new()
    {
        ["IRON"] = 1,
        ["BRONZE"] = 2,
        ["SILVER"] = 3,
        ["GOLD"] = 4,
        ["PLATINUM"] = 5,
        ["EMERALD"] = 6,
        ["DIAMOND"] = 7,
        ["MASTER"] = 8,
        ["GRANDMASTER"] = 9,
        ["CHALLENGER"] = 10
    };

    private static readonly Dictionary<string, int> DivisionOrder = new()
    {
        ["IV"] = 1,
        ["III"] = 2,
        ["II"] = 3,
        ["I"] = 4
    };

    public RankingService(
        RiotApiService riotApi,
        IOptions<PlayerSettings> settings)
    {
        _riotApi = riotApi;
        _settings = settings.Value;
    }

    public async Task<List<TftPlayer>> GetRankingAsync(
        CancellationToken cancellationToken = default)
    {
        var players = new List<TftPlayer>();

        foreach (var identity in _settings.Players)
        {
            try
            {
                var player = await _riotApi.GetPlayerAsync(
                    identity,
                    cancellationToken);

                if (player != null)
                    players.Add(player);
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"Błąd {identity.GameName}: {ex.Message}");
            }
        }

        return players
            .OrderByDescending(x => TierOrder.GetValueOrDefault(x.Tier, 0))
            .ThenByDescending(x => DivisionOrder.GetValueOrDefault(x.Rank, 0))
            .ThenByDescending(x => x.LeaguePoints)
            .ToList();
    }
}