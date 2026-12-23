using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.DriverTravelExpenses.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class DriverTravelExpenseService
{
    public async Task<ExpenseProofLegacyResultDto> SaveExpenseProofLegacyAsync(
        SaveExpenseProofLegacyRequest request,
        int companyId,
        CancellationToken ct = default)
    {
        var performer = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        TravelExpenseProof entity;
        if (request.Id > 0)
        {
            var existing = await _context.TravelExpenseProofs
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (existing == null)
            {
                var errMsg = request.SinViaje ? "No se pudo guardar, por favor contacte a soporte" : "No se encontró el gasto.";
                return new ExpenseProofLegacyResultDto(0, 0, 0, 0, 0, 0, null, errMsg, []);
            }

            if (request.SinViaje && existing.Status == ExpenseProofStatus.AUTORIZADO_CONTABILIDAD)
            {
                return new ExpenseProofLegacyResultDto(
                    existing.Id, existing.Subtotal, existing.IvaAmount, existing.IvaRetentionAmount,
                    existing.OtherTaxesAmount, existing.TotalAmount, existing.FiscalUuid,
                    "No se pudo guardar, por favor contacte a soporte", []);
            }

            entity = existing;
        }
        else
        {
            entity = new TravelExpenseProof
            {
                CompanyId = companyId,
                DriverTravelAdvanceId = request.DriverTravelAdvanceId,
                Status = ExpenseProofStatus.REGISTRADO,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _context.TravelExpenseProofs.Add(entity);
        }

        entity.ExpenseConceptId = request.ExpenseConceptId;
        entity.AssignmentOrderId = request.AssignmentOrderId;
        entity.OperatorId = request.OperatorId;
        entity.UnitId = request.UnitId;
        entity.IsWithoutTrip = request.SinViaje;
        entity.TaxExempt = request.Exento;
        entity.DocumentType = string.IsNullOrWhiteSpace(request.TipoDocumento) ? "FACTURA" : request.TipoDocumento.Trim();
        entity.DocumentFolio = request.FolioDocumento?.Trim() ?? string.Empty;
        entity.DocumentDateUtc = request.Fecha == default ? DateTime.UtcNow : request.Fecha;
        entity.SupplierRfc = request.ProveedorRfc?.Trim();
        entity.SupplierName = request.ProveedorNombre?.Trim();
        entity.Observations = request.Observaciones?.Trim();
        entity.Subtotal = Math.Round(request.SubTotal, 2, MidpointRounding.AwayFromZero);
        entity.TotalAmount = Math.Round(request.Neto, 2, MidpointRounding.AwayFromZero);
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = performer;

        await _context.SaveChangesAsync(ct);

        var taxes = await LoadProofTaxLinesAsync(entity.Id, companyId, ct);
        var msg = request.SinViaje ? "Guardado Correctamente" : $" Gasto {entity.Id} Guardado.";

        return new ExpenseProofLegacyResultDto(
            entity.Id,
            entity.Subtotal,
            entity.IvaAmount,
            entity.IvaRetentionAmount,
            entity.OtherTaxesAmount,
            entity.TotalAmount,
            entity.FiscalUuid,
            msg,
            taxes);
    }

    public async Task<string> DeleteExpenseProofLegacyAsync(
        int proofId,
        bool isWithoutTrip,
        string? user,
        int companyId,
        CancellationToken ct = default)
    {
        if (proofId <= 0)
            return isWithoutTrip ? "No se pudo eliminar, por favor contacte a soporte" : "No se encontró el gasto.";

        var existing = await _context.TravelExpenseProofs
            .FirstOrDefaultAsync(x => x.Id == proofId && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (existing == null)
            return isWithoutTrip ? "No se pudo eliminar, por favor contacte a soporte" : "No se encontró el gasto.";

        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = performer;

        await _context.SaveChangesAsync(ct);
        return isWithoutTrip ? "Eliminado Correctamente" : $" Tipo de Gasto {proofId} Eliminado.";
    }

    public async Task<string> UnlinkCfdiFromExpenseProofAsync(
        int proofId,
        string? user,
        int companyId,
        CancellationToken ct = default)
    {
        var existing = await _context.TravelExpenseProofs
            .FirstOrDefaultAsync(x => x.Id == proofId && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (existing == null)
            return "No se encontró el gasto.";

        existing.FiscalUuid = null;
        existing.UpdatedAtUtc = DateTime.UtcNow;
        existing.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _context.SaveChangesAsync(ct);
        return " Tipo de Gasto Desligado CFDI.";
    }

    public async Task<(bool Success, string Message, ExpenseProofTaxLineDto? TaxLine)> AddExpenseProofTaxLineAsync(
        AddExpenseProofTaxRequest request,
        int companyId,
        CancellationToken ct = default)
    {
        var proof = await _context.TravelExpenseProofs
            .FirstOrDefaultAsync(x => x.Id == request.TravelExpenseProofId && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (proof == null)
            return (false, "El registro no fue actualizado! intente mas tarde o llame a soporte por favor.", null);

        decimal taxAmount = request.Importe ?? 0m;
        if (!request.Importe.HasValue && request.NetoBase is > 0m)
        {
            var neto = request.NetoBase.Value;
            taxAmount = Math.Round((neto / (1m + request.Porcentaje / 100m)) * (request.Porcentaje / 100m), 2, MidpointRounding.AwayFromZero);
        }

        var taxItem = new TravelExpenseProofTaxItem
        {
            CompanyId = companyId,
            TravelExpenseProofId = proof.Id,
            TaxType = string.IsNullOrWhiteSpace(request.TipoImpuesto) ? "IVA" : request.TipoImpuesto.Trim().ToUpperInvariant(),
            ChargeSign = request.Cargo == -1 ? -1 : 1,
            RatePercentage = request.Porcentaje,
            TaxAmount = Math.Round(taxAmount, 2, MidpointRounding.AwayFromZero),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
        };

        _context.TravelExpenseProofTaxItems.Add(taxItem);
        await _context.SaveChangesAsync(ct);

        await RecalculateProofTaxTotalsAsync(proof, companyId, ct);

        var dto = new ExpenseProofTaxLineDto(taxItem.Id, taxItem.TravelExpenseProofId, taxItem.TaxType, taxItem.ChargeSign, taxItem.RatePercentage, taxItem.TaxAmount);
        return (true, $"Impuesto {taxItem.Id} Guardado", dto);
    }

    public async Task<(bool Success, string Message)> DeleteExpenseProofTaxLineAsync(
        int taxLineId,
        string? user,
        int companyId,
        CancellationToken ct = default)
    {
        var taxItem = await _context.TravelExpenseProofTaxItems
            .FirstOrDefaultAsync(x => x.Id == taxLineId && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (taxItem == null)
            return (false, "No se Puede Eliminar Impuesto.");

        taxItem.IsDeleted = true;
        taxItem.DeletedAtUtc = DateTime.UtcNow;
        taxItem.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);

        var proof = await _context.TravelExpenseProofs
            .FirstOrDefaultAsync(x => x.Id == taxItem.TravelExpenseProofId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (proof != null)
            await RecalculateProofTaxTotalsAsync(proof, companyId, ct);

        return (true, $"El registro <b>{taxLineId}</b> fue Cancelado!.");
    }

    private async Task RecalculateProofTaxTotalsAsync(TravelExpenseProof proof, int companyId, CancellationToken ct)
    {
        var activeTaxes = await _context.TravelExpenseProofTaxItems
            .Where(x => x.TravelExpenseProofId == proof.Id && x.CompanyId == companyId && !x.IsDeleted)
            .ToListAsync(ct);

        proof.IvaAmount = activeTaxes.Where(t => t.TaxType == "IVA" && t.ChargeSign >= 0).Sum(t => t.TaxAmount);
        proof.IvaRetentionAmount = activeTaxes.Where(t => t.TaxType == "IVA" && t.ChargeSign < 0 || t.TaxType == "RETIVA").Sum(t => t.TaxAmount);
        proof.OtherTaxesAmount = activeTaxes.Where(t => t.TaxType != "IVA" && t.TaxType != "RETIVA").Sum(t => t.TaxAmount);
        await _context.SaveChangesAsync(ct);
    }

    private async Task<List<ExpenseProofTaxLineDto>> LoadProofTaxLinesAsync(int proofId, int companyId, CancellationToken ct)
    {
        return await _context.TravelExpenseProofTaxItems
            .AsNoTracking()
            .Where(x => x.TravelExpenseProofId == proofId && x.CompanyId == companyId && !x.IsDeleted)
            .Select(x => new ExpenseProofTaxLineDto(x.Id, x.TravelExpenseProofId, x.TaxType, x.ChargeSign, x.RatePercentage, x.TaxAmount))
            .ToListAsync(ct);
    }
}
