using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class TollBoothAndIaveService
{
    public async Task<Result<TollClearanceDisputeDto>> CreateDisputeAsync(RegisterTollDisputeDto dto, int companyId, string username, CancellationToken cancellationToken = default)
    {
        try
        {
            var validation = await _disputeValidator.ValidateAsync(dto, cancellationToken);
            if (!validation.IsValid)
            {
                return Result<TollClearanceDisputeDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
            }

            var targetCompanyId = EffectiveCompanyId(companyId);
            var transaction = await _dbContext.IaveTagTransactions
                .FirstOrDefaultAsync(t => t.Id == dto.IaveTagTransactionId && t.CompanyId == targetCompanyId && !t.IsDeleted, cancellationToken);

            if (transaction == null)
            {
                return Result<TollClearanceDisputeDto>.Failure($"Transacción con ID {dto.IaveTagTransactionId} no encontrada.");
            }

            var year = DateTime.UtcNow.Year;
            var count = await _dbContext.TollClearanceDisputes
                .CountAsync(d => d.CompanyId == targetCompanyId && d.CreatedAtUtc.Year == year, cancellationToken);
            var folio = $"DISP-{year}-{(count + 1):D5}";

            var dispute = new TollClearanceDispute
            {
                CompanyId = targetCompanyId,
                IaveTagTransactionId = transaction.Id,
                DisputeFolio = folio,
                DisputeType = dto.DisputeType.Trim(),
                ClaimedAmount = dto.ClaimedAmount,
                Status = "Registered",
                FilingDateUtc = DateTime.UtcNow,
                ConcessionaireTicketNumber = dto.ConcessionaireTicketNumber?.Trim(),
                ResolutionNotes = dto.Notes,
                RegisteredBy = username,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = username
            };

            _dbContext.TollClearanceDisputes.Add(dispute);
            transaction.ReconciliationStatus = "InDispute";
            transaction.UpdatedAtUtc = DateTime.UtcNow;
            transaction.UpdatedBy = username;

            var policy = _tenantPolicyProvider.GetPolicy<ITollBoothAndIavePolicy>(targetCompanyId);

            _dbContext.TollReconciliationAuditLogs.Add(new TollReconciliationAuditLog
            {
                CompanyId = targetCompanyId,
                EntityType = nameof(TollClearanceDispute),
                EntityId = transaction.Id,
                Action = "DISPUTE_REGISTER",
                Details = $"Disputa {folio} registrada ({dto.DisputeType}) por ${dto.ClaimedAmount:F2}.",
                PerformedBy = username,
                PerformedAtUtc = DateTime.UtcNow,
                SecurityHash = policy.GenerateTollSecurityDigest(transaction)
            });

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<TollClearanceDisputeDto>.Success(MapToDto(dispute));
        }
        catch (Exception ex)
        {
            return Result<TollClearanceDisputeDto>.Failure($"Error al registrar aclaración de peaje: {ex.Message}");
        }
    }

    public async Task<Result<TollClearanceDisputeDto>> ResolveDisputeAsync(int id, ResolveTollDisputeDto dto, int companyId, string username, CancellationToken cancellationToken = default)
    {
        try
        {
            var targetCompanyId = EffectiveCompanyId(companyId);
            var dispute = await _dbContext.TollClearanceDisputes
                .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == targetCompanyId && !d.IsDeleted, cancellationToken);

            if (dispute == null)
            {
                return Result<TollClearanceDisputeDto>.Failure($"Aclaración con ID {id} no encontrada.");
            }

            dispute.Status = dto.Status;
            dispute.RefundedAmount = dto.RefundedAmount;
            dispute.ResolutionNotes = dto.ResolutionNotes;
            dispute.ResolutionDateUtc = DateTime.UtcNow;
            dispute.UpdatedAtUtc = DateTime.UtcNow;
            dispute.UpdatedBy = username;

            var transaction = await _dbContext.IaveTagTransactions
                .FirstOrDefaultAsync(t => t.Id == dispute.IaveTagTransactionId && t.CompanyId == targetCompanyId && !t.IsDeleted, cancellationToken);

            if (transaction != null)
            {
                if (dto.Status == "ApprovedRefund")
                {
                    transaction.ReconciliationStatus = "ManuallyReconciled";
                }
                else if (dto.Status == "RejectedByConcessionaire")
                {
                    transaction.ReconciliationStatus = "Rejected";
                }
                transaction.UpdatedAtUtc = DateTime.UtcNow;
                transaction.UpdatedBy = username;
            }

            var policy = _tenantPolicyProvider.GetPolicy<ITollBoothAndIavePolicy>(targetCompanyId);

            _dbContext.TollReconciliationAuditLogs.Add(new TollReconciliationAuditLog
            {
                CompanyId = targetCompanyId,
                EntityType = nameof(TollClearanceDispute),
                EntityId = dispute.Id,
                Action = "DISPUTE_RESOLVE",
                Details = $"Disputa {dispute.DisputeFolio} resuelta ({dto.Status}). Reembolso: ${dto.RefundedAmount ?? 0m:F2}.",
                PerformedBy = username,
                PerformedAtUtc = DateTime.UtcNow,
                SecurityHash = policy.GenerateTollSecurityDigest(transaction ?? new IaveTagTransaction { CompanyId = targetCompanyId, CrossingDateTimeUtc = DateTime.UtcNow })
            });

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<TollClearanceDisputeDto>.Success(MapToDto(dispute));
        }
        catch (Exception ex)
        {
            return Result<TollClearanceDisputeDto>.Failure($"Error al resolver disputa de peaje: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<TollClearanceDisputeDto>>> GetDisputesAsync(int companyId, string? status, CancellationToken cancellationToken = default)
    {
        try
        {
            var targetCompanyId = EffectiveCompanyId(companyId);
            var query = _dbContext.TollClearanceDisputes
                .AsNoTracking()
                .Where(d => d.CompanyId == targetCompanyId && !d.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(d => d.Status == status);
            }

            var list = await query
                .OrderByDescending(d => d.FilingDateUtc)
                .Select(d => MapToDto(d))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<TollClearanceDisputeDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<TollClearanceDisputeDto>>.Failure($"Error al consultar aclaraciones de peaje: {ex.Message}");
        }
    }

    public async Task<Result<TollTripLiquidationAssignmentDto>> AssignToTripLiquidationAsync(AssignTollToTripLiquidationDto dto, int companyId, string username, CancellationToken cancellationToken = default)
    {
        try
        {
            var validation = await _assignLiquidationValidator.ValidateAsync(dto, cancellationToken);
            if (!validation.IsValid)
            {
                return Result<TollTripLiquidationAssignmentDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
            }

            var targetCompanyId = EffectiveCompanyId(companyId);
            var transaction = await _dbContext.IaveTagTransactions
                .FirstOrDefaultAsync(t => t.Id == dto.IaveTagTransactionId && t.CompanyId == targetCompanyId && !t.IsDeleted, cancellationToken);

            if (transaction == null)
            {
                return Result<TollTripLiquidationAssignmentDto>.Failure($"Transacción con ID {dto.IaveTagTransactionId} no encontrada.");
            }

            var assignment = new TollTripLiquidationAssignment
            {
                CompanyId = targetCompanyId,
                TripAssignmentId = dto.TripAssignmentId,
                IaveTagTransactionId = transaction.Id,
                AssignmentType = dto.AssignmentType.Trim(),
                AmountApplied = dto.AmountApplied,
                IsDeductibleInLiquidation = dto.IsDeductibleInLiquidation,
                LiquidationStatus = "Assigned",
                SettlementNotes = dto.SettlementNotes,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = username
            };

            _dbContext.TollTripLiquidationAssignments.Add(assignment);
            transaction.TripAssignmentId = dto.TripAssignmentId;
            transaction.UpdatedAtUtc = DateTime.UtcNow;
            transaction.UpdatedBy = username;

            _dbContext.TollReconciliationAuditLogs.Add(new TollReconciliationAuditLog
            {
                CompanyId = targetCompanyId,
                EntityType = nameof(TollTripLiquidationAssignment),
                EntityId = transaction.Id,
                Action = "LIQUIDATION_ASSIGN",
                Details = $"Cruce de caseta asignado a bitácora de viaje #{dto.TripAssignmentId} por ${dto.AmountApplied:F2}.",
                PerformedBy = username,
                PerformedAtUtc = DateTime.UtcNow,
                SecurityHash = transaction.SecurityDigest ?? "N/A"
            });

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<TollTripLiquidationAssignmentDto>.Success(MapToDto(assignment));
        }
        catch (Exception ex)
        {
            return Result<TollTripLiquidationAssignmentDto>.Failure($"Error al asignar caseta a liquidación: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<TollTripLiquidationAssignmentDto>>> GetTripLiquidationAssignmentsAsync(int tripAssignmentId, int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var targetCompanyId = EffectiveCompanyId(companyId);
            var list = await _dbContext.TollTripLiquidationAssignments
                .AsNoTracking()
                .Where(a => a.TripAssignmentId == tripAssignmentId && a.CompanyId == targetCompanyId && !a.IsDeleted)
                .OrderBy(a => a.CreatedAtUtc)
                .Select(a => MapToDto(a))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<TollTripLiquidationAssignmentDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<TollTripLiquidationAssignmentDto>>.Failure($"Error al consultar asignaciones de viaje: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<TollBoothAuditLogDto>>> GetAuditLogsAsync(int companyId, int? entityId, string? entityType, CancellationToken cancellationToken = default)
    {
        try
        {
            var targetCompanyId = EffectiveCompanyId(companyId);
            var query = _dbContext.TollReconciliationAuditLogs
                .AsNoTracking()
                .Where(l => l.CompanyId == targetCompanyId);

            if (entityId.HasValue && entityId.Value > 0)
            {
                query = query.Where(l => l.EntityId == entityId.Value);
            }

            if (!string.IsNullOrWhiteSpace(entityType))
            {
                query = query.Where(l => l.EntityType == entityType);
            }

            var list = await query
                .OrderByDescending(l => l.PerformedAtUtc)
                .Take(100)
                .Select(l => new TollBoothAuditLogDto(
                    l.Id,
                    l.CompanyId,
                    l.EntityType,
                    l.EntityId,
                    l.Action,
                    l.Details,
                    l.PerformedBy,
                    l.PerformedAtUtc,
                    l.SecurityHash
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<TollBoothAuditLogDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<TollBoothAuditLogDto>>.Failure($"Error al consultar auditoría de casetas: {ex.Message}");
        }
    }

    private static TollBoothMasterDto MapToDto(TollBoothMaster b) => new(
        b.Id,
        b.CompanyId,
        b.BoothCode,
        b.Name,
        b.Concessionaire,
        b.HighwaySection,
        b.State,
        b.Municipality,
        b.Latitude,
        b.Longitude,
        b.Rate2Axles,
        b.Rate3Axles,
        b.Rate4Axles,
        b.Rate5Axles,
        b.Rate6Axles,
        b.Rate7Axles,
        b.Rate8Axles,
        b.Rate9Axles,
        b.IaveCode,
        b.RequiresCfdi,
        b.Status,
        b.CreatedAtUtc,
        b.CreatedBy
    );

    private static IaveTagTransactionDto MapToDto(IaveTagTransaction t) => new(
        t.Id,
        t.CompanyId,
        t.TagNumber,
        t.VehicleUnitNumber,
        t.TripAssignmentId,
        t.TollBoothMasterId,
        t.TollBoothName,
        t.LaneNumber,
        t.CrossingDateTimeUtc,
        t.DebitedAmount,
        t.AxlesDetected,
        t.TagProvider,
        t.ReconciliationStatus,
        t.InvoicedAmount,
        t.InvoiceNumber,
        t.CfdiUuid,
        t.SecurityDigest,
        t.OperatorName,
        t.IsAuthorized,
        t.AuthorizedBy,
        t.AuthorizedAtUtc,
        t.AuthorizationNotes
    );

    private static TollConcessionCfdiReconciliationDto MapToDto(TollConcessionCfdiReconciliation r) => new(
        r.Id,
        r.CompanyId,
        r.IaveTagTransactionId,
        r.TollBoothMasterId,
        r.ConcessionaireRfc,
        r.ConcessionaireName,
        r.CfdiUuid,
        r.InvoiceSeriesFolio,
        r.InvoiceDate,
        r.ExpectedAmount,
        r.InvoicedAmount,
        r.DifferenceAmount,
        r.TaxAmount,
        r.ReconciliationStatus,
        r.CxpInvoiceId,
        r.Notes
    );

    private static TollClearanceDisputeDto MapToDto(TollClearanceDispute d) => new(
        d.Id,
        d.CompanyId,
        d.IaveTagTransactionId,
        d.DisputeFolio,
        d.DisputeType,
        d.ClaimedAmount,
        d.RefundedAmount,
        d.Status,
        d.FilingDateUtc,
        d.ResolutionDateUtc,
        d.ConcessionaireTicketNumber,
        d.ResolutionNotes,
        d.RegisteredBy
    );

    private static TollTripLiquidationAssignmentDto MapToDto(TollTripLiquidationAssignment a) => new(
        a.Id,
        a.CompanyId,
        a.TripAssignmentId,
        a.IaveTagTransactionId,
        a.AssignmentType,
        a.AmountApplied,
        a.IsDeductibleInLiquidation,
        a.LiquidationStatus,
        a.SettlementNotes
    );
}
