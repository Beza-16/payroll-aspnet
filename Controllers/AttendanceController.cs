// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
// using payroll.web.Models;
// using payroll.web.Data;
// using System;
// using System.Threading.Tasks;
// using System.Collections.Generic;
// using System.Linq;

// namespace payroll.web.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     public class AttendanceController : ControllerBase
//     {
//         private readonly PayrollDbContext _context;

//         public AttendanceController(PayrollDbContext context)
//         {
//             _context = context ?? throw new ArgumentNullException(nameof(context));
//         }

//         // Helper class for geofence calculations
//         private static class GeoHelper
//         {
//             public static double GetDistanceInMeters(double? lat1, double? lon1, double? lat2, double? lon2)
//             {
//                 if (!lat1.HasValue || !lon1.HasValue || !lat2.HasValue || !lon2.HasValue)
//                     return double.MaxValue; // Return large value if any coordinate is null

//                 const double R = 6371000; // Earth's radius in meters
//                 double dLat = ToRadians(lat2.Value - lat1.Value);
//                 double dLon = ToRadians(lon2.Value - lon1.Value);
//                 double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
//                            Math.Cos(ToRadians(lat1.Value)) * Math.Cos(ToRadians(lat2.Value)) *
//                            Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
//                 double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
//                 return R * c;
//             }

//             private static double ToRadians(double angle)
//             {
//                 return Math.PI * angle / 180.0;
//             }
//         }

//         // Method to get the relevant location (branch or company) for an employee
//         private async Task<Location> GetEmployeeLocation(Guid employeeId)
//         {
//             var employee = await _context.Employees
//                 .Include(e => e.Branch)
//                 .ThenInclude(b => b.Location)
//                 .Include(e => e.Company)
//                 .ThenInclude(c => c.Location)
//                 .FirstOrDefaultAsync(e => e.EmployeeID == employeeId);

//             if (employee == null)
//                 throw new Exception("Employee not found");

//             var location = employee.Branch?.Location ?? employee.Company?.Location;
//             if (location == null)
//                 throw new Exception("No valid location found for employee (branch or company)");
//             return location;
//         }

//         // Method to validate geofence
//         private bool IsWithinGeofence(double? employeeLat, double? employeeLon, Location location, double radius = 300)
//         {
//             if (!employeeLat.HasValue || !employeeLon.HasValue || location?.latitude == null || location?.longitude == null)
//                 return false; // Return false if any coordinate is null

//             double distance = GeoHelper.GetDistanceInMeters(
//                 employeeLat, employeeLon,
//                 Convert.ToDouble(location.latitude),
//                 Convert.ToDouble(location.longitude));
//             return distance <= radius;
//         }

//         // Endpoint to get employee location for frontend
//         [HttpGet("employee/{employeeId}/location")]
//         public async Task<IActionResult> GetEmployeeLocationEndpoint(Guid employeeId)
//         {
//             try
//             {
//                 var location = await GetEmployeeLocation(employeeId);
//                 return Ok(new
//                 {
//                     latitude = location.latitude,
//                     longitude = location.longitude,
//                     radius = 300 // Match backend geofence radius
//                 });
//             }
//             catch (Exception ex)
//             {
//                 return NotFound(new { error = ex.Message });
//             }
//         }

//         [HttpGet]
//         public async Task<IActionResult> GetAllAttendances()
//         {
//             var attendance = await _context.Attendance
//                 .Include(a => a.Employee)
//                 .ThenInclude(e => e.Branch)
//                 .Include(a => a.Employee)
//                 .ThenInclude(e => e.Department)
//                 .OrderByDescending(a => a.Date)
//                 .Select(a => new
//                 {
//                     attendanceId = a.AttendanceID,
//                     employeeId = a.EmployeeID,
//                     employeeName = a.Employee.FullName,
//                     branchName = a.Employee.Branch != null ? a.Employee.Branch.BranchName : null,
//                     department = a.Employee.Department != null ? a.Employee.Department.DepartmentName : null,
//                     periodId = a.PeriodID,
//                     shiftId = a.ShiftID,
//                     inTime = a.InTime.ToString(@"hh\:mm\:ss"),
//                     outTime = a.OutTime.HasValue ? a.OutTime.Value.ToString(@"hh\:mm\:ss") : null,
//                     status = a.Status,
//                     workHours = a.WorkHours,
//                     lateMinutes = a.LateMinutes,
//                     earlyLeaveMinutes = a.EarlyLeaveMinutes,
//                     overtimeHours = a.OvertimeHours,
//                     date = a.Date.ToString("yyyy-MM-dd"),
//                     inLatitude = a.InLatitude,
//                     inLongitude = a.InLongitude,
//                     outLatitude = a.OutLatitude,
//                     outLongitude = a.OutLongitude,
//                     timeInPhotoUrl = a.TimeInPhotoURL,
//                     timeOutPhotoURL = a.TimeOutPhotoURL,
//                     notes = a.Notes,
//                     approvalStatus = a.ApprovalStatus,
//                     createdAt = a.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ"),
//                     updatedAt = a.UpdatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ")
//                 })
//                 .ToListAsync();

//             if (!attendance.Any())
//             {
//                 return NotFound(new { error = "No attendance records found." });
//             }

//             return Ok(attendance);
//         }

//         [HttpPost]
//         public async Task<IActionResult> PostAttendance([FromBody] AttendanceRequest request)
//         {
//             if (!ModelState.IsValid)
//             {
//                 return BadRequest(new { error = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
//             }

//             if (request.InTime == null || request.Date == null)
//             {
//                 return BadRequest(new { error = "InTime and Date are required." });
//             }

//             // Geofence check
//             if (request.Latitude.HasValue && request.Longitude.HasValue)
//             {
//                 var location = await GetEmployeeLocation(request.EmployeeId);
//                 double? employeeLat = request.Latitude.HasValue ? Convert.ToDouble(request.Latitude.Value) : null;
//                 double? employeeLon = request.Longitude.HasValue ? Convert.ToDouble(request.Longitude.Value) : null;
//                 if (!IsWithinGeofence(employeeLat, employeeLon, location))
//                 {
//                     return BadRequest(new { error = $"Cannot confirm attendance: You are outside the allowed geofence area ({300}m radius)." });
//                 }
//             }

//             TimeSpan? outTime = null; // Default to null for Time In
//             if (request.OutTime.HasValue)
//             {
//                 outTime = request.OutTime.Value;
//             }
//             else if (request.ShiftId.HasValue)
//             {
//                 var shift = await _context.ShiftSchedules.FindAsync(request.ShiftId.Value);
//                 if (shift?.EndTime.HasValue == true)
//                 {
//                     var defaultOutTime = shift.EndTime.Value;
//                     var currentTime = TimeSpan.FromHours(DateTime.UtcNow.AddHours(3).Hour) + TimeSpan.FromMinutes(DateTime.UtcNow.AddHours(3).Minute); // Adjust for EAT (UTC+3)
//                     outTime = currentTime > defaultOutTime.Add(TimeSpan.FromHours(2))
//                         ? defaultOutTime.Add(TimeSpan.FromHours(2))
//                         : (currentTime < defaultOutTime ? defaultOutTime : currentTime);
//                 }
//                 else
//                 {
//                     return BadRequest(new { error = "ShiftId provided but ShiftSchedule has no EndTime." });
//                 }
//             }

