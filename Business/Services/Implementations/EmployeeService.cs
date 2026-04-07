using Business.DTOs.EmployeeDTOs;
using Business.Services.Abstractions;
using Data.MsSQL.Repositories.Abstractions;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Business.Services.Implementations;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<ICollection<EmployeeGetDTO>> GetAllActiveEmployeesAsync()
    {
        var employees = await _employeeRepository.GetAllByCondition(e => !e.IsDeleted).ToListAsync();

        var dto = new List<EmployeeGetDTO>();
        foreach (var employee in employees)
        {
            dto.Add(new EmployeeGetDTO()
            {
                Id = employee.Id,
                FullName = employee.FullName,
                IsDeleted = employee.IsDeleted,
            });
        }
        
        return dto;
    }

    public async Task<ICollection<EmployeeGetDTO>> GetAllSoftDeletedEmployeesAsync()
    {
        var employees = await _employeeRepository.GetAllByCondition(e => e.IsDeleted).ToListAsync();

        var dto = new List<EmployeeGetDTO>();
        foreach (var employee in employees)
        {
            dto.Add(new EmployeeGetDTO()
            {
                Id = employee.Id,
                FullName = employee.FullName,
                IsDeleted = employee.IsDeleted,
            });
        }
        
        return dto;
    }

    public async Task<EmployeeGetDTO> GetEmployeeByIdAsync(Guid id)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        
        if (employee == null) throw new Exception("Employee not found");

        return new EmployeeGetDTO()
        {
            Id = employee.Id,
            FullName = employee.FullName,
            IsDeleted = employee.IsDeleted,
        };
    }

    public async Task<EmployeeGetDTO> AddEmployeeAsync(EmployeePostDTO employee)
    {
        var employeeEntity = new Employee()
        {
            FullName = employee.FullName
        };
        
        await _employeeRepository.CreateAsync(employeeEntity);
        var result = await _employeeRepository.SaveChangesAsync();
        
        if  (result > 0) return new EmployeeGetDTO()
        {
            FullName = employeeEntity.FullName,
            Id = employeeEntity.Id,
            IsDeleted = employeeEntity.IsDeleted,
        };
        
        throw new Exception("Something went wrong");
    }

    public async Task<EmployeeGetDTO> UpdateEmployeeAsync(EmployeePutDTO employee)
    {
        var employeeEntity = await _employeeRepository.GetByIdAsync(employee.Id);
        
        if  (employeeEntity == null) throw new Exception("Employee not found");
        
        employeeEntity.FullName = employee.FullName;
        
        _employeeRepository.Update(employeeEntity);
        var result = await _employeeRepository.SaveChangesAsync();
        
        if  (result > 0) return new  EmployeeGetDTO()
        {
            Id = employee.Id,
            FullName = employeeEntity.FullName,
            IsDeleted = employeeEntity.IsDeleted,
        };
        
        throw new Exception("Something went wrong");
    }

    public async Task<bool> SoftDeleteEmployeeAsync(Guid id)
    {
        var employeeEntity = await _employeeRepository.GetSingleByConditionAsync(x => x.Id == id && !x.IsDeleted);
        
        if  (employeeEntity == null) throw new Exception("Employee not found");
        
        employeeEntity.IsDeleted = true;
        
        _employeeRepository.Update(employeeEntity);
        var result = await _employeeRepository.SaveChangesAsync();

        if (result > 0) return true;
        
        throw new Exception("Something went wrong");
    }

    public async Task<bool> RestoreEmployeeAsync(Guid id)
    {
        var employeeEntity = await _employeeRepository.GetSingleByConditionAsync(x => x.Id == id && x.IsDeleted);
        
        if  (employeeEntity == null) throw new Exception("Employee not found");
        
        employeeEntity.IsDeleted = false;
        
        _employeeRepository.Update(employeeEntity);
        var result = await _employeeRepository.SaveChangesAsync();

        if (result > 0) return true;
        
        throw new Exception("Something went wrong");
    }

    public async Task DeleteEmployeeAsync(Guid id)
    {
        var employeeEntity = await _employeeRepository.GetByIdAsync(id);
        
        if  (employeeEntity == null) throw new Exception("Employee not found");
        
        _employeeRepository.Delete(employeeEntity);
        var result = await _employeeRepository.SaveChangesAsync();
        
        if (result > 0) return;
        throw new Exception("Something went wrong");
    }
}