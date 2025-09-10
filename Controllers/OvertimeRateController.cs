using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using payroll.web.Data;
using payroll.web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;

namespace payroll.web.Controllers
{
    /// <summary>
    /// API controller for managing overtime rates.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class OvertimeRateController : ControllerBase
    {
        private readonly PayrollDbContext _context;
        private readonly ILogger<OvertimeRateController> _logger;
        private readonly JsonSerializerOptions _jsonOptions;

        /// <summary>
        /// Initializes a new instance of the <see cref="OvertimeRateController"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        /// <param name="logger">The logger instance.</param>
        public OvertimeRateController(PayrollDbContext context, ILogger<OvertimeRateController> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _jsonOptions = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            _logger.LogInformation("OvertimeRateController initialized at {Time}", DateTime.UtcNow.AddHours(3)); // EAT time
        }

        /// <summary>
        /// Retrieves all overtime rates.
        /// </summary>
        /// <returns>A list of overtime rates.</returns>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<object>>> GetOvertimeRates()
        {
            try
            {
                _logger.LogInformation("Querying all overtime rates at {Time}", DateTime.UtcNow.AddHours(3));
                var overtimeRates = await _context.OvertimeRates
                    .AsNoTracking()
                    .Include(or => or.User)
                    .Select(or => new
                    {
                        overtimeRateID = or.OvertimeRateID,
                        dayType = or.DayType,
                        startTime = or.StartTime.ToString(@"hh\:mm"),
                        endTime = or.EndTime.ToString(@"hh\:mm"),
                        multiplier = or.Multiplier,
                        createdByName = or.User != null ? or.User.Username : "Unknown",
                        createdAt = or.CreatedAt,
                        updatedAt = or.UpdatedAt
                    })
                    .ToListAsync();

                _logger.LogInformation("Fetched {Count} overtime rates at {Time}", overtimeRates.Count, DateTime.UtcNow.AddHours(3));
                return Ok(overtimeRates); // Return empty array if no rates exist
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching overtime rates at {Time}", DateTime.UtcNow.AddHours(3));
                return StatusCode(500, new { error = "Error fetching overtime rates", details = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves an overtime rate by ID.
        /// </summary>
        /// <param name="id">The ID of the overtime rate.</param>
        /// <returns>The overtime rate details.</returns>
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<object>> GetOvertimeRate(Guid id)
        {
            if (id == Guid.Empty)
            {
                _logger.LogWarning("Invalid overtime rate ID: {Id}", id);
                return BadRequest(new { error = "Invalid overtime rate ID" });
            }

            try
            {
                _logger.LogInformation("Querying overtime rate with ID: {Id}", id);
                var overtimeRate = await _context.OvertimeRates
                    .AsNoTracking()
                    .Include(or => or.User)
                    .Where(or => or.OvertimeRateID == id)
                    .Select(or => new
                    {
                        overtimeRateID = or.OvertimeRateID,
                        dayType = or.DayType,
                        startTime = or.StartTime.ToString(@"hh\:mm"),
                        endTime = or.EndTime.ToString(@"hh\:mm"),
                        multiplier = or.Multiplier,
                        createdByName = or.User != null ? or.User.Username : "Unknown",
                        createdAt = or.CreatedAt,
                        updatedAt = or.UpdatedAt
                    })
                    .FirstOrDefaultAsync();

                if (overtimeRate == null)
                {
                    _logger.LogInformation("Overtime rate with ID {Id} not found", id);
                    return NotFound(new { message = $"Overtime rate with ID {id} not found." });
                }

                _logger.LogInformation("Fetched overtime rate with ID: {Id}", id);
                return Ok(overtimeRate);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching overtime rate with ID: {Id}", id);
                return StatusCode(500, new { error = "Error fetching overtime rate", details = ex.Message });
            }
        }

        /// <summary>
        /// Creates a new overtime rate.
        /// </summary>
        /// <param name="overtimeRateDto">The overtime rate data.</param>
        /// <returns>The created overtime rate with a 201 response.</returns>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<object>> PostOvertimeRate([FromBody] OvertimeRatePostDto overtimeRateDto)
        {
            if (overtimeRateDto == null || string.IsNullOrWhiteSpace(overtimeRateDto.DayType) || overtimeRateDto.Multiplier <= 0)
            {
                _logger.LogWarning("Invalid POST request: Overtime rate data is null or invalid.");
                return BadRequest(new { error = "Invalid overtime rate data." });
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray() ?? new[] { "Unknown error" }
                );
                _logger.LogWarning("Invalid model state for POST request: {Errors}", JsonSerializer.Serialize(errors, _jsonOptions));
                return BadRequest(new { errors });
            }

            try
            {
                // Extract current user ID from JWT token
                var currentUserId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value 
                    ?? throw new UnauthorizedAccessException("User ID not found in token"));
                var isAdmin = await _context.User.AnyAsync(u => u.UserID == currentUserId && u.RoleID == Guid.Parse("3BBB0200-87A6-4CE7-BC99-C2D7055627F5"));
                if (!isAdmin)
                {
                    _logger.LogWarning("User with ID {UserId} is not authorized as Admin.", currentUserId);
                    return Unauthorized(new { error = "Only admins can create overtime rates." });
                }

                // Validate time range, allowing overnight shifts for Normal day type
                var startTime = TimeSpan.Parse(overtimeRateDto.StartTime);
                var endTime = TimeSpan.Parse(overtimeRateDto.EndTime);
                if (overtimeRateDto.DayType != "Rest" && overtimeRateDto.DayType != "Public Holiday")
                {
                    bool isOvernight = startTime >= TimeSpan.FromHours(12) && endTime <= TimeSpan.FromHours(12);
                    if (!isOvernight && startTime >= endTime)
                    {
                        _logger.LogWarning("Invalid time range: StartTime {StartTime} is not before EndTime {EndTime}", overtimeRateDto.StartTime, overtimeRateDto.EndTime);
                        return BadRequest(new { error = "StartTime must be before EndTime for non-Rest/Public Holiday day types, unless it's an overnight shift." });
                    }
                }

                // Check for overlapping time ranges
                var overlapExists = await _context.OvertimeRates
                    .AnyAsync(or => or.DayType == overtimeRateDto.DayType &&
                                    ((or.StartTime <= endTime && or.EndTime >= startTime) ||
                                     (or.StartTime >= startTime && or.EndTime <= endTime)));
                if (overlapExists)
                {
                    _logger.LogWarning("Overlapping time range for DayType {DayType}", overtimeRateDto.DayType);
                    return BadRequest(new { error = "Time range overlaps with an existing overtime rate for this DayType." });
                }

                var overtimeRate = new OvertimeRate
                {
                    OvertimeRateID = Guid.NewGuid(),
                    DayType = overtimeRateDto.DayType.Trim(),
                    StartTime = startTime,
                    EndTime = endTime,
                    Multiplier = overtimeRateDto.Multiplier,
                    CreatedBy = currentUserId,
                    CreatedAt = DateTime.UtcNow.AddHours(3), // EAT time
                    UpdatedAt = null
                };

                _logger.LogInformation("Attempting to save overtime rate: {OvertimeRate}", JsonSerializer.Serialize(overtimeRate, _jsonOptions));
                _context.OvertimeRates.Add(overtimeRate);
                await _context.SaveChangesAsync();

                var result = new
                {
                    overtimeRate.OvertimeRateID,
                    overtimeRate.DayType,
                    startTime = overtimeRate.StartTime.ToString(@"hh\:mm"),
                    endTime = overtimeRate.EndTime.ToString(@"hh\:mm"),
                    overtimeRate.Multiplier,
                    createdByName = _context.User
                        .Where(u => u.UserID == overtimeRate.CreatedBy)
                        .Select(u => u.Username)
                        .FirstOrDefault() ?? "Unknown",
                    overtimeRate.CreatedAt,
                    overtimeRate.UpdatedAt
                };

                _logger.LogInformation("Overtime rate saved successfully with ID: {Id}", overtimeRate.OvertimeRateID);
                return CreatedAtAction(nameof(GetOvertimeRate), new { id = overtimeRate.OvertimeRateID }, result);
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Invalid JSON data in POST request.");
                return BadRequest(new { error = "Invalid JSON data", details = ex.Message });
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error creating overtime rate: {OvertimeRate}", JsonSerializer.Serialize(overtimeRateDto, _jsonOptions));
                return StatusCode(500, new { error = "Error creating overtime rate", details = ex.InnerException?.Message ?? ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogError(ex, "Unauthorized access for creating overtime rate.");
                return Unauthorized(new { error = "Unauthorized access", details = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error creating overtime rate: {OvertimeRate}", JsonSerializer.Serialize(overtimeRateDto, _jsonOptions));
                return StatusCode(500, new { error = "Unexpected error", details = ex.Message });
            }
        }

        /// <summary>
        /// Updates an existing overtime rate.
        /// </summary>
        /// <param name="id">The ID of the overtime rate.</param>
        /// <param name="overtimeRateDto">The updated overtime rate data.</param>
        /// <returns>A 200 response if successful.</returns>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PutOvertimeRate(Guid id, [FromBody] OvertimeRatePostDto overtimeRateDto)
        {
            if (id == Guid.Empty || overtimeRateDto == null || string.IsNullOrWhiteSpace(overtimeRateDto.DayType) || overtimeRateDto.Multiplier <= 0)
            {
                _logger.LogWarning("Invalid PUT request: Invalid ID {Id} or overtime rate data.", id);
                return BadRequest(new { error = "Invalid overtime rate ID or data." });
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray() ?? new[] { "Unknown error" }
                );
                _logger.LogWarning("Invalid model state for PUT request: {Errors}", JsonSerializer.Serialize(errors, _jsonOptions));
                return BadRequest(new { errors });
            }

            try
            {
                var currentUserId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value 
                    ?? throw new UnauthorizedAccessException("User ID not found in token"));
                var isAdmin = await _context.User.AnyAsync(u => u.UserID == currentUserId && u.RoleID == Guid.Parse("3BBB0200-87A6-4CE7-BC99-C2D7055627F5"));
                if (!isAdmin)
                {
                    _logger.LogWarning("User with ID {UserId} is not authorized as Admin.", currentUserId);
                    return Unauthorized(new { error = "Only admins can update overtime rates." });
                }

                var overtimeRate = await _context.OvertimeRates.FirstOrDefaultAsync(or => or.OvertimeRateID == id);
                if (overtimeRate == null)
                {
                    _logger.LogWarning("Overtime rate with ID {Id} not found.", id);
                    return NotFound(new { error = $"Overtime rate with ID {id} not found." });
                }

                var startTime = TimeSpan.Parse(overtimeRateDto.StartTime);
                var endTime = TimeSpan.Parse(overtimeRateDto.EndTime);
                if (overtimeRateDto.DayType != "Rest" && overtimeRateDto.DayType != "Public Holiday")
                {
                    bool isOvernight = startTime >= TimeSpan.FromHours(12) && endTime <= TimeSpan.FromHours(12);
                    if (!isOvernight && startTime >= endTime)
                    {
                        _logger.LogWarning("Invalid time range: StartTime {StartTime} is not before EndTime {EndTime}", overtimeRateDto.StartTime, overtimeRateDto.EndTime);
                        return BadRequest(new { error = "StartTime must be before EndTime for non-Rest/Public Holiday day types, unless it's an overnight shift." });
                    }
                }

                var overlapExists = await _context.OvertimeRates
                    .AnyAsync(or => or.OvertimeRateID != id &&
                                    or.DayType == overtimeRateDto.DayType &&
                                    ((or.StartTime <= endTime && or.EndTime >= startTime) ||
                                     (or.StartTime >= startTime && or.EndTime <= endTime)));
                if (overlapExists)
                {
                    _logger.LogWarning("Overlapping time range for DayType {DayType}", overtimeRateDto.DayType);
                    return BadRequest(new { error = "Time range overlaps with an existing overtime rate for this DayType." });
                }

                overtimeRate.DayType = overtimeRateDto.DayType.Trim();
                overtimeRate.StartTime = startTime;
                overtimeRate.EndTime = endTime;
                overtimeRate.Multiplier = overtimeRateDto.Multiplier;
                overtimeRate.UpdatedAt = DateTime.UtcNow.AddHours(3); // EAT time

                _logger.LogInformation("Updating overtime rate: {OvertimeRate}", JsonSerializer.Serialize(overtimeRate, _jsonOptions));
                _context.Entry(overtimeRate).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                var result = new
                {
                    overtimeRate.OvertimeRateID,
                    overtimeRate.DayType,
                    startTime = overtimeRate.StartTime.ToString(@"hh\:mm"),
                    endTime = overtimeRate.EndTime.ToString(@"hh\:mm"),
                    overtimeRate.Multiplier,
                    createdByName = _context.User
                        .Where(u => u.UserID == overtimeRate.CreatedBy)
                        .Select(u => u.Username)
                        .FirstOrDefault() ?? "Unknown",
                    overtimeRate.CreatedAt,
                    overtimeRate.UpdatedAt
                };

                _logger.LogInformation("Overtime rate updated successfully with ID: {Id}", id);
                return Ok(result);
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Invalid JSON data in PUT request.");
                return BadRequest(new { error = "Invalid JSON data", details = ex.Message });
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error updating overtime rate with ID: {Id}", id);
                return StatusCode(500, new { error = "Error updating overtime rate", details = ex.InnerException?.Message ?? ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogError(ex, "Unauthorized access for updating overtime rate with ID: {Id}", id);
                return Unauthorized(new { error = "Unauthorized access", details = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error updating overtime rate with ID: {Id}", id);
                return StatusCode(500, new { error = "Unexpected error", details = ex.Message });
            }
        }

        /// <summary>
        /// Deletes an overtime rate.
        /// </summary>
        /// <param name="id">The ID of the overtime rate.</param>
        /// <returns>A 204 response if successful.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteOvertimeRate(Guid id)
        {
            if (id == Guid.Empty)
            {
                _logger.LogWarning("Invalid DELETE request: Invalid ID {Id}", id);
                return BadRequest(new { error = "Invalid overtime rate ID." });
            }

            try
            {
                var overtimeRate = await _context.OvertimeRates.FirstOrDefaultAsync(or => or.OvertimeRateID == id);
                if (overtimeRate == null)
                {
                    _logger.LogWarning("Overtime rate with ID {Id} not found.", id);
                    return NotFound(new { error = $"Overtime rate with ID {id} not found." });
                }

                _logger.LogInformation("Deleting overtime rate with ID: {Id}", id);
                _context.OvertimeRates.Remove(overtimeRate);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Overtime rate deleted successfully with ID: {Id}", id);
                return NoContent();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error deleting overtime rate with ID: {Id}", id);
                return StatusCode(500, new { error = "Error deleting overtime rate", details = ex.InnerException?.Message ?? ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error deleting overtime rate with ID: {Id}", id);
                return StatusCode(500, new { error = "Unexpected error", details = ex.Message });
            }
        }
    }

    /// <summary>
    /// DTO for creating or updating an overtime rate.
    /// </summary>
    public class OvertimeRatePostDto
    {
        [Required(ErrorMessage = "DayType is required.")]
        [MaxLength(50, ErrorMessage = "DayType cannot exceed 50 characters.")]
        public string DayType { get; set; } = string.Empty;

        [Required(ErrorMessage = "StartTime is required.")]
        [RegularExpression(@"^([0-1][0-9]|2[0-3]):[0-5][0-9]$", ErrorMessage = "StartTime must be in HH:mm format.")]
        public string StartTime { get; set; } = string.Empty;

        [Required(ErrorMessage = "EndTime is required.")]
        [RegularExpression(@"^([0-1][0-9]|2[0-3]):[0-5][0-9]$", ErrorMessage = "EndTime must be in HH:mm format.")]
        public string EndTime { get; set; } = string.Empty;

        [Required(ErrorMessage = "Multiplier is required.")]
        [Range(0.01, 10.00, ErrorMessage = "Multiplier must be between 0.01 and 10.00.")]
        public decimal Multiplier { get; set; }
    }
}