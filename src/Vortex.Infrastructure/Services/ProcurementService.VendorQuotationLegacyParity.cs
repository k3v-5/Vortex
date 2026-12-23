using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Procurement;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementService
{
    public async Task<Result<List<VendorQuotationLegacyDto>>> ListVendorQuotationsLegacyAsync(
        int companyId, int? requisitionId = null, CancellationToken ct = default)
    {
        var query = _dbContext.VendorQuotationLegacyProfiles
            .AsNoTracking()
            .Include(p => p.VendorQuotation)!.ThenInclude(q => q!.Items)
            .Where(p => p.CompanyId == companyId && !p.IsDeleted);

        if (requisitionId.HasValue && requisitionId.Value > 0)
            query = query.Where(p => p.VendorQuotation!.PurchaseRequisitionId == requisitionId.Value);

        var list = await query.OrderByDescending(p => p.VendorQuotationId).ToListAsync(ct);
        var result = new List<VendorQuotationLegacyDto>(list.Count);
        foreach (var profile in list.Where(p => p.VendorQuotation != null && !p.VendorQuotation.IsDeleted))
        {
            result.Add(await BuildVendorQuotationLegacyDtoAsync(profile, string.Empty, ct));
        }

        return Result<List<VendorQuotationLegacyDto>>.Success(result);
    }

    public async Task<Result<VendorQuotationLegacyDto>> GetVendorQuotationByIdLegacyAsync(
        int companyId, int id, CancellationToken ct = default)
    {
        var profile = await _dbContext.VendorQuotationLegacyProfiles
            .AsNoTracking()
            .Include(p => p.VendorQuotation)!.ThenInclude(q => q!.Items)
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.VendorQuotationId == id && !p.IsDeleted, ct);

        if (profile?.VendorQuotation == null || profile.VendorQuotation.IsDeleted)
            return Result<VendorQuotationLegacyDto>.Failure("Cotización de proveedor no encontrada.");

        return Result<VendorQuotationLegacyDto>.Success(
            await BuildVendorQuotationLegacyDtoAsync(profile, string.Empty, ct));
    }

    public async Task<Result<VendorQuotationLegacyDto>> SaveVendorQuotationLegacyAsync(
        int companyId, SaveVendorQuotationLegacyRequest request, string user, CancellationToken ct = default)
    {
        if (!TryParseVendorQuotationDate(request.Fecha, out var quoteDate))
            return Result<VendorQuotationLegacyDto>.Failure("El campo Fecha es requerido.");
        if (request.IdRequisicion <= 0)
            return Result<VendorQuotationLegacyDto>.Failure("El campo Requisición es requerido.");
        if (request.IdProveedor <= 0)
            return Result<VendorQuotationLegacyDto>.Failure("El campo Proveedor es requerido.");

        var actor = !string.IsNullOrWhiteSpace(request.User)
            ? request.User.Trim()
            : (!string.IsNullOrWhiteSpace(user) ? user.Trim() : "SYSTEM");

        var reqExists = await _dbContext.PurchaseRequisitions
            .AsNoTracking()
            .AnyAsync(r => r.CompanyId == companyId && r.Id == request.IdRequisicion && !r.IsDeleted, ct);
        if (!reqExists)
            return Result<VendorQuotationLegacyDto>.Failure("Ocurrió un error al intentar guardar la cotización.");

        var maxQuotes = await _policyProvider.GetRuleValueAsync<int?>(
            companyId, "MAX_COTIZACIONES_POR_REQUISICION", null, ct);

        VendorQuotation? quotation;
        VendorQuotationLegacyProfile? profile;

        if (request.Id > 0)
        {
            profile = await _dbContext.VendorQuotationLegacyProfiles
                .Include(p => p.VendorQuotation)!.ThenInclude(q => q!.Items)
                .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.VendorQuotationId == request.Id && !p.IsDeleted, ct);
            if (profile?.VendorQuotation == null)
                return Result<VendorQuotationLegacyDto>.Failure("Ocurrió un error al intentar guardar la cotización.");

            quotation = profile.VendorQuotation;
        }
        else
        {
            if (maxQuotes.HasValue && maxQuotes.Value > 0)
            {
                var currentCount = await _dbContext.VendorQuotations
                    .AsNoTracking()
                    .CountAsync(q => q.CompanyId == companyId && q.PurchaseRequisitionId == request.IdRequisicion && !q.IsDeleted, ct);
                if (currentCount >= maxQuotes.Value)
                {
                    return Result<VendorQuotationLegacyDto>.Failure(
                        "No se puede guardar la cotización. Se alcanzó el limite de cotizaciones en una requisicion.");
                }
            }

            var nextFolioNumber = request.FolioCotizacionProveedor > 0
                ? request.FolioCotizacionProveedor
                : (await _dbContext.VendorQuotationLegacyProfiles.IgnoreQueryFilters()
                    .CountAsync(p => p.CompanyId == companyId, ct) + 1);

            quotation = new VendorQuotation
            {
                CompanyId = companyId,
                Folio = $"COT-PROV-{nextFolioNumber:D6}",
                Status = VendorQuotationStatus.EnRevision,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.VendorQuotations.Add(quotation);
            await _dbContext.SaveChangesAsync(ct);

            profile = new VendorQuotationLegacyProfile
            {
                CompanyId = companyId,
                VendorQuotationId = quotation.Id,
                VendorQuotation = quotation,
                LegacyFolioNumber = nextFolioNumber,
                LegacyStatus = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.VendorQuotationLegacyProfiles.Add(profile);
        }

        quotation.PurchaseRequisitionId = request.IdRequisicion;
        quotation.VendorId = request.IdProveedor;
        quotation.VendorName = request.NombreProveedor?.Trim() ?? string.Empty;
        quotation.QuotationDateUtc = quoteDate;
        quotation.Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant();
        quotation.UpdatedAtUtc = DateTime.UtcNow;
        quotation.UpdatedBy = actor;
        profile.Observations = request.Observaciones?.Trim() ?? string.Empty;
        profile.UpdatedAtUtc = DateTime.UtcNow;
        profile.UpdatedBy = actor;

        await ReplaceVendorQuotationItemsAsync(companyId, quotation, request.Detalle, actor, ct);
        await _dbContext.SaveChangesAsync(ct);

        return Result<VendorQuotationLegacyDto>.Success(
            await BuildVendorQuotationLegacyDtoAsync(profile, $"Cotización guardada con el ID {quotation.Id}", ct));
    }

    public async Task<Result<VendorQuotationLegacyDto>> AuthorizeVendorQuotationLegacyAsync(
        int companyId, int id, string user, CancellationToken ct = default)
    {
        var profile = await _dbContext.VendorQuotationLegacyProfiles
            .Include(p => p.VendorQuotation)!.ThenInclude(q => q!.Items)
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.VendorQuotationId == id && !p.IsDeleted, ct);

        if (profile?.VendorQuotation == null)
            return Result<VendorQuotationLegacyDto>.Failure("Cotización de proveedor no encontrada.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        profile.LegacyStatus = "AUTORIZADO";
        profile.ApprovedBy = actor;
        profile.ApprovedAtUtc = now;
        profile.UpdatedBy = actor;
        profile.UpdatedAtUtc = now;

        profile.VendorQuotation.Status = VendorQuotationStatus.Seleccionada;
        profile.VendorQuotation.SelectedByUser = actor;
        profile.VendorQuotation.SelectedAtUtc = now;
        profile.VendorQuotation.UpdatedBy = actor;
        profile.VendorQuotation.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(ct);
        return Result<VendorQuotationLegacyDto>.Success(
            await BuildVendorQuotationLegacyDtoAsync(profile, "Cotización autorizada correctamente.", ct));
    }

    public async Task<Result<string>> DeleteVendorQuotationLegacyAsync(
        int companyId, int id, string user, CancellationToken ct = default)
    {
        var profile = await _dbContext.VendorQuotationLegacyProfiles
            .Include(p => p.VendorQuotation)!.ThenInclude(q => q!.Items)
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.VendorQuotationId == id && !p.IsDeleted, ct);

        if (profile?.VendorQuotation == null)
            return Result<string>.Failure("Ocurrió un error al intentar eliminar la cotización.");

        if (profile.LegacyStatus.Equals("AUTORIZADO", StringComparison.OrdinalIgnoreCase) ||
            profile.VendorQuotation.Status == VendorQuotationStatus.Seleccionada)
        {
            return Result<string>.Failure("No se puede eliminar la cotización. Ya se encuentra autorizada.");
        }

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        profile.IsDeleted = true;
        profile.DeletedAtUtc = now;
        profile.DeletedBy = actor;
        profile.LegacyStatus = "BAJA";

        profile.VendorQuotation.IsDeleted = true;
        profile.VendorQuotation.DeletedAtUtc = now;
        profile.VendorQuotation.DeletedBy = actor;

        foreach (var item in profile.VendorQuotation.Items.Where(i => !i.IsDeleted))
        {
            item.IsDeleted = true;
            item.DeletedAtUtc = now;
            item.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Cotización eliminada correctamente.");
    }

    private async Task ReplaceVendorQuotationItemsAsync(
        int companyId, VendorQuotation quotation, List<SaveVendorQuotationDetailLegacyRequest>? details, string actor, CancellationToken ct)
    {
        if (details == null) return;

        var now = DateTime.UtcNow;
        var oldIds = quotation.Items.Select(i => i.Id).Where(i => i > 0).ToList();
        if (oldIds.Count > 0)
        {
            var oldProfiles = await _dbContext.VendorQuotationItemLegacyProfiles
                .Where(p => p.CompanyId == companyId && oldIds.Contains(p.VendorQuotationItemId) && !p.IsDeleted)
                .ToListAsync(ct);
            _dbContext.VendorQuotationItemLegacyProfiles.RemoveRange(oldProfiles);
        }

        quotation.Items.Clear();
        decimal subtotal = 0m;
        var addedPairs = new List<(VendorQuotationItem Item, SaveVendorQuotationDetailLegacyRequest Req)>();

        foreach (var d in details)
        {
            var lineTotal = Math.Round(d.Cantidad * d.PrecioUnitario, 2);
            subtotal += lineTotal;
            var item = new VendorQuotationItem
            {
                CompanyId = companyId,
                RequisitionItemId = d.IdRequisicionDetalle ?? 0,
                ItemCode = d.CodigoArticulo?.Trim() ?? string.Empty,
                Description = d.Descripcion?.Trim() ?? string.Empty,
                Quantity = d.Cantidad,
                UnitPrice = d.PrecioUnitario,
                Subtotal = lineTotal,
                TotalAmount = lineTotal,
                IsAvailable = true,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            quotation.Items.Add(item);
            addedPairs.Add((item, d));
        }

        quotation.Subtotal = subtotal;
        quotation.TaxAmount = 0m;
        quotation.TotalAmount = subtotal;
        await _dbContext.SaveChangesAsync(ct);

        foreach (var (item, req) in addedPairs)
        {
            _dbContext.VendorQuotationItemLegacyProfiles.Add(new VendorQuotationItemLegacyProfile
            {
                CompanyId = companyId,
                VendorQuotationItemId = item.Id,
                RequisitionDetailId = req.IdRequisicionDetalle,
                WarehouseId = req.IdAlmacen,
                ItemId = req.IdArticulo,
                MeasureUnitId = req.IdUnidadDeMedida,
                Observation = req.Observacion?.Trim() ?? string.Empty,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            });
        }
    }

    private async Task<VendorQuotationLegacyDto> BuildVendorQuotationLegacyDtoAsync(
        VendorQuotationLegacyProfile profile, string message, CancellationToken ct)
    {
        var q = profile.VendorQuotation!;
        var itemIds = q.Items.Where(i => !i.IsDeleted).Select(i => i.Id).ToList();
        var itemProfiles = itemIds.Count == 0
            ? new Dictionary<int, VendorQuotationItemLegacyProfile>()
            : await _dbContext.VendorQuotationItemLegacyProfiles
                .AsNoTracking()
                .Where(p => p.CompanyId == profile.CompanyId && itemIds.Contains(p.VendorQuotationItemId) && !p.IsDeleted)
                .ToDictionaryAsync(p => p.VendorQuotationItemId, ct);

        var details = q.Items.Where(i => !i.IsDeleted).Select(i =>
        {
            itemProfiles.TryGetValue(i.Id, out var ip);
            return new VendorQuotationLegacyDetailDto(
                i.Id, ip?.RequisitionDetailId ?? i.RequisitionItemId, ip?.WarehouseId,
                ip?.ItemId, i.ItemCode, i.Description, i.Quantity, i.UnitPrice,
                ip?.MeasureUnitId, i.TotalAmount, ip?.Observation ?? string.Empty);
        }).ToList();

        return new VendorQuotationLegacyDto(
            q.Id, q.CompanyId, profile.LegacyFolioNumber, q.Folio,
            q.PurchaseRequisitionId, q.VendorId, q.VendorName,
            q.QuotationDateUtc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            profile.Observations, profile.LegacyStatus, q.Subtotal, q.TaxAmount, q.TotalAmount,
            details, message);
    }

    private static bool TryParseVendorQuotationDate(string? value, out DateTime parsed)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            parsed = default;
            return false;
        }

        string[] formats = ["dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd", "MM/dd/yyyy"];
        return DateTime.TryParseExact(value.Trim(), formats, CultureInfo.InvariantCulture,
                   DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out parsed)
               || DateTime.TryParse(value.Trim(), CultureInfo.InvariantCulture,
                   DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out parsed);
    }
}
