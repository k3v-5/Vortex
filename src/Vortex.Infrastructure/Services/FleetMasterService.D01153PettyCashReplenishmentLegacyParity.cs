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

public partial class FleetMasterService
{
    public async Task<Result<PettyCashReplenishmentSummaryLegacyDto>> QueryPettyCashReplenishmentDetailLegacyAsync(
        int companyId,
        string replenishmentFolio,
        bool excludeEliminated = true,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || string.IsNullOrWhiteSpace(replenishmentFolio))
            return Result<PettyCashReplenishmentSummaryLegacyDto>.Failure("CompanyId y ReplenishmentFolio son obligatorios.", "VALIDATION_ERROR");

        var folio = replenishmentFolio.Trim();
        var query = _context.PettyCashReplenishmentMovementRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.ReplenishmentFolio == folio);

        if (excludeEliminated)
            query = query.Where(x => x.MovementStatus != "ELIMINADO");

        var rows = await query.OrderBy(x => x.MovementFolio).ThenBy(x => x.Id).ToListAsync(ct);

        decimal requestedAmount = rows.Count > 0 ? rows[0].RequestedAmount : 0m;
        decimal vouchedAmount = rows.Sum(r => r.NetAmount);
        decimal remainingBalance = requestedAmount - vouchedAmount;

        var dtos = rows.Select(MapReplenishmentDto).ToList();
        return Result<PettyCashReplenishmentSummaryLegacyDto>.Success(new PettyCashReplenishmentSummaryLegacyDto(
            folio, requestedAmount, vouchedAmount, remainingBalance, dtos));
    }

    public async Task<Result<PettyCashReplenishmentMovementLegacyDto>> UpsertPettyCashReplenishmentMovementLegacyAsync(
        UpsertPettyCashReplenishmentMovementLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertPettyCashReplenishmentMovementLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PettyCashReplenishmentMovementLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var entity = new PettyCashReplenishmentMovementRecord
        {
            CompanyId = request.CompanyId,
            ReplenishmentFolio = request.ReplenishmentFolio.Trim(),
            PettyCashName = request.PettyCashName.Trim(),
            MovementFolio = request.MovementFolio,
            MovementDateUtc = request.MovementDateUtc,
            RequestedAmount = request.RequestedAmount,
            NetAmount = request.NetAmount,
            WorkerName = request.WorkerName.Trim(),
            MovementStatus = request.MovementStatus.Trim().ToUpperInvariant(),
            VoucherType = request.VoucherType.Trim(),
            VoucherFolio = request.VoucherFolio.Trim(),
            SupplierName = request.SupplierName.Trim(),
            Observations = request.Observations?.Trim(),
            PdfDocumentId = request.PdfDocumentId,
            XmlDocumentId = request.XmlDocumentId,
            CreatedBy = request.User.Trim(),
            CreatedAtUtc = nowUtc
        };

        _context.PettyCashReplenishmentMovementRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<PettyCashReplenishmentMovementLegacyDto>.Success(MapReplenishmentDto(entity));
    }

    private static PettyCashReplenishmentMovementLegacyDto MapReplenishmentDto(PettyCashReplenishmentMovementRecord x)
    {
        return new PettyCashReplenishmentMovementLegacyDto(
            x.Id, x.CompanyId, x.ReplenishmentFolio, x.PettyCashName, x.MovementFolio,
            x.MovementDateUtc, x.RequestedAmount, x.NetAmount, x.WorkerName,
            x.MovementStatus, x.VoucherType, x.VoucherFolio, x.SupplierName, x.Observations,
            HasPdf: x.PdfDocumentId.HasValue && x.PdfDocumentId.Value > 0,
            HasXml: x.XmlDocumentId.HasValue && x.XmlDocumentId.Value > 0);
    }
}
