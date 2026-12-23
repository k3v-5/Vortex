using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class RoutePlanningService
{
    public async Task<Result<ClientRouteTariffConfigLegacyDto>> GetClientRouteTariffConfigLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ClientRouteTariffConfigLegacyDto>.Failure("Empresa requerida.");

        var usesMatrixParam = await _context.CompanyParameterSettings
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted &&
                        p.ParameterKey.ToUpper() == "USA_CALCULO_MATRIZSUELDOS_X_TARIFA")
            .Select(p => p.ParameterValue)
            .FirstOrDefaultAsync(ct);

        var usesOperatorSalaryMatrix = string.Equals(usesMatrixParam?.Trim(), "1", StringComparison.OrdinalIgnoreCase)
            || string.Equals(usesMatrixParam?.Trim(), "TRUE", StringComparison.OrdinalIgnoreCase)
            || string.Equals(usesMatrixParam?.Trim(), "SI", StringComparison.OrdinalIgnoreCase);

        var operatorMatrices = await _context.OperatorSalaryMatrixRuleRecords
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId && !m.IsDeleted)
            .OrderBy(m => m.BeneficiaryName)
            .Select(m => new OperatorMatrixOptionLegacyDto(
                m.Id,
                string.IsNullOrWhiteSpace(m.BeneficiaryName) ? $"MATRIZ-{m.Id}" : m.BeneficiaryName!))
            .ToListAsync(ct);

        var brands = await _context.VehicleBrandLegacyRecords
            .AsNoTracking()
            .Where(b => !b.IsDeleted && (b.CompanyId == companyId || b.IsGlobal))
            .OrderBy(b => b.BrandName)
            .Select(b => new BrandCatalogOptionLegacyDto(b.Id, b.BrandName))
            .ToListAsync(ct);

        return Result<ClientRouteTariffConfigLegacyDto>.Success(
            new ClientRouteTariffConfigLegacyDto(usesOperatorSalaryMatrix, operatorMatrices, brands));
    }

    public async Task<Result<IReadOnlyList<ClientRouteTariffLegacyDto>>> ListClientRouteTariffsLegacyAsync(
        int companyId,
        int? customerId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ClientRouteTariffLegacyDto>>.Failure("Empresa requerida.");

        var query = _context.ClientRouteTariffMasters
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted);

        if (customerId.HasValue && customerId.Value > 0)
            query = query.Where(t => t.CustomerId == customerId.Value);

        var masters = await query.OrderByDescending(t => t.Id).ToListAsync(ct);
        var list = new List<ClientRouteTariffLegacyDto>(masters.Count);
        foreach (var master in masters)
        {
            list.Add(await BuildClientTariffDtoAsync(companyId, master, ct));
        }

        return Result<IReadOnlyList<ClientRouteTariffLegacyDto>>.Success(list);
    }

    public async Task<Result<ClientRouteTariffLegacyDto>> GetClientRouteTariffByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ClientRouteTariffLegacyDto>.Failure("Empresa requerida.");

        var master = await _context.ClientRouteTariffMasters
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == companyId && !t.IsDeleted, ct);

        if (master == null)
            return Result<ClientRouteTariffLegacyDto>.Failure("Tarifa de cliente no encontrada.", "NOT_FOUND");

        return Result<ClientRouteTariffLegacyDto>.Success(await BuildClientTariffDtoAsync(companyId, master, ct));
    }

    public async Task<Result<ClientRouteTariffSaveLegacyResultDto>> SaveClientRouteTariffLegacyAsync(
        int companyId,
        SaveClientRouteTariffLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ClientRouteTariffSaveLegacyResultDto>.Failure("Empresa requerida.");

        if (request.CustomerId <= 0)
            return Result<ClientRouteTariffSaveLegacyResultDto>.Failure("El cliente solicitante es obligatorio.");

        if (!TryParseLegacyCurrency(request.BanderazoRaw, out var flagfallAmount))
            return Result<ClientRouteTariffSaveLegacyResultDto>.Failure("Importe de Banderazo incorrecto");

        var actor = !string.IsNullOrWhiteSpace(request.User)
            ? request.User.Trim()
            : (!string.IsNullOrWhiteSpace(user) ? user.Trim() : "SYSTEM");

        var isUpdate = request.Id > 0;
        ClientRouteTariffMaster? master;
        if (isUpdate)
        {
            master = await _context.ClientRouteTariffMasters
                .FirstOrDefaultAsync(t => t.Id == request.Id && t.CompanyId == companyId && !t.IsDeleted, ct);
            if (master == null)
                return Result<ClientRouteTariffSaveLegacyResultDto>.Failure("Tarifa de cliente no encontrada.", "NOT_FOUND");
        }
        else
        {
            master = new ClientRouteTariffMaster
            {
                CompanyId = companyId,
                LegacyStatus = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.ClientRouteTariffMasters.Add(master);
        }

        master.CustomerId = request.CustomerId;
        master.CustomerName = string.IsNullOrWhiteSpace(request.CustomerName) ? $"CLI-{request.CustomerId}" : request.CustomerName.Trim();
        master.ManufacturerId = request.ManufacturerId;
        master.ManufacturerName = request.ManufacturerName?.Trim() ?? string.Empty;
        master.OriginLocalityId = request.OriginLocalityId;
        master.DestinationLocalityId = request.DestinationLocalityId;
        master.OriginStateId = request.OriginStateId;
        master.DestinationStateId = request.DestinationStateId;
        master.AlternateLocalityId = request.AlternateLocalityId;
        master.AlternateLocalityName = request.AlternateLocalityName?.Trim() ?? string.Empty;
        master.Kilometers = request.Kilometers < 0m ? 0m : request.Kilometers;
        master.Corridor = request.Corridor?.Trim() ?? string.Empty;
        master.Zone = request.Zone?.Trim() ?? string.Empty;
        master.Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant();
        master.EffectiveFrom = request.EffectiveFrom == default ? DateTime.UtcNow.Date : request.EffectiveFrom.Date;
        master.OperatorMatrixId = request.OperatorMatrixId;
        master.Notes = request.Notes?.Trim() ?? string.Empty;
        master.UpdatedAtUtc = DateTime.UtcNow;
        master.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        var detail = new ClientRouteTariffRateDetail
        {
            CompanyId = companyId,
            ClientRouteTariffMasterId = master.Id,
            EffectiveDate = master.EffectiveFrom,
            BillingTypePrimary = string.IsNullOrWhiteSpace(request.BillingTypePrimary) ? "POR_VIAJE" : request.BillingTypePrimary.Trim(),
            RatePerVehicle = request.RatePerVehicle,
            RatePerTrip = request.RatePerTrip,
            RatePerKm = request.RatePerKm,
            OtherCharge = request.OtherCharge,
            BillingTypeSecondary = string.IsNullOrWhiteSpace(request.BillingTypeSecondary) ? "POR_VIAJE" : request.BillingTypeSecondary.Trim(),
            RatePerVehicleSec = request.RatePerVehicleSec,
            RatePerTripSec = request.RatePerTripSec,
            RatePerKmSec = request.RatePerKmSec,
            OtherChargeSec = request.OtherChargeSec,
            AutoHaulerCapacity = request.AutoHaulerCapacity,
            FlagfallAmount = flagfallAmount,
            BranchLineAmount = request.BranchLineAmount,
            TollTariffAmount = request.TollTariffAmount,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };
        _context.ClientRouteTariffRateDetails.Add(detail);
        await _context.SaveChangesAsync(ct);

        var msg = isUpdate
            ? $"El registro <b>{master.Id}</b> fue actualizado!."
            : $"El registro <b>{master.Id}</b> fue Agregado!.";

        var dto = await BuildClientTariffDtoAsync(companyId, master, ct);
        return Result<ClientRouteTariffSaveLegacyResultDto>.Success(new ClientRouteTariffSaveLegacyResultDto(master.Id, msg, dto));
    }

    public async Task<Result<string>> DeleteClientRouteTariffRateLegacyAsync(
        int companyId, int tariffId, int rateDetailId, string user, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var detail = await _context.ClientRouteTariffRateDetails
            .FirstOrDefaultAsync(r => r.Id == rateDetailId && r.ClientRouteTariffMasterId == tariffId && r.CompanyId == companyId && !r.IsDeleted, ct);
        if (detail == null)
            return Result<string>.Failure("Importe de tarifa no encontrado.", "NOT_FOUND");

        detail.IsDeleted = true;
        detail.IsActive = false;
        detail.DeletedAtUtc = DateTime.UtcNow;
        detail.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($" Importe {rateDetailId} Eliminado.");
    }

    public async Task<Result<string>> DeleteClientRouteTariffLegacyAsync(
        int companyId, int tariffId, string user, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var master = await _context.ClientRouteTariffMasters
            .FirstOrDefaultAsync(t => t.Id == tariffId && t.CompanyId == companyId && !t.IsDeleted, ct);
        if (master == null)
            return Result<string>.Failure("Tarifa de cliente no encontrada.", "NOT_FOUND");

        master.LegacyStatus = "ELIMINADO";
        master.IsDeleted = true;
        master.DeletedAtUtc = DateTime.UtcNow;
        master.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro <b>{tariffId}</b> fue Eliminado!.");
    }

    private static bool TryParseLegacyCurrency(string? raw, out decimal value)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            value = 0m;
            return true;
        }

        var cleaned = raw.Trim().Replace("$", string.Empty).Replace(",", string.Empty).Replace(" ", string.Empty);
        return decimal.TryParse(cleaned, NumberStyles.Number | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value)
            && value >= 0m;
    }
}
