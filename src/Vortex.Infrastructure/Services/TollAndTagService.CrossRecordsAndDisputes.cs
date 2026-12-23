using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TollAndTagService
{
    public async Task<IEnumerable<TollCrossRecordDto>> GetTollCrossRecordsAsync(int? companyId = null, string? matchedStatus = null, string? tagNumber = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;
        var query = _context.TollCrossRecords.AsNoTracking().Where(c => c.CompanyId == targetCompanyId);

        if (!string.IsNullOrWhiteSpace(matchedStatus))
        {
            query = query.Where(c => c.MatchedStatus == matchedStatus);
        }

        if (!string.IsNullOrWhiteSpace(tagNumber))
        {
            query = query.Where(c => c.TagNumber == tagNumber);
        }

        var list = await query.OrderByDescending(c => c.CrossDateUtc).ToListAsync(cancellationToken);
        return list.Select(MapToCrossDto);
    }

    public async Task<TollCrossRecordDto?> GetTollCrossRecordByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;
        var cross = await _context.TollCrossRecords.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == targetCompanyId, cancellationToken);

        return cross != null ? MapToCrossDto(cross) : null;
    }

    public async Task<TollCrossRecordDto> CreateTollCrossRecordAsync(CreateTollCrossRecordDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _createCrossValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = companyId ?? 1;
        var policy = _policyProvider.GetPolicy<ITollAndTagPolicy>(targetCompanyId);

        var year = DateTime.UtcNow.Year;
        var count = await _context.TollCrossRecords.CountAsync(c => c.CompanyId == targetCompanyId && c.CreatedAtUtc.Year == year, cancellationToken);
        var folio = $"TX-{year}-{(count + 1):D5}";

        var status = "PENDIENTE_CONCILIAR";
        if (!string.IsNullOrWhiteSpace(dto.TripAssignmentFolio))
        {
            status = "CONCILIADO_VIAJE";
        }

        var entity = new TollCrossRecord
        {
            CompanyId = targetCompanyId,
            CrossFolio = folio,
            TagNumber = dto.TagNumber.Trim().ToUpperInvariant(),
            TollBoothId = dto.TollBoothId,
            TollBoothName = dto.TollBoothName.Trim(),
            HighwayName = dto.HighwayName.Trim(),
            VehicleEconomicNumber = dto.VehicleEconomicNumber.Trim().ToUpperInvariant(),
            DriverFullName = dto.DriverFullName?.Trim(),
            TripAssignmentFolio = dto.TripAssignmentFolio?.Trim(),
            CrossDateUtc = dto.CrossDateUtc,
            AxleConfigurationKey = dto.AxleConfigurationKey ?? policy.GetDefaultAxleConfiguration(),
            DebitedAmount = dto.DebitedAmount,
            MatchedStatus = status,
            IsApprovedForSettlement = false,
            Notes = dto.Notes
        };

        var tag = await _context.ElectronicTollTags
            .FirstOrDefaultAsync(t => t.CompanyId == targetCompanyId && t.TagNumber == entity.TagNumber, cancellationToken);
        if (tag != null)
        {
            tag.BalanceAmount = Math.Max(0, tag.BalanceAmount - entity.DebitedAmount);
        }

        _context.TollCrossRecords.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToCrossDto(entity);
    }

    public async Task<TollCrossRecordDto> ReconcileTollCrossAsync(int id, ReconcileTollCrossDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _reconcileCrossValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = companyId ?? 1;

        var entity = await _context.TollCrossRecords
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == targetCompanyId, cancellationToken);

        if (entity == null)
            throw new KeyNotFoundException($"Registro de cruce #{id} no encontrado.");

        entity.TripAssignmentFolio = dto.TripAssignmentFolio.Trim().ToUpperInvariant();
        entity.MatchedStatus = "CONCILIADO_VIAJE";
        entity.IsApprovedForSettlement = true;
        if (!string.IsNullOrWhiteSpace(dto.Notes))
        {
            entity.Notes = string.IsNullOrEmpty(entity.Notes) ? dto.Notes : $"{entity.Notes} | {dto.Notes}";
        }

        await _context.SaveChangesAsync(cancellationToken);
        return MapToCrossDto(entity);
    }

    public async Task<TollCrossRecordDto> AssociateSatInvoiceUuidAsync(int id, AssociateSatInvoiceUuidDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _associateInvoiceValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = companyId ?? 1;

        var entity = await _context.TollCrossRecords
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == targetCompanyId, cancellationToken);

        if (entity == null)
            throw new KeyNotFoundException($"Registro de cruce #{id} no encontrado.");

        entity.SatInvoiceUuid = dto.SatInvoiceUuid.Trim();
        if (!string.IsNullOrWhiteSpace(dto.Notes))
        {
            entity.Notes = string.IsNullOrEmpty(entity.Notes) ? dto.Notes : $"{entity.Notes} | {dto.Notes}";
        }

        await _context.SaveChangesAsync(cancellationToken);
        return MapToCrossDto(entity);
    }

    public async Task<TollCrossRecordDto> ApproveTollCrossForSettlementAsync(int id, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;
        var entity = await _context.TollCrossRecords
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == targetCompanyId, cancellationToken);

        if (entity == null)
            throw new KeyNotFoundException($"Registro de cruce #{id} no encontrado.");

        entity.IsApprovedForSettlement = true;
        await _context.SaveChangesAsync(cancellationToken);
        return MapToCrossDto(entity);
    }

    public async Task<IEnumerable<TollDisputeClaimDto>> GetTollDisputeClaimsAsync(int? companyId = null, string? claimStatus = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;
        var query = _context.TollDisputeClaims.AsNoTracking().Where(d => d.CompanyId == targetCompanyId);

        if (!string.IsNullOrWhiteSpace(claimStatus))
        {
            query = query.Where(d => d.ClaimStatus == claimStatus);
        }

        var list = await query.OrderByDescending(d => d.CreatedAtUtc).ToListAsync(cancellationToken);
        return list.Select(MapToDisputeDto);
    }

    public async Task<TollDisputeClaimDto?> GetTollDisputeClaimByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;
        var claim = await _context.TollDisputeClaims.AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == targetCompanyId, cancellationToken);

        return claim != null ? MapToDisputeDto(claim) : null;
    }

    public async Task<TollDisputeClaimDto> CreateTollDisputeClaimAsync(CreateTollDisputeClaimDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _createDisputeValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = companyId ?? 1;

        var cross = await _context.TollCrossRecords
            .FirstOrDefaultAsync(c => c.Id == dto.CrossRecordId && c.CompanyId == targetCompanyId, cancellationToken);

        if (cross == null)
            throw new KeyNotFoundException($"Registro de cruce #{dto.CrossRecordId} no encontrado.");

        var year = DateTime.UtcNow.Year;
        var count = await _context.TollDisputeClaims.CountAsync(d => d.CompanyId == targetCompanyId && d.CreatedAtUtc.Year == year, cancellationToken);
        var folio = $"ACL-{year}-{(count + 1):D4}";

        var entity = new TollDisputeClaim
        {
            CompanyId = targetCompanyId,
            ClaimFolio = folio,
            CrossRecordId = dto.CrossRecordId,
            TagNumber = cross.TagNumber,
            DisputeReason = dto.DisputeReason.Trim(),
            ClaimStatus = "REPORTADO",
            ClaimAmount = dto.ClaimAmount,
            RefundAmount = 0m,
            ConcessionaireTicketNumber = dto.ConcessionaireTicketNumber?.Trim(),
            ResolutionNotes = dto.ResolutionNotes?.Trim()
        };

        cross.MatchedStatus = "EN_DISPUTA";
        cross.DisputedReason = dto.DisputeReason.Trim();

        _context.TollDisputeClaims.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToDisputeDto(entity);
    }

    public async Task<TollDisputeClaimDto> ResolveTollDisputeClaimAsync(int id, ResolveTollDisputeClaimDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _resolveDisputeValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = companyId ?? 1;

        var claim = await _context.TollDisputeClaims
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == targetCompanyId, cancellationToken);

        if (claim == null)
            throw new KeyNotFoundException($"Reclamación de peaje #{id} no encontrada.");

        claim.ClaimStatus = dto.ClaimStatus.Trim();
        claim.RefundAmount = dto.RefundAmount;
        claim.ConcessionaireTicketNumber = dto.ConcessionaireTicketNumber?.Trim() ?? claim.ConcessionaireTicketNumber;
        claim.ResolutionNotes = dto.ResolutionNotes.Trim();

        var cross = await _context.TollCrossRecords
            .FirstOrDefaultAsync(c => c.Id == claim.CrossRecordId && c.CompanyId == targetCompanyId, cancellationToken);

        if (cross != null)
        {
            if (claim.ClaimStatus == "BONIFICADO_FAVOR")
            {
                cross.MatchedStatus = "BONIFICADO";

                var tag = await _context.ElectronicTollTags
                    .FirstOrDefaultAsync(t => t.CompanyId == targetCompanyId && t.TagNumber == cross.TagNumber, cancellationToken);
                if (tag != null)
                {
                    tag.BalanceAmount += claim.RefundAmount;
                }
            }
            else if (claim.ClaimStatus == "RECHAZADO")
            {
                cross.MatchedStatus = "DISPUTA_RECHAZADA";
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return MapToDisputeDto(claim);
    }

    private static TollCrossRecordDto MapToCrossDto(TollCrossRecord c) => new(
        c.Id,
        c.CompanyId,
        c.CrossFolio,
        c.TagNumber,
        c.TollBoothId,
        c.TollBoothName,
        c.HighwayName,
        c.VehicleEconomicNumber,
        c.DriverFullName,
        c.TripAssignmentFolio,
        c.CrossDateUtc,
        c.AxleConfigurationKey,
        c.DebitedAmount,
        c.MatchedStatus,
        c.SatInvoiceUuid,
        c.DisputedReason,
        c.IsApprovedForSettlement,
        c.Notes,
        c.CreatedAtUtc
    );

    private static TollDisputeClaimDto MapToDisputeDto(TollDisputeClaim d) => new(
        d.Id,
        d.CompanyId,
        d.ClaimFolio,
        d.CrossRecordId,
        d.TagNumber,
        d.DisputeReason,
        d.ClaimStatus,
        d.ClaimAmount,
        d.RefundAmount,
        d.ConcessionaireTicketNumber,
        d.ResolutionNotes,
        d.CreatedAtUtc
    );
}
