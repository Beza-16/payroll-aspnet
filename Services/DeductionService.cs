// using Microsoft.EntityFrameworkCore;
// using payroll.web.Data;
// using payroll.web.Models;
// using PayrollSystem.DTOs;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;

// namespace payroll.web.Services
// {
//     public class DeductionService : IDeductionService
//     {
//         private readonly PayrollDbContext _context;

//         public DeductionService(PayrollDbContext context)
//         {
//             _context = context;
//         }

//         public async Task<IEnumerable<DeductionDto>> GetDeductionsAsync()
//         {
//             return await _context.Deductions
//                 .Select(d => new DeductionDto
//                 {
//                     DeductionID = d.DeductionID,
//                     EmployeeID = d.EmployeeID,
//                     PeriodID = d.PeriodID,
//                     DeductionTypeID = d.DeductionTypeID,
//                     Amount = d.Amount,
//                     StartDate = d.StartDate,
//                     EndDate = d.EndDate,
//                     Status = d.Status,
//                     Remarks = d.Remarks,
//                     CreatedAt = d.CreatedAt,
//                     UpdatedAt = d.UpdatedAt
//                 })
//                 .ToListAsync();
//         }

//         public async Task<DeductionDto> GetDeductionAsync(Guid id)
//         {
//             var deduction = await _context.Deductions.FindAsync(id);
//             if (deduction == null)
//                 return null;

//             return new DeductionDto
//             {
//                 DeductionID = deduction.DeductionID,
//                 EmployeeID = deduction.EmployeeID,
//                 PeriodID = deduction.PeriodID,
//                 DeductionTypeID = deduction.DeductionTypeID,
//                 Amount = deduction.Amount,
//                 StartDate = deduction.StartDate,
//                 EndDate = deduction.EndDate,
//                 Status = deduction.Status,
//                 Remarks = deduction.Remarks,
//                 CreatedAt = deduction.CreatedAt,
//                 UpdatedAt = deduction.UpdatedAt
//             };
//         }

//         public async Task<DeductionDto> CreateDeductionAsync(DeductionDto dto)
//         {
//             if (!new[] { "Draft", "Pending Approval", "Approved", "Applied", "Cancelled" }.Contains(dto.Status))
//                 throw new ArgumentException("Invalid Status.");

//             var employee = await _context.Employees.FindAsync(dto.EmployeeID);
//             if (employee == null)
//                 throw new ArgumentException("Invalid EmployeeID.");

//             var period = await _context.Periods.FindAsync(dto.PeriodID);
//             if (period == null)
//                 throw new ArgumentException("Invalid PeriodID.");

//             var deductionType = await _context.DeductionTypes.FindAsync(dto.DeductionTypeID);
//             if (deductionType == null)
//                 throw new ArgumentException("Invalid DeductionTypeID.");

//             decimal amount = dto.Amount;
//             if (!deductionType.IsFixedAmount)
//             {
//                 decimal grossEarnings = await _context.Earnings
//                     .Where(e => e.EmployeeID == dto.EmployeeID && e.PeriodID == dto.PeriodID)
//                     .SumAsync(e => e.Amount);

//                 if (grossEarnings <= 0)
//                     throw new ArgumentException("No earnings found for the employee in this period.");

//                 if (deductionType.CalculationRule == "Progressive")
//                 {
//                     var taxableIncome = grossEarnings - await CalculateNonTaxableDeductions(dto.EmployeeID, dto.PeriodID);
//                     amount = await CalculateProgressiveTaxAsync(taxableIncome, period.StartDate);
//                 }
//                 else if (decimal.TryParse(deductionType.CalculationRule, out var percentage))
//                 {
//                     amount = grossEarnings * percentage / 100m; // Convert percentage to decimal
//                 }
//                 else
//                 {
//                     throw new ArgumentException("Invalid CalculationRule for non-fixed deduction.");
//                 }
//             }

