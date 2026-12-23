using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.ExtraordinaryExpensesAudit.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ExtraordinaryExpenseAuditService
{
    public async Task<IReadOnlyList<OperationalMovementCatalogTypeDto>> GetMovementTypesAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _dbContext.OperationalMovementCatalogTypes
            .Where(t => t.CompanyId == companyId && !t.IsDeleted)
            .OrderBy(t => t.Code)
            .ToListAsync(ct);

        return list.Select(t => new OperationalMovementCatalogTypeDto(
            t.Id,
            t.CompanyId,
            t.Code,
            t.Name,
            t.SignNature,
            t.AffectsCashBalance,
            t.IsActive,
            t.Notes
        )).ToList();
    }

    public async Task<OperationalMovementCatalogTypeDto> CreateMovementTypeAsync(CreateOperationalMovementCatalogTypeRequest request, CancellationToken ct = default)
    {
        var entity = new OperationalMovementCatalogType
        {
            CompanyId = request.CompanyId,
            Code = request.Code.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            SignNature = request.SignNature.Trim().ToUpperInvariant(),
            AffectsCashBalance = request.AffectsCashBalance,
            IsActive = true,
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "System"
        };

        _dbContext.OperationalMovementCatalogTypes.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return new OperationalMovementCatalogTypeDto(
            entity.Id,
            entity.CompanyId,
            entity.Code,
            entity.Name,
            entity.SignNature,
            entity.AffectsCashBalance,
            entity.IsActive,
            entity.Notes
        );
    }

    public async Task<IReadOnlyList<OperationalAccountMovementDto>> GetAccountMovementsAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _dbContext.OperationalAccountMovements
            .Where(m => m.CompanyId == companyId && !m.IsDeleted)
            .OrderByDescending(m => m.MovementDateUtc)
            .ToListAsync(ct);

        return list.Select(m => new OperationalAccountMovementDto(
            m.Id,
            m.CompanyId,
            m.MovementFolio,
            m.MovementTypeId,
            m.MovementTypeCode,
            m.MovementTypeName,
            m.MovementDateUtc,
            m.ReferenceFolio,
            m.AmountMxn,
            m.SignNature,
            m.Status,
            m.BeneficiaryOrSubject,
            m.Notes
        )).ToList();
    }

    public async Task<OperationalAccountMovementDto> CreateAccountMovementAsync(CreateOperationalAccountMovementRequest request, CancellationToken ct = default)
    {
        var count = await _dbContext.OperationalAccountMovements
            .CountAsync(m => m.CompanyId == request.CompanyId, ct);
        var folio = $"MOV-{DateTime.UtcNow:yyyy}-{(count + 1):D5}";

        var entity = new OperationalAccountMovement
        {
            CompanyId = request.CompanyId,
            MovementFolio = folio,
            MovementTypeId = request.MovementTypeId,
            MovementTypeCode = request.MovementTypeCode,
            MovementTypeName = request.MovementTypeName,
            MovementDateUtc = DateTime.UtcNow,
            ReferenceFolio = request.ReferenceFolio,
            AmountMxn = request.AmountMxn,
            SignNature = request.SignNature,
            Status = "CONFIRMADO",
            BeneficiaryOrSubject = request.BeneficiaryOrSubject,
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "System"
        };

        _dbContext.OperationalAccountMovements.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return new OperationalAccountMovementDto(
            entity.Id,
            entity.CompanyId,
            entity.MovementFolio,
            entity.MovementTypeId,
            entity.MovementTypeCode,
            entity.MovementTypeName,
            entity.MovementDateUtc,
            entity.ReferenceFolio,
            entity.AmountMxn,
            entity.SignNature,
            entity.Status,
            entity.BeneficiaryOrSubject,
            entity.Notes
        );
    }

    public async Task<IReadOnlyList<AutomaticReplenishmentMovementDto>> GetReplenishmentsAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _dbContext.AutomaticReplenishmentMovements
            .Where(r => r.CompanyId == companyId && !r.IsDeleted)
            .OrderByDescending(r => r.CreatedAtUtc)
            .ToListAsync(ct);

        return list.Select(r => new AutomaticReplenishmentMovementDto(
            r.Id,
            r.CompanyId,
            r.ReplenishmentFolio,
            r.CashFundId,
            r.CashFundName,
            r.CustodianEmployeeId,
            r.CustodianFullName,
            r.RequestedAmountMxn,
            r.ApprovedAmountMxn,
            r.Status,
            r.AuthorizedBy,
            r.AuthorizedAtUtc,
            r.DisapprovedBy,
            r.DisapprovedAtUtc,
            r.DisapprovalReason,
            r.Notes
        )).ToList();
    }

    public async Task<AutomaticReplenishmentMovementDto> CreateReplenishmentAsync(CreateAutomaticReplenishmentMovementRequest request, CancellationToken ct = default)
    {
        var count = await _dbContext.AutomaticReplenishmentMovements
            .CountAsync(r => r.CompanyId == request.CompanyId, ct);
        var folio = $"REP-{DateTime.UtcNow:yyyy}-{(count + 1):D5}";

        var entity = new AutomaticReplenishmentMovement
        {
            CompanyId = request.CompanyId,
            ReplenishmentFolio = folio,
            CashFundId = request.CashFundId,
            CashFundName = request.CashFundName,
            CustodianEmployeeId = request.CustodianEmployeeId,
            CustodianFullName = request.CustodianFullName,
            RequestedAmountMxn = request.RequestedAmountMxn,
            ApprovedAmountMxn = request.RequestedAmountMxn,
            Status = "SOLICITADA",
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "System"
        };

        _dbContext.AutomaticReplenishmentMovements.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return new AutomaticReplenishmentMovementDto(
            entity.Id,
            entity.CompanyId,
            entity.ReplenishmentFolio,
            entity.CashFundId,
            entity.CashFundName,
            entity.CustodianEmployeeId,
            entity.CustodianFullName,
            entity.RequestedAmountMxn,
            entity.ApprovedAmountMxn,
            entity.Status,
            entity.AuthorizedBy,
            entity.AuthorizedAtUtc,
            entity.DisapprovedBy,
            entity.DisapprovedAtUtc,
            entity.DisapprovalReason,
            entity.Notes
        );
    }

    public async Task<AutomaticReplenishmentMovementDto> AuthorizeReplenishmentAsync(int id, string authorizedByUser, decimal approvedAmount, CancellationToken ct = default)
    {
        var entity = await _dbContext.AutomaticReplenishmentMovements
            .FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"No se encontró la reposición automática con ID {id}.");

        entity.Status = "AUTORIZADA";
        entity.ApprovedAmountMxn = approvedAmount;
        entity.AuthorizedBy = authorizedByUser;
        entity.AuthorizedAtUtc = DateTime.UtcNow;
        entity.DisapprovedBy = null;
        entity.DisapprovedAtUtc = null;
        entity.DisapprovalReason = null;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = authorizedByUser;

        await _dbContext.SaveChangesAsync(ct);

        return new AutomaticReplenishmentMovementDto(
            entity.Id,
            entity.CompanyId,
            entity.ReplenishmentFolio,
            entity.CashFundId,
            entity.CashFundName,
            entity.CustodianEmployeeId,
            entity.CustodianFullName,
            entity.RequestedAmountMxn,
            entity.ApprovedAmountMxn,
            entity.Status,
            entity.AuthorizedBy,
            entity.AuthorizedAtUtc,
            entity.DisapprovedBy,
            entity.DisapprovedAtUtc,
            entity.DisapprovalReason,
            entity.Notes
        );
    }

    public async Task<AutomaticReplenishmentMovementDto> DisapproveReplenishmentAsync(DisapproveReplenishmentRequest request, CancellationToken ct = default)
    {
        var entity = await _dbContext.AutomaticReplenishmentMovements
            .FirstOrDefaultAsync(r => r.Id == request.ReplenishmentId && !r.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"No se encontró la reposición automática con ID {request.ReplenishmentId}.");

        entity.Status = "DESAUTORIZADA";
        entity.DisapprovedBy = request.DisapprovedByUser;
        entity.DisapprovedAtUtc = DateTime.UtcNow;
        entity.DisapprovalReason = request.DisapprovalReason;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = request.DisapprovedByUser;

        await _dbContext.SaveChangesAsync(ct);

        return new AutomaticReplenishmentMovementDto(
            entity.Id,
            entity.CompanyId,
            entity.ReplenishmentFolio,
            entity.CashFundId,
            entity.CashFundName,
            entity.CustodianEmployeeId,
            entity.CustodianFullName,
            entity.RequestedAmountMxn,
            entity.ApprovedAmountMxn,
            entity.Status,
            entity.AuthorizedBy,
            entity.AuthorizedAtUtc,
            entity.DisapprovedBy,
            entity.DisapprovedAtUtc,
            entity.DisapprovalReason,
            entity.Notes
        );
    }
}
