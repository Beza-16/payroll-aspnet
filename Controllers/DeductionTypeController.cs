using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using payroll.web.Data;
using payroll.web.Models;
using PayrollSystem.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PayrollSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeductionTypeController : ControllerBase
    {
        private readonly PayrollDbContext _context;

        public DeductionTypeController(PayrollDbContext context)
        {
            _context = context;
        }

        // GET: api/DeductionType
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DeductionTypeDto>>> GetDeductionTypes()
        {
            var deductionTypes = await _context.DeductionTypes
                .Select(dt => new DeductionTypeDto
                {
                    DeductionTypeID = dt.DeductionTypeID,
                    DeductionTypeName = dt.DeductionTypeName,
                    IsTaxable = dt.IsTaxable,
                    Description = dt.Description,
                    CalculationRule = dt.CalculationRule,
                    IsFixedAmount = dt.IsFixedAmount,
                    CreatedAt = dt.CreatedAt,
                    UpdatedAt = dt.UpdatedAt
                })
                .ToListAsync();
            return Ok(deductionTypes);
        }

        // GET: api/DeductionType/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<DeductionTypeDto>> GetDeductionType(Guid id)
        {
            var deductionType = await _context.DeductionTypes.FindAsync(id);
            if (deductionType == null)
                return NotFound("DeductionType not found.");

            var dto = new DeductionTypeDto
            {
                DeductionTypeID = deductionType.DeductionTypeID,
                DeductionTypeName = deductionType.DeductionTypeName,
                IsTaxable = deductionType.IsTaxable,
                Description = deductionType.Description,
                CalculationRule = deductionType.CalculationRule,
                IsFixedAmount = deductionType.IsFixedAmount,
                CreatedAt = deductionType.CreatedAt,
                UpdatedAt = deductionType.UpdatedAt
            };
            return Ok(dto);
        }

        // POST: api/DeductionType
        [HttpPost]
        public async Task<ActionResult<DeductionTypeDto>> CreateDeductionType(DeductionTypeDto dto)
        {
            if (string.IsNullOrEmpty(dto.DeductionTypeName))
                return BadRequest("DeductionTypeName is required.");
            if (dto.IsFixedAmount && !string.IsNullOrEmpty(dto.CalculationRule))
                return BadRequest("Fixed deductions cannot have a CalculationRule.");
            if (!dto.IsFixedAmount && string.IsNullOrEmpty(dto.CalculationRule))
                return BadRequest("Non-fixed deductions require a CalculationRule.");

            var deductionType = new DeductionType
            {
                DeductionTypeID = Guid.NewGuid(),
                DeductionTypeName = dto.DeductionTypeName,
                IsTaxable = dto.IsTaxable,
                Description = dto.Description,
                CalculationRule = dto.CalculationRule,
                IsFixedAmount = dto.IsFixedAmount,
                CreatedAt = DateTime.UtcNow.AddHours(3), // EAT
                UpdatedAt = DateTime.UtcNow.AddHours(3)  // EAT
            };

            _context.DeductionTypes.Add(deductionType);
            await _context.SaveChangesAsync();

            dto.DeductionTypeID = deductionType.DeductionTypeID;
            dto.CreatedAt = deductionType.CreatedAt;
            dto.UpdatedAt = deductionType.UpdatedAt;
            return CreatedAtAction(nameof(GetDeductionType), new { id = deductionType.DeductionTypeID }, dto);
        }

        // PUT: api/DeductionType/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDeductionType(Guid id, DeductionTypeDto dto)
        {
            if (id != dto.DeductionTypeID)
                return BadRequest("ID mismatch.");
            if (string.IsNullOrEmpty(dto.DeductionTypeName))
                return BadRequest("DeductionTypeName is required.");
            if (dto.IsFixedAmount && !string.IsNullOrEmpty(dto.CalculationRule))
                return BadRequest("Fixed deductions cannot have a CalculationRule.");
            if (!dto.IsFixedAmount && string.IsNullOrEmpty(dto.CalculationRule))
                return BadRequest("Non-fixed deductions require a CalculationRule.");

            var deductionType = await _context.DeductionTypes.FindAsync(id);
            if (deductionType == null)
                return NotFound("DeductionType not found.");

            deductionType.DeductionTypeName = dto.DeductionTypeName;
            deductionType.IsTaxable = dto.IsTaxable;
            deductionType.Description = dto.Description;
            deductionType.CalculationRule = dto.CalculationRule;
            deductionType.IsFixedAmount = dto.IsFixedAmount;
            deductionType.UpdatedAt = DateTime.UtcNow.AddHours(3); // EAT

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/DeductionType/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDeductionType(Guid id)
        {
            var deductionType = await _context.DeductionTypes.FindAsync(id);
            if (deductionType == null)
                return NotFound("DeductionType not found.");

            // Check if DeductionType is used in Deductions
            if (await _context.Deductions.AnyAsync(d => d.DeductionTypeID == id))
                return BadRequest("Cannot delete DeductionType; it is referenced in Deductions.");

            _context.DeductionTypes.Remove(deductionType);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}