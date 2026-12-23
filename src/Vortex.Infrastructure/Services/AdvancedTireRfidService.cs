using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class AdvancedTireRfidService : IAdvancedTireRfidService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<AdvancedTireRfidService> _logger;

    public AdvancedTireRfidService(
        VortexDbContext dbContext,
        ITenantContext tenantContext,
        ITenantPolicyProvider policyProvider,
        ILogger<AdvancedTireRfidService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _policyProvider = policyProvider;
        _logger = logger;
    }

    private int GetEffectiveCompanyId() =>
        _tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1;

    public async Task<Result<AdvancedTireDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var startOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        var totalActiveTires = await _dbContext.VehicleTireAssets
            .CountAsync(x => x.CompanyId == companyId && !x.IsDeleted, ct);

        var rfidEquipped = await _dbContext.TireRfidTagPairings
            .CountAsync(x => x.CompanyId == companyId && x.IsActiveTag && !x.IsDeleted, ct);

        var rfidPercentage = totalActiveTires > 0
            ? Math.Round(((decimal)rfidEquipped / totalActiveTires) * 100m, 1)
            : 0m;

        var casingsInEval = await _dbContext.TireCasingRetreadEvaluations
            .CountAsync(x => x.CompanyId == companyId && !x.IsDeleted, ct);

        var dismountsMonth = await _dbContext.TireDismountAndScrapRecords
            .CountAsync(x => x.CompanyId == companyId && x.DismountDateUtc >= startOfMonth && !x.IsDeleted, ct);

        var alignmentAlerts = await _dbContext.TireAxleWearAnalyses
            .CountAsync(x => x.CompanyId == companyId && x.MechanicalDiagnostic != "DESGASTE_UNIFORME" && !x.IsDeleted, ct);

        var casingsAwaitingPlant = await _dbContext.TireRetreadOrders
            .CountAsync(x => x.CompanyId == companyId && x.Status == "EN_PROCESO_PLANTA" && !x.IsDeleted, ct);

        var scrapDecommissioned = await _dbContext.TireDismountAndScrapRecords
            .CountAsync(x => x.CompanyId == companyId && x.DispositionDestination == "SCRAP_DESECHO_DEFINITIVO" && !x.IsDeleted, ct);

        var summary = new AdvancedTireDashboardSummaryDto(
            totalActiveTires,
            rfidEquipped,
            rfidPercentage,
            casingsInEval,
            dismountsMonth,
            alignmentAlerts,
            casingsAwaitingPlant,
            scrapDecommissioned
        );

        return Result<AdvancedTireDashboardSummaryDto>.Success(summary);
    }

    public async Task<Result<IReadOnlyList<TireRfidPairingDto>>> GetRfidPairingsAsync(CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var list = await _dbContext.TireRfidTagPairings
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderByDescending(x => x.PairingDateUtc)
            .Select(x => new TireRfidPairingDto(
                x.Id,
                x.CompanyId,
                x.TireAssetId,
                x.TireCode,
                x.RfidTagEpcHex,
                x.RfidFrequencyBand,
                x.ProtocolStandard,
                x.PairingDateUtc,
                x.PairedByTechnician,
                x.IsActiveTag,
                x.LastScannedDateUtc,
                x.LastScannedLocation,
                x.LastScannedRssiSignalDbm,
                x.LastScannedVehicleEconomicNumber
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TireRfidPairingDto>>.Success(list);
    }

    public async Task<Result<TireRfidPairingDto>> PairRfidTagAsync(CreateTireRfidPairingDto dto, CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var policy = _policyProvider.GetPolicy<IAdvancedTireRfidPolicy>(companyId);

        if (string.IsNullOrWhiteSpace(dto.RfidTagEpcHex) && policy.IsRfidTagMandatory)
        {
            return Result<TireRfidPairingDto>.Failure("La política multi-tenant de la empresa exige obligatoriamente un código EPC hexadecimal válido para el chip RFID.");
        }

        var epcExists = await _dbContext.TireRfidTagPairings
            .AnyAsync(x => x.CompanyId == companyId && x.RfidTagEpcHex == dto.RfidTagEpcHex && x.IsActiveTag && !x.IsDeleted, ct);

        if (epcExists)
        {
            return Result<TireRfidPairingDto>.Failure($"El tag RFID con EPC '{dto.RfidTagEpcHex}' ya se encuentra emparejado a otro neumático activo.");
        }

        var entity = new TireRfidTagPairing
        {
            CompanyId = companyId,
            TireAssetId = dto.TireAssetId,
            TireCode = dto.TireCode,
            RfidTagEpcHex = dto.RfidTagEpcHex.Trim().ToUpperInvariant(),
            RfidFrequencyBand = string.IsNullOrWhiteSpace(dto.RfidFrequencyBand) ? "UHF_915_MHZ" : dto.RfidFrequencyBand,
            ProtocolStandard = string.IsNullOrWhiteSpace(dto.ProtocolStandard) ? "ISO_18000_6C_GEN2" : dto.ProtocolStandard,
            PairingDateUtc = DateTime.UtcNow,
            PairedByTechnician = dto.PairedByTechnician,
            IsActiveTag = true,
            CreatedBy = dto.PairedByTechnician
        };

        _dbContext.TireRfidTagPairings.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Chip RFID {EPC} emparejado exitosamente al neumático {TireCode} (Empresa {CompanyId})",
            entity.RfidTagEpcHex, entity.TireCode, companyId);

        var resultDto = new TireRfidPairingDto(
            entity.Id,
            entity.CompanyId,
            entity.TireAssetId,
            entity.TireCode,
            entity.RfidTagEpcHex,
            entity.RfidFrequencyBand,
            entity.ProtocolStandard,
            entity.PairingDateUtc,
            entity.PairedByTechnician,
            entity.IsActiveTag,
            entity.LastScannedDateUtc,
            entity.LastScannedLocation,
            entity.LastScannedRssiSignalDbm,
            entity.LastScannedVehicleEconomicNumber
        );

        return Result<TireRfidPairingDto>.Success(resultDto);
    }

    public async Task<Result<TireRfidPairingDto>> CreateRfidGateScanAsync(RecordRfidScanDto dto, CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var pairing = await _dbContext.TireRfidTagPairings
            .FirstOrDefaultAsync(x => x.Id == dto.PairingId && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (pairing == null)
        {
            return Result<TireRfidPairingDto>.Failure("No se encontró el registro de emparejamiento RFID especificado.");
        }

        pairing.LastScannedDateUtc = DateTime.UtcNow;
        pairing.LastScannedLocation = dto.ScannedLocation;
        pairing.LastScannedRssiSignalDbm = dto.RssiSignalDbm;
        pairing.LastScannedVehicleEconomicNumber = dto.VehicleEconomicNumber;
        pairing.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Lectura de arco RFID capturada para neumático {TireCode} en {Location} ({Signal} dBm)",
            pairing.TireCode, dto.ScannedLocation, dto.RssiSignalDbm);

        var resultDto = new TireRfidPairingDto(
            pairing.Id,
            pairing.CompanyId,
            pairing.TireAssetId,
            pairing.TireCode,
            pairing.RfidTagEpcHex,
            pairing.RfidFrequencyBand,
            pairing.ProtocolStandard,
            pairing.PairingDateUtc,
            pairing.PairedByTechnician,
            pairing.IsActiveTag,
            pairing.LastScannedDateUtc,
            pairing.LastScannedLocation,
            pairing.LastScannedRssiSignalDbm,
            pairing.LastScannedVehicleEconomicNumber
        );

        return Result<TireRfidPairingDto>.Success(resultDto);
    }
}
