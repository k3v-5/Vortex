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

public partial class CorporateGovernanceService
{
    public async Task<Result<List<VendorPurchaseOrderBrowseLegacyDto>>> QueryVendorPurchaseOrdersLegacyAsync(
        int companyId,
        string? orderFolio = null,
        string? supplierName = null,
        string? requesterName = null,
        string? status = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? assignedUser = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<VendorPurchaseOrderBrowseLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.VendorPurchaseOrderBrowseRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId);

        if (startDateUtc.HasValue)
        {
            var start = startDateUtc.Value.Date;
            query = query.Where(r => r.OrderDateUtc >= start);
        }

        if (endDateUtc.HasValue)
        {
            var endExclusive = endDateUtc.Value.Date.AddDays(1);
            query = query.Where(r => r.OrderDateUtc < endExclusive);
        }

        if (!string.IsNullOrWhiteSpace(orderFolio))
        {
            var f = orderFolio.Trim().ToUpperInvariant();
            query = query.Where(r => r.OrderFolio != null && r.OrderFolio.ToUpper().Contains(f));
        }

        if (!string.IsNullOrWhiteSpace(supplierName))
        {
            var s = supplierName.Trim().ToUpperInvariant();
            query = query.Where(r => r.SupplierName != null && r.SupplierName.ToUpper().Contains(s));
        }

        if (!string.IsNullOrWhiteSpace(requesterName))
        {
            var req = requesterName.Trim().ToUpperInvariant();
            query = query.Where(r => r.RequesterName != null && r.RequesterName.ToUpper().Contains(req));
        }

        if (!string.IsNullOrWhiteSpace(assignedUser))
        {
            var usr = assignedUser.Trim().ToUpperInvariant();
            query = query.Where(r => r.AssignedUser != null && r.AssignedUser.ToUpper() == usr);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToUpperInvariant();
            if (st != "TODAS" && st != "ALL" && st != "-1")
                query = query.Where(r => r.Status != null && r.Status.ToUpper() == st);
        }

        var rows = await query
            .OrderByDescending(r => r.OrderDateUtc)
            .ThenByDescending(r => r.PurchaseOrderId)
            .ToListAsync(ct);

        return Result<List<VendorPurchaseOrderBrowseLegacyDto>>.Success(
            rows.Select(MapVendorPoToDto).ToList());
    }

    public async Task<Result<VendorPurchaseOrderBrowseLegacyDto>> SaveVendorPurchaseOrderLegacyAsync(
        SaveVendorPurchaseOrderBrowseLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SaveVendorPurchaseOrderBrowseLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<VendorPurchaseOrderBrowseLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var existing = await _dbContext.VendorPurchaseOrderBrowseRecords
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.PurchaseOrderId == request.PurchaseOrderId, ct);

        if (existing is null)
        {
            existing = new VendorPurchaseOrderBrowseRecord
            {
                CompanyId = request.CompanyId,
                PurchaseOrderId = request.PurchaseOrderId,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.VendorPurchaseOrderBrowseRecords.Add(existing);
        }

        existing.OrderFolio = request.OrderFolio.Trim().ToUpperInvariant();
        existing.SupplierName = request.SupplierName.Trim();
        existing.RequesterName = (request.RequesterName ?? string.Empty).Trim();
        existing.AssignedUser = (request.AssignedUser ?? string.Empty).Trim();
        existing.OrderDateUtc = request.OrderDateUtc.Date;
        existing.Status = string.IsNullOrWhiteSpace(request.Status) ? "REGISTRADA" : request.Status.Trim().ToUpperInvariant();
        existing.ItemCount = Math.Max(1, request.ItemCount);
        existing.SubtotalAmount = request.SubtotalAmount;
        existing.TotalAmount = request.TotalAmount;
        existing.EmailSent = request.EmailSent;
        existing.UpdatedBy = actor;
        existing.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<VendorPurchaseOrderBrowseLegacyDto>.Success(MapVendorPoToDto(existing));
    }

    private static VendorPurchaseOrderBrowseLegacyDto MapVendorPoToDto(VendorPurchaseOrderBrowseRecord r) => new(
        r.Id, r.CompanyId, r.PurchaseOrderId, r.OrderFolio, r.SupplierName, r.RequesterName,
        r.AssignedUser, r.OrderDateUtc, r.Status, r.ItemCount, r.SubtotalAmount, r.TotalAmount, r.EmailSent);
}
