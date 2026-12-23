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
    public async Task<Result<RouteExpenseReimbursementDto>> CreateRouteExpenseReimbursementAsync(
        CreateRouteExpenseReimbursementDto request,
        int companyId,
        string createdBy,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IDirectDepositReimbursementPolicy>(companyId);

            var entity = new RouteExpenseReimbursement
            {
                CompanyId = companyId,
                Folio = $"REB-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}",
                ExpenseDateUtc = request.ExpenseDateUtc,
                RequestDateUtc = DateTime.UtcNow,
                OperatorId = request.OperatorId,
                OperatorName = request.OperatorName,
                OperatorRfc = request.OperatorRfc,
                TripAssignmentId = request.TripAssignmentId,
                WaybillFolio = request.WaybillFolio,
                UnitCode = request.UnitCode,
                ReimbursementCategory = request.ReimbursementCategory,
                Description = request.Description,
                ClaimedAmount = request.ClaimedAmount,
                ApprovedAmount = 0m,
                HasFiscalInvoice = request.HasFiscalInvoice,
                InvoiceFolioOrReceiptNumber = request.InvoiceFolioOrReceiptNumber,
                FiscalUuid = request.FiscalUuid,
                SupplierName = request.SupplierName,
                SupplierRfc = request.SupplierRfc,
                Status = "SOLICITADO",
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            };

            var validation = policy.ValidateRouteExpenseClaim(entity);
            if (!validation.IsAllowed)
            {
                return Result<RouteExpenseReimbursementDto>.Failure(validation.Message);
            }

            _dbContext.RouteExpenseReimbursements.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var auditLog = new DirectDepositAuditLog
            {
                CompanyId = companyId,
                EntityType = "ROUTE_REIMBURSEMENT",
                EntityId = entity.Id,
                Folio = entity.Folio,
                ActionType = "CREADO",
                PerformedByUser = createdBy,
                EventTimestampUtc = DateTime.UtcNow,
                DetailsJson = JsonSerializer.Serialize(new { entity.ClaimedAmount, entity.OperatorName, entity.Description }),
                SecurityVerificationDigest = validation.DigitalSealSha256,
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.DirectDepositAuditLogs.Add(auditLog);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<RouteExpenseReimbursementDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            return Result<RouteExpenseReimbursementDto>.Failure($"Error al registrar reembolso de ruta: {ex.Message}");
        }
    }

    public async Task<Result<RouteExpenseReimbursementDto>> ReviewRouteExpenseReimbursementAsync(
        ReviewRouteExpenseReimbursementDto request,
        int companyId,
        string reviewedBy,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbContext.RouteExpenseReimbursements
                .FirstOrDefaultAsync(r => r.Id == request.Id && r.CompanyId == companyId && !r.IsDeleted, cancellationToken);

            if (entity == null)
            {
                return Result<RouteExpenseReimbursementDto>.Failure($"No se encontró el reembolso con ID {request.Id}.");
            }

            entity.Status = request.Approved ? "APROBADO" : "RECHAZADO";
            entity.ApprovedAmount = request.Approved ? request.ApprovedAmount : 0m;
            entity.ApprovedBy = reviewedBy;
            entity.ApprovedAtUtc = DateTime.UtcNow;
            entity.ReviewComments = request.Comments;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = reviewedBy;

            var auditLog = new DirectDepositAuditLog
            {
                CompanyId = companyId,
                EntityType = "ROUTE_REIMBURSEMENT",
                EntityId = entity.Id,
                Folio = entity.Folio,
                ActionType = request.Approved ? "APROBADO" : "RECHAZADO",
                PerformedByUser = reviewedBy,
                EventTimestampUtc = DateTime.UtcNow,
                DetailsJson = JsonSerializer.Serialize(new { request.Approved, request.ApprovedAmount, request.Comments }),
                SecurityVerificationDigest = entity.FiscalUuid ?? "REB-REV",
                CreatedBy = reviewedBy,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.DirectDepositAuditLogs.Add(auditLog);

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<RouteExpenseReimbursementDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            return Result<RouteExpenseReimbursementDto>.Failure($"Error al revisar reembolso: {ex.Message}");
        }
    }

    public async Task<Result<RouteExpenseReimbursementDto>> GetRouteExpenseReimbursementByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.RouteExpenseReimbursements
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted, cancellationToken);

        if (entity == null)
        {
            return Result<RouteExpenseReimbursementDto>.Failure($"No se encontró el reembolso con ID {id}.");
        }

        return Result<RouteExpenseReimbursementDto>.Success(MapToDto(entity));
    }

    public async Task<Result<List<RouteExpenseReimbursementDto>>> GetRouteExpenseReimbursementsAsync(
        int companyId,
        string? status = null,
        int? operatorId = null,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.RouteExpenseReimbursements
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(r => r.Status == status);
        }

        if (operatorId.HasValue && operatorId.Value > 0)
        {
            query = query.Where(r => r.OperatorId == operatorId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(r => r.Folio.ToLower().Contains(s) ||
                                     r.OperatorName.ToLower().Contains(s) ||
                                     r.Description.ToLower().Contains(s));
        }

        var list = await query
            .OrderByDescending(r => r.RequestDateUtc)
            .Select(r => MapToDto(r))
            .ToListAsync(cancellationToken);

        return Result<List<RouteExpenseReimbursementDto>>.Success(list);
    }

    public async Task<Result<int>> DeleteUnfundedExpensesAsync(
        List<int> reimbursementIds,
        int companyId,
        string user,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await _dbContext.RouteExpenseReimbursements
                .Where(r => reimbursementIds.Contains(r.Id) && r.CompanyId == companyId && !r.IsDeleted && r.DirectDepositRequestId == null)
                .ToListAsync(cancellationToken);

            foreach (var item in items)
            {
                item.IsDeleted = true;
                item.DeletedAtUtc = DateTime.UtcNow;
                item.DeletedBy = user;

                _dbContext.DirectDepositAuditLogs.Add(new DirectDepositAuditLog
                {
                    CompanyId = companyId,
                    EntityType = "ROUTE_REIMBURSEMENT",
                    EntityId = item.Id,
                    Folio = item.Folio,
                    ActionType = "GASTO_DEPURADO",
                    PerformedByUser = user,
                    EventTimestampUtc = DateTime.UtcNow,
                    DetailsJson = JsonSerializer.Serialize(new { Reason = "Depuración de gasto comprobado sin dispersión asociada" }),
                    SecurityVerificationDigest = "PURGED",
                    CreatedBy = user,
                    CreatedAtUtc = DateTime.UtcNow
                });
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<int>.Success(items.Count);
        }
        catch (Exception ex)
        {
            return Result<int>.Failure($"Error al depurar gastos sin depósito: {ex.Message}");
        }
    }
}
