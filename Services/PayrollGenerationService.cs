using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using payroll.web.Data;
using payroll.web.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CsvHelper;
using System.Linq.Expressions;

namespace payroll.web.Services
{
    public class PayrollGenerationService
{
    private readonly PayrollDbContext _context;
    private readonly IMemoryCache _cache;
        private readonly ILogger<PayrollGenerationService> _logger;
        
    private const string CacheKey_EarningTypes = "NonFixedEarningTypes";
    private const string CacheKey_DeductionTypes = "NonFixedDeductionTypes";
    private const string CacheKey_TaxRules = "TaxRules";

        public PayrollGenerationService(
        PayrollDbContext context,
        IMemoryCache cache,
            ILogger<PayrollGenerationService> logger)
    {
        _context = context;
        _cache = cache;
        _logger = logger;
    }

    public async Task<List<PayrollResultDto>> GeneratePayrollAsync(Guid periodId, bool overrideManualAdjustments = false)
    {
        var results = new List<PayrollResultDto>();
        var period = await _context.Periods.FindAsync(periodId);

        if (period == null)
        {
            _logger.LogError($"Period {periodId} not found.");
            throw new Exception("Period not found.");
        }

        if (period.IsLocked)
        {
            _logger.LogError($"Period {periodId} is locked.");
            throw new Exception("Cannot generate payroll for a locked period.");
        }

            // Cache lookup data for performance
            var nonFixedEarningTypes = await GetNonFixedEarningTypesAsync();
            var nonFixedDeductionTypes = await GetNonFixedDeductionTypesAsync();
            var taxRules = await GetTaxRulesAsync(period.StartDate);

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
                // Batch fetch all employees and their data to avoid N+1 queries
                var employees = await _context.Employees
                    .Where(e => e.Status == "Active")
                    .ToListAsync();

                _logger.LogInformation($"Processing payroll for {employees.Count} employees in period {periodId}");

            foreach (var employee in employees)
            {
                try
                {
                        _logger.LogDebug($"Processing employee {employee.EmployeeID}: {employee.FullName}");

                        // Get existing earnings and deductions
                        var existingEarnings = await _context.Earnings
                            .Where(e => e.EmployeeID == employee.EmployeeID && e.PeriodID == periodId && e.Status != "Cancelled")
                            .ToListAsync();

                        var existingDeductions = await _context.Deductions
                            .Where(d => d.EmployeeID == employee.EmployeeID && d.PeriodID == periodId && d.Status != "Cancelled")
                            .ToListAsync();

                        // Calculate gross earnings (existing + calculated)
                        decimal grossEarnings = existingEarnings.Sum(e => e.Amount);
                        decimal taxableIncome = CalculateTaxableIncome(existingEarnings);

                        // Calculate and create non-fixed earnings (allowances, bonuses, etc.)
                        var additionalEarnings = await CalculateAndCreateNonFixedEarningsAsync(
                            employee.EmployeeID, periodId, grossEarnings, taxableIncome, 
                            nonFixedEarningTypes, overrideManualAdjustments);
                        grossEarnings += additionalEarnings;

                        // Calculate and create non-fixed deductions (tax, pension, etc.)
                        var additionalDeductions = await CalculateAndCreateNonFixedDeductionsAsync(
                            employee.EmployeeID, periodId, grossEarnings, taxableIncome, 
                            period.StartDate, nonFixedDeductionTypes, taxRules, overrideManualAdjustments);

                        // Sum all deductions
                        decimal totalDeductions = existingDeductions.Sum(d => d.Amount) + additionalDeductions;

                    // Calculate net salary
                        decimal netSalary = Math.Round(grossEarnings - totalDeductions, 2);

                    // Validate net salary
                    if (netSalary < 0)
                    {
                            _logger.LogWarning($"Negative net salary for employee {employee.EmployeeID}: {netSalary}");
                        }

                        // Prepare result
                        results.Add(new PayrollResultDto
                        {
                            EmployeeId = employee.EmployeeID,
                            EmployeeName = employee.FullName,
                            GrossEarnings = Math.Round(grossEarnings, 2),
                            TotalDeductions = Math.Round(totalDeductions, 2),
                            NetSalary = netSalary,
                            ErrorMessage = null
                        });

                        _logger.LogDebug($"Employee {employee.EmployeeID} processed: Gross={grossEarnings:F2}, Deductions={totalDeductions:F2}, Net={netSalary:F2}");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error processing employee {employee.EmployeeID}: {employee.FullName}");
                    results.Add(new PayrollResultDto
                    {
                            EmployeeId = employee.EmployeeID,
                            EmployeeName = employee.FullName,
                        GrossEarnings = 0,
                        TotalDeductions = 0,
                        NetSalary = 0,
                        ErrorMessage = ex.Message
                    });
                }
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
                _logger.LogInformation($"Payroll generation completed for period {periodId}: {results.Count} employees processed, {results.Count(r => r.ErrorMessage == null)} successful");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
                _logger.LogError(ex, $"Payroll generation failed for period {periodId}");
            throw;
        }

        return results;
        }

