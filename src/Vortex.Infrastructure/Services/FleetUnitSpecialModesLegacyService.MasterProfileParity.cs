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

public partial class FleetUnitSpecialModesLegacyService
{
    private static readonly string[] AllowedVerificationCategories = ["ENVIRONMENTAL", "PHYSICAL_MECHANICAL"];

    public async Task<Result<UnitMasterProfileLegacyDto>> GetUnitMasterProfileAsync(
        int companyId,
        int unitId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || unitId <= 0)
            return Result<UnitMasterProfileLegacyDto>.Failure("Empresa y unidad válidas son obligatorias.", "VALIDATION_ERROR");

        var unit = await _context.Units
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == unitId && u.CompanyId == companyId && !u.IsDeleted, ct);
        if (unit is null)
            return Result<UnitMasterProfileLegacyDto>.Failure($"Unidad {unitId} no encontrada en la empresa {companyId}.", "NOT_FOUND");

        var ext = await _context.UnitLegacyExtendedProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.UnitId == unitId && !x.IsDeleted, ct);

        var circ = await _context.UnitMasterCirculationProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.UnitId == unitId && !x.IsDeleted, ct);

        var fin = await _context.UnitMasterFinancialProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.UnitId == unitId && !x.IsDeleted, ct);

        var verifications = await _context.UnitPeriodicVerifications
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.UnitId == unitId && !x.IsDeleted)
            .OrderBy(x => x.VerificationCategory)
            .ThenBy(x => x.PeriodNumber)
            .Select(x => new UnitPeriodicVerificationDto(
                x.Id,
                x.VerificationCategory,
                x.PeriodNumber,
                x.PeriodLabel,
                x.CertificateOrFolioNumber,
                x.VerificationDateUtc,
                x.InstallationDateUtc,
                x.HasDocument,
                x.Status))
            .ToListAsync(ct);

        var activeCrew = await _context.FleetTeamCrews
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && t.TractorUnitId == unitId && !t.IsDeleted)
            .OrderByDescending(t => t.Id)
            .Select(t => new UnitMasterAssignmentSnapshotDto(
                t.PrimaryOperatorName,
                t.SecondaryOperatorName,
                t.Trailer1EconomicNumber,
                t.Trailer2EconomicNumber,
                t.DollyEconomicNumber))
            .FirstOrDefaultAsync(ct) ?? new UnitMasterAssignmentSnapshotDto(null, null, null, null, null);

        return Result<UnitMasterProfileLegacyDto>.Success(new UnitMasterProfileLegacyDto(
            unit.Id,
            unit.CompanyId,
            unit.EconomicNumber,
            unit.Vin,
            unit.Plate,
            unit.UnitType,
            ext?.UnitSubType,
            unit.Brand,
            unit.ModelYear,
            circ?.StructureCode,
            circ?.MeasurementEquipment,
            circ?.ReserveDieselLiters ?? 0m,
            circ?.IsProductionUnit ?? false,
            circ?.TenenciaNumber,
            circ?.TenenciaYear,
            circ?.TenenciaAmount ?? 0m,
            circ?.CirculationCardNumber,
            circ?.CirculationCardIssueDateUtc,
            circ?.TransponderNumber,
            circ?.TransponderDateUtc,
            circ?.TransponderPlace,
            circ?.ManzanilloPortRegNumber,
            circ?.ManzanilloPortRegDateUtc,
            fin?.InvoiceNumber,
            fin?.InvoiceDateUtc,
            fin?.InvoiceAmount ?? 0m,
            fin?.InsuranceCoverage,
            fin?.PolicyEndorsement,
            fin?.DeductibleRcAmount ?? 0m,
            fin?.DeductibleTruckAmount ?? 0m,
            verifications,
            activeCrew,
            unit.Status));
    }

    public async Task<Result<UnitMasterProfileLegacyDto>> SaveUnitMasterProfileAsync(
        SaveUnitMasterProfileLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        var validation = await _masterValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<UnitMasterProfileLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var unit = await _context.Units
            .FirstOrDefaultAsync(u => u.Id == request.UnitId && u.CompanyId == request.CompanyId && !u.IsDeleted, ct);
        if (unit is null)
            return Result<UnitMasterProfileLegacyDto>.Failure($"Unidad {request.UnitId} no encontrada en la empresa {request.CompanyId}.", "NOT_FOUND");

        if (request.PeriodicVerifications is not null)
        {
            foreach (var item in request.PeriodicVerifications)
            {
                var cat = item.VerificationCategory?.Trim().ToUpperInvariant() ?? string.Empty;
                if (!AllowedVerificationCategories.Contains(cat) || item.PeriodNumber is < 1 or > 2)
                {
                    return Result<UnitMasterProfileLegacyDto>.Failure(
                        "Cada verificación periódica debe especificar ENVIRONMENTAL o PHYSICAL_MECHANICAL y periodo 1 o 2.",
                        "VALIDATION_ERROR");
                }
            }
        }

        var actor = ResolveActor(request.User, user);
        var now = DateTime.UtcNow;

        var circ = await _context.UnitMasterCirculationProfiles
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.UnitId == request.UnitId && !x.IsDeleted, ct);
        if (circ is null)
        {
            circ = new UnitMasterCirculationAndPortProfile
            {
                CompanyId = request.CompanyId,
                UnitId = request.UnitId,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.UnitMasterCirculationProfiles.Add(circ);
        }

        circ.StructureCode = request.StructureCode?.Trim();
        circ.MeasurementEquipment = request.MeasurementEquipment?.Trim();
        circ.ReserveDieselLiters = request.ReserveDieselLiters;
        circ.IsProductionUnit = request.IsProductionUnit;
        circ.TenenciaNumber = request.TenenciaNumber?.Trim();
        circ.TenenciaYear = request.TenenciaYear;
        circ.TenenciaAmount = request.TenenciaAmount;
        circ.CirculationCardNumber = request.CirculationCardNumber?.Trim();
        circ.CirculationCardIssueDateUtc = NormalizeUtc(request.CirculationCardIssueDateUtc);
        circ.TransponderNumber = request.TransponderNumber?.Trim();
        circ.TransponderDateUtc = NormalizeUtc(request.TransponderDateUtc);
        circ.TransponderPlace = request.TransponderPlace?.Trim();
        circ.ManzanilloPortRegNumber = request.ManzanilloPortRegNumber?.Trim();
        circ.ManzanilloPortRegDateUtc = NormalizeUtc(request.ManzanilloPortRegDateUtc);
        circ.Status = "ACTIVO";
        circ.UpdatedAtUtc = now;
        circ.UpdatedBy = actor;

        var fin = await _context.UnitMasterFinancialProfiles
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.UnitId == request.UnitId && !x.IsDeleted, ct);
        if (fin is null)
        {
            fin = new UnitMasterFinancialAndInsuranceProfile
            {
                CompanyId = request.CompanyId,
                UnitId = request.UnitId,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.UnitMasterFinancialProfiles.Add(fin);
        }

        fin.InvoiceNumber = request.InvoiceNumber?.Trim();
        fin.InvoiceDateUtc = NormalizeUtc(request.InvoiceDateUtc);
        fin.InvoiceAmount = request.InvoiceAmount;
        fin.InsuranceCoverage = string.IsNullOrWhiteSpace(request.InsuranceCoverage) ? null : request.InsuranceCoverage.Trim().ToUpperInvariant();
        fin.PolicyEndorsement = request.PolicyEndorsement?.Trim();
        fin.DeductibleRcAmount = request.DeductibleRcAmount;
        fin.DeductibleTruckAmount = request.DeductibleTruckAmount;
        fin.Status = "ACTIVO";
        fin.UpdatedAtUtc = now;
        fin.UpdatedBy = actor;

        if (request.PeriodicVerifications is not null)
        {
            foreach (var item in request.PeriodicVerifications)
            {
                var cat = item.VerificationCategory.Trim().ToUpperInvariant();
                var period = await _context.UnitPeriodicVerifications
                    .FirstOrDefaultAsync(v =>
                        v.CompanyId == request.CompanyId &&
                        v.UnitId == request.UnitId &&
                        v.VerificationCategory == cat &&
                        v.PeriodNumber == item.PeriodNumber &&
                        !v.IsDeleted,
                        ct);

                if (period is null)
                {
                    period = new UnitPeriodicVerificationRecord
                    {
                        CompanyId = request.CompanyId,
                        UnitId = request.UnitId,
                        VerificationCategory = cat,
                        PeriodNumber = item.PeriodNumber,
                        CreatedAtUtc = now,
                        CreatedBy = actor
                    };
                    _context.UnitPeriodicVerifications.Add(period);
                }

                period.PeriodLabel = item.PeriodLabel?.Trim();
                period.CertificateOrFolioNumber = item.CertificateOrFolioNumber?.Trim();
                period.VerificationDateUtc = NormalizeUtc(item.VerificationDateUtc);
                period.InstallationDateUtc = NormalizeUtc(item.InstallationDateUtc);
                period.HasDocument = item.HasDocument;
                period.Status = "ACTIVO";
                period.UpdatedAtUtc = now;
                period.UpdatedBy = actor;
            }
        }

        await _context.SaveChangesAsync(ct);
        return await GetUnitMasterProfileAsync(request.CompanyId, request.UnitId, ct);
    }

    public async Task<Result<string>> ClearUnitVerificationPeriodAsync(
        int companyId,
        int unitId,
        string category,
        int periodNumber,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || unitId <= 0)
            return Result<string>.Failure("Empresa y unidad válidas son obligatorias.", "VALIDATION_ERROR");

        var cat = category?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!AllowedVerificationCategories.Contains(cat) || periodNumber is < 1 or > 2)
            return Result<string>.Failure("Categoría o número de periodo inválido.", "VALIDATION_ERROR");

        var period = await _context.UnitPeriodicVerifications
            .FirstOrDefaultAsync(v =>
                v.CompanyId == companyId &&
                v.UnitId == unitId &&
                v.VerificationCategory == cat &&
                v.PeriodNumber == periodNumber &&
                !v.IsDeleted,
                ct);

        if (period is null)
            return Result<string>.Failure("Periodo de verificación no encontrado.", "NOT_FOUND");

        var actor = ResolveActor(user, "SYSTEM");
        period.PeriodLabel = null;
        period.CertificateOrFolioNumber = null;
        period.VerificationDateUtc = null;
        period.InstallationDateUtc = null;
        period.HasDocument = false;
        period.Status = "ELIMINADO";
        period.IsDeleted = true;
        period.DeletedAtUtc = DateTime.UtcNow;
        period.DeletedBy = actor;
        period.UpdatedAtUtc = DateTime.UtcNow;
        period.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"Periodo {periodNumber} ({cat}) limpiado correctamente.");
    }
}
