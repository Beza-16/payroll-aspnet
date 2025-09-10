using PayrollSystem.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace payroll.web.Services
{
    public interface IDeductionService
    {
        Task<IEnumerable<DeductionDto>> GetDeductionsAsync();
        Task<DeductionDto> GetDeductionAsync(Guid id);
        Task<DeductionDto> CreateDeductionAsync(DeductionDto dto);
        Task<bool> UpdateDeductionAsync(Guid id, DeductionDto dto);
        Task<bool> DeleteDeductionAsync(Guid id);
        Task<DeductionDto> CreateAttendanceBasedDeductionAsync(
            Guid employeeId, Guid periodId, Guid deductionTypeId, decimal hourlyRate,
            DateTime date, decimal lateMinutes = 0, decimal hoursMissed = 0);
    }
}