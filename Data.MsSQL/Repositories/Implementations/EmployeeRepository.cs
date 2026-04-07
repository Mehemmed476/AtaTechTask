using Data.MsSQL.Contexts;
using Data.MsSQL.Repositories.Abstractions;
using Domain.Models;

namespace Data.MsSQL.Repositories.Implementations;

public class EmployeeRepository(AppDbContext dbContext) : Repository<Employee>(dbContext), IEmployeeRepository
{
    
}