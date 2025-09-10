// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using payroll.web.Data;
// using payroll.web.Services;
// using System;
// using System.Threading.Tasks;

// namespace payroll.web.Controllers
// {
//     [ApiController]
//     [Route("api/[controller]")]
//     [Authorize] // Requires JWT authentication
//     public class CalendarController : ControllerBase
//     {
//         private readonly CalendarImporter _calendarImporter;

//         public CalendarController(CalendarImporter calendarImporter)
//         {
//             _calendarImporter = calendarImporter;
//         }

//         [HttpPost("import")]
//         public async Task<IActionResult> ImportCalendar([FromForm] IFormFile excelFile, [FromForm] Guid periodId)
//         {
//             if (excelFile == null || excelFile.Length == 0)
//                 return BadRequest("No Excel file uploaded.");
//             if (periodId == Guid.Empty)
//                 return BadRequest("Invalid PeriodID.");

//             try
//             {
//                 using var stream = excelFile.OpenReadStream();
//                 // You need to provide the required endDate argument for ImportCalendarAsync
//                 // You need to provide startDate and endDate for ImportCalendarAsync.
//                 // Here is a placeholder using DateTime.MinValue and DateTime.MaxValue:
//                 await _calendarImporter.ImportCalendarAsync(periodId, DateTime.MinValue, DateTime.MaxValue);
//                 return Ok(new { Message = "Calendar imported successfully." });
//             }
//             catch (ArgumentException ex)
//             {
//                 return BadRequest(ex.Message);
//             }
//             catch (Exception ex)
//             {
//                 // Log the exception using Serilog
//                 this.HttpContext.RequestServices.GetService<ILogger<CalendarController>>()
//                     ?.LogError(ex, "Error importing calendar for PeriodID {PeriodId}", periodId);
//                 return StatusCode(500, "An error occurred while importing the calendar.");
//             }
//         }
//     }
// }


// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
// using payroll.web.Data;
// using payroll.web.Services;
// using payroll.web.Models; // Added for CalendarDetail
// using System;
// using System.Collections.Generic;
// using System.Threading.Tasks;

// namespace payroll.web.Controllers
// {
//     [ApiController]
//     [Route("api/[controller]")]
//     [Authorize]
//     public class CalendarController : ControllerBase
//     {
//         private readonly PayrollDbContext _context;
//         private readonly CalendarImporter _calendarImporter;
//         private readonly ILogger<CalendarController> _logger;

//         public CalendarController(PayrollDbContext context, CalendarImporter calendarImporter, ILogger<CalendarController> logger)
//         {
//             _context = context ?? throw new ArgumentNullException(nameof(context));
//             _calendarImporter = calendarImporter ?? throw new ArgumentNullException(nameof(calendarImporter));
//             _logger = logger ?? throw new ArgumentNullException(nameof(logger));
//         }

//         // GET: api/Calendar?periodId=...
//         [HttpGet]
//         public async Task<ActionResult<IEnumerable<CalendarDetail>>> GetCalendarDetails(Guid periodId)
//         {
//             if (periodId == Guid.Empty)
//             {
//                 _logger.LogWarning("Invalid PeriodID in GET request.");
//                 return BadRequest(new { Message = "PeriodID is required." });
//             }

//             try
//             {
//                 var details = await _context.CalendarDetail
//                     .Where(c => c.PeriodID == periodId)
//                     .Select(c => new
//                     {
//                         CalendarDetailID = c.CalendarDetailID,
//                         PeriodID = c.PeriodID,
//                         CalendarDate = c.CalendarDate,
//                         DayName = c.DayName,
//                         IsWorkingDay = c.IsWorkingDay,
//                         IsWeekend = c.IsWeekend,
//                         IsPublicHoliday = c.IsPublicHoliday,
//                         Description = c.Description,
//                         CreatedAt = c.CreatedAt,
//                         UpdatedAt = c.UpdatedAt
//                     })
//                     .ToListAsync();

//                 if (!details.Any())
//                 {
//                     _logger.LogInformation("No calendar details found for PeriodID {PeriodId}.", periodId);
//                     return NotFound(new { Message = $"No calendar details found for PeriodID {periodId}." });
//                 }

//                 _logger.LogInformation("Fetched {Count} calendar details for PeriodID {PeriodId}.", details.Count, periodId);
//                 return Ok(details);
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Error fetching calendar details for PeriodID {PeriodId}.", periodId);
//                 return StatusCode(500, new { Message = $"Error fetching calendar details: {ex.Message}" });
//             }
//         }

