using Microsoft.EntityFrameworkCore;
using payroll.web.Data;
using payroll.web.Models;
using PayrollSystem.DTOs;
using System;
using System.Threading.Tasks;

namespace payroll.web.Services
{
    public class EmployeeSalaryMappingService : IEmployeeSalaryMappingService
    {
        private readonly PayrollDbContext _context;

        public EmployeeSalaryMappingService(PayrollDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            Console.WriteLine("[EmployeeSalaryMappingService] Initialized with PayrollDbContext.");
        }

        public async Task ValidateAsync(EmployeeSalaryMappingDto dto, Guid? existingId = null)
        {
            try
            {
                Console.WriteLine($"[EmployeeSalaryMappingService] Validating EmployeeSalaryMappingDto for EmployeeID: {dto.EmployeeID}...");
                
                if (dto.EmployeeID == Guid.Empty)
                    throw new ArgumentException("Invalid EmployeeID.");

                if (dto.EarningID == null && dto.DeductionID == null)
                    throw new ArgumentException("Either EarningID or DeductionID must be provided.");

                if (dto.EarningID != null && dto.DeductionID != null)
                    throw new ArgumentException("Only one of EarningID or DeductionID can be provided.");

                if (dto.Amount < 0)
                    throw new ArgumentException("Amount cannot be negative.");

                if (dto.StartDate.HasValue && dto.EndDate.HasValue && dto.StartDate > dto.EndDate)
                    throw new ArgumentException("StartDate cannot be after EndDate.");

                var employee = await _context.Employees.FindAsync(dto.EmployeeID);
                if (employee == null)
                    throw new ArgumentException("Employee not found.");

                if (dto.EarningID.HasValue)
                {
                    var earning = await _context.Earnings.FindAsync(dto.EarningID);
                    if (earning == null)
                        throw new ArgumentException("Earning not found.");
                }

                if (dto.DeductionID.HasValue)
                {
                    var deduction = await _context.Deductions.FindAsync(dto.DeductionID);
                    if (deduction == null)
                        throw new ArgumentException("Deduction not found.");
                }

                Console.WriteLine("[EmployeeSalaryMappingService] Validation completed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EmployeeSalaryMappingService] Validation error: {ex.Message}");
                throw;
            }
        }

        public async Task<EmployeeSalaryMappingDto> CreateMappingAsync(EmployeeSalaryMappingDto dto)
        {
            try
            {
                await ValidateAsync(dto);

                var mapping = new EmployeeSalaryMapping
                {
                    MappingID = Guid.NewGuid(),
                    EmployeeID = dto.EmployeeID,
                    EarningID = dto.EarningID,
                    DeductionID = dto.DeductionID,
                    Amount = dto.Amount,
                    StartDate = dto.StartDate,
                    EndDate = dto.EndDate,
                    CreatedAt = DateTime.UtcNow.AddHours(3), // EAT
                    UpdatedAt = DateTime.UtcNow.AddHours(3)  // EAT
                };

                _context.EmployeeSalaryMappings.Add(mapping);
                await _context.SaveChangesAsync();

                dto.MappingID = mapping.MappingID;
                dto.CreatedAt = mapping.CreatedAt;
                dto.UpdatedAt = mapping.UpdatedAt;

                Console.WriteLine($"[EmployeeSalaryMappingService] Created mapping with ID: {mapping.MappingID}");
                return dto;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EmployeeSalaryMappingService] Error creating mapping: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateMappingAsync(Guid id, EmployeeSalaryMappingDto dto)
        {
            try
            {
                if (id != dto.MappingID)
                    return false;

                await ValidateAsync(dto, id);

                var mapping = await _context.EmployeeSalaryMappings.FindAsync(id);
                if (mapping == null)
                    return false;

                mapping.EmployeeID = dto.EmployeeID;
                mapping.EarningID = dto.EarningID;
                mapping.DeductionID = dto.DeductionID;
                mapping.Amount = dto.Amount;
                mapping.StartDate = dto.StartDate;
                mapping.EndDate = dto.EndDate;
                mapping.UpdatedAt = DateTime.UtcNow.AddHours(3); // EAT

                await _context.SaveChangesAsync();

                Console.WriteLine($"[EmployeeSalaryMappingService] Updated mapping with ID: {id}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EmployeeSalaryMappingService] Error updating mapping: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteMappingAsync(Guid id)
        {
            try
            {
                var mapping = await _context.EmployeeSalaryMappings.FindAsync(id);
                if (mapping == null)
                    return false;

                _context.EmployeeSalaryMappings.Remove(mapping);
                await _context.SaveChangesAsync();

                Console.WriteLine($"[EmployeeSalaryMappingService] Deleted mapping with ID: {id}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EmployeeSalaryMappingService] Error deleting mapping: {ex.Message}");
                throw;
            }
        }
    }
}