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

public partial class InvoiceService
{
    public async Task<Result<PendingVinBillingQueryResultLegacyDto>> QueryPendingVinBillingQueueLegacyAsync(
        int companyId,
        int? clienteId = null,
        string? corridorType = null,
        string? distributorName = null,
        string? folioBitacora = null,
        int? idOrdenOperativa = null,
        string? vin = null,
        string? originCity = null,
        string? destinationCity = null,
        bool includePreInvoiced = false,
        int maxRows = 1000,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PendingVinBillingQueryResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.PendingVinBillingQueueRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!includePreInvoiced)
            query = query.Where(x => x.PreInvoiceFolio == null || x.PreInvoiceFolio <= 0);

        if (clienteId is > 0)
            query = query.Where(x => x.ClienteId == clienteId.Value);

        if (!string.IsNullOrWhiteSpace(corridorType))
            query = query.Where(x => x.CorridorType.Contains(corridorType.Trim()));

        if (!string.IsNullOrWhiteSpace(distributorName))
            query = query.Where(x => x.DistributorName.Contains(distributorName.Trim()));

        if (!string.IsNullOrWhiteSpace(folioBitacora))
            query = query.Where(x => x.FolioBitacora.Contains(folioBitacora.Trim()));

        if (idOrdenOperativa is > 0)
            query = query.Where(x => x.IdOrdenOperativa == idOrdenOperativa.Value);

        if (!string.IsNullOrWhiteSpace(vin))
            query = query.Where(x => x.Vin.Contains(vin.Trim()));

        if (!string.IsNullOrWhiteSpace(originCity))
            query = query.Where(x => x.LocalidadOrigen.Contains(originCity.Trim()));

        if (!string.IsNullOrWhiteSpace(destinationCity))
            query = query.Where(x => x.LocalidadDestino.Contains(destinationCity.Trim()));

        var safeMaxRows = Math.Clamp(maxRows, 1, 2000);
        var rows = await query
            .OrderByDescending(x => x.FechaOrdenUtc)
            .ThenBy(x => x.FolioBitacora)
            .Take(safeMaxRows)
            .ToListAsync(ct);

