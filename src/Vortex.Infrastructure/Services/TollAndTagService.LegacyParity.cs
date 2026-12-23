using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TollAndTagService
{
    public async Task<Result<LegacyTollBoothResultDto>> SaveLegacyTollBoothAsync(
        SaveLegacyTollBoothRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.CrossingType))
            return Result<LegacyTollBoothResultDto>.Failure("Favor de seleccionar un tipo de cruce (Incorporación,Cruce,Salida).");

        if (string.IsNullOrWhiteSpace(request.BoothName))
            return Result<LegacyTollBoothResultDto>.Failure("No se pudo guardar, por favor contacte a soporte");

        var companyId = request.CompanyId > 0 ? request.CompanyId : 1;
        var performer = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        HighwayTollBooth? booth = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            booth = await _context.HighwayTollBooths
                .FirstOrDefaultAsync(b => b.Id == request.Id.Value && b.CompanyId == companyId && !b.IsDeleted, cancellationToken);
        }

        if (booth == null)
        {
            var code = !string.IsNullOrWhiteSpace(request.BoothCode)
                ? request.BoothCode.Trim().ToUpperInvariant()
                : $"CAS-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";

            booth = new HighwayTollBooth
            {
                CompanyId = companyId,
                BoothCode = code,
                HighwaySection = request.SctOfficialName ?? request.BoothName.Trim(),
                ConcessionaireName = request.HasAgreement ? "CONVENIO" : "CAPUFE",
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _context.HighwayTollBooths.Add(booth);
        }

        booth.BoothName = request.BoothName.Trim();
        booth.HighwaySection = string.IsNullOrWhiteSpace(request.SctOfficialName) ? booth.HighwaySection : request.SctOfficialName.Trim();
        booth.RateC2 = request.Rate2;
        booth.RateC3 = request.Rate3;
        booth.RateC4 = request.Rate4;
        booth.RateC5 = request.Rate5;
        booth.RateC6 = request.Rate6;
        booth.RateC7 = request.Rate7;
        booth.RateC8 = request.Rate8;
        booth.RateC9 = request.Rate9;
        booth.Notes = request.Observations;
        booth.UpdatedAtUtc = DateTime.UtcNow;
        booth.UpdatedBy = performer;

        await _context.SaveChangesAsync(cancellationToken);

        var profile = await _context.TollBoothLegacyProfiles
            .FirstOrDefaultAsync(p => p.TollBoothId == booth.Id && p.CompanyId == companyId && !p.IsDeleted, cancellationToken);

        if (profile == null)
        {
            profile = new TollBoothLegacyProfile
            {
                CompanyId = companyId,
                TollBoothId = booth.Id,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _context.TollBoothLegacyProfiles.Add(profile);
        }

        profile.CrossingType = request.CrossingType.Trim();
        profile.SupplierId = request.SupplierId;
        profile.TaxId = request.TaxId;
        profile.SctOfficialName = request.SctOfficialName?.Trim() ?? string.Empty;
        profile.HasAgreement = request.HasAgreement;
        profile.HasTaxBreakdown = request.HasTaxBreakdown;
        profile.RateC1 = request.Rate1;
        profile.UpdatedAtUtc = DateTime.UtcNow;
        profile.UpdatedBy = performer;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<LegacyTollBoothResultDto>.Success(new LegacyTollBoothResultDto(
            booth.Id,
            booth.BoothCode,
            booth.BoothName,
            profile.CrossingType,
            profile.SupplierId,
            profile.TaxId,
            profile.SctOfficialName,
            profile.HasAgreement,
            profile.HasTaxBreakdown,
            "Guardado Correctamente"));
    }

    public async Task<Result<string>> DeleteLegacyTollBoothAsync(
        int boothId,
        int? companyId = null,
        string? user = null,
        CancellationToken cancellationToken = default)
    {
        var cid = companyId ?? 1;
        var booth = await _context.HighwayTollBooths
            .FirstOrDefaultAsync(b => b.Id == boothId && b.CompanyId == cid && !b.IsDeleted, cancellationToken);

        if (booth == null)
            return Result<string>.Failure("No se pudo eliminar, por favor contacte a soporte");

        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        booth.IsDeleted = true;
        booth.Status = "INACTIVO";
        booth.DeletedAtUtc = DateTime.UtcNow;
        booth.DeletedBy = performer;

        var profile = await _context.TollBoothLegacyProfiles
            .FirstOrDefaultAsync(p => p.TollBoothId == booth.Id && p.CompanyId == cid && !p.IsDeleted, cancellationToken);

        if (profile != null)
        {
            profile.IsDeleted = true;
            profile.DeletedAtUtc = DateTime.UtcNow;
            profile.DeletedBy = performer;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Eliminado Correctamente");
    }

    public async Task<Result<UnreconciledTollCrossResultDto>> SaveUnreconciledTollCrossAsync(
        SaveUnreconciledTollCrossRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!request.CrossDateUtc.HasValue || request.CrossDateUtc.Value == default)
            return Result<UnreconciledTollCrossResultDto>.Failure("Capture la fecha");

        var companyId = request.CompanyId > 0 ? request.CompanyId : 1;
        var performer = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        TollCrossRecord? record = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            record = await _context.TollCrossRecords
                .FirstOrDefaultAsync(r => r.Id == request.Id.Value && r.CompanyId == companyId && !r.IsDeleted, cancellationToken);
        }

        if (record == null)
        {
            var seq = await _context.TollCrossRecords.CountAsync(r => r.CompanyId == companyId, cancellationToken) + 1;
            record = new TollCrossRecord
            {
                CompanyId = companyId,
                CrossFolio = $"CRS-{DateTime.UtcNow:yyyyMMdd}-{seq:D4}",
                MatchedStatus = "PENDIENTE_CONCILIAR",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _context.TollCrossRecords.Add(record);
        }

        record.TagNumber = request.TagNumber?.Trim() ?? string.Empty;
        record.VehicleEconomicNumber = request.VehicleEconomicNumber?.Trim() ?? string.Empty;
        record.CrossDateUtc = DateTime.SpecifyKind(request.CrossDateUtc.Value, DateTimeKind.Utc);
        record.TollBoothName = request.TollBoothName?.Trim() ?? string.Empty;
        record.HighwayName = request.PlazaCode?.Trim() ?? string.Empty;
        record.AxleConfigurationKey = string.IsNullOrWhiteSpace(request.ClassCode) ? "C5" : request.ClassCode.Trim();
        record.DebitedAmount = request.DebitedAmount;
        record.LaneNumber = request.LaneNumber?.Trim();
        record.ClassCode = request.ClassCode?.Trim();
        record.RecordSequenceNumber = request.RecordSequenceNumber?.Trim();
        record.RemainingBalance = request.RemainingBalance;
        record.UpdatedAtUtc = DateTime.UtcNow;
        record.UpdatedBy = performer;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<UnreconciledTollCrossResultDto>.Success(new UnreconciledTollCrossResultDto(
            record.Id,
            record.CrossFolio,
            record.TagNumber,
            record.TollBoothName,
            record.CrossDateUtc,
            record.DebitedAmount,
            record.RemainingBalance,
            "Caseta guardada correctamente"));
    }

    public async Task<Result<string>> DeleteUnreconciledTollCrossBatchAsync(
        IEnumerable<int> ids,
        int? companyId = null,
        string? user = null,
        CancellationToken cancellationToken = default)
    {
        var idList = ids?.Where(x => x > 0).Distinct().ToList() ?? new List<int>();
        if (idList.Count == 0)
            return Result<string>.Failure("No se pudo eliminar la caseta, contacte a soporte");

        var cid = companyId ?? 1;
        var targets = await _context.TollCrossRecords
            .Where(r => r.CompanyId == cid && idList.Contains(r.Id) && !r.IsDeleted)
            .ToListAsync(cancellationToken);

        if (targets.Count == 0)
            return Result<string>.Failure("No se pudo eliminar la caseta, contacte a soporte");

        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        foreach (var item in targets)
        {
            item.IsDeleted = true;
            item.DeletedAtUtc = DateTime.UtcNow;
            item.DeletedBy = performer;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Caseta eliminada");
    }
}
