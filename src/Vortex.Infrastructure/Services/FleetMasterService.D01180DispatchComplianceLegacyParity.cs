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

public partial class FleetMasterService
{
    public async Task<Result<List<DispatchComplianceOrderLegacyDto>>> QueryDispatchComplianceOrdersLegacyAsync(
        int companyId,
        string? orderFolio = null,
        string? dispatchStatus = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<DispatchComplianceOrderLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.DispatchComplianceOrderLegacyRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(orderFolio))
        {
            var f = orderFolio.Trim().ToUpperInvariant();
            query = query.Where(r => r.OrderFolio != null && r.OrderFolio.ToUpper().Contains(f));
        }

        if (!string.IsNullOrWhiteSpace(dispatchStatus))
        {
            var st = dispatchStatus.Trim().ToUpperInvariant();
            if (st != "TODOS" && st != "ALL")
                query = query.Where(r => r.DispatchStatus != null && r.DispatchStatus.ToUpper() == st);
        }

        var rows = await query.OrderByDescending(r => r.Id).ToListAsync(ct);
        return Result<List<DispatchComplianceOrderLegacyDto>>.Success(
            rows.Select(MapDispatchComplianceToDto).ToList());
    }

    public async Task<Result<DispatchComplianceOrderLegacyDto>> SaveDispatchComplianceOrderLegacyAsync(
        SaveDispatchComplianceOrderLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SaveDispatchComplianceOrderLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<DispatchComplianceOrderLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var folio = request.OrderFolio.Trim().ToUpperInvariant();
        var existing = await _context.DispatchComplianceOrderLegacyRecords
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.OrderFolio == folio, ct);

        if (existing is null)
        {
            existing = new DispatchComplianceOrderLegacyRecord
            {
                CompanyId = request.CompanyId,
                OrderFolio = folio,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _context.DispatchComplianceOrderLegacyRecords.Add(existing);
        }

        existing.ClientId = request.ClientId;
        existing.Operator1Name = (request.Operator1Name ?? string.Empty).Trim();
        existing.Operator2Name = (request.Operator2Name ?? string.Empty).Trim();
        existing.Trailer1Ref = (request.Trailer1Ref ?? string.Empty).Trim();
        existing.IsDelinquentClient = request.IsDelinquentClient;
        existing.RequiresUsaInvoiceBeforeDispatch = request.RequiresUsaInvoiceBeforeDispatch;
        existing.HasUsaInvoice = request.HasUsaInvoice;
        existing.WorkerDocsStatus = string.IsNullOrWhiteSpace(request.WorkerDocsStatus) ? "VIGENTE" : request.WorkerDocsStatus.Trim().ToUpperInvariant();
        existing.UnitDocsExpired = request.UnitDocsExpired;
        existing.UnitMissingInciso = request.UnitMissingInciso;
        existing.MissingBookingRef = request.MissingBookingRef;
        existing.UnitPreventiveOverdue = request.UnitPreventiveOverdue;
        existing.OperatorMissingBaseLink = request.OperatorMissingBaseLink;
        existing.PriorTripMissingDocsCount = request.PriorTripMissingDocsCount;
        existing.SkipTimbradoOnDispatch = request.SkipTimbradoOnDispatch;
        existing.UpdatedBy = actor;
        existing.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<DispatchComplianceOrderLegacyDto>.Success(MapDispatchComplianceToDto(existing));
    }

    public async Task<Result<DispatchComplianceOrderLegacyDto>> ClearDispatchResourceLegacyAsync(
        int companyId,
        int recordId,
        string resourceType,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<DispatchComplianceOrderLegacyDto>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var row = await _context.DispatchComplianceOrderLegacyRecords
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == recordId, ct);
        if (row is null)
            return Result<DispatchComplianceOrderLegacyDto>.Failure("Registro de despacho no encontrado.", "NOT_FOUND");

        var kind = string.IsNullOrWhiteSpace(resourceType) ? string.Empty : resourceType.Trim().ToUpperInvariant();
        switch (kind)
        {
            case "OPERADOR_1":
                row.Operator1Name = string.Empty;
                break;
            case "OPERADOR_2":
                row.Operator2Name = string.Empty;
                break;
            case "REMOLQUES":
                row.Trailer1Ref = string.Empty;
                break;
            default:
                return Result<DispatchComplianceOrderLegacyDto>.Failure("Tipo de recurso no valido.", "VALIDATION_ERROR");
        }

        row.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        row.UpdatedAtUtc = DateTime.UtcNow;
        await _context.SaveChangesAsync(ct);
        return Result<DispatchComplianceOrderLegacyDto>.Success(MapDispatchComplianceToDto(row));
    }

    public async Task<Result<ExecuteCompliantDispatchResultLegacyDto>> ExecuteCompliantDispatchLegacyAsync(
        ExecuteCompliantDispatchLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.RecordId <= 0)
            return Result<ExecuteCompliantDispatchResultLegacyDto>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var row = await _context.DispatchComplianceOrderLegacyRecords
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.Id == request.RecordId, ct);
        if (row is null)
            return Result<ExecuteCompliantDispatchResultLegacyDto>.Failure("Registro de despacho no encontrado.", "NOT_FOUND");

        if (row.IsDelinquentClient)
            return Result<ExecuteCompliantDispatchResultLegacyDto>.Failure(
                "No está permitido generar el despacho por ser cliente MOROSO.",
                "CLIENT_DELINQUENT_MOROSO");

        if (row.RequiresUsaInvoiceBeforeDispatch && !row.HasUsaInvoice)
            return Result<ExecuteCompliantDispatchResultLegacyDto>.Failure(
                "El pedido no cuenta con Factura USA generada para poder generar este movimiento.",
                "MISSING_USA_INVOICE_B1");

        if (string.Equals(row.WorkerDocsStatus, "VENCIDO", StringComparison.OrdinalIgnoreCase))
            return Result<ExecuteCompliantDispatchResultLegacyDto>.Failure(
                "El trabajador tiene documentos vencidos.",
                "WORKER_DOCS_EXPIRED");

        if (request.ValidateInciso && row.UnitMissingInciso)
            return Result<ExecuteCompliantDispatchResultLegacyDto>.Failure(
                "ALERTA: la unidad no cuenta con un inciso capturado.",
                "MISSING_INCISO_ON_UNIT");

        if (request.ValidateBookingRef && row.MissingBookingRef)
            return Result<ExecuteCompliantDispatchResultLegacyDto>.Failure(
                "Para despachar, debe capturar el campo ReferenciaBoking del pedido.",
                "MISSING_BOOKING_REF");

        if (row.UnitPreventiveOverdue)
            return Result<ExecuteCompliantDispatchResultLegacyDto>.Failure(
                "La unidad con la que se intenta despachar tiene mantenimiento preventivo pasado.",
                "PREVENTIVE_MAINTENANCE_OVERDUE");

        if (row.OperatorMissingBaseLink)
            return Result<ExecuteCompliantDispatchResultLegacyDto>.Failure(
                "El operador no esta ligado a la base operativa requerida.",
                "OPERATOR_MISSING_BASE_LINK");

        if (row.UnitDocsExpired)
            return Result<ExecuteCompliantDispatchResultLegacyDto>.Failure(
                "Hay unidades o remolques con documentos vencidos.",
                "UNIT_OR_TRAILER_DOCS_EXPIRED");

        if (request.ValidatePriorTripDocs && row.PriorTripMissingDocsCount > 0)
            return Result<ExecuteCompliantDispatchResultLegacyDto>.Failure(
                "La unidad tiene entrega de documentos pendiente del viaje anterior.",
                "PRIOR_TRIP_DOCS_PENDING");

        if (string.IsNullOrWhiteSpace(row.Operator1Name))
            return Result<ExecuteCompliantDispatchResultLegacyDto>.Failure(
                $"No hay asignado un operador para despachar el pedido {row.OrderFolio} en un viaje.",
                "MISSING_OPERATOR_FOR_DISPATCH");

        var warnings = new List<string>();
        if (string.Equals(row.WorkerDocsStatus, "ADVERTENCIA_1", StringComparison.OrdinalIgnoreCase)
            || string.Equals(row.WorkerDocsStatus, "ADVERTENCIA_2", StringComparison.OrdinalIgnoreCase))
        {
            warnings.Add($"Vigencia de documento del operador en estado {row.WorkerDocsStatus}.");
        }

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        row.DispatchStatus = request.IsReembarque ? "REEMBARQUE" : "DESPACHADO";
        if (request.IsReembarque)
            row.ReembarqueInheritedAtUtc = now;
        row.UpdatedBy = actor;
        row.UpdatedAtUtc = now;

        await _context.SaveChangesAsync(ct);

        return Result<ExecuteCompliantDispatchResultLegacyDto>.Success(
            new ExecuteCompliantDispatchResultLegacyDto(
                row.Id,
                row.DispatchStatus,
                StampedCartaPorte: !row.SkipTimbradoOnDispatch,
                InheritedReembarqueFields: request.IsReembarque,
                warnings,
                "Despacho ejecutado correctamente."));
    }

    public async Task<Result<GenerateConsolidatedMultiOrderTripResultLegacyDto>> GenerateConsolidatedMultiOrderTripLegacyAsync(
        GenerateConsolidatedMultiOrderTripLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<GenerateConsolidatedMultiOrderTripResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var distinctIds = request.OrderRecordIds?.Where(id => id > 0).Distinct().ToList() ?? new List<int>();
        if (distinctIds.Count == 0)
            return Result<GenerateConsolidatedMultiOrderTripResultLegacyDto>.Failure(
                "Debe seleccionar al menos un pedido para generar el layout.",
                "EMPTY_CONSOLIDATION_SELECTION");

        var orders = await _context.DispatchComplianceOrderLegacyRecords
            .Where(r => r.CompanyId == request.CompanyId && distinctIds.Contains(r.Id))
            .ToListAsync(ct);

        if (orders.Count == 0)
            return Result<GenerateConsolidatedMultiOrderTripResultLegacyDto>.Failure("Pedidos no encontrados.", "NOT_FOUND");

        var nextTripId = (await _context.DispatchComplianceOrderLegacyRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == request.CompanyId && r.ConsolidatedTripId != null)
            .MaxAsync(r => (int?)r.ConsolidatedTripId, ct) ?? 8000) + 1;

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        foreach (var order in orders)
        {
            order.ConsolidatedTripId = nextTripId;
            order.DispatchStatus = "DESPACHADO";
            order.UpdatedBy = actor;
            order.UpdatedAtUtc = now;
        }

        await _context.SaveChangesAsync(ct);
        return Result<GenerateConsolidatedMultiOrderTripResultLegacyDto>.Success(
            new GenerateConsolidatedMultiOrderTripResultLegacyDto(nextTripId, orders.Count, "Viaje Generado."));
    }

    private static DispatchComplianceOrderLegacyDto MapDispatchComplianceToDto(DispatchComplianceOrderLegacyRecord r) => new(
        r.Id, r.CompanyId, r.OrderFolio, r.ClientId, r.IsDelinquentClient,
        r.RequiresUsaInvoiceBeforeDispatch, r.HasUsaInvoice, r.WorkerDocsStatus,
        r.UnitDocsExpired, r.UnitMissingInciso, r.MissingBookingRef, r.UnitPreventiveOverdue,
        r.OperatorMissingBaseLink, r.PriorTripMissingDocsCount, r.SkipTimbradoOnDispatch,
        r.ConsolidatedTripId, r.Operator1Name, r.Operator2Name, r.Trailer1Ref,
        r.DispatchStatus, r.ReembarqueInheritedAtUtc);
}