//             if (!DateTime.TryParse(request.Date, out var date))
//             {
//                 return BadRequest(new { error = $"Invalid Date format. Use yyyy-MM-dd. Received: {request.Date}" });
//             }

//             if (!await _context.Employees.AnyAsync(e => e.EmployeeID == request.EmployeeId))
//             {
//                 return BadRequest(new { error = $"Invalid EmployeeId: {request.EmployeeId} not found." });
//             }

//             if (!await _context.Periods.AnyAsync(p => p.PeriodID == request.PeriodId))
//             {
//                 return BadRequest(new { error = $"Invalid PeriodId: {request.PeriodId} not found." });
//             }

//             if (request.ShiftId.HasValue && !await _context.ShiftSchedules.AnyAsync(s => s.ShiftID == request.ShiftId))
//             {
//                 return BadRequest(new { error = $"Invalid ShiftId: {request.ShiftId} not found." });
//             }

//             var existingAttendance = await _context.Attendance
//                 .FirstOrDefaultAsync(a => a.EmployeeID == request.EmployeeId && a.Date == date.Date);
//             if (existingAttendance != null)
//             {
//                 return Conflict(new { error = $"Attendance record already exists for EmployeeId {request.EmployeeId} on {date.Date}. Use PUT to update." });
//             }

//             // Initialize all non-nullable fields to safe defaults
//             decimal workHours = request.WorkHours ?? 0;
//             int lateMinutes = request.LateMinutes ?? 0;
//             int earlyLeaveMinutes = request.EarlyLeaveMinutes ?? 0;
//             decimal overtimeHours = request.OvertimeHours ?? 0;
//             int status = request.Status ?? 1; // Default to 1 (Present) if not provided
//             int approvalStatus = request.ApprovalStatus ?? 0; // Default to 0 (Pending) if not provided

//             if (outTime.HasValue)
//             {
//                 workHours = (decimal)(outTime.Value - request.InTime.Value).TotalHours;
//                 if (request.ShiftId.HasValue)
//                 {
//                     var shift = await _context.ShiftSchedules.FindAsync(request.ShiftId.Value);
//                     if (shift != null && shift.StartTime.HasValue)
//                     {
//                         if (request.InTime.Value > shift.StartTime.Value)
//                         {
//                             lateMinutes = (int)(request.InTime.Value - shift.StartTime.Value).TotalMinutes;
//                         }
//                         if (shift.EndTime.HasValue)
//                         {
//                             if (outTime.Value < shift.EndTime.Value)
//                             {
//                                 earlyLeaveMinutes = (int)(shift.EndTime.Value - outTime.Value).TotalMinutes;
//                             }
//                             if (outTime.Value > shift.EndTime.Value)
//                             {
//                                 overtimeHours = (decimal)(outTime.Value - shift.EndTime.Value).TotalHours;
//                             }
//                         }
//                     }
//                 }
//             }

//             bool isAbsent = workHours == 0;
//             bool isHalfDay = workHours > 0 && workHours < 4;
//             decimal deductionAmount = 0;
//             decimal hourlyRate = 150;
//             if (lateMinutes > 0)
//             {
//                 deductionAmount = ((decimal)lateMinutes / 60) * hourlyRate;
//             }
//             if (isAbsent)
//             {
//                 deductionAmount = hourlyRate;
//                 status = 0; // Absent
//             }
//             else if (isHalfDay)
//             {
//                 status = 4; // Half-day
//             }

//             var attendance = new Attendance
//             {
//                 AttendanceID = Guid.NewGuid(),
//                 EmployeeID = request.EmployeeId,
//                 PeriodID = request.PeriodId,
//                 ShiftID = request.ShiftId,
//                 InTime = request.InTime.Value,
//                 OutTime = outTime,
//                 Status = status,
//                 WorkHours = workHours,
//                 LateMinutes = lateMinutes,
//                 EarlyLeaveMinutes = earlyLeaveMinutes,
//                 OvertimeHours = overtimeHours,
//                 Date = date.Date,
//                 InLatitude = request.Latitude,
//                 InLongitude = request.Longitude,
//                 OutLatitude = null,
//                 OutLongitude = null,
//                 TimeInPhotoURL = request.PhotoUrl,
//                 TimeOutPhotoURL = null,
//                 Notes = (request.Notes ?? "") + $" Deduction: {deductionAmount}",
//                 ApprovalStatus = approvalStatus,
//                 CreatedAt = DateTime.UtcNow.AddHours(3), // Adjust for EAT (UTC+3)
//                 UpdatedAt = DateTime.UtcNow.AddHours(3) // Adjust for EAT (UTC+3)
//             };

//             _context.Attendance.Add(attendance);

//             try
//             {
//                 await _context.SaveChangesAsync();
//                 var response = new
//                 {
//                     attendanceId = attendance.AttendanceID,
//                     employeeId = attendance.EmployeeID,
//                     periodId = attendance.PeriodID,
//                     shiftId = attendance.ShiftID,
//                     inTime = attendance.InTime.ToString(@"hh\:mm\:ss"),
//                     outTime = attendance.OutTime?.ToString(@"hh\:mm\:ss"),
//                     status = attendance.Status,
//                     workHours = attendance.WorkHours,
//                     lateMinutes = attendance.LateMinutes,
//                     earlyLeaveMinutes = attendance.EarlyLeaveMinutes,
//                     overtimeHours = attendance.OvertimeHours,
//                     date = attendance.Date.ToString("yyyy-MM-dd"),
//                     inLatitude = attendance.InLatitude,
//                     inLongitude = attendance.InLongitude,
//                     outLatitude = attendance.OutLatitude,
//                     outLongitude = attendance.OutLongitude,
//                     timeInPhotoUrl = attendance.TimeInPhotoURL,
//                     timeOutPhotoURL = attendance.TimeOutPhotoURL,
//                     notes = attendance.Notes,
//                     approvalStatus = attendance.ApprovalStatus,
//                     createdAt = attendance.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ"),
//                     updatedAt = attendance.UpdatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ"),
//                     deductionAmount = deductionAmount
//                 };
//                 return CreatedAtAction(nameof(GetAttendanceById), new { id = attendance.AttendanceID }, response);
//             }
//             catch (DbUpdateException ex)
//             {
//                 Console.WriteLine($"[AttendanceController] Database error: {ex.InnerException?.Message ?? ex.Message}, StackTrace: {ex.StackTrace}");
//                 Console.WriteLine($"Request Data: EmployeeId={request.EmployeeId}, PeriodId={request.PeriodId}, ShiftId={request.ShiftId}, InTime={request.InTime}, OutTime={request.OutTime}, Date={request.Date}, Status={request.Status}, WorkHours={request.WorkHours}, LateMinutes={request.LateMinutes}, EarlyLeaveMinutes={request.EarlyLeaveMinutes}, OvertimeHours={request.OvertimeHours}, ApprovalStatus={request.ApprovalStatus}");
//                 return StatusCode(500, new { error = "Database error while saving attendance. Details: " + (ex.InnerException?.Message ?? ex.Message) });
//             }
//         }

//         [HttpPut("{id}")]
//         public async Task<IActionResult> UpdateAttendance(Guid id, [FromBody] AttendanceUpdateRequest request)
//         {
//             var attendance = await _context.Attendance
//                 .Include(a => a.Employee)
//                 .ThenInclude(e => e.Branch)
//                 .ThenInclude(b => b.Location)
//                 .Include(a => a.Employee)
//                 .ThenInclude(e => e.Company)
//                 .ThenInclude(c => c.Location)
//                 .Include(a => a.ShiftSchedule)
//                 .FirstOrDefaultAsync(a => a.AttendanceID == id);

