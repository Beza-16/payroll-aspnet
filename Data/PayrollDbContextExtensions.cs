using Microsoft.EntityFrameworkCore;
using payroll.web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace payroll.web.Data
{
    public static class PayrollDbContextExtensions
    {
        /// <summary>
        /// Ends an active work arrangement for an employee
        /// </summary>
        public static async Task<bool> EndWorkArrangementAsync(this PayrollDbContext context, Guid employeeId, DateTime endDate)
        {
            try
            {
                Console.WriteLine($"[PayrollDbContextExtensions] Ending work arrangement for employee {employeeId}...");
                var activeArrangement = await context.GetActiveWorkArrangementAsync(employeeId);
                if (activeArrangement == null)
                {
                    Console.WriteLine("[PayrollDbContextExtensions] No active work arrangement found.");
                    return false;
                }

                activeArrangement.EndDate = endDate;
                activeArrangement.UpdatedAt = DateTime.UtcNow.AddHours(3); // Adjust to EAT
                await context.SaveChangesAsync();
                Console.WriteLine("[PayrollDbContextExtensions] Work arrangement ended successfully.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PayrollDbContextExtensions] Error ending work arrangement for employee {employeeId}: {ex.Message}");
                throw new InvalidOperationException("Failed to end work arrangement.", ex);
            }
        }

        /// <summary>
        /// Creates a new work arrangement, ending any existing active arrangement
        /// </summary>
        public static async Task<WorkArrangement> CreateWorkArrangementAsync(this PayrollDbContext context, WorkArrangement workArrangement)
        {
            try
            {
                Console.WriteLine($"[PayrollDbContextExtensions] Creating new work arrangement for employee {workArrangement.EmployeeID}...");
                // End any existing active arrangement
                if (await context.HasActiveWorkArrangementAsync(workArrangement.EmployeeID))
                {
                    await context.EndWorkArrangementAsync(workArrangement.EmployeeID, workArrangement.StartDate.AddDays(-1));
                }

                workArrangement.CreatedAt = DateTime.UtcNow.AddHours(3); // Adjust to EAT
                workArrangement.UpdatedAt = DateTime.UtcNow.AddHours(3); // Adjust to EAT

                context.WorkArrangements.Add(workArrangement);
                await context.SaveChangesAsync();
                Console.WriteLine("[PayrollDbContextExtensions] Work arrangement created successfully.");
                return workArrangement;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PayrollDbContextExtensions] Error creating work arrangement for employee {workArrangement.EmployeeID}: {ex.Message}");
                throw new InvalidOperationException("Failed to create work arrangement.", ex);
            }
        }

        /// <summary>
        /// Gets active work arrangements by pension rate (replacing arrangement type)
        /// </summary>
        public static async Task<IReadOnlyList<WorkArrangement>> GetWorkArrangementsByPensionRateAsync(this PayrollDbContext context, decimal? pensionRate)
        {
            try
            {
                Console.WriteLine($"[PayrollDbContextExtensions] Retrieving work arrangements with pension rate {pensionRate}...");
                var query = context.WorkArrangements
                    .Include(wa => wa.Employee)
                    .Where(wa => wa.EndDate == null);

                if (pensionRate.HasValue)
                {
                    query = query.Where(wa => wa.PensionRate == pensionRate);
                }

                return await query
                    .OrderBy(wa => wa.Employee != null ? wa.Employee.FullName : string.Empty)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PayrollDbContextExtensions] Error retrieving work arrangements by pension rate {pensionRate}: {ex.Message}");
                throw new InvalidOperationException("Failed to retrieve work arrangements by pension rate.", ex);
            }
        }

        /// <summary>
        /// Gets work arrangements by date range
        /// </summary>
        public static async Task<IReadOnlyList<WorkArrangement>> GetWorkArrangementsByDateRangeAsync(this PayrollDbContext context, DateTime startDate, DateTime endDate)
        {
            try
            {
                Console.WriteLine($"[PayrollDbContextExtensions] Retrieving work arrangements for date range {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}...");
                return await context.WorkArrangements
                    .Include(wa => wa.Employee)
                    .Where(wa => wa.StartDate <= endDate && (wa.EndDate == null || wa.EndDate >= startDate))
                    .OrderBy(wa => wa.StartDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PayrollDbContextExtensions] Error retrieving work arrangements for date range: {ex.Message}");
                throw new InvalidOperationException("Failed to retrieve work arrangements by date range.", ex);
            }
        }

        /// <summary>
        /// Gets employees without work arrangements
        /// </summary>
        public static async Task<IReadOnlyList<Employee>> GetEmployeesWithoutWorkArrangementsAsync(this PayrollDbContext context)
        {
            try
            {
                Console.WriteLine("[PayrollDbContextExtensions] Retrieving employees without active work arrangements...");
                return await context.Employees
                    .Where(e => !context.WorkArrangements.Any(wa => wa.EmployeeID == e.EmployeeID && wa.EndDate == null))
                    .OrderBy(e => e.FullName)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PayrollDbContextExtensions] Error retrieving employees without work arrangements: {ex.Message}");
                throw new InvalidOperationException("Failed to retrieve employees without work arrangements.", ex);
            }
        }

        /// <summary>
        /// Validates work arrangement data
        /// </summary>
        public static async Task<(bool IsValid, List<string> Errors)> ValidateWorkArrangementAsync(this PayrollDbContext context, WorkArrangement workArrangement)
        {
            try
            {
                Console.WriteLine($"[PayrollDbContextExtensions] Validating work arrangement for employee {workArrangement.EmployeeID}...");
                var errors = new List<string>();

                // Check if employee exists
                var employee = await context.Employees.FindAsync(workArrangement.EmployeeID);
                if (employee == null)
                    errors.Add("Employee not found");

                // Business rule validations
                if (workArrangement.EndDate.HasValue && workArrangement.EndDate <= workArrangement.StartDate)
                    errors.Add("End date must be after start date");

                if (workArrangement.PensionRate.HasValue && (workArrangement.PensionRate < 0 || workArrangement.PensionRate > 100))
                    errors.Add("Pension rate must be between 0 and 100");

                if (workArrangement.StandardDailyHours.HasValue && workArrangement.StandardDailyHours < 0)
                    errors.Add("Standard daily hours cannot be negative");

                Console.WriteLine($"[PayrollDbContextExtensions] Validation completed with {errors.Count} errors.");
                return (errors.Count == 0, errors);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PayrollDbContextExtensions] Error validating work arrangement for employee {workArrangement.EmployeeID}: {ex.Message}");
                throw new InvalidOperationException("Failed to validate work arrangement.", ex);
            }
        }
    }
}