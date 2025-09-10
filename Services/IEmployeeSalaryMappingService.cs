using PayrollSystem.DTOs;
using System;
using System.Threading.Tasks;

namespace payroll.web.Services
{
    public interface IEmployeeSalaryMappingService
    {
        Task ValidateAsync(EmployeeSalaryMappingDto dto, Guid? existingId = null);
        Task<EmployeeSalaryMappingDto> CreateMappingAsync(EmployeeSalaryMappingDto dto);
        Task<bool> UpdateMappingAsync(Guid id, EmployeeSalaryMappingDto dto);
        Task<bool> DeleteMappingAsync(Guid id);
    }
}