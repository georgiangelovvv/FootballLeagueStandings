using FootballLeagueStandings.Application.Common;
using FootballLeagueStandings.Application.DTOs;
using FootballLeagueStandings.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FootballLeagueStandings.Application.Interfaces
{
    public interface IMatchService
    {
        Task<ServiceResult> GenerateRandomMatchesAsync();

        Task<MatchDto> GetMatchByIdAsync(int id);

        Task<List<MatchDto>> GetAllMatchesAsync();

        Task<ServiceResult> AddMatchAsync(Match match);

        Task<ServiceResult> UpdateMatchAsync(int id, Match match);

        Task<ServiceResult> DeleteMatchAsync(int id);
    }
}
