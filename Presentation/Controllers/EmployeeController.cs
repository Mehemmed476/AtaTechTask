using Business.DTOs.EmployeeDTOs;
using Business.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

public class EmployeeController : Controller
{
    private readonly IEmployeeService _employeeService;

    public EmployeeController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetActiveEmployees()
    {
        var employees = await _employeeService.GetAllActiveEmployeesAsync();
        return PartialView("~/Views/Employee/Partials/_EmployeeTablePartial.cshtml", employees);
    }

    [HttpGet]
    public async Task<IActionResult> GetDeletedEmployees()
    {
        var employees = await _employeeService.GetAllSoftDeletedEmployeesAsync();
        return PartialView("~/Views/Employee/Partials/_DeletedEmployeeTablePartial.cshtml", employees);
    }

    [HttpGet]
    public IActionResult GetCreatePartial()
    {
        return PartialView("~/Views/Employee/Partials/_CreateEmployeePartial.cshtml", new EmployeePostDTO());
    }

    [HttpGet]
    public async Task<IActionResult> GetUpdatePartial(Guid id)
    {
        try
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);

            var dto = new EmployeePutDTO
            {
                Id = employee.Id,
                FullName = employee.FullName
            };

            return PartialView("~/Views/Employee/Partials/_UpdateEmployeePartial.cshtml", dto);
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
            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            return PartialView("~/Views/Employee/Partials/_EmployeeDetailsPartial.cshtml", employee);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create(EmployeePostDTO employee)
    {
        if (!ModelState.IsValid)
        {
            return PartialView("~/Views/Employee/Partials/_CreateEmployeePartial.cshtml", employee);
        }

        try
        {
            await _employeeService.AddEmployeeAsync(employee);
            return Json(new { success = true, message = "Employee created successfully" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Update(EmployeePutDTO employee)
    {
        if (!ModelState.IsValid)
        {
            return PartialView("~/Views/Employee/Partials/_UpdateEmployeePartial.cshtml", employee);
        }

        try
        {
            await _employeeService.UpdateEmployeeAsync(employee);
            return Json(new { success = true, message = "Employee updated successfully" });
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
            await _employeeService.SoftDeleteEmployeeAsync(id);
            return Json(new { success = true, message = "Employee soft deleted successfully" });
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
            await _employeeService.RestoreEmployeeAsync(id);
            return Json(new { success = true, message = "Employee restored successfully" });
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
            await _employeeService.DeleteEmployeeAsync(id);
            return Json(new { success = true, message = "Employee deleted successfully" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
}