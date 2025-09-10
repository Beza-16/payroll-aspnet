using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using payroll.web.Data;
using payroll.web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace payroll.web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkArrangementController : ControllerBase
    {
        private readonly PayrollDbContext _context;

        public WorkArrangementController(PayrollDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkArrangement>>> GetWorkArrangements()
        {
            return await _context.WorkArrangements
                .Include(wa => wa.Employee)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WorkArrangement>> GetWorkArrangement(Guid id)
        {
            var workArrangement = await _context.WorkArrangements
                .Include(wa => wa.Employee)
                .FirstOrDefaultAsync(wa => wa.WorkArrangementID == id);

            if (workArrangement == null)
            {
                return NotFound();
            }

            return workArrangement;
        }

        [HttpPost]
        public async Task<ActionResult<WorkArrangement>> PostWorkArrangement(WorkArrangement workArrangement)
        {
            if (workArrangement.EndDate.HasValue && workArrangement.EndDate <= workArrangement.StartDate)
            {
                return BadRequest("EndDate must be after StartDate.");
            }

            if (workArrangement.PensionRate.HasValue && (workArrangement.PensionRate < 0 || workArrangement.PensionRate > 1))
            {
                return BadRequest("PensionRate must be between 0 and 1.");
            }

            if (workArrangement.StandardDailyHours.HasValue && (workArrangement.StandardDailyHours < 0 || workArrangement.StandardDailyHours > 24))
            {
                return BadRequest("StandardDailyHours must be between 0 and 24.");
            }

            var activeArrangements = await _context.WorkArrangements
                .Where(wa => wa.EmployeeID == workArrangement.EmployeeID && wa.EndDate == null)
                .ToListAsync();

            if (activeArrangements.Any() && workArrangement.EndDate == null)
            {
                return BadRequest("Employee already has an active arrangement.");
            }

            workArrangement.CreatedAt = DateTime.UtcNow.AddHours(3); // EAT
            workArrangement.UpdatedAt = DateTime.UtcNow.AddHours(3); // EAT
            _context.WorkArrangements.Add(workArrangement);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetWorkArrangement), new { id = workArrangement.WorkArrangementID }, workArrangement);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutWorkArrangement(Guid id, WorkArrangement workArrangement)
        {
            if (id != workArrangement.WorkArrangementID)
            {
                return BadRequest();
            }

            if (workArrangement.EndDate.HasValue && workArrangement.EndDate <= workArrangement.StartDate)
            {
                return BadRequest("EndDate must be after StartDate.");
            }

            if (workArrangement.PensionRate.HasValue && (workArrangement.PensionRate < 0 || workArrangement.PensionRate > 1))
            {
                return BadRequest("PensionRate must be between 0 and 1.");
            }

            if (workArrangement.StandardDailyHours.HasValue && (workArrangement.StandardDailyHours < 0 || workArrangement.StandardDailyHours > 24))
            {
                return BadRequest("StandardDailyHours must be between 0 and 24.");
            }

            workArrangement.UpdatedAt = DateTime.UtcNow.AddHours(3); // EAT
            _context.Entry(workArrangement).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.WorkArrangements.AnyAsync(e => e.WorkArrangementID == id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkArrangement(Guid id)
        {
            var workArrangement = await _context.WorkArrangements.FindAsync(id);
            if (workArrangement == null)
            {
                return NotFound();
            }

            _context.WorkArrangements.Remove(workArrangement);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}