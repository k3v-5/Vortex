using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

public class TrailerMaintenanceParityValidationTests
{
    private (VortexDbContext Context, ITrailerMaintenanceService Service, Mock<ITenantContext> TenantMock) CreateContextAndService(string dbName)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);
        tenantMock.Setup(t => t.CurrentUser).Returns("auditor.remolques@vortextransportes.mx");

        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var context = new VortexDbContext(options, tenantMock.Object);

        var services = new ServiceCollection();
        services.AddTransient<DefaultTrailerMaintenancePolicy>();
        services.AddTransient<StrictProfileTrailerMaintenancePolicy>();
        var sp = services.BuildServiceProvider();
        var policyProvider = new TenantPolicyProvider(sp);

        var logger = new LoggerFactory().CreateLogger<TrailerMaintenanceService>();
        var service = new TrailerMaintenanceService(context, tenantMock.Object, policyProvider, logger);

        return (context, service, tenantMock);
    }

    [Fact]
    public async Task CreateEquipmentAsync_ShouldFail_WhenPlateIsAlreadyRegisteredOnAnotherEquipment_ParityTest()
    {
        var (context, service, _) = CreateContextAndService(nameof(CreateEquipmentAsync_ShouldFail_WhenPlateIsAlreadyRegisteredOnAnotherEquipment_ParityTest));

        var existingEquipment = new TowingEquipment
        {
            CompanyId = 1,
            EquipmentCode = "REM-101",
            EquipmentType = TowingEquipmentType.DryVan53,
            Brand = "UTILITY",
            ModelYear = "2022",
            SerialNumber = "3UYVS2537RA101010",
            LicensePlate = "88-AA-1B",
            Status = TowingEquipmentStatus.ActiveAvailable,
            IsDeleted = false
        };
        context.TowingEquipments.Add(existingEquipment);
        await context.SaveChangesAsync();

        var request = new CreateTowingEquipmentRequest(
            EquipmentCode: "REM-102",
            EquipmentType: TowingEquipmentType.DryVan53,
            Brand: "GREAT DANE",
            ModelYear: "2023",
            SerialNumber: "1GRVS2537RA202020",
            LicensePlate: "88-AA-1B",
            SctPermitNumber: "SCT-REM-001",
            AxleCount: 2,
            TireCount: 8,
            SuspensionType: "Neumática",
            MinimumTireTreadDepthMm: 5.0m,
            HasReeferUnit: false,
            ReeferBrand: ReeferBrandType.None,
            ReeferModel: string.Empty,
            ReeferSerialNumber: string.Empty,
            ReeferEngineHours: 0,
            TargetSetPointTemperatureCelsius: 0m,
            CurrentKilometers: 10000,
            CurrentLocationYard: "Patio Monterrey",
            OwnershipType: "Flota Propia",
            OwnerPartnerId: null,
            OwnerPartnerName: null
        );

        var act = async () => await service.CreateEquipmentAsync(request);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*stp_ValidaPlacaSerieUnidad*")
            .WithMessage("*88-AA-1B*ya se cuenta registrada*");
    }

    [Fact]
    public async Task CreateEquipmentAsync_ShouldFail_WhenSerialExistsInInactiveEquipmentAndPromptReactivation_ParityTest()
    {
        var (context, service, _) = CreateContextAndService(nameof(CreateEquipmentAsync_ShouldFail_WhenSerialExistsInInactiveEquipmentAndPromptReactivation_ParityTest));

        var inactiveEquipment = new TowingEquipment
        {
            CompanyId = 1,
            EquipmentCode = "REM-OLD-99",
            EquipmentType = TowingEquipmentType.DryVan53,
            Brand = "HYUNDAI",
            ModelYear = "2019",
            SerialNumber = "1HMVS2537RA999999",
            LicensePlate = "99-ZZ-9Z",
            Status = TowingEquipmentStatus.Decommissioned,
            IsDeleted = true,
            DeletedAtUtc = DateTime.UtcNow.AddMonths(-2)
        };
        context.TowingEquipments.Add(inactiveEquipment);
        await context.SaveChangesAsync();

        var request = new CreateTowingEquipmentRequest(
            EquipmentCode: "REM-NEW-99",
            EquipmentType: TowingEquipmentType.DryVan53,
            Brand: "HYUNDAI",
            ModelYear: "2024",
            SerialNumber: "1HMVS2537RA999999",
            LicensePlate: "10-BB-2B",
            SctPermitNumber: "SCT-REM-002",
            AxleCount: 2,
            TireCount: 8,
            SuspensionType: "Neumática",
            MinimumTireTreadDepthMm: 6.0m,
            HasReeferUnit: false,
            ReeferBrand: ReeferBrandType.None,
            ReeferModel: string.Empty,
            ReeferSerialNumber: string.Empty,
            ReeferEngineHours: 0,
            TargetSetPointTemperatureCelsius: 0m,
            CurrentKilometers: 500,
            CurrentLocationYard: "Patio Guadalajara",
            OwnershipType: "Flota Propia",
            OwnerPartnerId: null,
            OwnerPartnerName: null
        );

        var act = async () => await service.CreateEquipmentAsync(request);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*stp_Unidades_ValidaMismoVIN_v1*")
            .WithMessage("*dado de baja. Debe reactivarlo*");
    }

    [Fact]
    public async Task UpdateEquipmentAsync_ShouldFail_WhenPlateIsAlreadyRegisteredOnAnotherEquipment_ParityTest()
    {
        var (context, service, _) = CreateContextAndService(nameof(UpdateEquipmentAsync_ShouldFail_WhenPlateIsAlreadyRegisteredOnAnotherEquipment_ParityTest));

        var eq1 = new TowingEquipment
        {
            CompanyId = 1,
            EquipmentCode = "REM-201",
            EquipmentType = TowingEquipmentType.DryVan53,
            Brand = "UTILITY",
            ModelYear = "2021",
            SerialNumber = "SERIE-AAA-001",
            LicensePlate = "30-AA-1A",
            Status = TowingEquipmentStatus.ActiveAvailable,
            IsDeleted = false
        };
        var eq2 = new TowingEquipment
        {
            CompanyId = 1,
            EquipmentCode = "REM-202",
            EquipmentType = TowingEquipmentType.DryVan53,
            Brand = "UTILITY",
            ModelYear = "2022",
            SerialNumber = "SERIE-BBB-002",
            LicensePlate = "30-BB-2B",
            Status = TowingEquipmentStatus.ActiveAvailable,
            IsDeleted = false
        };
        context.TowingEquipments.AddRange(eq1, eq2);
        await context.SaveChangesAsync();

        var updateRequest = new UpdateTowingEquipmentRequest(
            Id: eq2.Id,
            Brand: "UTILITY",
            ModelYear: "2022",
            LicensePlate: "30-AA-1A",
            SctPermitNumber: "SCT-202",
            CurrentKilometers: 25000,
            ReeferEngineHours: 0,
            TargetSetPointTemperatureCelsius: 0m,
            CurrentLocationYard: "Patio Monterrey",
            IsAvailableForDispatch: true,
            Status: TowingEquipmentStatus.ActiveAvailable
        );

        var act = async () => await service.UpdateEquipmentAsync(updateRequest);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*stp_ValidaPlacaSerieUnidad*")
            .WithMessage("*30-AA-1A*ya se cuenta registrada*");
    }

    [Fact]
    public async Task DeleteEquipmentAsync_ShouldFail_WhenEquipmentIsActivelyCoupledToDolly_ParityTest()
    {
        var (context, service, _) = CreateContextAndService(nameof(DeleteEquipmentAsync_ShouldFail_WhenEquipmentIsActivelyCoupledToDolly_ParityTest));

        var dolly = new TowingEquipment
        {
            CompanyId = 1,
            EquipmentCode = "DOL-PARITY-01",
            EquipmentType = TowingEquipmentType.DollyTandemAxle,
            Status = TowingEquipmentStatus.ActiveAvailable
        };
        var leadTrailer = new TowingEquipment
        {
            CompanyId = 1,
            EquipmentCode = "REM-LEAD-01",
            EquipmentType = TowingEquipmentType.DryVan53,
            Status = TowingEquipmentStatus.ActiveAvailable
        };
        var trailingTrailer = new TowingEquipment
        {
            CompanyId = 1,
            EquipmentCode = "REM-TRAIL-01",
            EquipmentType = TowingEquipmentType.DryVan53,
            Status = TowingEquipmentStatus.ActiveAvailable
        };
        context.TowingEquipments.AddRange(dolly, leadTrailer, trailingTrailer);

        var coupling = new DollyCouplingAssignment
        {
            CompanyId = 1,
            DollyId = dolly.Id,
            DollyCode = dolly.EquipmentCode,
            LeadTrailerId = leadTrailer.Id,
            LeadTrailerCode = leadTrailer.EquipmentCode,
            TrailingTrailerId = trailingTrailer.Id,
            TrailingTrailerCode = trailingTrailer.EquipmentCode,
            CouplingDateUtc = DateTime.UtcNow.AddHours(-2),
            IsActiveCoupling = true
        };
        context.DollyCouplingAssignments.Add(coupling);
        await context.SaveChangesAsync();

        var act = async () => await service.DeleteEquipmentAsync(leadTrailer.Id);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*No se puede eliminar el equipo 'REM-LEAD-01'*acoplado activamente en un Dolly/Full*");
    }

    [Fact]
    public async Task DeleteEquipmentAsync_ShouldFail_WhenEquipmentHasActiveTripsInTransit_ParityTest()
    {
        var (context, service, _) = CreateContextAndService(nameof(DeleteEquipmentAsync_ShouldFail_WhenEquipmentHasActiveTripsInTransit_ParityTest));

        var trailer = new TowingEquipment
        {
            CompanyId = 1,
            EquipmentCode = "REM-TRANSIT-01",
            EquipmentType = TowingEquipmentType.DryVan53,
            LicensePlate = "50-TR-5T",
            SerialNumber = "SERIE-TRANSIT-01",
            Status = TowingEquipmentStatus.AssignedInTransit,
            IsDeleted = false
        };
        context.TowingEquipments.Add(trailer);

        var activeTrip = new TripDispatchAuthorization
        {
            CompanyId = 1,
            FreightOrderId = 701,
            FreightOrderFolio = "PED-2026-0701",
            AssignmentOrderId = 801,
            AssignmentOrderFolio = "ASG-2026-0801",
            DispatchFolio = "DSP-2026-00701",
            DriverEmployeeId = 33,
            DriverFullName = "Mario Delgado Operador",
            TractorUnitCode = "TR-301",
            Trailer1Code = "REM-TRANSIT-01",
            Status = TripDispatchStatus.DespachadoEnRuta,
            ActualDepartureTimeUtc = DateTime.UtcNow.AddHours(-1),
            IsDeleted = false
        };
        context.TripDispatchAuthorizations.Add(activeTrip);
        await context.SaveChangesAsync();

        var act = async () => await service.DeleteEquipmentAsync(trailer.Id);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*stp_ValidaUnidadEnViajes*")
            .WithMessage("*tiene bitácoras activas de viaje en ruta*");
    }

    [Fact]
    public async Task DeleteEquipmentAsync_ShouldSucceed_AndReactivateEquipmentAsync_ShouldRestoreEquipment_ParityTest()
    {
        var (context, service, _) = CreateContextAndService(nameof(DeleteEquipmentAsync_ShouldSucceed_AndReactivateEquipmentAsync_ShouldRestoreEquipment_ParityTest));

        var equipment = new TowingEquipment
        {
            CompanyId = 1,
            EquipmentCode = "REM-IDLE-01",
            EquipmentType = TowingEquipmentType.DryVan53,
            LicensePlate = "60-ID-6D",
            SerialNumber = "SERIE-IDLE-01",
            Status = TowingEquipmentStatus.ActiveAvailable,
            IsDeleted = false
        };
        context.TowingEquipments.Add(equipment);
        await context.SaveChangesAsync();

        // 1. Dar de baja el equipo inactivo
        var deleted = await service.DeleteEquipmentAsync(equipment.Id);
        deleted.Should().BeTrue();

        // 2. Reactivar el equipo dado de baja
        var reactivated = await service.ReactivateEquipmentAsync(equipment.Id);
        reactivated.Should().NotBeNull();
        reactivated.Status.Should().Be(TowingEquipmentStatus.ActiveAvailable);
        reactivated.IsAvailableForDispatch.Should().BeTrue();

        // 3. Confirmar que vuelve a ser visible en consultas normales
        var fetched = await service.GetEquipmentByIdAsync(equipment.Id);
        fetched.Should().NotBeNull();
        fetched!.EquipmentCode.Should().Be("REM-IDLE-01");
    }
}
