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
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

public class FleetMasterOdometerParityValidationTests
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
        serviceCollection.AddTransient<DefaultFleetPreventiveMaintenancePolicy>();
        serviceCollection.AddTransient<StrictProfileFleetPreventiveMaintenancePolicy>();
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
    public async Task GetUnitOdometerInfoAsync_ShouldReturnUnitDetailsAndCurrentOdometer_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(GetUnitOdometerInfoAsync_ShouldReturnUnitDetailsAndCurrentOdometer_ParityTest));

        var unit = new Unit(10, "TR-101", "3V1ABCDEF20240010", "88-AA-10", "KENWORTH", 2024, "TRACTOCAMION", 1)
        {
            Telemetry = new UnitTelemetry
            {
                Id = 1,
                UnitId = 10,
                MaintenanceOdometerKm = 125000m,
                CurrentOdometerKm = 125000m,
                LastPingAtUtc = new DateTime(2026, 11, 1, 12, 0, 0, DateTimeKind.Utc)
            }
        };
        dbContext.Units.Add(unit);
        await dbContext.SaveChangesAsync();

        var result = await service.GetUnitOdometerInfoAsync(10);

        result.IsSuccess.Should().BeTrue();
        result.Value.UnitId.Should().Be(10);
        result.Value.EconomicNumber.Should().Be("TR-101");
        result.Value.AssetType.Should().Be("TRACTOCAMION");
        result.Value.MaintenanceOdometerKm.Should().Be(125000m);
        result.Value.DifferenceKm.Should().Be(0m);
    }

    [Fact]
    public async Task GetUnitOdometerInfoAsync_ShouldFail_WhenUnitDoesNotExistOrBelongsToAnotherCompany_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(GetUnitOdometerInfoAsync_ShouldFail_WhenUnitDoesNotExistOrBelongsToAnotherCompany_ParityTest));

        var foreignUnit = new Unit(99, "TR-999", "3V1ABCDEF20240099", "88-AA-99", "FREIGHTLINER", 2024, "TRACTOCAMION", 2);
        dbContext.Units.Add(foreignUnit);
        await dbContext.SaveChangesAsync();

        var resultNotFound = await service.GetUnitOdometerInfoAsync(555);
        resultNotFound.IsSuccess.Should().BeFalse();
        resultNotFound.Error.Should().Contain("No se encontró la unidad con ID 555");

        var resultForeign = await service.GetUnitOdometerInfoAsync(99);
        resultForeign.IsSuccess.Should().BeFalse();
        resultForeign.Error.Should().Contain("No se encontró la unidad con ID 99");
    }

    [Fact]
    public async Task UpdateUnitOdometerAsync_ShouldSuccessfullyUpdateUnitOdometerAndDifference_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(UpdateUnitOdometerAsync_ShouldSuccessfullyUpdateUnitOdometerAndDifference_ParityTest));

        var unit = new Unit(20, "TR-202", "3V1ABCDEF20240020", "88-BB-20", "VOLVO", 2024, "TRACTOCAMION", 1)
        {
            Telemetry = new UnitTelemetry
            {
                Id = 2,
                UnitId = 20,
                MaintenanceOdometerKm = 150000m,
                CurrentOdometerKm = 150000m
            }
        };
        dbContext.Units.Add(unit);
        await dbContext.SaveChangesAsync();

        var request = new UpdateVehicleOdometerRequest(20, 154200m, new DateTime(2026, 11, 8, 8, 30, 0, DateTimeKind.Utc), false);
        var result = await service.UpdateUnitOdometerAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.UnitId.Should().Be(20);
        result.Value.PreviousOdometerKm.Should().Be(150000m);
        result.Value.NewOdometerKm.Should().Be(154200m);
        result.Value.DifferenceKm.Should().Be(4200m);
        result.Value.Message.Should().Be("¡Información de kilometraje actualizada correctamente!");

        var persistedUnit = await dbContext.Units.Include(u => u.Telemetry).FirstAsync(u => u.Id == 20);
        persistedUnit.Telemetry!.MaintenanceOdometerKm.Should().Be(154200m);
        persistedUnit.Telemetry.CurrentOdometerKm.Should().Be(154200m);
        persistedUnit.UpdatedBy.Should().Be("auditor.flota@vortextransportes.mx");
    }

    [Fact]
    public async Task UpdateUnitOdometerAsync_ShouldFail_WhenNewOdometerIsNegative_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(UpdateUnitOdometerAsync_ShouldFail_WhenNewOdometerIsNegative_ParityTest));

        var request = new UpdateVehicleOdometerRequest(1, -500m);
        var result = await service.UpdateUnitOdometerAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("El kilometraje actual no puede ser un valor negativo.");
    }

    [Fact]
    public async Task UpdateUnitOdometerAsync_ShouldFail_WhenNewOdometerIsLessThanPreviousOdometer_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(UpdateUnitOdometerAsync_ShouldFail_WhenNewOdometerIsLessThanPreviousOdometer_ParityTest));

        var unit = new Unit(30, "TR-303", "3V1ABCDEF20240030", "88-CC-30", "INTERNATIONAL", 2024, "TRACTOCAMION", 1)
        {
            Telemetry = new UnitTelemetry
            {
                Id = 3,
                UnitId = 30,
                MaintenanceOdometerKm = 200000m,
                CurrentOdometerKm = 200000m
            }
        };
        dbContext.Units.Add(unit);
        await dbContext.SaveChangesAsync();

        var request = new UpdateVehicleOdometerRequest(30, 195000m);
        var result = await service.UpdateUnitOdometerAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("no puede ser menor al kilometraje anterior registrado");
        result.Error.Should().Contain("195,000 km");
        result.Error.Should().Contain("200,000 km");
    }

    [Fact]
    public async Task UpdateUnitOdometerAsync_ShouldSynchronizePreventiveMaintenanceForecast_WhenApplyToPreventiveMaintenanceIsTrue_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(UpdateUnitOdometerAsync_ShouldSynchronizePreventiveMaintenanceForecast_WhenApplyToPreventiveMaintenanceIsTrue_ParityTest));

        var unit = new Unit(40, "TR-404", "3V1ABCDEF20240040", "88-DD-40", "MACK", 2024, "TRACTOCAMION", 1)
        {
            Telemetry = new UnitTelemetry
            {
                Id = 4,
                UnitId = 40,
                MaintenanceOdometerKm = 95000m,
                CurrentOdometerKm = 95000m
            }
        };
        dbContext.Units.Add(unit);

        var plan = new PreventiveMaintenancePlan
        {
            Id = 1,
            CompanyId = 1,
            PlanCode = "PLAN-PM-20K",
            PlanTitle = "Servicio Preventivo 20,000 KM",
            IntervalKilometers = 20000,
            IntervalDays = 90
        };
        dbContext.PreventiveMaintenancePlans.Add(plan);

        var forecast = new PreventiveServiceForecast
        {
            Id = 1,
            CompanyId = 1,
            VehicleId = 40,
            EconomicNumber = "TR-404",
            PlanId = 1,
            LastServiceOdometerKms = 80000,
            LastServiceDateUtc = DateTime.UtcNow.AddDays(-30),
            CurrentOdometerKms = 95000,
            CurrentOdometerDateUtc = DateTime.UtcNow.AddDays(-5),
            NextServiceTargetKms = 100000,
            RemainingKilometers = 5000,
            RemainingDays = 60,
            AlertStatus = "NORMAL",
            UrgencyLevel = "NORMAL"
        };
        dbContext.PreventiveServiceForecasts.Add(forecast);
        await dbContext.SaveChangesAsync();

        var captureDate = new DateTime(2026, 11, 9, 10, 0, 0, DateTimeKind.Utc);
        var request = new UpdateVehicleOdometerRequest(40, 99500m, captureDate, true);
        var result = await service.UpdateUnitOdometerAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.PreventiveMaintenanceUpdated.Should().BeTrue();
        result.Value.DifferenceKm.Should().Be(4500m);

        var updatedForecast = await dbContext.PreventiveServiceForecasts.FirstAsync(f => f.VehicleId == 40);
        updatedForecast.CurrentOdometerKms.Should().Be(99500);
        updatedForecast.RemainingKilometers.Should().Be(500);
        updatedForecast.AlertStatus.Should().Be("PROXIMO");
        updatedForecast.UrgencyLevel.Should().Be("ATENCION");
    }
}
