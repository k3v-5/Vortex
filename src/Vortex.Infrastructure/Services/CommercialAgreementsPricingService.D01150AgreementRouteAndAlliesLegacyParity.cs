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

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<AgreementRouteDetailSummaryLegacyDto>> GetAgreementRouteDetailSummaryLegacyAsync(
        int companyId,
        int agreementId,
        int? orderId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || agreementId <= 0)
            return Result<AgreementRouteDetailSummaryLegacyDto>.Failure("CompanyId y AgreementId son obligatorios.", "VALIDATION_ERROR");

        var query = _dbContext.AgreementRouteSegmentTollRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.AgreementId == agreementId);

        if (orderId is > 0)
            query = query.Where(x => x.OrderId == orderId.Value);

        var rows = await query.OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id).ToListAsync(ct);
        return Result<AgreementRouteDetailSummaryLegacyDto>.Success(BuildAgreementRouteSummary(agreementId, rows));
    }

    public async Task<Result<AgreementRouteDetailSummaryLegacyDto>> AddAgreementRouteSegmentLegacyAsync(
        AddAgreementRouteSegmentLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new AddAgreementRouteSegmentLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<AgreementRouteDetailSummaryLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        // Legacy parity (brwConvenioDetalleRuta.aspx.cs L470-474 & L849-853): block edits if unstamped orders exist
        if (request.HasUnstampedOrders)
            return Result<AgreementRouteDetailSummaryLegacyDto>.Failure(
                "No es posible modificar los tramos del convenio ya que tiene pedidos sin timbrar",
                "UNSTAMPED_ORDERS_LOCK");

        // Legacy parity (brwConvenioDetalleRuta.aspx.cs L477-481): evidence required for confirmed segments
        if (request.IsConfirmed && request.EvidenceCount <= 0)
            return Result<AgreementRouteDetailSummaryLegacyDto>.Failure(
                "Evidencias son obligatorias para Tramos confirmados",
                "EVIDENCE_REQUIRED");

        var existing = await _dbContext.AgreementRouteSegmentTollRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.AgreementId == request.AgreementId)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id)
            .ToListAsync(ct);

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;
        int displayOrder;

        if (request.InsertAtBeginning)
        {
            foreach (var item in existing)
            {
                item.DisplayOrder += 1;
                item.UpdatedAtUtc = nowUtc;
                item.UpdatedBy = actor;
            }
            displayOrder = 1;
        }
        else
        {
            displayOrder = existing.Count == 0 ? 1 : existing.Max(x => x.DisplayOrder) + 1;
        }

        var entity = new AgreementRouteSegmentTollRecord
        {
            CompanyId = request.CompanyId,
            AgreementId = request.AgreementId,
            OrderId = request.OrderId,
            SegmentId = request.SegmentId,
            OriginName = request.OriginName.Trim(),
            DestinationName = request.DestinationName.Trim(),
            LoadType = request.LoadType.Trim().ToUpperInvariant(),
            MovementType = string.IsNullOrWhiteSpace(request.MovementType) ? "SENCILLO" : request.MovementType.Trim().ToUpperInvariant(),
            MovementCategoryId = request.MovementCategoryId,
            DisplayOrder = displayOrder,
            Kilometers = request.Kilometers,
            TollAmount = request.TollAmount,
            HasTollAgreement = request.HasTollAgreement,
            IsReturnSegment = request.IsReturnSegment,
            IsConfirmed = request.IsConfirmed,
            EvidenceCount = Math.Max(0, request.EvidenceCount),
            CreatedAtUtc = nowUtc,
            CreatedBy = actor
        };

        _dbContext.AgreementRouteSegmentTollRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return await GetAgreementRouteDetailSummaryLegacyAsync(request.CompanyId, request.AgreementId, request.OrderId, ct);
    }

    public async Task<Result<AgreementRouteDetailSummaryLegacyDto>> ReorderAgreementRouteSegmentLegacyAsync(
        ReorderAgreementRouteSegmentLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ReorderAgreementRouteSegmentLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<AgreementRouteDetailSummaryLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var target = await _dbContext.AgreementRouteSegmentTollRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.RouteSegmentRecordId, ct);

        if (target == null)
            return Result<AgreementRouteDetailSummaryLegacyDto>.Failure("Tramo de convenio no encontrado.", "NOT_FOUND");

        var siblings = await _dbContext.AgreementRouteSegmentTollRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.AgreementId == target.AgreementId)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id)
            .ToListAsync(ct);

        var idx = siblings.FindIndex(x => x.Id == target.Id);
        var dir = request.Direction.Trim().ToUpperInvariant();
        var swapIdx = dir == "UP" ? idx - 1 : idx + 1;

        if (swapIdx >= 0 && swapIdx < siblings.Count)
        {
            var other = siblings[swapIdx];
            (target.DisplayOrder, other.DisplayOrder) = (other.DisplayOrder, target.DisplayOrder);
            var nowUtc = DateTime.UtcNow;
            var actor = request.User.Trim();
            target.UpdatedAtUtc = nowUtc;
            target.UpdatedBy = actor;
            other.UpdatedAtUtc = nowUtc;
            other.UpdatedBy = actor;
            await _dbContext.SaveChangesAsync(ct);
        }

        return await GetAgreementRouteDetailSummaryLegacyAsync(request.CompanyId, target.AgreementId, target.OrderId, ct);
    }

    public async Task<Result<AgreementRouteDetailSummaryLegacyDto>> DeleteAgreementRouteSegmentLegacyAsync(
        int companyId,
        int routeSegmentRecordId,
        bool hasUnstampedOrders,
        string user,
        CancellationToken ct = default)
    {
        if (hasUnstampedOrders)
            return Result<AgreementRouteDetailSummaryLegacyDto>.Failure(
                "No es posible modificar los tramos del convenio ya que tiene pedidos sin timbrar",
                "UNSTAMPED_ORDERS_LOCK");

        var entity = await _dbContext.AgreementRouteSegmentTollRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == routeSegmentRecordId, ct);

        if (entity == null)
            return Result<AgreementRouteDetailSummaryLegacyDto>.Failure("Tramo de convenio no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var nowUtc = DateTime.UtcNow;
        entity.IsDeleted = true;
        entity.DeletedAtUtc = nowUtc;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = nowUtc;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return await GetAgreementRouteDetailSummaryLegacyAsync(companyId, entity.AgreementId, entity.OrderId, ct);
    }

    public async Task<Result<List<AllyCarrierAgreementLegacyDto>>> ListAllyCarrierAgreementsLegacyAsync(
        int companyId,
        string? allyCarrierName = null,
        bool? onlyActive = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<AllyCarrierAgreementLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.AllyCarrierCommercialAgreementRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(allyCarrierName))
            query = query.Where(x => x.AllyCarrierName.Contains(allyCarrierName.Trim()));

        if (onlyActive == true)
            query = query.Where(x => x.IsActive);

        var rows = await query.OrderBy(x => x.AllyCarrierName).ThenBy(x => x.AgreementCode).ToListAsync(ct);
        return Result<List<AllyCarrierAgreementLegacyDto>>.Success(rows.Select(MapAllyAgreementDto).ToList());
    }

    public async Task<Result<AllyCarrierAgreementLegacyDto>> UpsertAllyCarrierAgreementLegacyAsync(
        UpsertAllyCarrierAgreementLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertAllyCarrierAgreementLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<AllyCarrierAgreementLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var code = request.AgreementCode.Trim().ToUpperInvariant();
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = await _dbContext.AllyCarrierCommercialAgreementRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.AgreementCode == code, ct);

        if (entity == null)
        {
            entity = new AllyCarrierCommercialAgreementRecord
            {
                CompanyId = request.CompanyId,
                AgreementCode = code,
                AllyCarrierName = request.AllyCarrierName.Trim(),
                OriginName = request.OriginName.Trim(),
                DestinationName = request.DestinationName.Trim(),
                UnitCategory = request.UnitCategory.Trim(),
                AgreedFreightRate = request.AgreedFreightRate,
                CurrencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? "MXN" : request.CurrencyCode.Trim().ToUpperInvariant(),
                EffectiveFromUtc = request.EffectiveFromUtc,
                EffectiveToUtc = request.EffectiveToUtc,
                Status = request.IsActive ? "VIGENTE" : "INACTIVO",
                IsActive = request.IsActive,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.AllyCarrierCommercialAgreementRecords.Add(entity);
        }
        else
        {
            entity.AllyCarrierName = request.AllyCarrierName.Trim();
            entity.OriginName = request.OriginName.Trim();
            entity.DestinationName = request.DestinationName.Trim();
            entity.UnitCategory = request.UnitCategory.Trim();
            entity.AgreedFreightRate = request.AgreedFreightRate;
            entity.CurrencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? entity.CurrencyCode : request.CurrencyCode.Trim().ToUpperInvariant();
            entity.EffectiveFromUtc = request.EffectiveFromUtc;
            entity.EffectiveToUtc = request.EffectiveToUtc;
            entity.Status = request.IsActive ? "VIGENTE" : "INACTIVO";
            entity.IsActive = request.IsActive;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<AllyCarrierAgreementLegacyDto>.Success(MapAllyAgreementDto(entity));
    }

    private static AgreementRouteDetailSummaryLegacyDto BuildAgreementRouteSummary(
        int agreementId,
        List<AgreementRouteSegmentTollRecord> rows)
    {
        var dtos = rows.Select(x => new AgreementRouteSegmentLegacyDto(
            x.Id, x.AgreementId, x.OrderId, x.SegmentId, x.OriginName, x.DestinationName, x.LoadType,
            x.MovementType, x.MovementCategoryId, x.DisplayOrder, x.Kilometers, x.TollAmount,
            x.HasTollAgreement, x.IsReturnSegment, x.IsConfirmed, x.EvidenceCount)).ToList();

        // Legacy parity (GridViewCasetas_DataBound L416-419): CashTolls = tolls without agreement (SumaCelNO)
        return new AgreementRouteDetailSummaryLegacyDto(
            agreementId,
            dtos,
            rows.Sum(x => x.Kilometers),
            rows.Sum(x => x.TollAmount),
            rows.Where(x => !x.HasTollAgreement).Sum(x => x.TollAmount));
    }

    private static AllyCarrierAgreementLegacyDto MapAllyAgreementDto(AllyCarrierCommercialAgreementRecord x) =>
        new(x.Id, x.CompanyId, x.AgreementCode, x.AllyCarrierName, x.OriginName, x.DestinationName, x.UnitCategory, x.AgreedFreightRate, x.CurrencyCode, x.EffectiveFromUtc, x.EffectiveToUtc, x.Status, x.IsActive);
}
