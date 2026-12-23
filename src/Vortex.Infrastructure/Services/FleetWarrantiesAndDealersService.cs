using Vortex.Application.Features.FleetWarrantiesAndDealers.DTOs;
using Vortex.Application.Features.FleetWarrantiesAndDealers.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class FleetWarrantiesAndDealersService : IFleetWarrantiesAndDealersService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ILogger<FleetWarrantiesAndDealersService> _logger;

    public FleetWarrantiesAndDealersService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ILogger<FleetWarrantiesAndDealersService> logger)
    {
        _dbContext = dbContext;
        _tenantPolicyProvider = tenantPolicyProvider;
        _logger = logger;
    }

    private async Task EnsureSeededDataAsync(int companyId, CancellationToken cancellationToken)
    {
        if (await _dbContext.FleetOemWarrantyPolicies.AnyAsync(p => p.CompanyId == companyId, cancellationToken))
            return;

        var policy1 = new FleetOemWarrantyPolicy
        {
            CompanyId = companyId,
            PolicyFolio = "POL-KW-2026-001",
            OemManufacturer = "KENWORTH",
            EquipmentType = "TRACTOCAMION",
            CoverageName = "Garantía Tren Motriz PACCAR MX-13",
            StartDateUtc = DateTime.UtcNow.AddMonths(-6),
            ExpirationDateUtc = DateTime.UtcNow.AddYears(2),
            MaxKilometers = 400000,
            MaxEngineHours = 12000,
            LaborCoveragePercent = 1.0m,
            PartsCoveragePercent = 1.0m,
            DeductibleUsd = 0m,
            DeductibleMxn = 0m,
            Status = "ACTIVE",
            Remarks = "Cobertura integral de motor, inyectores y turbo para unidades T680 Next Gen.",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var policy2 = new FleetOemWarrantyPolicy
        {
            CompanyId = companyId,
            PolicyFolio = "POL-FL-2026-004",
            OemManufacturer = "FREIGHTLINER",
            EquipmentType = "TRACTOCAMION",
            CoverageName = "Garantía Detroit DD15 & DT12",
            StartDateUtc = DateTime.UtcNow.AddMonths(-10),
            ExpirationDateUtc = DateTime.UtcNow.AddYears(3),
            MaxKilometers = 500000,
            MaxEngineHours = 15000,
            LaborCoveragePercent = 1.0m,
            PartsCoveragePercent = 0.90m,
            DeductibleUsd = 250m,
            DeductibleMxn = 5000m,
            Status = "ACTIVE",
            Remarks = "Cobertura Cascadia con deducible en refacciones de sistema de postratamiento.",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.FleetOemWarrantyPolicies.AddRange(policy1, policy2);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dealer1 = new AuthorizedDealerAgency
        {
            CompanyId = companyId,
            DealerCode = "DLR-KW-NL01",
            LegalBusinessName = "Tractocamiones Kenworth de Monterrey S.A. de C.V.",
            TradeName = "Kenworth Monterrey Matriz",
            BrandOem = "KENWORTH_MEXICANA",
            StateProvince = "Nuevo León",
            City = "Apodaca",
            FullAddress = "Carretera Miguel Alemán Km 14.5, Parque Industrial Monterrey",
            Latitude = 25.7725m,
            Longitude = -100.1982m,
            EmergencyPhone247 = "+52-81-8386-0000",
            WarrantyEmail = "garantias@kwmonterrey.com.mx",
            ServiceManagerName = "Ing. Roberto Cavazos",
            CreditDays = 30,
            CreditLimitMxn = 500000m,
            AgreementStatus = "ACTIVE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var dealer2 = new AuthorizedDealerAgency
        {
            CompanyId = companyId,
            DealerCode = "DLR-FL-TAM02",
            LegalBusinessName = "Zapata Camiones Laredo S.A. de C.V.",
            TradeName = "Zapata Freightliner Nuevo Laredo",
            BrandOem = "DAIMLER_FREIGHTLINER",
            StateProvince = "Tamaulipas",
            City = "Nuevo Laredo",
            FullAddress = "Blvd. Luis Donaldo Colosio Km 8.5, Módulo Industrial de Carga",
            Latitude = 27.4862m,
            Longitude = -99.5078m,
            EmergencyPhone247 = "+52-867-711-4400",
            WarrantyEmail = "servicio.laredo@grupo-zapata.com",
            ServiceManagerName = "Ing. Manuel Peña",
            CreditDays = 45,
            CreditLimitMxn = 750000m,
            AgreementStatus = "ACTIVE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.AuthorizedDealerAgencies.AddRange(dealer1, dealer2);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var agreement1 = new DealerServiceAgreement
        {
            CompanyId = companyId,
            AgreementFolio = "SLA-KW-2026-001",
            DealerAgencyId = dealer1.Id,
            BrandOem = "KENWORTH_MEXICANA",
            AgreedLaborHourlyRateMxn = 850m,
            OriginalPartsDiscountPercent = 0.18m,
            RoadsideAssistanceSlaHours = 3,
            TowingDiscountPercent = 0.20m,
            CreditDays = 30,
            EffectiveStartDateUtc = DateTime.UtcNow.AddMonths(-1),
            EffectiveEndDateUtc = DateTime.UtcNow.AddYears(1),
            Status = "ACTIVE",
            TermsConditionsNotes = "Tarifa preferencial para flota de 80+ tractocamiones con rescate carretero en autopista NL.",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.DealerServiceAgreements.Add(agreement1);

        var claim1 = new FleetWarrantyClaim
        {
            CompanyId = companyId,
            ClaimFolio = "CLM-2026-0012",
            PolicyId = policy1.Id,
            VehicleVin = "3AKJHHDR8NS120934",
            UnitNumber = "TR-104",
            OdometerKm = 142300,
            EngineHours = 4120,
            DealerAgencyId = dealer1.Id,
            ServiceOrderId = 1042,
            FailureDateUtc = DateTime.UtcNow.AddDays(-8),
            ClaimSubmissionDateUtc = DateTime.UtcNow.AddDays(-6),
            TechnicalDiagnosis = "Falla en válvula dosificadora de DEF y sensor NOx salida del catalizador SCR.",
            ClaimedPartsAmountMxn = 28500m,
            ClaimedLaborAmountMxn = 4250m,
            TotalClaimedMxn = 32750m,
            ApprovedAmountMxn = 32750m,
            Status = "APPROVED_CREDITED",
            ApprovalRejectionNotes = "Dictamen OEM procedente conforme a boletín técnico PACCAR 2025-09.",
            CoreReturnTrackingNumber = "CORE-KW-88419",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var claim2 = new FleetWarrantyClaim
        {
            CompanyId = companyId,
            ClaimFolio = "CLM-2026-0013",
            PolicyId = policy1.Id,
            VehicleVin = "1FUJGLDR5GL892103",
            UnitNumber = "TR-102",
            OdometerKm = 88400,
            EngineHours = 2450,
            DealerAgencyId = dealer1.Id,
            ServiceOrderId = 1045,
            FailureDateUtc = DateTime.UtcNow.AddDays(-3),
            ClaimSubmissionDateUtc = DateTime.UtcNow.AddDays(-1),
            TechnicalDiagnosis = "Fuga en postenfriador de aire (Charge Air Cooler) detectada en prueba de presión de turbo.",
            ClaimedPartsAmountMxn = 18900m,
            ClaimedLaborAmountMxn = 3600m,
            TotalClaimedMxn = 22500m,
            ApprovedAmountMxn = 0m,
            Status = "SUBMITTED_TO_OEM",
            ApprovalRejectionNotes = null,
            CoreReturnTrackingNumber = null,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.FleetWarrantyClaims.AddRange(claim1, claim2);

        var recovered1 = new RecoveredWorkshopPart
        {
            CompanyId = companyId,
            RecoveryFolio = "REC-2026-0034",
            SourceServiceOrderId = 1042,
            SourceUnitNumber = "TR-104",
            PartNumber = "DEF-DOS-PACCAR",
            PartDescription = "Válvula dosificadora de urea DEF recuperada para retorno de Core OEM.",
            BrandManufacturer = "PACCAR / Bosch",
            ComponentCategory = "MOTOR",
            PhysicalCondition = "RETURNED_TO_OEM_CORE",
            RecoveryDateUtc = DateTime.UtcNow.AddDays(-7),
            InspectionDateUtc = DateTime.UtcNow.AddDays(-6),
            QualityInspectorNotes = "Sello intacto para crédito de Core return ante distribuidor Kenworth.",
            RecoveryCostMxn = 0m,
            EstimatedRefurbishedValueMxn = 6500m,
            Status = "CORE_RETURNED",
            WarehouseBinLocation = "RACK-CORE-01",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var recovered2 = new RecoveredWorkshopPart
        {
            CompanyId = companyId,
            RecoveryFolio = "REC-2026-0035",
            SourceServiceOrderId = 1039,
            SourceUnitNumber = "TR-101",
            PartNumber = "ALT-160A-DELCO",
            PartDescription = "Alternador Delco Remy 28SI 160A reacondicionado con regulador nuevo.",
            BrandManufacturer = "Delco Remy",
            ComponentCategory = "SISTEMA_ELECTRICO",
            PhysicalCondition = "REFURBISHED_IN_STOCK",
            RecoveryDateUtc = DateTime.UtcNow.AddDays(-14),
            InspectionDateUtc = DateTime.UtcNow.AddDays(-10),
            QualityInspectorNotes = "Prueba de banco aprobada a 14.2V y 155A nominales. Apto para instalación inmediata.",
            RecoveryCostMxn = 1450m,
            EstimatedRefurbishedValueMxn = 4800m,
            Status = "REPAIRED_READY",
            WarehouseBinLocation = "BIN-ELEC-44",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.RecoveredWorkshopParts.AddRange(recovered1, recovered2);

        var vin1 = new VehicleVinWarrantyAssignment
        {
            CompanyId = companyId,
            VehicleVin = "3AKJHHDR8NS120934",
            UnitNumber = "TR-104",
            UnitType = "TRACTOCAMION",
            BrandModel = "Kenworth T680 Next Gen 2024",
            DeliveryDateUtc = DateTime.UtcNow.AddMonths(-6),
            WarrantyStartDateUtc = DateTime.UtcNow.AddMonths(-6),
            WarrantyEndDateUtc = DateTime.UtcNow.AddYears(2),
            InitialWarrantyKm = 400000,
            ExtendedWarrantyCovered = true,
            ActiveClaimsCount = 1,
            TotalRecoveredAmountMxn = 32750m,
            Status = "IN_WARRANTY",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.VehicleVinWarrantyAssignments.Add(vin1);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<Result<FleetWarrantiesAndDealersKpiDto>> GetKpisAsync(int companyId, CancellationToken cancellationToken = default)
    {
        await EnsureSeededDataAsync(companyId, cancellationToken);

        var totalActivePolicies = await _dbContext.FleetOemWarrantyPolicies
            .CountAsync(p => p.CompanyId == companyId && p.Status == "ACTIVE", cancellationToken);

        var pendingClaimsCount = await _dbContext.FleetWarrantyClaims
            .CountAsync(c => c.CompanyId == companyId && (c.Status == "CLAIM_PENDING" || c.Status == "SUBMITTED_TO_OEM" || c.Status == "INSPECTION_SCHEDULED"), cancellationToken);

        var totalClaimedAmount = await _dbContext.FleetWarrantyClaims
            .Where(c => c.CompanyId == companyId)
            .SumAsync(c => c.TotalClaimedMxn, cancellationToken);

        var totalApprovedAmount = await _dbContext.FleetWarrantyClaims
            .Where(c => c.CompanyId == companyId)
            .SumAsync(c => c.ApprovedAmountMxn, cancellationToken);

        var authorizedDealersCount = await _dbContext.AuthorizedDealerAgencies
            .CountAsync(d => d.CompanyId == companyId && d.AgreementStatus == "ACTIVE", cancellationToken);

        var recoveredPartsReadyCount = await _dbContext.RecoveredWorkshopParts
            .CountAsync(r => r.CompanyId == companyId && r.Status == "REPAIRED_READY", cancellationToken);

        var totalRecoveredPartsValue = await _dbContext.RecoveredWorkshopParts
            .Where(r => r.CompanyId == companyId && r.Status == "REPAIRED_READY")
            .SumAsync(r => r.EstimatedRefurbishedValueMxn, cancellationToken);

        var kpis = new FleetWarrantiesAndDealersKpiDto(
            TotalActivePolicies: totalActivePolicies,
            PendingClaimsCount: pendingClaimsCount,
            TotalClaimedAmountMxn: totalClaimedAmount,
            TotalApprovedAmountMxn: totalApprovedAmount,
            AuthorizedDealersCount: authorizedDealersCount,
            RecoveredPartsReadyCount: recoveredPartsReadyCount,
            TotalRecoveredPartsValueMxn: totalRecoveredPartsValue
        );

        return Result<FleetWarrantiesAndDealersKpiDto>.Success(kpis);
    }
}
