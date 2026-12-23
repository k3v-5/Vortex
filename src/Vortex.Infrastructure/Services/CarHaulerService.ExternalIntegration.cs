using Microsoft.EntityFrameworkCore;
using Vortex.Application.Common.Integrations;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CarHaulerService
{
    public async Task<Result<EdiOutboundDispatchResult>> DispatchExternalEdiBatchAsync(
        EdiOutboundDispatchRequest request,
        string actor = "SYSTEM",
        CancellationToken cancellationToken = default)
    {
        if (_ediClient is null)
            return Result<EdiOutboundDispatchResult>.Failure(
                "El cliente de integración EDI no está registrado.",
                "INTEGRATION_NOT_CONFIGURED");

        var dispatchRes = await _ediClient.DispatchOutboundAsync(request, cancellationToken);
        if (!dispatchRes.IsSuccess)
            return dispatchRes;

        var existing = await _context.ExternalEdiOrderLegacyRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.CompanyId == request.CompanyId && e.EdiReference == dispatchRes.Value.BatchId && !e.IsDeleted, cancellationToken);

        if (existing is null)
        {
            _context.ExternalEdiOrderLegacyRecords.Add(new ExternalEdiOrderLegacyRecord
            {
                CompanyId = request.CompanyId,
                EdiReference = dispatchRes.Value.BatchId,
                ClientName = request.TradingPartnerCode,
                ReceivedAtUtc = dispatchRes.Value.DispatchedAtUtc,
                Status = dispatchRes.Value.Status,
                MerchandiseSummary = $"{dispatchRes.Value.TransactionSet} (OUTBOUND) x{request.VinsOrItems.Count}",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim()
            });
            await _context.SaveChangesAsync(cancellationToken);
        }

        return dispatchRes;
    }

    public Task<Result<EdiInboundParseResult>> ParseExternalEdiInboundAsync(
        EdiInboundParseRequest request,
        CancellationToken cancellationToken = default)
    {
        if (_ediClient is null)
            return Task.FromResult(Result<EdiInboundParseResult>.Failure(
                "El cliente de integración EDI no está registrado.",
                "INTEGRATION_NOT_CONFIGURED"));

        return _ediClient.ParseInboundAsync(request, cancellationToken);
    }

    public Task<Result<EdiBatchStatusDto>> GetExternalEdiBatchStatusAsync(
        int companyId,
        string batchId,
        string? provider = null,
        CancellationToken cancellationToken = default)
    {
        if (_ediClient is null)
            return Task.FromResult(Result<EdiBatchStatusDto>.Failure(
                "El cliente de integración EDI no está registrado.",
                "INTEGRATION_NOT_CONFIGURED"));

        return _ediClient.GetBatchStatusAsync(companyId, batchId, provider, cancellationToken);
    }
}