//             if (amount < 0)
//                 throw new ArgumentException("Calculated Amount cannot be negative.");

//             var deduction = new Deduction
//             {
//                 DeductionID = Guid.NewGuid(),
//                 EmployeeID = dto.EmployeeID,
//                 PeriodID = dto.PeriodID,
//                 DeductionTypeID = dto.DeductionTypeID,
//                 Amount = Math.Round(amount, 2),
//                 StartDate = dto.StartDate,
//                 EndDate = dto.EndDate,
//                 Status = dto.Status,
//                 Remarks = dto.Remarks,
//                 CreatedAt = DateTime.UtcNow.AddHours(3), // EAT
//                 UpdatedAt = DateTime.UtcNow.AddHours(3)
//             };

//             _context.Deductions.Add(deduction);
//             await _context.SaveChangesAsync();

//             dto.DeductionID = deduction.DeductionID;
//             dto.Amount = deduction.Amount;
//             dto.CreatedAt = deduction.CreatedAt;
//             dto.UpdatedAt = deduction.UpdatedAt;
//             return dto;
//         }

//         public async Task<DeductionDto> CreateAttendanceBasedDeductionAsync(
//             Guid employeeId, Guid periodId, Guid deductionTypeId, decimal hourlyRate,
//             DateTime date, decimal lateMinutes = 0, decimal hoursMissed = 0)
//         {
//             var employee = await _context.Employees.FindAsync(employeeId);
//             if (employee == null)
//                 throw new ArgumentException("Invalid EmployeeID.");

//             var period = await _context.Periods.FindAsync(periodId);
//             if (period == null)
//                 throw new ArgumentException("Invalid PeriodID.");

//             var deductionType = await _context.DeductionTypes.FindAsync(deductionTypeId);
//             if (deductionType == null)
//                 throw new ArgumentException("Invalid DeductionTypeID.");

//             decimal amount = 0;
//             if (deductionType.CalculationRule == "HourlyRate")
//             {
//                 if (lateMinutes > 0)
//                     amount = (lateMinutes / 60m) * hourlyRate;
//                 else if (hoursMissed > 0)
//                     amount = hoursMissed * hourlyRate;
//             }
//             else
//             {
//                 throw new ArgumentException("Deduction type must have CalculationRule 'HourlyRate' for attendance-based deductions.");
//             }

//             if (amount < 0)
//                 throw new ArgumentException("Calculated Amount cannot be negative.");

//             var deduction = new Deduction
//             {
//                 DeductionID = Guid.NewGuid(),
//                 EmployeeID = employeeId,
//                 PeriodID = periodId,
//                 DeductionTypeID = deductionTypeId,
//                 Amount = Math.Round(amount, 2),
//                 StartDate = date,
//                 EndDate = date,
//                 Status = "Pending Approval",
//                 Remarks = $"Attendance-based deduction for {date:yyyy-MM-dd}",
//                 CreatedAt = DateTime.UtcNow.AddHours(3),
//                 UpdatedAt = DateTime.UtcNow.AddHours(3)
//             };

//             _context.Deductions.Add(deduction);
//             await _context.SaveChangesAsync();

//             return new DeductionDto
//             {
//                 DeductionID = deduction.DeductionID,
//                 EmployeeID = deduction.EmployeeID,
//                 PeriodID = deduction.PeriodID,
//                 DeductionTypeID = deduction.DeductionTypeID,
//                 Amount = deduction.Amount,
//                 StartDate = deduction.StartDate,
//                 EndDate = deduction.EndDate,
//                 Status = deduction.Status,
//                 Remarks = deduction.Remarks,
//                 CreatedAt = deduction.CreatedAt,
//                 UpdatedAt = deduction.UpdatedAt
//             };
//         }

//         public async Task<bool> UpdateDeductionAsync(Guid id, DeductionDto dto)
//         {
//             if (id != dto.DeductionID)
//                 return false;

//             if (!new[] { "Draft", "Pending Approval", "Approved", "Applied", "Cancelled" }.Contains(dto.Status))
//                 return false;

