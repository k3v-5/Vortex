using System;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.GeographicTerritory.DTOs;
using Vortex.Application.Features.GeographicTerritory.Validators;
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

public class GeographicTerritorialPhase180Tests
{
    private readonly VortexDbContext _dbContext;
    private readonly TenantPolicyProvider _tenantPolicyProvider;
    private readonly GeographicTerritoryService _service;

    public GeographicTerritorialPhase180Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TestDb_Phase180_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultGeographicTerritorialPolicy>();
        services.AddTransient<StrictProfileGeographicTerritorialPolicy>();
        services.AddScoped<IGeographicTerritorialPolicy, DefaultGeographicTerritorialPolicy>();
        services.AddScoped<IGeographicTerritorialPolicy, StrictProfileGeographicTerritorialPolicy>();
        var serviceProvider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();

        _tenantPolicyProvider = new TenantPolicyProvider(serviceProvider);
        _service = new GeographicTerritoryService(
            _dbContext,
            _tenantPolicyProvider,
            NullLogger<GeographicTerritoryService>.Instance);
    }

    [Fact]
    public void MultiTenancyPolicy_Default_ProvidesStandardParameters()
    {
        var policy = new DefaultGeographicTerritorialPolicy();

        policy.GetDefaultCountryCode(1).Should().Be("MEX");
        policy.RequirePreciseCoordinatesForDeliveryAddresses(1).Should().BeFalse();
        policy.RequireExecutiveApprovalForCorridorSwitch(1).Should().BeFalse();
        policy.GetGeofenceToleranceRadiusMeters(1).Should().Be(300);
        policy.EnforceSepomexSettlementValidation(1).Should().BeFalse();
        policy.RequireAllTerrainSuspensionForSevereSoils(1).Should().BeFalse();
    }

    [Fact]
    public void MultiTenancyPolicy_StrictProfile_ProvidesStrictParameters()
    {
        var policy = new StrictProfileGeographicTerritorialPolicy();

        policy.GetDefaultCountryCode(2).Should().Be("MEX");
        policy.RequirePreciseCoordinatesForDeliveryAddresses(2).Should().BeTrue();
        policy.RequireExecutiveApprovalForCorridorSwitch(2).Should().BeTrue();
        policy.GetGeofenceToleranceRadiusMeters(2).Should().Be(100);
        policy.EnforceSepomexSettlementValidation(2).Should().BeTrue();
        policy.RequireAllTerrainSuspensionForSevereSoils(2).Should().BeTrue();
    }

    [Fact]
    public async Task GetKpisAsync_CalculatesMetricsFromSeedData()
    {
        var result = await _service.GetKpisAsync(companyId: 1);

        result.IsSuccess.Should().BeTrue();
        var kpis = result.Value;
        kpis.TotalCountries.Should().BeGreaterOrEqualTo(3); 
        kpis.TotalStates.Should().BeGreaterOrEqualTo(5); 
        kpis.TotalMunicipalities.Should().BeGreaterOrEqualTo(5);
        kpis.TotalPostalCodes.Should().BeGreaterOrEqualTo(3);
        kpis.TotalActiveCorridors.Should().BeGreaterOrEqualTo(2);
        kpis.TotalGeocodedAddresses.Should().BeGreaterOrEqualTo(1);
    }

    [Fact]
    public async Task GetCountriesAsync_ReturnsSeededCountries()
    {
        var result = await _service.GetCountriesAsync(companyId: 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Contain(c => c.Code == "MEX" && c.Name == "México");
        result.Value.Should().Contain(c => c.Code == "USA" && c.CurrencyCode == "USD");
    }

    [Fact]
    public async Task LookupPostalCodeAsync_ReturnsSettlementDetails()
    {

        var result = await _service.LookupPostalCodeAsync(companyId: 1, postalCode: "64000");

        result.IsSuccess.Should().BeTrue();
        var data = result.Value;
        data.PostalCode.Should().Be("64000");
        data.StateProvinceCode.Should().Be("NLE");
        data.Settlements.Should().Contain("Centro de Monterrey");
    }

    [Fact]
    public async Task CreateAddressAsync_EnforcesPreciseCoordinatesForSpecializedTenant()
    {

        var invalidRequest = new CreateGeographicAddressRequest(
            TargetEntity: "CUSTOMER",
            TargetEntityId: 101,
            Street: "Av. Constitución",
            ExteriorNumber: "1000",
            InteriorNumber: null,
            PostalCode: "64000",
            SettlementName: "Centro",
            MunicipalityName: "Monterrey",
            StateProvinceName: "Nuevo León",
            CountryCode: "MEX",
            Latitude: 0,
            Longitude: 0,
            AddressType: "DELIVERY_CHECKPOINT",
            DeliveryAccessNotes: "Sin coordenadas GPS"
        );

        var result = await _service.CreateAddressAsync(companyId: 2, invalidRequest);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("PRECISE_COORDINATES_REQUIRED");

        var validRequest = invalidRequest with { Latitude = 25.6866m, Longitude = -100.3161m };
        var validResult = await _service.CreateAddressAsync(companyId: 2, validRequest);
        validResult.IsSuccess.Should().BeTrue();
        validResult.Value.Street.Should().Be("Av. Constitución");
    }

    [Fact]
    public async Task SwitchCorridorAsync_EnforcesExecutiveApprovalForSpecializedTenant()
    {

        await _service.GetKpisAsync(companyId: 2);
        var corridors = (await _service.GetCorridorsAsync(companyId: 2)).Value;
        var corridor = corridors.First();

        var requestWithoutNotes = new SwitchCorridorRequest(corridor.Id, "Desvío por clima", "");
        var failureResult = await _service.SwitchCorridorAsync(companyId: 2, requestWithoutNotes);

        failureResult.IsSuccess.Should().BeFalse();
        failureResult.ErrorCode.Should().Be("AUTHORIZATION_REQUIRED");

        var requestWithNotes = new SwitchCorridorRequest(corridor.Id, "Desvío por clima", "Autorizado por Dirección de Tráfico Ing. Garza");
        var successResult = await _service.SwitchCorridorAsync(companyId: 2, requestWithNotes);

        successResult.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public void Validators_EnforceBusinessIntegrity()
    {
        var countryValidator = new CreateCountryRequestValidator();
        var countryInvalid = new CreateCountryRequest("MX", "M", "", "AMERICA", "+52", "MXN");
        countryValidator.Validate(countryInvalid).IsValid.Should().BeFalse();

        var corridorValidator = new CreateLogisticsCorridorRequestValidator();
        var corridorInvalid = new CreateLogisticsCorridorRequest("", "Corredor Test", "Hub A", "Hub B", "ET4", -10, 0, 150, true, true, false);
        var valResult = corridorValidator.Validate(corridorInvalid);
        valResult.IsValid.Should().BeFalse();
        valResult.Errors.Should().Contain(e => e.PropertyName == "DistanceKm");
        valResult.Errors.Should().Contain(e => e.PropertyName == "MaxSpeedKmh");
    }
}
