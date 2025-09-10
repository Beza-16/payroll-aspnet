// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
// using payroll.web.Data;
// using payroll.web.Models;
// using payroll.web.Services;
// using PayrollSystem.DTOs;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;

// namespace PayrollSystem.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     public class DeductionController : ControllerBase
//     {
//         private readonly PayrollDbContext _context;
//         private readonly IDeductionService _deductionService;

//         public DeductionController(PayrollDbContext context, IDeductionService deductionService)
//         {
//             _context = context ?? throw new ArgumentNullException(nameof(context));
//             _deductionService = deductionService ?? throw new ArgumentNullException(nameof(deductionService));
//         }

//         [AllowAnonymous]
//         [HttpGet]
//         public async Task<ActionResult<IEnumerable<object>>> GetDeductions()
//         {
//             try
//             {
//                 var deductions = await _context.Deductions
//                     .Include(d => d.Employee)
//                     .Include(d => d.Period)
//                     .Include(d => d.DeductionType)
//                     .ToListAsync();

//                 var result = deductions.Select(d => new
//                 {
//                     DeductionID = d.DeductionID,
//                     EmployeeID = d.EmployeeID,
//                     PeriodID = d.PeriodID,
//                     DeductionTypeID = d.DeductionTypeID,
//                     EmployeeName = d.Employee != null ? d.Employee.FullName ?? "N/A" : "N/A", // Explicit null check
//                     PeriodName = d.Period != null ? d.Period.PeriodName ?? "N/A" : "N/A",    // Explicit null check
//                     DeductionTypeName = d.DeductionType != null ? d.DeductionType.DeductionTypeName ?? "N/A" : "N/A", // Explicit null check
//                     Amount = d.Amount,
//                     StartDate = d.StartDate,
//                     EndDate = d.EndDate,
//                     Status = d.Status,
//                     Remarks = d.Remarks,
//                     CreatedAt = d.CreatedAt,
//                     UpdatedAt = d.UpdatedAt
//                 }).ToList();

//                 return Ok(result);
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine($"Error in GetDeductions: {ex.Message}\nStackTrace: {ex.StackTrace}");
//                 return StatusCode(500, new { error = "Internal server error", details = ex.Message });
//             }
//         }

//         [AllowAnonymous]
//         [HttpGet("{id}")]
//         public async Task<ActionResult<object>> GetDeduction(Guid id)
//         {
//             try
//             {
//                 var deduction = await _context.Deductions
//                     .Include(d => d.Employee)
//                     .Include(d => d.Period)
//                     .Include(d => d.DeductionType)
//                     .FirstOrDefaultAsync(d => d.DeductionID == id);

//                 if (deduction == null)
//                     return NotFound(new { error = $"Deduction with ID {id} not found." });

//                 var result = new
//                 {
//                     DeductionID = deduction.DeductionID,
//                     EmployeeID = deduction.EmployeeID,
//                     PeriodID = deduction.PeriodID,
//                     DeductionTypeID = deduction.DeductionTypeID,
//                     EmployeeName = deduction.Employee != null ? deduction.Employee.FullName ?? "N/A" : "N/A",
//                     PeriodName = deduction.Period != null ? deduction.Period.PeriodName ?? "N/A" : "N/A",
//                     DeductionTypeName = deduction.DeductionType != null ? deduction.DeductionType.DeductionTypeName ?? "N/A" : "N/A",
//                     Amount = deduction.Amount,
//                     StartDate = deduction.StartDate,
//                     EndDate = deduction.EndDate,
//                     Status = deduction.Status,
//                     Remarks = deduction.Remarks,
//                     CreatedAt = deduction.CreatedAt,
//                     UpdatedAt = deduction.UpdatedAt
//                 };

//                 return Ok(result);
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine($"Error in GetDeduction: {ex.Message}\nStackTrace: {ex.StackTrace}");
//                 return StatusCode(500, new { error = "Internal server error", details = ex.Message });
//             }
//         }

//         [HttpPost]
//         public async Task<ActionResult<DeductionDto>> CreateDeduction(DeductionDto dto)
//         {
//             try
//             {
//                 var createdDeduction = await _deductionService.CreateDeductionAsync(dto);
//                 return CreatedAtAction(nameof(GetDeduction), new { id = createdDeduction.DeductionID }, createdDeduction);
//             }
//             catch (ArgumentException ex)
//             {
//                 return BadRequest(ex.Message);
//             }
//         }

//         [HttpPut("{id}")]
//         public async Task<IActionResult> UpdateDeduction(Guid id, DeductionDto dto)
//         {
//             var success = await _deductionService.UpdateDeductionAsync(id, dto);
//             if (!success)
//                 return BadRequest("Unable to update deduction.");
//             return NoContent();
//         }

//         [HttpDelete("{id}")]
//         public async Task<IActionResult> DeleteDeduction(Guid id)
//         {
//             var success = await _deductionService.DeleteDeductionAsync(id);
//             if (!success)
//                 return NotFound("Deduction not found.");
//             return NoContent();
//         }
//     }
// }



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

