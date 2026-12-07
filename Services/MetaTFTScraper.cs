
using Microsoft.Playwright;
using System.Globalization;
using System.Text.RegularExpressions;
using TFTBotDiscord.Models;

namespace TFTBotDiscord.Services;

public class MetaTFTScraper
{
    public async Task<List<PlayerStats>> ReadPlayersAsync(
        List<string> riotIds)
    {
        var results = new List<PlayerStats>();

        using var playwright = await Playwright.CreateAsync();

        await using var browser = await playwright.Chromium.LaunchAsync(
            new BrowserTypeLaunchOptions
            {
                Headless = true
            });

        foreach (var riotId in riotIds)
        {
            try
            {
                Console.WriteLine($"[MetaTFT] Pobieram: {riotId}");

                var page = await browser.NewPageAsync();

                try
                {
                    var stats = await ReadPlayerAsync(page, riotId);
                    results.Add(stats);

                    Console.WriteLine(
                        $"[MetaTFT] {riotId}: Avg {stats.AveragePlace}");
                }
                finally
                {
                    await page.CloseAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"[MetaTFT] Błąd dla {riotId}: {ex.Message}");
            }
        }

        return results;
    }

    private async Task<PlayerStats> ReadPlayerAsync(
        IPage page, string riotId)
    {
        string encodedId = riotId.Replace("#", "-");
        string url = $"https://www.metatft.com/player/eune/{encodedId}";

        await page.GotoAsync(url, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.DOMContentLoaded,
            Timeout = 60000
        });

        await page.WaitForTimeoutAsync(5000);

        string content = await page.Locator("body").InnerTextAsync();

        string[] lines = content
            .Split('\n', StringSplitOptions.TrimEntries)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToArray();

        int summaryIndex = Array.IndexOf(lines, "Summary");

        if (summaryIndex < 0)
            throw new Exception("Nie znaleziono sekcji Summary.");

        string summary = string.Join("\n",
            lines.Skip(summaryIndex).Take(30));

        var avg = Regex.Match(summary,
            @"(?m)^(\d+[.,]\d+)\s*\r?\nAvg Place");

        var top4 = Regex.Match(summary,
            @"(?m)^(\d+[.,]\d+)%\s*\r?\nTop 4");

        var win = Regex.Match(summary,
            @"(?m)^(\d+[.,]\d+)%\s*\r?\nWin");

        var games = Regex.Match(summary,
            @"(?m)^(\d+)\s+Games");

        if (!avg.Success || !top4.Success ||
            !win.Success || !games.Success)
        {
            throw new Exception(
                "Nie udało się odczytać wszystkich statystyk.");
        }

        return new PlayerStats
        {
            RiotId = riotId,

            AveragePlace = double.Parse(
                avg.Groups[1].Value.Replace(',', '.'),
                CultureInfo.InvariantCulture),

            Top4Rate = double.Parse(
                top4.Groups[1].Value.Replace(',', '.'),
                CultureInfo.InvariantCulture),

            FirstPlaceRate = double.Parse(
                win.Groups[1].Value.Replace(',', '.'),
                CultureInfo.InvariantCulture),

            GamesPlayed = int.Parse(games.Groups[1].Value)
        };
    }
}
