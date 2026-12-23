using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.AdvancedFreightOrders.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.AdvancedFreightOrders.Services;

public interface IAdvancedFreightOrderService
{
    Task<Result<AdvancedFreightOrdersKpiDto>> GetKpisAsync(int? companyId = null, CancellationToken ct = default);

    Task<Result<List<EdiTransactionBatchDto>>> GetEdiBatchesAsync(
        int? companyId = null,
        EdiTransactionType? transactionType = null,
        EdiBatchStatus? status = null,
        CancellationToken ct = default);

    Task<Result<EdiTransactionBatchDto>> UploadEdiBatchAsync(
        UploadEdiBatchRequest request,
        int companyId,
        string user,
        CancellationToken ct = default);

    Task<Result<List<EdiTransactionErrorDto>>> GetEdiErrorsAsync(
        int? batchId = null,
        bool? isResolved = null,
        int? companyId = null,
        CancellationToken ct = default);

    Task<Result<EdiTransactionErrorDto>> ResolveEdiErrorAsync(
        int errorId,
        ResolveEdiErrorRequest request,
        int companyId,
        CancellationToken ct = default);

    Task<Result<List<FreightOrderPlanHeaderDto>>> GetFreightOrderPlansAsync(
        int? companyId = null,
        FreightOrderPlanStatus? status = null,
        CancellationToken ct = default);

    Task<Result<FreightOrderPlanHeaderDto>> CreateFreightOrderPlanAsync(
        CreateFreightOrderPlanRequest request,
        int companyId,
        string user,
        CancellationToken ct = default);

    Task<Result<FreightOrderPlanHeaderDto>> ProcessFreightOrderPlanAsync(
        ExecuteFreightOrderPlanRequest request,
        int companyId,
        CancellationToken ct = default);

    Task<Result<List<FreightOrderAdditionalChargeRequestDto>>> GetAdditionalChargeRequestsAsync(
        int? companyId = null,
        AdditionalChargeStatus? status = null,
        CancellationToken ct = default);

    Task<Result<FreightOrderAdditionalChargeRequestDto>> CreateAdditionalChargeRequestAsync(
        CreateAdditionalChargeRequest request,
        int companyId,
        string user,
        CancellationToken ct = default);

    Task<Result<FreightOrderAdditionalChargeRequestDto>> EvaluateAdditionalChargeAsync(
        int id,
        EvaluateAdditionalChargeDecisionRequest request,
        int companyId,
        CancellationToken ct = default);

    Task<Result<List<FreightOrderDispatchAuditItemDto>>> GetDispatchAuditItemsAsync(
        int? companyId = null,
        string? category = null,
        bool? isRegularized = null,
        CancellationToken ct = default);

    Task<Result<FreightOrderDispatchAuditItemDto>> CreateDispatchAuditItemAsync(
        RegisterDispatchAuditItemRequest request,
        int companyId,
        string user,
        CancellationToken ct = default);

    Task<Result<FreightOrderDispatchAuditItemDto>> RegularizeDispatchAuditItemAsync(
        int id,
        RegularizeDispatchAuditItemRequest request,
        int companyId,
        CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.ImportFreightPreOrdersLegacyResult>> ImportFreightPreOrdersLayoutLegacyAsync(
        int companyId,
        Vortex.Application.Dtos.ImportFreightPreOrdersLegacyRequest request,
        string user,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.FreightPreOrderLegacyDto>>> ListFreightPreOrdersLegacyAsync(
        int companyId,
        Vortex.Application.Dtos.SearchFreightPreOrdersLegacyRequest filter,
        CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.FreightPreOrderLegacyDto>> UpdateFreightPreOrderLegacyAsync(
        int companyId,
        int id,
        Vortex.Application.Dtos.UpdateFreightPreOrderLegacyRequest request,
        string user,
        CancellationToken ct = default);

    Task<Result<string>> DeleteFreightPreOrderLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default);
}
