using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<PendingTaskNotificationsSummaryLegacyDto>> QueryPendingTaskNotificationsLegacyAsync(
        int companyId,
        string? userLogin = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PendingTaskNotificationsSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var user = string.IsNullOrWhiteSpace(userLogin) ? string.Empty : userLogin.Trim().ToUpperInvariant();
        var query = _dbContext.PendingTaskNotificationSummaryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrEmpty(user))
            query = query.Where(x => x.UserLogin.ToUpper() == user);

        var rows = await query.OrderBy(x => x.SortOrder).ThenByDescending(x => x.PendingCount).ToListAsync(ct);
        var items = rows.Select(MapNotificationDto).ToList();
        return Result<PendingTaskNotificationsSummaryLegacyDto>.Success(
            new PendingTaskNotificationsSummaryLegacyDto(userLogin ?? string.Empty, items.Sum(i => i.PendingCount), items));
    }

    public async Task<Result<PendingTaskNotificationRowLegacyDto>> SavePendingTaskNotificationLegacyAsync(
        SavePendingTaskNotificationLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePendingTaskNotificationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PendingTaskNotificationRowLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var userLogin = request.UserLogin.Trim().ToUpperInvariant();
        var screen = request.ScreenCode.Trim().ToUpperInvariant();

        var entity = await _dbContext.PendingTaskNotificationSummaryRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.UserLogin == userLogin && x.ScreenCode == screen, ct);

        if (entity == null)
        {
            entity = new PendingTaskNotificationSummaryRecord
            {
                CompanyId = request.CompanyId,
                UserLogin = userLogin,
                PendingCount = request.PendingCount,
                Description = request.Description.Trim(),
                LinkUrl = request.LinkUrl.Trim(),
                ScreenCode = screen,
                PriorityLevel = string.IsNullOrWhiteSpace(request.PriorityLevel) ? "MEDIA" : request.PriorityLevel.Trim().ToUpperInvariant(),
                SortOrder = request.SortOrder,
                CapturedAtUtc = DateTime.UtcNow,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.PendingTaskNotificationSummaryRecords.Add(entity);
        }
        else
        {
            entity.PendingCount = request.PendingCount;
            entity.Description = request.Description.Trim();
            entity.LinkUrl = request.LinkUrl.Trim();
            entity.PriorityLevel = string.IsNullOrWhiteSpace(request.PriorityLevel) ? entity.PriorityLevel : request.PriorityLevel.Trim().ToUpperInvariant();
            entity.SortOrder = request.SortOrder;
            entity.CapturedAtUtc = DateTime.UtcNow;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<PendingTaskNotificationRowLegacyDto>.Success(MapNotificationDto(entity));
    }

    public async Task<Result<PurchaseOrderStaggeredApprovalSummaryLegacyDto>> QueryPurchaseOrderStaggeredApprovalsLegacyAsync(
        int companyId,
        string? productCode = null,
        string? productName = null,
        string? orderFolio = null,
        string? supplierName = null,
        string? requesterName = null,
        string? baseCode = null,
        string? generatedByUser = null,
        string? status = null,
        string? userFilter = null,
        string? assignedAuthorizerUser = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PurchaseOrderStaggeredApprovalSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        // Legacy brwOrdenCompraAutorizar.aspx.cs defaults date range to [Today - 30 days, Today].
        var today = DateTime.UtcNow.Date;
        var winStart = (startDateUtc ?? today.AddDays(-30)).Date;
        var winEnd = (endDateUtc ?? today).Date;
        if (winStart > winEnd)
            return Result<PurchaseOrderStaggeredApprovalSummaryLegacyDto>.Failure("La fecha inicial no puede superar a la final.", "INVALID_DATE_RANGE");

        var query = _dbContext.PurchaseOrderStaggeredApprovalRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.OrderDateUtc >= winStart && x.OrderDateUtc <= winEnd);

        if (!string.IsNullOrWhiteSpace(productCode))
            query = query.Where(x => x.ProductCode.ToUpper().Contains(productCode.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(productName))
            query = query.Where(x => x.ProductName.ToUpper().Contains(productName.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(orderFolio))
            query = query.Where(x => x.OrderFolio.ToUpper().Contains(orderFolio.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(supplierName))
            query = query.Where(x => x.SupplierName.ToUpper().Contains(supplierName.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(requesterName))
            query = query.Where(x => x.RequesterName.ToUpper().Contains(requesterName.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(baseCode))
            query = query.Where(x => x.BaseCode.ToUpper().Contains(baseCode.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(generatedByUser))
            query = query.Where(x => x.GeneratedByUser.ToUpper().Contains(generatedByUser.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(userFilter))
            query = query.Where(x => x.GeneratedByUser.ToUpper().Contains(userFilter.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(assignedAuthorizerUser))
            query = query.Where(x => x.AssignedAuthorizerUser.ToUpper() == assignedAuthorizerUser.Trim().ToUpperInvariant());

        var rows = await query.OrderByDescending(x => x.OrderDateUtc).ThenBy(x => x.OrderFolio).ToListAsync(ct);
        var items = rows.Select(MapStaggeredRowDto).ToList();

        return Result<PurchaseOrderStaggeredApprovalSummaryLegacyDto>.Success(new PurchaseOrderStaggeredApprovalSummaryLegacyDto(
            winStart, winEnd, items.Count,
            Math.Round(items.Sum(i => i.UnitImportAmount), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.TotalAmount), 2, MidpointRounding.AwayFromZero),
            items));
    }

    public async Task<Result<PurchaseOrderStaggeredApprovalRowLegacyDto>> SavePurchaseOrderStaggeredApprovalLegacyAsync(
        SavePurchaseOrderStaggeredApprovalLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePurchaseOrderStaggeredApprovalLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PurchaseOrderStaggeredApprovalRowLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var folio = request.OrderFolio.Trim().ToUpperInvariant();
        var code = request.ProductCode.Trim().ToUpperInvariant();

        var entity = await _dbContext.PurchaseOrderStaggeredApprovalRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.OrderFolio == folio && x.ProductCode == code, ct);

        if (entity == null)
        {
            entity = new PurchaseOrderStaggeredApprovalRecord
            {
                CompanyId = request.CompanyId,
                PurchaseOrderId = request.PurchaseOrderId,
                OrderFolio = folio,
                BaseCode = request.BaseCode.Trim().ToUpperInvariant(),
                ProductCode = code,
                ProductName = request.ProductName.Trim(),
                SupplierName = request.SupplierName.Trim(),
                RequesterName = request.RequesterName.Trim(),
                GeneratedByUser = request.GeneratedByUser.Trim().ToUpperInvariant(),
                AssignedAuthorizerUser = request.AssignedAuthorizerUser.Trim().ToUpperInvariant(),
                OrderDateUtc = request.OrderDateUtc.Date,
                Status = string.IsNullOrWhiteSpace(request.Status) ? "REGISTRADA" : request.Status.Trim().ToUpperInvariant(),
                UnitImportAmount = request.UnitImportAmount,
                TotalAmount = request.TotalAmount,
                RequiresAmountPreAuth = request.RequiresAmountPreAuth,
                CanRegisterStaggeredAuth = request.CanRegisterStaggeredAuth,
                CanDeauthorizeStaggered = request.CanDeauthorizeStaggered,
                ShowBaseAndAuthCols = request.ShowBaseAndAuthCols,
                ShowAuthDates = request.ShowAuthDates,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.PurchaseOrderStaggeredApprovalRecords.Add(entity);
        }
        else
        {
            entity.ProductName = request.ProductName.Trim();
            entity.UnitImportAmount = request.UnitImportAmount;
            entity.TotalAmount = request.TotalAmount;
            entity.RequiresAmountPreAuth = request.RequiresAmountPreAuth;
            entity.CanRegisterStaggeredAuth = request.CanRegisterStaggeredAuth;
            entity.CanDeauthorizeStaggered = request.CanDeauthorizeStaggered;
            entity.ShowBaseAndAuthCols = request.ShowBaseAndAuthCols;
            entity.ShowAuthDates = request.ShowAuthDates;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<PurchaseOrderStaggeredApprovalRowLegacyDto>.Success(MapStaggeredRowDto(entity));
    }

    public async Task<Result<List<PurchaseOrderStaggeredApprovalRowLegacyDto>>> BatchAuthorizePurchaseOrderFoliosLegacyAsync(
        BatchAuthorizePurchaseOrderFoliosLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.OrderFolios == null || request.OrderFolios.Count == 0)
            return Result<List<PurchaseOrderStaggeredApprovalRowLegacyDto>>.Failure("Favor de seleccionar por lo menos una orden de compra", "EMPTY_AUTH_SELECTION");

        var folios = request.OrderFolios.Select(f => f.Trim().ToUpperInvariant()).Distinct().ToList();
        var rows = await _dbContext.PurchaseOrderStaggeredApprovalRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && folios.Contains(x.OrderFolio))
            .ToListAsync(ct);

        if (rows.Count == 0)
            return Result<List<PurchaseOrderStaggeredApprovalRowLegacyDto>>.Failure("No se encontraron órdenes de compra seleccionadas.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        foreach (var row in rows)
        {
            if (row.RequiresAmountPreAuth && !row.CanRegisterStaggeredAuth)
                return Result<List<PurchaseOrderStaggeredApprovalRowLegacyDto>>.Failure($"Orden {row.OrderFolio} requiere nivel de autorización previo.", "STAGGERED_AUTH_LOCKED");

            row.Status = "AUTORIZADA";
            row.AuthorizedAtUtc = now;
            row.CanRegisterStaggeredAuth = false;
            row.CanDeauthorizeStaggered = true;
            row.UpdatedAtUtc = now;
            row.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<List<PurchaseOrderStaggeredApprovalRowLegacyDto>>.Success(rows.Select(MapStaggeredRowDto).ToList());
    }

    public async Task<Result<PurchaseOrderStaggeredApprovalRowLegacyDto>> DeauthorizeStaggeredPurchaseOrderLegacyAsync(
        int companyId,
        int recordId,
        string? user = null,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.PurchaseOrderStaggeredApprovalRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == recordId, ct);
        if (entity == null)
            return Result<PurchaseOrderStaggeredApprovalRowLegacyDto>.Failure("No se encontró la partida de orden de compra.", "NOT_FOUND");

        var canDeauth = entity.Status == "AUTORIZADA" || (entity.RequiresAmountPreAuth && entity.CanDeauthorizeStaggered);
        if (!canDeauth)
            return Result<PurchaseOrderStaggeredApprovalRowLegacyDto>.Failure("La partida no permite desautorización en su estatus actual.", "CANNOT_DEAUTHORIZE_LOCKED");

        entity.Status = "REGISTRADA";
        entity.AuthorizedAtUtc = null;
        entity.CanRegisterStaggeredAuth = true;
        entity.CanDeauthorizeStaggered = false;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<PurchaseOrderStaggeredApprovalRowLegacyDto>.Success(MapStaggeredRowDto(entity));
    }

    public async Task<Result<PurchaseOrderStaggeredApprovalRowLegacyDto>> CancelStaggeredPurchaseOrderLineLegacyAsync(
        int companyId,
        int recordId,
        string? user = null,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.PurchaseOrderStaggeredApprovalRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == recordId, ct);
        if (entity == null)
            return Result<PurchaseOrderStaggeredApprovalRowLegacyDto>.Failure("No se encontró la partida.", "NOT_FOUND");

        if (entity.Status == "ENTREGADO")
            return Result<PurchaseOrderStaggeredApprovalRowLegacyDto>.Failure("No se puede cancelar una partida ya entregada.", "ITEM_DELIVERED_LOCKED");

        entity.Status = "CANCELADA";
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<PurchaseOrderStaggeredApprovalRowLegacyDto>.Success(MapStaggeredRowDto(entity));
    }

    private static PendingTaskNotificationRowLegacyDto MapNotificationDto(PendingTaskNotificationSummaryRecord e) =>
        new(e.Id, e.CompanyId, e.UserLogin, e.PendingCount, e.Description, e.LinkUrl, e.ScreenCode, e.PriorityLevel);

    private static PurchaseOrderStaggeredApprovalRowLegacyDto MapStaggeredRowDto(PurchaseOrderStaggeredApprovalRecord e) =>
        new(
            e.Id, e.CompanyId, e.PurchaseOrderId, e.OrderFolio, e.BaseCode, e.ProductCode, e.ProductName,
            e.SupplierName, e.RequesterName, e.GeneratedByUser, e.AssignedAuthorizerUser, e.OrderDateUtc,
            e.SentAtUtc, e.AuthorizedAtUtc, e.Status, e.UnitImportAmount, e.TotalAmount,
            e.ShowBaseAndAuthCols, e.ShowAuthDates,
            e.RequiresAmountPreAuth ? e.CanRegisterStaggeredAuth : !e.AuthorizedAtUtc.HasValue,
            e.Status == "AUTORIZADA" || (e.RequiresAmountPreAuth && e.CanDeauthorizeStaggered),
            e.Status != "REGISTRADA",
            e.Status != "ENTREGADO");
}
