using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using payroll.web.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace payroll.web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PayrollGenerationController : ControllerBase
    {
        private readonly PayrollGenerationService _payrollService;
        private readonly ILogger<PayrollGenerationController> _logger;

        public PayrollGenerationController(PayrollGenerationService payrollService, ILogger<PayrollGenerationController> logger)
    {
        _payrollService = payrollService;
        _logger = logger;
    }

    // POST: api/payroll/generate
    [HttpPost("generate")]
    public async Task<ActionResult<List<PayrollResultDto>>> GeneratePayroll([FromBody] GeneratePayrollRequest request)
    {
        if (request == null || request.PeriodId == Guid.Empty)
        {
            _logger.LogWarning("Invalid generate payroll request: PeriodId is missing.");
            return BadRequest("PeriodId is required.");
        }

        try
        {
            var results = await _payrollService.GeneratePayrollAsync(request.PeriodId, request.OverrideManualAdjustments);
            _logger.LogInformation($"Payroll generated for period {request.PeriodId} with {results.Count} records.");
            return Ok(results);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error generating payroll for period {request.PeriodId}.");
            return StatusCode(500, $"Failed to generate payroll: {ex.Message}");
        }
    }

    // GET: api/payroll/reports/{periodId}
    [HttpGet("reports/{periodId}")]
    public async Task<ActionResult<List<PayrollResultDto>>> GetPayrollReports(Guid periodId)
    {
        if (periodId == Guid.Empty)
        {
            _logger.LogWarning("Invalid periodId in GetPayrollReports request.");
            return BadRequest("PeriodId is required.");
        }

        try
        {
            var reports = await _payrollService.GetPayrollReportsAsync(periodId);
            _logger.LogInformation($"Retrieved {reports.Count} payroll reports for period {periodId}.");
            return Ok(reports);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error retrieving payroll reports for period {periodId}.");
            return StatusCode(500, $"Failed to retrieve payroll reports: {ex.Message}");
        }
    }

    // GET: api/payroll/download/{periodId}
    [HttpGet("download/{periodId}")]
    public async Task<IActionResult> DownloadPayroll(Guid periodId, [FromQuery] List<Guid>? employeeIds = null)
    {
        if (periodId == Guid.Empty)
        {
            _logger.LogWarning("Invalid periodId in DownloadPayroll request.");
            return BadRequest("PeriodId is required.");
        }

        try
        {
            var csvBytes = await _payrollService.DownloadPayrollAsync(periodId, employeeIds ?? new List<Guid>());
            _logger.LogInformation($"Downloaded payroll CSV for period {periodId} with {employeeIds?.Count ?? 0} employee filters.");
            return File(csvBytes, "text/csv", $"Payroll_{periodId}.csv");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error downloading payroll for period {periodId}.");
            return StatusCode(500, $"Failed to download payroll: {ex.Message}");
        }
    }
}

    public class GeneratePayrollRequest
    {
        public Guid PeriodId { get; set; }
        public bool OverrideManualAdjustments { get; set; } = false;
    }
}