//             if (attendance == null)
//             {
//                 return NotFound(new { error = "Attendance record not found." });
//             }

//             // Geofence check for OutTime
//             if (request.Latitude.HasValue && request.Longitude.HasValue)
//             {
//                 var location = await GetEmployeeLocation(attendance.EmployeeID);
//                 double? employeeLat = request.Latitude.HasValue ? Convert.ToDouble(request.Latitude.Value) : null;
//                 double? employeeLon = request.Longitude.HasValue ? Convert.ToDouble(request.Longitude.Value) : null;
//                 if (!IsWithinGeofence(employeeLat, employeeLon, location))
//                 {
//                     return BadRequest(new { error = $"Cannot confirm attendance: You are outside the allowed geofence area ({300}m radius)." });
//                 }
//             }

//             // Only update Clock Out related fields if provided
//             if (!string.IsNullOrEmpty(request.OutTime) && TimeSpan.TryParse(request.OutTime, out var outTime))
//             {
//                 attendance.OutTime = outTime;
//                 attendance.WorkHours = (decimal)(outTime - attendance.InTime).TotalHours;

//                 if (attendance.ShiftSchedule?.EndTime.HasValue == true)
//                 {
//                     var shiftEndTime = attendance.ShiftSchedule.EndTime.Value;
//                     attendance.EarlyLeaveMinutes = outTime < shiftEndTime
//                         ? (int)(shiftEndTime - outTime).TotalMinutes
//                         : 0;
//                     attendance.OvertimeHours = outTime > shiftEndTime
//                         ? (decimal)(outTime - shiftEndTime).TotalHours
//                         : 0;
//                 }
//                 else
//                 {
//                     attendance.EarlyLeaveMinutes = 0;
//                     attendance.OvertimeHours = 0;
//                 }
//             }

//             attendance.OutLatitude = request.Latitude;
//             attendance.OutLongitude = request.Longitude;
//             attendance.TimeOutPhotoURL = request.PhotoUrl;
//             attendance.Notes = request.Notes ?? attendance.Notes; // Handle null Notes
//             attendance.ApprovalStatus = request.ApprovalStatus ?? attendance.ApprovalStatus;
//             attendance.UpdatedAt = DateTime.UtcNow.AddHours(3); // Adjust for EAT (UTC+3)

//             try
//             {
//                 await _context.SaveChangesAsync();
//                 var response = new
//                 {
//                     attendanceId = attendance.AttendanceID,
//                     employeeId = attendance.EmployeeID,
//                     periodId = attendance.PeriodID,
//                     shiftId = attendance.ShiftID,
//                     inTime = attendance.InTime.ToString(@"hh\:mm\:ss"),
//                     outTime = attendance.OutTime?.ToString(@"hh\:mm\:ss"),
//                     status = attendance.Status,
//                     workHours = attendance.WorkHours,
//                     lateMinutes = attendance.LateMinutes,
//                     earlyLeaveMinutes = attendance.EarlyLeaveMinutes,
//                     overtimeHours = attendance.OvertimeHours,
//                     date = attendance.Date.ToString("yyyy-MM-dd"),
//                     inLatitude = attendance.InLatitude,
//                     inLongitude = attendance.InLongitude,
//                     outLatitude = attendance.OutLatitude,
//                     outLongitude = attendance.OutLongitude,
//                     timeInPhotoUrl = attendance.TimeInPhotoURL,
//                     timeOutPhotoURL = attendance.TimeOutPhotoURL,
//                     notes = attendance.Notes,
//                     approvalStatus = attendance.ApprovalStatus,
//                     createdAt = attendance.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ"),
//                     updatedAt = attendance.UpdatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ")
//                 };
//                 return Ok(response);
//             }
//             catch (DbUpdateException ex)
//             {
//                 Console.WriteLine($"[AttendanceController] Database error: {ex.InnerException?.Message ?? ex.Message}, StackTrace: {ex.StackTrace}");
//                 Console.WriteLine($"Update Request Data: Id={id}, OutTime={request.OutTime}, Latitude={request.Latitude}, Longitude={request.Longitude}, ApprovalStatus={request.ApprovalStatus}");
//                 return StatusCode(500, new { error = "Database error while updating attendance. Details: " + (ex.InnerException?.Message ?? ex.Message) });
//             }
//         }

//         [HttpDelete("{id}")]
//         public async Task<IActionResult> DeleteAttendance(Guid id)
//         {
//             var attendance = await _context.Attendance.FindAsync(id);
//             if (attendance == null)
//             {
//                 return NotFound(new { error = "Attendance record not found." });
//             }

//             _context.Attendance.Remove(attendance);
//             try
//             {
//                 await _context.SaveChangesAsync();
//                 return NoContent();
//             }
//             catch (DbUpdateException ex)
//             {
//                 Console.WriteLine($"[AttendanceController] Database error: {ex.InnerException?.Message ?? ex.Message}, StackTrace: {ex.StackTrace}");
//                 Console.WriteLine($"Delete Request Data: Id={id}");
//                 return StatusCode(500, new { error = "Database error while deleting attendance. Details: " + (ex.InnerException?.Message ?? ex.Message) });
//             }
//         }

//         [HttpGet("employee/{employeeId}")]
//         public async Task<IActionResult> GetAttendanceByEmployeeId(Guid employeeId)
//         {
//             if (!await _context.Employees.AnyAsync(e => e.EmployeeID == employeeId))
//             {
//                 return NotFound(new { error = "Employee not found." });
//             }

//             var attendance = await _context.Attendance
//                 .Where(a => a.EmployeeID == employeeId)
//                 .OrderByDescending(a => a.Date)
//                 .Select(a => new
//                 {
//                     attendanceId = a.AttendanceID,
//                     employeeId = a.EmployeeID,
//                     periodId = a.PeriodID,
//                     shiftId = a.ShiftID,
//                     inTime = a.InTime.ToString(@"hh\:mm\:ss"),
//                     outTime = a.OutTime.HasValue ? a.OutTime.Value.ToString(@"hh\:mm\:ss") : null,
//                     status = a.Status,
//                     workHours = a.WorkHours,
//                     lateMinutes = a.LateMinutes,
//                     earlyLeaveMinutes = a.EarlyLeaveMinutes,
//                     overtimeHours = a.OvertimeHours,
//                     date = a.Date.ToString("yyyy-MM-dd"),
//                     inLatitude = a.InLatitude,
//                     inLongitude = a.InLongitude,
//                     outLatitude = a.OutLatitude,
//                     outLongitude = a.OutLongitude,
//                     timeInPhotoUrl = a.TimeInPhotoURL,
//                     timeOutPhotoURL = a.TimeOutPhotoURL,
//                     notes = a.Notes,
//                     approvalStatus = a.ApprovalStatus,
//                     createdAt = a.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ"),
//                     updatedAt = a.UpdatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ")
//                 })
//                 .ToListAsync();

//             if (!attendance.Any())
//             {
//                 return NotFound(new { error = "No attendance records found for the employee." });
//             }

//             return Ok(attendance);
//         }

//         [HttpGet("period/{periodId}")]
//         public async Task<IActionResult> GetAttendanceByPeriodId(Guid periodId)
//         {
//             if (!await _context.Periods.AnyAsync(p => p.PeriodID == periodId))
//             {
//                 return NotFound(new { error = "Period not found." });
//             }

