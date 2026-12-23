using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.IndustrialMachineryWeighing.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class IndustrialMachineryWeighingService
{
    public async Task<Result<FerryCrossingTransitRecordDto>> CreateFerryCrossingAsync(RegisterFerryCrossingRequest request, CancellationToken cancellationToken = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<IIndustrialMachineryWeighingPolicy>(CurrentCompanyId);

        var record = new FerryCrossingTransitRecord
        {
            CompanyId = CurrentCompanyId,
            CrossingFolio = request.CrossingFolio,
            FerryShippingLine = request.FerryShippingLine,
            RoutePath = request.RoutePath,
            VesselName = request.VesselName,
            DepartureScheduledUtc = request.DepartureScheduledUtc,
            TractorPlates = request.TractorPlates,
            TrailerPlates = request.TrailerPlates,
            CrossingFareAmount = request.CrossingFareAmount,
            BookingConfirmationCode = request.BookingConfirmationCode,
            Status = "RESERVADO",
            DriverName = request.DriverName,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.FerryCrossingTransitRecords.Add(record);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<FerryCrossingTransitRecordDto>.Success(MapFerryCrossing(record));
    }

    public async Task<Result<IReadOnlyList<FerryCrossingTransitRecordDto>>> GetFerryCrossingsAsync(CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.FerryCrossingTransitRecords
            .AsNoTracking()
            .Where(f => f.CompanyId == CurrentCompanyId)
            .OrderByDescending(f => f.DepartureScheduledUtc)
            .Select(f => MapFerryCrossing(f))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<FerryCrossingTransitRecordDto>>.Success(list);
    }

    public async Task<Result<SanitaryLandfillHaulageUnitDto>> CreateLandfillUnitAsync(RegisterLandfillUnitRequest request, CancellationToken cancellationToken = default)
    {
        var unit = new SanitaryLandfillHaulageUnit
        {
            CompanyId = CurrentCompanyId,
            EconomicNumber = request.EconomicNumber,
            VehiclePlates = request.VehiclePlates,
            EnvironmentalPermitNumber = request.EnvironmentalPermitNumber,
            LandfillFacilityName = request.LandfillFacilityName,
            AuthorizedVolumeCapacityM3 = request.AuthorizedVolumeCapacityM3,
            MaxGrossPayloadTons = request.MaxGrossPayloadTons,
            PermitExpirationDate = request.PermitExpirationDate,
            AuthorizedWasteCategory = request.AuthorizedWasteCategory,
            HasTarpCoverVerification = request.HasTarpCoverVerification,
            Status = "VIGENTE",
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.SanitaryLandfillHaulageUnits.Add(unit);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<SanitaryLandfillHaulageUnitDto>.Success(MapLandfillUnit(unit));
    }

    public async Task<Result<IReadOnlyList<SanitaryLandfillHaulageUnitDto>>> GetLandfillUnitsAsync(CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.SanitaryLandfillHaulageUnits
            .AsNoTracking()
            .Where(u => u.CompanyId == CurrentCompanyId)
            .OrderBy(u => u.EconomicNumber)
            .Select(u => MapLandfillUnit(u))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<SanitaryLandfillHaulageUnitDto>>.Success(list);
    }

    public async Task<Result<CofeprisSanitaryRegulatoryProfileDto>> SetCofeprisProfileAsync(SetCofeprisProfileRequest request, CancellationToken cancellationToken = default)
    {
        var profile = await _dbContext.CofeprisSanitaryRegulatoryProfiles
            .FirstOrDefaultAsync(p => p.ShippingOrderId == request.ShippingOrderId && p.CompanyId == CurrentCompanyId, cancellationToken);

        if (profile == null)
        {
            profile = new CofeprisSanitaryRegulatoryProfile
            {
                CompanyId = CurrentCompanyId,
                ShippingOrderId = request.ShippingOrderId,
                SectorCofeprisCode = request.SectorCofeprisCode,
                SectorDescription = request.SectorDescription,
                ActiveIngredientName = request.ActiveIngredientName,
                ChemicalFormalName = request.ChemicalFormalName,
                SanitaryRegistrationFolio = request.SanitaryRegistrationFolio,
                VucemImportPermitFolio = request.VucemImportPermitFolio,
                CasChemicalAbstractNumber = request.CasChemicalAbstractNumber,
                RequiresColdChainMonitoring = request.RequiresColdChainMonitoring,
                TargetTemperatureCelsius = request.TargetTemperatureCelsius,
                MaxTemperatureToleranceCelsius = request.MaxTemperatureToleranceCelsius,
                Status = "VALIDADO",
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.CofeprisSanitaryRegulatoryProfiles.Add(profile);
        }
        else
        {
            profile.SectorCofeprisCode = request.SectorCofeprisCode;
            profile.SectorDescription = request.SectorDescription;
            profile.ActiveIngredientName = request.ActiveIngredientName;
            profile.ChemicalFormalName = request.ChemicalFormalName;
            profile.SanitaryRegistrationFolio = request.SanitaryRegistrationFolio;
            profile.VucemImportPermitFolio = request.VucemImportPermitFolio;
            profile.CasChemicalAbstractNumber = request.CasChemicalAbstractNumber;
            profile.RequiresColdChainMonitoring = request.RequiresColdChainMonitoring;
            profile.TargetTemperatureCelsius = request.TargetTemperatureCelsius;
            profile.MaxTemperatureToleranceCelsius = request.MaxTemperatureToleranceCelsius;
            profile.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<CofeprisSanitaryRegulatoryProfileDto>.Success(MapCofeprisProfile(profile));
    }

    public async Task<Result<CofeprisSanitaryRegulatoryProfileDto>> GetCofeprisProfileByOrderIdAsync(int shippingOrderId, CancellationToken cancellationToken = default)
    {
        var profile = await _dbContext.CofeprisSanitaryRegulatoryProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ShippingOrderId == shippingOrderId && p.CompanyId == CurrentCompanyId, cancellationToken);

        if (profile == null)
            return Result<CofeprisSanitaryRegulatoryProfileDto>.Failure($"No se encontró perfil COFEPRIS para la orden de servicio {shippingOrderId}.");

        return Result<CofeprisSanitaryRegulatoryProfileDto>.Success(MapCofeprisProfile(profile));
    }

    public async Task<Result<SpecializedTankerOrderDto>> AssignSpecializedTankerAsync(AssignSpecializedTankerRequest request, CancellationToken cancellationToken = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<IIndustrialMachineryWeighingPolicy>(CurrentCompanyId);

        var tanker = new SpecializedTankerOrder
        {
            CompanyId = CurrentCompanyId,
            ShippingOrderId = request.ShippingOrderId,
            TankerEconomicNumber = request.TankerEconomicNumber,
            CapacityLiters = request.CapacityLiters,
            TankMaterialGrade = request.TankMaterialGrade,
            CompartmentsCount = request.CompartmentsCount,
            IsFoodGradeCertified = request.IsFoodGradeCertified,
            HasVaporRecoverySystem = request.HasVaporRecoverySystem,
            WashoutCertificateFolio = request.WashoutCertificateFolio,
            WashoutCertificateDate = DateTime.UtcNow,
            Status = "CERTIFICADA",
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.SpecializedTankerOrders.Add(tanker);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<SpecializedTankerOrderDto>.Success(MapTankerOrder(tanker));
    }

    public async Task<Result<MachineryOperationBeneficiaryTypeDto>> CreateBeneficiaryTypeAsync(CreateBeneficiaryTypeRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new MachineryOperationBeneficiaryType
        {
            CompanyId = CurrentCompanyId,
            OperationCode = request.OperationCode,
            OperationName = request.OperationName,
            BeneficiaryCategory = request.BeneficiaryCategory,
            AllowsDifferentialRates = request.AllowsDifferentialRates,
            RequiresSupervisorDigitalSign = request.RequiresSupervisorDigitalSign,
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.MachineryOperationBeneficiaryTypes.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<MachineryOperationBeneficiaryTypeDto>.Success(MapBeneficiaryType(entity));
    }

    public async Task<Result<IReadOnlyList<MachineryOperationBeneficiaryTypeDto>>> GetBeneficiaryTypesAsync(CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.MachineryOperationBeneficiaryTypes
            .AsNoTracking()
            .Where(b => b.CompanyId == CurrentCompanyId)
            .OrderBy(b => b.OperationName)
            .Select(b => MapBeneficiaryType(b))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<MachineryOperationBeneficiaryTypeDto>>.Success(list);
    }

    private static FerryCrossingTransitRecordDto MapFerryCrossing(FerryCrossingTransitRecord f) =>
        new(f.Id, f.CompanyId, f.CrossingFolio, f.FerryShippingLine, f.RoutePath, f.VesselName,
            f.DepartureScheduledUtc, f.ArrivalActualUtc, f.TractorPlates, f.TrailerPlates,
            f.CrossingFareAmount, f.BookingConfirmationCode, f.Status, f.DriverName, f.CreatedAtUtc);

    private static SanitaryLandfillHaulageUnitDto MapLandfillUnit(SanitaryLandfillHaulageUnit l) =>
        new(l.Id, l.CompanyId, l.EconomicNumber, l.VehiclePlates, l.EnvironmentalPermitNumber,
            l.LandfillFacilityName, l.AuthorizedVolumeCapacityM3, l.MaxGrossPayloadTons,
            l.PermitExpirationDate, l.AuthorizedWasteCategory, l.HasTarpCoverVerification,
            l.Status, l.CreatedAtUtc);

    private static CofeprisSanitaryRegulatoryProfileDto MapCofeprisProfile(CofeprisSanitaryRegulatoryProfile p) =>
        new(p.Id, p.CompanyId, p.ShippingOrderId, p.SectorCofeprisCode, p.SectorDescription,
            p.ActiveIngredientName, p.ChemicalFormalName, p.SanitaryRegistrationFolio,
            p.VucemImportPermitFolio, p.CasChemicalAbstractNumber, p.RequiresColdChainMonitoring,
            p.TargetTemperatureCelsius, p.MaxTemperatureToleranceCelsius, p.Status, p.CreatedAtUtc);

    private static SpecializedTankerOrderDto MapTankerOrder(SpecializedTankerOrder t) =>
        new(t.Id, t.CompanyId, t.ShippingOrderId, t.TankerEconomicNumber, t.CapacityLiters,
            t.TankMaterialGrade, t.CompartmentsCount, t.IsFoodGradeCertified, t.HasVaporRecoverySystem,
            t.WashoutCertificateFolio, t.WashoutCertificateDate, t.Status, t.CreatedAtUtc);

    private static MachineryOperationBeneficiaryTypeDto MapBeneficiaryType(MachineryOperationBeneficiaryType b) =>
        new(b.Id, b.CompanyId, b.OperationCode, b.OperationName, b.BeneficiaryCategory,
            b.AllowsDifferentialRates, b.RequiresSupervisorDigitalSign, b.Status, b.CreatedAtUtc);
}
