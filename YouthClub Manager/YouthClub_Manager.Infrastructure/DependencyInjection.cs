using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

using YouthClub_Manager.Application.Interfaces;
using YouthClub_Manager.Infrastructure.Data;
using YouthClub_Manager.Infrastructure.Repositories;

namespace YouthClub_Manager.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

            services.AddScoped<IClubRepository, ClubRepository>();

            return services;
        }
    }
}
