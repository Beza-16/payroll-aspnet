// using System;
// using System.Collections.Generic;
// using System.Threading;
// using System.Threading.Tasks;
// using PayrollSystem.DTOs;

// namespace payroll.web.Services
// {
//     public interface IPayrollGenerationService
//     {
//         Task<Dictionary<Guid, PayrollResult>> GeneratePayrollAsync(Guid periodId, CancellationToken cancellationToken = default);
//         Task<PayrollConfig> GetConfigAsync(CancellationToken cancellationToken = default);
//         Task UpdateConfigAsync(PayrollConfig config, CancellationToken cancellationToken = default);
//     }
// }