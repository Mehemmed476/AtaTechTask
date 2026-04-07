using Business.DTOs.PositionDTOs;

namespace Business.Services.Abstractions;

public interface IPositionService
{
    Task<ICollection<PositionGetDTO>> GetAllActivePositionsAsync();
    Task<ICollection<PositionGetDTO>> GetAllSoftDeletedPositionsAsync();
    Task<PositionGetDTO> GetPositionByIdAsync(Guid id);
    
    Task<PositionGetDTO> AddPositionAsync(PositionPostDTO position);
    Task<PositionGetDTO> UpdatePositionAsync(PositionPutDTO position);
    Task<bool> SoftDeletePositionAsync(Guid id);
    Task<bool> RestorePositionAsync(Guid id);
    Task DeletePositionAsync(Guid id);
}