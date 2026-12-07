using System;
using System.Collections.Generic;
using System.Text;

namespace TFTBotDiscord.Models
{
    public class TftPlayer
    {
        public string GameName { get; set; } = string.Empty;
        public string TagLine { get; set; } = string.Empty;
        public string Tier { get; set; } = "UNRANKED";
        public string Rank { get; set; } = string.Empty;
        public int LeaguePoints { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
    }
}
