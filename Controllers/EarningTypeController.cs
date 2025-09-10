using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using payroll.web.Data;
using payroll.web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PayrollSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EarningTypeController : ControllerBase
    {
        private readonly PayrollDbContext _context;

        public EarningTypeController(PayrollDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetEarningTypes()
        {
            try
            {
                var earningTypes = await _context.EarningTypes
                    .Select(et => new
                    {
                        EarningTypeID = et.EarningTypeID,
                        EarningTypeName = et.EarningTypeName,
                        Description = et.Description,
                        IsTaxable = et.IsTaxable,
                        IsFixedAmount = et.IsFixedAmount,
                        CalculationRule = et.CalculationRule,
                        CreatedAt = et.CreatedAt,
                        UpdatedAt = et.UpdatedAt
                    })
                    .ToListAsync();
                return Ok(earningTypes);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetEarningTypes: {ex.Message}\nStackTrace: {ex.StackTrace}");
                return StatusCode(500, new { error = "Internal server error", details = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetEarningType(Guid id)
        {
            try
            {
                var earningType = await _context.EarningTypes
                    .Where(et => et.EarningTypeID == id)
                    .Select(et => new
                    {
                        EarningTypeID = et.EarningTypeID,
                        EarningTypeName = et.EarningTypeName,
                        Description = et.Description,
                        IsTaxable = et.IsTaxable,
                        IsFixedAmount = et.IsFixedAmount,
                        CalculationRule = et.CalculationRule,
                        CreatedAt = et.CreatedAt,
                        UpdatedAt = et.UpdatedAt
                    })
                    .FirstOrDefaultAsync();
                if (earningType == null)
                    return NotFound(new { error = $"Earning type with ID {id} not found." });
                return Ok(earningType);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetEarningType: {ex.Message}\nStackTrace: {ex.StackTrace}");
                return StatusCode(500, new { error = "Internal server error", details = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<EarningType>> CreateEarningType(EarningType earningType)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (string.IsNullOrWhiteSpace(earningType.EarningTypeName))
                    return BadRequest(new { error = "EarningTypeName is required." });

                if (await _context.EarningTypes.AnyAsync(et => et.EarningTypeName == earningType.EarningTypeName && et.EarningTypeID != earningType.EarningTypeID))
                    return BadRequest(new { error = "Earning type name must be unique." });

                if (earningType.IsFixedAmount && !string.IsNullOrEmpty(earningType.CalculationRule))
                    return BadRequest(new { error = "Fixed earning types cannot have a Calculation Rule." });

                earningType.EarningTypeID = Guid.NewGuid();
                earningType.CreatedAt = DateTime.UtcNow.AddHours(3); // EAT
                earningType.UpdatedAt = DateTime.UtcNow.AddHours(3);
                _context.EarningTypes.Add(earningType);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetEarningType), new { id = earningType.EarningTypeID }, earningType);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in CreateEarningType: {ex.Message}\nStackTrace: {ex.StackTrace}");
                return StatusCode(500, new { error = "Internal server error", details = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEarningType(Guid id, EarningType earningType)
        {
            try
            {
                if (id != earningType.EarningTypeID)
                    return BadRequest(new { error = "ID mismatch." });

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var existing = await _context.EarningTypes.FindAsync(id);
                if (existing == null)
                    return NotFound(new { error = $"Earning type with ID {id} not found." });

                if (await _context.EarningTypes.AnyAsync(et => et.EarningTypeName == earningType.EarningTypeName && et.EarningTypeID != id))
                    return BadRequest(new { error = "Earning type name must be unique." });

                if (earningType.IsFixedAmount && !string.IsNullOrEmpty(earningType.CalculationRule))
                    return BadRequest(new { error = "Fixed earning types cannot have a Calculation Rule." });

                existing.EarningTypeName = earningType.EarningTypeName;
                existing.Description = earningType.Description;
                existing.IsTaxable = earningType.IsTaxable;
                existing.IsFixedAmount = earningType.IsFixedAmount;
                existing.CalculationRule = earningType.IsFixedAmount ? null : earningType.CalculationRule;
                existing.UpdatedAt = DateTime.UtcNow.AddHours(3);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UpdateEarningType: {ex.Message}\nStackTrace: {ex.StackTrace}");
                return StatusCode(500, new { error = "Internal server error", details = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEarningType(Guid id)
        {
            try
            {
                var earningType = await _context.EarningTypes.FindAsync(id);
                if (earningType == null)
                    return NotFound(new { error = $"Earning type with ID {id} not found." });

                if (await _context.Earnings.AnyAsync(e => e.EarningTypeID == id))
                    return BadRequest(new { error = "Cannot delete earning type in use by earnings." });

                _context.EarningTypes.Remove(earningType);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in DeleteEarningType: {ex.Message}\nStackTrace: {ex.StackTrace}");
                return StatusCode(500, new { error = "Internal server error", details = ex.Message });
            }
        }
    }
}