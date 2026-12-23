using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ThirdPartyCarrierService
{
    public async Task<Result<CarrierBankAccountDto>> CreateBankAccountAsync(CreateCarrierBankAccountDto dto, CancellationToken ct = default)
    {
        try
        {
            var carrier = await _context.ThirdPartyCarriers.FindAsync(new object[] { dto.ThirdPartyCarrierId }, ct);
            if (carrier == null)
                return Result<CarrierBankAccountDto>.Failure("El transportista permisionario especificado no existe.");

            if (dto.IsPrimary)
            {
                var existingAccounts = await _context.CarrierBankAccounts
                    .Where(a => a.ThirdPartyCarrierId == dto.ThirdPartyCarrierId && a.IsPrimary)
                    .ToListAsync(ct);
                foreach (var acc in existingAccounts)
                {
                    acc.IsPrimary = false;
                }
            }

            var account = new CarrierBankAccount
            {
                CompanyId = CurrentCompanyId,
                ThirdPartyCarrierId = dto.ThirdPartyCarrierId,
                BankName = dto.BankName.Trim(),
                AccountNumber = dto.AccountNumber.Trim(),
                ClabeInterbancaria = dto.ClabeInterbancaria.Trim(),
                Currency = dto.Currency,
                AccountHolder = dto.AccountHolder.Trim(),
                BranchName = dto.BranchName.Trim(),
                IsPrimary = dto.IsPrimary,
                Status = "Activo"
            };

            _context.CarrierBankAccounts.Add(account);
            await _context.SaveChangesAsync(ct);

            return Result<CarrierBankAccountDto>.Success(MapBankAccountToDto(account));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar cuenta bancaria para permisionario.");
            return Result<CarrierBankAccountDto>.Failure($"Error al registrar cuenta bancaria: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<CarrierBankAccountDto>>> GetBankAccountsAsync(int carrierId, CancellationToken ct = default)
    {
        try
        {
            var accounts = await _context.CarrierBankAccounts
                .AsNoTracking()
                .Where(a => a.ThirdPartyCarrierId == carrierId)
                .OrderByDescending(a => a.IsPrimary)
                .ThenBy(a => a.Id)
                .Select(a => MapBankAccountToDto(a))
                .ToListAsync(ct);

            return Result<IReadOnlyList<CarrierBankAccountDto>>.Success(accounts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar cuentas bancarias del permisionario {Id}.", carrierId);
            return Result<IReadOnlyList<CarrierBankAccountDto>>.Failure($"Error interno: {ex.Message}");
        }
    }

    public async Task<Result<CarrierAssignedEquipmentDto>> CreateEquipmentAsync(CreateCarrierAssignedEquipmentDto dto, CancellationToken ct = default)
    {
        try
        {
            var carrier = await _context.ThirdPartyCarriers.FindAsync(new object[] { dto.ThirdPartyCarrierId }, ct);
            if (carrier == null)
                return Result<CarrierAssignedEquipmentDto>.Failure("El transportista permisionario especificado no existe.");

            var equipment = new CarrierAssignedEquipment
            {
                CompanyId = CurrentCompanyId,
                ThirdPartyCarrierId = dto.ThirdPartyCarrierId,
                EconomicNumber = dto.EconomicNumber.Trim(),
                LicensePlate = dto.LicensePlate.Trim().ToUpperInvariant(),
                VehicleYear = dto.VehicleYear.Trim(),
                VehicleConfiguration = dto.VehicleConfiguration,
                InsuranceCarrier = dto.InsuranceCarrier.Trim(),
                InsurancePolicyNumber = dto.InsurancePolicyNumber.Trim(),
                InsuranceExpirationDate = dto.InsuranceExpirationDate,
                EnvironmentalPolicyNumber = dto.EnvironmentalPolicyNumber?.Trim() ?? string.Empty,
                DriverFullName = dto.DriverFullName.Trim(),
                DriverTaxIdRfc = dto.DriverTaxIdRfc?.Trim().ToUpperInvariant() ?? string.Empty,
                DriverLicenseNumber = dto.DriverLicenseNumber?.Trim().ToUpperInvariant() ?? string.Empty,
                Trailer1Plate = dto.Trailer1Plate.Trim().ToUpperInvariant(),
                Trailer1Type = dto.Trailer1Type,
                Trailer2Plate = dto.Trailer2Plate?.Trim().ToUpperInvariant(),
                Trailer2Type = dto.Trailer2Type,
                Status = "Disponible"
            };

            _context.CarrierAssignedEquipments.Add(equipment);
            await _context.SaveChangesAsync(ct);

            return Result<CarrierAssignedEquipmentDto>.Success(MapEquipmentToDto(equipment));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al dar de alta equipo vehicular de permisionario.");
            return Result<CarrierAssignedEquipmentDto>.Failure($"Error al registrar equipo: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<CarrierAssignedEquipmentDto>>> GetEquipmentListAsync(int carrierId, CancellationToken ct = default)
    {
        try
        {
            var list = await _context.CarrierAssignedEquipments
                .AsNoTracking()
                .Where(e => e.ThirdPartyCarrierId == carrierId)
                .OrderByDescending(e => e.Id)
                .Select(e => MapEquipmentToDto(e))
                .ToListAsync(ct);

            return Result<IReadOnlyList<CarrierAssignedEquipmentDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar equipo de permisionario {Id}.", carrierId);
            return Result<IReadOnlyList<CarrierAssignedEquipmentDto>>.Failure($"Error interno: {ex.Message}");
        }
    }

    private static CarrierBankAccountDto MapBankAccountToDto(CarrierBankAccount a) => new(
        a.Id,
        a.CompanyId,
        a.ThirdPartyCarrierId,
        a.BankName,
        a.AccountNumber,
        a.ClabeInterbancaria,
        a.Currency,
        a.AccountHolder,
        a.BranchName,
        a.IsPrimary,
        a.Status
    );

    private static CarrierAssignedEquipmentDto MapEquipmentToDto(CarrierAssignedEquipment e) => new(
        e.Id,
        e.CompanyId,
        e.ThirdPartyCarrierId,
        e.EconomicNumber,
        e.LicensePlate,
        e.VehicleYear,
        e.VehicleConfiguration,
        e.InsuranceCarrier,
        e.InsurancePolicyNumber,
        e.InsuranceExpirationDate,
        e.EnvironmentalPolicyNumber,
        e.DriverFullName,
        e.DriverTaxIdRfc,
        e.DriverLicenseNumber,
        e.Trailer1Plate,
        e.Trailer1Type,
        e.Trailer2Plate,
        e.Trailer2Type,
        e.Status
    );
}
