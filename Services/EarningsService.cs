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
    public interface IEarningsService
    {
        Task<IEnumerable<EarningsDto>> GetEarningsAsync();
        Task<EarningsDto> GetEarningAsync(Guid id);
        Task<EarningsDto> CreateEarningAsync(EarningsDto dto);
        Task<bool> UpdateEarningAsync(Guid id, EarningsDto dto);
        Task<bool> DeleteEarningAsync(Guid id);
        Task<PayrollSummary> CalculatePayrollAsync(Guid employeeId, Guid periodId);
    }

    public record PayrollSummary(
        decimal GrossEarnings,
        decimal TaxableIncome);

    public class EarningsService : IEarningsService
    {
        private readonly PayrollDbContext _context;

        public EarningsService(PayrollDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            Console.WriteLine("[EarningsService] Initialized with PayrollDbContext.");
        }

        public async Task<IEnumerable<EarningsDto>> GetEarningsAsync()
        {
            try
            {
                Console.WriteLine("[EarningsService] Fetching all earnings...");
                return await _context.Earnings
                    .Include(e => e.EarningType)
                    .Select(e => new EarningsDto
                    {
                        EarningID = e.EarningID,
                        EmployeeID = e.EmployeeID,
                        PeriodID = e.PeriodID,
                        EarningTypeID = e.EarningTypeID,
                        Amount = e.Amount,
                        Taxability = e.Taxability ?? "Taxable",
                        TaxableRate = e.TaxableRate,
                        IsBasic = e.IsBasic,
                        StartDate = e.StartDate,
                        EndDate = e.EndDate,
                        Status = e.Status ?? "Draft",
                        Remarks = e.Remarks,
                        CreatedAt = e.CreatedAt,
                        UpdatedAt = e.UpdatedAt
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EarningsService] Error fetching earnings: {ex.Message}");
                throw;
            }
        }

        public async Task<EarningsDto> GetEarningAsync(Guid id)
        {
            try
            {
                Console.WriteLine($"[EarningsService] Fetching earning with ID: {id}...");
                var earning = await _context.Earnings
                    .Include(e => e.EarningType)
                    .FirstOrDefaultAsync(e => e.EarningID == id);
                if (earning == null)
                {
                    Console.WriteLine($"[EarningsService] Earning with ID: {id} not found.");
                    return null;
                }

                return new EarningsDto
                {
                    EarningID = earning.EarningID,
                    EmployeeID = earning.EmployeeID,
                    PeriodID = earning.PeriodID,
                    EarningTypeID = earning.EarningTypeID,
                    Amount = earning.Amount,
                    Taxability = earning.Taxability ?? "Taxable",
                    TaxableRate = earning.TaxableRate,
                    IsBasic = earning.IsBasic,
                    StartDate = earning.StartDate,
                    EndDate = earning.EndDate,
                    Status = earning.Status ?? "Draft",
                    Remarks = earning.Remarks,
                    CreatedAt = earning.CreatedAt,
                    UpdatedAt = earning.UpdatedAt
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EarningsService] Error fetching earning with ID: {id}: {ex.Message}");
                throw;
            }
        }

        public async Task<EarningsDto> CreateEarningAsync(EarningsDto dto)
        {
            try
            {
                Console.WriteLine($"[EarningsService] Creating earning for EmployeeID: {dto.EmployeeID}, PeriodID: {dto.PeriodID}...");

                if (!new[] { "Draft", "Pending Approval", "Approved", "Applied", "Cancelled" }.Contains(dto.Status))
                    throw new ArgumentException("Invalid Status.");

                var employee = await _context.Employees.FindAsync(dto.EmployeeID);
                if (employee == null)
                    throw new ArgumentException("Invalid EmployeeID.");

                var period = await _context.Periods.FindAsync(dto.PeriodID);
                if (period == null)
                    throw new ArgumentException("Invalid PeriodID.");

                var earningType = await _context.EarningTypes.FindAsync(dto.EarningTypeID);
                if (earningType == null)
                    throw new ArgumentException("Invalid EarningTypeID.");

                if (!new[] { "Taxable", "NonTaxable", "PartiallyTaxable" }.Contains(dto.Taxability))
                    throw new ArgumentException("Invalid Taxability value.");

                if (dto.Taxability == "PartiallyTaxable" && (dto.TaxableRate == null || dto.TaxableRate < 0m || dto.TaxableRate > 1m))
                    throw new ArgumentException("PartiallyTaxable requires TaxableRate between 0 and 1.");

                if (dto.IsBasic)
                {
                    var overlappingBasic = await _context.Earnings
                        .AnyAsync(e => e.EmployeeID == dto.EmployeeID && e.IsBasic && e.PeriodID == dto.PeriodID && e.Status != "Cancelled");
                    if (overlappingBasic)
                        throw new InvalidOperationException("Employee already has a Basic Salary for this period.");
                }

                decimal amount = dto.Amount;
                if (earningType?.IsFixedAmount == true)
                {
                    if (amount <= 0 || amount > 100000000)
                        throw new ArgumentException("Amount must be between 0.01 and 100,000,000 for fixed earnings.");
                }
                else if (earningType?.IsFixedAmount == false)
                {
                    if (earningType.CalculationRule == "HourlyRate")
                    {
                        var attendance = await _context.Attendance
                            .Where(a => a.EmployeeID == dto.EmployeeID && a.PeriodID == dto.PeriodID && a.Status == 1)
                            .SumAsync(a => a.WorkHours);
                        amount = attendance * dto.Amount; // Amount is hourly rate
                    }
                    else
                    {
                        throw new ArgumentException("Invalid CalculationRule for non-fixed earning.");
                    }
                }

                if (amount <= 0 || amount > 100000000)
                    throw new ArgumentException("Amount must be between 0.01 and 100,000,000.");

                var earning = new Earnings
                {
                    EarningID = Guid.NewGuid(),
                    EmployeeID = dto.EmployeeID,
                    PeriodID = dto.PeriodID,
                    EarningTypeID = dto.EarningTypeID,
                    Amount = Math.Round(amount, 2),
                    Taxability = dto.Taxability,
                    TaxableRate = dto.Taxability == "PartiallyTaxable" ? dto.TaxableRate : null,
                    IsBasic = dto.IsBasic,
                    StartDate = dto.StartDate,
                    EndDate = dto.EndDate,
                    Status = dto.Status ?? "Draft",
                    Remarks = dto.Remarks,
                    CreatedAt = DateTime.UtcNow.AddHours(3), // EAT
                    UpdatedAt = DateTime.UtcNow.AddHours(3)
                };

                _context.Earnings.Add(earning);
                await _context.SaveChangesAsync();

                Console.WriteLine($"[EarningsService] Earning created successfully with ID: {earning.EarningID}");

                return new EarningsDto
                {
                    EarningID = earning.EarningID,
                    EmployeeID = earning.EmployeeID,
                    PeriodID = earning.PeriodID,
                    EarningTypeID = earning.EarningTypeID,
                    Amount = earning.Amount,
                    Taxability = earning.Taxability,
                    TaxableRate = earning.TaxableRate,
                    IsBasic = earning.IsBasic,
                    StartDate = earning.StartDate,
                    EndDate = earning.EndDate,
                    Status = earning.Status,
                    Remarks = earning.Remarks,
                    CreatedAt = earning.CreatedAt,
                    UpdatedAt = earning.UpdatedAt
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EarningsService] Error creating earning: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateEarningAsync(Guid id, EarningsDto dto)
        {
            try
            {
                Console.WriteLine($"[EarningsService] Updating earning with ID: {id}...");

                if (id != dto.EarningID)
                {
                    Console.WriteLine($"[EarningsService] ID mismatch: {id} != {dto.EarningID}");
                    return false;
                }

                if (!new[] { "Draft", "Pending Approval", "Approved", "Applied", "Cancelled" }.Contains(dto.Status))
                    return false;

                var earning = await _context.Earnings
                    .Include(e => e.EarningType)
                    .FirstOrDefaultAsync(e => e.EarningID == id);
                if (earning == null)
                {
                    Console.WriteLine($"[EarningsService] Earning with ID: {id} not found.");
                    return false;
                }

                var employee = await _context.Employees.FindAsync(dto.EmployeeID);
                if (employee == null)
                    return false;

                var period = await _context.Periods.FindAsync(dto.PeriodID);
                if (period == null)
                    return false;

                var earningType = await _context.EarningTypes.FindAsync(dto.EarningTypeID);
                if (earningType == null)
                    return false;

                if (!new[] { "Taxable", "NonTaxable", "PartiallyTaxable" }.Contains(dto.Taxability))
                    return false;

                if (dto.Taxability == "PartiallyTaxable" && (dto.TaxableRate == null || dto.TaxableRate < 0m || dto.TaxableRate > 1m))
                    return false;

                if (dto.IsBasic)
                {
                    var overlappingBasic = await _context.Earnings
                        .AnyAsync(e => e.EmployeeID == dto.EmployeeID && e.IsBasic && e.EarningID != id && e.PeriodID == dto.PeriodID && e.Status != "Cancelled");
                    if (overlappingBasic)
                        return false;
                }

                decimal amount = dto.Amount;
                if (earningType?.IsFixedAmount == true)
                {
                    if (amount <= 0 || amount > 100000000)
                        return false;
                }
                else if (earningType?.IsFixedAmount == false)
                {
                    if (earningType.CalculationRule == "HourlyRate")
                    {
                        var attendance = await _context.Attendance
                            .Where(a => a.EmployeeID == dto.EmployeeID && a.PeriodID == dto.PeriodID && a.Status == 1)
                            .SumAsync(a => a.WorkHours);
                        amount = attendance * dto.Amount;
                    }
                    else
                    {
                        return false;
                    }
                }

                if (amount <= 0 || amount > 100000000)
                    return false;

                earning.EmployeeID = dto.EmployeeID;
                earning.PeriodID = dto.PeriodID;
                earning.EarningTypeID = dto.EarningTypeID;
                earning.Amount = Math.Round(amount, 2);
                earning.Taxability = dto.Taxability;
                earning.TaxableRate = dto.Taxability == "PartiallyTaxable" ? dto.TaxableRate : null;
                earning.IsBasic = dto.IsBasic;
                earning.StartDate = dto.StartDate;
                earning.EndDate = dto.EndDate;
                earning.Status = dto.Status;
                earning.Remarks = dto.Remarks;
                earning.UpdatedAt = DateTime.UtcNow.AddHours(3);

                await _context.SaveChangesAsync();

                Console.WriteLine($"[EarningsService] Earning updated successfully with ID: {id}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EarningsService] Error updating earning: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteEarningAsync(Guid id)
        {
            try
            {
                Console.WriteLine($"[EarningsService] Deleting earning with ID: {id}...");

                var earning = await _context.Earnings
                    .Include(e => e.Period)
                    .FirstOrDefaultAsync(e => e.EarningID == id);

                if (earning == null)
                {
                    Console.WriteLine($"[EarningsService] Earning with ID: {id} not found.");
                    return false;
                }

                if (earning.Period.IsLocked)
                    throw new InvalidOperationException("Cannot delete earnings in a locked period.");

                _context.Earnings.Remove(earning);
                await _context.SaveChangesAsync();

                Console.WriteLine($"[EarningsService] Earning deleted successfully with ID: {id}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EarningsService] Error deleting earning: {ex.Message}");
                throw;
            }
        }

        public async Task<PayrollSummary> CalculatePayrollAsync(Guid employeeId, Guid periodId)
        {
            try
            {
                Console.WriteLine($"[EarningsService] Calculating payroll for EmployeeID: {employeeId}, PeriodID: {periodId}...");

                var period = await _context.Periods.FindAsync(periodId) ?? throw new ArgumentException("Period not found.");
                var employee = await _context.Employees.FindAsync(employeeId) ?? throw new ArgumentException("Employee not found.");

                var earnings = await _context.Earnings
                    .Include(e => e.EarningType)
                    .Where(e => e.EmployeeID == employeeId && e.PeriodID == periodId && e.Status != "Cancelled")
                    .ToListAsync();

                decimal grossEarnings = 0m;
                decimal taxableIncome = 0m;

                foreach (var earning in earnings)
                {
                    var proratedAmount = Prorate(earning, period.StartDate, period.EndDate, (period.EndDate - period.StartDate).Days + 1);
                    grossEarnings += proratedAmount;

                    switch (earning.Taxability)
                    {
                        case "Taxable":
                            taxableIncome += proratedAmount;
                            break;
                        case "NonTaxable":
                            break;
                        case "PartiallyTaxable":
                            var taxableRate = earning.TaxableRate ?? 0m;
                            taxableIncome += taxableRate * proratedAmount;
                            break;
                        default:
                            taxableIncome += proratedAmount; // Default to taxable if null or invalid
                            break;
                    }
                }

                Console.WriteLine($"[EarningsService] Payroll calculation completed: GrossEarnings={grossEarnings}, TaxableIncome={taxableIncome}");

                return new PayrollSummary(
                    Round(grossEarnings),
                    Round(taxableIncome)
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EarningsService] Error calculating payroll for EmployeeID: {employeeId}, PeriodID: {periodId}: {ex.Message}");
                throw;
            }
        }

        private decimal Prorate(Earnings earning, DateTime periodStart, DateTime periodEnd, int periodDays)
        {
            var start = earning.StartDate ?? periodStart;
            var end = earning.EndDate ?? periodEnd;
            var from = start > periodStart ? start : periodStart;
            var to = end < periodEnd ? end : periodEnd;
            if (to < from) return 0m;

            var overlapDays = (to - from).Days + 1;
            return overlapDays >= periodDays ? Round(earning.Amount) : Round(earning.Amount * (decimal)overlapDays / periodDays);
        }

        private decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}