namespace Business.DTOs.ContractDTOs;

public class ContractPutDTO
{
    public Guid Id { get; set; }

    public DateTime ContDate { get; set; }

    public decimal Salary { get; set; }

    public Guid EmployeeId { get; set; }

    public Guid PositionId { get; set; }
}