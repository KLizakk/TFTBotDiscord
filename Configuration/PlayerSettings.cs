using System;
using System.Collections.Generic;
using System.Text;

namespace TFTBotDiscord.Configuration
{
    public class PlayerSettings
    {
        public List<PlayerIdentity> Players { get; set; } = [];
    }

    public class PlayerIdentity
    {
        public string GameName { get; set; } = string.Empty;
        public string TagLine { get; set; } = string.Empty;
        public string Puuid { get; set; } = string.Empty;
    }
}
