using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TrailerInterchangeService
{
    public async Task<PagedResult<ForeignTrailerYardMovementDto>> GetYardMovementsAsync(
        int companyId, int page, int pageSize, string? trailerNumber = null, CancellationToken ct = default)
    {
        var query = _context.ForeignTrailerYardMovements
            .Include(m => m.TrailerLineOwner)
            .Where(m => m.CompanyId == companyId && !m.IsDeleted)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(trailerNumber))
        {
            var t = trailerNumber.Trim().ToLower();
            query = query.Where(m => m.TrailerNumber.ToLower().Contains(t));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(m => m.MovementDateUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(m => new ForeignTrailerYardMovementDto(
                m.Id,
                m.CompanyId,
                m.MovementFolio,
                m.TrailerNumber,
                m.TrailerLineOwnerId,
                m.TrailerLineOwner != null ? m.TrailerLineOwner.LineName : string.Empty,
                m.MovementType,
                m.MovementDateUtc,
                m.SourceYardLocation,
                m.DestinationYardLocation,
                m.SourceBayNumber,
                m.DestinationBayNumber,
                m.TractorEconomicNumber,
                m.DriverFullName,
                m.RelatedOrderId,
                m.RelatedOrderFolio,
                m.EntryDateUtc,
                m.ExitDateUtc,
                m.DaysInYard,
                m.FreeDaysGranted,
                m.DemurrageDays,
                m.PerDiemRateUsd,
                m.TotalDemurrageAmountUsd,
                m.DemurrageStatus,
                m.Observations
            ))
            .ToListAsync(ct);

        return PagedResult<ForeignTrailerYardMovementDto>.Create(items, page, pageSize, total);
    }

    public async Task<Result<ForeignTrailerYardMovementDto>> CreateYardMovementAsync(RegisterYardMovementDto dto, CancellationToken ct = default)
    {
        var valResult = await _registerMovementValidator.ValidateAsync(dto, ct);
        if (!valResult.IsValid)
            return Result<ForeignTrailerYardMovementDto>.Failure(string.Join(", ", valResult.Errors.Select(e => e.ErrorMessage)));

        var line = await _context.TrailerLineOwners
            .FirstOrDefaultAsync(l => l.Id == dto.TrailerLineOwnerId && l.CompanyId == dto.CompanyId && !l.IsDeleted, ct);

        if (line == null)
            return Result<ForeignTrailerYardMovementDto>.Failure("Línea de remolque no encontrada.");

        var count = await _context.ForeignTrailerYardMovements.CountAsync(m => m.CompanyId == dto.CompanyId, ct);
        var folio = $"MOV-TR-{DateTime.UtcNow:yyyy}-{(count + 1):D5}";

        var movement = new ForeignTrailerYardMovement
        {
            CompanyId = dto.CompanyId,
            MovementFolio = folio,
            TrailerNumber = dto.TrailerNumber.Trim().ToUpperInvariant(),
            TrailerLineOwnerId = dto.TrailerLineOwnerId,
            MovementType = dto.MovementType,
            MovementDateUtc = DateTime.UtcNow,
            SourceYardLocation = dto.SourceYardLocation,
            DestinationYardLocation = dto.DestinationYardLocation,
            SourceBayNumber = dto.SourceBayNumber,
            DestinationBayNumber = dto.DestinationBayNumber,
            TractorEconomicNumber = dto.TractorEconomicNumber.Trim().ToUpperInvariant(),
            DriverFullName = dto.DriverFullName.Trim(),
            RelatedOrderId = dto.RelatedOrderId,
            RelatedOrderFolio = dto.RelatedOrderFolio,
            EntryDateUtc = DateTime.UtcNow,
            FreeDaysGranted = line.FreeDaysAllowed,
            PerDiemRateUsd = line.DefaultDailyPerDiemUsd,
            DemurrageStatus = "DENTRO_DE_TIEMPO_LIBRE",
            Observations = dto.Observations,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "Controlador Patio"
        };

        _context.ForeignTrailerYardMovements.Add(movement);
        await _context.SaveChangesAsync(ct);

        return Result<ForeignTrailerYardMovementDto>.Success(new ForeignTrailerYardMovementDto(
            movement.Id,
            movement.CompanyId,
            movement.MovementFolio,
            movement.TrailerNumber,
            movement.TrailerLineOwnerId,
            line.LineName,
            movement.MovementType,
            movement.MovementDateUtc,
            movement.SourceYardLocation,
            movement.DestinationYardLocation,
            movement.SourceBayNumber,
            movement.DestinationBayNumber,
            movement.TractorEconomicNumber,
            movement.DriverFullName,
            movement.RelatedOrderId,
            movement.RelatedOrderFolio,
            movement.EntryDateUtc,
            movement.ExitDateUtc,
            movement.DaysInYard,
            movement.FreeDaysGranted,
            movement.DemurrageDays,
            movement.PerDiemRateUsd,
            movement.TotalDemurrageAmountUsd,
            movement.DemurrageStatus,
            movement.Observations
        ));
    }

    public async Task<Result<TrailerDemurrageResultDto>> CalculateDemurrageAsync(CalculateTrailerDemurrageDto dto, CancellationToken ct = default)
    {
        var movement = await _context.ForeignTrailerYardMovements
            .Include(m => m.TrailerLineOwner)
            .FirstOrDefaultAsync(m => m.Id == dto.MovementId && m.CompanyId == dto.CompanyId && !m.IsDeleted, ct);

        if (movement == null)
            return Result<TrailerDemurrageResultDto>.Failure("Movimiento de remolque no encontrado.");

        var asOf = dto.CalculationAsOfDateUtc > DateTime.MinValue ? dto.CalculationAsOfDateUtc : DateTime.UtcNow;
        var totalDays = Math.Max(0, (int)(asOf - movement.EntryDateUtc).TotalDays);
        var billableDays = Math.Max(0, totalDays - movement.FreeDaysGranted);
        var totalAmount = billableDays * movement.PerDiemRateUsd;

        movement.DaysInYard = totalDays;
        movement.DemurrageDays = billableDays;
        movement.TotalDemurrageAmountUsd = totalAmount;
        movement.DemurrageStatus = billableDays > 0 ? "EN_DEMORAS" : "DENTRO_DE_TIEMPO_LIBRE";
        movement.UpdatedAtUtc = DateTime.UtcNow;

                var rawToken = $"DEMURRAGE:{movement.MovementFolio}:{movement.TrailerNumber}:{billableDays}:{totalAmount}:{DateTime.UtcNow:yyyyMMddHH}";
        var hashToken = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawToken);

        await _context.SaveChangesAsync(ct);

        return Result<TrailerDemurrageResultDto>.Success(new TrailerDemurrageResultDto(
            movement.Id,
            movement.MovementFolio,
            movement.TrailerNumber,
            movement.TrailerLineOwner?.LineName ?? "Línea Desconocida",
            totalDays,
            movement.FreeDaysGranted,
            billableDays,
            movement.PerDiemRateUsd,
            totalAmount,
            movement.DemurrageStatus,
            hashToken
        ));
    }

    public async Task<PagedResult<InterchangeAuthorizedTractorDto>> GetAuthorizedTractorsAsync(
        int companyId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _context.InterchangeAuthorizedTractors
            .Where(t => t.CompanyId == companyId && !t.IsDeleted)
            .AsNoTracking();

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(t => t.UnitEconomicNumber)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new InterchangeAuthorizedTractorDto(
                t.Id,
                t.CompanyId,
                t.UnitEconomicNumber,
                t.VinNumber,
                t.PlateNumber,
                t.DotNumber,
                t.McNumber,
                t.HasCtpatCertification,
                t.HasFastApprovedPermit,
                t.AxleCount,
                t.IsActive,
                t.Notes
            ))
            .ToListAsync(ct);

        return PagedResult<InterchangeAuthorizedTractorDto>.Create(items, page, pageSize, total);
    }

    public async Task<Result<InterchangeAuthorizedTractorDto>> CreateAuthorizedTractorAsync(RegisterAuthorizedTractorDto dto, CancellationToken ct = default)
    {
        var valResult = await _registerTractorValidator.ValidateAsync(dto, ct);
        if (!valResult.IsValid)
            return Result<InterchangeAuthorizedTractorDto>.Failure(string.Join(", ", valResult.Errors.Select(e => e.ErrorMessage)));

        var exists = await _context.InterchangeAuthorizedTractors
            .AnyAsync(t => t.CompanyId == dto.CompanyId && t.UnitEconomicNumber == dto.UnitEconomicNumber.Trim().ToUpperInvariant() && !t.IsDeleted, ct);

        if (exists)
            return Result<InterchangeAuthorizedTractorDto>.Failure($"La unidad '{dto.UnitEconomicNumber}' ya está registrada.");

        var tractor = new InterchangeAuthorizedTractor
        {
            CompanyId = dto.CompanyId,
            UnitEconomicNumber = dto.UnitEconomicNumber.Trim().ToUpperInvariant(),
            VinNumber = dto.VinNumber.Trim().ToUpperInvariant(),
            PlateNumber = dto.PlateNumber.Trim().ToUpperInvariant(),
            DotNumber = dto.DotNumber?.Trim(),
            McNumber = dto.McNumber?.Trim(),
            HasCtpatCertification = dto.HasCtpatCertification,
            HasFastApprovedPermit = dto.HasFastApprovedPermit,
            AxleCount = dto.AxleCount,
            IsActive = true,
            Notes = dto.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "Control Flota"
        };

        _context.InterchangeAuthorizedTractors.Add(tractor);
        await _context.SaveChangesAsync(ct);

        return Result<InterchangeAuthorizedTractorDto>.Success(new InterchangeAuthorizedTractorDto(
            tractor.Id,
            tractor.CompanyId,
            tractor.UnitEconomicNumber,
            tractor.VinNumber,
            tractor.PlateNumber,
            tractor.DotNumber,
            tractor.McNumber,
            tractor.HasCtpatCertification,
            tractor.HasFastApprovedPermit,
            tractor.AxleCount,
            tractor.IsActive,
            tractor.Notes
        ));
    }

    public async Task<List<TrailerAvailabilityDto>> GetTrailerAvailabilityAsync(int companyId, CancellationToken ct = default)
    {
        var activeMovements = await _context.ForeignTrailerYardMovements
            .Include(m => m.TrailerLineOwner)
            .Where(m => m.CompanyId == companyId && !m.IsDeleted && m.ExitDateUtc == null)
            .OrderByDescending(m => m.MovementDateUtc)
            .AsNoTracking()
            .ToListAsync(ct);

        var list = new List<TrailerAvailabilityDto>();
        var seenTrailers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var m in activeMovements)
        {
            if (seenTrailers.Add(m.TrailerNumber))
            {
                var daysInYard = Math.Max(0, (int)(DateTime.UtcNow - m.EntryDateUtc).TotalDays);
                var inDemurrage = daysInYard > m.FreeDaysGranted;

                list.Add(new TrailerAvailabilityDto(
                    m.TrailerNumber,
                    m.TrailerLineOwner?.LineCode ?? "GEN",
                    m.TrailerLineOwner?.LineName ?? "General",
                    m.DestinationBayNumber ?? m.SourceBayNumber ?? "BAHIA-GRAL",
                    m.MovementType == "CARGA_DESCARGA" ? "CARGADO_EN_PATIO" : "VACIO_DISPONIBLE",
                    daysInYard,
                    inDemurrage,
                    m.MovementDateUtc
                ));
            }
        }

        return list;
    }
}
