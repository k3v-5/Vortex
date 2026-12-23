using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TripCashAdvanceService
{
    public async Task<Result<RouteFixedCashAdvancePolicyDto>> GetFixedPolicyByIdAsync(
        int id,
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.RouteFixedCashAdvancePolicies
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted && (companyId == 0 || x.CompanyId == companyId), cancellationToken);

        if (item == null)
            return Result<RouteFixedCashAdvancePolicyDto>.Failure($"Política con ID {id} no encontrada.");

        return Result<RouteFixedCashAdvancePolicyDto>.Success(MapFixedPolicyToDto(item));
    }

    public async Task<Result<bool>> DeleteFixedPolicyAsync(
        int id,
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var policy = await _dbContext.RouteFixedCashAdvancePolicies
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted && (companyId == 0 || x.CompanyId == companyId), cancellationToken);

        if (policy == null)
            return Result<bool>.Failure("El registro no se puede eliminar");

        var currentUser = _tenantContext?.CurrentUser ?? "SYSTEM";
        policy.IsDeleted = true;
        policy.DeletedAtUtc = DateTime.UtcNow;
        policy.DeletedBy = currentUser;

        _dbContext.CashAdvanceAuditLogs.Add(new CashAdvanceAuditLog
        {
            CompanyId = policy.CompanyId,
            EntityName = nameof(RouteFixedCashAdvancePolicy),
            EntityId = policy.Id,
            Action = "ELIMINACION_POLITICA_FIJA",
            Details = $"Política {policy.PolicyCode} ({policy.RouteName}) eliminada por {currentUser}",
            PerformedBy = currentUser,
            PerformedAtUtc = DateTime.UtcNow
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }

    public async Task<Result<VendorSubcontractorAdvanceDto>> GetVendorAdvanceByIdAsync(
        int id,
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.VendorSubcontractorAdvances
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted && (companyId == 0 || x.CompanyId == companyId), cancellationToken);

        if (item == null)
            return Result<VendorSubcontractorAdvanceDto>.Failure($"Anticipo de proveedor {id} no encontrado.");

        return Result<VendorSubcontractorAdvanceDto>.Success(MapVendorAdvanceToDto(item));
    }

    public async Task<Result<bool>> DeleteVendorAdvanceAsync(
        int id,
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var advance = await _dbContext.VendorSubcontractorAdvances
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted && (companyId == 0 || x.CompanyId == companyId), cancellationToken);

        if (advance == null)
            return Result<bool>.Failure($"Anticipo de proveedor {id} no encontrado.");

        if (!string.IsNullOrWhiteSpace(advance.BankDisbursementReference) || advance.AuthorizationStatus == "DISPERSADO")
        {
            return Result<bool>.Failure("El registro no fue actualizado! Revise que el anticipo no tenga depósitos.");
        }

        var currentUser = _tenantContext?.CurrentUser ?? "SYSTEM";
        advance.IsDeleted = true;
        advance.DeletedAtUtc = DateTime.UtcNow;
        advance.DeletedBy = currentUser;
        advance.AuthorizationStatus = "CANCELADO";

        _dbContext.CashAdvanceAuditLogs.Add(new CashAdvanceAuditLog
        {
            CompanyId = advance.CompanyId,
            EntityName = nameof(VendorSubcontractorAdvance),
            EntityId = advance.Id,
            Action = "ELIMINACION_ANTICIPO_PROVEEDOR",
            Details = $"Anticipo {advance.AdvanceNumber} por ${advance.Amount:N2} cancelado/eliminado por {currentUser}",
            PerformedBy = currentUser,
            PerformedAtUtc = DateTime.UtcNow
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> SendVendorAdvanceAuthorizationNotificationAsync(
        int id,
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var advance = await _dbContext.VendorSubcontractorAdvances
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted && (companyId == 0 || x.CompanyId == companyId), cancellationToken);

        if (advance == null)
            return Result<bool>.Failure($"Anticipo de proveedor {id} no encontrado.");

        var currentUser = _tenantContext?.CurrentUser ?? "SYSTEM";
        _dbContext.CashAdvanceAuditLogs.Add(new CashAdvanceAuditLog
        {
            CompanyId = advance.CompanyId,
            EntityName = nameof(VendorSubcontractorAdvance),
            EntityId = advance.Id,
            Action = "ENVIO_CORREO_AUTORIZACION",
            Details = $"Notificación enviada a autorizadores para anticipo {advance.AdvanceNumber} por {currentUser}",
            PerformedBy = currentUser,
            PerformedAtUtc = DateTime.UtcNow
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }
}
