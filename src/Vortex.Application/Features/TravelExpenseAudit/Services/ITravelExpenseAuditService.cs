using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.TravelExpenseAudit.DTOs;

namespace Vortex.Application.Features.TravelExpenseAudit.Services;

public interface ITravelExpenseAuditService
{
    Task<ExpenseVoucherSummaryKpisDto> GetSummaryKpisAsync(CancellationToken cancellationToken = default);

    Task<List<ExpenseVoucherAuditHeaderDto>> GetExpenseHeadersAsync(
        string? status = null,
        int? employeeId = null,
        CancellationToken cancellationToken = default);

    Task<ExpenseVoucherAuditHeaderDto?> GetExpenseHeaderByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<ExpenseVoucherAuditHeaderDto>> CreateExpenseVoucherAsync(
        CreateExpenseVoucherRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<ExpenseVoucherAuditHeaderDto>> AuthorizeExpenseVoucherAsync(
        int id,
        int authorizedById,
        string authorizedByName,
        decimal disbursedAmount,
        CancellationToken cancellationToken = default);

    Task<Result<ExpenseVoucherAuditDetailDto>> CreateVoucherDetailAsync(
        AddExpenseVoucherDetailRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<ExpenseVoucherAuditDetailDto>> AuditVoucherDetailAsync(
        int detailId,
        AuditExpenseVoucherDetailRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<ExpenseVoucherAuditHeaderDto>> FinalizeVerificationAsync(
        FinalizeExpenseVerificationRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<ExpenseDigitalAttachmentDto>> UploadAttachmentAsync(
        UploadDigitalAttachmentRequest request,
        CancellationToken cancellationToken = default);

    Task<List<ExpenseDigitalAttachmentDto>> GetAttachmentsByHeaderIdAsync(
        int headerId,
        CancellationToken cancellationToken = default);

    Task<Result<ExpenseConsolidatedBatchDto>> ConsolidateExpenseRequestsAsync(
        ConsolidateExpenseRequestsPayload payload,
        CancellationToken cancellationToken = default);

    Task<List<ExpenseConsolidatedBatchDto>> GetConsolidatedBatchesAsync(
        CancellationToken cancellationToken = default);

    Task<Result<ExtraordinaryExpenseAuthorizationDto>> CreateExtraordinaryExpenseAsync(
        CreateExtraordinaryExpenseRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<ExtraordinaryExpenseAuthorizationDto>> AuthorizeExtraordinaryExpenseAsync(
        int id,
        AuthorizeExtraordinaryExpenseRequest request,
        CancellationToken cancellationToken = default);

    Task<List<ExtraordinaryExpenseAuthorizationDto>> GetExtraordinaryExpensesAsync(
        string? approvalStatus = null,
        CancellationToken cancellationToken = default);
}
