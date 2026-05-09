using FootballLeagueStandings.API.Middleware;
using FootballLeagueStandings.Application.Interfaces;
using FootballLeagueStandings.Application.Services;
using FootballLeagueStandings.Application.Strategies;
using FootballLeagueStandings.Domain.Entities;
using FootballLeagueStandings.Domain.Interfaces;
using FootballLeagueStandings.Infrastructure.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using System.Linq;

namespace FootballLeagueStandings.API
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<FootballDbContext>(options =>
                options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IMatchService, MatchService>();
            services.AddScoped<IScoringStrategy, StandardScoringStrategy>();

            services.AddControllers();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "FootballLeagueStandings.API", Version = "v1" });
            });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<FootballDbContext>();
                dbContext.Database.Migrate();

                if (!dbContext.Teams.Any())
                {
                    dbContext.Teams.AddRange(
                        new Team { Name = "Arsenal" },
                        new Team { Name = "Chelsea" },
                        new Team { Name = "Liverpool" },
                        new Team { Name = "Manchester City" },
                        new Team { Name = "Manchester United" },
                        new Team { Name = "Tottenham" },
                        new Team { Name = "Newcastle" },
                        new Team { Name = "Aston Villa" },
                        new Team { Name = "Everton" },
                        new Team { Name = "West Ham" }
                    );

                    dbContext.SaveChanges();
                }
            }

            app.UseMiddleware<ExceptionMiddleware>();

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "FootballLeagueStandings.API v1"));
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
