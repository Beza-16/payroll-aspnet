// using Microsoft.EntityFrameworkCore;
// using payroll.web.Data;
// using payroll.web.Models;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;

// namespace payroll.web.Services
// {
//     public class PayrollService
//     {
//         private readonly PayrollDbContext _context;
//         private readonly ILogger<PayrollService> _logger;

//         public PayrollService(PayrollDbContext context, ILogger<PayrollService> logger)
//         {
//             _context = context ?? throw new ArgumentNullException(nameof(context));
//             _logger = logger ?? throw new ArgumentNullException(nameof(logger));
//         }

//         public async Task<List<EmployeeDailyPayroll>> CalculateDailyPayrollAsync(Guid employeeId, Guid periodId)
//         {
//             _logger.LogInformation("Calculating daily payroll for EmployeeId {EmployeeId}, PeriodId {PeriodId}", employeeId, periodId);

//             // Validate inputs
//             if (employeeId == Guid.Empty || periodId == Guid.Empty)
//             {
//                 _logger.LogError("Invalid input: EmployeeId={EmployeeId}, PeriodId={PeriodId}", employeeId, periodId);
//                 throw new ArgumentException("EmployeeId and PeriodId are required.");
//             }

//             // Fetch employee data
//             var employee = await _context.Employees
//                 .AsNoTracking()
//                 .FirstOrDefaultAsync(e => e.EmployeeID == employeeId);
//             if (employee == null)
//             {
//                 _logger.LogError("Employee not found: EmployeeId={EmployeeId}", employeeId);
//                 throw new ArgumentException($"Employee with ID {employeeId} not found.");
//             }

//             // Fetch period data
//             var period = await _context.Periods
//                 .AsNoTracking()
//                 .FirstOrDefaultAsync(p => p.PeriodID == periodId);
//             if (period == null)
//             {
//                 _logger.LogError("Period not found: PeriodId={PeriodId}", periodId);
//                 throw new ArgumentException($"Period with ID {periodId} not found.");
//             }

//             // Fetch work arrangement for standard daily hours
//             var workArrangement = await _context.WorkArrangements
//                 .AsNoTracking()
//                 .FirstOrDefaultAsync(wa => wa.EmployeeID == employeeId && (wa.EndDate == null || wa.EndDate >= period.StartDate));
//             if (workArrangement == null)
//             {
//                 _logger.LogError("No active work arrangement for EmployeeId={EmployeeId}", employeeId);
//                 throw new ArgumentException($"No active work arrangement found for employee {employeeId}.");
//             }
//             decimal standardDailyHours = workArrangement.StandardDailyHours ?? 8m;

//             // Fetch basic salary from Earnings or fallback to most recent basic salary
//             var basicSalary = await _context.Earnings
//                 .AsNoTracking()
//                 .Where(e => e.EmployeeID == employeeId && e.PeriodID == periodId && e.IsBasic && e.Status != "Cancelled")
//                 .Select(e => e.Amount)
//                 .FirstOrDefaultAsync();
//             if (basicSalary == 0)
//             {
//                 basicSalary = await _context.Earnings
//                     .AsNoTracking()
//                     .Where(e => e.EmployeeID == employeeId && e.IsBasic && e.Status != "Cancelled")
//                     .OrderByDescending(e => e.CreatedAt)
//                     .Select(e => e.Amount)
//                     .FirstOrDefaultAsync();
//                 if (basicSalary == 0)
//                 {
//                     _logger.LogError("No basic salary found for EmployeeId={EmployeeId}, PeriodId={PeriodId}", employeeId, periodId);
//                     throw new InvalidOperationException($"No basic salary defined for employee {employeeId}.");
//                 }
//                 _logger.LogWarning("Using most recent basic salary {BasicSalary} for EmployeeId={EmployeeId}", basicSalary, employeeId);
//             }

//             // Calculate total working days
//             var calendarDetails = await _context.CalendarDetail
//                 .AsNoTracking()
//                 .Where(c => c.PeriodID == periodId)
//                 .ToListAsync();
//             int totalWorkingDays = calendarDetails.Count(cd => cd.IsWorkingDay);
//             if (totalWorkingDays == 0)
//             {
//                 _logger.LogError("No working days in PeriodId={PeriodId}", periodId);
//                 throw new InvalidOperationException("No working days defined for this period.");
//             }

