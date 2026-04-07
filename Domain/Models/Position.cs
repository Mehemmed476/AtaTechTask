using Domain.Models.Common;

namespace Domain.Models;

public class Position : BaseEntity
{
    public string PositionName { get; set; } = string.Empty;
    
    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
}