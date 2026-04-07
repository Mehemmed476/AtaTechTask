using Business.DTOs.PositionDTOs;
using Business.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

public class PositionController : Controller
{
    private readonly IPositionService _positionService;

    public PositionController(IPositionService positionService)
    {
        _positionService = positionService;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetActivePositions()
    {
        var positions = await _positionService.GetAllActivePositionsAsync();
        return PartialView("~/Views/Position/Partials/_PositionTablePartial.cshtml", positions);
    }

    [HttpGet]
    public async Task<IActionResult> GetDeletedPositions()
    {
        var positions = await _positionService.GetAllSoftDeletedPositionsAsync();
        return PartialView("~/Views/Position/Partials/_DeletedPositionTablePartial.cshtml", positions);
    }

    [HttpGet]
    public IActionResult GetCreatePartial()
    {
        return PartialView("~/Views/Position/Partials/_CreatePositionPartial.cshtml", new PositionPostDTO());
    }

    [HttpGet]
    public async Task<IActionResult> GetUpdatePartial(Guid id)
    {
        try
        {
            var position = await _positionService.GetPositionByIdAsync(id);

            var dto = new PositionPutDTO
            {
                Id = position.Id,
                PositionName = position.PositionName
            };

            return PartialView("~/Views/Position/Partials/_UpdatePositionPartial.cshtml", dto);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetDetailsPartial(Guid id)
    {
        try
        {
            var position = await _positionService.GetPositionByIdAsync(id);
            return PartialView("~/Views/Position/Partials/_PositionDetailsPartial.cshtml", position);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create(PositionPostDTO position)
    {
        if (!ModelState.IsValid)
        {
            return PartialView("~/Views/Position/Partials/_CreatePositionPartial.cshtml", position);
        }

        try
        {
            await _positionService.AddPositionAsync(position);
            return Json(new { success = true, message = "Position created successfully" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Update(PositionPutDTO position)
    {
        if (!ModelState.IsValid)
        {
            return PartialView("~/Views/Position/Partials/_UpdatePositionPartial.cshtml", position);
        }

        try
        {
            await _positionService.UpdatePositionAsync(position);
            return Json(new { success = true, message = "Position updated successfully" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> SoftDelete(Guid id)
    {
        try
        {
            await _positionService.SoftDeletePositionAsync(id);
            return Json(new { success = true, message = "Position soft deleted successfully" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Restore(Guid id)
    {
        try
        {
            await _positionService.RestorePositionAsync(id);
            return Json(new { success = true, message = "Position restored successfully" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _positionService.DeletePositionAsync(id);
            return Json(new { success = true, message = "Position deleted successfully" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
}