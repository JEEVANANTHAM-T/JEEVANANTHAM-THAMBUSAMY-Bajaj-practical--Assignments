using Microsoft.AspNetCore.Mvc;
using PO.Application.Service;

namespace PO.MVC.WEB.UI.Controllers;

public class EmployeesController : Controller
{
    private readonly EmployeeServices _employeeService;

    public EmployeesController(EmployeeServices employeeService)
    {
        _employeeService = employeeService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Employee List!";

        var employees = await _employeeService.GetAllEmployeesAsync();

        if (employees.Count > 0)
        {
            return View(employees);
        }

        ViewData["ErrorMessage"] = "Employee Data Not Found";
        return View();
    }
}