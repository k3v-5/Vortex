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

public partial class WorkshopService
{
    public async Task<Result<List<BillableMaintenanceOrderLegacyDto>>> QueryBillableMaintenanceOrdersLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        bool pendingOnly = true,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<BillableMaintenanceOrderLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var rows = await BuildBillableMaintenanceQuery(companyId, startDateUtc, endDateUtc, pendingOnly)
            .OrderByDescending(r => r.OrderDateUtc)
            .ThenByDescending(r => r.MaintenanceOrderId)
            .ToListAsync(ct);

        return Result<List<BillableMaintenanceOrderLegacyDto>>.Success(
            rows.Select(MapBillableMaintToDto).ToList());
    }

    public async Task<Result<List<BillableMaintenanceExcelExportRowDto>>> QueryBillableMaintenanceExcelExportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        bool pendingOnly = true,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<BillableMaintenanceExcelExportRowDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var rows = await BuildBillableMaintenanceQuery(companyId, startDateUtc, endDateUtc, pendingOnly)
            .OrderByDescending(r => r.OrderDateUtc)
            .ThenByDescending(r => r.MaintenanceOrderId)
            .Select(r => new BillableMaintenanceExcelExportRowDto(
                r.MaintenanceOrderId,
                r.EconomicNumber,
                r.WorkshopName,
                r.OrderDateUtc,
                r.LaborAndPartsTotal,
                r.BillingStatus))
            .ToListAsync(ct);

        return Result<List<BillableMaintenanceExcelExportRowDto>>.Success(rows);
    }

    public async Task<Result<BillableMaintenanceOrderLegacyDto>> SaveBillableMaintenanceOrderLegacyAsync(
        SaveBillableMaintenanceOrderLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SaveBillableMaintenanceOrderLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<BillableMaintenanceOrderLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var existing = await _dbContext.BillableMaintenanceOrderLegacyRecords
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.MaintenanceOrderId == request.MaintenanceOrderId, ct);

        if (existing is null)
        {
            existing = new BillableMaintenanceOrderLegacyRecord
            {
                CompanyId = request.CompanyId,
                MaintenanceOrderId = request.MaintenanceOrderId,
                BillingStatus = "PENDIENTE",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.BillableMaintenanceOrderLegacyRecords.Add(existing);
        }

        existing.EconomicNumber = request.EconomicNumber.Trim().ToUpperInvariant();
        existing.WorkshopName = request.WorkshopName.Trim();
        existing.ClientId = request.ClientId;
        existing.ClientName = (request.ClientName ?? string.Empty).Trim();
        existing.IsExternalClient = request.IsExternalClient;
        existing.OrderDateUtc = request.OrderDateUtc.Date;
        existing.QuotedHours = request.QuotedHours;
        existing.LaborAndPartsTotal = request.LaborAndPartsTotal;
        existing.UpdatedBy = actor;
        existing.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<BillableMaintenanceOrderLegacyDto>.Success(MapBillableMaintToDto(existing));
    }

    public async Task<Result<BillableMaintenanceOrderLegacyDto>> UpdateMaintenanceOrderQuotedHoursLegacyAsync(
        UpdateMaintenanceOrderQuotedHoursLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new UpdateMaintenanceOrderQuotedHoursLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<BillableMaintenanceOrderLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var record = await _dbContext.BillableMaintenanceOrderLegacyRecords
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.Id == request.RecordId, ct);

        if (record is null)
            return Result<BillableMaintenanceOrderLegacyDto>.Failure("Orden de mantenimiento no encontrada.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        record.QuotedHours = request.QuotedHours;
        record.LastHoursUpdatedBy = actor;
        record.LastHoursUpdatedAtUtc = DateTime.UtcNow;
        record.UpdatedBy = actor;
        record.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<BillableMaintenanceOrderLegacyDto>.Success(MapBillableMaintToDto(record));
    }

    public async Task<Result<SendMaintenanceOrdersToBillingResultLegacyDto>> SendMaintenanceOrdersToBillingLegacyAsync(
        SendMaintenanceOrdersToBillingLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<SendMaintenanceOrdersToBillingResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if (request.RecordIds is null || request.RecordIds.Count == 0)
            return Result<SendMaintenanceOrdersToBillingResultLegacyDto>.Failure(
                "Debe de seleccionar al menos una orden de mtto para facturar",
                "EMPTY_BILLING_SELECTION");

        var mode = string.IsNullOrWhiteSpace(request.BillingMode)
            ? "v2"
            : request.BillingMode.Trim().ToLowerInvariant();

        if (mode != "todos" && mode != "unoauno" && mode != "v2")
            return Result<SendMaintenanceOrdersToBillingResultLegacyDto>.Failure(
                "Modo de facturacion no soportado. Use todos, unoauno o v2.",
                "VALIDATION_ERROR");

        if (mode == "todos" && (!request.ClientId.HasValue || request.ClientId.Value <= 0))
            return Result<SendMaintenanceOrdersToBillingResultLegacyDto>.Failure(
                "Para mandar a facturar es necesario seleccionar un CLIENTE, por favor seleccione un cliente e intentelo nuevamente.",
                "MISSING_CLIENT_FOR_MASTER_BILLING");

        var distinctIds = request.RecordIds.Where(id => id > 0).Distinct().ToList();
        if (distinctIds.Count == 0)
            return Result<SendMaintenanceOrdersToBillingResultLegacyDto>.Failure(
                "Debe de seleccionar al menos una orden de mtto para facturar",
                "EMPTY_BILLING_SELECTION");

        var orders = await _dbContext.BillableMaintenanceOrderLegacyRecords
            .Where(r => r.CompanyId == request.CompanyId && distinctIds.Contains(r.Id))
            .OrderBy(r => r.MaintenanceOrderId)
            .ToListAsync(ct);

        if (orders.Count == 0)
            return Result<SendMaintenanceOrdersToBillingResultLegacyDto>.Failure(
                "No se encontraron ordenes de mantenimiento para facturar.",
                "NOT_FOUND");

        if (orders.Any(o => o.BillingStatus == "FACTURADO" || o.GeneratedInvoiceId.HasValue))
            return Result<SendMaintenanceOrdersToBillingResultLegacyDto>.Failure(
                "Al menos una orden seleccionada ya se encuentra facturada.",
                "ALREADY_BILLED");

        var nextInvoiceId = (await _dbContext.BillableMaintenanceOrderLegacyRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == request.CompanyId && r.GeneratedInvoiceId != null)
            .MaxAsync(r => (int?)r.GeneratedInvoiceId, ct) ?? 1000) + 1;

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var generatedIds = new List<int>();

        if (mode == "todos")
        {
            generatedIds.Add(nextInvoiceId);
            foreach (var order in orders)
            {
                order.GeneratedInvoiceId = nextInvoiceId;
                order.GeneratedInvoiceFolio = $"FAC-MTT-{nextInvoiceId}";
                order.BillingStatus = "FACTURADO";
                order.BillingMode = "todos";
                if (request.ClientId.HasValue && request.ClientId.Value > 0 && order.ClientId <= 0)
                    order.ClientId = request.ClientId.Value;
                order.UpdatedBy = actor;
                order.UpdatedAtUtc = now;
            }
        }
        else
        {
            foreach (var order in orders)
            {
                var invoiceId = nextInvoiceId++;
                generatedIds.Add(invoiceId);
                order.GeneratedInvoiceId = invoiceId;
                order.GeneratedInvoiceFolio = $"FAC-MTT-{invoiceId}";
                order.BillingStatus = "FACTURADO";
                order.BillingMode = mode;
                order.UpdatedBy = actor;
                order.UpdatedAtUtc = now;
            }
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<SendMaintenanceOrdersToBillingResultLegacyDto>.Success(
            new SendMaintenanceOrdersToBillingResultLegacyDto(
                orders.Count,
                generatedIds,
                orders.Select(MapBillableMaintToDto).ToList()));
    }

    private IQueryable<BillableMaintenanceOrderLegacyRecord> BuildBillableMaintenanceQuery(
        int companyId,
        DateTime? startDateUtc,
        DateTime? endDateUtc,
        bool pendingOnly)
    {
        var today = DateTime.UtcNow.Date;
        var start = startDateUtc?.Date ?? new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = endDateUtc?.Date ?? today.AddDays(1);
        var endExclusive = end.AddDays(1);

        var query = _dbContext.BillableMaintenanceOrderLegacyRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && r.OrderDateUtc >= start && r.OrderDateUtc < endExclusive);

        if (pendingOnly)
            query = query.Where(r => r.BillingStatus == "PENDIENTE" && r.GeneratedInvoiceId == null);

        return query;
    }

    private static BillableMaintenanceOrderLegacyDto MapBillableMaintToDto(BillableMaintenanceOrderLegacyRecord r) => new(
        r.Id, r.CompanyId, r.MaintenanceOrderId, r.EconomicNumber, r.WorkshopName, r.ClientId,
        r.ClientName, r.IsExternalClient, r.OrderDateUtc, r.QuotedHours, r.LaborAndPartsTotal,
        r.BillingStatus, r.GeneratedInvoiceId, r.GeneratedInvoiceFolio, r.BillingMode);
}