//             // Calculate hourly rate
//             decimal dailySalary = basicSalary / totalWorkingDays;
//             decimal hourlyRate = dailySalary / standardDailyHours;

//             // Fetch attendance and leaves
//             var attendanceRecords = await _context.Attendance
//                 .AsNoTracking()
//                 .Where(a => a.EmployeeID == employeeId && a.Date >= period.StartDate && a.Date <= period.EndDate)
//                 .Include(a => a.ShiftSchedule)
//                 .ToDictionaryAsync(a => a.Date.Date, a => a);

//             var overtimeRates = await _context.OvertimeRates
//                 .AsNoTracking()
//                 .ToDictionaryAsync(or => or.DayType, or => or.Multiplier);

//             var leaves = await _context.Leaves
//                 .AsNoTracking()
//                 .Where(l => l.EmployeeID == employeeId
//                          && l.Status == 1
//                          && l.StartDate.Date <= period.EndDate
//                          && l.EndDate.Date >= period.StartDate)
//                 .ToListAsync();

//             var result = new List<EmployeeDailyPayroll>();
//             decimal totalOvertimePay = 0m;

//             // Process each day
//             foreach (var calendarDay in calendarDetails)
//             {
//                 var dailyPayroll = new EmployeeDailyPayroll
//                 {
//                     Date = calendarDay.CalendarDate,
//                     DayName = calendarDay.DayName ?? "Unknown",
//                     Status = AttendanceStatus.Absent.ToString(),
//                     WorkHours = 0,
//                     OvertimeHours = 0,
//                     OvertimePay = 0,
//                     DeductionAmount = 0
//                 };

//                 // Determine day type
//                 DayType dayType = calendarDay.IsPublicHoliday ? DayType.PublicHoliday :
//                                   calendarDay.IsWeekend ? DayType.Weekend : DayType.Normal;

//                 // Check for leave
//                 bool isOnLeave = leaves.Any(l => l.StartDate.Date <= calendarDay.CalendarDate.Date
//                                               && l.EndDate.Date >= calendarDay.CalendarDate.Date);
//                 if (isOnLeave)
//                 {
//                     dailyPayroll.Status = AttendanceStatus.Leave.ToString();
//                     // Deduction logic moved to DeductionService
//                 }
//                 else if (attendanceRecords.TryGetValue(calendarDay.CalendarDate.Date, out var attendance))
//                 {
//                     // Use attendance data
//                     dailyPayroll.Status = ((AttendanceStatus)attendance.Status).ToString();
//                     dailyPayroll.WorkHours = attendance.WorkHours;
//                     dailyPayroll.OvertimeHours = attendance.OvertimeHours;

//                     // Deductions for late or early leave (to be moved to DeductionService)
//                     if (attendance.LateMinutes > 0)
//                     {
//                         dailyPayroll.DeductionAmount = (attendance.LateMinutes / 60m) * hourlyRate;
//                     }
//                     else if (dailyPayroll.Status == AttendanceStatus.EarlyLeave.ToString())
//                     {
//                         dailyPayroll.DeductionAmount = (standardDailyHours - attendance.WorkHours) * hourlyRate;
//                     }
//                     else if (dailyPayroll.Status == AttendanceStatus.HalfDay.ToString())
//                     {
//                         dailyPayroll.DeductionAmount = (standardDailyHours / 2m) * hourlyRate;
//                     }

//                     // Calculate overtime pay
//                     if (attendance.OvertimeHours > 0)
//                     {
//                         decimal overtimePay = 0;
//                         if (dayType == DayType.Normal)
//                         {
//                             decimal overtimeMultiplier = 1.25m; // Default to daytime
//                             if (attendance.ShiftSchedule?.EndTime != null)
//                             {
//                                 var shiftEnd = attendance.Date.Date.Add(attendance.ShiftSchedule.EndTime.Value);
//                                 var otStart = shiftEnd;
//                                 var otEnd = otStart.AddHours((double)attendance.OvertimeHours);
//                                 TimeSpan dayStart = new TimeSpan(6, 0, 0);
//                                 TimeSpan dayEnd = new TimeSpan(22, 0, 0);
//                                 bool isNighttime = otStart.TimeOfDay >= dayEnd || otStart.TimeOfDay < dayStart;
//                                 overtimeMultiplier = isNighttime ? 1.5m : 1.25m;
//                             }
//                             overtimePay = attendance.OvertimeHours * hourlyRate * overtimeMultiplier;
//                         }
//                         else if (overtimeRates.TryGetValue(dayType.ToString(), out var multiplier))
//                         {
//                             overtimePay = attendance.OvertimeHours * hourlyRate * multiplier;
//                         }

