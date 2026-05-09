namespace FootballLeagueStandings.Domain.Entities
{
    public class Team
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int Points { get; set; }
        public int PlayedMatches { get; set; }

        public int Wins { get; set; }
        public int Draws { get; set; }
        public int Losses { get; set; }

        public int GoalsScored { get; set; }
        public int GoalsConceded { get; set; }

        public int GoalDifference => GoalsScored - GoalsConceded;
    }
}
