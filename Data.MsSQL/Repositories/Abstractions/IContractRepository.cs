using Data.MsSQL.QueryModels;
using Domain.Models;

namespace Data.MsSQL.Repositories.Abstractions;

public interface IContractRepository : IRepository<Contract>
{
    Task<List<ContractQueryModel>> GetAllContractsByProcedureAsync(Guid? employeeId = null, Guid? positionId = null);
}