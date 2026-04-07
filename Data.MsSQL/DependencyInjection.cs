using Data.MsSQL.Contexts;
using Data.MsSQL.Repositories.Abstractions;
using Data.MsSQL.Repositories.Implementations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Data.MsSQL;

public static class DependencyInjection
{
    public static IServiceCollection AddDataInjections(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(opt =>
            opt.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IPositionRepository, PositionRepository>();
        services.AddScoped<IContractRepository, ContractRepository>();
        
        return services;
    }
}