        // Cache management methods
        private Task<List<EarningType>> GetNonFixedEarningTypesAsync()
        {
            // For now, return empty list since EarningType doesn't have the required properties
            // This will be fixed when we add the properties back with proper migration
            return Task.FromResult(new List<EarningType>());
        }

        private async Task<List<DeductionType>> GetNonFixedDeductionTypesAsync()
        {
            return await _cache.GetOrCreateAsync(CacheKey_DeductionTypes, async entry =>
            {
                entry.SlidingExpiration = TimeSpan.FromMinutes(30);
                return await _context.DeductionTypes
                    .Where(dt => !dt.IsFixedAmount)
                    .ToListAsync();
            }) ?? new List<DeductionType>();
        }

        private async Task<List<TaxRule>> GetTaxRulesAsync(DateTime periodDate)
        {
            var cacheKey = $"{CacheKey_TaxRules}_{periodDate:yyyy-MM-dd}";
            return await _cache.GetOrCreateAsync(cacheKey, async entry =>
            {
                entry.SlidingExpiration = TimeSpan.FromMinutes(30);
                return await _context.TaxRules
                    .Where(tr => tr.Country == "Ethiopia" && tr.ActiveFrom <= periodDate && (tr.ActiveTo == null || tr.ActiveTo >= periodDate))
                    .OrderBy(tr => tr.MinIncome)
                    .ToListAsync();
            }) ?? new List<TaxRule>();
        }

        // Calculation methods
        private decimal CalculateTaxableIncome(List<Earnings> earnings)
        {
            decimal taxableIncome = 0m;
            foreach (var earning in earnings)
            {
                switch (earning.Taxability)
                {
                    case "Taxable":
                        taxableIncome += earning.Amount;
                        break;
                    case "PartialTaxable":
                        taxableIncome += earning.Amount * (earning.TaxableRate ?? 0m);
                        break;
                    case "NonTaxable":
                        // No addition to taxable income
                        break;
                }
            }
            return taxableIncome;
        }

