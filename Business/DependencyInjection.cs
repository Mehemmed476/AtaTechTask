using Business.Services.Abstractions;
using Business.Services.Implementations;
using Data.MsSQL;
using Microsoft.Extensions.DependencyInjection;

namespace Business;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessInjections(this IServiceCollection services)
    {
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IContractService, ContractService>();
        services.AddScoped<IPositionService, PositionService>();
        
        return services;
    }
}