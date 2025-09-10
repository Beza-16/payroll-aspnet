// using Microsoft.EntityFrameworkCore;
// using payroll.web.Data;
// using payroll.web.Models;
// using System;
// using System.Threading.Tasks;

// namespace payroll.web.Services
// {
//     public class CalendarImporter
//     {
//         private readonly PayrollDbContext _context;

//         public CalendarImporter(PayrollDbContext context)
//         {
//             _context = context ?? throw new ArgumentNullException(nameof(context));
//         }

//         public async Task ImportCalendarAsync(Guid periodId, DateTime startDate, DateTime endDate)
//         {
//             try
//             {
//                 // Validate inputs
//                 if (periodId == Guid.Empty)
//                     throw new ArgumentException("Period ID cannot be empty.", nameof(periodId));
//                 if (startDate > endDate)
//                     throw new ArgumentException("Start date cannot be after end date.", nameof(startDate));

//                 // Get period
//                 var period = await _context.Periods
//                     .FirstOrDefaultAsync(p => p.PeriodID == periodId)
//                     ?? throw new InvalidOperationException($"Period with ID {periodId} not found.");

//                 // Generate calendar details for the date range
//                 var currentDate = startDate;
//                 while (currentDate <= endDate)
//                 {
//                     // Line 47: Check for existing CalendarDetail
//                     var existing = await _context.CalendarDetail
//                         .FirstOrDefaultAsync(cd => cd.PeriodID == periodId && cd.CalendarDate == currentDate);

//                     if (existing == null)
//                     {
//                         // Determine day properties
//                         var dayName = currentDate.DayOfWeek.ToString();
//                         var isWeekend = currentDate.DayOfWeek == DayOfWeek.Saturday || currentDate.DayOfWeek == DayOfWeek.Sunday;
//                         var isWorkingDay = !isWeekend; // Simplified logic; adjust for holidays

//                         // Line 50: Add new CalendarDetail
//                         _context.CalendarDetail.Add(new CalendarDetail
//                         {
//                             CalendarDetailID = Guid.NewGuid(),
//                             PeriodID = periodId,
//                             CalendarDate = currentDate,
//                             DayName = dayName,
//                             IsWorkingDay = isWorkingDay,
//                             IsWeekend = isWeekend,
//                             IsPublicHoliday = false, // Add holiday logic if needed
//                             CreatedAt = DateTime.UtcNow.AddHours(3) // EAT
//                         });
//                     }

//                     currentDate = currentDate.AddDays(1);
//                 }

//                 // Save changes
//                 await _context.SaveChangesAsync();

//                 // Line 78: Retrieve all CalendarDetails for verification
//                 var calendarDetails = await _context.CalendarDetail
//                     .Where(cd => cd.PeriodID == periodId)
//                     .ToListAsync();

//                 // Log success
//                 Console.WriteLine($"Imported {calendarDetails.Count} calendar details for period {periodId}.");
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine($"Error importing calendar: {ex.Message}");
//                 throw;
//             }
//         }
//     }
// }



// using Microsoft.AspNetCore.Http;
// using OfficeOpenXml;
// using payroll.web.Data;
// using payroll.web.Models;
// using Microsoft.EntityFrameworkCore; // Added for async extensions
// using System;
// using System.Collections.Generic;
// using System.IO;
// using System.Linq;
// using System.Threading.Tasks;

// namespace payroll.web.Services
// {
//     public class CalendarImporter
//     {
//         private readonly PayrollDbContext _context;
//         private readonly ILogger<CalendarImporter> _logger;

//         public CalendarImporter(PayrollDbContext context, ILogger<CalendarImporter> logger)
//         {
//             _context = context ?? throw new ArgumentNullException(nameof(context));
//             _logger = logger ?? throw new ArgumentNullException(nameof(logger));
//         }

//         public async Task<List<CalendarDetail>> ImportCalendarAsync(IFormFile excelFile, Guid periodId)
//         {
//             if (excelFile == null || excelFile.Length == 0)
//             {
//                 _logger.LogWarning("No Excel file provided for PeriodID {PeriodId}.", periodId);
//                 throw new ArgumentException("Excel file is required.");
//             }
//             if (periodId == Guid.Empty)
//             {
//                 _logger.LogWarning("Invalid PeriodID provided.");
//                 throw new ArgumentException("Period ID cannot be empty.", nameof(periodId));
//             }

//             var period = await _context.Periods
//                 .FirstOrDefaultAsync(p => p.PeriodID == periodId)
//                 ?? throw new InvalidOperationException($"Period with ID {periodId} not found.");

