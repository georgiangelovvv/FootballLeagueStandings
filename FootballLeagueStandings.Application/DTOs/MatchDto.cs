using System;

namespace FootballLeagueStandings.Application.DTOs
{
    public class MatchDto
    {
        public int Id { get; set; }

        public string HomeTeam { get; set; }
        public string AwayTeam { get; set; }

        public int HomeScore { get; set; }
        public int AwayScore { get; set; }

        public DateTime PlayedOn { get; set; }
    }
}
