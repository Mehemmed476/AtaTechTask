using Data.MsSQL.Contexts;
using Data.MsSQL.QueryModels;
using Data.MsSQL.Repositories.Abstractions;
using Domain.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Data.MsSQL.Repositories.Implementations;

public class ContractRepository(AppDbContext dbContext) : Repository<Contract>(dbContext), IContractRepository
{
    private readonly AppDbContext _dbContext = dbContext;

    public async Task<List<ContractQueryModel>> GetAllContractsByProcedureAsync(Guid? employeeId = null, Guid? positionId = null)
    {
        var employeeParam = new SqlParameter("@EmployeeId", employeeId ?? (object)DBNull.Value);
        var positionParam = new SqlParameter("@PositionId", positionId ?? (object)DBNull.Value);

        var result = await _dbContext.Database
            .SqlQueryRaw<ContractQueryModel>(
                "EXEC dbo.usp_Contracts_GetAll @EmployeeId, @PositionId",
                employeeParam,
                positionParam)
            .ToListAsync();

        return result;
    }
}