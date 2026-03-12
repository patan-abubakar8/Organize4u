using Organize4u.Core.Interfaces;
using Organize4u.Core.Models;

namespace Organize4u.Service;

public class HRService : IHRService
{
    private readonly IUnitOfWork _unitOfWork;

    public HRService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
    {
        return await _unitOfWork.Employees.FindListAsync(e => true, 
            e => e.PersonalDetail!, e => e.ProfessionalDetail!, e => e.Department!);
    }

    public async Task<Employee?> GetEmployeeByIdAsync(int id)
    {
        // We need to include related data for the normalized structure
        return await _unitOfWork.Employees.FindAsync(e => e.Id == id, 
            e => e.PersonalDetail!, e => e.ProfessionalDetail!, e => e.EmergencyContact!, e => e.Department!);
    }

    public async Task CreateEmployeeAsync(Employee employee)
    {
        await _unitOfWork.Employees.AddAsync(employee);
        await _unitOfWork.CompleteAsync();
    }

    public async Task UpdateEmployeeAsync(Employee employee)
    {
        _unitOfWork.Employees.Update(employee);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeactivateEmployeeAsync(int id)
    {
        var employee = await _unitOfWork.Employees.GetByIdAsync(id);
        if (employee != null)
        {
            employee.IsActive = false;
            await _unitOfWork.CompleteAsync();
        }
    }

    public async Task<IEnumerable<Leave>> GetPendingLeavesAsync()
    {
        return await _unitOfWork.Leaves.FindListAsync(l => l.Status == LeaveStatus.Pending, 
            l => l.Employee!, l => l.LeaveType!);
    }

    public async Task ApproveLeaveAsync(int leaveId)
    {
        var leave = await _unitOfWork.Leaves.GetByIdAsync(leaveId);
        if (leave != null)
        {
            leave.Status = LeaveStatus.Approved;
            await _unitOfWork.CompleteAsync();
        }
    }

    public async Task RejectLeaveAsync(int leaveId)
    {
        var leave = await _unitOfWork.Leaves.GetByIdAsync(leaveId);
        if (leave != null)
        {
            leave.Status = LeaveStatus.Rejected;
            await _unitOfWork.CompleteAsync();
        }
    }

    public async Task UpdateSalaryAsync(int employeeId, decimal baseSalary, decimal allowance, decimal bonus, string reason)
    {
        var salaries = await _unitOfWork.Salaries.FindAsync(s => s.EmployeeId == employeeId);
        var salary = salaries.FirstOrDefault();

        if (salary == null)
        {
            salary = new Salary { EmployeeId = employeeId };
            await _unitOfWork.Salaries.AddAsync(salary);
        }

        decimal oldTotal = salary.BaseSalary + salary.Allowance + salary.Bonus;
        decimal newTotal = baseSalary + allowance + bonus;

        var history = new SalaryHistory
        {
            EmployeeId = employeeId,
            OldSalary = oldTotal,
            NewSalary = newTotal,
            Reason = reason,
            ChangeDate = DateTime.UtcNow
        };

        salary.BaseSalary = baseSalary;
        salary.Allowance = allowance;
        salary.Bonus = bonus;
        salary.LastUpdate = DateTime.UtcNow;

        await _unitOfWork.SalaryHistories.AddAsync(history);
        await _unitOfWork.CompleteAsync();
    }

    public async Task UploadDocumentAsync(EmployeeDocument document)
    {
        await _unitOfWork.Documents.AddAsync(document);
        await _unitOfWork.CompleteAsync();
    }

    public async Task<IEnumerable<EmployeeDocument>> GetEmployeeDocumentsAsync(int employeeId)
    {
        return await _unitOfWork.Documents.FindAsync(d => d.EmployeeId == employeeId);
    }

    public async Task<IEnumerable<Department>> GetAllDepartmentsAsync()
    {
        return await _unitOfWork.Departments.GetAllAsync();
    }

    public async Task<IEnumerable<LeaveType>> GetAllLeaveTypesAsync()
    {
        return await _unitOfWork.LeaveTypes.GetAllAsync();
    }

    public async Task<DashboardStats> GetDashboardStatsAsync()
    {
        var employees = await _unitOfWork.Employees.GetAllAsync();
        var leaves = await _unitOfWork.Leaves.GetAllAsync();
        
        // Detailed lists for the UI
        var pendingLeaves = leaves.Where(l => l.Status == LeaveStatus.Pending).ToList();
        var newJoinees = employees.OrderByDescending(e => e.JoiningDate).Take(3).ToList();

        return new DashboardStats
        {
            TotalEmployees = employees.Count(),
            TotalEmployeesChange = 2.5,
            
            ActiveEmployees = employees.Count(e => e.IsActive),
            
            PendingLeavesCount = pendingLeaves.Count,
            PendingLeavesChange = 5.0,
            
            EmployeesOnLeaveCount = leaves.Count(l => l.Status == LeaveStatus.Approved && l.StartDate <= DateTime.Today && l.EndDate >= DateTime.Today),
            EmployeesOnLeaveChange = -1.2,
            
            NewJoineesCount = employees.Count(e => e.JoiningDate >= DateTime.Today.AddDays(-30)),
            NewJoineesChange = -3.0,
            
            PendingLeaves = pendingLeaves,
            NewJoinees = newJoinees,
            
            RecentActivities = new List<ActivityItem>
            {
                new ActivityItem { UserName = "Sarah Jenkins", Action = "submitted a sick leave request", Timestamp = "10:30 AM", UserAvatarUrl = "https://i.pravatar.cc/150?u=sarah" },
                new ActivityItem { UserName = "David Chen", Action = "updated their payroll information", Timestamp = "08:15 AM", UserAvatarUrl = "https://i.pravatar.cc/150?u=david" },
                new ActivityItem { UserName = "Emma Wilson", Action = "joined the Design Team", Timestamp = "09:00 AM", UserAvatarUrl = "https://i.pravatar.cc/150?u=emma" }
            }
        };
    }
}
