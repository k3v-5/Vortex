using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.WarehousePartsRequisition.Dtos;

namespace Vortex.Application.Features.WarehousePartsRequisition;

public interface IWarehousePartsRequisitionService
{
    Task<IReadOnlyList<WarehouseLocationDto>> GetWarehouseLocationsAsync(int companyId, CancellationToken ct = default);
    Task<WarehouseLocationDto> CreateWarehouseLocationAsync(int companyId, CreateWarehouseLocationRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<WarehousePartItemDto>> GetPartItemsAsync(int companyId, int? warehouseId = null, string? search = null, CancellationToken ct = default);
    Task<WarehousePartItemDto> CreatePartItemAsync(int companyId, CreatePartItemRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<WarehouseRequisitionDto>> GetRequisitionsAsync(int companyId, int? warehouseId = null, string? status = null, CancellationToken ct = default);
    Task<WarehouseRequisitionDto> CreateRequisitionAsync(int companyId, CreateWarehouseRequisitionRequest request, CancellationToken ct = default);
    Task<WarehouseRequisitionDto> ApproveRequisitionAsync(int companyId, int requisitionId, string authorizedBy, CancellationToken ct = default);
    Task<IReadOnlyList<WarehouseStockMovementDto>> GetStockMovementsAsync(int companyId, int? warehouseId = null, CancellationToken ct = default);
    Task<WarehouseStockMovementDto> RegisterStockMovementAsync(int companyId, RegisterStockMovementRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<WarehouseMaterialRecoveryDto>> GetMaterialRecoveriesAsync(int companyId, int? warehouseId = null, CancellationToken ct = default);
    Task<WarehouseMaterialRecoveryDto> RegisterMaterialRecoveryAsync(int companyId, RegisterMaterialRecoveryRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<WarehouseInterTransferDto>> GetInterTransfersAsync(int companyId, CancellationToken ct = default);
    Task<WarehouseInterTransferDto> CreateInterTransferAsync(int companyId, CreateInterTransferRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<WarehouseConsignmentReconciliationDto>> GetConsignmentReconciliationsAsync(int companyId, CancellationToken ct = default);
    Task<WarehouseConsignmentReconciliationDto> CreateConsignmentReconciliationAsync(int companyId, CreateConsignmentReconciliationRequest request, CancellationToken ct = default);
    Task<WarehousePartsKpiSummaryDto> GetKpiSummaryAsync(int companyId, CancellationToken ct = default);
    Task EnsureSeedDataAsync(int companyId, CancellationToken ct = default);

    Task<Vortex.Common.Results.Result<IReadOnlyList<Vortex.Application.Dtos.WorkshopPartRecoveryRequisitionLegacyDto>>> ListRecoveryRequisitionsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.WorkshopPartRecoveryRequisitionLegacyDto>> GetRecoveryRequisitionLegacyByIdAsync(int companyId, int requisitionId, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.WorkshopPartRecoveryRequisitionLegacyDto>> CreateRecoveryRequisitionLegacyAsync(Vortex.Application.Dtos.CreateWorkshopPartRecoveryRequisitionRequest request, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.WorkshopPartRecoveryRequisitionLegacyDto>> AuthorizeRecoveryRequisitionLegacyAsync(int companyId, int requisitionId, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.WorkshopPartRecoveryEntryLegacyDto>> SaveRecoveryEntryLegacyAsync(Vortex.Application.Dtos.SaveWorkshopPartRecoveryEntryRequest request, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> DeleteRecoveryEntryLegacyAsync(int companyId, int entryId, string user, CancellationToken ct = default);

    Task<Vortex.Common.Results.Result<IReadOnlyList<Vortex.Application.Dtos.WarehouseExpressIssueLegacyDto>>> ListExpressIssuesLegacyAsync(int companyId, int? warehouseId = null, bool pendingConfirmationOnly = false, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.WarehouseExpressIssueResultDto>> IssueExpressPartLegacyAsync(int companyId, Vortex.Application.Dtos.IssueExpressPartLegacyRequest request, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.ConfirmExpressIssuesResultDto>> ConfirmExpressIssuesLegacyAsync(int companyId, Vortex.Application.Dtos.ConfirmExpressIssuesLegacyRequest request, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> RegisterExpressAuthCodeLegacyAsync(int companyId, Vortex.Application.Dtos.RegisterExpressAuthCodeLegacyRequest request, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> CancelExpressIssueLegacyAsync(int companyId, int issueId, string user, CancellationToken ct = default);

    Task<Vortex.Common.Results.Result<IReadOnlyList<Vortex.Application.Dtos.WarehouseSupplyRequestLegacyDto>>> ListSupplyRequestsLegacyAsync(int companyId, string? status = null, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.WarehouseSupplyRequestLegacyDto>> GetSupplyRequestLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.SaveWarehouseSupplyRequestLegacyResultDto>> SaveSupplyRequestLegacyAsync(Vortex.Application.Dtos.SaveWarehouseSupplyRequestLegacyRequest request, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.AddWarehouseSupplyRequestDetailLegacyResultDto>> AddSupplyRequestDetailLegacyAsync(Vortex.Application.Dtos.AddWarehouseSupplyRequestDetailLegacyRequest request, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> CancelSupplyRequestDetailLegacyAsync(int companyId, int detailId, string? comments, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> CancelSupplyRequestLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
}
