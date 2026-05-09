using FootballLeagueStandings.Domain.Entities;

namespace FootballLeagueStandings.Domain.Interfaces
{
    public interface IScoringStrategy
    {
        void Apply(Team home, Team away, Match match);
    }
}