//             var attendance = await _context.Attendance
//                 .Where(a => a.PeriodID == periodId)
//                 .OrderByDescending(a => a.Date)
//                 .Select(a => new
//                 {
//                     attendanceId = a.AttendanceID,
//                     employeeId = a.EmployeeID,
//                     periodId = a.PeriodID,
//                     shiftId = a.ShiftID,
//                     inTime = a.InTime.ToString(@"hh\:mm\:ss"),
//                     outTime = a.OutTime.HasValue ? a.OutTime.Value.ToString(@"hh\:mm\:ss") : null,
//                     status = a.Status,
//                     workHours = a.WorkHours,
//                     lateMinutes = a.LateMinutes,
//                     earlyLeaveMinutes = a.EarlyLeaveMinutes,
//                     overtimeHours = a.OvertimeHours,
//                     date = a.Date.ToString("yyyy-MM-dd"),
//                     inLatitude = a.InLatitude,
//                     inLongitude = a.InLongitude,
//                     outLatitude = a.OutLatitude,
//                     outLongitude = a.OutLongitude,
//                     timeInPhotoUrl = a.TimeInPhotoURL,
//                     timeOutPhotoURL = a.TimeOutPhotoURL,
//                     notes = a.Notes,
//                     approvalStatus = a.ApprovalStatus,
//                     createdAt = a.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ"),
//                     updatedAt = a.UpdatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ")
//                 })
//                 .ToListAsync();

//             if (!attendance.Any())
//             {
//                 return NotFound(new { error = "No attendance records found for the period." });
//             }

//             return Ok(attendance);
//         }

//         [HttpGet("{id}")]
//         public async Task<IActionResult> GetAttendanceById(Guid id)
//         {
//             var attendance = await _context.Attendance
//                 .Where(a => a.AttendanceID == id)
//                 .Select(a => new
//                 {
//                     attendanceId = a.AttendanceID,
//                     employeeId = a.EmployeeID,
//                     periodId = a.PeriodID,
//                     shiftId = a.ShiftID,
//                     inTime = a.InTime.ToString(@"hh\:mm\:ss"),
//                     outTime = a.OutTime.HasValue ? a.OutTime.Value.ToString(@"hh\:mm\:ss") : null,
//                     status = a.Status,
//                     workHours = a.WorkHours,
//                     lateMinutes = a.LateMinutes,
//                     earlyLeaveMinutes = a.EarlyLeaveMinutes,
//                     overtimeHours = a.OvertimeHours,
//                     date = a.Date.ToString("yyyy-MM-dd"),
//                     inLatitude = a.InLatitude,
//                     inLongitude = a.InLongitude,
//                     outLatitude = a.OutLatitude,
//                     outLongitude = a.OutLongitude,
//                     timeInPhotoUrl = a.TimeInPhotoURL,
//                     timeOutPhotoURL = a.TimeOutPhotoURL,
//                     notes = a.Notes,
//                     approvalStatus = a.ApprovalStatus,
//                     createdAt = a.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ"),
//                     updatedAt = a.UpdatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ")
//                 })
//                 .FirstOrDefaultAsync();

//             if (attendance == null)
//             {
//                 return NotFound(new { error = "Attendance record not found." });
//             }

//             return Ok(attendance);
//         }
//     }

//     public class AttendanceRequest
//     {
//         public Guid EmployeeId { get; set; }
//         public Guid PeriodId { get; set; }
//         public Guid? ShiftId { get; set; }
//         public TimeSpan? InTime { get; set; }
//         public TimeSpan? OutTime { get; set; }
//         public int? Status { get; set; }
//         public string? PhotoUrl { get; set; }
//         public decimal? Latitude { get; set; }
//         public decimal? Longitude { get; set; }
//         public string? Date { get; set; }
//         public string? Notes { get; set; }
//         public decimal? WorkHours { get; set; }
//         public int? LateMinutes { get; set; }
//         public int? EarlyLeaveMinutes { get; set; }
//         public decimal? OvertimeHours { get; set; }
//         public int? ApprovalStatus { get; set; } // Added for non-nullable field
//     }

//     public class AttendanceUpdateRequest
//     {
//         public string? OutTime { get; set; }
//         public string? PhotoUrl { get; set; }
//         public decimal? Latitude { get; set; }
//         public decimal? Longitude { get; set; }
//         public string? Notes { get; set; }
//         public int? ApprovalStatus { get; set; }
//     }
// }


using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using payroll.web.Models;
using payroll.web.Data;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System.IO;
using Microsoft.Extensions.Logging;

