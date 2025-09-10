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
    public class ContractController : ControllerBase
    {
        private readonly PayrollDbContext _context;
        private readonly JsonSerializerOptions _jsonOptions;

        public ContractController(PayrollDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _jsonOptions = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            Console.WriteLine("[ContractController] Controller initialized at {0}", DateTime.UtcNow);
        }

        public class ContractDTO
        {
            public Guid ContractID { get; set; }
            public Guid EmployeeID { get; set; }
            public string ContractType { get; set; } = string.Empty;
            public int? ProbationPeriod { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime? EndDate { get; set; }
            public DateTime? CreatedAt { get; set; }
            public DateTime? UpdatedAt { get; set; }
        }

        [HttpGet]
        public async Task<ActionResult<object>> GetContracts(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                Console.WriteLine("[ContractController] Querying contracts at {0}", DateTime.UtcNow);

                if (page < 1) page = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 10;

                var query = _context.Contracts
                    .AsNoTracking()
                    .Select(c => new ContractDTO
                    {
                        ContractID = c.ContractID,
                        EmployeeID = c.EmployeeID,
                        ContractType = !string.IsNullOrWhiteSpace(c.ContractType) ? c.ContractType.Trim() : string.Empty,
                        ProbationPeriod = c.ProbationPeriod,
                        StartDate = c.StartDate,
                        EndDate = c.EndDate,
                        CreatedAt = c.CreatedAt,
                        UpdatedAt = c.UpdatedAt
                    })
                    .OrderByDescending(c => c.CreatedAt);

                var totalRecords = await query.CountAsync();
                var contracts = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                if (!contracts.Any())
                {
                    Console.WriteLine("[ContractController] No contracts found at {0}", DateTime.UtcNow);
                    return Ok(new { Data = new List<object>(), TotalRecords = 0, Page = page, PageSize = pageSize, TotalPages = 0 });
                }

                var response = new
                {
                    Data = contracts,
                    TotalRecords = totalRecords,
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize)
                };

                Console.WriteLine($"[ContractController] Fetched {contracts.Count} contracts successfully at {DateTime.UtcNow}");
                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorMessage = GetFullErrorMessage(ex);
                Console.WriteLine($"[ContractController] GetContracts failed at {DateTime.UtcNow}: {errorMessage}");
                return StatusCode(500, new { error = "Error fetching contracts", details = errorMessage });
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<object>> GetContract(Guid id)
        {
            try
            {
                Console.WriteLine($"[ContractController] Querying contract with ID: {id} at {DateTime.UtcNow}");

                var contract = await _context.Contracts
                    .AsNoTracking()
                    .Select(c => new ContractDTO
                    {
                        ContractID = c.ContractID,
                        EmployeeID = c.EmployeeID,
                        ContractType = !string.IsNullOrWhiteSpace(c.ContractType) ? c.ContractType.Trim() : string.Empty,
                        ProbationPeriod = c.ProbationPeriod,
                        StartDate = c.StartDate,
                        EndDate = c.EndDate,
                        CreatedAt = c.CreatedAt,
                        UpdatedAt = c.UpdatedAt
                    })
                    .FirstOrDefaultAsync(c => c.ContractID == id);

                if (contract == null)
                {
                    Console.WriteLine($"[ContractController] Contract with ID '{id}' not found at {DateTime.UtcNow}");
                    return NotFound(new { error = $"Contract with ID '{id}' not found." });
                }

                Console.WriteLine($"[ContractController] Found contract: {JsonSerializer.Serialize(contract, _jsonOptions)} at {DateTime.UtcNow}");
                return Ok(contract);
            }
            catch (Exception ex)
            {
                var errorMessage = GetFullErrorMessage(ex);
                Console.WriteLine($"[ContractController] GetContract failed for {id} at {DateTime.UtcNow}: {errorMessage}");
                return StatusCode(500, new { error = "Error fetching contract", details = errorMessage });
            }
        }

        [HttpPost]
        public async Task<ActionResult<object>> PostContract(ContractDTO contractDTO)
        {
            if (!ModelState.IsValid || contractDTO.ContractID == Guid.Empty || contractDTO.EmployeeID == Guid.Empty)
            {
                return BadRequest(new { error = "ContractID and EmployeeID are required.", timestamp = DateTime.UtcNow });
            }

            try
            {
                Console.WriteLine($"[ContractController] Received POST request: {JsonSerializer.Serialize(contractDTO, _jsonOptions)} at {DateTime.UtcNow}");

                var employeeExists = await _context.Employees.AnyAsync(e => e.EmployeeID == contractDTO.EmployeeID);
                if (!employeeExists)
                {
                    Console.WriteLine($"[ContractController] Employee with ID '{contractDTO.EmployeeID}' not found at {DateTime.UtcNow}");
                    return BadRequest(new { error = $"Employee with ID '{contractDTO.EmployeeID}' not found." });
                }

                var contract = new Contract
                {
                    ContractID = contractDTO.ContractID,
                    EmployeeID = contractDTO.EmployeeID,
                    ContractType = contractDTO.ContractType.Trim(),
                    ProbationPeriod = contractDTO.ProbationPeriod,
                    StartDate = contractDTO.StartDate,
                    EndDate = contractDTO.EndDate,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Contracts.Add(contract);
                await _context.SaveChangesAsync();

                var responseDTO = new ContractDTO
                {
                    ContractID = contract.ContractID,
                    EmployeeID = contract.EmployeeID,
                    ContractType = contract.ContractType,
                    ProbationPeriod = contract.ProbationPeriod,
                    StartDate = contract.StartDate,
                    EndDate = contract.EndDate,
                    CreatedAt = contract.CreatedAt,
                    UpdatedAt = contract.UpdatedAt
                };

                Console.WriteLine($"[ContractController] Contract saved successfully with ID: {contract.ContractID} at {DateTime.UtcNow}");
                return CreatedAtAction(nameof(GetContract), new { id = contract.ContractID }, responseDTO);
            }
            catch (Exception ex)
            {
                var errorMessage = GetFullErrorMessage(ex);
                Console.WriteLine($"[ContractController] PostContract failed at {DateTime.UtcNow}: {errorMessage}\nData: {JsonSerializer.Serialize(contractDTO, _jsonOptions)}");
                return StatusCode(500, new { error = "An error occurred while creating the contract", details = errorMessage });
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> PutContract(Guid id, ContractDTO contractDTO)
        {
            if (contractDTO.ContractID == Guid.Empty || contractDTO.EmployeeID == Guid.Empty)
            {
                return BadRequest(new { error = "ContractID and EmployeeID are required.", timestamp = DateTime.UtcNow });
            }

            try
            {
                Console.WriteLine($"[ContractController] Received PUT request for ID: {id} at {DateTime.UtcNow}");

                var contract = await _context.Contracts
                    .FirstOrDefaultAsync(c => c.ContractID == id);
                if (contract == null)
                {
                    Console.WriteLine($"[ContractController] Contract with ID '{id}' not found at {DateTime.UtcNow}");
                    return NotFound(new { error = $"Contract with ID '{id}' not found." });
                }

                var employeeExists = await _context.Employees.AnyAsync(e => e.EmployeeID == contractDTO.EmployeeID);
                if (!employeeExists)
                {
                    Console.WriteLine($"[ContractController] Employee with ID '{contractDTO.EmployeeID}' not found at {DateTime.UtcNow}");
                    return BadRequest(new { error = $"Employee with ID '{contractDTO.EmployeeID}' not found." });
                }

                contract.EmployeeID = contractDTO.EmployeeID;
                contract.ContractType = contractDTO.ContractType.Trim();
                contract.ProbationPeriod = contractDTO.ProbationPeriod;
                contract.StartDate = contractDTO.StartDate;
                contract.EndDate = contractDTO.EndDate;
                contract.UpdatedAt = DateTime.UtcNow;

                _context.Entry(contract).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                var responseDTO = new ContractDTO
                {
                    ContractID = contract.ContractID,
                    EmployeeID = contract.EmployeeID,
                    ContractType = contract.ContractType,
                    ProbationPeriod = contract.ProbationPeriod,
                    StartDate = contract.StartDate,
                    EndDate = contract.EndDate,
                    CreatedAt = contract.CreatedAt,
                    UpdatedAt = contract.UpdatedAt
                };

                Console.WriteLine($"[ContractController] Contract updated successfully with ID: {id} at {DateTime.UtcNow}");
                return Ok(responseDTO);
            }
            catch (Exception ex)
            {
                var errorMessage = GetFullErrorMessage(ex);
                Console.WriteLine($"[ContractController] PutContract failed for {id} at {DateTime.UtcNow}: {errorMessage}\nData: {JsonSerializer.Serialize(contractDTO, _jsonOptions)}");
                return StatusCode(500, new { error = "An error occurred while updating the contract", details = errorMessage });
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteContract(Guid id)
        {
            try
            {
                Console.WriteLine($"[ContractController] Received DELETE request for ID: {id} at {DateTime.UtcNow}");

                var contract = await _context.Contracts
                    .FirstOrDefaultAsync(c => c.ContractID == id);
                if (contract == null)
                {
                    Console.WriteLine($"[ContractController] Contract with ID '{id}' not found at {DateTime.UtcNow}");
                    return NotFound(new { error = $"Contract with ID '{id}' not found." });
                }

                _context.Contracts.Remove(contract);
                await _context.SaveChangesAsync();

                Console.WriteLine($"[ContractController] Contract deleted successfully with ID: {id} at {DateTime.UtcNow}");
                return NoContent();
            }
            catch (Exception ex)
            {
                var errorMessage = GetFullErrorMessage(ex);
                Console.WriteLine($"[ContractController] DeleteContract failed for {id} at {DateTime.UtcNow}: {errorMessage}");
                return StatusCode(500, new { error = "An error occurred while deleting the contract", details = errorMessage });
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