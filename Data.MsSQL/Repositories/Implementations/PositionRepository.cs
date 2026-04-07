using Data.MsSQL.Contexts;
using Data.MsSQL.Repositories.Abstractions;
using Domain.Models;

namespace Data.MsSQL.Repositories.Implementations;

public class PositionRepository(AppDbContext dbContext) : Repository<Position>(dbContext), IPositionRepository
{
    
}