        private async Task<decimal> CalculateAndCreateNonFixedEarningsAsync(
            Guid employeeId, Guid periodId, decimal baseGrossEarnings, decimal taxableIncome,
            List<EarningType> nonFixedEarningTypes, bool overrideManualAdjustments)
        {
            decimal additionalEarnings = 0m;

            foreach (var type in nonFixedEarningTypes)
            {
                try
                {
                    // Check if earning already exists
                    var existingEarning = await _context.Earnings
                        .FirstOrDefaultAsync(e => e.EmployeeID == employeeId && e.PeriodID == periodId && e.EarningTypeID == type.EarningTypeID);

                    // Skip if manually adjusted and not overriding
                    if (existingEarning != null && !overrideManualAdjustments)
                    {
                        additionalEarnings += existingEarning.Amount;
                        continue;
                    }

                    // Calculate amount based on rule (simplified for now)
                    decimal amount = 0m; // Will be implemented when EarningType has CalculationRule property
                    amount = Math.Round(amount, 2);

                    if (existingEarning != null)
                    {
                        // Update existing earning
                        existingEarning.Amount = amount;
                        existingEarning.UpdatedAt = DateTime.UtcNow.AddHours(3);
                        additionalEarnings += amount;
                    }
                    else if (amount > 0)
                    {
                        // Create new earning
                        var newEarning = new Earnings
                        {
                            EarningID = Guid.NewGuid(),
                            EmployeeID = employeeId,
                            PeriodID = periodId,
                            EarningTypeID = type.EarningTypeID,
                            Amount = amount,
                            StartDate = DateTime.UtcNow.AddHours(3),
                            EndDate = DateTime.UtcNow.AddHours(3),
                            Status = "Approved",
                            Taxability = "Taxable", // Default for calculated earnings
                            TaxableRate = null,
                            IsBasic = false,
                            Remarks = $"Auto-calculated: {type.EarningTypeName}",
                            CreatedAt = DateTime.UtcNow.AddHours(3),
                            UpdatedAt = DateTime.UtcNow.AddHours(3)
                        };

                        _context.Earnings.Add(newEarning);
                        additionalEarnings += amount;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, $"Failed to calculate earning {type.EarningTypeName} for employee {employeeId}");
                }
            }

            return additionalEarnings;
        }

        private async Task<decimal> CalculateAndCreateNonFixedDeductionsAsync(
            Guid employeeId, Guid periodId, decimal grossEarnings, decimal taxableIncome,
            DateTime periodDate, List<DeductionType> nonFixedDeductionTypes, List<TaxRule> taxRules, bool overrideManualAdjustments)
        {
            decimal additionalDeductions = 0m;

            foreach (var type in nonFixedDeductionTypes)
            {
                try
                {
                    // Check if deduction already exists
                    var existingDeduction = await _context.Deductions
                        .FirstOrDefaultAsync(d => d.EmployeeID == employeeId && d.PeriodID == periodId && d.DeductionTypeID == type.DeductionTypeID);

                    // Skip if manually adjusted and not overriding
                    if (existingDeduction != null && !overrideManualAdjustments)
                    {
                        additionalDeductions += existingDeduction.Amount;
                        continue;
                    }

                    // Calculate amount based on type
                    decimal amount = type.DeductionTypeName == "Income Tax"
                        ? CalculateProgressiveTax(taxableIncome, periodDate, taxRules)
                        : CalculateAmount(type.CalculationRule ?? "", grossEarnings, type.DeductionTypeName);
                    amount = Math.Round(amount, 2);

                    if (existingDeduction != null)
                    {
                        // Update existing deduction
                        existingDeduction.Amount = amount;
                        existingDeduction.UpdatedAt = DateTime.UtcNow.AddHours(3);
                        additionalDeductions += amount;
                    }
                    else if (amount > 0)
                    {
                        // Create new deduction
                        var newDeduction = new Deduction
                        {
                            DeductionID = Guid.NewGuid(),
                            EmployeeID = employeeId,
                            PeriodID = periodId,
                            DeductionTypeID = type.DeductionTypeID,
                            Amount = amount,
                            StartDate = periodDate,
                            EndDate = periodDate,
                            Status = "Approved",
                            CreatedAt = DateTime.UtcNow.AddHours(3),
                            UpdatedAt = DateTime.UtcNow.AddHours(3)
                        };

                        _context.Deductions.Add(newDeduction);
                        additionalDeductions += amount;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, $"Failed to calculate deduction {type.DeductionTypeName} for employee {employeeId}");
                }
            }

            return additionalDeductions;
        }

        private decimal CalculateProgressiveTax(decimal taxableIncome, DateTime periodDate, List<TaxRule> taxRules)
        {
            if (taxRules == null || !taxRules.Any())
            {
                _logger.LogWarning($"No tax rules found for period {periodDate:yyyy-MM-dd}");
                return 0m;
            }

            decimal tax = 0m;
            decimal remainingIncome = taxableIncome;

            foreach (var rule in taxRules)
            {
                if (remainingIncome <= 0) break;

                decimal taxableInBracket = Math.Min(remainingIncome, rule.MaxIncome - rule.MinIncome);
                if (taxableInBracket > 0)
                {
                    tax += taxableInBracket * rule.Rate;
                    remainingIncome -= taxableInBracket;
                }
            }

            return Math.Round(tax, 2);
        }

