using FootballLeagueStandings.Application.DTOs;
using FootballLeagueStandings.Application.Interfaces;
using FootballLeagueStandings.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace FootballLeagueStandings.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatchesController : ControllerBase
    {
        private readonly IMatchService _matchService;

        public MatchesController(IMatchService matchService) 
        {
            _matchService = matchService;
        }

        [HttpPost("generate")]
        public async Task<IActionResult> GenerateRandomMatches()
        {
            var result = await _matchService.GenerateRandomMatchesAsync();

            if (!result.Success)
            {
                return BadRequest(result.Error);
            }

            return Ok("10 random matches generated successfully.");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMatchById(int id)
        {
            var match = await _matchService.GetMatchByIdAsync(id);

            if (match == null)
            {
                return NotFound("Match not found.");
            }

            return Ok(match);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllMatches()
        {
            var matches = await _matchService.GetAllMatchesAsync();

            return Ok(matches);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddMatch(CreateMatchDto dto)
        {
            var match = new Match
            {
                HomeTeamId = dto.HomeTeamId,
                AwayTeamId = dto.AwayTeamId,
                HomeScore = dto.HomeScore,
                AwayScore = dto.AwayScore,
                PlayedOn = dto.PlayedOn
            };

            var result = await _matchService.AddMatchAsync(match);

            if (!result.Success)
            {
                return BadRequest(result.Error);
            }

            return Ok();
        }

        [HttpPut("edit/{id}")]
        public async Task<IActionResult> UpdateMatch(int id, UpdateMatchDto dto)
        {
            var match = new Match
            {
                HomeScore = dto.HomeScore,
                AwayScore = dto.AwayScore,
                PlayedOn = dto.PlayedOn
            };

            var result = await _matchService.UpdateMatchAsync(id, match);

            if (!result.Success)
            {
                return BadRequest(result.Error);
            }

            return Ok();
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteMatch(int id)
        {
            var result = await _matchService.DeleteMatchAsync(id);

            if (!result.Success)
            {
                return BadRequest(result.Error);
            }

            return NoContent();
        }
    }
}
