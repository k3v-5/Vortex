using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Application.Interfaces;

public interface IPodControlService
{
    Task<Result<PodTripMasterDto>> CreatePodDossierAsync(CreatePodTripMasterRequest request, CancellationToken cancellationToken = default);
    Task<Result<PodTripMasterDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<PodTripMasterDto>> GetByFolioAsync(string folio, CancellationToken cancellationToken = default);
    Task<Result<PodTripMasterDto>> GetByAssignmentOrderFolioAsync(string assignmentOrderFolio, CancellationToken cancellationToken = default);
    Task<PagedResult<PodTripMasterDto>> GetDossiersPagedAsync(int pageNumber = 1, int pageSize = 20, PodAuditStatus? status = null, int? customerId = null, CancellationToken cancellationToken = default);
    Task<Result<PodDocumentFileDto>> UploadDocumentAsync(UploadPodDocumentFileRequest request, CancellationToken cancellationToken = default);
    Task<Result<PodDocumentFileDto>> AuditDocumentAsync(AuditPodDocumentFileRequest request, CancellationToken cancellationToken = default);
    Task<Result<PodDeliveryDiscrepancyDto>> CreateDiscrepancyAsync(RegisterPodDiscrepancyRequest request, CancellationToken cancellationToken = default);
    Task<Result<PodDeliveryDiscrepancyDto>> ResolveDiscrepancyAsync(ResolvePodDiscrepancyRequest request, CancellationToken cancellationToken = default);
    Task<Result<PodTripMasterDto>> LiberateForBillingAsync(LiberatePodForBillingRequest request, CancellationToken cancellationToken = default);
    Task<Result<PodDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken cancellationToken = default);
}
