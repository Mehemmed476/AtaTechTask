namespace Data.MsSQL.QueryModels;

public class ContractQueryModel
{
    public Guid Id { get; set; }
    public DateTime ContDate { get; set; }
    public decimal Salary { get; set; }
    public Guid EmployeeId { get; set; }
    public string EmployeeFullName { get; set; }
    public Guid PositionId { get; set; }
    public string PositionName { get; set; }
    public bool IsDeleted { get; set; }
}