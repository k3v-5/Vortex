using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FuelManagementService
{
    public async Task<Result<decimal>> GetTankCurrentVolumeLitersAsync(int tankId)
    {
        var tank = await _context.FuelStorageTanks
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == tankId && !t.IsDeleted);

        if (tank == null)
            return Result<decimal>.Failure("El tanque o almacén de autoconsumo especificado no existe.");

        return Result<decimal>.Success(tank.CurrentVolumeLiters);
    }

    public async Task<Result<AutoconsumoLoadResultDto>> SaveAutoconsumoLoadAsync(SaveAutoconsumoLoadRequest request)
    {
        if (!request.LoadDate.HasValue || request.LoadDate.Value == default)
            return Result<AutoconsumoLoadResultDto>.Failure("La fecha es obligatoria para la carga, por favor seleccione una fecha de carga.");

        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;

        var requiresInvoice = await _context.WorkflowActiveValidationRules
            .AsNoTracking()
            .AnyAsync(r => r.CompanyId == companyId &&
                           r.ValidationRuleCode == "VALIDA_FACTURA_REQUERIDA_CARGAAUTOCONSUMO" &&
                           r.IsActiveForCompany &&
                           !r.IsDeleted);

        if (requiresInvoice &&
            (!request.VendorInvoiceId.HasValue || request.VendorInvoiceId.Value <= 0) &&
            string.IsNullOrWhiteSpace(request.InvoiceFolio))
        {
            return Result<AutoconsumoLoadResultDto>.Failure("La factura es obligatoria para la carga, por favor seleccione una factura.");
        }

        if (request.LitersCharged <= 0)
            return Result<AutoconsumoLoadResultDto>.Failure("Los litros cargados deben ser mayores a 0.");

        var tank = await _context.FuelStorageTanks
            .FirstOrDefaultAsync(t => t.Id == request.TankId && t.CompanyId == companyId && !t.IsDeleted);

        if (tank == null)
            return Result<AutoconsumoLoadResultDto>.Failure("No se pudo generar la Carga, por favor contacte a soporte");

        if (tank.Status == "BLOQUEADO_AGUA")
            return Result<AutoconsumoLoadResultDto>.Failure("No se pueden recibir descargas: el tanque se encuentra bloqueado por contaminación de agua.");

        var performer = string.IsNullOrWhiteSpace(request.RegisteredBy) ? (_tenantContext.CurrentUser ?? "SYSTEM") : request.RegisteredBy.Trim();
        var litersBefore = request.LitersBeforeRefill ?? tank.CurrentVolumeLiters;
        var litersAfter = litersBefore + request.LitersCharged;
        var subtotal = request.SubtotalOverride ?? Math.Round(request.LitersCharged * request.UnitPriceNet, 2);
        var ivaPct = request.IvaPercentage >= 0 ? request.IvaPercentage : 16.0m;
        var ivaAmount = Math.Round(subtotal * (ivaPct / 100m), 2);
        var totalAmount = request.TotalAmountOverride ?? Math.Round(subtotal + ivaAmount + request.IepsAmount, 2);
        var density = request.DensityDiesel > 0 ? request.DensityDiesel : 0.845m;
        var loadDateUtc = DateTime.SpecifyKind(request.LoadDate.Value, DateTimeKind.Utc);

        YardTankRefill refill;
        YardTankRefillFiscalLink? fiscalLink = null;
        decimal previousLiters = 0m;

        if (request.RefillId.HasValue && request.RefillId.Value > 0)
        {
            refill = await _context.YardTankRefills
                .FirstOrDefaultAsync(r => r.Id == request.RefillId.Value && r.CompanyId == companyId && !r.IsDeleted)
                ?? throw new InvalidOperationException("Carga no encontrada.");

            previousLiters = refill.LitersInvoiced;
            fiscalLink = await _context.YardTankRefillFiscalLinks
                .FirstOrDefaultAsync(f => f.YardTankRefillId == refill.Id && f.CompanyId == companyId && !f.IsDeleted);
        }
        else
        {
            refill = new YardTankRefill
            {
                CompanyId = companyId,
                RefillFolio = $"AUTO-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}",
                Status = "CONFIRMADO_INVENTARIO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _context.YardTankRefills.Add(refill);
        }

        refill.TankId = tank.Id;
        refill.TankCode = tank.TankCode;
        refill.VendorId = request.VendorId;
        refill.VendorName = request.VendorName ?? string.Empty;
        refill.VendorRfc = request.VendorRfc ?? string.Empty;
        refill.InvoiceFolio = request.InvoiceFolio ?? string.Empty;
        refill.InvoiceUuid = request.InvoiceUuid ?? string.Empty;
        refill.DeliveryPipaEconomicNumber = request.PipaEconomicNumber ?? string.Empty;
        refill.PipaDriverName = request.DriverName ?? string.Empty;
        refill.GrossWeightKg = request.GrossWeightKg;
        refill.TareWeightKg = request.TareWeightKg;
        refill.FuelDensityCalculated = density;
        refill.LitersInvoiced = request.LitersCharged;
        refill.LitersBeforeRefill = litersBefore;
        refill.LitersAfterRefill = litersAfter;
        refill.UnitPriceNet = request.UnitPriceNet;
        refill.Subtotal = subtotal;
        refill.IepsAmount = request.IepsAmount;
        refill.IvaAmount = ivaAmount;
        refill.TotalAmount = totalAmount;
        refill.ObservationNotes = string.IsNullOrWhiteSpace(request.Remision)
            ? (request.Remarks ?? string.Empty)
            : $"Remisión: {request.Remision} | {request.Remarks}".Trim();
        refill.UpdatedAtUtc = DateTime.UtcNow;
        refill.UpdatedBy = performer;

        tank.CurrentVolumeLiters = Math.Max(0m, tank.CurrentVolumeLiters + (request.LitersCharged - previousLiters));
        tank.UpdatedAtUtc = DateTime.UtcNow;
        tank.UpdatedBy = performer;

        await _context.SaveChangesAsync();

        if (fiscalLink == null)
        {
            fiscalLink = new YardTankRefillFiscalLink
            {
                CompanyId = companyId,
                YardTankRefillId = refill.Id,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _context.YardTankRefillFiscalLinks.Add(fiscalLink);
        }

        fiscalLink.LoadTimestampUtc = loadDateUtc;
        fiscalLink.VendorInvoiceId = request.VendorInvoiceId;
        fiscalLink.PurchaseOrderId = request.PurchaseOrderId;
        fiscalLink.CreditNoteId = request.CreditNoteId;
        fiscalLink.UpdatedAtUtc = DateTime.UtcNow;
        fiscalLink.UpdatedBy = performer;

        await _context.SaveChangesAsync();

        return Result<AutoconsumoLoadResultDto>.Success(MapAutoconsumoDto(refill, fiscalLink.SentToAccountsPayable, "Se ha generado la Carga."));
    }

    public async Task<Result<string>> DeleteAutoconsumoLoadAsync(int refillId, string user)
    {
        var refill = await _context.YardTankRefills
            .FirstOrDefaultAsync(r => r.Id == refillId && !r.IsDeleted);

        if (refill == null)
            return Result<string>.Failure("No se pudo eliminar la Carga, por favor contacte a soporte");

        var link = await _context.YardTankRefillFiscalLinks
            .FirstOrDefaultAsync(f => f.YardTankRefillId == refill.Id && f.CompanyId == refill.CompanyId && !f.IsDeleted);

        if (link?.SentToAccountsPayable == true)
            return Result<string>.Failure("No se pudo eliminar la Carga, por favor contacte a soporte");

        var tank = await _context.FuelStorageTanks
            .FirstOrDefaultAsync(t => t.Id == refill.TankId && t.CompanyId == refill.CompanyId && !t.IsDeleted);

        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        if (tank != null)
        {
            tank.CurrentVolumeLiters = Math.Max(0m, tank.CurrentVolumeLiters - refill.LitersInvoiced);
            tank.UpdatedAtUtc = DateTime.UtcNow;
            tank.UpdatedBy = performer;
        }

        refill.IsDeleted = true;
        refill.DeletedAtUtc = DateTime.UtcNow;
        refill.DeletedBy = performer;

        if (link != null)
        {
            link.IsDeleted = true;
            link.DeletedAtUtc = DateTime.UtcNow;
            link.DeletedBy = performer;
        }

        await _context.SaveChangesAsync();
        return Result<string>.Success("Se eliminó la carga.");
    }

    public async Task<Result<AutoconsumoLoadResultDto>> SendAutoconsumoToAccountsPayableAsync(
        int refillId,
        int? vendorInvoiceId,
        string? invoiceFolio,
        string user)
    {
        var refill = await _context.YardTankRefills
            .FirstOrDefaultAsync(r => r.Id == refillId && !r.IsDeleted);

        if (refill == null)
            return Result<AutoconsumoLoadResultDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var link = await _context.YardTankRefillFiscalLinks
            .FirstOrDefaultAsync(f => f.YardTankRefillId == refill.Id && f.CompanyId == refill.CompanyId && !f.IsDeleted);

        var effectiveInvoiceId = vendorInvoiceId ?? link?.VendorInvoiceId;
        var effectiveInvoiceFolio = !string.IsNullOrWhiteSpace(invoiceFolio) ? invoiceFolio.Trim() : refill.InvoiceFolio;

        if ((!effectiveInvoiceId.HasValue || effectiveInvoiceId.Value <= 0) && string.IsNullOrWhiteSpace(effectiveInvoiceFolio))
            return Result<AutoconsumoLoadResultDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        if (link == null)
        {
            link = new YardTankRefillFiscalLink
            {
                CompanyId = refill.CompanyId,
                YardTankRefillId = refill.Id,
                LoadTimestampUtc = refill.CreatedAtUtc,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _context.YardTankRefillFiscalLinks.Add(link);
        }

        link.VendorInvoiceId = effectiveInvoiceId;
        link.SentToAccountsPayable = true;
        link.SentToAccountsPayableAtUtc = DateTime.UtcNow;
        link.SentToAccountsPayableBy = performer;

        refill.InvoiceFolio = effectiveInvoiceFolio ?? string.Empty;
        refill.Status = "ENVIADA_CXP";
        refill.UpdatedAtUtc = DateTime.UtcNow;
        refill.UpdatedBy = performer;

        await _context.SaveChangesAsync();
        return Result<AutoconsumoLoadResultDto>.Success(MapAutoconsumoDto(refill, true, "Enviada a CXP correctamente."));
    }

    private static AutoconsumoLoadResultDto MapAutoconsumoDto(YardTankRefill r, bool sentCxp, string msg)
        => new(
            r.Id, r.RefillFolio, r.TankId, r.TankCode,
            r.LitersBeforeRefill, r.LitersInvoiced, r.LitersAfterRefill, r.NetWeightKg,
            r.Subtotal, r.IepsAmount, r.IvaAmount, r.TotalAmount, sentCxp, msg);
}
