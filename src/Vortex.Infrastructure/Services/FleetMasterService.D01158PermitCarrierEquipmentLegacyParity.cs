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

public partial class FleetMasterService
{
    public async Task<Result<List<PermitCarrierEquipmentRosterLegacyDto>>> ListPermitCarrierEquipmentRosterLegacyAsync(
        int companyId,
        string? filter = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<PermitCarrierEquipmentRosterLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.PermitCarrierEquipmentRosterRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim();
            query = query.Where(x => x.EconomicNumber.Contains(term) || x.LicensePlate.Contains(term) || x.DriverFullName.Contains(term));
        }
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        var rows = await query.OrderBy(x => x.EconomicNumber).ToListAsync(ct);
        var nowUtc = DateTime.UtcNow;
        return Result<List<PermitCarrierEquipmentRosterLegacyDto>>.Success(rows.Select(r => MapCarrierEquipmentDto(r, nowUtc)).ToList());
    }

    public async Task<Result<PermitCarrierEquipmentRosterLegacyDto>> UpsertPermitCarrierEquipmentLegacyAsync(
        UpsertPermitCarrierEquipmentLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertPermitCarrierEquipmentLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PermitCarrierEquipmentRosterLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var eco = request.EconomicNumber.Trim().ToUpperInvariant();
        var entity = await _context.PermitCarrierEquipmentRosterRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.EconomicNumber == eco, ct);

        if (entity == null)
        {
            entity = new PermitCarrierEquipmentRosterRecord
            {
                CompanyId = request.CompanyId,
                EconomicNumber = eco,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _context.PermitCarrierEquipmentRosterRecords.Add(entity);
        }

        entity.LicensePlate = request.LicensePlate.Trim().ToUpperInvariant();
        entity.VehicleYear = request.VehicleYear.Trim();
        entity.VehicleConfiguration = request.VehicleConfiguration.Trim();
        entity.DriverFullName = request.DriverFullName.Trim();
        entity.DriverLicenseNumber = request.DriverLicenseNumber.Trim().ToUpperInvariant();
        entity.Trailer1Plate = request.Trailer1Plate?.Trim().ToUpperInvariant();
        entity.InsuranceCarrier = request.InsuranceCarrier.Trim();
        entity.InsurancePolicyNumber = request.InsurancePolicyNumber.Trim();
        entity.InsuranceExpirationDateUtc = request.InsuranceExpirationDateUtc;
        entity.Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant();
        entity.UpdatedBy = request.User.Trim();
        entity.UpdatedAtUtc = nowUtc;

        await _context.SaveChangesAsync(ct);
        return Result<PermitCarrierEquipmentRosterLegacyDto>.Success(MapCarrierEquipmentDto(entity, nowUtc));
    }

    private static PermitCarrierEquipmentRosterLegacyDto MapCarrierEquipmentDto(PermitCarrierEquipmentRosterRecord x, DateTime nowUtc)
    {
        return new PermitCarrierEquipmentRosterLegacyDto(
            x.Id, x.CompanyId, x.EconomicNumber, x.LicensePlate, x.VehicleYear,
            x.VehicleConfiguration, x.DriverFullName, x.DriverLicenseNumber,
            x.Trailer1Plate, x.InsuranceCarrier, x.InsurancePolicyNumber,
            x.InsuranceExpirationDateUtc, x.InsuranceExpirationDateUtc < nowUtc, x.Status);
    }
}
