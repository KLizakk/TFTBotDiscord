using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Runtime;
using System.Text;
using TFTBotDiscord.Configuration;
using TFTBotDiscord.Models;

namespace TFTBotDiscord.Services;

public class RiotApiService
{
    private readonly HttpClient _httpClient;
    private readonly RiotSettings _settings;

    public RiotApiService(
        HttpClient httpClient,
        IOptions<RiotSettings> settings)
    {
        _httpClient = httpClient;
        _settings = settings.Value;

        _httpClient.DefaultRequestHeaders.Add(
            "X-Riot-Token",
            _settings.ApiKey);
    }

    public async Task<TftPlayer?> GetPlayerAsync(
        PlayerIdentity identity,
        CancellationToken cancellationToken = default)
    {
        var url =
            $"https://{_settings.PlatformRoute}.api.riotgames.com/tft/league/v1/by-puuid/{Uri.EscapeDataString(identity.Puuid)}";

        var entries = await _httpClient.GetFromJsonAsync<List<TftLeagueEntry>>(
            url,
            cancellationToken);

        var entry = entries?.FirstOrDefault(
            x => x.QueueType == "RANKED_TFT");

        if (entry is null)
            return null;

        return new TftPlayer
        {
            GameName = identity.GameName,
            TagLine = identity.TagLine,
            Tier = entry.Tier,
            Rank = entry.Rank,
            LeaguePoints = entry.LeaguePoints,
            Wins = entry.Wins,
            Losses = entry.Losses
        };
    }
}