//                         dailyPayroll.OvertimePay = Math.Round(overtimePay, 2);
//                         totalOvertimePay += dailyPayroll.OvertimePay;
//                     }
//                 }
//                 else if (calendarDay.IsWorkingDay && !calendarDay.IsPublicHoliday && !calendarDay.IsWeekend)
//                 {
//                     // Absent on a working day
//                     dailyPayroll.DeductionAmount = hourlyRate * standardDailyHours;
//                 }

//                 result.Add(dailyPayroll);
//             }

//             // Store overtime in Earnings table if applicable
//             if (totalOvertimePay > 0)
//             {
//                 var overtimeEarningType = await _context.EarningTypes
//                     .FirstOrDefaultAsync(et => et.Name == "Overtime");
//                 if (overtimeEarningType == null)
//                 {
//                     _logger.LogError("Overtime earning type not found.");
//                     throw new InvalidOperationException("Overtime earning type not found.");
//                 }

//                 // Check if overtime earning already exists to avoid duplicates
//                 var existingOvertime = await _context.Earnings
//                     .FirstOrDefaultAsync(e => e.EmployeeID == employeeId && e.PeriodID == periodId
//                         && e.EarningTypeID == overtimeEarningType.EarningTypeID && e.Status != "Cancelled");

//                 if (existingOvertime == null)
//                 {
//                     var overtimeEarning = new Earnings
//                     {
//                         EarningID = Guid.NewGuid(),
//                         EmployeeID = employeeId,
//                         PeriodID = periodId,
//                         EarningTypeID = overtimeEarningType.EarningTypeID,
//                         Amount = Math.Round(totalOvertimePay, 2),
//                         StartDate = period.StartDate,
//                         EndDate = period.EndDate,
//                         Status = "Pending",
//                         Taxability = "Taxable",
//                         TaxableRate = null,
//                         IsBasic = false,
//                         CreatedAt = DateTime.UtcNow.AddHours(3),
//                         UpdatedAt = DateTime.UtcNow.AddHours(3)
//                     };
//                     _context.Earnings.Add(overtimeEarning);
//                     await _context.SaveChangesAsync();
//                     _logger.LogInformation("Stored overtime earning of {Amount} for EmployeeId {EmployeeId}, PeriodId {PeriodId}", totalOvertimePay, employeeId, periodId);
//                 }
//                 else
//                 {
//                     // Update existing overtime earning
//                     existingOvertime.Amount = Math.Round(totalOvertimePay, 2);
//                     existingOvertime.UpdatedAt = DateTime.UtcNow.AddHours(3);
//                     await _context.SaveChangesAsync();
//                     _logger.LogInformation("Updated overtime earning to {Amount} for EmployeeId {EmployeeId}, PeriodId {PeriodId}", totalOvertimePay, employeeId, periodId);
//                 }
//             }

//             _logger.LogInformation("Successfully calculated daily payroll for EmployeeId {EmployeeId}, PeriodId {PeriodId} with {Count} records",
//                 employeeId, periodId, result.Count);
//             return result;
//         }
//     }

//     public class EmployeeDailyPayroll
//     {
//         public DateTime Date { get; set; }
//         public string? DayName { get; set; }
//         public string? Status { get; set; }
//         public decimal WorkHours { get; set; }
//         public decimal OvertimeHours { get; set; }
//         public decimal OvertimePay { get; set; }
//         public decimal DeductionAmount { get; set; }
//     }
// }


using Microsoft.EntityFrameworkCore;
using payroll.web.Data;
using payroll.web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PayrollSystem.DTOs;

