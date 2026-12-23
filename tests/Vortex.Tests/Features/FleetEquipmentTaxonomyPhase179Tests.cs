using Vortex.Application.Features.FleetEquipmentTaxonomy.DTOs;
using Vortex.Application.Features.FleetEquipmentTaxonomy.Validators;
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

public class FleetEquipmentTaxonomyPhase179Tests
{
    private readonly VortexDbContext _dbContext;
    private readonly TenantPolicyProvider _tenantPolicyProvider;
    private readonly FleetEquipmentTaxonomyService _service;

    public FleetEquipmentTaxonomyPhase179Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TestDb_Phase179_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultFleetEquipmentTaxonomyPolicy>();
        services.AddTransient<StrictProfileFleetEquipmentTaxonomyPolicy>();
        services.AddScoped<IFleetEquipmentTaxonomyPolicy, DefaultFleetEquipmentTaxonomyPolicy>();
        services.AddScoped<IFleetEquipmentTaxonomyPolicy, StrictProfileFleetEquipmentTaxonomyPolicy>();
        var serviceProvider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();

        _tenantPolicyProvider = new TenantPolicyProvider(serviceProvider);
        _service = new FleetEquipmentTaxonomyService(
            _dbContext,
            _tenantPolicyProvider,
            NullLogger<FleetEquipmentTaxonomyService>.Instance);
    }

    [Fact]
    public void MultiTenancyPolicy_Default_ProvidesStandardParameters()
    {
        var policy = new DefaultFleetEquipmentTaxonomyPolicy();

        policy.RequireOemCertificationForBrands(1).Should().BeFalse();
        policy.EnforceChassisVinPrefixValidation(1).Should().BeFalse();
        policy.GetFuelTargetTolerancePercentage(1).Should().Be(5.0m);
        policy.RequireHazmatAndColdChainCertifications(1).Should().BeFalse();
        policy.GetMaxAllowableGrossWeightTon(1, "T3-S2").Should().Be(46.5m);
        policy.GetMaxAllowableGrossWeightTon(1, "T3-S2-R4").Should().Be(66.5m);
        policy.RequireBatchTrackingForCriticalFamilies(1).Should().BeFalse();
    }

    [Fact]
    public void MultiTenancyPolicy_StrictProfile_ProvidesStrictParameters()
    {
        var policy = new StrictProfileFleetEquipmentTaxonomyPolicy();

        policy.RequireOemCertificationForBrands(2).Should().BeTrue();
        policy.EnforceChassisVinPrefixValidation(2).Should().BeTrue();
        policy.GetFuelTargetTolerancePercentage(2).Should().Be(3.0m);
        policy.RequireHazmatAndColdChainCertifications(2).Should().BeTrue();
        policy.GetMaxAllowableGrossWeightTon(2, "T3-S2").Should().Be(46.5m);
        policy.GetMaxAllowableGrossWeightTon(2, "T3-S2-R4").Should().Be(75.5m); 
        policy.RequireBatchTrackingForCriticalFamilies(2).Should().BeTrue();
    }

    [Fact]
    public void TenantPolicyProvider_ResolvesCorrectPolicyForTenant()
    {
        var defaultPolicy = _tenantPolicyProvider.GetPolicy<IFleetEquipmentTaxonomyPolicy>(1);
        var specializedPolicy = _tenantPolicyProvider.GetPolicy<IFleetEquipmentTaxonomyPolicy>(2);

        defaultPolicy.Should().BeOfType<DefaultFleetEquipmentTaxonomyPolicy>();
        specializedPolicy.Should().BeOfType<StrictProfileFleetEquipmentTaxonomyPolicy>();
    }

    [Fact]
    public async Task EnsureSeedDataAsync_PopulatesAllTaxonomyCatalogs()
    {
        const int companyId = 1;

        await _service.EnsureSeedDataAsync(companyId);

        var manufacturers = await _service.GetManufacturersAsync(companyId);
        var brands = await _service.GetBrandsAsync(companyId);
        var models = await _service.GetVehicleModelsAsync(companyId);
        var families = await _service.GetProductFamiliesAsync(companyId);
        var series = await _service.GetEquipmentSeriesAsync(companyId);
        var serialNumbers = await _service.GetSerialNumbersAsync(companyId);
        var cargoTypes = await _service.GetCargoTypesAsync(companyId);
        var configs = await _service.GetVehicleConfigurationsAsync(companyId);
        var fuelTargets = await _service.GetModelYearFuelTargetsAsync(companyId);

        manufacturers.Should().HaveCountGreaterThanOrEqualTo(4);
        manufacturers.Should().Contain(m => m.Code == "KENWORTH");

        brands.Should().HaveCountGreaterThanOrEqualTo(4);
        brands.Should().Contain(b => b.Code == "KW");

        models.Should().HaveCountGreaterThanOrEqualTo(3);
        models.Should().Contain(m => m.ModelCode == "T680-NEXTGEN");

        families.Should().HaveCountGreaterThanOrEqualTo(4);
        families.Should().Contain(f => f.Code == "FAM-MOTOR");

        series.Should().HaveCountGreaterThanOrEqualTo(2);
        series.Should().Contain(s => s.SeriesCode == "SER-KW-2025-A");

        serialNumbers.Should().HaveCountGreaterThanOrEqualTo(3);
        serialNumbers.Should().Contain(sn => sn.SerialNumber == "3AKJHHDX9SS12001");

        cargoTypes.Should().HaveCountGreaterThanOrEqualTo(3);
        cargoTypes.Should().Contain(c => c.Code == "HAZMAT-QUIM");

        configs.Should().HaveCountGreaterThanOrEqualTo(3);
        configs.Should().Contain(c => c.Code == "T3-S2-R4");

        fuelTargets.Should().HaveCountGreaterThanOrEqualTo(2);
        fuelTargets.Should().Contain(ft => ft.ModelYear == 2025);
    }

    [Fact]
    public async Task KpiCalculation_ReturnsAccurateMetrics()
    {
        const int companyId = 1;

        var kpis = await _service.GetKpisAsync(companyId);

        kpis.TotalManufacturers.Should().BeGreaterThanOrEqualTo(4);
        kpis.TotalActiveBrands.Should().BeGreaterThanOrEqualTo(4);
        kpis.TotalVehicleModels.Should().BeGreaterThanOrEqualTo(3);
        kpis.TotalProductFamilies.Should().BeGreaterThanOrEqualTo(4);
        kpis.TotalActiveSeries.Should().BeGreaterThanOrEqualTo(2);
        kpis.TotalTrackedSerialNumbers.Should().BeGreaterThanOrEqualTo(3);
        kpis.TotalCargoTypes.Should().BeGreaterThanOrEqualTo(3);
        kpis.TotalVehicleConfigs.Should().BeGreaterThanOrEqualTo(3);
    }

    [Fact]
    public void Validators_DetectInvalidInputs()
    {
        var mValidator = new CreateManufacturerRequestValidator();
        var invalidM = new CreateManufacturerRequest(
            0, "", "", "", "", "", null, null, null, false, false, null);
        var mRes = mValidator.Validate(invalidM);
        mRes.IsValid.Should().BeFalse();
        mRes.Errors.Should().Contain(e => e.PropertyName == "CompanyId");
        mRes.Errors.Should().Contain(e => e.PropertyName == "Code");
        mRes.Errors.Should().Contain(e => e.PropertyName == "Name");

        var bValidator = new CreateBrandRequestValidator();
        var invalidB = new CreateBrandRequest(1, 0, "", "", "", null, false);
        var bRes = bValidator.Validate(invalidB);
        bRes.IsValid.Should().BeFalse();
        bRes.Errors.Should().Contain(e => e.PropertyName == "ManufacturerId");
        bRes.Errors.Should().Contain(e => e.PropertyName == "Code");

        var modValidator = new CreateVehicleModelRequestValidator();
        var invalidMod = new CreateVehicleModelRequest(
            1, 1, "", "", "", "", "", 0m, "DIESEL", 0, 0);
        var modRes = modValidator.Validate(invalidMod);
        modRes.IsValid.Should().BeFalse();
        modRes.Errors.Should().Contain(e => e.PropertyName == "ModelCode");
        modRes.Errors.Should().Contain(e => e.PropertyName == "GrossVehicleWeightRatingKg");

        var sValidator = new CreateEquipmentSeriesRequestValidator();
        var invalidS = new CreateEquipmentSeriesRequest(
            1, 1, "", 1980, "", "", -500m, 0, 0, "EURO_VI", "ACTIVA");
        var sRes = sValidator.Validate(invalidS);
        sRes.IsValid.Should().BeFalse();
        sRes.Errors.Should().Contain(e => e.PropertyName == "SeriesCode");
        sRes.Errors.Should().Contain(e => e.PropertyName == "ProductionYear");

        var cValidator = new CreateCargoTypeRequestValidator();
        var invalidC = new CreateCargoTypeRequest(
            1, "", "", "", false, false, null, null, false, 0m);
        var cRes = cValidator.Validate(invalidC);
        cRes.IsValid.Should().BeFalse();
        cRes.Errors.Should().Contain(e => e.PropertyName == "Code");
        cRes.Errors.Should().Contain(e => e.PropertyName == "InsuranceRiskFactor");
    }

    [Fact]
    public async Task CreateEntityFlows_SucceedAndPersist()
    {
        const int companyId = 1;
        await _service.EnsureSeedDataAsync(companyId);

        var newM = await _service.CreateManufacturerAsync(new CreateManufacturerRequest(
            companyId,
            "VOLVO_NA",
            "Volvo Trucks North America",
            "USA",
            "OEM_TRUCKS",
            "VTN900101XYZ",
            "support@volvo.com",
            "+1-800-444-8658",
            "https://www.volvotrucks.us",
            true,
            true,
            "Fabricante sueco-americano de alta seguridad y confort"));

        newM.Id.Should().BeGreaterThan(0);
        newM.Code.Should().Be("VOLVO_NA");

        var newB = await _service.CreateBrandAsync(new CreateBrandRequest(
            companyId,
            newM.Id,
            "VOLVO",
            "Volvo Trucks",
            "CLASS_8_HEAVY",
            "Tractocamiones pesados de alta tecnología",
            true));

        newB.Id.Should().BeGreaterThan(0);
        newB.Name.Should().Be("Volvo Trucks");

        var newMod = await _service.CreateVehicleModelAsync(new CreateVehicleModelRequest(
            companyId,
            newB.Id,
            "VNL-860",
            "Volvo VNL 860 Globetrotter",
            "TRACTOCAMION",
            "Volvo D13 Turbo Compound 455HP",
            "6X4",
            36287m,
            "DIESEL",
            1600000,
            45000));

        newMod.Id.Should().BeGreaterThan(0);
        newMod.ModelCode.Should().Be("VNL-860");

        var newFuel = await _service.CreateModelYearFuelTargetAsync(new CreateModelYearFuelTargetRequest(
            companyId,
            newMod.Id,
            2026,
            "Volvo D13TC 455HP Euro VI",
            2.72m,
            3.55m,
            3.05m,
            3.20m,
            18.00m,
            4.0m));

        newFuel.Id.Should().BeGreaterThan(0);
        newFuel.ModelYear.Should().Be(2026);
        newFuel.LoadedKmLiterTarget.Should().Be(2.72m);

        var allModels = await _service.GetVehicleModelsAsync(companyId);
        allModels.Should().Contain(m => m.ModelCode == "VNL-860");
    }
}
