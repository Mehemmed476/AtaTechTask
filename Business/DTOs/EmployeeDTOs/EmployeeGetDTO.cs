namespace Business.DTOs.EmployeeDTOs;

public class EmployeeGetDTO
{
    public Guid Id { get; set; }
    public bool IsDeleted { get; set; }
    public string FullName { get; set; }
}