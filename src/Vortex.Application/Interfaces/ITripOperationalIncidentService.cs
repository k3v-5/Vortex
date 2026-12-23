using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface ITripOperationalIncidentService
{
    Task<Result<TripIncidentsDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken ct = default);

    Task<Result<IReadOnlyList<TripOperationalIncidentDto>>> GetIncidentsAsync(
        string? status = null,
        string? severity = null,
        int? customerId = null,
        CancellationToken ct = default);

    Task<Result<TripOperationalIncidentDto>> GetIncidentByIdAsync(int id, CancellationToken ct = default);
    Task<Result<TripOperationalIncidentDto>> CreateIncidentAsync(CreateTripOperationalIncidentDto dto, CancellationToken ct = default);
    Task<Result<TripOperationalIncidentDto>> UpdateIncidentStatusAsync(UpdateTripOperationalIncidentStatusDto dto, CancellationToken ct = default);
    Task<Result<TripOperationalIncidentDto>> ResolveIncidentAsync(ResolveTripOperationalIncidentDto dto, CancellationToken ct = default);

    Task<Result<IReadOnlyList<CustomerIncidentNotificationDto>>> GetCustomerNotificationsAsync(
        int? incidentId = null,
        int? customerId = null,
        CancellationToken ct = default);

    Task<Result<CustomerIncidentNotificationDto>> SendCustomerNotificationAsync(CreateCustomerIncidentNotificationDto dto, CancellationToken ct = default);
    Task<Result<CustomerIncidentNotificationDto>> AcknowledgeCustomerNotificationAsync(AcknowledgeCustomerNotificationDto dto, CancellationToken ct = default);

    Task<Result<IReadOnlyList<CustomerSlaIncidentDto>>> GetCustomerSlasAsync(int? customerId = null, CancellationToken ct = default);
    Task<Result<CustomerSlaIncidentDto>> CreateCustomerSlaAsync(CreateCustomerSlaIncidentDto dto, CancellationToken ct = default);
    Task<Result<decimal>> CalculateIncidentPenaltyAsync(int incidentId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TripIncidentTypeCatalogDto>>> GetIncidentTypesCatalogAsync(CancellationToken ct = default);
    Task<Result<TripIncidentTypeCatalogDto>> CreateIncidentTypeCatalogAsync(CreateTripIncidentTypeCatalogDto dto, CancellationToken ct = default);

    Task<Result<LegacyIncidentCatalogBundleDto>> GetLegacyIncidentCatalogsAsync(int companyId, CancellationToken ct = default);
    Task<Result<IncidentBitacoraInfoDto>> GetBitacoraSummaryForIncidentAsync(int companyId, int assignmentOrderId, bool takeMonitorFollowUp, string user, CancellationToken ct = default);
    Task<Result<LegacyTripIncidentDetailDto>> GetLegacyIncidentByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<LegacyTripIncidentDetailDto>> SaveLegacyIncidentAsync(int companyId, SaveLegacyTripIncidentRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteLegacyIncidentAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<IncidentDocumentAttachmentDto>>> GetLegacyIncidentAttachmentsAsync(int companyId, int incidentId, CancellationToken ct = default);
    Task<Result<IncidentDocumentAttachmentDto>> UploadLegacyIncidentAttachmentAsync(int companyId, int incidentId, UploadIncidentDocumentAttachmentRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteLegacyIncidentAttachmentAsync(int companyId, int incidentId, int attachmentId, string user, CancellationToken ct = default);
    Task<Result<IncidentClosingCommentDto>> GetIncidentClosingCommentsAsync(int companyId, int incidentId, CancellationToken ct = default);
    Task<Result<IncidentClosingCommentDto>> SaveIncidentClosingCommentsAsync(int companyId, int incidentId, SaveIncidentClosingCommentRequest request, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<ClientIncidentTypeLegacyDto>>> GetClientIncidentTypesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ClientIncidentReportLegacyDto>>> ListClientIncidentReportsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<ClientIncidentReportLegacyDto>> GetClientIncidentReportByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<ClientIncidentReportLegacyDto>> SaveClientIncidentReportLegacyAsync(int companyId, SaveClientIncidentReportLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteClientIncidentReportLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TrafficIncidentTypeLegacyDto>>> ListTrafficIncidentTypesLegacyAsync(int companyId, string? search = null, CancellationToken ct = default);
    Task<Result<TrafficIncidentTypeLegacyDto>> GetTrafficIncidentTypeByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<TrafficIncidentTypeLegacyDto>> SaveTrafficIncidentTypeLegacyAsync(int companyId, SaveTrafficIncidentTypeLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteTrafficIncidentTypeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<ClientIncidentTypeLegacyCatalogDto>>> ListClientIncidentTypesLegacyCatalogAsync(int companyId, string? filtro = null, CancellationToken ct = default);
    Task<Result<ClientIncidentTypeLegacyCatalogDto>> GetClientIncidentTypeLegacyCatalogByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<ClientIncidentTypeLegacyCatalogDto>> SaveClientIncidentTypeLegacyCatalogAsync(int companyId, SaveClientIncidentTypeLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteClientIncidentTypeLegacyCatalogAsync(int companyId, int id, string user, CancellationToken ct = default);
}
