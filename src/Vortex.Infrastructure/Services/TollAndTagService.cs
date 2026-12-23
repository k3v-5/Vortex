using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class TollAndTagService : ITollAndTagService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateHighwayTollBoothDto> _createBoothValidator;
    private readonly IValidator<UpdateHighwayTollBoothDto> _updateBoothValidator;
    private readonly IValidator<CreateElectronicTollTagDto> _createTagValidator;
    private readonly IValidator<UpdateElectronicTollTagDto> _updateTagValidator;
    private readonly IValidator<CreateTollRouteConfigDto> _createRouteValidator;
    private readonly IValidator<UpdateTollRouteConfigDto> _updateRouteValidator;
    private readonly IValidator<CreateTollCrossRecordDto> _createCrossValidator;
    private readonly IValidator<ReconcileTollCrossDto> _reconcileCrossValidator;
    private readonly IValidator<AssociateSatInvoiceUuidDto> _associateInvoiceValidator;
    private readonly IValidator<CreateTollDisputeClaimDto> _createDisputeValidator;
    private readonly IValidator<ResolveTollDisputeClaimDto> _resolveDisputeValidator;

    public TollAndTagService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateHighwayTollBoothDto> createBoothValidator,
        IValidator<UpdateHighwayTollBoothDto> updateBoothValidator,
        IValidator<CreateElectronicTollTagDto> createTagValidator,
        IValidator<UpdateElectronicTollTagDto> updateTagValidator,
        IValidator<CreateTollRouteConfigDto> createRouteValidator,
        IValidator<UpdateTollRouteConfigDto> updateRouteValidator,
        IValidator<CreateTollCrossRecordDto> createCrossValidator,
        IValidator<ReconcileTollCrossDto> reconcileCrossValidator,
        IValidator<AssociateSatInvoiceUuidDto> associateInvoiceValidator,
        IValidator<CreateTollDisputeClaimDto> createDisputeValidator,
        IValidator<ResolveTollDisputeClaimDto> resolveDisputeValidator)
    {
        _context = context;
        _policyProvider = policyProvider;
        _createBoothValidator = createBoothValidator;
        _updateBoothValidator = updateBoothValidator;
        _createTagValidator = createTagValidator;
        _updateTagValidator = updateTagValidator;
        _createRouteValidator = createRouteValidator;
        _updateRouteValidator = updateRouteValidator;
        _createCrossValidator = createCrossValidator;
        _reconcileCrossValidator = reconcileCrossValidator;
        _associateInvoiceValidator = associateInvoiceValidator;
        _createDisputeValidator = createDisputeValidator;
        _resolveDisputeValidator = resolveDisputeValidator;
    }

    public async Task<IEnumerable<HighwayTollBoothDto>> GetTollBoothsAsync(int? companyId = null, string? status = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;
        var query = _context.HighwayTollBooths.AsNoTracking().Where(b => b.CompanyId == targetCompanyId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(b => b.Status == status);
        }

        var list = await query.OrderBy(b => b.BoothName).ToListAsync(cancellationToken);
        return list.Select(MapToBoothDto);
    }

    public async Task<HighwayTollBoothDto?> GetTollBoothByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;
        var booth = await _context.HighwayTollBooths.AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id && b.CompanyId == targetCompanyId, cancellationToken);

        return booth != null ? MapToBoothDto(booth) : null;
    }

    public async Task<HighwayTollBoothDto> CreateTollBoothAsync(CreateHighwayTollBoothDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _createBoothValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = companyId ?? 1;

        var entity = new HighwayTollBooth
        {
            CompanyId = targetCompanyId,
            BoothCode = dto.BoothCode.Trim().ToUpperInvariant(),
            BoothName = dto.BoothName.Trim(),
            HighwaySection = dto.HighwaySection.Trim(),
            ConcessionaireName = dto.ConcessionaireName.Trim(),
            State = dto.State.Trim(),
            Municipality = dto.Municipality.Trim(),
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            RateC2 = dto.RateC2,
            RateC3 = dto.RateC3,
            RateC4 = dto.RateC4,
            RateC5 = dto.RateC5,
            RateC6 = dto.RateC6,
            RateC7 = dto.RateC7,
            RateC8 = dto.RateC8,
            RateC9 = dto.RateC9,
            Status = "ACTIVO",
            Notes = dto.Notes
        };

        _context.HighwayTollBooths.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToBoothDto(entity);
    }

    public async Task<HighwayTollBoothDto> UpdateTollBoothAsync(int id, UpdateHighwayTollBoothDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _updateBoothValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = companyId ?? 1;

        var entity = await _context.HighwayTollBooths
            .FirstOrDefaultAsync(b => b.Id == id && b.CompanyId == targetCompanyId, cancellationToken);

        if (entity == null)
            throw new KeyNotFoundException($"Caseta de peaje #{id} no encontrada.");

        entity.BoothName = dto.BoothName.Trim();
        entity.HighwaySection = dto.HighwaySection.Trim();
        entity.ConcessionaireName = dto.ConcessionaireName.Trim();
        entity.State = dto.State.Trim();
        entity.Municipality = dto.Municipality.Trim();
        entity.Latitude = dto.Latitude;
        entity.Longitude = dto.Longitude;
        entity.RateC2 = dto.RateC2;
        entity.RateC3 = dto.RateC3;
        entity.RateC4 = dto.RateC4;
        entity.RateC5 = dto.RateC5;
        entity.RateC6 = dto.RateC6;
        entity.RateC7 = dto.RateC7;
        entity.RateC8 = dto.RateC8;
        entity.RateC9 = dto.RateC9;
        entity.Status = dto.Status.Trim();
        entity.Notes = dto.Notes;

        await _context.SaveChangesAsync(cancellationToken);
        return MapToBoothDto(entity);
    }

    public async Task<TollAndTagDashboardSummaryDto> GetDashboardSummaryAsync(int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;
        var todayUtc = DateTime.UtcNow.Date;

        var totalBooths = await _context.HighwayTollBooths.CountAsync(b => b.CompanyId == targetCompanyId && b.Status == "ACTIVO", cancellationToken);
        var totalTags = await _context.ElectronicTollTags.CountAsync(t => t.CompanyId == targetCompanyId && t.Status == "ACTIVO", cancellationToken);

        var crossesToday = await _context.TollCrossRecords
            .Where(c => c.CompanyId == targetCompanyId && c.CrossDateUtc >= todayUtc)
            .ToListAsync(cancellationToken);

        var totalAmountToday = crossesToday.Sum(c => c.DebitedAmount);

        var allCrosses = await _context.TollCrossRecords
            .Where(c => c.CompanyId == targetCompanyId)
            .ToListAsync(cancellationToken);

        var pendingCount = allCrosses.Count(c => c.MatchedStatus == "PENDIENTE_CONCILIAR");
        var reconciledCount = allCrosses.Count(c => c.MatchedStatus == "CONCILIADO_VIAJE");
        var offRouteOrDispute = allCrosses.Count(c => c.MatchedStatus == "FUERA_DE_RUTA" || c.MatchedStatus == "EN_DISPUTA");

        var disputes = await _context.TollDisputeClaims
            .Where(d => d.CompanyId == targetCompanyId && d.ClaimStatus != "BONIFICADO_FAVOR")
            .ToListAsync(cancellationToken);

        var totalDisputedAmount = disputes.Sum(d => d.ClaimAmount);

        return new TollAndTagDashboardSummaryDto(
            TotalActiveBooths: totalBooths,
            TotalActiveTags: totalTags,
            TotalCrossesToday: crossesToday.Count,
            TotalTollAmountToday: totalAmountToday,
            PendingReconciliationCount: pendingCount,
            ReconciledCrossesCount: reconciledCount,
            OffRouteOrDisputedCount: offRouteOrDispute,
            TotalDisputedAmount: totalDisputedAmount
        );
    }

    private static HighwayTollBoothDto MapToBoothDto(HighwayTollBooth b) => new(
        b.Id,
        b.CompanyId,
        b.BoothCode,
        b.BoothName,
        b.HighwaySection,
        b.ConcessionaireName,
        b.State,
        b.Municipality,
        b.Latitude,
        b.Longitude,
        b.RateC2,
        b.RateC3,
        b.RateC4,
        b.RateC5,
        b.RateC6,
        b.RateC7,
        b.RateC8,
        b.RateC9,
        b.Status,
        b.Notes,
        b.CreatedAtUtc
    );
}
