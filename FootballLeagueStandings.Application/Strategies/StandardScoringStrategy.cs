using FootballLeagueStandings.Domain.Entities;
using FootballLeagueStandings.Domain.Interfaces;

namespace FootballLeagueStandings.Application.Strategies
{
    public class StandardScoringStrategy : IScoringStrategy
    {
        public void Apply(Team home, Team away, Match match)
        {
            if (match.HomeScore > match.AwayScore)
            {
                home.Wins++;
                home.Points += 3;
                away.Losses++;
            }
            else if (match.HomeScore < match.AwayScore)
            {
                away.Wins++;
                away.Points += 3;
                home.Losses++;
            }
            else
            {
                home.Draws++;
                away.Draws++;
                home.Points++;
                away.Points++;
            }
        }
    }
}
