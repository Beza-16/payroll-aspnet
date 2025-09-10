using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using payroll.web.Data;
using payroll.web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace payroll.web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShiftScheduleController : ControllerBase
    {
        private readonly PayrollDbContext _context;
        private readonly JsonSerializerOptions _jsonOptions;

        public ShiftScheduleController(PayrollDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _jsonOptions = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            Console.WriteLine("[ShiftScheduleController] Controller initialized at {0}", DateTime.UtcNow);
        }

        public class ShiftScheduleDTO
        {
            public Guid ShiftID { get; set; }
            public Guid EmployeeID { get; set; }
            public string ShiftType { get; set; } = string.Empty;
            public TimeSpan? StartTime { get; set; }
            public TimeSpan? EndTime { get; set; }
            public DateTime CreatedAt { get; set; }
            public DateTime UpdatedAt { get; set; }
        }

        [HttpGet]
        public async Task<ActionResult<object>> GetShiftSchedules(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                Console.WriteLine("[ShiftScheduleController] Querying shift schedules at {0}", DateTime.UtcNow);

                if (page < 1) page = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 10;

                var query = _context.ShiftSchedules
                    .AsNoTracking()
                    .Select(s => new
                    {
                        ShiftID = s.ShiftID,
                        EmployeeID = s.EmployeeID,
                        ShiftType = !string.IsNullOrWhiteSpace(s.ShiftType) ? s.ShiftType.Trim() : "Unspecified",
                        StartTime = s.StartTime ?? TimeSpan.Zero,
                        EndTime = s.EndTime ?? TimeSpan.Zero,
                        CreatedAt = s.CreatedAt,
                        UpdatedAt = s.UpdatedAt
                    })
                    .OrderByDescending(s => s.CreatedAt);

                var totalRecords = await query.CountAsync();
                var shiftSchedules = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                if (!shiftSchedules.Any())
                {
                    Console.WriteLine("[ShiftScheduleController] No shift schedules found at {0}", DateTime.UtcNow);
                    return Ok(new { Data = new List<object>(), TotalRecords = 0, Page = page, PageSize = pageSize, TotalPages = 0 });
                }

                var response = new
                {
                    Data = shiftSchedules,
                    TotalRecords = totalRecords,
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize)
                };

                Console.WriteLine($"[ShiftScheduleController] Fetched {shiftSchedules.Count} shift schedules successfully at {DateTime.UtcNow}");
                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorMessage = GetFullErrorMessage(ex);
                Console.WriteLine($"[ShiftScheduleController] GetShiftSchedules failed at {DateTime.UtcNow}: {errorMessage}");
                return StatusCode(500, new { error = "Error fetching shift schedules", details = errorMessage });
            }
        }

        [HttpGet("{shiftId:guid}")]
        public async Task<ActionResult<object>> GetShiftSchedule(Guid shiftId)
        {
            try
            {
                Console.WriteLine($"[ShiftScheduleController] Querying shift schedule with ShiftID: {shiftId} at {DateTime.UtcNow}");

                var shiftSchedule = await _context.ShiftSchedules
                    .AsNoTracking()
                    .Select(s => new
                    {
                        ShiftID = s.ShiftID,
                        EmployeeID = s.EmployeeID,
                        ShiftType = !string.IsNullOrWhiteSpace(s.ShiftType) ? s.ShiftType.Trim() : "Unspecified",
                        StartTime = s.StartTime ?? TimeSpan.Zero,
                        EndTime = s.EndTime ?? TimeSpan.Zero,
                        CreatedAt = s.CreatedAt,
                        UpdatedAt = s.UpdatedAt
                    })
                    .FirstOrDefaultAsync(s => s.ShiftID == shiftId);

                if (shiftSchedule == null)
                {
                    Console.WriteLine($"[ShiftScheduleController] ShiftSchedule with ShiftID '{shiftId}' not found at {DateTime.UtcNow}");
                    return NotFound(new { error = $"ShiftSchedule with ShiftID '{shiftId}' not found." });
                }

                Console.WriteLine($"[ShiftScheduleController] Found shift schedule: {JsonSerializer.Serialize(shiftSchedule, _jsonOptions)} at {DateTime.UtcNow}");
                return Ok(shiftSchedule);
            }
            catch (Exception ex)
            {
                var errorMessage = GetFullErrorMessage(ex);
                Console.WriteLine($"[ShiftScheduleController] GetShiftSchedule failed for {shiftId} at {DateTime.UtcNow}: {errorMessage}");
                return StatusCode(500, new { error = "Error fetching shift schedule", details = errorMessage });
            }
        }

        [HttpPost]
        public async Task<ActionResult<object>> PostShiftSchedule(ShiftScheduleDTO shiftScheduleDTO)
        {
            if (!ModelState.IsValid || shiftScheduleDTO.ShiftID == Guid.Empty || shiftScheduleDTO.EmployeeID == Guid.Empty)
            {
                return BadRequest(new { error = "ShiftID and EmployeeID are required.", timestamp = DateTime.UtcNow });
            }

            try
            {
                Console.WriteLine($"[ShiftScheduleController] Received POST request: {JsonSerializer.Serialize(shiftScheduleDTO, _jsonOptions)} at {DateTime.UtcNow}");

                var shiftSchedule = new ShiftSchedule
                {
                    ShiftID = shiftScheduleDTO.ShiftID,
                    EmployeeID = shiftScheduleDTO.EmployeeID,
                    ShiftType = shiftScheduleDTO.ShiftType.Trim(),
                    StartTime = shiftScheduleDTO.StartTime,
                    EndTime = shiftScheduleDTO.EndTime,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.ShiftSchedules.Add(shiftSchedule);
                await _context.SaveChangesAsync();

                var responseDTO = new ShiftScheduleDTO
                {
                    ShiftID = shiftSchedule.ShiftID,
                    EmployeeID = shiftSchedule.EmployeeID,
                    ShiftType = shiftSchedule.ShiftType,
                    StartTime = shiftSchedule.StartTime,
                    EndTime = shiftSchedule.EndTime,
                    CreatedAt = shiftSchedule.CreatedAt,
                    UpdatedAt = shiftSchedule.UpdatedAt
                };

                Console.WriteLine($"[ShiftScheduleController] Shift schedule saved successfully with ShiftID: {shiftSchedule.ShiftID} at {DateTime.UtcNow}");
                return CreatedAtAction(nameof(GetShiftSchedule), new { shiftId = shiftSchedule.ShiftID }, responseDTO);
            }
            catch (Exception ex)
            {
                var errorMessage = GetFullErrorMessage(ex);
                Console.WriteLine($"[ShiftScheduleController] PostShiftSchedule failed at {DateTime.UtcNow}: {errorMessage}\nData: {JsonSerializer.Serialize(shiftScheduleDTO, _jsonOptions)}");
                return StatusCode(500, new { error = "An error occurred while creating the shift schedule", details = errorMessage });
            }
        }

        [HttpPut("{shiftId:guid}")]
        public async Task<IActionResult> PutShiftSchedule(Guid shiftId, ShiftScheduleDTO shiftScheduleDTO)
        {
            if (shiftScheduleDTO.ShiftID == Guid.Empty || shiftScheduleDTO.EmployeeID == Guid.Empty)
            {
                return BadRequest(new { error = "ShiftID and EmployeeID are required.", timestamp = DateTime.UtcNow });
            }

            try
            {
                Console.WriteLine($"[ShiftScheduleController] Received PUT request for ShiftID: {shiftId} at {DateTime.UtcNow}");

                var shiftSchedule = await _context.ShiftSchedules
                    .FirstOrDefaultAsync(s => s.ShiftID == shiftId);
                if (shiftSchedule == null)
                {
                    Console.WriteLine($"[ShiftScheduleController] ShiftSchedule with ShiftID '{shiftId}' not found at {DateTime.UtcNow}");
                    return NotFound(new { error = $"ShiftSchedule with ShiftID '{shiftId}' not found." });
                }

                shiftSchedule.ShiftID = shiftScheduleDTO.ShiftID;
                shiftSchedule.EmployeeID = shiftScheduleDTO.EmployeeID;
                shiftSchedule.ShiftType = shiftScheduleDTO.ShiftType.Trim();
                shiftSchedule.StartTime = shiftScheduleDTO.StartTime;
                shiftSchedule.EndTime = shiftScheduleDTO.EndTime;
                shiftSchedule.UpdatedAt = DateTime.UtcNow;

                _context.Entry(shiftSchedule).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                var responseDTO = new ShiftScheduleDTO
                {
                    ShiftID = shiftSchedule.ShiftID,
                    EmployeeID = shiftSchedule.EmployeeID,
                    ShiftType = shiftSchedule.ShiftType,
                    StartTime = shiftSchedule.StartTime,
                    EndTime = shiftSchedule.EndTime,
                    CreatedAt = shiftSchedule.CreatedAt,
                    UpdatedAt = shiftSchedule.UpdatedAt
                };

                Console.WriteLine($"[ShiftScheduleController] Shift schedule updated successfully with ShiftID: {shiftId} at {DateTime.UtcNow}");
                return Ok(responseDTO);
            }
            catch (Exception ex)
            {
                var errorMessage = GetFullErrorMessage(ex);
                Console.WriteLine($"[ShiftScheduleController] PutShiftSchedule failed for {shiftId} at {DateTime.UtcNow}: {errorMessage}\nData: {JsonSerializer.Serialize(shiftScheduleDTO, _jsonOptions)}");
                return StatusCode(500, new { error = "An error occurred while updating the shift schedule", details = errorMessage });
            }
        }

        [HttpDelete("{shiftId:guid}")]
        public async Task<IActionResult> DeleteShiftSchedule(Guid shiftId)
        {
            try
            {
                Console.WriteLine($"[ShiftScheduleController] Received DELETE request for ShiftID: {shiftId} at {DateTime.UtcNow}");

                var shiftSchedule = await _context.ShiftSchedules
                    .FirstOrDefaultAsync(s => s.ShiftID == shiftId);
                if (shiftSchedule == null)
                {
                    Console.WriteLine($"[ShiftScheduleController] ShiftSchedule with ShiftID '{shiftId}' not found at {DateTime.UtcNow}");
                    return NotFound(new { error = $"ShiftSchedule with ShiftID '{shiftId}' not found." });
                }

                _context.ShiftSchedules.Remove(shiftSchedule);
                await _context.SaveChangesAsync();

                Console.WriteLine($"[ShiftScheduleController] Shift schedule deleted successfully with ShiftID: {shiftId} at {DateTime.UtcNow}");
                return NoContent();
            }
            catch (Exception ex)
            {
                var errorMessage = GetFullErrorMessage(ex);
                Console.WriteLine($"[ShiftScheduleController] DeleteShiftSchedule failed for {shiftId} at {DateTime.UtcNow}: {errorMessage}");
                return StatusCode(500, new { error = "An error occurred while deleting the shift schedule", details = errorMessage });
            }
        }

        private static string GetFullErrorMessage(Exception ex)
        {
            var message = ex.Message;
            var inner = ex.InnerException;
            while (inner != null)
            {
                message += $" | Inner: {inner.Message}";
                inner = inner.InnerException;
            }
            return $"{message}\nStackTrace: {ex.StackTrace}";
        }
    }
}