using System;

namespace FootballLeagueStandings.Application.DTOs
{
    public class UpdateMatchDto
    {
        public int HomeScore { get; set; }
        public int AwayScore { get; set; }

        public DateTime PlayedOn { get; set; }
    }
}
