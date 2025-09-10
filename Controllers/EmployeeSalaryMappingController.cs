using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using payroll.web.Data;
using payroll.web.Models;
using payroll.web.Services;
using PayrollSystem.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace payroll.web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeSalaryMappingController : ControllerBase
    {
        private readonly PayrollDbContext _context;
        private readonly IEmployeeSalaryMappingService _mappingService;

        public EmployeeSalaryMappingController(PayrollDbContext context, IEmployeeSalaryMappingService mappingService)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _mappingService = mappingService ?? throw new ArgumentNullException(nameof(mappingService));
            Console.WriteLine("[EmployeeSalaryMappingController] Initialized with PayrollDbContext and IEmployeeSalaryMappingService.");
        }

        // GET: api/EmployeeSalaryMapping
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetMappings()
        {
            try
            {
                var mappings = await _context.EmployeeSalaryMappings
                    .Include(m => m.Employee)
                    .Include(m => m.Earning).ThenInclude(e => e.EarningType)
                    .Include(m => m.Deduction).ThenInclude(d => d.DeductionType)
                    .ToListAsync();

                var result = mappings.Select(m => new
                {
                    MappingID = m.MappingID,
                    EmployeeID = m.EmployeeID,
                    EmployeeName = m.Employee?.FullName ?? "N/A",
                    EarningTypeName = m.Earning?.EarningType?.EarningTypeName ?? "N/A",
                    DeductionTypeName = m.Deduction?.DeductionType?.DeductionTypeName ?? "N/A",
                    Amount = m.Amount,
                    StartDate = m.StartDate,
                    EndDate = m.EndDate,
                    CreatedAt = m.CreatedAt,
                    UpdatedAt = m.UpdatedAt
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EmployeeSalaryMappingController] Error fetching mappings: {ex.Message}");
                return StatusCode(500, new { error = "Error fetching mappings", details = ex.Message });
            }
        }

        // GET: api/EmployeeSalaryMapping/{employeeId}
        [AllowAnonymous]
        [HttpGet("{employeeId}")]
        public async Task<ActionResult<object>> GetEmployeeMappings(Guid employeeId)
        {
            try
            {
                var mappings = await _context.EmployeeSalaryMappings
                    .Include(m => m.Employee)
                    .Include(m => m.Earning).ThenInclude(e => e.EarningType)
                    .Include(m => m.Deduction).ThenInclude(d => d.DeductionType)
                    .Where(m => m.EmployeeID == employeeId)
                    .ToListAsync();

                if (!mappings.Any())
                    return NotFound(new { error = $"No mappings found for EmployeeID {employeeId}." });

                var earnings = mappings
                    .Where(m => m.EarningID != null)
                    .Select(m => new
                    {
                        EarningTypeName = m.Earning?.EarningType?.EarningTypeName ?? "N/A",
                        Amount = m.Amount,
                        StartDate = m.StartDate,
                        EndDate = m.EndDate
                    }).ToList();

                var deductions = mappings
                    .Where(m => m.DeductionID != null)
                    .Select(m => new
                    {
                        DeductionTypeName = m.Deduction?.DeductionType?.DeductionTypeName ?? "N/A",
                        Amount = m.Amount,
                        StartDate = m.StartDate,
                        EndDate = m.EndDate
                    }).ToList();

                var totalEarnings = earnings.Sum(e => e.Amount);
                var totalDeductions = deductions.Sum(d => d.Amount);
                var netSalary = totalEarnings - totalDeductions;

                var result = new
                {
                    EmployeeID = employeeId,
                    EmployeeName = mappings.FirstOrDefault()?.Employee?.FullName ?? "N/A",
                    Earnings = earnings,
                    Deductions = deductions,
                    Totals = new
                    {
                        TotalEarnings = totalEarnings,
                        TotalDeductions = totalDeductions,
                        NetSalary = netSalary
                    }
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EmployeeSalaryMappingController] Error fetching employee mappings: {ex.Message}");
                return StatusCode(500, new { error = "Error fetching employee mappings", details = ex.Message });
            }
        }

        // POST: api/EmployeeSalaryMapping
        [HttpPost]
        public async Task<ActionResult<EmployeeSalaryMappingDto>> PostMapping(EmployeeSalaryMappingDto dto)
        {
            try
            {
                var createdMapping = await _mappingService.CreateMappingAsync(dto);
                return CreatedAtAction(nameof(GetEmployeeMappings), new { employeeId = createdMapping.EmployeeID }, createdMapping);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"[EmployeeSalaryMappingController] Validation error creating mapping: {ex.Message}");
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EmployeeSalaryMappingController] Error creating mapping: {ex.Message}");
                return StatusCode(500, new { error = "Error creating mapping", details = ex.Message });
            }
        }

        // PUT: api/EmployeeSalaryMapping/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMapping(Guid id, EmployeeSalaryMappingDto dto)
        {
            try
            {
                var success = await _mappingService.UpdateMappingAsync(id, dto);
                if (!success)
                    return BadRequest(new { error = "Unable to update mapping." });
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"[EmployeeSalaryMappingController] Validation error updating mapping: {ex.Message}");
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EmployeeSalaryMappingController] Error updating mapping: {ex.Message}");
                return StatusCode(500, new { error = "Error updating mapping", details = ex.Message });
            }
        }

        // DELETE: api/EmployeeSalaryMapping/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMapping(Guid id)
        {
            try
            {
                var success = await _mappingService.DeleteMappingAsync(id);
                if (!success)
                    return NotFound(new { error = $"Mapping with ID {id} not found." });
                return NoContent();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EmployeeSalaryMappingController] Error deleting mapping: {ex.Message}");
                return StatusCode(500, new { error = "Error deleting mapping", details = ex.Message });
            }
        }
    }
}