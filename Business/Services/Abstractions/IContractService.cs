using Business.DTOs.ContractDTOs;

namespace Business.Services.Abstractions;

public interface IContractService
{
    Task<ICollection<ContractGetDTO>> GetAllContractsAsync();
    Task<ICollection<ContractGetDTO>> GetAllSoftDeletedContractsAsync();
    Task<ContractGetDTO> GetContractByIdAsync(Guid id);
    
    Task<ContractGetDTO> AddContractAsync(ContractPostDTO contract);
    Task<ContractGetDTO> UpdateContractAsync(ContractPutDTO contract);
    Task<bool> SoftDeleteContractAsync(Guid id);
    Task<bool> RestoreContractAsync(Guid id);
    Task DeleteContractAsync(Guid id);
}
