using Organize4u.Core.Models;

namespace Organize4u.Core.Interfaces;

public interface IHRService
{
    // Employee Management
    Task<IEnumerable<Employee>> GetAllEmployeesAsync();
    Task<Employee?> GetEmployeeByIdAsync(int id);
    Task CreateEmployeeAsync(Employee employee);
    Task UpdateEmployeeAsync(Employee employee);
    Task DeactivateEmployeeAsync(int id);
    
    // Leave Management
    Task<IEnumerable<Leave>> GetPendingLeavesAsync();
    Task ApproveLeaveAsync(int leaveId);
    Task RejectLeaveAsync(int leaveId);
    
    // Salary Management
    Task UpdateSalaryAsync(int employeeId, decimal baseSalary, decimal allowance, decimal bonus, string reason);
    
    // Documents
    Task UploadDocumentAsync(EmployeeDocument document);
    Task<IEnumerable<EmployeeDocument>> GetEmployeeDocumentsAsync(int employeeId);
    
    // Lookups
    Task<IEnumerable<Department>> GetAllDepartmentsAsync();
    Task<IEnumerable<LeaveType>> GetAllLeaveTypesAsync();
    
    // Stats
    Task<DashboardStats> GetDashboardStatsAsync();
}