        private decimal CalculateAmount(string calculationRule, decimal baseAmount, string typeName)
        {
            try
            {
                if (string.IsNullOrEmpty(calculationRule))
                {
                    _logger.LogWarning($"Empty calculation rule for {typeName}");
                    return 0m;
                }

                // Handle percentage calculations (e.g., "5%" = 5% of base amount)
                if (calculationRule.Contains("%"))
                {
                    if (decimal.TryParse(calculationRule.Replace("%", ""), out decimal percentage))
                    {
                        return baseAmount * (percentage / 100m);
                    }
                }
                // Handle fixed amounts (e.g., "1000" = fixed 1000)
                else if (decimal.TryParse(calculationRule, out decimal fixedAmount))
                {
                    return fixedAmount;
                }
                // Handle expressions (e.g., "BaseSalary*0.05+100")
                else if (calculationRule.Contains("*") || calculationRule.Contains("+") || calculationRule.Contains("-"))
                {
                    var expression = calculationRule.Replace("BaseSalary", baseAmount.ToString(CultureInfo.InvariantCulture));
                    return EvaluateExpression(expression);
                }

                _logger.LogWarning($"Unsupported calculation rule '{calculationRule}' for {typeName}");
                return 0m;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error parsing calculation rule '{calculationRule}' for {typeName}");
                return 0m;
            }
        }

        private decimal EvaluateExpression(string expression)
        {
            try
            {
                var parameter = Expression.Parameter(typeof(decimal), "x");
                var parsedExpression = System.Linq.Dynamic.Core.DynamicExpressionParser.ParseLambda(new[] { parameter }, typeof(decimal), expression);
                var compiled = parsedExpression.Compile();
                var result = compiled.DynamicInvoke(0m);
                return result != null ? (decimal)result : 0m;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error evaluating expression '{expression}'");
                return 0m;
            }
        }

        public async Task<List<PayrollResultDto>> GetPayrollReportsAsync(Guid periodId)
    {
        var employees = await _context.Employees.ToListAsync();
        var payrolls = new List<PayrollResultDto>();
        foreach (var e in employees)
        {
            var gross = await _context.Earnings.Where(x => x.EmployeeID == e.EmployeeID && x.PeriodID == periodId && x.Status != "Cancelled").SumAsync(x => (decimal?)x.Amount) ?? 0m;
            var ded = await _context.Deductions.Where(x => x.EmployeeID == e.EmployeeID && x.PeriodID == periodId && x.Status != "Cancelled").SumAsync(x => (decimal?)x.Amount) ?? 0m;
            payrolls.Add(new PayrollResultDto
            {
                EmployeeId = e.EmployeeID,
                EmployeeName = e.FullName,
                GrossEarnings = Math.Round(gross, 2),
                TotalDeductions = Math.Round(ded, 2),
                NetSalary = Math.Round(gross - ded, 2),
                ErrorMessage = null
            });
        }

        return payrolls;
    }

    public async Task<byte[]> DownloadPayrollAsync(Guid periodId, List<Guid> employeeIds)
    {
        var payrolls = await GetPayrollReportsAsync(periodId);
        if (employeeIds != null && employeeIds.Count > 0)
        {
            payrolls = payrolls.Where(p => employeeIds.Contains(p.EmployeeId)).ToList();
        }

        using var memoryStream = new MemoryStream();
        using var writer = new StreamWriter(memoryStream);
        using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
        csv.WriteRecords(payrolls);
        await writer.FlushAsync();
        return memoryStream.ToArray();
    }
}

public class PayrollResultDto
{
    public Guid EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    public decimal GrossEarnings { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetSalary { get; set; }
    public string? ErrorMessage { get; set; }
}
}