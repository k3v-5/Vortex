using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.Workforce.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Workforce.Services;

public interface IWorkforceService
{
    Task<Result<WorkforceDashboardKpisDto>> GetDashboardKpisAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<List<EmployeeMasterDto>>> GetEmployeesAsync(int companyId, string? workerType = null, string? status = null, string? searchTerm = null, CancellationToken cancellationToken = default);

    Task<Result<EmployeeMasterDto>> GetEmployeeByIdAsync(int companyId, int employeeId, CancellationToken cancellationToken = default);

    Task<Result<EmployeeMasterDto>> CreateEmployeeAsync(CreateEmployeeMasterRequest request, CancellationToken cancellationToken = default);

    Task<Result<EmployeeAddressDto>> UpdateEmployeeAddressAsync(UpdateEmployeeAddressRequest request, CancellationToken cancellationToken = default);

    Task<Result<EmployeeEmploymentRecordDto>> UpdateEmploymentRecordAsync(UpdateEmployeeEmploymentRecordRequest request, CancellationToken cancellationToken = default);

    Task<Result<EmployeeSocialSecurityDto>> UpdateSocialSecurityAsync(UpdateEmployeeSocialSecurityRequest request, CancellationToken cancellationToken = default);

    Task<Result<EmployeeDriverLicenseDto>> CreateDriverLicenseAsync(RegisterDriverLicenseRequest request, CancellationToken cancellationToken = default);

    Task<Result<EmployeeBankAccountDto>> CreateBankAccountAsync(RegisterEmployeeBankAccountRequest request, CancellationToken cancellationToken = default);

    Task<Result<List<StaffRequisitionDto>>> GetStaffRequisitionsAsync(int companyId, string? status = null, CancellationToken cancellationToken = default);

    Task<Result<StaffRequisitionDto>> GetStaffRequisitionByIdAsync(int companyId, int requisitionId, CancellationToken cancellationToken = default);

    Task<Result<StaffRequisitionDto>> CreateStaffRequisitionAsync(CreateStaffRequisitionRequest request, CancellationToken cancellationToken = default);

    Task<Result<StaffRequisitionDto>> ApproveStaffRequisitionAsync(ApproveStaffRequisitionRequest request, CancellationToken cancellationToken = default);

    Task<Result<StaffRequisitionCandidateDto>> CreateCandidateAsync(RegisterCandidateRequest request, CancellationToken cancellationToken = default);

    Task<Result<EmployeeMasterDto>> HireCandidateAsync(HireCandidateRequest request, CancellationToken cancellationToken = default);

    Task<Result<List<ImssConfrontaReportItemDto>>> GetImssConfrontaReportAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<List<EmployeeKardexMovementDto>>> GetEmployeeKardexHistoryAsync(int companyId, int employeeId, CancellationToken cancellationToken = default);

    Task<Result<bool>> TerminateEmployeeAsync(int companyId, int employeeId, string reason, DateTime terminationDate, string authorizedBy, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ExternalWorkerLegacyDto>>> ListExternalWorkersLegacyAsync(int companyId, string? filtro = null, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.ExternalWorkerLegacyDto>> GetExternalWorkerLegacyByIdAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.ExternalWorkerLegacyDto>> SaveExternalWorkerLegacyAsync(int companyId, Vortex.Application.Dtos.SaveExternalWorkerLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteExternalWorkerLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

    Task<Result<Vortex.Application.Dtos.EmployeeExtendedLegacyProfileDto>> GetEmployeeExtendedProfileLegacyAsync(int companyId, int employeeId, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.EmployeeExtendedLegacyProfileDto>> SaveEmployeeExtendedProfileLegacyAsync(Vortex.Application.Dtos.SaveEmployeeExtendedLegacyProfileRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteEmployeeWithTripGuardLegacyAsync(int companyId, int employeeId, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> ChangeEmployeeStatusLegacyAsync(Vortex.Application.Dtos.EmployeeStatusChangeLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<EmployeeBankAccountDto>> SaveEmployeeBankAccountStrictLegacyAsync(Vortex.Application.Dtos.SaveEmployeeBankAccountStrictRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.EmployeePhoneContactLegacyDto>>> ListEmployeePhonesLegacyAsync(int companyId, int employeeId, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.EmployeePhoneContactLegacyDto>> AddEmployeePhoneLegacyAsync(Vortex.Application.Dtos.SaveEmployeePhoneContactRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteEmployeePhoneLegacyAsync(int companyId, int phoneId, string user, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.EmployeeAccountingAccountLinkDto>>> ListEmployeeAccountingAccountsLegacyAsync(int companyId, int employeeId, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.EmployeeAccountingAccountLinkDto>> AddEmployeeAccountingAccountLegacyAsync(Vortex.Application.Dtos.SaveEmployeeAccountingAccountLinkRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteEmployeeAccountingAccountLegacyAsync(int companyId, int linkId, string user, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.EmployeeInfonavitScheduleLegacyDto>>> ListEmployeeInfonavitSchedulesLegacyAsync(int companyId, int employeeId, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.EmployeeInfonavitScheduleLegacyDto>> CalculateAndAddInfonavitScheduleLegacyAsync(Vortex.Application.Dtos.AddEmployeeInfonavitScheduleRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.EmployeeDocumentAttachmentLegacyDto>>> ListEmployeeAttachmentsLegacyAsync(int companyId, int employeeId, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.EmployeeDocumentAttachmentLegacyDto>> AddEmployeeAttachmentLegacyAsync(Vortex.Application.Dtos.SaveEmployeeDocumentAttachmentRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteEmployeeAttachmentLegacyAsync(int companyId, int attachmentId, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> ClearEmployeeMediaAssetLegacyAsync(int companyId, int employeeId, string assetKind, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.WorkerTerminationRequestRowLegacyDto>>> ListWorkerTerminationRequestsLegacyAsync(int companyId, string? statusFilter = null, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.WorkerTerminationBatchActionResultLegacyDto>> AuthorizeWorkerTerminationRequestsLegacyAsync(Vortex.Application.Dtos.BatchWorkerTerminationRequestLegacyDto request, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.WorkerTerminationBatchActionResultLegacyDto>> RejectWorkerTerminationRequestsLegacyAsync(Vortex.Application.Dtos.BatchWorkerTerminationRequestLegacyDto request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteWorkerTerminationRequestLegacyAsync(Vortex.Application.Dtos.DeleteSingleWorkerTerminationRequestLegacyDto request, CancellationToken cancellationToken = default);
}
