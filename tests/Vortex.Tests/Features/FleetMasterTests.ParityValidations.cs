using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.FleetMaster.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

public class FleetMasterParityValidationTests
{
    private (VortexDbContext dbContext, FleetMasterService service) CreateContextAndService(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var tenantContextMock = new Mock<ITenantContext>();
        tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(1);
        tenantContextMock.Setup(t => t.CurrentUser).Returns("auditor.flota@vortextransportes.mx");

        var dbContext = new VortexDbContext(options, tenantContextMock.Object);

        var serviceCollection = new ServiceCollection();
        serviceCollection.AddTransient<DefaultFleetEnterprisePolicy>();
        serviceCollection.AddTransient<StrictProfileFleetEnterprisePolicy>();
        var serviceProvider = serviceCollection.BuildServiceProvider();

        var policyProvider = new TenantPolicyProvider(serviceProvider);

        var createUnitValidator = new CreateUnitValidator();
        var updateUnitValidator = new UpdateUnitValidator();
        var createCompanyValidator = new CreateCompanyValidator();
        var updateCompanyValidator = new UpdateCompanyValidator();

        var service = new FleetMasterService(
            dbContext,
            policyProvider,
            tenantContextMock.Object,
            NullLogger<FleetMasterService>.Instance,
            createUnitValidator,
            updateUnitValidator,
            createCompanyValidator,
            updateCompanyValidator);

        return (dbContext, service);
    }

    [Fact]
    public async Task CreateUnitAsync_ShouldFail_WhenPlateIsAlreadyRegisteredOnAnotherUnit_ParityTest()
    {
        var (context, service) = CreateContextAndService(nameof(CreateUnitAsync_ShouldFail_WhenPlateIsAlreadyRegisteredOnAnotherUnit_ParityTest));

        var existingUnit = new Unit
        {
            CompanyId = 1,
            EconomicNumber = "TR-101",
            Vin = "3HSCNDL23KN123456",
            Plate = "01-AA-1A",
            Brand = "KENWORTH",
            ModelYear = 2022,
            UnitType = "TRACTOCAMION",
            Status = "DISPONIBLE",
            IsDeleted = false
        };
        context.Units.Add(existingUnit);
        await context.SaveChangesAsync();

        var request = new CreateUnitRequest(
            CompanyId: 1,
            EconomicNumber: "TR-102",
            Vin: "3HSCNDL23KN654321",
            Plate: "01-AA-1A",
            Brand: "INTERNATIONAL",
            ModelYear: 2023,
            UnitType: "TRACTOCAMION",
            Status: "DISPONIBLE",
            EngineBrand: "CUMMINS",
            EngineModel: "X15",
            SctVehicleConfiguration: "T3S2",
            GrossVehicleWeightKg: 48500m,
            CivilInsuranceCompany: "QUALITAS",
            CivilPolicyNumber: "POL-001",
            CivilPolicyExpiryDate: DateTime.UtcNow.AddYears(1),
            CargoInsuranceCompany: "GNP",
            CargoPolicyNumber: "POL-002",
            CargoPolicyExpiryDate: DateTime.UtcNow.AddYears(1),
            EnvironmentalInsuranceCompany: "CHUBB",
            EnvironmentalPolicyNumber: "POL-003",
            EnvironmentalPolicyExpiryDate: DateTime.UtcNow.AddYears(1),
            SctPermitNumber: "SCT-12345",
            MechanicalInspectionExpiryDate: DateTime.UtcNow.AddMonths(6),
            GpsProvider: "OMNITRACS",
            GpsDeviceId: "GPS-102",
            CurrentOdometerKm: 50000m
        );

        var result = await service.CreateUnitAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("stp_ValidaPlacaSerieUnidad");
        result.Error.Should().Contain("La Placa '01-AA-1A' capturada ya se cuenta registrada");
    }

    [Fact]
    public async Task CreateUnitAsync_ShouldFail_WhenVinExistsInInactiveUnitAndPromptReactivation_ParityTest()
    {
        var (context, service) = CreateContextAndService(nameof(CreateUnitAsync_ShouldFail_WhenVinExistsInInactiveUnitAndPromptReactivation_ParityTest));

        var inactiveUnit = new Unit
        {
            CompanyId = 1,
            EconomicNumber = "TR-OLD-99",
            Vin = "1FUJA6CK8DL999999",
            Plate = "99-ZZ-9Z",
            Brand = "FREIGHTLINER",
            ModelYear = 2018,
            UnitType = "TRACTOCAMION",
            Status = "BAJA",
            IsDeleted = true,
            DeletedAtUtc = DateTime.UtcNow.AddMonths(-3)
        };
        context.Units.Add(inactiveUnit);
        await context.SaveChangesAsync();

        var request = new CreateUnitRequest(
            CompanyId: 1,
            EconomicNumber: "TR-NEW-99",
            Vin: "1FUJA6CK8DL999999",
            Plate: "10-BB-2B",
            Brand: "FREIGHTLINER",
            ModelYear: 2024,
            UnitType: "TRACTOCAMION",
            Status: "DISPONIBLE",
            EngineBrand: "DETROIT",
            EngineModel: "DD15",
            SctVehicleConfiguration: "T3S2",
            GrossVehicleWeightKg: 48500m,
            CivilInsuranceCompany: "QUALITAS",
            CivilPolicyNumber: "POL-004",
            CivilPolicyExpiryDate: DateTime.UtcNow.AddYears(1),
            CargoInsuranceCompany: "GNP",
            CargoPolicyNumber: "POL-005",
            CargoPolicyExpiryDate: DateTime.UtcNow.AddYears(1),
            EnvironmentalInsuranceCompany: "CHUBB",
            EnvironmentalPolicyNumber: "POL-006",
            EnvironmentalPolicyExpiryDate: DateTime.UtcNow.AddYears(1),
            SctPermitNumber: "SCT-54321",
            MechanicalInspectionExpiryDate: DateTime.UtcNow.AddMonths(6),
            GpsProvider: "OMNITRACS",
            GpsDeviceId: "GPS-NEW-99",
            CurrentOdometerKm: 1000m
        );

        var result = await service.CreateUnitAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("stp_Unidades_ValidaMismoVIN_v1");
        result.Error.Should().Contain("dada de baja. Debe reactivarla");
    }