namespace payroll.web.Services
{
    public class PayrollService
    {
        private readonly PayrollDbContext _context;
        private readonly IDeductionService _deductionService;
        private readonly ILogger<PayrollService> _logger;

        public PayrollService(PayrollDbContext context, IDeductionService deductionService, ILogger<PayrollService> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _deductionService = deductionService ?? throw new ArgumentNullException(nameof(deductionService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<List<EmployeeDailyPayroll>> CalculateDailyPayrollAsync(Guid employeeId, Guid periodId)
        {
            _logger.LogInformation("Calculating daily payroll for EmployeeId {EmployeeId}, PeriodId {PeriodId}", employeeId, periodId);

            if (employeeId == Guid.Empty || periodId == Guid.Empty)
            {
                _logger.LogError("Invalid input: EmployeeId={EmployeeId}, PeriodId={PeriodId}", employeeId, periodId);
                throw new ArgumentException("EmployeeId and PeriodId are required.");
            }

            var employee = await _context.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.EmployeeID == employeeId);
            if (employee == null)
            {
                _logger.LogError("Employee not found: EmployeeId={EmployeeId}", employeeId);
                throw new ArgumentException($"Employee with ID {employeeId} not found.");
            }

            var period = await _context.Periods
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PeriodID == periodId);
            if (period == null)
            {
                _logger.LogError("Period not found: PeriodId={PeriodId}", periodId);
                throw new ArgumentException($"Period with ID {periodId} not found.");
            }

            var workArrangement = await _context.WorkArrangements
                .AsNoTracking()
                .FirstOrDefaultAsync(wa => wa.EmployeeID == employeeId && (wa.EndDate == null || wa.EndDate >= period.StartDate));
            if (workArrangement == null)
            {
                _logger.LogError("No active work arrangement for EmployeeId={EmployeeId}", employeeId);
                throw new ArgumentException($"No active work arrangement found for employee {employeeId}.");
            }
            decimal standardDailyHours = workArrangement.StandardDailyHours ?? 8m;

            var basicSalary = await _context.Earnings
                .AsNoTracking()
                .Where(e => e.EmployeeID == employeeId && e.PeriodID == periodId && e.IsBasic && e.Status != "Cancelled")
                .Select(e => e.Amount)
                .FirstOrDefaultAsync();
            if (basicSalary == 0)
            {
                basicSalary = await _context.Earnings
                    .AsNoTracking()
                    .Where(e => e.EmployeeID == employeeId && e.IsBasic && e.Status != "Cancelled")
                    .OrderByDescending(e => e.CreatedAt)
                    .Select(e => e.Amount)
                    .FirstOrDefaultAsync();
                if (basicSalary == 0)
                {
                    _logger.LogError("No basic salary found for EmployeeId={EmployeeId}, PeriodId={PeriodId}", employeeId, periodId);
                    throw new InvalidOperationException($"No basic salary defined for employee {employeeId}.");
                }
                _logger.LogWarning("Using most recent basic salary {BasicSalary} for EmployeeId={EmployeeId}", basicSalary, employeeId);
            }

            var calendarDetails = await _context.CalendarDetail
                .AsNoTracking()
                .Where(c => c.PeriodID == periodId)
                .ToListAsync();
            int totalWorkingDays = calendarDetails.Count(cd => cd.IsWorkingDay);
            if (totalWorkingDays == 0)
            {
                _logger.LogError("No working days in PeriodId={PeriodId}", periodId);
                throw new InvalidOperationException("No working days defined for this period.");
            }

            decimal dailySalary = basicSalary / totalWorkingDays;
            decimal hourlyRate = dailySalary / standardDailyHours;

            var attendanceRecords = await _context.Attendance
                .AsNoTracking()
                .Where(a => a.EmployeeID == employeeId && a.Date >= period.StartDate && a.Date <= period.EndDate)
                .Include(a => a.ShiftSchedule)
                .ToDictionaryAsync(a => a.Date.Date, a => a);

            var overtimeRates = await _context.OvertimeRates
                .AsNoTracking()
                .ToDictionaryAsync(or => or.DayType, or => or.Multiplier);

            var leaves = await _context.Leaves
                .AsNoTracking()
                .Where(l => l.EmployeeID == employeeId
                         && l.Status == 1
                         && l.StartDate.Date <= period.EndDate
                         && l.EndDate.Date >= period.StartDate)
                .ToListAsync();

            var latenessDeductionType = await _context.DeductionTypes
                .FirstOrDefaultAsync(dt => dt.DeductionTypeName == "Lateness Penalty");
            var earlyLeaveDeductionType = await _context.DeductionTypes
                .FirstOrDefaultAsync(dt => dt.DeductionTypeName == "Early Leave Penalty");
            var absenceDeductionType = await _context.DeductionTypes
                .FirstOrDefaultAsync(dt => dt.DeductionTypeName == "Absence Deduction");
            var halfDayDeductionType = await _context.DeductionTypes
                .FirstOrDefaultAsync(dt => dt.DeductionTypeName == "HalfDay Deduction");

            if (latenessDeductionType == null || earlyLeaveDeductionType == null || absenceDeductionType == null || halfDayDeductionType == null)
            {
                _logger.LogError("Required deduction types (Lateness Penalty, Early Leave Penalty, Absence Deduction, HalfDay Deduction) not found.");
                throw new InvalidOperationException("Required deduction types not found.");
            }

            var result = new List<EmployeeDailyPayroll>();
            decimal totalOvertimePay = 0m;

            foreach (var calendarDay in calendarDetails)
            {
                var dailyPayroll = new EmployeeDailyPayroll
                {
                    Date = calendarDay.CalendarDate,
                    DayName = calendarDay.DayName ?? "Unknown",
                    Status = AttendanceStatus.Absent.ToString(),
                    WorkHours = 0,
                    OvertimeHours = 0,
                    OvertimePay = 0,
                    DeductionAmount = 0
                };

                DayType dayType = calendarDay.IsPublicHoliday ? DayType.PublicHoliday :
                                  calendarDay.IsWeekend ? DayType.Weekend : DayType.Normal;

                bool isOnLeave = leaves.Any(l => l.StartDate.Date <= calendarDay.CalendarDate.Date
                                              && l.EndDate.Date >= calendarDay.CalendarDate.Date);
                if (isOnLeave)
                {
                    dailyPayroll.Status = AttendanceStatus.Leave.ToString();
                }
                else if (attendanceRecords.TryGetValue(calendarDay.CalendarDate.Date, out var attendance))
                {
                    dailyPayroll.Status = ((AttendanceStatus)attendance.Status).ToString();
                    dailyPayroll.WorkHours = attendance.WorkHours;
                    dailyPayroll.OvertimeHours = attendance.OvertimeHours;

                    if (attendance.LateMinutes > 0)
                    {
                        var deduction = await _deductionService.CreateAttendanceBasedDeductionAsync(
                            employeeId, periodId, latenessDeductionType.DeductionTypeID, hourlyRate,
                            calendarDay.CalendarDate, lateMinutes: attendance.LateMinutes);
                        if (deduction.Status == "Approved")
                            dailyPayroll.DeductionAmount += deduction.Amount;
                    }
                    else if (dailyPayroll.Status == AttendanceStatus.EarlyLeave.ToString())
                    {
                        var hoursMissed = standardDailyHours - attendance.WorkHours;
                        if (hoursMissed > 0)
                        {
                            var deduction = await _deductionService.CreateAttendanceBasedDeductionAsync(
                                employeeId, periodId, earlyLeaveDeductionType.DeductionTypeID, hourlyRate,
                                calendarDay.CalendarDate, hoursMissed: hoursMissed);
                            if (deduction.Status == "Approved")
                                dailyPayroll.DeductionAmount += deduction.Amount;
                        }
                    }
                    else if (dailyPayroll.Status == AttendanceStatus.HalfDay.ToString())
                    {
                        var hoursMissed = standardDailyHours / 2m;
                        var deduction = await _deductionService.CreateAttendanceBasedDeductionAsync(
                            employeeId, periodId, halfDayDeductionType.DeductionTypeID, hourlyRate,
                            calendarDay.CalendarDate, hoursMissed: hoursMissed);
                        if (deduction.Status == "Approved")
                            dailyPayroll.DeductionAmount += deduction.Amount;
                    }

                    if (attendance.OvertimeHours > 0)
                    {
                        decimal overtimePay = 0;
                        if (dayType == DayType.Normal)
                        {
                            decimal overtimeMultiplier = 1.25m;
                            if (attendance.ShiftSchedule?.EndTime != null)
                            {
                                var shiftEnd = attendance.Date.Date.Add(attendance.ShiftSchedule.EndTime.Value);
                                var otStart = shiftEnd;
                                TimeSpan dayStart = new TimeSpan(6, 0, 0);
                                TimeSpan dayEnd = new TimeSpan(22, 0, 0);
                                bool isNighttime = otStart.TimeOfDay >= dayEnd || otStart.TimeOfDay < dayStart;
                                overtimeMultiplier = isNighttime ? 1.5m : 1.25m;
                            }
                            overtimePay = attendance.OvertimeHours * hourlyRate * overtimeMultiplier;
                        }
                        else if (overtimeRates.TryGetValue(dayType.ToString(), out var multiplier))
                        {
                            overtimePay = attendance.OvertimeHours * hourlyRate * multiplier;
                        }

                        dailyPayroll.OvertimePay = Math.Round(overtimePay, 2);
                        totalOvertimePay += dailyPayroll.OvertimePay;
                    }
                }
                else if (calendarDay.IsWorkingDay && !calendarDay.IsPublicHoliday && !calendarDay.IsWeekend)
                {
                    var deduction = await _deductionService.CreateAttendanceBasedDeductionAsync(
                        employeeId, periodId, absenceDeductionType.DeductionTypeID, hourlyRate,
                        calendarDay.CalendarDate, hoursMissed: standardDailyHours);
                    if (deduction.Status == "Approved")
                        dailyPayroll.DeductionAmount += deduction.Amount;
                }

                result.Add(dailyPayroll);
            }

            if (totalOvertimePay > 0)
            {
                var overtimeEarningType = await _context.EarningTypes
                    .FirstOrDefaultAsync(et => et.EarningTypeName == "Overtime");
                if (overtimeEarningType == null)
                {
                    _logger.LogError("Overtime earning type not found.");
                    throw new InvalidOperationException("Overtime earning type not found.");
                }

                var existingOvertime = await _context.Earnings
                    .FirstOrDefaultAsync(e => e.EmployeeID == employeeId && e.PeriodID == periodId
                        && e.EarningTypeID == overtimeEarningType.EarningTypeID && e.Status != "Cancelled");

                if (existingOvertime == null)
                {
                    var overtimeEarning = new Earnings
                    {
                        EarningID = Guid.NewGuid(),
                        EmployeeID = employeeId,
                        PeriodID = periodId,
                        EarningTypeID = overtimeEarningType.EarningTypeID,
                        Amount = Math.Round(totalOvertimePay, 2),
                        StartDate = period.StartDate,
                        EndDate = period.EndDate,
                        Status = "Pending",
                        Taxability = "Taxable",
                        TaxableRate = null,
                        IsBasic = false,
                        CreatedAt = DateTime.UtcNow.AddHours(3),
                        UpdatedAt = DateTime.UtcNow.AddHours(3)
                    };
                    _context.Earnings.Add(overtimeEarning);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Stored overtime earning of {Amount} for EmployeeId {EmployeeId}, PeriodId {PeriodId}", totalOvertimePay, employeeId, periodId);
                }
                else
                {
                    existingOvertime.Amount = Math.Round(totalOvertimePay, 2);
                    existingOvertime.UpdatedAt = DateTime.UtcNow.AddHours(3);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Updated overtime earning to {Amount} for EmployeeId {EmployeeId}, PeriodId {PeriodId}", totalOvertimePay, employeeId, periodId);
                }
            }

            _logger.LogInformation("Successfully calculated daily payroll for EmployeeId {EmployeeId}, PeriodId {PeriodId} with {Count} records",
                employeeId, periodId, result.Count);
            return result;
        }
    }

    public class EmployeeDailyPayroll
    {
        public DateTime Date { get; set; }
        public string? DayName { get; set; }
        public string? Status { get; set; }
        public decimal WorkHours { get; set; }
        public decimal OvertimeHours { get; set; }
        public decimal OvertimePay { get; set; }
        public decimal DeductionAmount { get; set; }
    }
}