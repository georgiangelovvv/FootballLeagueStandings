using FootballLeagueStandings.Application.DTOs;
using FootballLeagueStandings.Domain.Entities;
using FootballLeagueStandings.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace FootballLeagueStandings.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeamsController : ControllerBase
    {
        private readonly FootballDbContext _context;

        private const string TeamNameAlreadyExistsMessage = "Team with this name already exists.";

        public TeamsController(FootballDbContext context)
        {
            _context = context;
        }

        [HttpGet("ranking")]
        public async Task<IActionResult> GetRanking()
        {
            var teams = await _context.Teams
                .OrderByDescending(t => t.Points)
                .ThenByDescending(t => t.GoalsScored - t.GoalsConceded)
                .ThenByDescending(t => t.GoalsScored)
                .ToListAsync();

            var result = teams.Select((team, index) => new TeamRankingDto
            {
                RankingPosition = index + 1,

                Id = team.Id,
                Name = team.Name,

                Points = team.Points,
                PlayedMatches = team.PlayedMatches,

                Wins = team.Wins,
                Draws = team.Draws,
                Losses = team.Losses,

                GoalsScored = team.GoalsScored,
                GoalsConceded = team.GoalsConceded,

                GoalDifference = team.GoalsScored - team.GoalsConceded
            });

            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Create(CreateTeamDto dto)
        {
            var teamNameExists = await _context.Teams
                .AnyAsync(t => t.Name == dto.Name);

            if (teamNameExists)
            {
                return BadRequest(TeamNameAlreadyExistsMessage);
            }

            var team = new Team
            {
                Name = dto.Name
            };

            _context.Teams.Add(team);
            await _context.SaveChangesAsync();

            return Ok(team);
        }

        [HttpPut("edit/{id}")]
        public async Task<IActionResult> Update(int id, UpdateTeamDto dto)
        {
            var team = await _context.Teams.FindAsync(id);

            if (team == null)
            {
                return NotFound("Team not found.");
            }

            var teamNameExists = await _context.Teams
                .AnyAsync(t => t.Name == dto.Name);

            if (teamNameExists)
            {
                return BadRequest(TeamNameAlreadyExistsMessage);
            }

            team.Name = dto.Name;

            await _context.SaveChangesAsync();

            return Ok(team);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var team = await _context.Teams.FindAsync(id);

            if (team == null)
            {
                return NotFound();
            }

            var hasMatches = await _context.Matches
                .AnyAsync(m => m.HomeTeamId == id || m.AwayTeamId == id);

            if (hasMatches)
            {
                return BadRequest("Cannot delete team because it has played matches.");
            }

            _context.Teams.Remove(team);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