//             var deduction = await _context.Deductions.FindAsync(id);
//             if (deduction == null)
//                 return false;

//             var employee = await _context.Employees.FindAsync(dto.EmployeeID);
//             if (employee == null)
//                 return false;

//             var period = await _context.Periods.FindAsync(dto.PeriodID);
//             if (period == null)
//                 return false;

//             var deductionType = await _context.DeductionTypes.FindAsync(dto.DeductionTypeID);
//             if (deductionType == null)
//                 return false;

//             decimal amount = dto.Amount;
//             if (!deductionType.IsFixedAmount)
//             {
//                 decimal grossEarnings = await _context.Earnings
//                     .Where(e => e.EmployeeID == dto.EmployeeID && e.PeriodID == dto.PeriodID)
//                     .SumAsync(e => e.Amount);

//                 if (grossEarnings <= 0)
//                     return false;

//                 if (deductionType.CalculationRule == "Progressive")
//                 {
//                     var taxableIncome = grossEarnings - await CalculateNonTaxableDeductions(dto.EmployeeID, dto.PeriodID);
//                     amount = await CalculateProgressiveTaxAsync(taxableIncome, period.StartDate);
//                 }
//                 else if (decimal.TryParse(deductionType.CalculationRule, out var percentage))
//                 {
//                     amount = grossEarnings * percentage / 100m;
//                 }
//                 else
//                 {
//                     return false;
//                 }
//             }

//             if (amount < 0)
//                 return false;

//             deduction.EmployeeID = dto.EmployeeID;
//             deduction.PeriodID = dto.PeriodID;
//             deduction.DeductionTypeID = dto.DeductionTypeID;
//             deduction.Amount = Math.Round(amount, 2);
//             deduction.StartDate = dto.StartDate;
//             deduction.EndDate = dto.EndDate;
//             deduction.Status = dto.Status;
//             deduction.Remarks = dto.Remarks;
//             deduction.UpdatedAt = DateTime.UtcNow.AddHours(3);

//             await _context.SaveChangesAsync();
//             return true;
//         }

//         public async Task<bool> DeleteDeductionAsync(Guid id)
//         {
//             var deduction = await _context.Deductions.FindAsync(id);
//             if (deduction == null)
//                 return false;

//             _context.Deductions.Remove(deduction);
//             await _context.SaveChangesAsync();
//             return true;
//         }

//         private async Task<decimal> CalculateNonTaxableDeductions(Guid employeeId, Guid periodId)
//         {
//             var nonTaxableDeductions = await _context.Deductions
//                 .Join(_context.DeductionTypes,
//                     d => d.DeductionTypeID,
//                     dt => dt.DeductionTypeID,
//                     (d, dt) => new { Deduction = d, DeductionType = dt })
//                 .Where(x => x.Deduction.EmployeeID == employeeId && x.Deduction.PeriodID == periodId && !x.DeductionType.IsTaxable)
//                 .SumAsync(x => x.Deduction.Amount);

//             return nonTaxableDeductions;
//         }

//         private async Task<decimal> CalculateProgressiveTaxAsync(decimal taxableIncome, DateTime periodDate)
//         {
//             var taxRules = await _context.TaxRules
//                 .Where(r => r.ActiveFrom <= periodDate && (r.ActiveTo == null || r.ActiveTo >= periodDate))
//                 .OrderBy(r => r.MinIncome)
//                 .ToListAsync();

//             if (!taxRules.Any())
//                 throw new ArgumentException("No applicable tax rules found.");

//             decimal tax = 0;
//             decimal previousMax = 0;
//             foreach (var rule in taxRules)
//             {
//                 if (taxableIncome <= previousMax)
//                     break;

//                 var taxableInBracket = Math.Min(taxableIncome, rule.MaxIncome) - Math.Max(previousMax, rule.MinIncome);
//                 if (taxableInBracket > 0)
//                     tax += taxableInBracket * rule.Rate;

