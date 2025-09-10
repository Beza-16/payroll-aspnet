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

namespace payroll.web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobGradeController : ControllerBase
    {
        private readonly PayrollDbContext _context;
        private readonly JsonSerializerOptions _jsonOptions;

        public JobGradeController(PayrollDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _jsonOptions = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            Console.WriteLine("[JobGradeController] Controller initialized at {0}", DateTime.UtcNow);
        }

        public class JobGradeDTO
        {
            public Guid JobGradeID { get; set; }
            public Guid EmployeeID { get; set; }
            public string Grade { get; set; } = string.Empty;
            public decimal SalaryScale { get; set; }
            public DateTime? CreatedAt { get; set; }
            public DateTime? UpdatedAt { get; set; }
        }

        [HttpGet]
        public async Task<ActionResult<object>> GetJobGrades(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                Console.WriteLine("[JobGradeController] Querying job grades at {0}", DateTime.UtcNow);

                if (page < 1) page = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 10;

                var query = _context.JobGrades
                    .AsNoTracking()
                    .Select(j => new JobGradeDTO
                    {
                        JobGradeID = j.JobGradeID,
                        EmployeeID = j.EmployeeID,
                        Grade = !string.IsNullOrWhiteSpace(j.Grade) ? j.Grade.Trim() : string.Empty,
                        SalaryScale = j.SalaryScale,
                        CreatedAt = j.CreatedAt,
                        UpdatedAt = j.UpdatedAt
                    })
                    .OrderByDescending(j => j.CreatedAt);

                var totalRecords = await query.CountAsync();
                var jobGrades = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                if (!jobGrades.Any())
                {
                    Console.WriteLine("[JobGradeController] No job grades found at {0}", DateTime.UtcNow);
                    return Ok(new { Data = new List<object>(), TotalRecords = 0, Page = page, PageSize = pageSize, TotalPages = 0 });
                }

                var response = new
                {
                    Data = jobGrades,
                    TotalRecords = totalRecords,
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize)
                };

                Console.WriteLine($"[JobGradeController] Fetched {jobGrades.Count} job grades successfully at {DateTime.UtcNow}");
                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorMessage = GetFullErrorMessage(ex);
                Console.WriteLine($"[JobGradeController] GetJobGrades failed at {DateTime.UtcNow}: {errorMessage}");
                return StatusCode(500, new { error = "Error fetching job grades", details = errorMessage });
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<object>> GetJobGrade(Guid id)
        {
            try
            {
                Console.WriteLine($"[JobGradeController] Querying job grade with ID: {id} at {DateTime.UtcNow}");

                var jobGrade = await _context.JobGrades
                    .AsNoTracking()
                    .Select(j => new JobGradeDTO
                    {
                        JobGradeID = j.JobGradeID,
                        EmployeeID = j.EmployeeID,
                        Grade = !string.IsNullOrWhiteSpace(j.Grade) ? j.Grade.Trim() : string.Empty,
                        SalaryScale = j.SalaryScale,
                        CreatedAt = j.CreatedAt,
                        UpdatedAt = j.UpdatedAt
                    })
                    .FirstOrDefaultAsync(j => j.JobGradeID == id);

                if (jobGrade == null)
                {
                    Console.WriteLine($"[JobGradeController] JobGrade with ID '{id}' not found at {DateTime.UtcNow}");
                    return NotFound(new { error = $"JobGrade with ID '{id}' not found." });
                }

                Console.WriteLine($"[JobGradeController] Found job grade: {JsonSerializer.Serialize(jobGrade, _jsonOptions)} at {DateTime.UtcNow}");
                return Ok(jobGrade);
            }
            catch (Exception ex)
            {
                var errorMessage = GetFullErrorMessage(ex);
                Console.WriteLine($"[JobGradeController] GetJobGrade failed for {id} at {DateTime.UtcNow}: {errorMessage}");
                return StatusCode(500, new { error = "Error fetching job grade", details = errorMessage });
            }
        }

        [HttpPost]
        public async Task<ActionResult<object>> PostJobGrade(JobGradeDTO jobGradeDTO)
        {
            if (!ModelState.IsValid || jobGradeDTO.JobGradeID == Guid.Empty || jobGradeDTO.EmployeeID == Guid.Empty)
            {
                return BadRequest(new { error = "JobGradeID and EmployeeID are required.", timestamp = DateTime.UtcNow });
            }

            try
            {
                Console.WriteLine($"[JobGradeController] Received POST request: {JsonSerializer.Serialize(jobGradeDTO, _jsonOptions)} at {DateTime.UtcNow}");

                var employeeExists = await _context.Employees.AnyAsync(e => e.EmployeeID == jobGradeDTO.EmployeeID);
                if (!employeeExists)
                {
                    Console.WriteLine($"[JobGradeController] Employee with ID '{jobGradeDTO.EmployeeID}' not found at {DateTime.UtcNow}");
                    return BadRequest(new { error = $"Employee with ID '{jobGradeDTO.EmployeeID}' not found." });
                }

                var jobGrade = new JobGrade
                {
                    JobGradeID = jobGradeDTO.JobGradeID,
                    EmployeeID = jobGradeDTO.EmployeeID,
                    Grade = jobGradeDTO.Grade.Trim(),
                    SalaryScale = jobGradeDTO.SalaryScale,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.JobGrades.Add(jobGrade);
                await _context.SaveChangesAsync();

                var responseDTO = new JobGradeDTO
                {
                    JobGradeID = jobGrade.JobGradeID,
                    EmployeeID = jobGrade.EmployeeID,
                    Grade = jobGrade.Grade,
                    SalaryScale = jobGrade.SalaryScale,
                    CreatedAt = jobGrade.CreatedAt,
                    UpdatedAt = jobGrade.UpdatedAt
                };

                Console.WriteLine($"[JobGradeController] Job grade saved successfully with ID: {jobGrade.JobGradeID} at {DateTime.UtcNow}");
                return CreatedAtAction(nameof(GetJobGrade), new { id = jobGrade.JobGradeID }, responseDTO);
            }
            catch (Exception ex)
            {
                var errorMessage = GetFullErrorMessage(ex);
                Console.WriteLine($"[JobGradeController] PostJobGrade failed at {DateTime.UtcNow}: {errorMessage}\nData: {JsonSerializer.Serialize(jobGradeDTO, _jsonOptions)}");
                return StatusCode(500, new { error = "An error occurred while creating the job grade", details = errorMessage });
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> PutJobGrade(Guid id, JobGradeDTO jobGradeDTO)
        {
            if (jobGradeDTO.JobGradeID == Guid.Empty || jobGradeDTO.EmployeeID == Guid.Empty)
            {
                return BadRequest(new { error = "JobGradeID and EmployeeID are required.", timestamp = DateTime.UtcNow });
            }

            try
            {
                Console.WriteLine($"[JobGradeController] Received PUT request for ID: {id} at {DateTime.UtcNow}");

                var jobGrade = await _context.JobGrades
                    .FirstOrDefaultAsync(j => j.JobGradeID == id);
                if (jobGrade == null)
                {
                    Console.WriteLine($"[JobGradeController] JobGrade with ID '{id}' not found at {DateTime.UtcNow}");
                    return NotFound(new { error = $"JobGrade with ID '{id}' not found." });
                }

                var employeeExists = await _context.Employees.AnyAsync(e => e.EmployeeID == jobGradeDTO.EmployeeID);
                if (!employeeExists)
                {
                    Console.WriteLine($"[JobGradeController] Employee with ID '{jobGradeDTO.EmployeeID}' not found at {DateTime.UtcNow}");
                    return BadRequest(new { error = $"Employee with ID '{jobGradeDTO.EmployeeID}' not found." });
                }

                jobGrade.EmployeeID = jobGradeDTO.EmployeeID;
                jobGrade.Grade = jobGradeDTO.Grade.Trim();
                jobGrade.SalaryScale = jobGradeDTO.SalaryScale;
                jobGrade.UpdatedAt = DateTime.UtcNow;

                _context.Entry(jobGrade).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                var responseDTO = new JobGradeDTO
                {
                    JobGradeID = jobGrade.JobGradeID,
                    EmployeeID = jobGrade.EmployeeID,
                    Grade = jobGrade.Grade,
                    SalaryScale = jobGrade.SalaryScale,
                    CreatedAt = jobGrade.CreatedAt,
                    UpdatedAt = jobGrade.UpdatedAt
                };

                Console.WriteLine($"[JobGradeController] Job grade updated successfully with ID: {id} at {DateTime.UtcNow}");
                return Ok(responseDTO);
            }
            catch (Exception ex)
            {
                var errorMessage = GetFullErrorMessage(ex);
                Console.WriteLine($"[JobGradeController] PutJobGrade failed for {id} at {DateTime.UtcNow}: {errorMessage}\nData: {JsonSerializer.Serialize(jobGradeDTO, _jsonOptions)}");
                return StatusCode(500, new { error = "An error occurred while updating the job grade", details = errorMessage });
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteJobGrade(Guid id)
        {
            try
            {
                Console.WriteLine($"[JobGradeController] Received DELETE request for ID: {id} at {DateTime.UtcNow}");

                var jobGrade = await _context.JobGrades
                    .FirstOrDefaultAsync(j => j.JobGradeID == id);
                if (jobGrade == null)
                {
                    Console.WriteLine($"[JobGradeController] JobGrade with ID '{id}' not found at {DateTime.UtcNow}");
                    return NotFound(new { error = $"JobGrade with ID '{id}' not found." });
                }

                _context.JobGrades.Remove(jobGrade);
                await _context.SaveChangesAsync();

                Console.WriteLine($"[JobGradeController] Job grade deleted successfully with ID: {id} at {DateTime.UtcNow}");
                return NoContent();
            }
            catch (Exception ex)
            {
                var errorMessage = GetFullErrorMessage(ex);
                Console.WriteLine($"[JobGradeController] DeleteJobGrade failed for {id} at {DateTime.UtcNow}: {errorMessage}");
                return StatusCode(500, new { error = "An error occurred while deleting the job grade", details = errorMessage });
            }
        }

        private static string GetFullErrorMessage(Exception ex)
        {
            var message = ex.Message;
            var inner = ex.InnerException;
            while (inner != null)
            {
                message += $" | Inner: {inner.Message}";
                inner = inner.InnerException;
            }
            return $"{message}\nStackTrace: {ex.StackTrace}";
        }
    }
}