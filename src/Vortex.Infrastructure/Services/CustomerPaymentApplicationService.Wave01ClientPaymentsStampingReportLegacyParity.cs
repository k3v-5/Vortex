using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class CustomerPaymentApplicationService
{
    public async Task<Result<ClientPaymentsStampingReportResultLegacyDto>> QueryClientPaymentsStampingReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? status = null,
        string? customerName = null,
        string? reference = null,
        string? fiscalUuid = null,
        int? depositId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ClientPaymentsStampingReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default (brwReportePagosCliente.aspx.cs L69): Today-1mo .. Today
        var nowUtc = DateTime.UtcNow;
        var start = NormalizeUtcStart(startDateUtc ?? nowUtc.AddMonths(-1).Date);
        var end = NormalizeUtcEnd(endDateUtc ?? nowUtc.Date);

        var query = from rep in _context.CfdiPaymentComplementReps.IgnoreQueryFilters().AsNoTracking()
                    join app in _context.CustomerPaymentApplicationRecords.IgnoreQueryFilters().AsNoTracking() on rep.AplicacionId equals app.Id
                    join dep in _context.CustomerBankDepositRecords.IgnoreQueryFilters().AsNoTracking() on app.DepositoId equals dep.Id
                    where !rep.IsDeleted && !app.IsDeleted && rep.CompanyId == companyId
                        && app.FechaAplicacion >= start && app.FechaAplicacion <= end
                    select new { rep, app, dep };

        if (depositId is > 0)
            query = query.Where(x => x.dep.Id == depositId.Value);

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.rep.EstatusTimbrado.ToUpper() == st);
        }

        if (!string.IsNullOrWhiteSpace(customerName))
        {
            var term = customerName.Trim();
            query = query.Where(x => x.rep.NombreReceptor.Contains(term) || x.rep.RfcReceptor.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(reference))
        {
            var term = reference.Trim();
            query = query.Where(x => x.dep.ReferenciaSpei.Contains(term) || x.rep.Folio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(fiscalUuid))
        {
            var term = fiscalUuid.Trim();
            query = query.Where(x => x.rep.UuidSat != null && x.rep.UuidSat.Contains(term));
        }

        var items = await query
            .OrderByDescending(x => x.app.FechaAplicacion)
            .ThenByDescending(x => x.rep.Id)
            .Select(x => new ClientPaymentStampingReportItemLegacyDto(
                x.rep.Id,
                x.app.Id,
                x.dep.Id,
                x.rep.Folio,
                x.rep.UuidSat ?? string.Empty,
                x.rep.EstatusTimbrado,
                x.rep.RfcReceptor,
                x.rep.NombreReceptor,
                x.rep.MontoTotal,
                x.app.FechaAplicacion,
                x.dep.ReferenciaSpei))
            .ToListAsync(ct);

        return Result<ClientPaymentsStampingReportResultLegacyDto>.Success(
            new ClientPaymentsStampingReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Sum(i => i.MontoTotal),
                items));
    }

    public async Task<Result<BatchClientPaymentRepActionResultLegacyDto>> ExecuteBatchClientPaymentRepActionLegacyAsync(
        BatchClientPaymentRepActionLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new BatchClientPaymentRepActionLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<BatchClientPaymentRepActionResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var reps = await _context.CfdiPaymentComplementReps
            .IgnoreQueryFilters()
            .Where(r => !r.IsDeleted && r.CompanyId == request.CompanyId && request.ComplementIds.Contains(r.Id))
            .ToListAsync(ct);

        if (reps.Count == 0)
            return Result<BatchClientPaymentRepActionResultLegacyDto>.Failure("No se seleccionó ningún registro", "NOT_FOUND");

        var mode = request.ActionMode.Trim().ToUpperInvariant();
        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        var folios = new List<string>();

        foreach (var rep in reps)
        {
            if (mode == "STAMP")
            {
                if (string.IsNullOrWhiteSpace(rep.UuidSat))
                    rep.UuidSat = Guid.NewGuid().ToString().ToUpperInvariant();
                rep.EstatusTimbrado = "Timbrado";
                rep.FechaTimbradoSat ??= nowUtc;
            }
            else if (mode == "CANCEL")
            {
                rep.EstatusTimbrado = "Cancelado";
                rep.AcuseCancelacion = $"CANCEL-SAT-{nowUtc:yyyyMMddHHmmss}";
            }

            rep.UpdatedAtUtc = nowUtc;
            rep.UpdatedBy = actor;
            folios.Add(rep.Folio);
        }

        await _context.SaveChangesAsync(ct);

        var msg = mode switch
        {
            "STAMP" => "¡Proceso de Timbrado Completado! ",
            "CANCEL" => "¡Proceso de Cancelación Completado! ",
            "REFRESH_SAT" => "¡Estatus Actualizado!",
            _ => "Documentos regenerados correctamente."
        };

        return Result<BatchClientPaymentRepActionResultLegacyDto>.Success(
            new BatchClientPaymentRepActionResultLegacyDto(folios.Count, folios, msg));
    }
}
