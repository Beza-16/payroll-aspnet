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
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http; // For IFormFile
using System.IO; // For file saving

namespace payroll.web.Controllers
{
    /// <summary>
    /// API controller for managing leave requests.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveController : ControllerBase
    {
        private readonly PayrollDbContext _context;
        private readonly ILogger<LeaveController> _logger;
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly IWebHostEnvironment _environment;

        /// <summary>
        /// Initializes a new instance of the <see cref="LeaveController"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        /// <param name="logger">The logger instance.</param>
        /// <param name="environment">The hosting environment for file paths.</param>
        public LeaveController(PayrollDbContext context, ILogger<LeaveController> logger, IWebHostEnvironment environment)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _environment = environment ?? throw new ArgumentNullException(nameof(environment));
            _jsonOptions = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            _logger.LogInformation("LeaveController initialized at {Time}", DateTime.UtcNow.AddHours(3)); // EAT time
        }

        /// <summary>
        /// Retrieves all leave requests for an employee.
        /// </summary>
        /// <param name="employeeId">The ID of the employee.</param>
        /// <returns>A list of leave requests for the employee.</returns>
        [HttpGet("my-leaves/{employeeId}")]
        [Authorize(Roles = "Employee")]
        public async Task<ActionResult<IEnumerable<object>>> GetMyLeaves(Guid employeeId)
        {
            if (employeeId == Guid.Empty)
            {
                _logger.LogWarning("Invalid employee ID: {Id}", employeeId);
                return BadRequest(new { error = "Invalid employee ID" });
            }

            try
            {
                _logger.LogInformation("Querying leave requests for employee ID: {Id}", employeeId);
                var leaves = await _context.Leaves
                    .AsNoTracking()
                    .Where(l => l.EmployeeID == employeeId)
                    .Include(l => l.Employee)
                    .Include(l => l.LeaveType)
                    .Select(l => new
                    {
                        l.LeaveID,
                        l.EmployeeID,
                        EmployeeName = l.Employee != null ? l.Employee.FullName : "Unknown",
                        l.LeaveTypeID,
                        LeaveTypeName = l.LeaveType != null ? l.LeaveType.Name : "Unknown",
                        l.StartDate,
                        l.EndDate,
                        l.NumberOfDays,
                        l.IsHalfDay,
                        l.LeaveDescription,
                        l.MedicalDocument,
                        l.AttachmentFilePath,
                        l.Status,
                        l.RejectionReason,
                        ApprovedByName = l.ApprovedBy.HasValue
                            ? _context.User
                                .Where(u => u.UserID == l.ApprovedBy)
                                .Select(u => u.Username)
                                .FirstOrDefault() ?? "Unknown"
                            : null,
                        l.CreatedAt,
                        l.UpdatedAt
                    })
                    .ToListAsync();

                if (!leaves.Any())
                {
                    _logger.LogInformation("No leave requests found for employee ID: {Id}", employeeId);
                    return NotFound(new { message = "No leave requests found for this employee." });
                }

                _logger.LogInformation("Fetched {Count} leave requests for employee ID: {Id}", leaves.Count, employeeId);
                return Ok(leaves);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching leave requests for employee ID: {Id}", employeeId);
                return StatusCode(500, new { error = "Error fetching leave requests", details = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves all pending leave requests for admin review.
        /// </summary>
        /// <returns>A list of pending leave requests.</returns>
        [HttpGet("pending")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<object>>> GetPendingLeaves()
        {
            try
            {
                _logger.LogInformation("Attempting to query all pending leave requests at {Time}", DateTime.UtcNow.AddHours(3));
                _logger.LogDebug("Current route: api/Leave/pending, User: {User}, Total Leaves in DB: {_context.Leaves.Count()}", User?.Identity?.Name ?? "Unauthenticated", await _context.Leaves.CountAsync());
                var leaves = await _context.Leaves
                    .AsNoTracking()
                    .Where(l => l.Status == 0) // Pending
                    .Include(l => l.Employee)
                    .Include(l => l.LeaveType)
                    .Select(l => new
                    {
                        l.LeaveID,
                        l.EmployeeID,
                        EmployeeName = l.Employee != null ? l.Employee.FullName : "Unknown",
                        l.LeaveTypeID,
                        LeaveTypeName = l.LeaveType != null ? l.LeaveType.Name : "Unknown",
                        l.StartDate,
                        l.EndDate,
                        l.NumberOfDays,
                        l.IsHalfDay,
                        l.LeaveDescription,
                        l.MedicalDocument,
                        l.AttachmentFilePath,
                        l.Status,
                        l.RejectionReason,
                        ApprovedByName = l.ApprovedBy.HasValue
                            ? _context.User
                                .Where(u => u.UserID == l.ApprovedBy)
                                .Select(u => u.Username)
                                .FirstOrDefault() ?? "Unknown"
                            : null,
                        l.CreatedAt,
                        l.UpdatedAt
                    })
                    .ToListAsync();

                if (!leaves.Any())
                {
                    _logger.LogInformation("No pending leave requests found at {Time}", DateTime.UtcNow.AddHours(3));
                    return NotFound(new { message = "No pending leave requests found." });
                }

                _logger.LogInformation("Fetched {Count} pending leave requests at {Time}", leaves.Count, DateTime.UtcNow.AddHours(3));
                return Ok(leaves);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching pending leave requests at {Time}", DateTime.UtcNow.AddHours(3));
                return StatusCode(500, new { error = "Error fetching pending leave requests", details = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves all leave requests (pending, approved, and rejected).
        /// </summary>
        /// <returns>A list of all leave requests.</returns>
        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<object>>> GetAllLeaves()
        {
            try
            {
                _logger.LogInformation("Attempting to query all leave requests at {Time}", DateTime.UtcNow.AddHours(3));
                _logger.LogDebug("Current route: api/Leave/all, User: {User}, Total Leaves in DB: {_context.Leaves.Count()}", User?.Identity?.Name ?? "Unauthenticated", await _context.Leaves.CountAsync());
                var leaves = await _context.Leaves
                    .AsNoTracking()
                    .Include(l => l.Employee)
                    .Include(l => l.LeaveType)
                    .Select(l => new
                    {
                        l.LeaveID,
                        l.EmployeeID,
                        EmployeeName = l.Employee != null ? l.Employee.FullName : "Unknown",
                        l.LeaveTypeID,
                        LeaveTypeName = l.LeaveType != null ? l.LeaveType.Name : "Unknown",
                        l.StartDate,
                        l.EndDate,
                        l.NumberOfDays,
                        l.IsHalfDay,
                        l.LeaveDescription,
                        l.MedicalDocument,
                        l.AttachmentFilePath,
                        l.Status,
                        l.RejectionReason,
                        ApprovedByName = l.ApprovedBy.HasValue
                            ? _context.User
                                .Where(u => u.UserID == l.ApprovedBy)
                                .Select(u => u.Username)
                                .FirstOrDefault() ?? "Unknown"
                            : null,
                        l.CreatedAt,
                        l.UpdatedAt
                    })
                    .ToListAsync();

                if (!leaves.Any())
                {
                    _logger.LogInformation("No leave requests found at {Time}", DateTime.UtcNow.AddHours(3));
                    return NotFound(new { message = "No leave requests found." });
                }

                _logger.LogInformation("Fetched {Count} leave requests at {Time}", leaves.Count, DateTime.UtcNow.AddHours(3));
                return Ok(leaves);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all leave requests at {Time}", DateTime.UtcNow.AddHours(3));
                return StatusCode(500, new { error = "Error fetching all leave requests", details = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves all available leave types.
        /// </summary>
        /// <returns>A list of leave types.</returns>
        [HttpGet("leave-types")]
        [Authorize(Roles = "Employee,Admin")]
        public async Task<ActionResult<IEnumerable<object>>> GetLeaveTypes()
        {
            try
            {
                _logger.LogInformation("Querying all leave types.");
                var leaveTypes = await _context.LeaveTypes
                    .AsNoTracking()
                    .Select(lt => new
                    {
                        lt.LeaveTypeID,
                        lt.Name
                    })
                    .ToListAsync();

                if (!leaveTypes.Any())
                {
                    _logger.LogInformation("No leave types found.");
                    return NotFound(new { message = "No leave types found." });
                }

                _logger.LogInformation("Fetched {Count} leave types.", leaveTypes.Count);
                return Ok(leaveTypes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching leave types.");
                return StatusCode(500, new { error = "Error fetching leave types", details = ex.Message });
            }
        }

        /// <summary>
        /// Creates a new leave request with optional file upload.
        /// </summary>
        /// <param name="leaveDto">The leave request data, including optional file.</param>
        /// <returns>The created leave request with a 201 response.</returns>
        [HttpPost]
        [Authorize(Roles = "Employee")]
        public async Task<ActionResult<object>> PostLeave([FromForm] LeavePostDto leaveDto)
        {
            if (leaveDto.EmployeeID == Guid.Empty || leaveDto.LeaveTypeID == Guid.Empty)
            {
                _logger.LogWarning("Invalid POST request: Leave data is null or invalid IDs.");
                return BadRequest(new { error = "EmployeeID and LeaveTypeID are required." });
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
                var employeeExists = await _context.Employees.AnyAsync(e => e.EmployeeID == leaveDto.EmployeeID);
                var leaveTypeExists = await _context.LeaveTypes.AnyAsync(lt => lt.LeaveTypeID == leaveDto.LeaveTypeID);
                if (!employeeExists || !leaveTypeExists)
                {
                    _logger.LogWarning("Invalid EmployeeID {EmployeeId} or LeaveTypeID {LeaveTypeId}", leaveDto.EmployeeID, leaveDto.LeaveTypeID);
                    return BadRequest(new { error = "Invalid EmployeeID or LeaveTypeID" });
                }

                if (leaveDto.EndDate < leaveDto.StartDate)
                {
                    _logger.LogWarning("Invalid dates: EndDate {EndDate} is before StartDate {StartDate}", leaveDto.EndDate, leaveDto.StartDate);
                    return BadRequest(new { error = "EndDate cannot be before StartDate" });
                }

                string attachmentFilePath = string.Empty; // Default to empty string
                string medicalDocumentName = string.Empty; // Default to empty string
                if (leaveDto.MedicalDocument != null && leaveDto.MedicalDocument.Length > 0)
                {
                    medicalDocumentName = leaveDto.MedicalDocument.FileName;
                    var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(leaveDto.MedicalDocument.FileName)}";
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await leaveDto.MedicalDocument.CopyToAsync(stream);
                    }

                    attachmentFilePath = $"/uploads/{fileName}";
                }

                var leave = new Leave
                {
                    LeaveID = Guid.NewGuid(),
                    EmployeeID = leaveDto.EmployeeID,
                    LeaveTypeID = leaveDto.LeaveTypeID,
                    StartDate = leaveDto.StartDate,
                    EndDate = leaveDto.EndDate,
                    NumberOfDays = leaveDto.NumberOfDays,
                    IsHalfDay = leaveDto.IsHalfDay ?? false,
                    LeaveDescription = leaveDto.LeaveDescription?.Trim(),
                    MedicalDocument = medicalDocumentName, // Now nullable or empty string
                    AttachmentFilePath = attachmentFilePath, // Now always a string
                    Status = 0, // Pending
                    CreatedAt = DateTime.UtcNow.AddHours(3), // EAT time
                    UpdatedAt = DateTime.UtcNow.AddHours(3) // EAT time
                };

                _logger.LogInformation("Attempting to save leave request: {Leave}", JsonSerializer.Serialize(leave, _jsonOptions));
                _context.Leaves.Add(leave);
                await _context.SaveChangesAsync();

                var result = new
                {
                    leave.LeaveID,
                    leave.EmployeeID,
                    EmployeeName = _context.Employees
                        .Where(e => e.EmployeeID == leave.EmployeeID)
                        .Select(e => e.FullName)
                        .FirstOrDefault(),
                    leave.LeaveTypeID,
                    LeaveTypeName = _context.LeaveTypes
                        .Where(lt => lt.LeaveTypeID == leave.LeaveTypeID)
                        .Select(lt => lt.Name)
                        .FirstOrDefault(),
                    leave.StartDate,
                    leave.EndDate,
                    leave.NumberOfDays,
                    leave.IsHalfDay,
                    leave.LeaveDescription,
                    leave.MedicalDocument,
                    leave.AttachmentFilePath,
                    leave.Status,
                    leave.RejectionReason,
                    ApprovedByName = (string?)null,
                    leave.CreatedAt,
                    leave.UpdatedAt
                };

                _logger.LogInformation("Leave request saved successfully with ID: {Id}", leave.LeaveID);
                return CreatedAtAction(nameof(GetMyLeaves), new { employeeId = leave.EmployeeID }, result);
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Invalid JSON data in POST request.");
                return BadRequest(new { error = "Invalid JSON data", details = ex.Message });
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error creating leave request: {Leave}", JsonSerializer.Serialize(leaveDto, _jsonOptions));
                return StatusCode(500, new { error = "Error creating leave request", details = ex.InnerException?.Message ?? ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error creating leave request: {Leave}", JsonSerializer.Serialize(leaveDto, _jsonOptions));
                return StatusCode(500, new { error = "Unexpected error", details = ex.Message });
            }
        }

        /// <summary>
        /// Approves or rejects a leave request.
        /// </summary>
        /// <param name="id">The ID of the leave request.</param>
        /// <param name="leaveActionDto">The approval/rejection data.</param>
        /// <returns>A 200 response if successful.</returns>
        [HttpPut("action/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ActionLeave(Guid id, [FromBody] LeaveActionDto leaveActionDto)
        {
            if (id == Guid.Empty || leaveActionDto == null)
            {
                _logger.LogWarning("Invalid PUT request: Invalid ID {Id} or action data.", id);
                return BadRequest(new { error = "Invalid Leave ID or action data." });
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
                _logger.LogInformation("Querying Leave table for ID: {Id}", id);
                var leave = await _context.Leaves.FirstOrDefaultAsync(l => l.LeaveID == id);

                if (leave == null)
                {
                    _logger.LogWarning("Leave request with ID {Id} not found.", id);
                    return NotFound(new { error = $"Leave request with ID {id} not found." });
                }

                // Extract current user ID from JWT token
                var currentUserId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException("User ID not found in token"));
                var isAdmin = await _context.User.AnyAsync(u => u.UserID == currentUserId && u.RoleID == Guid.Parse("3BBB0200-87A6-4CE7-BC99-C2D7055627F5")); // Admin RoleID
                if (!isAdmin)
                {
                    _logger.LogWarning("User with ID {UserId} is not authorized as Admin.", currentUserId);
                    return Unauthorized(new { error = "Only admins can approve/reject leaves." });
                }

                leave.Status = leaveActionDto.Status; // 1 = Approved, 2 = Rejected
                leave.RejectionReason = leaveActionDto.Status == 2 ? leaveActionDto.RejectionReason?.Trim() : null;
                leave.ApprovedBy = currentUserId; // Set ApprovedBy from current user
                leave.UpdatedAt = DateTime.UtcNow.AddHours(3); // EAT time

                _logger.LogInformation("Updating leave request: {Leave}", JsonSerializer.Serialize(leave, _jsonOptions));
                _context.Entry(leave).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                var result = new
                {
                    leave.LeaveID,
                    leave.EmployeeID,
                    EmployeeName = _context.Employees
                        .Where(e => e.EmployeeID == leave.EmployeeID)
                        .Select(e => e.FullName)
                        .FirstOrDefault(),
                    leave.LeaveTypeID,
                    LeaveTypeName = _context.LeaveTypes
                        .Where(lt => lt.LeaveTypeID == leave.LeaveTypeID)
                        .Select(lt => lt.Name)
                        .FirstOrDefault(),
                    leave.StartDate,
                    leave.EndDate,
                    leave.NumberOfDays,
                    leave.IsHalfDay,
                    leave.LeaveDescription,
                    leave.MedicalDocument,
                    leave.AttachmentFilePath,
                    leave.Status,
                    leave.RejectionReason,
                    ApprovedByName = _context.User
                        .Where(u => u.UserID == leave.ApprovedBy)
                        .Select(u => u.Username)
                        .FirstOrDefault(),
                    leave.CreatedAt,
                    leave.UpdatedAt
                };

                _logger.LogInformation("Leave request updated successfully with ID: {Id}", id);
                return Ok(result);
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Invalid JSON data in PUT request.");
                return BadRequest(new { error = "Invalid JSON data", details = ex.Message });
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error updating leave request with ID: {Id}", id);
                return StatusCode(500, new { error = "Error updating leave request", details = ex.InnerException?.Message ?? ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogError(ex, "Unauthorized access for leave request with ID: {Id}", id);
                return Unauthorized(new { error = "Unauthorized access", details = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error updating leave request with ID: {Id}", id);
                return StatusCode(500, new { error = "Unexpected error", details = ex.Message });
            }
        }
    }

    /// <summary>
    /// DTO for creating a leave request with file upload.
    /// </summary>
    public class LeavePostDto
    {
        [Required(ErrorMessage = "EmployeeID is required.")]
        public Guid EmployeeID { get; set; }

        [Required(ErrorMessage = "LeaveTypeID is required.")]
        public Guid LeaveTypeID { get; set; }

        [Required(ErrorMessage = "StartDate is required.")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "EndDate is required.")]
        public DateTime EndDate { get; set; }

        public int NumberOfDays { get; set; } // Added to match client-side calculation

        public bool? IsHalfDay { get; set; }

        [MaxLength(1000, ErrorMessage = "LeaveDescription cannot exceed 1000 characters.")]
        public string? LeaveDescription { get; set; }

        public IFormFile? MedicalDocument { get; set; } // File upload
    }

    /// <summary>
    /// DTO for approving/rejecting a leave request.
    /// </summary>
    public class LeaveActionDto
    {
        [Required(ErrorMessage = "Status is required.")]
        [Range(1, 2, ErrorMessage = "Status must be 1 (Approved) or 2 (Rejected).")]
        public int Status { get; set; }

        [MaxLength(1000, ErrorMessage = "RejectionReason cannot exceed 1000 characters.")]
        public string? RejectionReason { get; set; }
    }
}