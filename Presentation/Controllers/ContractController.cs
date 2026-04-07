using Business.DTOs.ContractDTOs;
using Business.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Presentation.Controllers;

public class ContractController : Controller
{
    private readonly IContractService _contractService;
    private readonly IEmployeeService _employeeService;
    private readonly IPositionService _positionService;

    public ContractController(
        IContractService contractService,
        IEmployeeService employeeService,
        IPositionService positionService)
    {
        _contractService = contractService;
        _employeeService = employeeService;
        _positionService = positionService;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetActiveContracts()
    {
        var contracts = await _contractService.GetAllContractsAsync();
        return PartialView("~/Views/Contract/Partials/_ContractTablePartial.cshtml", contracts);
    }

    [HttpGet]
    public async Task<IActionResult> GetDeletedContracts()
    {
        var contracts = await _contractService.GetAllSoftDeletedContractsAsync();
        return PartialView("~/Views/Contract/Partials/_DeletedContractTablePartial.cshtml", contracts);
    }

    [HttpGet]
    public async Task<IActionResult> GetCreatePartial()
    {
        await LoadSelectListsAsync();
        return PartialView("~/Views/Contract/Partials/_CreateContractPartial.cshtml", new ContractPostDTO
        {
            ContDate = DateTime.Today
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetUpdatePartial(Guid id)
    {
        try
        {
            var contract = await _contractService.GetContractByIdAsync(id);
            await LoadSelectListsAsync(contract.EmployeeId, contract.PositionId);

            var dto = new ContractPutDTO
            {
                Id = contract.Id,
                ContDate = contract.ContDate,
                Salary = contract.Salary,
                EmployeeId = contract.EmployeeId,
                PositionId = contract.PositionId
            };

            return PartialView("~/Views/Contract/Partials/_UpdateContractPartial.cshtml", dto);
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
            var contract = await _contractService.GetContractByIdAsync(id);
            return PartialView("~/Views/Contract/Partials/_ContractDetailsPartial.cshtml", contract);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create(ContractPostDTO contract)
    {
        if (!ModelState.IsValid)
        {
            await LoadSelectListsAsync(contract.EmployeeId, contract.PositionId);
            return PartialView("~/Views/Contract/Partials/_CreateContractPartial.cshtml", contract);
        }

        try
        {
            await _contractService.AddContractAsync(contract);
            return Json(new { success = true, message = "Contract created successfully" });
        }
        catch (Exception ex)
        {
            await LoadSelectListsAsync(contract.EmployeeId, contract.PositionId);
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Update(ContractPutDTO contract)
    {
        if (!ModelState.IsValid)
        {
            await LoadSelectListsAsync(contract.EmployeeId, contract.PositionId);
            return PartialView("~/Views/Contract/Partials/_UpdateContractPartial.cshtml", contract);
        }

        try
        {
            await _contractService.UpdateContractAsync(contract);
            return Json(new { success = true, message = "Contract updated successfully" });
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
            await _contractService.SoftDeleteContractAsync(id);
            return Json(new { success = true, message = "Contract soft deleted successfully" });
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
            await _contractService.RestoreContractAsync(id);
            return Json(new { success = true, message = "Contract restored successfully" });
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
            await _contractService.DeleteContractAsync(id);
            return Json(new { success = true, message = "Contract deleted successfully" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    private async Task LoadSelectListsAsync(Guid? selectedEmployeeId = null, Guid? selectedPositionId = null)
    {
        var employees = await _employeeService.GetAllActiveEmployeesAsync();
        var positions = await _positionService.GetAllActivePositionsAsync();

        ViewBag.Employees = employees.Select(employee => new SelectListItem
        {
            Value = employee.Id.ToString(),
            Text = employee.FullName,
            Selected = selectedEmployeeId.HasValue && employee.Id == selectedEmployeeId.Value
        }).ToList();

        ViewBag.Positions = positions.Select(position => new SelectListItem
        {
            Value = position.Id.ToString(),
            Text = position.PositionName,
            Selected = selectedPositionId.HasValue && position.Id == selectedPositionId.Value
        }).ToList();
    }
}
