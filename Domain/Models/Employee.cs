using Domain.Models.Common;

namespace Domain.Models;

public class Employee : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    
    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
}