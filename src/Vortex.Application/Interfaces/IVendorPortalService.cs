using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Policies;

namespace Vortex.Application.Interfaces;

public interface IVendorPortalService
{
    Task<Result<VendorPortalAccountDto>> CreateAccountAsync(CreateVendorPortalAccountRequest request, CancellationToken ct = default);
    Task<Result<VendorComplianceDocumentDto>> UploadComplianceDocumentAsync(UploadComplianceDocumentRequest request, CancellationToken ct = default);
    Task<Result<VendorComplianceDocumentDto>> VerifyComplianceDocumentAsync(VerifyComplianceDocumentRequest request, CancellationToken ct = default);
    Task<Result<VendorComplianceResult>> CheckVendorComplianceStatusAsync(int companyId, int vendorId, CancellationToken ct = default);
    Task<Result<DockAppointmentDto>> ScheduleDockAppointmentAsync(ScheduleDockAppointmentRequest request, CancellationToken ct = default);
    Task<Result<DockAppointmentDto>> CheckInDockAppointmentAsync(CheckInDockAppointmentRequest request, CancellationToken ct = default);
    Task<Result<VendorPreInvoiceSubmissionDto>> SubmitPreInvoiceAsync(SubmitPreInvoiceRequest request, CancellationToken ct = default);
    Task<Result<VendorPreInvoiceSubmissionDto>> AuthorizePreInvoiceAsync(int submissionId, string authorizedBy, CancellationToken ct = default);
    Task<Result<VendorSubmissionObservationDto>> CreateObservationAsync(AddSubmissionObservationRequest request, CancellationToken ct = default);
    Task<Result<VendorPortalDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<DockAppointmentDto>>> GetDockAppointmentsAsync(int companyId, int? vendorId = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<VendorPreInvoiceSubmissionDto>>> GetPreInvoicesAsync(int companyId, int? vendorId = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<VendorPortalLegacyAccountItemDto>>> ListLegacyAccountsAsync(int companyId, string? search = null, CancellationToken ct = default);
    Task<Result<VendorPortalLegacyAccountItemDto>> GetLegacyAccountByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<VendorPortalLegacyAccountItemDto>> SaveLegacyAccountAsync(int companyId, SaveVendorPortalLegacyAccountRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteLegacyAccountAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.LegacyVendorComplianceDocumentDto>> SaveLegacyComplianceDocumentAsync(Vortex.Application.Dtos.LegacyVendorComplianceDocumentSaveRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteLegacyComplianceDocumentAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyVendorComplianceDocumentDto>> GetLegacyComplianceDocumentByIdAsync(int companyId, int id, CancellationToken ct = default);

    Task<Result<SubmitVendorPreInvoiceLegacyResult>> SubmitPreInvoiceLegacyAsync(int companyId, SubmitPreInvoiceRequest request, CancellationToken ct = default);
    Task<Result<VendorPreInvoiceSubmissionDto>> AuthorizePreInvoiceLegacyAsync(int companyId, int submissionId, string authorizedBy, CancellationToken ct = default);
    Task<Result<VendorSubmissionObservationDto>> CreateObservationLegacyAsync(int companyId, AddSubmissionObservationRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.VendorEvidenceTypeLegacyDto>>> ListEvidenceTypesLegacyAsync(int companyId, string? filtro = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VendorEvidenceTypeLegacyDto>> GetEvidenceTypeLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VendorEvidenceTypeLegacyDto>> SaveEvidenceTypeLegacyAsync(int companyId, Vortex.Application.Dtos.SaveVendorEvidenceTypeLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteEvidenceTypeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    // Sub-lot D-01.184: L986 brwprefacturasproveedor.aspx
    Task<Result<IReadOnlyList<VendorPortalPreInvoiceBrowseItemLegacyDto>>> QueryVendorPortalPreInvoicesBrowseLegacyAsync(int companyId, int? vendorId = null, string? vendorName = null, string? folio = null, string? uuid = null, string? serie = null, string? status = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<VendorPortalPreInvoiceBrowseItemLegacyDto>> ReviewVendorPreInvoiceLegacyAsync(ReviewVendorPreInvoiceLegacyRequest request, CancellationToken ct = default);
}
