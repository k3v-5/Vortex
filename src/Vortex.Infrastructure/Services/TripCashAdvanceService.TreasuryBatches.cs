using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TripCashAdvanceService
{
    public async Task<Result<TreasuryDisbursementBatchDto>> GenerateTreasuryBatchAsync(
        GenerateTreasuryLayoutBatchRequest request,
        CancellationToken cancellationToken = default)
    {
        var validator = new GenerateTreasuryLayoutBatchRequestValidator();
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<TreasuryDisbursementBatchDto>.Failure(validation.Errors[0].ErrorMessage);
        }

        var advances = await _dbContext.TripCashAdvanceDisbursements
            .Where(x => x.CompanyId == request.CompanyId && request.AdvanceIds.Contains(x.Id))
            .ToListAsync(cancellationToken);

        if (!advances.Any())
            return Result<TreasuryDisbursementBatchDto>.Failure("No se encontraron anticipos válidos para los IDs especificados.");

        var unauthorized = advances.Where(x => x.Status != "AUTORIZADO").ToList();
        if (unauthorized.Any())
        {
            return Result<TreasuryDisbursementBatchDto>.Failure($"Existen {unauthorized.Count} anticipos que no están en estatus AUTORIZADO.");
        }

        var policy = _tenantPolicyProvider.GetPolicy<ITripCashAdvanceDisbursementPolicy>(request.CompanyId);

        var batch = new TreasuryDisbursementBatch
        {
            CompanyId = request.CompanyId,
            BatchFolio = $"BATCH-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(100, 999)}",
            BankCode = request.BankCode,
            OriginAccountNumber = request.OriginAccountNumber,
            TotalAmount = advances.Sum(x => x.Amount),
            ItemCount = advances.Count,
            Status = "GENERADO",
            GenerationToken = Guid.NewGuid().ToString("N")[..16].ToUpper(),
            GeneratedBy = request.GeneratedBy,
            GeneratedAtUtc = DateTime.UtcNow,
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.GeneratedBy
        };

        batch.LayoutPayload = policy.GenerateTreasuryLayoutPayload(batch, advances);
        _dbContext.TreasuryDisbursementBatches.Add(batch);
        await _dbContext.SaveChangesAsync(cancellationToken);

        foreach (var adv in advances)
        {
            adv.TreasuryDisbursementBatchId = batch.Id;
            adv.Status = "DISPERSADO";
            adv.BankDisbursedAtUtc = DateTime.UtcNow;
            adv.UpdatedAtUtc = DateTime.UtcNow;
            adv.UpdatedBy = request.GeneratedBy;
        }

        _dbContext.CashAdvanceAuditLogs.Add(new CashAdvanceAuditLog
        {
            CompanyId = request.CompanyId,
            EntityName = nameof(TreasuryDisbursementBatch),
            EntityId = batch.Id,
            Action = "GENERACION_LAYOUT_TESORERIA",
            Details = $"Lote {batch.BatchFolio} generado para banco {batch.BankCode} con {batch.ItemCount} anticipos por un total de ${batch.TotalAmount:N2}",
            PerformedBy = request.GeneratedBy,
            PerformedAtUtc = DateTime.UtcNow
        });

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Lote de tesorería {BatchFolio} generado exitosamente con {ItemCount} anticipos", batch.BatchFolio, batch.ItemCount);
        return Result<TreasuryDisbursementBatchDto>.Success(MapBatchToDto(batch));
    }

    public async Task<Result<TreasuryDisbursementBatchDto>> ConfirmBankDisbursementAsync(
        ApplyBankDisbursementConfirmationRequest request,
        CancellationToken cancellationToken = default)
    {
        var validator = new ApplyBankDisbursementConfirmationRequestValidator();
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<TreasuryDisbursementBatchDto>.Failure(validation.Errors[0].ErrorMessage);
        }

        var batch = await _dbContext.TreasuryDisbursementBatches
            .FirstOrDefaultAsync(x => x.Id == request.BatchId, cancellationToken);

        if (batch == null)
            return Result<TreasuryDisbursementBatchDto>.Failure($"Lote {request.BatchId} no encontrado.");

        batch.Status = "CONCILIADO";
        batch.BankResponseFolio = request.BankResponseFolio;
        batch.ProcessedAtUtc = request.ProcessedAtUtc;
        batch.UpdatedAtUtc = DateTime.UtcNow;
        batch.UpdatedBy = request.UpdatedBy;
        if (!string.IsNullOrWhiteSpace(request.Notes))
        {
            batch.Notes = $"{batch.Notes} | {request.Notes}".Trim(' ', '|');
        }

        var advances = await _dbContext.TripCashAdvanceDisbursements
            .Where(x => x.TreasuryDisbursementBatchId == batch.Id)
            .ToListAsync(cancellationToken);

        foreach (var adv in advances)
        {
            adv.BankReference = request.BankResponseFolio;
            adv.UpdatedAtUtc = DateTime.UtcNow;
            adv.UpdatedBy = request.UpdatedBy;
        }

        _dbContext.CashAdvanceAuditLogs.Add(new CashAdvanceAuditLog
        {
            CompanyId = batch.CompanyId,
            EntityName = nameof(TreasuryDisbursementBatch),
            EntityId = batch.Id,
            Action = "CONFIRMACION_BANCO",
            Details = $"Lote {batch.BatchFolio} confirmado por banco con acuse {request.BankResponseFolio}",
            PerformedBy = request.UpdatedBy,
            PerformedAtUtc = DateTime.UtcNow
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<TreasuryDisbursementBatchDto>.Success(MapBatchToDto(batch));
    }

    public async Task<Result<List<TreasuryDisbursementBatchDto>>> GetDisbursementBatchesAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var batches = await _dbContext.TreasuryDisbursementBatches
            .Where(x => x.CompanyId == companyId)
            .OrderByDescending(x => x.GeneratedAtUtc)
            .ToListAsync(cancellationToken);

        return Result<List<TreasuryDisbursementBatchDto>>.Success(batches.Select(MapBatchToDto).ToList());
    }
}