//             var calendarDetails = new List<CalendarDetail>();

//             try
//             {
//                 ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Required for EPPlus
//                 using var stream = new MemoryStream();
//                 await excelFile.CopyToAsync(stream);
//                 using var package = new ExcelPackage(stream);
//                 var worksheet = package.Workbook.Worksheets[0]; // First sheet

//                 // Read year from row 1 (e.g., "2018")
//                 if (!int.TryParse(worksheet.Cells[1, 1].Text.Trim(), out int year))
//                 {
//                     _logger.LogWarning("Invalid year format in Excel for PeriodID {PeriodId}.", periodId);
//                     throw new ArgumentException("Invalid year format in Excel file.");
//                 }

//                 // Parse monthly grids (rows 4-9, 3 months per row)
//                 int monthsPerRow = 3;
//                 for (int month = 1; month <= 12; month++)
//                 {
//                     int colOffset = ((month - 1) % monthsPerRow) * 8; // 7 columns + 1 for month name
//                     int rowOffset = ((month - 1) / monthsPerRow) * 7; // 6 rows per month + 1 for header
//                     int startRow = 4;

//                     for (int row = startRow + rowOffset; row < startRow + rowOffset + 6; row++)
//                     {
//                         for (int col = 2 + colOffset; col <= 8 + colOffset; col++)
//                         {
//                             if (worksheet.Cells[row, col].Value == null) continue;

//                             if (int.TryParse(worksheet.Cells[row, col].Text, out int day))
//                             {
//                                 try
//                                 {
//                                     var date = new DateTime(year, month, day);
//                                     if (date < period.StartDate || date > period.EndDate)
//                                     {
//                                         _logger.LogWarning("Date {Date} outside period range for PeriodID {PeriodId}.", date, periodId);
//                                         continue;
//                                     }

//                                     var detail = new CalendarDetail
//                                     {
//                                         CalendarDetailID = Guid.NewGuid(),
//                                         PeriodID = periodId,
//                                         CalendarDate = date,
//                                         DayName = date.DayOfWeek.ToString(),
//                                         IsWorkingDay = !(date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday),
//                                         IsWeekend = date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday,
//                                         IsPublicHoliday = false,
//                                         Description = null,
//                                         CreatedAt = DateTime.UtcNow.AddHours(3), // EAT
//                                         UpdatedAt = DateTime.UtcNow.AddHours(3)
//                                     };
//                                     calendarDetails.Add(detail);
//                                 }
//                                 catch (ArgumentOutOfRangeException)
//                                 {
//                                     _logger.LogWarning("Invalid date in Excel: Year {Year}, Month {Month}, Day {Day}.", year, month, day);
//                                 }
//                             }
//                         }
//                     }
//                 }

//                 // Parse holidays (rows 35-39, e.g., "Jan 6: Christmas Day")
//                 for (int row = 35; row <= 39; row++)
//                 {
//                     if (worksheet.Cells[row, 1].Value == null) continue;

//                     string holidayText = worksheet.Cells[row, 1].Text.Trim();
//                     if (string.IsNullOrEmpty(holidayText)) continue;

//                     var parts = holidayText.Split(':');
//                     if (parts.Length < 2) continue;

//                     string datePart = parts[0].Trim();
//                     string description = parts[1].Trim();

//                     if (DateTime.TryParse($"{datePart} {year}", out DateTime holidayDate))
//                     {
//                         if (holidayDate < period.StartDate || holidayDate > period.EndDate)
//                         {
//                             _logger.LogWarning("Holiday date {Date} outside period range for PeriodID {PeriodId}.", holidayDate, periodId);
//                             continue;
//                         }

//                         var detail = calendarDetails.FirstOrDefault(d => d.CalendarDate.Date == holidayDate.Date);
//                         if (detail != null)
//                         {
//                             detail.IsPublicHoliday = true;
//                             detail.Description = description;
//                             detail.IsWorkingDay = false;
//                         }
//                         else
//                         {
//                             calendarDetails.Add(new CalendarDetail
//                             {
//                                 CalendarDetailID = Guid.NewGuid(),
//                                 PeriodID = periodId,
//                                 CalendarDate = holidayDate,
//                                 DayName = holidayDate.DayOfWeek.ToString(),
//                                 IsWorkingDay = false,
//                                 IsWeekend = holidayDate.DayOfWeek == DayOfWeek.Saturday || holidayDate.DayOfWeek == DayOfWeek.Sunday,
//                                 IsPublicHoliday = true,
//                                 Description = description,
//                                 CreatedAt = DateTime.UtcNow.AddHours(3),
//                                 UpdatedAt = DateTime.UtcNow.AddHours(3)
//                             });
//                         }
//                     }
//                 }

