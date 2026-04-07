using Business.DTOs.ContractDTOs;
using Business.Services.Abstractions;
using Data.MsSQL.Repositories.Abstractions;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Business.Services.Implementations;

public class ContractService : IContractService
{
    private readonly IContractRepository _contractRepository;

    public ContractService(IContractRepository contractRepository)
    {
        _contractRepository = contractRepository;
    }

    public async Task<ICollection<ContractGetDTO>> GetAllContractsAsync()
    {
        var contracts = await _contractRepository.GetAllContractsByProcedureAsync();
        return contracts.Select(contract => new ContractGetDTO
        {
            Id = contract.Id,
            ContDate = contract.ContDate,
            Salary = contract.Salary,
            EmployeeId = contract.EmployeeId,
            EmployeeFullName = contract.EmployeeFullName,
            PositionId = contract.PositionId,
            PositionName = contract.PositionName,
            IsDeleted = contract.IsDeleted
        }).ToList();
    }

    public async Task<ICollection<ContractGetDTO>> GetAllSoftDeletedContractsAsync()
    {
        var contracts = await _contractRepository
            .GetAllByCondition(c => c.IsDeleted, nameof(Contract.Employee), nameof(Contract.Position))
            .ToListAsync();

        return contracts.Select(MapContract).ToList();
    }

    public async Task<ContractGetDTO> GetContractByIdAsync(Guid id)
    {
        var contract = await _contractRepository.GetSingleByConditionAsync(
            c => c.Id == id,
            nameof(Contract.Employee),
            nameof(Contract.Position));

        if (contract == null)
            throw new Exception("Contract not found");

        return MapContract(contract);
    }

    public async Task<ContractGetDTO> AddContractAsync(ContractPostDTO contract)
    {
        var contractEntity = new Contract
        {
            ContDate = contract.ContDate,
            Salary = contract.Salary,
            EmployeeId = contract.EmployeeId,
            PositionId = contract.PositionId
        };

        await _contractRepository.CreateAsync(contractEntity);
        var result = await _contractRepository.SaveChangesAsync();

        if (result > 0)
            return await GetContractByIdAsync(contractEntity.Id);

        throw new Exception("Something went wrong");
    }

    public async Task<ContractGetDTO> UpdateContractAsync(ContractPutDTO contract)
    {
        var contractEntity = await _contractRepository.GetSingleByConditionAsync(c => c.Id == contract.Id && !c.IsDeleted);

        if (contractEntity == null)
            throw new Exception("Contract not found");

        contractEntity.ContDate = contract.ContDate;
        contractEntity.Salary = contract.Salary;
        contractEntity.EmployeeId = contract.EmployeeId;
        contractEntity.PositionId = contract.PositionId;

        _contractRepository.Update(contractEntity);
        var result = await _contractRepository.SaveChangesAsync();

        if (result > 0)
            return await GetContractByIdAsync(contractEntity.Id);

        throw new Exception("Something went wrong");
    }

    public async Task<bool> SoftDeleteContractAsync(Guid id)
    {
        var contractEntity = await _contractRepository.GetSingleByConditionAsync(c => c.Id == id && !c.IsDeleted);

        if (contractEntity == null)
            throw new Exception("Contract not found");

        contractEntity.IsDeleted = true;

        _contractRepository.Update(contractEntity);
        var result = await _contractRepository.SaveChangesAsync();

        if (result > 0)
            return true;

        throw new Exception("Something went wrong");
    }

    public async Task<bool> RestoreContractAsync(Guid id)
    {
        var contractEntity = await _contractRepository.GetSingleByConditionAsync(c => c.Id == id && c.IsDeleted);

        if (contractEntity == null)
            throw new Exception("Contract not found");

        contractEntity.IsDeleted = false;

        _contractRepository.Update(contractEntity);
        var result = await _contractRepository.SaveChangesAsync();

        if (result > 0)
            return true;

        throw new Exception("Something went wrong");
    }

    public async Task DeleteContractAsync(Guid id)
    {
        var contractEntity = await _contractRepository.GetByIdAsync(id);

        if (contractEntity == null)
            throw new Exception("Contract not found");

        _contractRepository.Delete(contractEntity);
        var result = await _contractRepository.SaveChangesAsync();

        if (result > 0)
            return;

        throw new Exception("Something went wrong");
    }

    private static ContractGetDTO MapContract(Contract contract)
    {
        return new ContractGetDTO
        {
            Id = contract.Id,
            ContDate = contract.ContDate,
            Salary = contract.Salary,
            EmployeeId = contract.EmployeeId,
            EmployeeFullName = contract.Employee?.FullName ?? string.Empty,
            PositionId = contract.PositionId,
            PositionName = contract.Position?.PositionName ?? string.Empty,
            IsDeleted = contract.IsDeleted
        };
    }
}
