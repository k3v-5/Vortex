using Vortex.Application.Features.FleetWarrantiesAndDealers.DTOs;
using Vortex.Application.Features.FleetWarrantiesAndDealers.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Vortex.Tests.Features;

public class FleetWarrantiesAndDealersPhase178Tests
{
    private readonly VortexDbContext _dbContext;
    private readonly TenantPolicyProvider _tenantPolicyProvider;
    private readonly FleetWarrantiesAndDealersService _service;

    public FleetWarrantiesAndDealersPhase178Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TestDb_Phase178_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultFleetWarrantiesAndDealersPolicy>();
        services.AddTransient<StrictProfileFleetWarrantiesAndDealersPolicy>();
        services.AddScoped<IFleetWarrantiesAndDealersPolicy, DefaultFleetWarrantiesAndDealersPolicy>();
        services.AddScoped<IFleetWarrantiesAndDealersPolicy, StrictProfileFleetWarrantiesAndDealersPolicy>();
        var serviceProvider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();

        _tenantPolicyProvider = new TenantPolicyProvider(serviceProvider);
        _service = new FleetWarrantiesAndDealersService(
            _dbContext,
            _tenantPolicyProvider,
            NullLogger<FleetWarrantiesAndDealersService>.Instance);
    }

    [Fact]
    public void MultiTenancyPolicy_Default_ProvidesStandardParameters()
    {
        var policy = new DefaultFleetWarrantiesAndDealersPolicy();

        policy.GetMaxDaysToSubmitWarrantyClaim(1).Should().Be(30);
        policy.RequirePhotographicEvidenceAndScannerReport(1, 10000m).Should().BeFalse();
        policy.RequirePhotographicEvidenceAndScannerReport(1, 20000m).Should().BeTrue();
        policy.GetMaxDaysForCorePartReturn(1).Should().Be(15);
        policy.GetMaxRoadsideAssistanceResponseHours(1).Should().Be(4);
        policy.RequireQualityInspectionForRecoveredParts(1).Should().BeFalse();
    }

    [Fact]
    public void MultiTenancyPolicy_StrictProfile_ProvidesStrictCtpatParameters()
    {
        var policy = new StrictProfileFleetWarrantiesAndDealersPolicy();

        policy.GetMaxDaysToSubmitWarrantyClaim(2).Should().Be(10);
        policy.RequirePhotographicEvidenceAndScannerReport(2, 500m).Should().BeTrue();
        policy.GetMaxDaysForCorePartReturn(2).Should().Be(7);
        policy.GetMaxRoadsideAssistanceResponseHours(2).Should().Be(2);
        policy.RequireQualityInspectionForRecoveredParts(2).Should().BeTrue();
    }

    [Fact]
    public void TenantPolicyProvider_ResolvesCorrectPolicyForTenant()
    {
        var policyTenant1 = _tenantPolicyProvider.GetPolicy<IFleetWarrantiesAndDealersPolicy>(1);
        policyTenant1.Should().BeOfType<DefaultFleetWarrantiesAndDealersPolicy>();

        var policyTenant2 = _tenantPolicyProvider.GetPolicy<IFleetWarrantiesAndDealersPolicy>(2);
        policyTenant2.Should().BeOfType<StrictProfileFleetWarrantiesAndDealersPolicy>();
    }

    [Fact]
    public void Validators_PolicyAndVin_EnforcesIso3779AndRanges()
    {
        var policyValidator = new CreateWarrantyPolicyRequestValidator();
        var claimValidator = new CreateWarrantyClaimRequestValidator();
        var vinValidator = new CreateVinAssignmentRequestValidator();

        var invalidClaim = new CreateWarrantyClaimRequest(
            CompanyId: 1,
            ClaimFolio: "CLM-TEST-001",
            PolicyId: 1,
            VehicleVin: "INVALID_VIN",
            UnitNumber: "ECO-101",
            OdometerKm: 50000,
            EngineHours: 1200,
            DealerAgencyId: 1,
            ServiceOrderId: 10,
            FailureDateUtc: DateTime.UtcNow,
            TechnicalDiagnosis: "Falla de inyección",
            ClaimedPartsAmountMxn: 12000m,
            ClaimedLaborAmountMxn: 3000m,
            CoreReturnTrackingNumber: "TRK-001"
        );

        var claimRes = claimValidator.Validate(invalidClaim);
        claimRes.IsValid.Should().BeFalse();
        claimRes.Errors.Should().Contain(e => e.PropertyName == "VehicleVin");

        var validClaim = invalidClaim with { VehicleVin = "3AKJHHDR5LS982104" };
        claimValidator.Validate(validClaim).IsValid.Should().BeTrue();

        var invalidPolicy = new CreateWarrantyPolicyRequest(
            CompanyId: 1,
            PolicyFolio: "POL-001",
            OemManufacturer: "KENWORTH",
            EquipmentType: "TRACTOCAMION",
            CoverageName: "Motor",
            StartDateUtc: DateTime.UtcNow,
            ExpirationDateUtc: DateTime.UtcNow.AddDays(-1),
            MaxKilometers: 200000,
            MaxEngineHours: 5000,
            LaborCoveragePercent: 1.0m,
            PartsCoveragePercent: 1.0m,
            DeductibleUsd: 0m,
            DeductibleMxn: 0m,
            Remarks: "Test"
        );
        policyValidator.Validate(invalidPolicy).IsValid.Should().BeFalse();

        var validVin = new CreateVinAssignmentRequest(
            CompanyId: 1,
            VehicleVin: "1FUJGLDR8GL983412",
            UnitNumber: "T-204",
            UnitType: "TRACTOCAMION",
            BrandModel: "Freightliner Cascadia",
            DeliveryDateUtc: DateTime.UtcNow.AddMonths(-3),
            WarrantyStartDateUtc: DateTime.UtcNow.AddMonths(-3),
            WarrantyEndDateUtc: DateTime.UtcNow.AddYears(2),
            InitialWarrantyKm: 15000,
            ExtendedWarrantyCovered: true
        );
        vinValidator.Validate(validVin).IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Service_GetKpisAndSeedData_InitializesAndComputesKpis()
    {
        var kpiResult = await _service.GetKpisAsync(1);
        kpiResult.IsSuccess.Should().BeTrue();
        var kpis = kpiResult.Value;

        kpis.TotalActivePolicies.Should().BeGreaterThan(0);
        kpis.PendingClaimsCount.Should().BeGreaterThan(0);
        kpis.TotalClaimedAmountMxn.Should().BeGreaterThan(0m);
        kpis.AuthorizedDealersCount.Should().BeGreaterThan(0);
        kpis.RecoveredPartsReadyCount.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Service_CreateAndSettleClaim_OperatesLifecycleSuccessfully()
    {

        await _service.GetKpisAsync(1);

        var createReq = new CreateWarrantyClaimRequest(
            CompanyId: 1,
            ClaimFolio: "CLM-TEST-UNIT-01",
            PolicyId: 1,
            VehicleVin: "3AKJHHDR5LS982104",
            UnitNumber: "ECO-901",
            OdometerKm: 125000,
            EngineHours: 3500,
            DealerAgencyId: 1,
            ServiceOrderId: 55,
            FailureDateUtc: DateTime.UtcNow.AddDays(-2),
            TechnicalDiagnosis: "Falla en válvula EGR y sensor de presión diferencial",
            ClaimedPartsAmountMxn: 28500m,
            ClaimedLaborAmountMxn: 6200m,
            CoreReturnTrackingNumber: "CORE-EGR-901"
        );

        var createResult = await _service.CreateClaimAsync(createReq);
        createResult.IsSuccess.Should().BeTrue();
        createResult.Value.ClaimFolio.Should().Be("CLM-TEST-UNIT-01");
        createResult.Value.TotalClaimedMxn.Should().Be(34700m);
        createResult.Value.Status.Should().Be("SUBMITTED_TO_OEM");

        var settleReq = new SettleWarrantyClaimRequest(
            Id: createResult.Value.Id,
            CompanyId: 1,
            ApprovedAmountMxn: 32000m,
            Status: "APPROVED_CREDITED",
            ApprovalRejectionNotes: "Aprobado 100% partes y 80% mano de obra bajo garantía extendida PACCAR."
        );

        var settleResult = await _service.SettleClaimAsync(settleReq);
        settleResult.IsSuccess.Should().BeTrue();
        settleResult.Value.Status.Should().Be("APPROVED_CREDITED");
        settleResult.Value.ApprovedAmountMxn.Should().Be(32000m);
    }

    [Fact]
    public async Task Service_RecoveredPart_CreateAndInspect_WorksCleanly()
    {
        await _service.GetKpisAsync(1);

        var createPartReq = new CreateRecoveredPartRequest(
            CompanyId: 1,
            RecoveryFolio: "REC-TEST-PART-01",
            SourceServiceOrderId: 104,
            SourceUnitNumber: "T-501",
            PartNumber: "PAC-ALT-160A",
            PartDescription: "Alternador Delco Remy 24SI 160 Amp",
            BrandManufacturer: "DELCO REMY",
            ComponentCategory: "ELECTRICO",
            PhysicalCondition: "NEEDS_REBUILD",
            RecoveryCostMxn: 800m,
            EstimatedRefurbishedValueMxn: 5200m,
            WarehouseBinLocation: "B-TAL-04"
        );

        var partResult = await _service.CreateRecoveredPartAsync(createPartReq);
        partResult.IsSuccess.Should().BeTrue();
        partResult.Value.RecoveryFolio.Should().Be("REC-TEST-PART-01");

        var inspectReq = new InspectRecoveredPartRequest(
            Id: partResult.Value.Id,
            CompanyId: 1,
            PhysicalCondition: "REFURBISHED_IN_STOCK",
            QualityInspectorNotes: "Reemplazo de carbones, diodos y baleros. Probado en banco de carga a 160A.",
            FinalRefurbishedValueMxn: 5500m,
            WarehouseBinLocation: "A-REF-01"
        );

        var inspectResult = await _service.InspectRecoveredPartAsync(inspectReq);
        inspectResult.IsSuccess.Should().BeTrue();
        inspectResult.Value.PhysicalCondition.Should().Be("REFURBISHED_IN_STOCK");
        inspectResult.Value.EstimatedRefurbishedValueMxn.Should().Be(5500m);
    }
}
