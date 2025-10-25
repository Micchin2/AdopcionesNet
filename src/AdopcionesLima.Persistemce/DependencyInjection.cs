using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AdopcionesLima.Persistemce
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AdopcionesDbContext>(opt =>
            {
                opt.UseSqlServer(configuration.GetConnectionString("cadenaSQL"));
            });

            return services;
        }
    }
}