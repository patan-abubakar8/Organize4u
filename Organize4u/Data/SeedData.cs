using Microsoft.EntityFrameworkCore;
using Organize4u.Core.Models;
using Organize4u.Data;

namespace Organize4u.Web.Data;

public static class SeedData
{
    public static async Task Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new ApplicationDbContext(
            serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
        {
            if (context.Departments.Any()) return;

            context.Departments.AddRange(
                new Department { Name = "Human Resources", Description = "HR Department" },
                new Department { Name = "Engineering", Description = "IT & Software Development" },
                new Department { Name = "Sales", Description = "Sales and Marketing" }
            );

            context.LeaveTypes.AddRange(
                new LeaveType { Name = "Sick Leave", DefaultAllocation = 10 },
                new LeaveType { Name = "Annual Leave", DefaultAllocation = 20 },
                new LeaveType { Name = "Casual Leave", DefaultAllocation = 5 }
            );

            await context.SaveChangesAsync();

            if (context.Employees.Any()) return;

            var hrDept = await context.Departments.FirstAsync(d => d.Name == "Human Resources");
            var engDept = await context.Departments.FirstAsync(d => d.Name == "Engineering");
            var salesDept = await context.Departments.FirstAsync(d => d.Name == "Sales");

            context.Employees.AddRange(
                new Employee 
                { 
                    FirstName = "Ahmed", LastName = "Khan", Email = "ahmed.k@enterprise.com", 
                    Designation = "Senior Software Engineer", DepartmentId = engDept.Id, 
                    EmployeeCode = "EMP-1024", Skills = "React.js, Node.js, TypeScript, PostgreSQL, AWS, Docker, System Architecture",
                    JoiningDate = new DateTime(2020, 1, 15),
                    OfficeLocation = "Karachi",
                    PersonalDetail = new EmployeePersonalDetail
                    {
                        DateOfBirth = new DateTime(1990, 5, 14), Gender = "Male", MaritalStatus = "Married",
                        Nationality = "Pakistani", Address = "House #123, Street 4, DHA Phase 5, Karachi",
                        City = "Karachi", Country = "Pakistan"
                    },
                    ProfessionalDetail = new EmployeeProfessionalDetail
                    {
                        PerformanceScore = 4.8, BaseSalary = 85000, HousingAllowance = 5000, PerformanceBonusPercentage = 10
                    }
                },
                new Employee 
                { 
                    FirstName = "Alex", LastName = "Rivera", Email = "alex.rivera@company.com", 
                    Designation = "Senior Software Engineer", DepartmentId = engDept.Id, 
                    EmployeeCode = "EMP-1025", Skills = "Java, Spring Boot, Microservices, Kubernetes",
                    JoiningDate = new DateTime(2019, 6, 10),
                    OfficeLocation = "San Francisco",
                    PersonalDetail = new EmployeePersonalDetail
                    {
                        DateOfBirth = new DateTime(1988, 3, 22), Gender = "Male", MaritalStatus = "Single",
                        Nationality = "American", Address = "123 Market St, SF",
                        City = "San Francisco", Country = "USA"
                    },
                    ProfessionalDetail = new EmployeeProfessionalDetail
                    {
                        PerformanceScore = 4.5, BaseSalary = 95000, HousingAllowance = 6000, PerformanceBonusPercentage = 8
                    }
                },
                new Employee 
                { 
                    FirstName = "Sarah", LastName = "Chen", Email = "sarah.chen@company.com", 
                    Designation = "Product Marketing Manager", DepartmentId = salesDept.Id, 
                    EmployeeCode = "EMP-1026", Skills = "SEO, Content Strategy, Brand Management",
                    JoiningDate = new DateTime(2021, 2, 1),
                    OfficeLocation = "New York",
                    PersonalDetail = new EmployeePersonalDetail
                    {
                        DateOfBirth = new DateTime(1992, 11, 5), Gender = "Female", MaritalStatus = "Married",
                        Nationality = "Chinese-American", Address = "456 Madison Ave, NY",
                        City = "New York", Country = "USA"
                    },
                    ProfessionalDetail = new EmployeeProfessionalDetail
                    {
                        PerformanceScore = 4.9, BaseSalary = 80000, HousingAllowance = 4000, PerformanceBonusPercentage = 12
                    }
                }
            );

            await context.SaveChangesAsync();
        }
    }
}
