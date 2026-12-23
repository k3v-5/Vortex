using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces;

public interface IFirstMilePickupService
{
    Task<Result<FirstMilePickupDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default);
    Task<PagedResult<FirstMilePickupOrderDto>> GetPickupOrdersAsync(int companyId, string? status, string? search, int pageNumber, int pageSize, CancellationToken ct = default);
    Task<Result<FirstMilePickupOrderDto>> GetPickupOrderByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<FirstMilePickupOrderDto>> CreatePickupOrderAsync(CreateFirstMilePickupOrderDto dto, CancellationToken ct = default);
    Task<Result<FirstMilePickupOrderDto>> ScanPackageAtPickupAsync(int packageId, int companyId, string scannedByUser, CancellationToken ct = default);
    Task<Result<FirstMilePickupOrderDto>> CompletePickupOrderAsync(CompletePickupOrderDto dto, int companyId, CancellationToken ct = default);
    Task<Result<FirstMilePickupOrderDto>> CancelPickupOrderAsync(int id, int companyId, string cancelledByUser, string reason, CancellationToken ct = default);
    Task<PagedResult<CrossDockHubConsolidationDto>> GetCrossDockManifestsAsync(int companyId, string? status, int pageNumber, int pageSize, CancellationToken ct = default);
    Task<Result<CrossDockHubConsolidationDto>> CreateCrossDockManifestAsync(CreateCrossDockHubConsolidationDto dto, CancellationToken ct = default);
    Task<Result<CrossDockHubConsolidationDto>> UpdateCrossDockStatusAsync(UpdateCrossDockStatusDto dto, int companyId, CancellationToken ct = default);
    Task<Result<PickupDeliveryIncidentRecordDto>> ReportIncidentAsync(ReportPickupIncidentDto dto, int companyId, CancellationToken ct = default);
    Task<PagedResult<PickupZoneTariffAgreementDto>> GetTariffAgreementsAsync(int companyId, string? search, int pageNumber, int pageSize, CancellationToken ct = default);
    Task<Result<PickupZoneTariffAgreementDto>> CreateTariffAgreementAsync(CreatePickupZoneTariffAgreementDto dto, CancellationToken ct = default);
}
