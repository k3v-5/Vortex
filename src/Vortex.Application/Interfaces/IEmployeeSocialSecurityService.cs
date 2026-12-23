using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Application.Interfaces;

public interface IEmployeeSocialSecurityService
{
    Task<Result<EmployeeSocialSecurityProfileDto>> CreateProfileAsync(CreateEmployeeSocialSecurityProfileRequest request, CancellationToken cancellationToken = default);
    Task<Result<EmployeeSocialSecurityProfileDto>> UpdateProfileAsync(UpdateEmployeeSocialSecurityProfileRequest request, int companyId, CancellationToken cancellationToken = default);
    Task<Result<EmployeeSocialSecurityProfileDto>> GetProfileByIdAsync(int id, int companyId, CancellationToken cancellationToken = default);
    Task<Result<EmployeeSocialSecurityProfileDto>> GetProfileByEmployeeIdAsync(int employeeId, int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<EmployeeSocialSecurityProfileDto>>> GetProfilesAsync(int companyId, SocialSecurityEmployeeStatus? status = null, CancellationToken cancellationToken = default);

    Task<Result<SocialSecurityMovementDto>> CreateMovementAsync(CreateSocialSecurityMovementRequest request, CancellationToken cancellationToken = default);
    Task<Result<SocialSecurityMovementDto>> TransmitMovementIdseAsync(TransmitMovementIdseRequest request, int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<SocialSecurityMovementDto>>> GetMovementsAsync(int companyId, SocialSecurityMovementTransmissionStatus? status = null, CancellationToken cancellationToken = default);

    Task<Result<ImssMedicalDisabilityDto>> CreateDisabilityAsync(CreateImssMedicalDisabilityRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<ImssMedicalDisabilityDto>>> GetDisabilitiesAsync(int companyId, int? employeeId = null, CancellationToken cancellationToken = default);

    Task<Result<InfonavitLoanRetentionDto>> CreateInfonavitRetentionAsync(CreateInfonavitLoanRetentionRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<InfonavitLoanRetentionDto>>> GetInfonavitRetentionsAsync(int companyId, int? employeeId = null, CancellationToken cancellationToken = default);

    Task<Result<FonacotRetentionCreditDto>> CreateFonacotCreditAsync(CreateFonacotRetentionCreditRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<FonacotRetentionCreditDto>>> GetFonacotCreditsAsync(int companyId, int? employeeId = null, CancellationToken cancellationToken = default);

    Task<Result<SocialSecurityTaxReportDto>> GenerateTaxReportAsync(GenerateSocialSecurityTaxReportRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<SocialSecurityTaxReportDto>>> GetTaxReportsAsync(int companyId, int? fiscalYear = null, CancellationToken cancellationToken = default);

    Task<Result<SocialSecurityMetricsSummaryDto>> GetMetricsSummaryAsync(int companyId, CancellationToken cancellationToken = default);
}
