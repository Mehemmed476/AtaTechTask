namespace Business.DTOs.PositionDTOs;

public class PositionGetDTO
{
    public Guid Id { get; set; }
    public bool IsDeleted { get; set; }
    public string PositionName  { get; set; }
}