namespace PayrollSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeductionController : ControllerBase
    {
        private readonly PayrollDbContext _context;
        private readonly IDeductionService _deductionService;

        public DeductionController(PayrollDbContext context, IDeductionService deductionService)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _deductionService = deductionService ?? throw new ArgumentNullException(nameof(deductionService));
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetDeductions()
        {
            try
            {
                var deductions = await _context.Deductions
                    .Include(d => d.Employee)
                    .Include(d => d.Period)
                    .Include(d => d.DeductionType)
                    .ToListAsync();

                var result = deductions.Select(d => new
                {
                    DeductionID = d.DeductionID,
                    EmployeeID = d.EmployeeID,
                    PeriodID = d.PeriodID,
                    DeductionTypeID = d.DeductionTypeID,
                    EmployeeName = d.Employee != null ? d.Employee.FullName ?? "N/A" : "N/A",
                    PeriodName = d.Period != null ? d.Period.PeriodName ?? "N/A" : "N/A",
                    DeductionTypeName = d.DeductionType != null ? d.DeductionType.DeductionTypeName ?? "N/A" : "N/A",
                    Amount = d.Amount,
                    IsFixedAmount = d.DeductionType != null ? d.DeductionType.IsFixedAmount : true,
                    CalculationRule = d.DeductionType != null ? d.DeductionType.CalculationRule ?? "N/A" : "N/A",
                    StartDate = d.StartDate,
                    EndDate = d.EndDate,
                    Status = d.Status ?? "Draft",
                    Remarks = d.Remarks,
                    CreatedAt = d.CreatedAt,
                    UpdatedAt = d.UpdatedAt
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetDeductions: {ex.Message}\nStackTrace: {ex.StackTrace}");
                return StatusCode(500, new { error = "Internal server error", details = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetDeduction(Guid id)
        {
            try
            {
                var deduction = await _context.Deductions
                    .Include(d => d.Employee)
                    .Include(d => d.Period)
                    .Include(d => d.DeductionType)
                    .FirstOrDefaultAsync(d => d.DeductionID == id);

                if (deduction == null)
                    return NotFound(new { error = $"Deduction with ID {id} not found." });

                var result = new
                {
                    DeductionID = deduction.DeductionID,
                    EmployeeID = deduction.EmployeeID,
                    PeriodID = deduction.PeriodID,
                    DeductionTypeID = deduction.DeductionTypeID,
                    EmployeeName = deduction.Employee != null ? deduction.Employee.FullName ?? "N/A" : "N/A",
                    PeriodName = deduction.Period != null ? deduction.Period.PeriodName ?? "N/A" : "N/A",
                    DeductionTypeName = deduction.DeductionType != null ? deduction.DeductionType.DeductionTypeName ?? "N/A" : "N/A",
                    Amount = deduction.Amount,
                    IsFixedAmount = deduction.DeductionType != null ? deduction.DeductionType.IsFixedAmount : true,
                    CalculationRule = deduction.DeductionType != null ? deduction.DeductionType.CalculationRule ?? "N/A" : "N/A",
                    StartDate = deduction.StartDate,
                    EndDate = deduction.EndDate,
                    Status = deduction.Status ?? "Draft",
                    Remarks = deduction.Remarks,
                    CreatedAt = deduction.CreatedAt,
                    UpdatedAt = deduction.UpdatedAt
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetDeduction: {ex.Message}\nStackTrace: {ex.StackTrace}");
                return StatusCode(500, new { error = "Internal server error", details = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<DeductionDto>> CreateDeduction(DeductionDto dto)
        {
            try
            {
                var createdDeduction = await _deductionService.CreateDeductionAsync(dto);
                return CreatedAtAction(nameof(GetDeduction), new { id = createdDeduction.DeductionID }, createdDeduction);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDeduction(Guid id, DeductionDto dto)
        {
            try
            {
                var success = await _deductionService.UpdateDeductionAsync(id, dto);
                if (!success)
                    return BadRequest("Unable to update deduction.");
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDeduction(Guid id)
        {
            var success = await _deductionService.DeleteDeductionAsync(id);
            if (!success)
                return NotFound("Deduction not found.");
            return NoContent();
        }

        [HttpPut("{id}/approve")]
        public async Task<IActionResult> ApproveDeduction(Guid id)
        {
            try
            {
                var deduction = await _context.Deductions.FindAsync(id);
                if (deduction == null)
                    return NotFound("Deduction not found.");

                if (deduction.Status != "Draft" && deduction.Status != "Pending Approval")
                    return BadRequest("Only Draft or Pending Approval deductions can be approved.");

                deduction.Status = "Approved";
                deduction.UpdatedAt = DateTime.UtcNow.AddHours(3);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ApproveDeduction: {ex.Message}\nStackTrace: {ex.StackTrace}");
                return StatusCode(500, new { error = "Internal server error", details = ex.Message });
            }
        }
    }
}