    [Fact]
    public async Task UpdateUnitAsync_ShouldFail_WhenPlateIsAlreadyRegisteredOnAnotherUnit_ParityTest()
    {
        var (context, service) = CreateContextAndService(nameof(UpdateUnitAsync_ShouldFail_WhenPlateIsAlreadyRegisteredOnAnotherUnit_ParityTest));

        var unit1 = new Unit
        {
            CompanyId = 1,
            EconomicNumber = "TR-201",
            Vin = "VIN-AAA-001",
            Plate = "20-AA-1A",
            Brand = "VOLVO",
            ModelYear = 2021,
            UnitType = "TRACTOCAMION",
            Status = "DISPONIBLE",
            IsDeleted = false
        };
        var unit2 = new Unit
        {
            CompanyId = 1,
            EconomicNumber = "TR-202",
            Vin = "VIN-BBB-002",
            Plate = "20-BB-2B",
            Brand = "VOLVO",
            ModelYear = 2022,
            UnitType = "TRACTOCAMION",
            Status = "DISPONIBLE",
            IsDeleted = false
        };
        context.Units.AddRange(unit1, unit2);
        await context.SaveChangesAsync();

        var updateRequest = new UpdateUnitRequest(
            Plate: "20-AA-1A",
            Brand: "VOLVO",
            ModelYear: 2022,
            Status: "DISPONIBLE",
            CurrentOdometerKm: 60000m
        );

        var result = await service.UpdateUnitAsync(unit2.Id, updateRequest);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("stp_ValidaPlacaSerieUnidad");
        result.Error.Should().Contain("La Placa '20-AA-1A' capturada ya se cuenta registrada");
    }

    [Fact]
    public async Task DeleteUnitAsync_ShouldFail_WhenUnitHasActiveTripsInTransit_ParityTest()
    {
        var (context, service) = CreateContextAndService(nameof(DeleteUnitAsync_ShouldFail_WhenUnitHasActiveTripsInTransit_ParityTest));

        var unit = new Unit
        {
            CompanyId = 1,
            EconomicNumber = "TR-ACTIVE-01",
            Vin = "VIN-TR-ACTIVE-01",
            Plate = "30-CC-3C",
            Brand = "KENWORTH",
            ModelYear = 2023,
            UnitType = "TRACTOCAMION",
            Status = "EN_RUTA",
            IsDeleted = false
        };
        context.Units.Add(unit);

        var activeTrip = new TripDispatchAuthorization
        {
            CompanyId = 1,
            FreightOrderId = 501,
            FreightOrderFolio = "PED-2026-0501",
            AssignmentOrderId = 601,
            AssignmentOrderFolio = "ASG-2026-0601",
            DispatchFolio = "DSP-2026-00501",
            DriverEmployeeId = 22,
            DriverFullName = "Jaime Lozano",
            TractorUnitCode = "TR-ACTIVE-01",
            Trailer1Code = "REM-01",
            Status = TripDispatchStatus.DespachadoEnRuta,
            ActualDepartureTimeUtc = DateTime.UtcNow.AddHours(-1),
            IsDeleted = false
        };
        context.TripDispatchAuthorizations.Add(activeTrip);
        await context.SaveChangesAsync();

        var deleteResult = await service.DeleteUnitAsync(unit.Id);

        deleteResult.IsSuccess.Should().BeFalse();
        deleteResult.Error.Should().Contain("stp_ValidaUnidadEnViajes");
        deleteResult.Error.Should().Contain("tiene bitácoras de viaje activas en ruta");
    }

    [Fact]
    public async Task DeleteUnitAsync_ShouldSucceed_AndReactivateUnitAsync_ShouldRestoreUnit_ParityTest()
    {
        var (context, service) = CreateContextAndService(nameof(DeleteUnitAsync_ShouldSucceed_AndReactivateUnitAsync_ShouldRestoreUnit_ParityTest));

        var unit = new Unit
        {
            CompanyId = 1,
            EconomicNumber = "TR-IDLE-01",
            Vin = "VIN-TR-IDLE-01",
            Plate = "40-DD-4D",
            Brand = "KENWORTH",
            ModelYear = 2022,
            UnitType = "TRACTOCAMION",
            Status = "DISPONIBLE",
            IsDeleted = false
        };
        context.Units.Add(unit);
        await context.SaveChangesAsync();

        // 1. Dar de baja la unidad sin viajes activos
        var deleteResult = await service.DeleteUnitAsync(unit.Id);
        deleteResult.IsSuccess.Should().BeTrue();

        // 2. Reactivar la unidad dada de baja conforme a regla canónica stp_reactivarUnidadesBaja
        var reactivateResult = await service.ReactivateUnitAsync(unit.Id);
        reactivateResult.IsSuccess.Should().BeTrue();
        reactivateResult.Value.Status.Should().Be("DISPONIBLE");

        // 3. Confirmar que la unidad vuelve a estar disponible en consultas normales
        var getResult = await service.GetUnitByIdAsync(unit.Id);
        getResult.IsSuccess.Should().BeTrue();
        getResult.Value.EconomicNumber.Should().Be("TR-IDLE-01");
    }
}
