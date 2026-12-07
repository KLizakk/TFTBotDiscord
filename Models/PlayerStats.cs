using System;
using System.Collections.Generic;
using System.Text;


namespace TFTBotDiscord.Models;

public class PlayerStats
{
    public string RiotId { get; set; } = "";

    public double AveragePlace { get; set; }

    public double Top4Rate { get; set; }

    public double FirstPlaceRate { get; set; }

    public int GamesPlayed { get; set; }
}
