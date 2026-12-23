using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces;

public partial interface IMobileTelephonyService
{

    Task<Result<IEnumerable<MobileTelephonyDeviceDto>>> GetDevicesAsync(string? status = null, string? deviceType = null, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyDeviceDto>> GetDeviceByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyDeviceDto>> CreateDeviceAsync(CreateMobileTelephonyDeviceDto dto, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyDeviceDto>> UpdateDeviceAsync(int id, UpdateMobileTelephonyDeviceDto dto, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteDeviceAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IEnumerable<MobileTelephonySimChipDto>>> GetChipsAsync(string? status = null, string? carrier = null, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonySimChipDto>> GetChipByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonySimChipDto>> CreateChipAsync(CreateMobileTelephonySimChipDto dto, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonySimChipDto>> UpdateChipAsync(int id, UpdateMobileTelephonySimChipDto dto, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteChipAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IEnumerable<MobileTelephonyDataPlanDto>>> GetPlansAsync(string? status = null, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyDataPlanDto>> CreatePlanAsync(CreateMobileTelephonyDataPlanDto dto, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyDataPlanDto>> UpdatePlanAsync(int id, UpdateMobileTelephonyDataPlanDto dto, CancellationToken cancellationToken = default);

    Task<Result<IEnumerable<MobileTelephonyCorporateAccountDto>>> GetAccountsAsync(CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyCorporateAccountDto>> CreateAccountAsync(CreateMobileTelephonyCorporateAccountDto dto, CancellationToken cancellationToken = default);

    Task<Result<IEnumerable<MobileTelephonyAssignmentDto>>> GetAssignmentsAsync(string? status = null, int? employeeId = null, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyAssignmentDto>> GetAssignmentByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyAssignmentDto>> CreateAssignmentAsync(CreateMobileTelephonyAssignmentDto dto, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyAssignmentDto>> ProcessReturnAsync(int id, ProcessAssignmentReturnDto dto, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyAssignmentDto>> ReportLossOrDamageAsync(int id, ReportLossOrDamageDto dto, CancellationToken cancellationToken = default);

    Task<Result<IEnumerable<MobileTelephonyAccessoryDto>>> GetAccessoriesAsync(string? status = null, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyAccessoryDto>> CreateAccessoryAsync(CreateMobileTelephonyAccessoryDto dto, CancellationToken cancellationToken = default);

    Task<Result<MobileTelephonyDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<MobileTelephonyAccessoryDto>>> GetAccessoriesLegacyAsync(int companyId, string? status = null, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyAccessoryDto>> GetAccessoryByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyAccessoryDto>> SaveAccessoryLegacyAsync(SaveMobileTelephonyAccessoryLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteAccessoryLegacyAsync(int companyId, int id, string? user = null, CancellationToken cancellationToken = default);

    Task<Result<MobileTelephonyAssignmentDto>> GetAssignmentByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyAssignmentDto>> SaveAssignmentLegacyAsync(SaveMobileTelephonyAssignmentLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DetachDeviceFromAssignmentLegacyAsync(int companyId, int assignmentId, string? user = null, CancellationToken cancellationToken = default);
    Task<Result<string>> DetachChipFromAssignmentLegacyAsync(int companyId, int assignmentId, string? user = null, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteAssignmentLegacyAsync(int companyId, int assignmentId, string? user = null, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<MobileTelephonyAssignmentAccessoryDto>>> GetAssignmentAccessoriesLegacyAsync(int companyId, int assignmentId, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyAssignmentAccessoryDto>> AddAccessoryToAssignmentLegacyAsync(AddAssignmentAccessoryLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> RemoveAccessoryFromAssignmentLegacyAsync(int companyId, int assignmentId, int linkId, string? user = null, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<MobileTelephonyAssignmentDocumentDto>>> GetAssignmentDocumentsLegacyAsync(int companyId, int assignmentId, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyAssignmentDocumentDto>> UploadAssignmentDocumentLegacyAsync(UploadAssignmentDocumentLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyAssignmentDocumentDownloadDto>> DownloadAssignmentDocumentLegacyAsync(int companyId, int assignmentId, int documentId, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteAssignmentDocumentLegacyAsync(int companyId, int assignmentId, int documentId, string? user = null, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<MobileTelephonyCarrierDto>>> GetCarrierCompaniesLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyCarrierDto>> SaveCarrierCompanyLegacyAsync(SaveMobileTelephonyCarrierLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonySimChipDto>> GetChipByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonySimChipDto>> SaveSimChipLegacyAsync(SaveMobileTelephonySimChipLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteSimChipLegacyAsync(int companyId, int id, string? user = null, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyCorporateAccountDto>> GetCorporateAccountByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyCorporateAccountDto>> SaveCorporateAccountLegacyAsync(SaveMobileTelephonyCorporateAccountLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteCorporateAccountLegacyAsync(int companyId, int id, string? user = null, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyDeviceDto>> GetDeviceByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyDeviceDto>> SaveDeviceLegacyAsync(SaveMobileTelephonyDeviceLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteDeviceLegacyAsync(int companyId, int id, string? user = null, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyDataPlanDto>> GetDataPlanByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<MobileTelephonyDataPlanDto>> SaveDataPlanLegacyAsync(SaveMobileTelephonyDataPlanLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteDataPlanLegacyAsync(int companyId, int id, string? user = null, CancellationToken cancellationToken = default);

    // Wave 2 (L1149 brwReporteTelefonia.aspx)
    Task<Result<TelephonyReportWave02Dto>> QueryTelephonyReportWave02Async(int companyId, string? employeeSearch = null, string? phoneNumber = null, string? accountNumber = null, bool? parentAccountOnly = null, string? status = null, CancellationToken cancellationToken = default);
}
