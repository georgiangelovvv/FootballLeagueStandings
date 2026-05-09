namespace FootballLeagueStandings.Application.Common
{
    public class ServiceResult
    {
        public bool Success { get; }

        public string Error { get; }

        private ServiceResult(bool success, string error)
        {
            Success = success;
            Error = error;
        }

        public static ServiceResult Ok()
            => new ServiceResult(true, null);

        public static ServiceResult Fail(string error)
            => new ServiceResult(false, error);
    }
}
