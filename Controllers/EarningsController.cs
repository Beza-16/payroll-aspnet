using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using payroll.web.Data;
using payroll.web.Services;
using PayrollSystem.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PayrollSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EarningsController : ControllerBase
    {
        private readonly PayrollDbContext _context;
        private readonly IEarningsService _earningsService;

        public EarningsController(PayrollDbContext context, IEarningsService earningsService)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _earningsService = earningsService ?? throw new ArgumentNullException(nameof(earningsService));
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetEarnings()
        {
            try
            {
                var earnings = await _earningsService.GetEarningsAsync();
                var result = earnings.Select(e => new
                {
                    EarningID = e.EarningID,
                    EmployeeID = e.EmployeeID,
                    PeriodID = e.PeriodID,
                    EarningTypeID = e.EarningTypeID,
                    EmployeeName = _context.Employees.Find(e.EmployeeID)?.FullName ?? "N/A",
                    PeriodName = _context.Periods.Find(e.PeriodID)?.PeriodName ?? "N/A",
                    EarningTypeName = _context.EarningTypes.Find(e.EarningTypeID)?.EarningTypeName ?? "N/A",
                    Amount = e.Amount,
                    Taxability = e.Taxability ?? "Taxable",
                    TaxableRate = e.TaxableRate,
                    IsBasic = e.IsBasic,
                    StartDate = e.StartDate,
                    EndDate = e.EndDate,
                    Status = e.Status ?? "Draft",
                    Remarks = e.Remarks,
                    CreatedAt = e.CreatedAt,
                    UpdatedAt = e.UpdatedAt,
                    IsFixedAmount = _context.EarningTypes.Find(e.EarningTypeID)?.IsFixedAmount ?? true,
                    CalculationRule = _context.EarningTypes.Find(e.EarningTypeID)?.CalculationRule ?? "N/A"
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetEarnings: {ex.Message}\nStackTrace: {ex.StackTrace}");
                return StatusCode(500, new { error = "Internal server error", details = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetEarning(Guid id)
        {
            try
            {
                var earning = await _earningsService.GetEarningAsync(id);
                if (earning == null)
                    return NotFound(new { error = $"Earning with ID {id} not found." });

                var result = new
                {
                    EarningID = earning.EarningID,
                    EmployeeID = earning.EmployeeID,
                    PeriodID = earning.PeriodID,
                    EarningTypeID = earning.EarningTypeID,
                    EmployeeName = _context.Employees.Find(earning.EmployeeID)?.FullName ?? "N/A",
                    PeriodName = _context.Periods.Find(earning.PeriodID)?.PeriodName ?? "N/A",
                    EarningTypeName = _context.EarningTypes.Find(earning.EarningTypeID)?.EarningTypeName ?? "N/A",
                    Amount = earning.Amount,
                    Taxability = earning.Taxability ?? "Taxable",
                    TaxableRate = earning.TaxableRate,
                    IsBasic = earning.IsBasic,
                    StartDate = earning.StartDate,
                    EndDate = earning.EndDate,
                    Status = earning.Status ?? "Draft",
                    Remarks = earning.Remarks,
                    CreatedAt = earning.CreatedAt,
                    UpdatedAt = earning.UpdatedAt,
                    IsFixedAmount = _context.EarningTypes.Find(earning.EarningTypeID)?.IsFixedAmount ?? true,
                    CalculationRule = _context.EarningTypes.Find(earning.EarningTypeID)?.CalculationRule ?? "N/A"
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetEarning: {ex.Message}\nStackTrace: {ex.StackTrace}");
                return StatusCode(500, new { error = "Internal server error", details = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<EarningsDto>> CreateEarning(EarningsDto dto)
        {
            try
            {
                var earningType = await _context.EarningTypes.FindAsync(dto.EarningTypeID);
                if (earningType == null)
                    return BadRequest("Invalid EarningTypeID.");

                if (earningType.IsFixedAmount && dto.Amount <= 0)
                    return BadRequest("Amount must be greater than zero for fixed amount types.");

                var createdEarning = await _earningsService.CreateEarningAsync(dto);
                return CreatedAtAction(nameof(GetEarning), new { id = createdEarning.EarningID }, createdEarning);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in CreateEarning: {ex.Message}\nStackTrace: {ex.StackTrace}");
                return StatusCode(500, new { error = "Internal server error", details = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEarning(Guid id, EarningsDto dto)
        {
            try
            {
                var earningType = await _context.EarningTypes.FindAsync(dto.EarningTypeID);
                if (earningType == null)
                    return BadRequest("Invalid EarningTypeID.");

                if (earningType.IsFixedAmount && dto.Amount <= 0)
                    return BadRequest("Amount must be greater than zero for fixed amount types.");

                var success = await _earningsService.UpdateEarningAsync(id, dto);
                if (!success)
                    return BadRequest("Unable to update earning.");
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UpdateEarning: {ex.Message}\nStackTrace: {ex.StackTrace}");
                return StatusCode(500, new { error = "Internal server error", details = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEarning(Guid id)
        {
            try
            {
                var success = await _earningsService.DeleteEarningAsync(id);
                if (!success)
                    return NotFound("Earning not found.");
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in DeleteEarning: {ex.Message}\nStackTrace: {ex.StackTrace}");
                return StatusCode(500, new { error = "Internal server error", details = ex.Message });
            }
        }

        [HttpPut("{id}/approve")]
        public async Task<IActionResult> ApproveEarning(Guid id)
        {
            try
            {
                var earning = await _context.Earnings.FindAsync(id);
                if (earning == null)
                    return NotFound("Earning not found.");

                if (earning.Status != "Draft" && earning.Status != "Pending Approval")
                    return BadRequest("Only Draft or Pending Approval earnings can be approved.");

                earning.Status = "Approved";
                earning.UpdatedAt = DateTime.UtcNow.AddHours(3);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ApproveEarning: {ex.Message}\nStackTrace: {ex.StackTrace}");
                return StatusCode(500, new { error = "Internal server error", details = ex.Message });
            }
        }
    }
}