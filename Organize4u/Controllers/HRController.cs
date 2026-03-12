using Microsoft.AspNetCore.Mvc;
using Organize4u.Core.Interfaces;
using Organize4u.Core.Models;

namespace Organize4u.Controllers;

public class HRController : Controller
{
    private readonly IHRService _hrService;

    public HRController(IHRService hrService)
    {
        _hrService = hrService;
    }

    public async Task<IActionResult> Index()
    {
        var stats = await _hrService.GetDashboardStatsAsync();
        return View(stats);
    }

    public async Task<IActionResult> Employees()
    {
        var employees = await _hrService.GetAllEmployeesAsync();
        return View(employees);
    }

    public async Task<IActionResult> Details(int id)
    {
        var employee = await _hrService.GetEmployeeByIdAsync(id);
        if (employee == null) return NotFound();
        return View(employee);
    }

    public async Task<IActionResult> Create()
    {
        await LoadViewData();
        return View("Upsert", new Employee { JoiningDate = DateTime.Today });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var employee = await _hrService.GetEmployeeByIdAsync(id);
        if (employee == null) return NotFound();
        await LoadViewData();
        return View("Upsert", employee);
    }

    private async Task LoadViewData()
    {
        ViewBag.Departments = await _hrService.GetAllDepartmentsAsync();
        ViewBag.LeaveTypes = await _hrService.GetAllLeaveTypesAsync();
        // Load all employees to act as potential managers
        ViewBag.Managers = await _hrService.GetAllEmployeesAsync();
    }

    [HttpPost]
    public async Task<IActionResult> Upsert(Employee employee)
    {
        if (ModelState.IsValid)
        {
            if (employee.Id == 0)
                await _hrService.CreateEmployeeAsync(employee);
            else
                await _hrService.UpdateEmployeeAsync(employee);
            
            return RedirectToAction(nameof(Employees));
        }
        await LoadViewData(); // Reload departments and leave types for the form
        return View(employee);
    }

    public async Task<IActionResult> Salaries()
    {
        // Fetch employees with their professional/salary details
        var employees = await _hrService.GetAllEmployeesAsync();
        return View(employees);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateSalary(int employeeId, decimal baseSalary, decimal allowance, decimal bonus, string reason)
    {
        await _hrService.UpdateSalaryAsync(employeeId, baseSalary, allowance, bonus, reason);
        return Ok();
    }

    public IActionResult Reports()
    {
        return View();
    }

    public async Task<IActionResult> Documents()
    {
        // Fetch all documents or specific ones based on requirements
        var documents = await _hrService.GetEmployeeDocumentsAsync(0); // 0 could mean all in our stub
        return View(documents);
    }

    [HttpPost]
    public async Task<IActionResult> UploadDocument(int employeeId, IFormFile file)
    {
        if (file == null || file.Length == 0) return BadRequest("No file uploaded");

        // Simple mock upload for now - in real app, save to wwwroot/uploads
        var document = new EmployeeDocument
        {
            EmployeeId = employeeId,
            DocumentName = file.FileName,
            FilePath = "/uploads/hr/" + file.FileName,
            UploadDate = DateTime.Now
        };

        await _hrService.UploadDocumentAsync(document);
        return Ok(new { fileName = file.FileName });
    }

    public async Task<IActionResult> Leaves()
    {
        var leaves = await _hrService.GetPendingLeavesAsync();
        return View(leaves);
    }

    [HttpPost]
    public async Task<IActionResult> ApproveLeave(int id)
    {
        await _hrService.ApproveLeaveAsync(id);
        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> RejectLeave(int id)
    {
        await _hrService.RejectLeaveAsync(id);
        return Ok();
    }
}
