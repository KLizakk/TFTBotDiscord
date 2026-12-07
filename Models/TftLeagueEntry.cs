using System;
using System.Collections.Generic;
using System.Text;

namespace TFTBotDiscord.Models
{
    public class TftLeagueEntry
    {
        public string QueueType { get; set; } = string.Empty;
        public string Tier { get; set; } = string.Empty;
        public string Rank { get; set; } = string.Empty;
        public int LeaguePoints { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
    }
}