namespace payroll.web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly PayrollDbContext _context;
        private readonly ILogger<AttendanceController> _logger;

        public AttendanceController(PayrollDbContext context, ILogger<AttendanceController> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public enum AttendanceStatus
        {
            Absent = 0,
            Present = 1,
            Leave = 2,
            Holiday = 3,
            HalfDay = 4,
            RestDay = 5,
            Overtime = 6,
            Late = 7
        }

        private static class GeoHelper
        {
            public static double GetDistanceInMeters(double? lat1, double? lon1, double? lat2, double? lon2)
            {
                if (!lat1.HasValue || !lon1.HasValue || !lat2.HasValue || !lon2.HasValue)
                    return double.MaxValue;

                const double R = 6371000; // Earth's radius in meters
                double dLat = ToRadians(lat2.Value - lat1.Value);
                double dLon = ToRadians(lon2.Value - lon1.Value);
                double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                           Math.Cos(ToRadians(lat1.Value)) * Math.Cos(ToRadians(lat2.Value)) *
                           Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
                double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
                return R * c;
            }

            private static double ToRadians(double angle)
            {
                return Math.PI * angle / 180.0;
            }
        }

        private async Task<Location> GetEmployeeLocation(Guid employeeId)
        {
            var employee = await _context.Employees
                .Include(e => e.Branch)
                .ThenInclude(b => b!.Location)
                .Include(e => e.Company)
                .ThenInclude(c => c!.Location)
                .FirstOrDefaultAsync(e => e.EmployeeID == employeeId);

            if (employee == null)
                throw new Exception("Employee not found");

            var location = employee.Branch?.Location ?? employee.Company?.Location;
            if (location == null)
                throw new Exception("No valid location found for employee (branch or company)");
            return location;
        }

        private bool IsWithinGeofence(double? employeeLat, double? employeeLon, Location location, double radius = 300)
        {
            if (!employeeLat.HasValue || !employeeLon.HasValue || location?.latitude == null || location?.longitude == null)
                return false;

            double distance = GeoHelper.GetDistanceInMeters(
                employeeLat, employeeLon,
                Convert.ToDouble(location.latitude!),
                Convert.ToDouble(location.longitude!));
            return distance <= radius;
        }

        private async Task<AttendanceStatus> GetAttendanceStatus(DateTime date, Guid employeeId, TimeSpan? inTime, TimeSpan? outTime, Guid? shiftId)
        {
            // Check holiday status using CalendarDetail
            var holiday = await _context.CalendarDetail
                .FirstOrDefaultAsync(cd => cd.CalendarDate == date.Date && cd.IsPublicHoliday);
            if (holiday != null)
                return AttendanceStatus.Holiday;

            // Check if it's a rest day (e.g., no valid shift)
            bool isRestDay = !shiftId.HasValue || (await _context.ShiftSchedules
                .AnyAsync(s => s.ShiftID == shiftId && (!s.StartTime.HasValue || !s.EndTime.HasValue)));
            if (isRestDay)
                return AttendanceStatus.RestDay;

            // Check leave status
            var leave = await _context.Leaves
                .FirstOrDefaultAsync(l => l.EmployeeID == employeeId
                                       && l.StartDate.Date <= date.Date
                                       && l.EndDate.Date >= date.Date);
            if (leave != null)
            {
                if (leave.Status == 1) // Approved
                    return AttendanceStatus.Leave;
                if (leave.Status == 2) // Rejected (assuming 2 = Rejected in your system)
                {
                    // Rejected leave means work is expected; fall through to work hour logic
                }
            }

            // Calculate work hours if outTime exists
            decimal workHours = 0;
            int lateMinutes = 0;
            int earlyLeaveMinutes = 0;
            decimal overtimeHours = 0;
            if (outTime.HasValue && inTime.HasValue)
            {
                workHours = (decimal)(outTime.Value - inTime.Value).TotalHours;

                if (shiftId.HasValue)
                {
                    var shift = await _context.ShiftSchedules.FindAsync(shiftId.Value);
                    if (shift != null && shift.StartTime.HasValue)
                    {
                        if (inTime.Value > shift.StartTime.Value)
                        {
                            lateMinutes = (int)(inTime.Value - shift.StartTime.Value).TotalMinutes;
                        }
                        if (shift.EndTime.HasValue)
                        {
                            if (outTime.Value < shift.EndTime.Value)
                            {
                                earlyLeaveMinutes = (int)(shift.EndTime.Value - outTime.Value).TotalMinutes;
                            }
                            if (outTime.Value > shift.EndTime.Value)
                            {
                                overtimeHours = (decimal)(outTime.Value - shift.EndTime.Value).TotalHours;
                            }
                        }
                    }
                }
            }

            // Determine status based on work hours
            if (workHours == 0)
                return AttendanceStatus.Absent;
            else if (workHours > 0 && workHours < 4)
                return AttendanceStatus.HalfDay;
            else if (workHours >= 8)
                return overtimeHours > 0 ? AttendanceStatus.Overtime : AttendanceStatus.Present;
            else if (workHours >= 4 && workHours < 8)
                return AttendanceStatus.Present;

            // Check for late if shift exists
            if (shiftId.HasValue && inTime.HasValue)
            {
                var shift = await _context.ShiftSchedules.FindAsync(shiftId.Value);
                if (shift != null && shift.StartTime.HasValue && inTime.Value > shift.StartTime.Value)
                    return AttendanceStatus.Late;
            }

            return AttendanceStatus.Absent; // Default fallback
        }

        [HttpGet("employee/{employeeId}/location")]
        public async Task<IActionResult> GetEmployeeLocationEndpoint(Guid employeeId)
        {
            try
            {
                var location = await GetEmployeeLocation(employeeId);
                if (location.latitude == null || location.longitude == null)
                    return BadRequest(new { error = "Location coordinates are not defined for this employee." });

                return Ok(new
                {
                    latitude = location.latitude,
                    longitude = location.longitude,
                    radius = 300
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching employee location for employeeId: {EmployeeId}", employeeId);
                return NotFound(new { error = ex.Message });
            }
        }

        [HttpPost("UploadPhoto")]
        public async Task<IActionResult> UploadPhoto(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                _logger.LogWarning("No file uploaded.");
                return BadRequest(new { error = "No file uploaded." });
            }

            if (file.Length > 5 * 1024 * 1024)
            {
                _logger.LogWarning("File size exceeds 5MB limit: {FileSize}", file.Length);
                return BadRequest(new { error = "File size exceeds 5MB limit." });
            }

            if (!file.ContentType.StartsWith("image/"))
            {
                _logger.LogWarning("Invalid file type: {ContentType}", file.ContentType);
                return BadRequest(new { error = "Invalid file type. Only image files are allowed." });
            }

            try
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                    _logger.LogInformation("Created uploads directory: {UploadsFolder}", uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var fileUrl = $"{Request.Scheme}://{Request.Host}/Uploads/{uniqueFileName}";
                _logger.LogInformation("Photo uploaded successfully: {FileUrl}", fileUrl);
                return Ok(new { url = fileUrl });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading photo");
                return StatusCode(500, new { error = $"Error uploading photo: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAttendances()
        {
            try
            {
                var attendance = await _context.Attendance
                    .Include(a => a.Employee)
                    .ThenInclude(e => e.Branch)
                    .Include(a => a.Employee)
                    .ThenInclude(e => e.Department)
                    .OrderByDescending(a => a.Date)
                    .Select(a => new
                    {
                        attendanceId = a.AttendanceID,
                        employeeId = a.EmployeeID,
                        employeeName = a.Employee.FullName,
                        branchName = a.Employee.Branch != null ? a.Employee.Branch.BranchName : null,
                        department = a.Employee.Department != null ? a.Employee.Department.DepartmentName : null,
                        periodId = a.PeriodID,
                        shiftId = a.ShiftID,
                        inTime = a.InTime.ToString(@"hh\:mm\:ss"),
                        outTime = a.OutTime.HasValue ? a.OutTime.Value.ToString(@"hh\:mm\:ss") : null,
                        status = ((AttendanceStatus)a.Status).ToString(),
                        workHours = a.WorkHours,
                        lateMinutes = a.LateMinutes,
                        earlyLeaveMinutes = a.EarlyLeaveMinutes,
                        overtimeHours = a.OvertimeHours,
                        date = a.Date.ToString("yyyy-MM-dd"),
                        inLatitude = a.InLatitude,
                        inLongitude = a.InLongitude,
                        outLatitude = a.OutLatitude,
                        outLongitude = a.OutLongitude,
                        timeInPhotoUrl = a.TimeInPhotoURL,
                        timeOutPhotoURL = a.TimeOutPhotoURL,
                        notes = a.Notes,
                        approvalStatus = a.ApprovalStatus,
                        createdAt = a.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                        updatedAt = a.UpdatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ")
                    })
                    .ToListAsync();

                if (!attendance.Any())
                {
                    return NotFound(new { error = "No attendance records found." });
                }

                return Ok(attendance);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all attendances");
                return StatusCode(500, new { error = "Error fetching attendance records." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> PostAttendance([FromBody] AttendanceRequest request)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state: {Errors}", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return BadRequest(new { error = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
            }

            if (request.InTime == null || request.Date == null)
            {
                _logger.LogWarning("InTime or Date is missing: InTime={InTime}, Date={Date}", request.InTime, request.Date);
                return BadRequest(new { error = "InTime and Date are required." });
            }

            // Geofence check
            if (request.Latitude.HasValue && request.Longitude.HasValue)
            {
                var location = await GetEmployeeLocation(request.EmployeeId);
                if (location.latitude == null || location.longitude == null)
                    return BadRequest(new { error = "Location coordinates are not defined for this employee." });

                double? employeeLat = request.Latitude.HasValue ? Convert.ToDouble(request.Latitude.Value) : null;
                double? employeeLon = request.Longitude.HasValue ? Convert.ToDouble(request.Longitude.Value) : null;
                if (!IsWithinGeofence(employeeLat, employeeLon, location))
                {
                    _logger.LogWarning("Geofence violation for employee {EmployeeId} at {Lat}, {Lon}", request.EmployeeId, employeeLat, employeeLon);
                    return BadRequest(new { error = $"Cannot confirm attendance: You are outside the allowed geofence area ({300}m radius)." });
                }
            }

            TimeSpan? outTime = null;
            if (request.OutTime.HasValue)
            {
                outTime = request.OutTime.Value;
            }
            else if (request.ShiftId.HasValue)
            {
                var shift = await _context.ShiftSchedules.FindAsync(request.ShiftId.Value);
                if (shift?.EndTime.HasValue == true)
                {
                    var defaultOutTime = shift.EndTime.Value;
                    var currentTime = TimeSpan.FromHours(DateTime.UtcNow.AddHours(3).Hour) + TimeSpan.FromMinutes(DateTime.UtcNow.AddHours(3).Minute);
                    outTime = currentTime > defaultOutTime.Add(TimeSpan.FromHours(2))
                        ? defaultOutTime.Add(TimeSpan.FromHours(2))
                        : (currentTime < defaultOutTime ? defaultOutTime : currentTime);
                }
                else
                {
                    _logger.LogWarning("ShiftId provided but no EndTime: ShiftId={ShiftId}", request.ShiftId);
                    return BadRequest(new { error = "ShiftId provided but ShiftSchedule has no EndTime." });
                }
            }

            if (!DateTime.TryParse(request.Date, out var date))
            {
                _logger.LogWarning("Invalid Date format: {Date}", request.Date);
                return BadRequest(new { error = $"Invalid Date format. Use yyyy-MM-dd. Received: {request.Date}" });
            }

            if (!await _context.Employees.AnyAsync(e => e.EmployeeID == request.EmployeeId))
            {
                _logger.LogWarning("Employee not found: EmployeeId={EmployeeId}", request.EmployeeId);
                return BadRequest(new { error = $"Invalid EmployeeId: {request.EmployeeId} not found." });
            }

            if (!await _context.Periods.AnyAsync(p => p.PeriodID == request.PeriodId))
            {
                _logger.LogWarning("Period not found: PeriodId={PeriodId}", request.PeriodId);
                return BadRequest(new { error = $"Invalid PeriodId: {request.PeriodId} not found." });
            }

            if (request.ShiftId.HasValue && !await _context.ShiftSchedules.AnyAsync(s => s.ShiftID == request.ShiftId))
            {
                _logger.LogWarning("Shift not found: ShiftId={ShiftId}", request.ShiftId);
                return BadRequest(new { error = $"Invalid ShiftId: {request.ShiftId} not found." });
            }

            var existingAttendance = await _context.Attendance
                .FirstOrDefaultAsync(a => a.EmployeeID == request.EmployeeId && a.Date == date.Date);
            if (existingAttendance != null)
            {
                _logger.LogWarning("Attendance already exists: EmployeeId={EmployeeId}, Date={Date}", request.EmployeeId, date.Date);
                return Conflict(new { error = $"Attendance record already exists for EmployeeId {request.EmployeeId} on {date.Date}. Use PUT to update." });
            }

            // Determine attendance status
            var status = await GetAttendanceStatus(date, request.EmployeeId, request.InTime, outTime, request.ShiftId);

            decimal deductionAmount = 0;
            decimal hourlyRate = 150;
            int lateMinutes = 0;
            int earlyLeaveMinutes = 0;
            decimal overtimeHours = 0;
            decimal workHours = 0;

            if (outTime.HasValue && request.InTime.HasValue)
            {
                workHours = (decimal)(outTime.Value - request.InTime.Value).TotalHours;
                if (request.ShiftId.HasValue)
                {
                    var shift = await _context.ShiftSchedules.FindAsync(request.ShiftId.Value);
                    if (shift != null && shift.StartTime.HasValue)
                    {
                        if (request.InTime.Value > shift.StartTime.Value)
                        {
                            lateMinutes = (int)(request.InTime.Value - shift.StartTime.Value).TotalMinutes;
                        }
                        if (shift.EndTime.HasValue)
                        {
                            if (outTime.Value < shift.EndTime.Value)
                            {
                                earlyLeaveMinutes = (int)(shift.EndTime.Value - outTime.Value).TotalMinutes;
                            }
                            if (outTime.Value > shift.EndTime.Value)
                            {
                                overtimeHours = (decimal)(outTime.Value - shift.EndTime.Value).TotalHours;
                            }
                        }
                    }
                }
            }

            if (lateMinutes > 0)
            {
                deductionAmount = ((decimal)lateMinutes / 60) * hourlyRate;
            }
            var leave = await _context.Leaves
                .FirstOrDefaultAsync(l => l.EmployeeID == request.EmployeeId
                                       && l.StartDate.Date <= date.Date
                                       && l.EndDate.Date >= date.Date);
            if (status == AttendanceStatus.Absent && (leave == null || (leave != null && leave.Status != 1)))
            {
                deductionAmount = hourlyRate * 8; // Full day deduction if not approved leave
            }

            var attendance = new Attendance
            {
                AttendanceID = Guid.NewGuid(),
                EmployeeID = request.EmployeeId,
                PeriodID = request.PeriodId,
                ShiftID = request.ShiftId,
                InTime = request.InTime.Value,
                OutTime = outTime,
                Status = (int)status,
                WorkHours = workHours,
                LateMinutes = lateMinutes,
                EarlyLeaveMinutes = earlyLeaveMinutes,
                OvertimeHours = overtimeHours,
                Date = date.Date,
                InLatitude = request.Latitude,
                InLongitude = request.Longitude,
                OutLatitude = outTime.HasValue ? request.Latitude : null,
                OutLongitude = outTime.HasValue ? request.Longitude : null,
                TimeInPhotoURL = request.PhotoUrl,
                TimeOutPhotoURL = outTime.HasValue ? request.PhotoUrl : null,
                Notes = (request.Notes ?? "") + $" Deduction: {deductionAmount}",
                ApprovalStatus = request.ApprovalStatus ?? 0,
                CreatedAt = DateTime.UtcNow.AddHours(3), // Adjust for EAT
                UpdatedAt = DateTime.UtcNow.AddHours(3)
            };

            _context.Attendance.Add(attendance);

            try
            {
                await _context.SaveChangesAsync();
                var response = new
                {
                    attendanceId = attendance.AttendanceID,
                    employeeId = attendance.EmployeeID,
                    periodId = attendance.PeriodID,
                    shiftId = attendance.ShiftID,
                    inTime = attendance.InTime.ToString(@"hh\:mm\:ss"),
                    outTime = attendance.OutTime?.ToString(@"hh\:mm\:ss"),
                    status = ((AttendanceStatus)attendance.Status).ToString(),
                    workHours = attendance.WorkHours,
                    lateMinutes = attendance.LateMinutes,
                    earlyLeaveMinutes = attendance.EarlyLeaveMinutes,
                    overtimeHours = attendance.OvertimeHours,
                    date = attendance.Date.ToString("yyyy-MM-dd"),
                    inLatitude = attendance.InLatitude,
                    inLongitude = attendance.InLongitude,
                    outLatitude = attendance.OutLatitude,
                    outLongitude = attendance.OutLongitude,
                    timeInPhotoUrl = attendance.TimeInPhotoURL,
                    timeOutPhotoURL = attendance.TimeOutPhotoURL,
                    notes = attendance.Notes,
                    approvalStatus = attendance.ApprovalStatus,
                    createdAt = attendance.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    updatedAt = attendance.UpdatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    deductionAmount = deductionAmount
                };
                _logger.LogInformation("Attendance created: AttendanceId={AttendanceId}", attendance.AttendanceID);
                return CreatedAtAction(nameof(GetAttendanceById), new { id = attendance.AttendanceID }, response);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error while saving attendance for EmployeeId={EmployeeId}", request.EmployeeId);
                Console.WriteLine($"Request Data: EmployeeId={request.EmployeeId}, PeriodId={request.PeriodId}, ShiftId={request.ShiftId}, InTime={request.InTime}, OutTime={request.OutTime}, Date={request.Date}, Status={request.Status}, WorkHours={request.WorkHours}, LateMinutes={request.LateMinutes}, EarlyLeaveMinutes={request.EarlyLeaveMinutes}, OvertimeHours={request.OvertimeHours}, ApprovalStatus={request.ApprovalStatus}");
                return StatusCode(500, new { error = "Database error while saving attendance. Details: " + (ex.InnerException?.Message ?? ex.Message) });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAttendance(Guid id, [FromBody] AttendanceUpdateRequest request)
        {
            var attendance = await _context.Attendance
                .Include(a => a.Employee)
                .ThenInclude(e => e.Branch)
                .ThenInclude(b => b!.Location)
                .Include(a => a.Employee)
                .ThenInclude(e => e.Company)
                .ThenInclude(c => c!.Location)
                .Include(a => a.ShiftSchedule)
                .FirstOrDefaultAsync(a => a.AttendanceID == id);

            if (attendance == null)
            {
                _logger.LogWarning("Attendance record not found: AttendanceId={Id}", id);
                return NotFound(new { error = "Attendance record not found." });
            }

            // Geofence check for OutTime
            if (request.Latitude.HasValue && request.Longitude.HasValue)
            {
                var location = await GetEmployeeLocation(attendance.EmployeeID);
                if (location.latitude == null || location.longitude == null)
                    return BadRequest(new { error = "Location coordinates are not defined for this employee." });

                double? employeeLat = request.Latitude.HasValue ? Convert.ToDouble(request.Latitude.Value) : null;
                double? employeeLon = request.Longitude.HasValue ? Convert.ToDouble(request.Longitude.Value) : null;
                if (!IsWithinGeofence(employeeLat, employeeLon, location))
                {
                    _logger.LogWarning("Geofence violation for update: AttendanceId={Id}, Lat={Lat}, Lon={Lon}", id, employeeLat, employeeLon);
                    return BadRequest(new { error = $"Cannot confirm attendance: You are outside the allowed geofence area ({300}m radius)." });
                }
            }

            TimeSpan? outTime = null;
            if (!string.IsNullOrEmpty(request.OutTime) && TimeSpan.TryParse(request.OutTime, out var parsedOutTime))
            {
                outTime = parsedOutTime;
            }

            // Determine attendance status
            var status = await GetAttendanceStatus(attendance.Date, attendance.EmployeeID, attendance.InTime, outTime ?? attendance.OutTime, attendance.ShiftID);

            decimal deductionAmount = 0;
            decimal hourlyRate = 150;
            int lateMinutes = attendance.LateMinutes;
            int earlyLeaveMinutes = attendance.EarlyLeaveMinutes;
            decimal overtimeHours = attendance.OvertimeHours;
            decimal workHours = attendance.WorkHours;

            if (outTime != null)
            {
                workHours = (decimal)(outTime.Value - attendance.InTime).TotalHours;
                if (attendance.ShiftSchedule?.StartTime.HasValue == true)
                {
                    if (attendance.InTime > attendance.ShiftSchedule.StartTime.Value)
                    {
                        lateMinutes = (int)(attendance.InTime - attendance.ShiftSchedule.StartTime.Value).TotalMinutes;
                    }
                    if (attendance.ShiftSchedule.EndTime.HasValue)
                    {
                        if (outTime.Value < attendance.ShiftSchedule.EndTime.Value)
                        {
                            earlyLeaveMinutes = (int)(attendance.ShiftSchedule.EndTime.Value - outTime.Value).TotalMinutes;
                        }
                        if (outTime.Value > attendance.ShiftSchedule.EndTime.Value)
                        {
                            overtimeHours = (decimal)(outTime.Value - attendance.ShiftSchedule.EndTime.Value).TotalHours;
                        }
                    }
                }
            }

            if (lateMinutes > 0)
            {
                deductionAmount = ((decimal)lateMinutes / 60) * hourlyRate;
            }
            var leave = await _context.Leaves
                .FirstOrDefaultAsync(l => l.EmployeeID == attendance.EmployeeID
                                       && l.StartDate.Date <= attendance.Date
                                       && l.EndDate.Date >= attendance.Date);
            if (status == AttendanceStatus.Absent && (leave == null || (leave != null && leave.Status != 1)))
            {
                deductionAmount = hourlyRate * 8; // Full day deduction if not approved leave
            }

            // Update attendance record
            attendance.OutTime = outTime;
            attendance.WorkHours = workHours;
            attendance.LateMinutes = lateMinutes;
            attendance.EarlyLeaveMinutes = earlyLeaveMinutes;
            attendance.OvertimeHours = overtimeHours;
            attendance.Status = (int)status;
            attendance.OutLatitude = request.Latitude;
            attendance.OutLongitude = request.Longitude;
            attendance.TimeOutPhotoURL = request.PhotoUrl;
            attendance.Notes = request.Notes ?? attendance.Notes;
            attendance.ApprovalStatus = request.ApprovalStatus ?? attendance.ApprovalStatus;
            attendance.UpdatedAt = DateTime.UtcNow.AddHours(3); // Adjust for EAT

            try
            {
                await _context.SaveChangesAsync();
                var response = new
                {
                    attendanceId = attendance.AttendanceID,
                    employeeId = attendance.EmployeeID,
                    periodId = attendance.PeriodID,
                    shiftId = attendance.ShiftID,
                    inTime = attendance.InTime.ToString(@"hh\:mm\:ss"),
                    outTime = attendance.OutTime?.ToString(@"hh\:mm\:ss"),
                    status = ((AttendanceStatus)attendance.Status).ToString(),
                    workHours = attendance.WorkHours,
                    lateMinutes = attendance.LateMinutes,
                    earlyLeaveMinutes = attendance.EarlyLeaveMinutes,
                    overtimeHours = attendance.OvertimeHours,
                    date = attendance.Date.ToString("yyyy-MM-dd"),
                    inLatitude = attendance.InLatitude,
                    inLongitude = attendance.InLongitude,
                    outLatitude = attendance.OutLatitude,
                    outLongitude = attendance.OutLongitude,
                    timeInPhotoUrl = attendance.TimeInPhotoURL,
                    timeOutPhotoURL = attendance.TimeOutPhotoURL,
                    notes = attendance.Notes,
                    approvalStatus = attendance.ApprovalStatus,
                    createdAt = attendance.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    updatedAt = attendance.UpdatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    deductionAmount = deductionAmount
                };
                _logger.LogInformation("Attendance updated: AttendanceId={AttendanceId}", attendance.AttendanceID);
                return Ok(response);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error while updating attendance: AttendanceId={Id}", id);
                Console.WriteLine($"Update Request Data: Id={id}, OutTime={request.OutTime}, Latitude={request.Latitude}, Longitude={request.Longitude}, ApprovalStatus={request.ApprovalStatus}");
                return StatusCode(500, new { error = "Database error while updating attendance. Details: " + (ex.InnerException?.Message ?? ex.Message) });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAttendance(Guid id)
        {
            var attendance = await _context.Attendance.FindAsync(id);
            if (attendance == null)
            {
                _logger.LogWarning("Attendance record not found for deletion: AttendanceId={Id}", id);
                return NotFound(new { error = "Attendance record not found." });
            }

            _context.Attendance.Remove(attendance);
            try
            {
                await _context.SaveChangesAsync();
                _logger.LogInformation("Attendance deleted: AttendanceId={AttendanceId}", id);
                return NoContent();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error while deleting attendance: AttendanceId={Id}", id);
                Console.WriteLine($"Delete Request Data: Id={id}");
                return StatusCode(500, new { error = "Database error while deleting attendance. Details: " + (ex.InnerException?.Message ?? ex.Message) });
            }
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetAttendanceByEmployeeId(Guid employeeId)
        {
            if (!await _context.Employees.AnyAsync(e => e.EmployeeID == employeeId))
            {
                _logger.LogWarning("Employee not found: EmployeeId={EmployeeId}", employeeId);
                return NotFound(new { error = "Employee not found." });
            }

            try
            {
                var attendance = await _context.Attendance
                    .Where(a => a.EmployeeID == employeeId)
                    .OrderByDescending(a => a.Date)
                    .Select(a => new
                    {
                        attendanceId = a.AttendanceID,
                        employeeId = a.EmployeeID,
                        periodId = a.PeriodID,
                        shiftId = a.ShiftID,
                        inTime = a.InTime.ToString(@"hh\:mm\:ss"),
                        outTime = a.OutTime.HasValue ? a.OutTime.Value.ToString(@"hh\:mm\:ss") : null,
                        status = ((AttendanceStatus)a.Status).ToString(),
                        workHours = a.WorkHours,
                        lateMinutes = a.LateMinutes,
                        earlyLeaveMinutes = a.EarlyLeaveMinutes,
                        overtimeHours = a.OvertimeHours,
                        date = a.Date.ToString("yyyy-MM-dd"),
                        inLatitude = a.InLatitude,
                        inLongitude = a.InLongitude,
                        outLatitude = a.OutLatitude,
                        outLongitude = a.OutLongitude,
                        timeInPhotoUrl = a.TimeInPhotoURL,
                        timeOutPhotoURL = a.TimeOutPhotoURL,
                        notes = a.Notes,
                        approvalStatus = a.ApprovalStatus,
                        createdAt = a.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                        updatedAt = a.UpdatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ")
                    })
                    .ToListAsync();

                if (!attendance.Any())
                {
                    return NotFound(new { error = "No attendance records found for the employee." });
                }

                return Ok(attendance);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching attendance for employee: EmployeeId={EmployeeId}", employeeId);
                return StatusCode(500, new { error = "Error fetching attendance records." });
            }
        }

        [HttpGet("period/{periodId}")]
        public async Task<IActionResult> GetAttendanceByPeriodId(Guid periodId)
        {
            if (!await _context.Periods.AnyAsync(p => p.PeriodID == periodId))
            {
                _logger.LogWarning("Period not found: PeriodId={PeriodId}", periodId);
                return NotFound(new { error = "Period not found." });
            }

            try
            {
                var attendance = await _context.Attendance
                    .Where(a => a.PeriodID == periodId)
                    .OrderByDescending(a => a.Date)
                    .Select(a => new
                    {
                        attendanceId = a.AttendanceID,
                        employeeId = a.EmployeeID,
                        periodId = a.PeriodID,
                        shiftId = a.ShiftID,
                        inTime = a.InTime.ToString(@"hh\:mm\:ss"),
                        outTime = a.OutTime.HasValue ? a.OutTime.Value.ToString(@"hh\:mm\:ss") : null,
                        status = ((AttendanceStatus)a.Status).ToString(),
                        workHours = a.WorkHours,
                        lateMinutes = a.LateMinutes,
                        earlyLeaveMinutes = a.EarlyLeaveMinutes,
                        overtimeHours = a.OvertimeHours,
                        date = a.Date.ToString("yyyy-MM-dd"),
                        inLatitude = a.InLatitude,
                        inLongitude = a.InLongitude,
                        outLatitude = a.OutLatitude,
                        outLongitude = a.OutLongitude,
                        timeInPhotoUrl = a.TimeInPhotoURL,
                        timeOutPhotoURL = a.TimeOutPhotoURL,
                        notes = a.Notes,
                        approvalStatus = a.ApprovalStatus,
                        createdAt = a.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                        updatedAt = a.UpdatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ")
                    })
                    .ToListAsync();

                if (!attendance.Any())
                {
                    return NotFound(new { error = "No attendance records found for the period." });
                }

                return Ok(attendance);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching attendance for period: PeriodId={PeriodId}", periodId);
                return StatusCode(500, new { error = "Error fetching attendance records." });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAttendanceById(Guid id)
        {
            try
            {
                var attendance = await _context.Attendance
                    .Where(a => a.AttendanceID == id)
                    .Select(a => new
                    {
                        attendanceId = a.AttendanceID,
                        employeeId = a.EmployeeID,
                        periodId = a.PeriodID,
                        shiftId = a.ShiftID,
                        inTime = a.InTime.ToString(@"hh\:mm\:ss"),
                        outTime = a.OutTime.HasValue ? a.OutTime.Value.ToString(@"hh\:mm\:ss") : null,
                        status = ((AttendanceStatus)a.Status).ToString(),
                        workHours = a.WorkHours,
                        lateMinutes = a.LateMinutes,
                        earlyLeaveMinutes = a.EarlyLeaveMinutes,
                        overtimeHours = a.OvertimeHours,
                        date = a.Date.ToString("yyyy-MM-dd"),
                        inLatitude = a.InLatitude,
                        inLongitude = a.InLongitude,
                        outLatitude = a.OutLatitude,
                        outLongitude = a.OutLongitude,
                        timeInPhotoUrl = a.TimeInPhotoURL,
                        timeOutPhotoURL = a.TimeOutPhotoURL,
                        notes = a.Notes,
                        approvalStatus = a.ApprovalStatus,
                        createdAt = a.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                        updatedAt = a.UpdatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ")
                    })
                    .FirstOrDefaultAsync();

                if (attendance == null)
                {
                    return NotFound(new { error = "Attendance record not found." });
                }

                return Ok(attendance);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching attendance by id: AttendanceId={Id}", id);
                return StatusCode(500, new { error = "Error fetching attendance record." });
            }
        }
    }

    public class AttendanceRequest
    {
        public Guid EmployeeId { get; set; }
        public Guid PeriodId { get; set; }
        public Guid? ShiftId { get; set; }
        public TimeSpan? InTime { get; set; }
        public TimeSpan? OutTime { get; set; }
        public int? Status { get; set; }
        public string? PhotoUrl { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string? Date { get; set; }
        public string? Notes { get; set; }
        public decimal? WorkHours { get; set; }
        public int? LateMinutes { get; set; }
        public int? EarlyLeaveMinutes { get; set; }
        public decimal? OvertimeHours { get; set; }
        public int? ApprovalStatus { get; set; }
    }

    public class AttendanceUpdateRequest
    {
        public string? OutTime { get; set; }
        public string? PhotoUrl { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string? Notes { get; set; }
        public int? ApprovalStatus { get; set; }
    }
}