        var dtos = rows.Select(MapPendingVinDto).ToList();
        return Result<PendingVinBillingQueryResultLegacyDto>.Success(new PendingVinBillingQueryResultLegacyDto(
            dtos.Count,
            dtos.Sum(d => d.Importe),
            dtos.Sum(d => d.KmCliente),
            dtos));
    }

    public async Task<Result<PendingVinBillingItemLegacyDto>> UpsertPendingVinBillingItemLegacyAsync(
        UpsertPendingVinBillingItemLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertPendingVinBillingItemLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PendingVinBillingItemLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        PendingVinBillingQueueRecord entity;
        if (request.Id > 0)
        {
            var existing = await _context.PendingVinBillingQueueRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<PendingVinBillingItemLegacyDto>.Failure($"Registro VIN #{request.Id} no encontrado.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new PendingVinBillingQueueRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = "SYSTEM"
            };
            _context.PendingVinBillingQueueRecords.Add(entity);
        }

        entity.ClienteId = request.ClienteId;
        entity.ClienteFactura = request.ClienteFactura.Trim();
        entity.CorridorType = request.CorridorType.Trim().ToUpperInvariant();
        entity.DistributorName = request.DistributorName.Trim();
        entity.FolioBitacora = request.FolioBitacora.Trim();
        entity.IdOrdenOperativa = request.IdOrdenOperativa;
        entity.FechaOrdenUtc = request.FechaOrdenUtc;
        entity.LocalidadOrigen = request.LocalidadOrigen.Trim();
        entity.LocalidadDestino = request.LocalidadDestino.Trim();
        entity.UltimoDestino = request.UltimoDestino.Trim();
        entity.Referencia = request.Referencia.Trim();
        entity.IdVin = request.IdVin;
        entity.Vin = request.Vin.Trim().ToUpperInvariant();
        entity.Importe = decimal.Round(request.Importe, 4);
        entity.Moneda = string.IsNullOrWhiteSpace(request.Moneda) ? "MXN" : request.Moneda.Trim().ToUpperInvariant();
        entity.KmCliente = decimal.Round(request.KmCliente, 4);
        entity.TarifaRutaMostrar = request.TarifaRutaMostrar.Trim();
        entity.CartaPorteFolio = request.CartaPorteFolio.Trim();
        entity.UpdatedBy = "SYSTEM";

        await _context.SaveChangesAsync(ct);
        return Result<PendingVinBillingItemLegacyDto>.Success(MapPendingVinDto(entity));
    }

    public async Task<Result<GeneratePreInvoiceFromPendingVinsLegacyResultDto>> GeneratePreInvoiceFromPendingVinsLegacyAsync(
        GeneratePreInvoiceFromPendingVinsLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new GeneratePreInvoiceFromPendingVinsLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<GeneratePreInvoiceFromPendingVinsLegacyResultDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var distinctVinIds = request.VinIds.Distinct().ToList();
        var items = await _context.PendingVinBillingQueueRecords
            .Where(x => x.CompanyId == request.CompanyId
                && x.ClienteId == request.ClienteId
                && distinctVinIds.Contains(x.IdVin)
                && (x.PreInvoiceFolio == null || x.PreInvoiceFolio <= 0)
                && !x.IsDeleted)
            .ToListAsync(ct);

        if (items.Count == 0)
            return Result<GeneratePreInvoiceFromPendingVinsLegacyResultDto>.Failure("No se pudo facturar, verifique su selección de vines por favor.", "NO_ELIGIBLE_VINS");

        var maxExistingFolio = await _context.PendingVinBillingQueueRecords
            .Where(x => x.CompanyId == request.CompanyId && x.PreInvoiceFolio != null && !x.IsDeleted)
            .MaxAsync(x => (int?)x.PreInvoiceFolio, ct) ?? 1000;
        var nextFolio = maxExistingFolio + 1;
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        foreach (var item in items)
        {
            item.PreInvoiceFolio = nextFolio;
            item.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<GeneratePreInvoiceFromPendingVinsLegacyResultDto>.Success(new GeneratePreInvoiceFromPendingVinsLegacyResultDto(
            nextFolio,
            items.Count,
            items.Sum(i => i.Importe)));
    }

    public async Task<Result<int>> RecalculatePendingVinTariffsLegacyAsync(
        RecalculatePendingVinTariffsLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new RecalculatePendingVinTariffsLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var distinctVinIds = request.VinIds.Distinct().ToList();
        var items = await _context.PendingVinBillingQueueRecords
            .Where(x => x.CompanyId == request.CompanyId
                && distinctVinIds.Contains(x.IdVin)
                && (x.PreInvoiceFolio == null || x.PreInvoiceFolio <= 0)
                && !x.IsDeleted)
            .ToListAsync(ct);

        if (items.Count == 0)
            return Result<int>.Failure("Verifique su selección de vines por favor.", "NO_ELIGIBLE_VINS");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        foreach (var item in items)
        {
            item.Importe = decimal.Round(item.Importe * request.MultiplierFactor, 4);
            item.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(items.Count);
    }

    public async Task<Result<MatchUploadedVinsLegacyResultDto>> MatchUploadedVinsLegacyAsync(
        MatchUploadedVinsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.ClienteId <= 0)
            return Result<MatchUploadedVinsLegacyResultDto>.Failure("CompanyId y ClienteId son obligatorios.", "VALIDATION_ERROR");

        var normalizedInput = (request.UploadedVins ?? new List<string>())
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .Select(v => v.Trim().ToUpperInvariant())
            .ToList();

        var unbilledForClient = await _context.PendingVinBillingQueueRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == request.CompanyId
                && x.ClienteId == request.ClienteId
                && (x.PreInvoiceFolio == null || x.PreInvoiceFolio <= 0)
                && !x.IsDeleted)
            .ToListAsync(ct);

        var foundIds = new List<int>();
        var foundVins = new List<string>();
        var duplicateVins = new List<string>();
        var notFoundVins = new List<string>();

        foreach (var vin in normalizedInput)
        {
            var matches = unbilledForClient.Where(r => r.Vin == vin).ToList();
            if (matches.Count == 0)
            {
                notFoundVins.Add(vin);
                continue;
            }

            foundVins.Add(vin);
            if (matches.Count > 1)
                duplicateVins.Add(vin);

            foreach (var m in matches)
                foundIds.Add(m.IdVin);
        }

        return Result<MatchUploadedVinsLegacyResultDto>.Success(new MatchUploadedVinsLegacyResultDto(
            normalizedInput.Count,
            foundIds.Distinct().ToList(),
            foundVins.Distinct().ToList(),
            duplicateVins.Distinct().ToList(),
            notFoundVins.Distinct().ToList()));
    }

    private static PendingVinBillingItemLegacyDto MapPendingVinDto(PendingVinBillingQueueRecord r) => new(
        r.Id,
        r.CompanyId,
        r.ClienteId,
        r.ClienteFactura,
        r.CorridorType,
        r.DistributorName,
        r.FolioBitacora,
        r.IdOrdenOperativa,
        r.FechaOrdenUtc,
        r.LocalidadOrigen,
        r.LocalidadDestino,
        r.UltimoDestino,
        r.Referencia,
        r.IdVin,
        r.Vin,
        r.Importe,
        r.Moneda,
        r.KmCliente,
        r.TarifaRutaMostrar,
        r.CartaPorteFolio,
        r.PreInvoiceFolio);
}