//         // POST: api/Calendar/import
//         [HttpPost("import")]
//         public async Task<IActionResult> ImportCalendar([FromForm] IFormFile excelFile, [FromForm] Guid periodId)
//         {
//             if (excelFile == null || excelFile.Length == 0)
//             {
//                 _logger.LogWarning("No Excel file uploaded for PeriodID {PeriodId}.", periodId);
//                 return BadRequest(new { Message = "No Excel file uploaded." });
//             }
//             if (periodId == Guid.Empty)
//             {
//                 _logger.LogWarning("Invalid PeriodID in import request.");
//                 return BadRequest(new { Message = "Invalid PeriodID." });
//             }

//             try
//             {
//                 var calendarDetails = await _calendarImporter.ImportCalendarAsync(excelFile, periodId);
//                 _logger.LogInformation("Successfully imported {Count} calendar details for PeriodID {PeriodId}.", calendarDetails.Count, periodId);
//                 return Ok(new { Message = "Calendar imported successfully.", Details = calendarDetails });
//             }
//             catch (ArgumentException ex)
//             {
//                 _logger.LogWarning(ex, "Invalid argument when importing calendar for PeriodID {PeriodId}.", periodId);
//                 return BadRequest(new { Message = ex.Message });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Error importing calendar for PeriodID {PeriodId}.", periodId);
//                 return StatusCode(500, new { Message = $"Error importing calendar: {ex.Message}" });
//             }
//         }
//     }
// }




using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using payroll.web.Data;
using payroll.web.Services;
using payroll.web.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace payroll.web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CalendarController : ControllerBase
    {
        private readonly PayrollDbContext _context;
        private readonly CalendarImporter _calendarImporter;
        private readonly ILogger<CalendarController> _logger;

        public CalendarController(PayrollDbContext context, CalendarImporter calendarImporter, ILogger<CalendarController> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _calendarImporter = calendarImporter ?? throw new ArgumentNullException(nameof(calendarImporter));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // GET: api/Calendar?periodId=...
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetCalendarDetails(Guid periodId)
        {
            if (periodId == Guid.Empty)
            {
                _logger.LogWarning("Invalid PeriodID in GET request.");
                return BadRequest(new { Message = "PeriodID is required." });
            }

            try
            {
                var details = await _context.CalendarDetail
                    .Where(c => c.PeriodID == periodId)
                    .Select(c => new
                    {
                        CalendarDetailID = c.CalendarDetailID,
                        PeriodID = c.PeriodID,
                        CalendarDate = c.CalendarDate.ToString("yyyy-MM-dd"),
                        DayName = c.DayName,
                        IsWorkingDay = c.IsWorkingDay,
                        IsWeekend = c.IsWeekend,
                        IsPublicHoliday = c.IsPublicHoliday,
                        Description = c.Description,
                        CreatedAt = c.CreatedAt,
                        UpdatedAt = c.UpdatedAt
                    })
                    .ToListAsync();

                _logger.LogInformation("Fetched {Count} calendar details for PeriodID {PeriodId}.", details.Count, periodId);
                return Ok(details); // Always return 200 OK, even if empty
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching calendar details for PeriodID {PeriodId}.", periodId);
                return StatusCode(500, new { Message = $"Error fetching calendar details: {ex.Message}" });
            }
        }

        // POST: api/Calendar/import
        [HttpPost("import")]
        public async Task<IActionResult> ImportCalendar([FromForm] IFormFile excelFile, [FromForm] Guid periodId)
        {
            if (excelFile == null || excelFile.Length == 0)
            {
                _logger.LogWarning("No Excel file uploaded for PeriodID {PeriodId}.", periodId);
                return BadRequest(new { Message = "No Excel file uploaded." });
            }
            if (periodId == Guid.Empty)
            {
                _logger.LogWarning("Invalid PeriodID in import request.");
                return BadRequest(new { Message = "Invalid PeriodID." });
            }

            try
            {
                var calendarDetails = await _calendarImporter.ImportCalendarAsync(excelFile, periodId);
                _logger.LogInformation("Successfully imported {Count} calendar details for PeriodID {PeriodId}.", calendarDetails.Count, periodId);
                return Ok(new { Message = "Calendar imported successfully.", Details = calendarDetails });
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("already exists"))
            {
                _logger.LogWarning(ex, "Duplicate calendar import attempt for PeriodID {PeriodId}.", periodId);
                return Conflict(new { Message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid argument when importing calendar for PeriodID {PeriodId}.", periodId);
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error importing calendar for PeriodID {PeriodId}.", periodId);
                return StatusCode(500, new { Message = $"Error importing calendar: {ex.Message}" });
            }
        }
    }
}