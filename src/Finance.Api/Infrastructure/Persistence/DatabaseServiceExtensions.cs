using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Infrastructure.Persistence;

public static class DatabaseServiceExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<FinanceDbContext>(o => o.UseNpgsql(configuration.GetConnectionString("Default")));

        return services;
    }
}