//                 // Save to database, avoiding duplicates
//                 foreach (var detail in calendarDetails)
//                 {
//                     if (!await _context.CalendarDetail.AnyAsync(c => c.PeriodID == periodId && c.CalendarDate.Date == detail.CalendarDate.Date))
//                     {
//                         _context.CalendarDetail.Add(detail);
//                     }
//                 }
//                 await _context.SaveChangesAsync();

//                 _logger.LogInformation("Saved {Count} calendar details for PeriodID {PeriodId}.", calendarDetails.Count, periodId);
//                 return calendarDetails;
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Error parsing Excel file for PeriodID {PeriodId}.", periodId);
//                 throw new Exception($"Error parsing Excel file: {ex.Message}");
//             }
//         }
//     }
// }



using Microsoft.AspNetCore.Http;
using OfficeOpenXml;
using payroll.web.Data;
using payroll.web.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace payroll.web.Services
{
    public class CalendarImporter
    {
        private readonly PayrollDbContext _context;
        private readonly ILogger<CalendarImporter> _logger;

        public CalendarImporter(PayrollDbContext context, ILogger<CalendarImporter> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Set once at construction
        }

        public async Task<List<CalendarDetail>> ImportCalendarAsync(IFormFile excelFile, Guid periodId)
        {
            if (excelFile == null || excelFile.Length == 0)
            {
                _logger.LogWarning("No Excel file provided for PeriodID {PeriodId}.", periodId);
                throw new ArgumentException("Excel file is required.");
            }
            if (periodId == Guid.Empty)
            {
                _logger.LogWarning("Invalid PeriodID provided.");
                throw new ArgumentException("Period ID cannot be empty.", nameof(periodId));
            }

            var period = await _context.Periods
                .FirstOrDefaultAsync(p => p.PeriodID == periodId)
                ?? throw new InvalidOperationException($"Period with ID {periodId} not found. Ensure the PeriodID exists and is valid.");

            var calendarDetails = new List<CalendarDetail>();

            try
            {
                using var stream = new MemoryStream();
                await excelFile.CopyToAsync(stream);
                using var package = new ExcelPackage(stream);
                var worksheet = package.Workbook.Worksheets[0];
                if (worksheet == null)
                {
                    _logger.LogWarning("No worksheet found in Excel file for PeriodID {PeriodId}.", periodId);
                    throw new ArgumentException("Excel file contains no valid worksheet.");
                }

                // Validate header row
                var headerRow = worksheet.Cells[1, 1, 1, 4].Select(c => c.Text.Trim()).ToArray();
                if (headerRow.Length != 4 || headerRow[0] != "CalendarDate" || headerRow[1] != "IsWeekend" || 
                    headerRow[2] != "IsWorkingDay" || headerRow[3] != "Description")
                {
                    _logger.LogWarning("Invalid header row in Excel file for PeriodID {PeriodId}. Expected: CalendarDate,IsWeekend,IsWorkingDay,Description. Found: {Header}", periodId, string.Join(",", headerRow));
                    throw new ArgumentException("Excel file header must be: CalendarDate,IsWeekend,IsWorkingDay,Description");
                }

                // Start from row 2 (skip header)
                for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
                {
                    var dateText = worksheet.Cells[row, 1].Text.Trim();
                    if (string.IsNullOrEmpty(dateText) || dateText.StartsWith("--- Month: "))
                    {
                        _logger.LogDebug("Skipping row {Row} (separator or empty): {DateText}", row, dateText);
                        continue; // Skip separators and empty rows
                    }

                    if (!DateTime.TryParse(dateText, out DateTime date))
                    {
                        _logger.LogWarning("Invalid date format in row {Row}, column 1: {DateText} for PeriodID {PeriodId}", row, dateText, periodId);
                        Console.WriteLine($"Warning: Invalid date in row {row}: {dateText}"); // Fallback logging
                        continue;
                    }

                    if (date < period.StartDate || date > period.EndDate)
                    {
                        _logger.LogWarning("Date {Date} outside period range [{StartDate} to {EndDate}] for PeriodID {PeriodId}.", date, period.StartDate, period.EndDate, periodId);
                        Console.WriteLine($"Warning: Date {date} outside range [{period.StartDate} to {period.EndDate}]"); // Fallback logging
                        continue;
                    }

                    // Read and validate other columns
                    string isWeekendText = worksheet.Cells[row, 2].Text.Trim();
                    string isWorkingDayText = worksheet.Cells[row, 3].Text.Trim();
                    string description = worksheet.Cells[row, 4].Text.Trim();

                    if (string.IsNullOrEmpty(isWeekendText))
                    {
                        _logger.LogWarning("Missing IsWeekend in row {Row} for PeriodID {PeriodId}", row, periodId);
                        Console.WriteLine($"Warning: Missing IsWeekend in row {row}"); // Fallback logging
                        continue;
                    }
                    if (string.IsNullOrEmpty(isWorkingDayText))
                    {
                        _logger.LogWarning("Missing IsWorkingDay in row {Row} for PeriodID {PeriodId}", row, periodId);
                        Console.WriteLine($"Warning: Missing IsWorkingDay in row {row}"); // Fallback logging
                        continue;
                    }

                    bool isWeekend = ParseBoolean(isWeekendText, false);
                    bool isWorkingDay = ParseBoolean(isWorkingDayText, true);
                    bool isPublicHoliday = !string.IsNullOrEmpty(description);

                    var detail = new CalendarDetail
                    {
                        CalendarDetailID = Guid.NewGuid(),
                        PeriodID = periodId,
                        CalendarDate = date,
                        DayName = date.DayOfWeek.ToString(),
                        IsWorkingDay = isWorkingDay,
                        IsWeekend = isWeekend,
                        IsPublicHoliday = isPublicHoliday,
                        Description = isPublicHoliday ? description : null,
                        CreatedAt = DateTime.UtcNow.AddHours(3), // EAT
                        UpdatedAt = DateTime.UtcNow.AddHours(3)
                    };

                    calendarDetails.Add(detail);
                    _logger.LogDebug("Parsed calendar detail for date {Date} in row {Row} for PeriodID {PeriodId}", date, row, periodId);
                    Console.WriteLine($"Debug: Parsed row {row} for date {date}"); // Fallback logging
                }

                if (!calendarDetails.Any())
                {
                    _logger.LogWarning("No valid data parsed from Excel for PeriodID {PeriodId}. Possible period range mismatch or file issue.", periodId);
                    Console.WriteLine($"Warning: No valid data parsed for PeriodID {periodId}. Check period range: {period.StartDate} to {period.EndDate}"); // Fallback logging
                    throw new InvalidOperationException("No valid calendar data was parsed from the Excel file. Check period range or file format.");
                }

                // Check for existing calendar
                if (await _context.CalendarDetail.AnyAsync(c => c.PeriodID == periodId))
                {
                    _logger.LogWarning("Calendar already exists for PeriodID {PeriodId}.", periodId);
                    Console.WriteLine($"Warning: Calendar already exists for PeriodID {periodId}"); // Fallback logging
                    throw new InvalidOperationException("A calendar already exists for this period.");
                }

                _context.CalendarDetail.AddRange(calendarDetails);
                int rowsAffected = await _context.SaveChangesAsync();
                _logger.LogInformation("Saved {RowsAffected} calendar details for PeriodID {PeriodId}.", rowsAffected, periodId);
                Console.WriteLine($"Info: Saved {rowsAffected} rows for PeriodID {periodId}"); // Fallback logging

                return calendarDetails;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error while saving calendar details for PeriodID {PeriodId}. Inner exception: {InnerException}", periodId, ex.InnerException?.Message);
                Console.WriteLine($"Error: Database error for PeriodID {periodId}. Inner exception: {ex.InnerException?.Message}. Stack trace: {ex.StackTrace}"); // Fallback logging
                throw new Exception($"Database error: {ex.InnerException?.Message ?? ex.Message}. Stack trace: {ex.StackTrace}", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error parsing Excel file or saving to database for PeriodID {PeriodId}. Stack trace: {StackTrace}", periodId, ex.StackTrace);
                Console.WriteLine($"Error: Import failed for PeriodID {periodId}. Message: {ex.Message}. Stack trace: {ex.StackTrace}"); // Fallback logging
                throw new Exception($"Error processing calendar import: {ex.Message}. Details: {ex.StackTrace}", ex);
            }
        }

        private bool ParseBoolean(string value, bool defaultValue)
        {
            if (string.IsNullOrEmpty(value)) return defaultValue;
            return value.Trim().ToUpper() == "TRUE";
        }
    }
}