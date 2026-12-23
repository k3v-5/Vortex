using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class InternalSparePartsSaleService
{
    public async Task<Result<InternalSparePartsSaleDto>> SaveSaleHeaderAsync(
        SaveInternalSparePartsSaleRequest request,
        CancellationToken ct = default)
    {
        var validator = new SaveInternalSparePartsSaleRequestValidator();
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<InternalSparePartsSaleDto>.Failure(validation.Errors[0].ErrorMessage);
        }

        var warehouseExists = await _dbContext.WarehouseLocations
            .IgnoreQueryFilters()
            .AnyAsync(w => !w.IsDeleted && w.CompanyId == request.CompanyId && w.Id == request.WarehouseId, ct);

        if (!warehouseExists)
        {
            return Result<InternalSparePartsSaleDto>.Failure("El almacén especificado no existe para la empresa.");
        }

        var actor = NormalizeActor(request.ActorUser);
        var utcNow = DateTime.UtcNow;

        InternalSparePartsSale sale;
        if (request.Id > 0)
        {
            sale = await _dbContext.InternalSparePartsSales
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(s => !s.IsDeleted && s.CompanyId == request.CompanyId && s.Id == request.Id, ct)
                ?? null!;

            if (sale is null)
            {
                return Result<InternalSparePartsSaleDto>.Failure("Venta interna de refacciones no encontrada.");
            }

            if (sale.RequisitionStatus == "CERRADA" || sale.IsSettledInPayroll)
            {
                return Result<InternalSparePartsSaleDto>.Failure("Una venta interna cerrada o liquidada no puede modificarse.");
            }

            sale.RequestDateUtc = request.RequestDateUtc;
            sale.SaleDateUtc = request.SaleDateUtc;
            sale.WarehouseId = request.WarehouseId;
            sale.EmployeeId = request.EmployeeId;
            sale.OwnerPartnerId = request.OwnerPartnerId;
            sale.PaymentMethod = request.PaymentMethod?.Trim() ?? string.Empty;
            sale.PaymentForm = request.PaymentForm?.Trim() ?? string.Empty;
            sale.Observations = request.Observations?.Trim() ?? string.Empty;
            sale.Notes = request.Notes?.Trim() ?? string.Empty;
            sale.UpdatedAtUtc = utcNow;
            sale.UpdatedBy = actor;
        }
        else
        {
            var seq = await _dbContext.InternalSparePartsSales
                .IgnoreQueryFilters()
                .CountAsync(s => s.CompanyId == request.CompanyId, ct) + 1;

            sale = new InternalSparePartsSale
            {
                CompanyId = request.CompanyId,
                Folio = $"VIR-{utcNow:yyyyMMdd}-{seq:D4}",
                RequestDateUtc = request.RequestDateUtc,
                SaleDateUtc = request.SaleDateUtc,
                RequisitionStatus = "PENDIENTE",
                WarehouseId = request.WarehouseId,
                EmployeeId = request.EmployeeId,
                OwnerPartnerId = request.OwnerPartnerId,
                PaymentMethod = request.PaymentMethod?.Trim() ?? string.Empty,
                PaymentForm = request.PaymentForm?.Trim() ?? string.Empty,
                Observations = request.Observations?.Trim() ?? string.Empty,
                Notes = request.Notes?.Trim() ?? string.Empty,
                CreatedBy = actor,
                CreatedAtUtc = utcNow
            };
            _dbContext.InternalSparePartsSales.Add(sale);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<InternalSparePartsSaleDto>.Success(await BuildSaleDtoAsync(sale, ct));
    }

    public async Task<Result<string>> DeleteSaleAsync(
        int companyId,
        int id,
        string? actorUser = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
        {
            return Result<string>.Failure("Empresa e identificador de venta son requeridos.");
        }

        var sale = await _dbContext.InternalSparePartsSales
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => !s.IsDeleted && s.CompanyId == companyId && s.Id == id, ct);

        if (sale is null)
        {
            return Result<string>.Failure("Venta interna de refacciones no encontrada.");
        }

        var partnerDeductionSettled = false;
        if (sale.PartnerDeductionId.HasValue)
        {
            partnerDeductionSettled = await _dbContext.PartnerExpenseDeductions
                .IgnoreQueryFilters()
                .AnyAsync(p => !p.IsDeleted
                    && p.CompanyId == companyId
                    && p.Id == sale.PartnerDeductionId.Value
                    && p.IsAppliedToSettlement, ct);
        }

        if (sale.IsSettledInPayroll || partnerDeductionSettled || (sale.RequisitionStatus == "CERRADA" && sale.LoanAgreementId.HasValue))
        {
            return Result<string>.Failure(
                "No es posible eliminar la venta interna porque ya está cerrada en convenio o aplicada en liquidación/nómina.");
        }

        var actor = NormalizeActor(actorUser);
        var utcNow = DateTime.UtcNow;

        var details = await _dbContext.InternalSparePartsSaleDetails
            .IgnoreQueryFilters()
            .Where(d => !d.IsDeleted && d.CompanyId == companyId && d.InternalSparePartsSaleId == sale.Id)
            .ToListAsync(ct);

        var docs = await _dbContext.InternalSparePartsSaleDocuments
            .IgnoreQueryFilters()
            .Where(d => !d.IsDeleted && d.CompanyId == companyId && d.InternalSparePartsSaleId == sale.Id)
            .ToListAsync(ct);

        foreach (var d in details)
        {
            d.IsDeleted = true;
            d.DeletedAtUtc = utcNow;
            d.DeletedBy = actor;
        }

        foreach (var doc in docs)
        {
            doc.IsDeleted = true;
            doc.DeletedAtUtc = utcNow;
            doc.DeletedBy = actor;
        }

        sale.IsDeleted = true;
        sale.RequisitionStatus = "CANCELADA";
        sale.DeletedAtUtc = utcNow;
        sale.DeletedBy = actor;
        sale.UpdatedAtUtc = utcNow;
        sale.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"Venta interna {sale.Folio} eliminada correctamente.");
    }

    public async Task<Result<InternalSparePartsSaleDto>> AddOrUpdateItemAsync(
        AddInternalSparePartsSaleItemRequest request,
        CancellationToken ct = default)
    {
        var validator = new AddInternalSparePartsSaleItemRequestValidator();
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<InternalSparePartsSaleDto>.Failure(validation.Errors[0].ErrorMessage);
        }

        var sale = await _dbContext.InternalSparePartsSales
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => !s.IsDeleted && s.CompanyId == request.CompanyId && s.Id == request.InternalSparePartsSaleId, ct);

        if (sale is null)
        {
            return Result<InternalSparePartsSaleDto>.Failure("Venta interna de refacciones no encontrada.");
        }

        if (sale.RequisitionStatus != "PENDIENTE")
        {
            return Result<InternalSparePartsSaleDto>.Failure("Solo se pueden agregar partidas a una venta en estatus PENDIENTE.");
        }

        var part = await _dbContext.WarehousePartItems
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => !p.IsDeleted && p.CompanyId == request.CompanyId && p.Id == request.PartItemId, ct);

        if (part is null)
        {
            return Result<InternalSparePartsSaleDto>.Failure("Refacción no encontrada en el catálogo de almacén.");
        }

        if (part.WarehouseId != sale.WarehouseId)
        {
            return Result<InternalSparePartsSaleDto>.Failure("La refacción no pertenece al almacén asignado a la venta.");
        }

        if (part.CurrentStock < request.Quantity)
        {
            return Result<InternalSparePartsSaleDto>.Failure(
                $"Existencia insuficiente para '{part.Description}': disponible {part.CurrentStock:N2}, solicitado {request.Quantity:N2}.");
        }

        var actor = NormalizeActor(request.ActorUser);
        var utcNow = DateTime.UtcNow;
        var netAmount = decimal.Round(
            request.Quantity * request.UnitPrice * (1m + (request.MarkupPercentage / 100m)),
            2,
            MidpointRounding.AwayFromZero);

        InternalSparePartsSaleDetail detail;
        if (request.Id > 0)
        {
            detail = await _dbContext.InternalSparePartsSaleDetails
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(d => !d.IsDeleted
                    && d.CompanyId == request.CompanyId
                    && d.InternalSparePartsSaleId == sale.Id
                    && d.Id == request.Id, ct)
                ?? null!;

            if (detail is null)
            {
                return Result<InternalSparePartsSaleDto>.Failure("Partida de venta interna no encontrada.");
            }

            detail.PartItemId = part.Id;
            detail.PartCode = part.PartNumber;
            detail.PartDescription = part.Description;
            detail.Quantity = request.Quantity;
            detail.UnitPrice = request.UnitPrice;
            detail.MarkupPercentage = request.MarkupPercentage;
            detail.NetAmount = netAmount;
            detail.RequiresSerialNumber = part.RequiresSerialNumberTracking;
            detail.SerialNumbersCsv = request.SerialNumbersCsv?.Trim() ?? detail.SerialNumbersCsv;
            detail.UpdatedAtUtc = utcNow;
            detail.UpdatedBy = actor;
        }
        else
        {
            detail = new InternalSparePartsSaleDetail
            {
                CompanyId = request.CompanyId,
                InternalSparePartsSaleId = sale.Id,
                WarehouseId = sale.WarehouseId,
                PartItemId = part.Id,
                PartCode = part.PartNumber,
                PartDescription = part.Description,
                Quantity = request.Quantity,
                UnitPrice = request.UnitPrice,
                MarkupPercentage = request.MarkupPercentage,
                NetAmount = netAmount,
                RequiresSerialNumber = part.RequiresSerialNumberTracking,
                SerialNumbersCsv = request.SerialNumbersCsv?.Trim() ?? string.Empty,
                CreatedBy = actor,
                CreatedAtUtc = utcNow
            };
            _dbContext.InternalSparePartsSaleDetails.Add(detail);
        }

        await _dbContext.SaveChangesAsync(ct);
        await RecalculateSaleTotalsAsync(sale, actor, ct);
        return Result<InternalSparePartsSaleDto>.Success(await BuildSaleDtoAsync(sale, ct));
    }

    public async Task<Result<InternalSparePartsSaleDto>> DeleteItemAsync(
        int companyId,
        int saleId,
        int detailId,
        string? actorUser = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || saleId <= 0 || detailId <= 0)
        {
            return Result<InternalSparePartsSaleDto>.Failure("Parámetros de partida inválidos.");
        }

        var sale = await _dbContext.InternalSparePartsSales
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => !s.IsDeleted && s.CompanyId == companyId && s.Id == saleId, ct);

        if (sale is null)
        {
            return Result<InternalSparePartsSaleDto>.Failure("Venta interna no encontrada.");
        }

        if (sale.RequisitionStatus != "PENDIENTE")
        {
            return Result<InternalSparePartsSaleDto>.Failure("No se pueden eliminar partidas de una venta cerrada.");
        }

        var detail = await _dbContext.InternalSparePartsSaleDetails
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(d => !d.IsDeleted
                && d.CompanyId == companyId
                && d.InternalSparePartsSaleId == saleId
                && d.Id == detailId, ct);

        if (detail is null)
        {
            return Result<InternalSparePartsSaleDto>.Failure("Partida no encontrada en la venta interna.");
        }

        var actor = NormalizeActor(actorUser);
        var utcNow = DateTime.UtcNow;
        detail.IsDeleted = true;
        detail.DeletedAtUtc = utcNow;
        detail.DeletedBy = actor;
        detail.UpdatedAtUtc = utcNow;
        detail.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        await RecalculateSaleTotalsAsync(sale, actor, ct);
        return Result<InternalSparePartsSaleDto>.Success(await BuildSaleDtoAsync(sale, ct));
    }

    private async Task RecalculateSaleTotalsAsync(InternalSparePartsSale sale, string actor, CancellationToken ct)
    {
        var activeDetails = await _dbContext.InternalSparePartsSaleDetails
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(d => !d.IsDeleted && d.CompanyId == sale.CompanyId && d.InternalSparePartsSaleId == sale.Id)
            .ToListAsync(ct);

        sale.SubtotalAmount = decimal.Round(activeDetails.Sum(d => d.Quantity * d.UnitPrice), 2, MidpointRounding.AwayFromZero);
        sale.TotalNetAmount = decimal.Round(activeDetails.Sum(d => d.NetAmount), 2, MidpointRounding.AwayFromZero);
        sale.UpdatedAtUtc = DateTime.UtcNow;
        sale.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);
    }
}
