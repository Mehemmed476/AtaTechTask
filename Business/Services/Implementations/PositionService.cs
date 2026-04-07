using Business.DTOs.PositionDTOs;
using Business.Services.Abstractions;
using Data.MsSQL.Repositories.Abstractions;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Business.Services.Implementations;

public class PositionService : IPositionService
{
    private readonly IPositionRepository _positionRepository;

    public PositionService(IPositionRepository positionRepository)
    {
        _positionRepository = positionRepository;
    }

    public async Task<ICollection<PositionGetDTO>> GetAllActivePositionsAsync()
    {
        var positions = await _positionRepository.GetAllByCondition(e => !e.IsDeleted).ToListAsync();

        var dto = new List<PositionGetDTO>();
        foreach (var position in positions)
        {
            dto.Add(new PositionGetDTO()
            {
                Id = position.Id,
                PositionName = position.PositionName,
                IsDeleted = position.IsDeleted,
            });
        }
        
        return dto;
    }

    public async Task<ICollection<PositionGetDTO>> GetAllSoftDeletedPositionsAsync()
    {
        var positions = await _positionRepository.GetAllByCondition(e => e.IsDeleted).ToListAsync();

        var dto = new List<PositionGetDTO>();
        foreach (var position in positions)
        {
            dto.Add(new PositionGetDTO()
            {
                Id = position.Id,
                PositionName = position.PositionName,
                IsDeleted = position.IsDeleted,
            });
        }
        
        return dto;
    }

    public async Task<PositionGetDTO> GetPositionByIdAsync(Guid id)
    {
        var position = await _positionRepository.GetByIdAsync(id);
        
        if (position == null) throw new Exception("Position not found");

        return new PositionGetDTO()
        {
            Id = position.Id,
            PositionName = position.PositionName,
            IsDeleted = position.IsDeleted,
        };
    }

    public async Task<PositionGetDTO> AddPositionAsync(PositionPostDTO position)
    {
        var positionEntity = new Position()
        {
            PositionName = position.PositionName
        };
        
        await _positionRepository.CreateAsync(positionEntity);
        var result = await _positionRepository.SaveChangesAsync();
        
        if  (result > 0) return new PositionGetDTO()
        {
            PositionName = positionEntity.PositionName,
            Id = positionEntity.Id,
            IsDeleted = positionEntity.IsDeleted,
        };
        
        throw new Exception("Something went wrong");
    }

    public async Task<PositionGetDTO> UpdatePositionAsync(PositionPutDTO position)
    {
        var positionEntity = await _positionRepository.GetByIdAsync(position.Id);
        
        if  (positionEntity == null) throw new Exception("Position not found");
        
        positionEntity.PositionName = position.PositionName;
        
        _positionRepository.Update(positionEntity);
        var result = await _positionRepository.SaveChangesAsync();
        
        if  (result > 0) return new  PositionGetDTO()
        {
            Id = position.Id,
            PositionName = positionEntity.PositionName,
            IsDeleted = positionEntity.IsDeleted,
        };
        
        throw new Exception("Something went wrong");
    }

    public async Task<bool> SoftDeletePositionAsync(Guid id)
    {
        var positionEntity = await _positionRepository.GetSingleByConditionAsync(x => x.Id == id && !x.IsDeleted);
        
        if  (positionEntity == null) throw new Exception("Position not found");
        
        positionEntity.IsDeleted = true;
        
        _positionRepository.Update(positionEntity);
        var result = await _positionRepository.SaveChangesAsync();

        if (result > 0) return true;
        
        throw new Exception("Something went wrong");
    }

    public async Task<bool> RestorePositionAsync(Guid id)
    {
        var positionEntity = await _positionRepository.GetSingleByConditionAsync(x => x.Id == id && x.IsDeleted);
        
        if  (positionEntity == null) throw new Exception("Position not found");
        
        positionEntity.IsDeleted = false;
        
        _positionRepository.Update(positionEntity);
        var result = await _positionRepository.SaveChangesAsync();

        if (result > 0) return true;
        
        throw new Exception("Something went wrong");
    }

    public async Task DeletePositionAsync(Guid id)
    {
        var positionEntity = await _positionRepository.GetByIdAsync(id);
        
        if  (positionEntity == null) throw new Exception("Position not found");
        
        _positionRepository.Delete(positionEntity);
        var result = await _positionRepository.SaveChangesAsync();
        
        if (result > 0) return;
        throw new Exception("Something went wrong");
    }
}