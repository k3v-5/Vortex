using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class DirectDepositReimbursementService
{
    public async Task<Result<DepositReturnRecordDto>> CreateDepositReturnRecordAsync(
        CreateDepositReturnRecordDto request,
        int companyId,
        string createdBy,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var remaining = Math.Max(0, request.OriginalDepositAmount - request.ReturnedAmount);

            var entity = new DepositReturnRecord
            {
                CompanyId = companyId,
                Folio = $"DEV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}",
                ReturnDateUtc = DateTime.UtcNow,
                OriginalDepositId = request.OriginalDepositId,
                EntityType = request.EntityType,
                BeneficiaryId = request.BeneficiaryId,
                BeneficiaryName = request.BeneficiaryName,
                OriginalDepositAmount = request.OriginalDepositAmount,
                ReturnedAmount = request.ReturnedAmount,
                RemainingBalance = remaining,
                ReturnReason = request.ReturnReason,
                ReturnMethod = request.ReturnMethod,
                BankReference = request.BankReference,
                DestinationBankName = request.DestinationBankName,
                DestinationClabe = request.DestinationClabe,
                Status = "APLICADO",
                AuthorizedBy = createdBy,
                AuthorizedAtUtc = DateTime.UtcNow,
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.DepositReturnRecords.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _dbContext.DirectDepositAuditLogs.Add(new DirectDepositAuditLog
            {
                CompanyId = companyId,
                EntityType = "DEPOSIT_RETURN",
                EntityId = entity.Id,
                Folio = entity.Folio,
                ActionType = "DEVOLUCION_APLICADA",
                PerformedByUser = createdBy,
                EventTimestampUtc = DateTime.UtcNow,
                DetailsJson = JsonSerializer.Serialize(new { entity.ReturnedAmount, entity.ReturnReason, entity.BeneficiaryName }),
                SecurityVerificationDigest = "DEV-OK",
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            });
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<DepositReturnRecordDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            return Result<DepositReturnRecordDto>.Failure($"Error al registrar devolución de depósito: {ex.Message}");
        }
    }

    public async Task<Result<List<DepositReturnRecordDto>>> GetDepositReturnsAsync(
        int companyId,
        string? status = null,
        string? entityType = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.DepositReturnRecords
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && !d.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(d => d.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(entityType))
        {
            query = query.Where(d => d.EntityType == entityType);
        }

        var list = await query
            .OrderByDescending(d => d.ReturnDateUtc)
            .Select(d => MapToDto(d))
            .ToListAsync(cancellationToken);

        return Result<List<DepositReturnRecordDto>>.Success(list);
    }

    public async Task<Result<AdditionalViaticoDepositDto>> CreateAdditionalViaticoDepositAsync(
        CreateAdditionalViaticoDepositDto request,
        int companyId,
        string createdBy,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IDirectDepositReimbursementPolicy>(companyId);

            if (request.RequestedAmount > policy.MaxAdditionalViaticoLimit)
            {
                return Result<AdditionalViaticoDepositDto>.Failure(
                    $"El monto de viático adicional ${request.RequestedAmount:N2} supera el límite normativo de ${policy.MaxAdditionalViaticoLimit:N2} para la empresa."
                );
            }

            var entity = new AdditionalViaticoDeposit
            {
                CompanyId = companyId,
                Folio = $"VIA-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}",
                RequestDateUtc = DateTime.UtcNow,
                TripAssignmentId = request.TripAssignmentId,
                WaybillNumber = request.WaybillNumber,
                OperatorId = request.OperatorId,
                OperatorName = request.OperatorName,
                TractorUnitCode = request.TractorUnitCode,
                ContingencyReason = request.ContingencyReason,
                Justification = request.Justification,
                RequestedAmount = request.RequestedAmount,
                AuthorizedAmount = 0m,
                Status = "PENDIENTE_AUTORIZACION",
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.AdditionalViaticoDeposits.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _dbContext.DirectDepositAuditLogs.Add(new DirectDepositAuditLog
            {
                CompanyId = companyId,
                EntityType = "ADDITIONAL_VIATICO",
                EntityId = entity.Id,
                Folio = entity.Folio,
                ActionType = "CREADO",
                PerformedByUser = createdBy,
                EventTimestampUtc = DateTime.UtcNow,
                DetailsJson = JsonSerializer.Serialize(new { entity.RequestedAmount, entity.WaybillNumber, entity.ContingencyReason }),
                SecurityVerificationDigest = "VIAT-NEW",
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            });
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<AdditionalViaticoDepositDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            return Result<AdditionalViaticoDepositDto>.Failure($"Error al solicitar viático adicional: {ex.Message}");
        }
    }

    public async Task<Result<AdditionalViaticoDepositDto>> AuthorizeAdditionalViaticoDepositAsync(
        AuthorizeAdditionalViaticoDepositDto request,
        int companyId,
        string authorizedBy,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbContext.AdditionalViaticoDeposits
                .FirstOrDefaultAsync(v => v.Id == request.Id && v.CompanyId == companyId && !v.IsDeleted, cancellationToken);

            if (entity == null)
            {
                return Result<AdditionalViaticoDepositDto>.Failure($"No se encontró la solicitud de viático con ID {request.Id}.");
            }

            entity.Status = request.Approved ? "AUTORIZADO" : "RECHAZADO";
            entity.AuthorizedAmount = request.Approved ? request.AuthorizedAmount : 0m;
            entity.AuthorizedBy = authorizedBy;
            entity.AuthorizedAtUtc = DateTime.UtcNow;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = authorizedBy;

            _dbContext.DirectDepositAuditLogs.Add(new DirectDepositAuditLog
            {
                CompanyId = companyId,
                EntityType = "ADDITIONAL_VIATICO",
                EntityId = entity.Id,
                Folio = entity.Folio,
                ActionType = request.Approved ? "AUTORIZADO" : "RECHAZADO",
                PerformedByUser = authorizedBy,
                EventTimestampUtc = DateTime.UtcNow,
                DetailsJson = JsonSerializer.Serialize(new { request.Approved, request.AuthorizedAmount, request.Comments }),
                SecurityVerificationDigest = "VIAT-AUTH",
                CreatedBy = authorizedBy,
                CreatedAtUtc = DateTime.UtcNow
            });

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<AdditionalViaticoDepositDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            return Result<AdditionalViaticoDepositDto>.Failure($"Error al autorizar viático adicional: {ex.Message}");
        }
    }

    public async Task<Result<List<AdditionalViaticoDepositDto>>> GetAdditionalViaticosAsync(
        int companyId,
        string? status = null,
        int? operatorId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.AdditionalViaticoDeposits
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId && !v.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(v => v.Status == status);
        }

        if (operatorId.HasValue && operatorId.Value > 0)
        {
            query = query.Where(v => v.OperatorId == operatorId.Value);
        }

        var list = await query
            .OrderByDescending(v => v.RequestDateUtc)
            .Select(v => MapToDto(v))
            .ToListAsync(cancellationToken);

        return Result<List<AdditionalViaticoDepositDto>>.Success(list);
    }
}
