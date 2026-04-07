using Domain.Models.Common;

namespace Domain.Models;

public class Contract : BaseEntity
{
    public DateTime ContDate  { get; set; }
    public decimal Salary { get; set; }
    
    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    
    public Guid PositionId { get; set; }
    public Position? Position { get; set; }
}