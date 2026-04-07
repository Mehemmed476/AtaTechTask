using Business.DTOs.EmployeeDTOs;

namespace Business.Services.Abstractions;

public interface IEmployeeService
{
    Task<ICollection<EmployeeGetDTO>> GetAllActiveEmployeesAsync();
    Task<ICollection<EmployeeGetDTO>> GetAllSoftDeletedEmployeesAsync();
    Task<EmployeeGetDTO> GetEmployeeByIdAsync(Guid id);
    
    Task<EmployeeGetDTO> AddEmployeeAsync(EmployeePostDTO employee);
    Task<EmployeeGetDTO> UpdateEmployeeAsync(EmployeePutDTO employee);
    Task<bool> SoftDeleteEmployeeAsync(Guid id);
    Task<bool> RestoreEmployeeAsync(Guid id);
    Task DeleteEmployeeAsync(Guid id);
}