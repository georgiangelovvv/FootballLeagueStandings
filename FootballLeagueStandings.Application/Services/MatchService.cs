using FootballLeagueStandings.Application.Common;
using FootballLeagueStandings.Application.DTOs;
using FootballLeagueStandings.Application.Interfaces;
using FootballLeagueStandings.Domain.Entities;
using FootballLeagueStandings.Domain.Interfaces;
using FootballLeagueStandings.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FootballLeagueStandings.Application.Services
{
    public class MatchService : IMatchService
    {
        private readonly FootballDbContext _context;
        private readonly IScoringStrategy _scoringStrategy;

        private const string MatchNotFoundMessage = "Match not found.";
        private const string NegativeScoreMessage = "Score cannot be negative.";
        private const string NotEnoughTeamsMessage = "At least two teams are required to generate matches.";

        public MatchService(FootballDbContext context, IScoringStrategy scoringStrategy)
        {
            _context = context;
            _scoringStrategy = scoringStrategy;
        }

        public async Task<ServiceResult> GenerateRandomMatchesAsync()
        {
            var teams = await _context.Teams.ToListAsync();

            if (teams.Count < 2)
            {
                return ServiceResult.Fail(NotEnoughTeamsMessage);
            }

            var random = new Random();

            for (int i = 0; i < 10; i++)
            {
                var homeTeam = teams[random.Next(teams.Count)];
                Team awayTeam;

                do
                {
                    awayTeam = teams[random.Next(teams.Count)];
                }
                while (awayTeam.Id == homeTeam.Id);

                var match = new Match
                {
                    HomeTeamId = homeTeam.Id,
                    AwayTeamId = awayTeam.Id,
                    HomeScore = random.Next(0, 6),
                    AwayScore = random.Next(0, 6),
                    PlayedOn = DateTime.Now
                };

                await AddMatchAsync(match);
            }

            return ServiceResult.Ok();
        }

        public async Task<MatchDto> GetMatchByIdAsync(int id)
        {
            var match = await _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (match == null)
            {
                return null;
            }

            return new MatchDto
            {
                Id = match.Id,

                HomeTeam = match.HomeTeam.Name,
                AwayTeam = match.AwayTeam.Name,

                HomeScore = match.HomeScore,
                AwayScore = match.AwayScore,

                PlayedOn = match.PlayedOn
            };
        }

        public async Task<List<MatchDto>> GetAllMatchesAsync()
        {
            return await _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .OrderByDescending(m => m.PlayedOn)
                .Select(m => new MatchDto
                {
                    Id = m.Id,

                    HomeTeam = m.HomeTeam.Name,
                    AwayTeam = m.AwayTeam.Name,

                    HomeScore = m.HomeScore,
                    AwayScore = m.AwayScore,

                    PlayedOn = m.PlayedOn
                })
                .ToListAsync();
        }

        public async Task<ServiceResult> AddMatchAsync(Match match)
        {
            if (match.HomeTeamId == match.AwayTeamId)
            {
                return ServiceResult.Fail("Home team and away team cannot be the same.");
            }

            if (match.HomeScore < 0 || match.AwayScore < 0)
            {
                return ServiceResult.Fail(NegativeScoreMessage);
            }

            var home = await _context.Teams.FindAsync(match.HomeTeamId);
            var away = await _context.Teams.FindAsync(match.AwayTeamId);

            if (home == null || away == null)
            {
                return ServiceResult.Fail($"{(home == null ? "Home" : "Away")} team not found");
            }

            home.PlayedMatches++;
            away.PlayedMatches++;

            home.GoalsScored += match.HomeScore;
            home.GoalsConceded += match.AwayScore;

            away.GoalsScored += match.AwayScore;
            away.GoalsConceded += match.HomeScore;

            _scoringStrategy.Apply(home, away, match);

            await _context.Matches.AddAsync(match);
            await _context.SaveChangesAsync();

            return ServiceResult.Ok();
        }

        public async Task<ServiceResult> UpdateMatchAsync(int id, Match updatedMatch)
        {
            if (updatedMatch.HomeScore < 0 || updatedMatch.AwayScore < 0)
            {
                return ServiceResult.Fail(NegativeScoreMessage);
            }

            var match = await _context.Matches.FindAsync(id);

            if (match == null)
            {
                return ServiceResult.Fail(MatchNotFoundMessage);
            }

            match.HomeScore = updatedMatch.HomeScore;
            match.AwayScore = updatedMatch.AwayScore;
            match.PlayedOn = updatedMatch.PlayedOn;

            await RecalculateTeamStatisticsAsync();

            await _context.SaveChangesAsync();

            return ServiceResult.Ok();
        }

        public async Task<ServiceResult> DeleteMatchAsync(int id)
        {
            var match = await _context.Matches.FindAsync(id);

            if (match == null)
            {
                return ServiceResult.Fail(MatchNotFoundMessage);
            }

            _context.Matches.Remove(match);

            await _context.SaveChangesAsync();

            await RecalculateTeamStatisticsAsync();

            await _context.SaveChangesAsync();

            return ServiceResult.Ok();
        }

        private async Task RecalculateTeamStatisticsAsync()
        {
            var teams = await _context.Teams.ToListAsync();

            foreach (var team in teams)
            {
                team.Points = 0;
                team.PlayedMatches = 0;
                team.Wins = 0;
                team.Draws = 0;
                team.Losses = 0;
                team.GoalsScored = 0;
                team.GoalsConceded = 0;
            }

            var matches = await _context.Matches.ToListAsync();

            foreach (var match in matches)
            {
                var home = teams.First(t => t.Id == match.HomeTeamId);
                var away = teams.First(t => t.Id == match.AwayTeamId);

                home.PlayedMatches++;
                away.PlayedMatches++;

                home.GoalsScored += match.HomeScore;
                home.GoalsConceded += match.AwayScore;

                away.GoalsScored += match.AwayScore;
                away.GoalsConceded += match.HomeScore;

                _scoringStrategy.Apply(home, away, match);
            }
        }
    }
}
