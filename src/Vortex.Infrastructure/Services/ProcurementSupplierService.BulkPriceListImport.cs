using System;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.Procurement.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementSupplierService
{
    public async Task<Result<BulkImportSupplierPriceListResultDto>> BulkImportSupplierPriceListAsync(
        BulkImportSupplierPriceListRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (request.SupplierId <= 0 || request.Items == null || request.Items.Count == 0)
            return Result<BulkImportSupplierPriceListResultDto>.Failure("Ocurrio un error al cargar archivo, intente nuevamente por favor!");

        var performer = string.IsNullOrWhiteSpace(request.UploadedBy)
            ? (string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim())
            : request.UploadedBy.Trim();

        var startDate = request.StartDate ?? DateTime.UtcNow.Date;
        var endDate = request.EndDate != default ? request.EndDate : startDate.AddYears(1);
        if (endDate < startDate)
            return Result<BulkImportSupplierPriceListResultDto>.Failure("La fecha de fin debe ser posterior a la fecha de inicio.");

        var traceCode = !string.IsNullOrWhiteSpace(request.ListCode)
            ? request.ListCode.Trim()
            : $"LPR-{Guid.NewGuid().ToString("N")[..8].ToUpper()}-{performer.ToUpperInvariant()}-{DateTime.UtcNow:yyMMddHHmm}";

        var policy = _policyProvider.GetPolicy<ISupplierProcurementPolicy>(companyId);

        var header = new SupplierPriceList
        {
            CompanyId = companyId,
            ListCode = traceCode,
            SupplierId = request.SupplierId,
            SupplierName = string.IsNullOrWhiteSpace(request.SupplierName) ? $"Proveedor #{request.SupplierId}" : request.SupplierName.Trim(),
            SupplierRfc = request.SupplierRfc ?? string.Empty,
            StartDate = DateTime.SpecifyKind(startDate, DateTimeKind.Utc),
            EndDate = DateTime.SpecifyKind(endDate, DateTimeKind.Utc),
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant(),
            DefaultDiscountPercent = request.DefaultDiscountPercent,
            Status = "ACTIVO",
            Notes = request.Observations,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = performer
        };

        _dbContext.SupplierPriceLists.Add(header);
        await _dbContext.SaveChangesAsync(ct);

        foreach (var row in request.Items)
        {
            if (!policy.ValidatePriceListDiscount(row.BaseListPrice, row.DiscountPercent, out var netPrice, out var err))
                return Result<BulkImportSupplierPriceListResultDto>.Failure(err);

            _dbContext.SupplierPriceListItems.Add(new SupplierPriceListItem
            {
                CompanyId = companyId,
                PriceListId = header.Id,
                SupplyItemId = row.SupplyItemId,
                SupplyItemCode = row.SupplyItemCode.Trim(),
                SupplyItemName = row.SupplyItemName.Trim(),
                ManufacturerPartNumber = row.ManufacturerPartNumber,
                BaseListPrice = row.BaseListPrice,
                DiscountPercent = row.DiscountPercent,
                AgreedNetPrice = netPrice,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            });
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<BulkImportSupplierPriceListResultDto>.Success(new BulkImportSupplierPriceListResultDto(
            header.Id,
            header.ListCode,
            request.Items.Count,
            "¡Lista de Precios registrada correctamente!"));
    }
}
