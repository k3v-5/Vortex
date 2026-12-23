using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using FluentAssertions;
using Vortex.Application.Features.DistributionNetwork.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class DistributionNetworkPhase146Tests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly Mock<ITenantContext> _tenantContextMock;
    private readonly DistributionNetworkService _service;

    public DistributionNetworkPhase146Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"DistributionNetworkTestDb_{Guid.NewGuid()}")
            .Options;

        _tenantContextMock = new Mock<ITenantContext>();
        _tenantContextMock.Setup(s => s.CurrentCompanyId).Returns(1);
        _tenantContextMock.Setup(s => s.CurrentUser).Returns("TEST_USER");

        _dbContext = new VortexDbContext(options, _tenantContextMock.Object);

        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _policyProviderMock.Setup(p => p.GetPolicy<IDistributionNetworkPolicy>(1))
            .Returns(new DefaultDistributionNetworkPolicy());
        _policyProviderMock.Setup(p => p.GetPolicy<IDistributionNetworkPolicy>(2))
            .Returns(new StrictProfileDistributionNetworkPolicy());

        _service = new DistributionNetworkService(
            _dbContext,
            _policyProviderMock.Object,
            _tenantContextMock.Object,
            NullLogger<DistributionNetworkService>.Instance);
    }

    [Fact]
    public async Task CreateCenter_ShouldCreateDistributionCenter_Successfully()
    {

        var payload = new CreateOrUpdateDistributionCenterPayload(
            Code: "DIST-001",
            CommercialName: "Distribuidora Automotriz del Norte",
            LegalName: "Distribuidora Automotriz del Norte S.A. de C.V.",
            TaxId: "DAN850101XYZ",
            ForeignTaxId: "",
            FiscalResidence: "MEX",
            FacilityType: 0, 
            BrandManufacturer: "NISSAN",
            Zone: "NORESTE",
            IsActive: true,
            IsBorderCrossing: false,
            IsSeaport: false,
            IsWarehouse: false,
            RequiresSatCartaPorteValidation: true
        );

        var result = await _service.CreateOrUpdateCenterAsync(null, payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Code.Should().Be("DIST-001");
        result.Value.CommercialName.Should().Be("Distribuidora Automotriz del Norte");
        result.Value.FacilityType.Should().Be("DISTRIBUIDOR");

        var inDb = await _dbContext.DistributionCenters.FirstOrDefaultAsync(c => c.Code == "DIST-001");
        inDb.Should().NotBeNull();
        inDb!.BrandManufacturer.Should().Be("NISSAN");
    }

    [Fact]
    public async Task ConfigureAddress_ShouldSetGeofenceAndCoordinates()
    {

        var center = new DistributionCenter
        {
            CompanyId = 1,
            Code = "CEDIS-MTY",
            CommercialName = "CEDIS Metropolitano Monterrey",
            FacilityType = DistributionFacilityType.CEDIS
        };
        _dbContext.DistributionCenters.Add(center);
        await _dbContext.SaveChangesAsync();

        var payload = new ConfigureFacilityAddressPayload(
            StreetAndNumber: "Av. Bernardo Reyes 4500",
            ExteriorNumber: "4500",
            InteriorNumber: "",
            Neighborhood: "Niño Artillero",
            ZipCode: "64280",
            City: "Monterrey",
            State: "Nuevo León",
            Country: "México",
            Municipality: "Monterrey",
            Latitude: 25.7145m,
            Longitude: -100.3278m,
            GeofenceRadiusMeters: 300.0m,
            ValidateDeliveryCoordinates: true,
            CoordinateToleranceMeters: 500.0
        );

        var result = await _service.ConfigureAddressAsync(center.Id, payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.City.Should().Be("Monterrey");
        result.Value.Latitude.Should().Be(25.7145m);
        result.Value.GeofenceRadiusMeters.Should().Be(300.0m);
    }

    [Fact]
    public async Task ConfigureSchedule_ShouldSetOperatingHoursAndContacts()
    {

        var center = new DistributionCenter
        {
            CompanyId = 1,
            Code = "DEALER-CDMX",
            CommercialName = "Agencia Insurgentes Sur",
            FacilityType = DistributionFacilityType.CONCESIONARIO
        };
        _dbContext.DistributionCenters.Add(center);
        await _dbContext.SaveChangesAsync();

        var payload = new ConfigureOperatingSchedulePayload(
            ReceptionHours: "07:00 - 19:00",
            ContactPerson: "Lic. Carlos Mendoza",
            PhoneNumber: "555-123-4567",
            ManagerEmail: "cmendoza@dealer.com",
            SecondaryEmail: "almacen@dealer.com",
            NotificationAlertsEnabled: true,
            AutomaticDocDeliveryEnabled: true,
            Remarks: "Recepción de nodrizas exclusivamente por rampa 3 trasera."
        );

        var result = await _service.ConfigureScheduleAsync(center.Id, payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.ContactPerson.Should().Be("Lic. Carlos Mendoza");
        result.Value.ReceptionHours.Should().Be("07:00 - 19:00");
    }

    [Fact]
    public async Task AssignClient_ShouldLinkClientToFacility()
    {

        var center = new DistributionCenter
        {
            CompanyId = 1,
            Code = "CEDIS-GDL",
            CommercialName = "CEDIS Occidente Guadalajara",
            FacilityType = DistributionFacilityType.CEDIS
        };
        _dbContext.DistributionCenters.Add(center);
        await _dbContext.SaveChangesAsync();

        var payload = new AssignClientPayload(
            ClientId: 105,
            ClientCode: "CLI-HONDA",
            ClientName: "Honda de México S.A. de C.V.",
            AgreementCode: "AGR-2026-HD",
            GroupingCode: "GRUPO_OCCIDENTE"
        );

        var result = await _service.AssignClientAsync(center.Id, payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.ClientName.Should().Be("Honda de México S.A. de C.V.");
        result.Value.GroupingCode.Should().Be("GRUPO_OCCIDENTE");
    }

    [Fact]
    public async Task ConfigureSla_ShouldSetUnloadingWindowAndClaimTerms()
    {

        var center = new DistributionCenter
        {
            CompanyId = 1,
            Code = "DEALER-QRO",
            CommercialName = "Concesionario Bajío Querétaro"
        };
        _dbContext.DistributionCenters.Add(center);
        await _dbContext.SaveChangesAsync();

        var payload = new ConfigureSlaAgreementPayload(
            AgreementFolio: "SLA-QRO-2026",
            ServiceLevelName: "ALTA PRIORIDAD CAR HAULER",
            MaxUnloadingWindowMinutes: 60,
            MaxDamageClaimHours: 12,
            StrictCoordinateValidation: true,
            RequiresSatCartaPorteValidation: true
        );

        var result = await _service.ConfigureSlaAsync(center.Id, payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.MaxUnloadingWindowMinutes.Should().Be(60);
        result.Value.MaxDamageClaimHours.Should().Be(12);
        result.Value.StrictCoordinateValidation.Should().BeTrue();
    }

    [Fact]
    public async Task RegisterPortalUser_ShouldCreateAuthorizedUser()
    {

        var center = new DistributionCenter
        {
            CompanyId = 1,
            Code = "DEALER-SLP",
            CommercialName = "Concesionario San Luis Potosí"
        };
        _dbContext.DistributionCenters.Add(center);
        await _dbContext.SaveChangesAsync();

        var payload = new RegisterPortalUserPayload(
            Username: "slp_recepcion",
            Email: "recepcion@concesionarioslp.com",
            FullName: "María Eugenia Ramos",
            Role: "JEFE_PATIO_RECEPTOR"
        );

        var result = await _service.CreatePortalUserAsync(center.Id, payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Username.Should().Be("slp_recepcion");
        result.Value.Role.Should().Be("JEFE_PATIO_RECEPTOR");
        result.Value.IsPortalAccessEnabled.Should().BeTrue();
    }

    [Fact]
    public async Task ValidateProximity_WhenWithinTolerance_ShouldReturnSuccess()
    {

        var center = new DistributionCenter
        {
            CompanyId = 1,
            Code = "MTY-FAC",
            CommercialName = "Patio Central MTY"
        };
        _dbContext.DistributionCenters.Add(center);
        await _dbContext.SaveChangesAsync();

        var address = new DistributionFacilityAddress
        {
            CompanyId = 1,
            DistributionCenterId = center.Id,
            StreetAndNumber = "Av. Constitución 1000",
            Latitude = 25.6866m,
            Longitude = -100.3161m,
            CoordinateToleranceMeters = 500.0,
            ValidateDeliveryCoordinates = true
        };
        _dbContext.DistributionFacilityAddresses.Add(address);
        await _dbContext.SaveChangesAsync();

        var request = new ProximityValidationRequest(
            DistributionCenterId: center.Id,
            DeliveryLatitude: 25.6870m, 
            DeliveryLongitude: -100.3165m
        );

        var result = await _service.ValidateDeliveryProximityAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.IsWithinGeofence.Should().BeTrue();
        result.Value.DistanceMeters.Should().BeLessThan(500);
    }

    [Fact]
    public async Task ValidateProximity_WhenOutsideTolerance_ShouldFlagAlert()
    {

        var center = new DistributionCenter
        {
            CompanyId = 1,
            Code = "MTY-FAC-2",
            CommercialName = "Patio MTY Norte"
        };
        _dbContext.DistributionCenters.Add(center);
        await _dbContext.SaveChangesAsync();

        var address = new DistributionFacilityAddress
        {
            CompanyId = 1,
            DistributionCenterId = center.Id,
            StreetAndNumber = "Av. Alfonso Reyes 2000",
            Latitude = 25.7000m,
            Longitude = -100.3000m,
            CoordinateToleranceMeters = 200.0,
            ValidateDeliveryCoordinates = true
        };
        _dbContext.DistributionFacilityAddresses.Add(address);
        await _dbContext.SaveChangesAsync();

        var request = new ProximityValidationRequest(
            DistributionCenterId: center.Id,
            DeliveryLatitude: 25.4200m, 
            DeliveryLongitude: -100.9900m
        );

        var result = await _service.ValidateDeliveryProximityAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.IsWithinGeofence.Should().BeFalse();
        result.Value.DistanceMeters.Should().BeGreaterThan(10000); 
    }

    [Fact]
    public void MultiTenantPolicy_SpecializedVsDefault_ShouldEnforceDifferentSlas()
    {

        var standardPolicy = new DefaultDistributionNetworkPolicy();
        var specializedPolicy = new StrictProfileDistributionNetworkPolicy();

        standardPolicy.GetMaxGeofenceToleranceMeters().Should().Be(500.0);
        standardPolicy.GetStandardUnloadingWindowMinutes().Should().Be(120);
        standardPolicy.RequiresStrictCoordinateValidation().Should().BeFalse();

        specializedPolicy.GetMaxGeofenceToleranceMeters().Should().Be(100.0);
        specializedPolicy.GetStandardUnloadingWindowMinutes().Should().Be(45);
        specializedPolicy.RequiresStrictCoordinateValidation().Should().BeTrue();
    }

    [Fact]
    public async Task GetSummary_ShouldCalculateCorrectMetrics()
    {

        _dbContext.DistributionCenters.AddRange(
            new DistributionCenter { CompanyId = 1, Code = "C1", CommercialName = "Dealer 1", FacilityType = DistributionFacilityType.DISTRIBUIDOR, IsActive = true },
            new DistributionCenter { CompanyId = 1, Code = "C2", CommercialName = "CEDIS 1", FacilityType = DistributionFacilityType.CEDIS, IsActive = true },
            new DistributionCenter { CompanyId = 1, Code = "C3", CommercialName = "Puerto Altamira", FacilityType = DistributionFacilityType.PUERTO, IsSeaport = true, IsActive = true },
            new DistributionCenter { CompanyId = 2, Code = "C4", CommercialName = "Other Company", FacilityType = DistributionFacilityType.DISTRIBUIDOR, IsActive = true }
        );
        await _dbContext.SaveChangesAsync();

        var result = await _service.GetSummaryAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TotalFacilities.Should().Be(3); 
        result.Value.ActiveDealers.Should().Be(1);
        result.Value.ActiveCedis.Should().Be(1);
        result.Value.SeaportsAndBorderCrossings.Should().Be(1);
    }
}
