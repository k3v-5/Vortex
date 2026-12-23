using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.YardManagement;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class YardManagementService
{
    #region Control de Caseta y Gate Pass (YardVehicleCheckIn)

    public async Task<Result<List<YardVehicleCheckInDto>>> GetCheckInsAsync(int? yardId = null, CancellationToken ct = default)
    {
        try
        {
            var query = _context.YardVehicleCheckIns.AsNoTracking();
            if (yardId.HasValue && yardId.Value > 0)
            {
                query = query.Where(c => c.YardFacilityId == yardId.Value);
            }

            var checkIns = await query.OrderByDescending(c => c.EventDateTimeUtc).ToListAsync(ct);
            var yardIds = checkIns.Select(c => c.YardFacilityId).Distinct().ToList();
            var yards = await _context.YardFacilities
                .AsNoTracking()
                .Where(y => yardIds.Contains(y.Id))
                .ToDictionaryAsync(y => y.Id, ct);

            var dtos = checkIns.Select(c => new YardVehicleCheckInDto(
                c.Id,
                c.CompanyId,
                c.YardFacilityId,
                yards.TryGetValue(c.YardFacilityId, out var y) ? y.YardName : string.Empty,
                c.GatePassFolio,
                c.AccessType,
                c.VehicleType,
                c.EconomicNumber,
                c.LicensePlate,
                c.Trailer1Number,
                c.Trailer2Number,
                c.DollyNumber,
                c.DriverId,
                c.DriverName,
                c.CarrierCompany,
                c.EventDateTimeUtc,
                c.OdometerKm,
                c.SecuritySealNumber,
                c.Inspection17PointsPassed,
                c.HasCargoDiscrepancy,
                c.GateGuardUser,
                c.Observations,
                c.CheckInSignatureSha256
            )).ToList();

            return Result<List<YardVehicleCheckInDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar registros de caseta.");
            return Result<List<YardVehicleCheckInDto>>.Failure("Error al consultar caseta: " + ex.Message);
        }
    }

    public async Task<Result<YardVehicleCheckInDto>> CreateGatePassAsync(RegisterGatePassCommand command, CancellationToken ct = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(command.GatePassFolio))
            {
                return Result<YardVehicleCheckInDto>.Failure("El folio de pase de caseta es obligatorio.");
            }

            var policy = _policyProvider.GetPolicy<IYardManagementPolicy>(CurrentCompanyId);

            var yard = await _context.YardFacilities
                .AsNoTracking()
                .FirstOrDefaultAsync(y => y.Id == command.YardFacilityId, ct);

            if (yard == null)
            {
                return Result<YardVehicleCheckInDto>.Failure($"No se encontró el patio con ID {command.YardFacilityId}.");
            }

            var entity = new YardVehicleCheckIn
            {
                CompanyId = CurrentCompanyId,
                YardFacilityId = command.YardFacilityId,
                GatePassFolio = command.GatePassFolio.Trim(),
                AccessType = command.AccessType,
                VehicleType = command.VehicleType,
                EconomicNumber = command.EconomicNumber?.Trim() ?? string.Empty,
                LicensePlate = command.LicensePlate?.Trim() ?? string.Empty,
                Trailer1Number = command.Trailer1Number?.Trim() ?? string.Empty,
                Trailer2Number = command.Trailer2Number?.Trim() ?? string.Empty,
                DollyNumber = command.DollyNumber?.Trim() ?? string.Empty,
                DriverId = command.DriverId,
                DriverName = command.DriverName.Trim(),
                CarrierCompany = command.CarrierCompany?.Trim() ?? "Flota Propia",
                EventDateTimeUtc = command.EventDateTimeUtc,
                OdometerKm = command.OdometerKm,
                SecuritySealNumber = command.SecuritySealNumber?.Trim() ?? string.Empty,
                Inspection17PointsPassed = command.Inspection17PointsPassed,
                HasCargoDiscrepancy = command.HasCargoDiscrepancy,
                GateGuardUser = command.GateGuardUser.Trim(),
                Observations = command.Observations ?? string.Empty,
                CreatedBy = command.GateGuardUser.Trim(),
                CreatedAtUtc = DateTime.UtcNow
            };

            if (!policy.CanAuthorizeGatePass(entity, out var error))
            {
                return Result<YardVehicleCheckInDto>.Failure(error);
            }

            entity.CheckInSignatureSha256 = ComputeCheckInSignature(entity);

            _context.YardVehicleCheckIns.Add(entity);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Pase de caseta {Folio} ({Access}) registrado para patio {Yard}.", entity.GatePassFolio, entity.AccessType, yard.YardCode);

            return Result<YardVehicleCheckInDto>.Success(new YardVehicleCheckInDto(
                entity.Id,
                entity.CompanyId,
                entity.YardFacilityId,
                yard.YardName,
                entity.GatePassFolio,
                entity.AccessType,
                entity.VehicleType,
                entity.EconomicNumber,
                entity.LicensePlate,
                entity.Trailer1Number,
                entity.Trailer2Number,
                entity.DollyNumber,
                entity.DriverId,
                entity.DriverName,
                entity.CarrierCompany,
                entity.EventDateTimeUtc,
                entity.OdometerKm,
                entity.SecuritySealNumber,
                entity.Inspection17PointsPassed,
                entity.HasCargoDiscrepancy,
                entity.GateGuardUser,
                entity.Observations,
                entity.CheckInSignatureSha256
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar pase de caseta.");
            return Result<YardVehicleCheckInDto>.Failure("Error al registrar pase de caseta: " + ex.Message);
        }
    }

    private static string ComputeCheckInSignature(YardVehicleCheckIn c)
    {
        var raw = $"{c.CompanyId}|{c.YardFacilityId}|{c.GatePassFolio}|{c.AccessType}|{c.EconomicNumber}|{c.Trailer1Number}|{c.EventDateTimeUtc:s}";
                return Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(raw);
    }

    #endregion
}
