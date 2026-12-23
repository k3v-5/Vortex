using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class InternalSparePartsSaleService : IInternalSparePartsSaleService
{
    private readonly VortexDbContext _dbContext;

    public InternalSparePartsSaleService(VortexDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<Result<IReadOnlyList<InternalSalePaymentMethodDto>>> ListPaymentMethodsAsync(
        int companyId,
        string? kind = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<IReadOnlyList<InternalSalePaymentMethodDto>>.Failure("Empresa requerida.");
        }

        var query = _dbContext.InternalSalePaymentMethods
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(kind))
        {
            var normalizedKind = kind.Trim().ToUpperInvariant();
            query = query.Where(x => x.MethodKind == normalizedKind);
        }

        var rows = await query
            .OrderBy(x => x.MethodKind)
            .ThenBy(x => x.Code)
            .Select(x => new InternalSalePaymentMethodDto(
                x.Id,
                x.CompanyId,
                x.MethodKind,
                x.Code,
                x.Description,
                x.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<InternalSalePaymentMethodDto>>.Success(rows);
    }

    public async Task<Result<InternalSalePaymentMethodDto>> SavePaymentMethodAsync(
        SaveInternalSalePaymentMethodRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.Description))
        {
            return Result<InternalSalePaymentMethodDto>.Failure("Empresa, clave y descripción son obligatorios.");
        }

        var methodKind = string.IsNullOrWhiteSpace(request.MethodKind) ? "METODO_PAGO" : request.MethodKind.Trim().ToUpperInvariant();
        if (methodKind is not ("METODO_PAGO" or "FORMA_PAGO"))
        {
            return Result<InternalSalePaymentMethodDto>.Failure("Tipo de catálogo inválido (METODO_PAGO o FORMA_PAGO).");
        }

        var code = request.Code.Trim().ToUpperInvariant();
        var duplicate = await _dbContext.InternalSalePaymentMethods
            .IgnoreQueryFilters()
            .AnyAsync(x => !x.IsDeleted
                && x.CompanyId == request.CompanyId
                && x.MethodKind == methodKind
                && x.Code == code
                && x.Id != request.Id, ct);

        if (duplicate)
        {
            return Result<InternalSalePaymentMethodDto>.Failure($"Ya existe el registro '{code}' en {methodKind}.");
        }

        var actor = NormalizeActor(request.ActorUser);
        var utcNow = DateTime.UtcNow;

        InternalSalePaymentMethodCatalog entity;
        if (request.Id > 0)
        {
            entity = await _dbContext.InternalSalePaymentMethods
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct)
                ?? null!;

            if (entity is null)
            {
                return Result<InternalSalePaymentMethodDto>.Failure("Método o forma de pago no encontrado.");
            }

            entity.MethodKind = methodKind;
            entity.Code = code;
            entity.Description = request.Description.Trim();
            entity.UpdatedAtUtc = utcNow;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new InternalSalePaymentMethodCatalog
            {
                CompanyId = request.CompanyId,
                MethodKind = methodKind,
                Code = code,
                Description = request.Description.Trim(),
                Status = "ACTIVO",
                CreatedBy = actor,
                CreatedAtUtc = utcNow
            };
            _dbContext.InternalSalePaymentMethods.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<InternalSalePaymentMethodDto>.Success(new InternalSalePaymentMethodDto(
            entity.Id,
            entity.CompanyId,
            entity.MethodKind,
            entity.Code,
            entity.Description,
            entity.Status));
    }

    public async Task<Result<IReadOnlyList<InternalSparePartsSaleDto>>> SearchSalesAsync(
        int companyId,
        string? status = null,
        int? warehouseId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<IReadOnlyList<InternalSparePartsSaleDto>>.Failure("Empresa requerida.");
        }

        var query = _dbContext.InternalSparePartsSales
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(s => !s.IsDeleted && s.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            var normalizedStatus = status.Trim().ToUpperInvariant();
            query = query.Where(s => s.RequisitionStatus == normalizedStatus);
        }

        if (warehouseId.HasValue && warehouseId.Value > 0)
        {
            query = query.Where(s => s.WarehouseId == warehouseId.Value);
        }

        var sales = await query.OrderByDescending(s => s.Id).ToListAsync(ct);
        var saleIds = sales.Select(s => s.Id).ToList();

        var details = await _dbContext.InternalSparePartsSaleDetails
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(d => !d.IsDeleted && d.CompanyId == companyId && saleIds.Contains(d.InternalSparePartsSaleId))
            .ToListAsync(ct);

        var docs = await _dbContext.InternalSparePartsSaleDocuments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(d => !d.IsDeleted && d.CompanyId == companyId && saleIds.Contains(d.InternalSparePartsSaleId))
            .ToListAsync(ct);

        var results = sales.Select(s => MapSaleDto(
            s,
            details.Where(d => d.InternalSparePartsSaleId == s.Id).ToList(),
            docs.Where(d => d.InternalSparePartsSaleId == s.Id).ToList())).ToList();

        return Result<IReadOnlyList<InternalSparePartsSaleDto>>.Success(results);
    }

    public async Task<Result<InternalSparePartsSaleDto>> GetSaleByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
        {
            return Result<InternalSparePartsSaleDto>.Failure("Empresa e identificador de venta son requeridos.");
        }

        var sale = await _dbContext.InternalSparePartsSales
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => !s.IsDeleted && s.CompanyId == companyId && s.Id == id, ct);

        if (sale is null)
        {
            return Result<InternalSparePartsSaleDto>.Failure("Venta interna de refacciones no encontrada.");
        }

        return Result<InternalSparePartsSaleDto>.Success(await BuildSaleDtoAsync(sale, ct));
    }

    private async Task<InternalSparePartsSaleDto> BuildSaleDtoAsync(InternalSparePartsSale sale, CancellationToken ct)
    {
        var details = await _dbContext.InternalSparePartsSaleDetails
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(d => !d.IsDeleted && d.CompanyId == sale.CompanyId && d.InternalSparePartsSaleId == sale.Id)
            .ToListAsync(ct);

        var docs = await _dbContext.InternalSparePartsSaleDocuments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(d => !d.IsDeleted && d.CompanyId == sale.CompanyId && d.InternalSparePartsSaleId == sale.Id)
            .ToListAsync(ct);

        return MapSaleDto(sale, details, docs);
    }

    private static string NormalizeActor(string? actorUser)
        => string.IsNullOrWhiteSpace(actorUser) ? "SYSTEM" : actorUser.Trim();

    private static InternalSparePartsSaleDto MapSaleDto(
        InternalSparePartsSale sale,
        IReadOnlyList<InternalSparePartsSaleDetail> details,
        IReadOnlyList<InternalSparePartsSaleDocument> docs) => new(
            sale.Id,
            sale.CompanyId,
            sale.Folio,
            sale.RequestDateUtc,
            sale.SaleDateUtc,
            sale.RequisitionStatus,
            sale.WarehouseId,
            sale.EmployeeId,
            sale.OwnerPartnerId,
            sale.LoanAgreementId,
            sale.PartnerDeductionId,
            sale.PaymentMethod,
            sale.PaymentForm,
            sale.Observations,
            sale.Notes,
            sale.SubtotalAmount,
            sale.TotalNetAmount,
            sale.IsSettledInPayroll,
            sale.ClosedAtUtc,
            sale.ClosedBy,
            details.Select(d => new InternalSparePartsSaleDetailDto(
                d.Id,
                d.CompanyId,
                d.InternalSparePartsSaleId,
                d.WarehouseId,
                d.PartItemId,
                d.PartCode,
                d.PartDescription,
                d.Quantity,
                d.UnitPrice,
                d.MarkupPercentage,
                d.NetAmount,
                d.RequiresSerialNumber,
                d.SerialNumbersCsv,
                d.AuthorizedBy,
                d.AuthorizedAtUtc)).ToList(),
            docs.Select(doc => new InternalSparePartsSaleDocumentDto(
                doc.Id,
                doc.InternalSparePartsSaleId,
                doc.FileName,
                doc.ContentType,
                doc.Sha256Hash,
                doc.FileSizeBytes,
                doc.CreatedAtUtc)).ToList());
}
