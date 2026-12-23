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

public partial class EmployeeUniformService
{
    public async Task<Result<OperatorUniformEndowmentSummaryLegacyDto>> QueryOperatorUniformEndowmentsLegacyAsync(
        int companyId,
        string? operatorEmployeeNumber = null,
        string? operatorName = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<OperatorUniformEndowmentSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.OperatorUniformEndowmentRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(operatorEmployeeNumber))
            query = query.Where(x => x.OperatorEmployeeNumber.Contains(operatorEmployeeNumber.Trim()));
        if (!string.IsNullOrWhiteSpace(operatorName))
            query = query.Where(x => x.OperatorName.Contains(operatorName.Trim()));
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.EndowmentStatus == status.Trim().ToUpperInvariant());

        var rows = await query.OrderByDescending(x => x.DeliveredAtUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        var dtos = rows.Select(MapEndowmentDto).ToList();

        return Result<OperatorUniformEndowmentSummaryLegacyDto>.Success(new OperatorUniformEndowmentSummaryLegacyDto(
            dtos.Count,
            dtos.Sum(d => d.QuantityDelivered),
            dtos.Sum(d => d.TotalCostAmount),
            dtos));
    }

    public async Task<Result<OperatorUniformEndowmentLegacyDto>> UpsertOperatorUniformEndowmentLegacyAsync(
        UpsertOperatorUniformEndowmentLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertOperatorUniformEndowmentLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<OperatorUniformEndowmentLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var folio = request.EndowmentFolio.Trim().ToUpperInvariant();
        var itemCode = request.ItemCode.Trim().ToUpperInvariant();

        var entity = await _context.OperatorUniformEndowmentRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId
                && x.EndowmentFolio == folio && x.ItemCode == itemCode, ct);

        if (entity == null)
        {
            entity = new OperatorUniformEndowmentRecord
            {
                CompanyId = request.CompanyId,
                EndowmentFolio = folio,
                ItemCode = itemCode,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _context.OperatorUniformEndowmentRecords.Add(entity);
        }

        entity.OperatorEmployeeNumber = request.OperatorEmployeeNumber.Trim().ToUpperInvariant();
        entity.OperatorName = request.OperatorName.Trim();
        entity.ItemDescription = request.ItemDescription.Trim();
        entity.SizeCode = request.SizeCode.Trim().ToUpperInvariant();
        entity.QuantityDelivered = request.QuantityDelivered;
        entity.UnitCostAmount = request.UnitCostAmount;
        entity.TotalCostAmount = request.QuantityDelivered * request.UnitCostAmount;
        entity.DeliveredAtUtc = request.DeliveredAtUtc;
        entity.EndowmentStatus = request.EndowmentStatus.Trim().ToUpperInvariant();
        entity.UpdatedBy = request.User.Trim();
        entity.UpdatedAtUtc = nowUtc;

        await _context.SaveChangesAsync(ct);
        return Result<OperatorUniformEndowmentLegacyDto>.Success(MapEndowmentDto(entity));
    }

    private static OperatorUniformEndowmentLegacyDto MapEndowmentDto(OperatorUniformEndowmentRecord x)
    {
        return new OperatorUniformEndowmentLegacyDto(
            x.Id, x.CompanyId, x.EndowmentFolio, x.OperatorEmployeeNumber, x.OperatorName,
            x.ItemCode, x.ItemDescription, x.SizeCode, x.QuantityDelivered,
            x.UnitCostAmount, x.TotalCostAmount, x.DeliveredAtUtc, x.EndowmentStatus);
    }
}
