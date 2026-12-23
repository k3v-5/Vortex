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
    public async Task<Result<IReadOnlyList<IaveTagTransactionDto>>> GetTagTransactionsAsync(int companyId, string? status, string? tagNumber, string? unitNumber, DateTime? fromUtc, DateTime? toUtc, CancellationToken cancellationToken = default)
    {
        try
        {
            var targetCompanyId = EffectiveCompanyId(companyId);
            var query = _dbContext.IaveTagTransactions
                .AsNoTracking()
                .Where(t => t.CompanyId == targetCompanyId && !t.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(t => t.ReconciliationStatus == status);
            }

            if (!string.IsNullOrWhiteSpace(tagNumber))
            {
                var tag = tagNumber.Trim().ToLower();
                query = query.Where(t => t.TagNumber.ToLower().Contains(tag));
            }

            if (!string.IsNullOrWhiteSpace(unitNumber))
            {
                var unit = unitNumber.Trim().ToLower();
                query = query.Where(t => t.VehicleUnitNumber.ToLower().Contains(unit));
            }

            if (fromUtc.HasValue)
            {
                query = query.Where(t => t.CrossingDateTimeUtc >= fromUtc.Value);
            }

            if (toUtc.HasValue)
            {
                query = query.Where(t => t.CrossingDateTimeUtc <= toUtc.Value);
            }

            var list = await query
                .OrderByDescending(t => t.CrossingDateTimeUtc)
                .Select(t => MapToDto(t))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<IaveTagTransactionDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<IaveTagTransactionDto>>.Failure($"Error al consultar transacciones de casetas: {ex.Message}");
        }
    }

    public async Task<Result<int>> ImportTagTransactionsBatchAsync(IEnumerable<ImportIaveTagTransactionDto> transactions, int companyId, string username, CancellationToken cancellationToken = default)
    {
        try
        {
            var targetCompanyId = EffectiveCompanyId(companyId);
            var policy = _tenantPolicyProvider.GetPolicy<ITollBoothAndIavePolicy>(targetCompanyId);
            var importedCount = 0;

            var booths = await _dbContext.TollBoothMasters
                .AsNoTracking()
                .Where(b => b.CompanyId == targetCompanyId && !b.IsDeleted)
                .ToListAsync(cancellationToken);

            foreach (var item in transactions)
            {
                var validation = await _importTransactionValidator.ValidateAsync(item, cancellationToken);
                if (!validation.IsValid) continue;

                var booth = booths.FirstOrDefault(b =>
                    (item.TollBoothMasterId.HasValue && b.Id == item.TollBoothMasterId.Value) ||
                    (!string.IsNullOrWhiteSpace(b.IaveCode) && b.IaveCode.Equals(item.TollBoothName, StringComparison.OrdinalIgnoreCase)) ||
                    b.Name.Equals(item.TollBoothName, StringComparison.OrdinalIgnoreCase)
                );

                var entity = new IaveTagTransaction
                {
                    CompanyId = targetCompanyId,
                    TagNumber = item.TagNumber.Trim(),
                    VehicleUnitNumber = item.VehicleUnitNumber.Trim(),
                    TripAssignmentId = item.TripAssignmentId,
                    TollBoothMasterId = booth?.Id ?? item.TollBoothMasterId,
                    TollBoothName = item.TollBoothName.Trim(),
                    LaneNumber = item.LaneNumber?.Trim() ?? string.Empty,
                    CrossingDateTimeUtc = item.CrossingDateTimeUtc,
                    DebitedAmount = item.DebitedAmount,
                    AxlesDetected = item.AxlesDetected > 0 ? item.AxlesDetected : 5,
                    TagProvider = item.TagProvider.Trim().ToUpperInvariant(),
                    OperatorName = item.OperatorName?.Trim() ?? string.Empty,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = username
                };

                var eval = policy.ValidateTollCrossing(entity, booth, false);
                entity.SecurityDigest = eval.SecurityDigest;
                entity.ReconciliationStatus = eval.IsAllowed ? "AutoReconciled" : "Pending";
                entity.IsAuthorized = eval.IsAllowed;
                if (eval.IsAllowed)
                {
                    entity.AuthorizedBy = "AutoSystem";
                    entity.AuthorizedAtUtc = DateTime.UtcNow;
                    entity.AuthorizationNotes = eval.Message;
                }

                _dbContext.IaveTagTransactions.Add(entity);
                importedCount++;
            }

            if (importedCount > 0)
            {
                await _dbContext.SaveChangesAsync(cancellationToken);

                _dbContext.TollReconciliationAuditLogs.Add(new TollReconciliationAuditLog
                {
                    CompanyId = targetCompanyId,
                    EntityType = nameof(IaveTagTransaction),
                    EntityId = 0,
                    Action = "BATCH_IMPORT",
                    Details = $"Importadas {importedCount} transacciones de telepeaje por {username}.",
                    PerformedBy = username,
                    PerformedAtUtc = DateTime.UtcNow,
                    SecurityHash = policy.GenerateTollSecurityDigest(new IaveTagTransaction { CompanyId = targetCompanyId, TagNumber = "BATCH", VehicleUnitNumber = "MULTI", DebitedAmount = importedCount, CrossingDateTimeUtc = DateTime.UtcNow })
                });
                await _dbContext.SaveChangesAsync(cancellationToken);
            }

            return Result<int>.Success(importedCount);
        }
        catch (Exception ex)
        {
            return Result<int>.Failure($"Error al importar lote de transacciones de telepeaje: {ex.Message}");
        }
    }

    public async Task<Result<IaveTagTransactionDto>> AuthorizeTransactionAsync(int id, AuthorizeTollTransactionDto dto, int companyId, string username, CancellationToken cancellationToken = default)
    {
        try
        {
            var targetCompanyId = EffectiveCompanyId(companyId);
            var entity = await _dbContext.IaveTagTransactions
                .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == targetCompanyId && !t.IsDeleted, cancellationToken);

            if (entity == null)
            {
                return Result<IaveTagTransactionDto>.Failure($"Transacción de telepeaje con ID {id} no encontrada.");
            }

            entity.IsAuthorized = dto.IsAuthorized;
            entity.AuthorizedBy = username;
            entity.AuthorizedAtUtc = DateTime.UtcNow;
            entity.AuthorizationNotes = dto.AuthorizationNotes;
            if (dto.IsAuthorized && entity.ReconciliationStatus == "Pending")
            {
                entity.ReconciliationStatus = "ManuallyReconciled";
            }
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = username;

            var policy = _tenantPolicyProvider.GetPolicy<ITollBoothAndIavePolicy>(targetCompanyId);
            entity.SecurityDigest = policy.GenerateTollSecurityDigest(entity);

            _dbContext.TollReconciliationAuditLogs.Add(new TollReconciliationAuditLog
            {
                CompanyId = targetCompanyId,
                EntityType = nameof(IaveTagTransaction),
                EntityId = entity.Id,
                Action = "AUTHORIZE",
                Details = $"Transacción {entity.TagNumber} autorizada ({dto.IsAuthorized}). Notas: {dto.AuthorizationNotes}",
                PerformedBy = username,
                PerformedAtUtc = DateTime.UtcNow,
                SecurityHash = entity.SecurityDigest
            });

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<IaveTagTransactionDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            return Result<IaveTagTransactionDto>.Failure($"Error al autorizar la transacción de peaje: {ex.Message}");
        }
    }

    public async Task<Result<TollConcessionCfdiReconciliationDto>> ReconcileWithCfdiAsync(ReconcileTollWithCfdiDto dto, int companyId, string username, CancellationToken cancellationToken = default)
    {
        try
        {
            var validation = await _reconcileCfdiValidator.ValidateAsync(dto, cancellationToken);
            if (!validation.IsValid)
            {
                return Result<TollConcessionCfdiReconciliationDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
            }

            var targetCompanyId = EffectiveCompanyId(companyId);
            var transaction = await _dbContext.IaveTagTransactions
                .FirstOrDefaultAsync(t => t.Id == dto.IaveTagTransactionId && t.CompanyId == targetCompanyId && !t.IsDeleted, cancellationToken);

            if (transaction == null)
            {
                return Result<TollConcessionCfdiReconciliationDto>.Failure($"Transacción con ID {dto.IaveTagTransactionId} no encontrada.");
            }

            var policy = _tenantPolicyProvider.GetPolicy<ITollBoothAndIavePolicy>(targetCompanyId);
            var eval = policy.EvaluateTollReconciliation(transaction, dto.InvoicedAmount, dto.CfdiUuid);

            var recon = new TollConcessionCfdiReconciliation
            {
                CompanyId = targetCompanyId,
                IaveTagTransactionId = transaction.Id,
                TollBoothMasterId = dto.TollBoothMasterId ?? transaction.TollBoothMasterId,
                ConcessionaireRfc = dto.ConcessionaireRfc.Trim().ToUpperInvariant(),
                ConcessionaireName = dto.ConcessionaireName.Trim(),
                CfdiUuid = dto.CfdiUuid.Trim().ToUpperInvariant(),
                InvoiceSeriesFolio = dto.InvoiceSeriesFolio.Trim(),
                InvoiceDate = dto.InvoiceDate,
                ExpectedAmount = transaction.DebitedAmount,
                InvoicedAmount = dto.InvoicedAmount,
                DifferenceAmount = dto.InvoicedAmount - transaction.DebitedAmount,
                TaxAmount = dto.TaxAmount,
                ReconciliationStatus = eval.ReconciliationStatus,
                Notes = dto.Notes ?? eval.DiscrepancyReason,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = username
            };

            _dbContext.TollConcessionCfdiReconciliations.Add(recon);

            transaction.InvoicedAmount = dto.InvoicedAmount;
            transaction.InvoiceNumber = dto.InvoiceSeriesFolio;
            transaction.CfdiUuid = dto.CfdiUuid;
            transaction.ReconciliationStatus = eval.ReconciliationStatus;
            transaction.UpdatedAtUtc = DateTime.UtcNow;
            transaction.UpdatedBy = username;

            _dbContext.TollReconciliationAuditLogs.Add(new TollReconciliationAuditLog
            {
                CompanyId = targetCompanyId,
                EntityType = nameof(TollConcessionCfdiReconciliation),
                EntityId = transaction.Id,
                Action = "CFDI_RECONCILE",
                Details = $"Conciliación con CFDI {recon.CfdiUuid}. Estatus: {eval.ReconciliationStatus}. Varianza: ${recon.DifferenceAmount:F2}.",
                PerformedBy = username,
                PerformedAtUtc = DateTime.UtcNow,
                SecurityHash = policy.GenerateTollSecurityDigest(transaction)
            });

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<TollConcessionCfdiReconciliationDto>.Success(MapToDto(recon));
        }
        catch (Exception ex)
        {
            return Result<TollConcessionCfdiReconciliationDto>.Failure($"Error al conciliar con CFDI: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<TollConcessionCfdiReconciliationDto>>> GetCfdiReconciliationsAsync(int companyId, string? status, CancellationToken cancellationToken = default)
    {
        try
        {
            var targetCompanyId = EffectiveCompanyId(companyId);
            var query = _dbContext.TollConcessionCfdiReconciliations
                .AsNoTracking()
                .Where(r => r.CompanyId == targetCompanyId && !r.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(r => r.ReconciliationStatus == status);
            }

            var list = await query
                .OrderByDescending(r => r.CreatedAtUtc)
                .Select(r => MapToDto(r))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<TollConcessionCfdiReconciliationDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<TollConcessionCfdiReconciliationDto>>.Failure($"Error al consultar conciliaciones de CFDI: {ex.Message}");
        }
    }
}