//                 previousMax = rule.MaxIncome;
//             }

//             return Math.Round(tax, 2);
//         }
//     }
// }


using Microsoft.EntityFrameworkCore;
using payroll.web.Data;
using payroll.web.Models;
using PayrollSystem.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace payroll.web.Services
{
    public class DeductionService : IDeductionService
    {
        private readonly PayrollDbContext _context;

        public DeductionService(PayrollDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DeductionDto>> GetDeductionsAsync()
        {
            return await _context.Deductions
                .Select(d => new DeductionDto
                {
                    DeductionID = d.DeductionID,
                    EmployeeID = d.EmployeeID,
                    PeriodID = d.PeriodID,
                    DeductionTypeID = d.DeductionTypeID,
                    Amount = d.Amount,
                    IsFixedAmount = d.DeductionType != null ? d.DeductionType.IsFixedAmount : true,
                    CalculationRule = d.DeductionType != null ? d.DeductionType.CalculationRule ?? "N/A" : "N/A",
                    StartDate = d.StartDate,
                    EndDate = d.EndDate,
                    Status = d.Status ?? "Draft",
                    Remarks = d.Remarks,
                    CreatedAt = d.CreatedAt,
                    UpdatedAt = d.UpdatedAt
                })
                .ToListAsync();
        }

        public async Task<DeductionDto> GetDeductionAsync(Guid id)
        {
            var deduction = await _context.Deductions
                .Include(d => d.DeductionType)
                .FirstOrDefaultAsync(d => d.DeductionID == id);
            if (deduction == null)
                return null;

            return new DeductionDto
            {
                DeductionID = deduction.DeductionID,
                EmployeeID = deduction.EmployeeID,
                PeriodID = deduction.PeriodID,
                DeductionTypeID = deduction.DeductionTypeID,
                Amount = deduction.Amount,
                IsFixedAmount = deduction.DeductionType != null ? deduction.DeductionType.IsFixedAmount : true,
                CalculationRule = deduction.DeductionType != null ? deduction.DeductionType.CalculationRule ?? "N/A" : "N/A",
                StartDate = deduction.StartDate,
                EndDate = deduction.EndDate,
                Status = deduction.Status ?? "Draft",
                Remarks = deduction.Remarks,
                CreatedAt = deduction.CreatedAt,
                UpdatedAt = deduction.UpdatedAt
            };
        }

        public async Task<DeductionDto> CreateDeductionAsync(DeductionDto dto)
        {
            if (!new[] { "Draft", "Pending Approval", "Approved", "Applied", "Cancelled" }.Contains(dto.Status))
                throw new ArgumentException("Invalid Status.");

            var employee = await _context.Employees.FindAsync(dto.EmployeeID);
            if (employee == null)
                throw new ArgumentException("Invalid EmployeeID.");

            var period = await _context.Periods.FindAsync(dto.PeriodID);
            if (period == null)
                throw new ArgumentException("Invalid PeriodID.");

            var deductionType = await _context.DeductionTypes.FindAsync(dto.DeductionTypeID);
            if (deductionType == null)
                throw new ArgumentException("Invalid DeductionTypeID.");

            decimal amount = dto.Amount;
            if (!deductionType.IsFixedAmount)
            {
                decimal grossEarnings = await _context.Earnings
                    .Where(e => e.EmployeeID == dto.EmployeeID && e.PeriodID == dto.PeriodID)
                    .SumAsync(e => e.Amount);

                if (grossEarnings <= 0)
                    throw new ArgumentException("No earnings found for the employee in this period.");

                if (deductionType.CalculationRule == "Progressive")
                {
                    var taxableIncome = grossEarnings - await CalculateNonTaxableDeductions(dto.EmployeeID, dto.PeriodID);
                    amount = await CalculateProgressiveTaxAsync(taxableIncome, period.StartDate);
                }
                else if (decimal.TryParse(deductionType.CalculationRule, out var percentage))
                {
                    amount = grossEarnings * percentage / 100m;
                }
                else
                {
                    throw new ArgumentException("Invalid CalculationRule for non-fixed deduction.");
                }
            }

            if (amount < 0)
                throw new ArgumentException("Calculated Amount cannot be negative.");

            var deduction = new Deduction
            {
                DeductionID = Guid.NewGuid(),
                EmployeeID = dto.EmployeeID,
                PeriodID = dto.PeriodID,
                DeductionTypeID = dto.DeductionTypeID,
                Amount = Math.Round(amount, 2),
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Status = dto.Status ?? "Draft",
                Remarks = dto.Remarks,
                CreatedAt = DateTime.UtcNow.AddHours(3), // EAT
                UpdatedAt = DateTime.UtcNow.AddHours(3)
            };

            _context.Deductions.Add(deduction);
            await _context.SaveChangesAsync();

            dto.DeductionID = deduction.DeductionID;
            dto.Amount = deduction.Amount;
            dto.IsFixedAmount = deductionType.IsFixedAmount;
            dto.CalculationRule = deductionType.CalculationRule ?? "N/A";
            dto.CreatedAt = deduction.CreatedAt;
            dto.UpdatedAt = deduction.UpdatedAt;
            return dto;
        }

        public async Task<DeductionDto> CreateAttendanceBasedDeductionAsync(
            Guid employeeId, Guid periodId, Guid deductionTypeId, decimal hourlyRate,
            DateTime date, decimal lateMinutes = 0, decimal hoursMissed = 0)
        {
            var employee = await _context.Employees.FindAsync(employeeId);
            if (employee == null)
                throw new ArgumentException("Invalid EmployeeID.");

            var period = await _context.Periods.FindAsync(periodId);
            if (period == null)
                throw new ArgumentException("Invalid PeriodID.");

            var deductionType = await _context.DeductionTypes.FindAsync(deductionTypeId);
            if (deductionType == null)
                throw new ArgumentException("Invalid DeductionTypeID.");

            decimal amount = 0;
            if (deductionType.CalculationRule == "HourlyRate")
            {
                if (lateMinutes > 0)
                    amount = (lateMinutes / 60m) * hourlyRate;
                else if (hoursMissed > 0)
                    amount = hoursMissed * hourlyRate;
            }
            else
            {
                throw new ArgumentException("Deduction type must have CalculationRule 'HourlyRate' for attendance-based deductions.");
            }

            if (amount < 0)
                throw new ArgumentException("Calculated Amount cannot be negative.");

            var deduction = new Deduction
            {
                DeductionID = Guid.NewGuid(),
                EmployeeID = employeeId,
                PeriodID = periodId,
                DeductionTypeID = deductionTypeId,
                Amount = Math.Round(amount, 2),
                StartDate = date,
                EndDate = date,
                Status = "Pending Approval",
                Remarks = $"Attendance-based deduction for {date:yyyy-MM-dd}",
                CreatedAt = DateTime.UtcNow.AddHours(3),
                UpdatedAt = DateTime.UtcNow.AddHours(3)
            };

            _context.Deductions.Add(deduction);
            await _context.SaveChangesAsync();

            return new DeductionDto
            {
                DeductionID = deduction.DeductionID,
                EmployeeID = deduction.EmployeeID,
                PeriodID = deduction.PeriodID,
                DeductionTypeID = deduction.DeductionTypeID,
                Amount = deduction.Amount,
                IsFixedAmount = deductionType.IsFixedAmount,
                CalculationRule = deductionType.CalculationRule ?? "N/A",
                StartDate = deduction.StartDate,
                EndDate = deduction.EndDate,
                Status = deduction.Status,
                Remarks = deduction.Remarks,
                CreatedAt = deduction.CreatedAt,
                UpdatedAt = deduction.UpdatedAt
            };
        }

        public async Task<bool> UpdateDeductionAsync(Guid id, DeductionDto dto)
        {
            if (id != dto.DeductionID)
                return false;

            if (!new[] { "Draft", "Pending Approval", "Approved", "Applied", "Cancelled" }.Contains(dto.Status))
                return false;

            var deduction = await _context.Deductions
                .Include(d => d.DeductionType)
                .FirstOrDefaultAsync(d => d.DeductionID == id);
            if (deduction == null)
                return false;

            var employee = await _context.Employees.FindAsync(dto.EmployeeID);
            if (employee == null)
                return false;

            var period = await _context.Periods.FindAsync(dto.PeriodID);
            if (period == null)
                return false;

            var deductionType = await _context.DeductionTypes.FindAsync(dto.DeductionTypeID);
            if (deductionType == null)
                return false;

            decimal amount = dto.Amount;
            if (!deductionType.IsFixedAmount)
            {
                decimal grossEarnings = await _context.Earnings
                    .Where(e => e.EmployeeID == dto.EmployeeID && e.PeriodID == dto.PeriodID)
                    .SumAsync(e => e.Amount);

                if (grossEarnings <= 0)
                    return false;

                if (deductionType.CalculationRule == "Progressive")
                {
                    var taxableIncome = grossEarnings - await CalculateNonTaxableDeductions(dto.EmployeeID, dto.PeriodID);
                    amount = await CalculateProgressiveTaxAsync(taxableIncome, period.StartDate);
                }
                else if (decimal.TryParse(deductionType.CalculationRule, out var percentage))
                {
                    amount = grossEarnings * percentage / 100m;
                }
                else
                {
                    return false;
                }
            }

            if (amount < 0)
                return false;

            deduction.EmployeeID = dto.EmployeeID;
            deduction.PeriodID = dto.PeriodID;
            deduction.DeductionTypeID = dto.DeductionTypeID;
            deduction.Amount = Math.Round(amount, 2);
            deduction.StartDate = dto.StartDate;
            deduction.EndDate = dto.EndDate;
            deduction.Status = dto.Status ?? "Draft";
            deduction.Remarks = dto.Remarks;
            deduction.UpdatedAt = DateTime.UtcNow.AddHours(3);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteDeductionAsync(Guid id)
        {
            var deduction = await _context.Deductions.FindAsync(id);
            if (deduction == null)
                return false;

            _context.Deductions.Remove(deduction);
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task<decimal> CalculateNonTaxableDeductions(Guid employeeId, Guid periodId)
        {
            var nonTaxableDeductions = await _context.Deductions
                .Join(_context.DeductionTypes,
                    d => d.DeductionTypeID,
                    dt => dt.DeductionTypeID,
                    (d, dt) => new { Deduction = d, DeductionType = dt })
                .Where(x => x.Deduction.EmployeeID == employeeId && x.Deduction.PeriodID == periodId && !x.DeductionType.IsTaxable)
                .SumAsync(x => x.Deduction.Amount);

            return nonTaxableDeductions;
        }

        private async Task<decimal> CalculateProgressiveTaxAsync(decimal taxableIncome, DateTime periodDate)
        {
            var taxRules = await _context.TaxRules
                .Where(r => r.ActiveFrom <= periodDate && (r.ActiveTo == null || r.ActiveTo >= periodDate))
                .OrderBy(r => r.MinIncome)
                .ToListAsync();

            if (!taxRules.Any())
                throw new ArgumentException("No applicable tax rules found.");

            decimal tax = 0;
            decimal previousMax = 0;
            foreach (var rule in taxRules)
            {
                if (taxableIncome <= previousMax)
                    break;

                var taxableInBracket = Math.Min(taxableIncome, rule.MaxIncome) - Math.Max(previousMax, rule.MinIncome);
                if (taxableInBracket > 0)
                    tax += taxableInBracket * rule.Rate;

                previousMax = rule.MaxIncome;
            }

            return Math.Round(tax, 2);
        }
    }
}