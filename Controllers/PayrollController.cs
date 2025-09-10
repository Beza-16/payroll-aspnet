using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using payroll.web.Data;
using payroll.web.Services;
using System;
using System.Threading.Tasks;

namespace payroll.web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PayrollController : ControllerBase
    {
        private readonly PayrollService _payrollService;
        private readonly ILogger<PayrollController> _logger;

        public PayrollController(
            PayrollService payrollService,
            ILogger<PayrollController> logger)
        {
            _payrollService = payrollService ?? throw new ArgumentNullException(nameof(payrollService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [HttpGet("daily-payroll/{employeeId}/{periodId}")]
        public async Task<IActionResult> GetDailyPayroll(Guid employeeId, Guid periodId)
        {
            try
            {
                _logger.LogInformation("Calculating daily payroll for EmployeeId {EmployeeId}, PeriodId {PeriodId}", 
                    employeeId, periodId);
                var payroll = await _payrollService.CalculateDailyPayrollAsync(employeeId, periodId);
                _logger.LogInformation("Successfully calculated daily payroll for EmployeeId {EmployeeId}, PeriodId {PeriodId} with {Count} records", 
                    employeeId, periodId, payroll.Count);
                return Ok(payroll);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating daily payroll for EmployeeId {EmployeeId}, PeriodId {PeriodId}", 
                    employeeId, periodId);
                return StatusCode(500, new { error = "Error calculating daily payroll", details = ex.Message });
            }
        }
    }
}