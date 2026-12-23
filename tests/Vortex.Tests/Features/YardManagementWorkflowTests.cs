using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Vortex.Application.Contracts;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Browsers.DTOs;
using Vortex.Application.Features.Browsers.Services;
using Vortex.Application.Features.Lookups.DTOs;
using Vortex.Application.Features.Lookups.Services;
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

public class YardManagementWorkflowTests
{
    private static (VortexDbContext Context, IYardManagementService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1)
    {
        var services = new ServiceCollection();
        var dbName = Guid.NewGuid().ToString();
        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(dbName));

        services.AddScoped<ITenantContext>(_ =>
        {
            var tc = new TenantContext();
            tc.SetTenant(companyId);
            return tc;
        });

        services.AddTransient<DefaultYardAndGatePolicy>();
        services.AddTransient<StrictProfileYardAndGatePolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        services.AddScoped<IValidator<CreateYardLocationRequest>, Vortex.Application.Validators.CreateYardLocationValidator>();
        services.AddScoped<IValidator<RegisterGateEventRequest>, Vortex.Application.Validators.RegisterGateEventValidator>();
        services.AddScoped<IValidator<CreatePhysicalInspectionRequest>, Vortex.Application.Validators.CreatePhysicalInspectionValidator>();
        services.AddScoped<IValidator<CreateCtpatInspectionRequest>, Vortex.Application.Validators.CreateCtpatInspectionValidator>();
        services.AddScoped<IValidator<CreateYardMovementRequest>, Vortex.Application.Validators.CreateYardMovementValidator>();

        services.AddScoped<IYardManagementService, YardAndGateManagementService>();

        var provider = services.BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IYardManagementService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }

    [Fact]
    public async Task CreateYardAsync_ShouldPersistYard()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var request = new CreateYardLocationRequest(
            CompanyId: 1,
            Code: "PAT-TEST-01",
            Name: "Patio Prueba Nuevo Laredo",
            Address: "Av. Industria 100",
            City: "Nuevo Laredo",
            State: "Tamaulipas",
            YardType: "OPERATIVO_TRANSFRONTERIZO",
            TotalCapacitySlots: 50,
            ContactName: "Ing. Roberto Garza",
            Phone: "867-100-2000"
        );

        var result = await service.CreateYardAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Code.Should().Be("PAT-TEST-01");
        result.Value.TotalCapacitySlots.Should().Be(50);

        var dbYard = await context.YardLocations.FirstOrDefaultAsync(y => y.Id == result.Value.Id);
        dbYard.Should().NotBeNull();
        dbYard!.City.Should().Be("Nuevo Laredo");
    }

    [Fact]
    public async Task RegisterGateEventAsync_GateIn_ShouldUpdateYardOccupancyAndSaveEvent()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var yardResult = await service.CreateYardAsync(new CreateYardLocationRequest(
            CompanyId: 1, Code: "PAT-GDL", Name: "Patio GDL", Address: "Periférico Sur 200", City: "Guadalajara", State: "Jalisco",
            YardType: "OPERATIVO", TotalCapacitySlots: 20, ContactName: "Admin", Phone: "33-1111-2222"));

        var request = new RegisterGateEventRequest(
            CompanyId: 1,
            YardLocationId: yardResult.Value!.Id,
            EventType: "GATE_IN",
            TractorCode: "TR-101",
            TractorPlate: "78-AB-9C",
            Trailer1Code: "R-501",
            Trailer2Code: null,
            DollyCode: null,
            DriverName: "Juan Pérez",
            DriverLicense: "LIC-12345",
            CarrierCompany: "Autotransportes Vortex",
            Odometer: 150000m,
            FuelLevel: "LLENO",
            CargoStatus: "CARGADO",
            SealNumber1: "SEAL-998877",
            SealNumber2: null,
            Purpose: "DESPACHO_RUTA",
            Remarks: "Ingreso sin novedad",
            GuardUserName: "Vigilante Carlos"
        );

        var result = await service.CreateGateEventAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Folio.Should().StartWith("GT-IN-");

        var updatedYard = await context.YardLocations.FindAsync(yardResult.Value.Id);
        updatedYard.Should().NotBeNull();
        updatedYard!.OccupiedSlots.Should().Be(1);
        updatedYard.AvailableSlots.Should().Be(19);
    }

    [Fact]
    public async Task PerformNom068InspectionAsync_ShouldPersistItemsAndEvaluateStatus()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var yardResult = await service.CreateYardAsync(new CreateYardLocationRequest(
            CompanyId: 1, Code: "PAT-MTY", Name: "Patio Monterrey", Address: "Carretera a Laredo Km 20", City: "Monterrey", State: "NL",
            YardType: "OPERATIVO", TotalCapacitySlots: 30, ContactName: "Jefe Taller", Phone: "81-1234-5678"));

        var items = new List<PhysicalInspectionItemInput>
        {
            new("SISTEMA_FRENOS", "Balatas y tambores", true, true, "12 mm", "NINGUNO", null),
            new("NEUMATICOS", "Profundidad de dibujo piso (mm)", true, true, "8 mm", "NINGUNO", null),
            new("SISTEMA_LUCES", "Faros de reversa y cuartos", false, true, "OK", "NINGUNO", null)
        };

        var request = new CreatePhysicalInspectionRequest(
            CompanyId: 1,
            YardLocationId: yardResult.Value!.Id,
            TractorCode: "TR-101",
            TrailerCode: "R-501",
            DriverName: "Juan Pérez",
            InspectorName: "Mecánico Certificado SCT",
            Odometer: 150000m,
            Remarks: "Unidad aprobada",
            Items: items
        );

        var result = await service.CreatePhysicalInspectionAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.ResultStatus.Should().Be("APROBADO");
        result.Value.PassedNom068.Should().BeTrue();
        result.Value.TotalPointsInspected.Should().Be(3);

        var dbInspection = await context.PhysicalInspectionRecords.Include(r => r.Items).FirstOrDefaultAsync(r => r.Id == result.Value.Id);
        dbInspection.Should().NotBeNull();
        dbInspection!.Items.Count.Should().Be(3);
    }

    [Fact]
    public async Task PerformCtpatInspectionAsync_ShouldPersist17PointsAndDetectTampering()
    {
        var (context, service, _) = CreateTestEnvironment(2);

        var yardResult = await service.CreateYardAsync(new CreateYardLocationRequest(
            CompanyId: 2, Code: "PAT-NLD2", Name: "Patio FAST NLD", Address: "Puente III Km 5", City: "Nuevo Laredo", State: "Tamaulipas",
            YardType: "TRANSFRONTERIZO", TotalCapacitySlots: 40, ContactName: "Seguridad FAST", Phone: "867-999-8888"));

        var points = Enumerable.Range(1, 17).Select(i => new CtpatInspectionPointInput(
            PointNumber: i,
            SectionName: "CONTENEDOR_REMOLQUE",
            InspectionCriteria: $"Punto 17 - Criterio {i}",
            IsCompliant: i != 5,
            AnomalyDescription: i == 5 ? "Pared frontal con remaches nuevos y soldadura fresca" : null,
            PhotoEvidenceUrl: i == 5 ? "https://storage.vortex.com/evidence/point5.jpg" : null
        )).ToList();

        var request = new CreateCtpatInspectionRequest(
            CompanyId: 2,
            YardLocationId: yardResult.Value!.Id,
            TractorCode: "TR-303",
            TrailerOrContainerCode: "R-900",
            ContainerType: "DRY_VAN_53",
            SealNumberIso17712: "ISO17712-TEST-001",
            VvttMethodVerified: true,
            DriverName: "Homero Simpson",
            DriverB1FastCard: "FAST-12345",
            InspectorName: "Auditor Seguridad Seguridad",
            DestinationCity: "Laredo, TX",
            Points: points
        );

        var result = await service.CreateCtpatInspectionAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Status.Should().Be("RECHAZADA_RIESGO_CRITICO");
        result.Value.HasAnomaliesOrTampering.Should().BeTrue();
        result.Value.SecurityAlertDispatched.Should().BeTrue();
    }

    [Fact]
    public async Task YardMovementLifecycle_RequestStartComplete_ShouldTransitionSmoothly()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var yardResult = await service.CreateYardAsync(new CreateYardLocationRequest(
            CompanyId: 1, Code: "PAT-RAMPAS", Name: "Patio Con Rampas", Address: "Parque Industrial Silao", City: "Silao", State: "Guanajuato",
            YardType: "OPERATIVO", TotalCapacitySlots: 25, ContactName: "Coordinador", Phone: "472-111-2222"));

        var createReq = new CreateYardMovementRequest(
            CompanyId: 1,
            YardLocationId: yardResult.Value!.Id,
            TrailerOrContainerCode: "R-777",
            OriginSpot: "CAJON-01",
            DestinationSpot: "RAMPA-01",
            HostlerUnitCode: "HOSTLER-01",
            HostlerDriverName: "Operador Shunter",
            MovementType: "A_RAMPA_CARGA",
            Priority: "ALTA",
            Notes: "Movimiento a carga urgente."
        );

        var reqResult = await service.CreateYardMovementAsync(createReq);
        reqResult.IsSuccess.Should().BeTrue();
        reqResult.Value!.Status.Should().Be("PROGRAMADO");

        var startResult = await service.UpdateYardMovementStatusAsync(reqResult.Value.Id, "EN_CURSO");
        startResult.IsSuccess.Should().BeTrue();
        startResult.Value!.Status.Should().Be("EN_CURSO");
        startResult.Value.StartedAtUtc.Should().NotBeNull();

        var completeResult = await service.UpdateYardMovementStatusAsync(reqResult.Value.Id, "COMPLETADO");
        completeResult.IsSuccess.Should().BeTrue();
        completeResult.Value!.Status.Should().Be("COMPLETADO");
        completeResult.Value.CompletedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task GetDashboardSummaryAsync_ShouldComputeMetricsCorrectly()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var yard = new YardLocation
        {
            Id = 1,
            CompanyId = 1,
            Code = "PAT-DASH",
            Name = "Patio Métricas",
            City = "Toluca",
            State = "EdoMex",
            TotalCapacitySlots = 20,
            OccupiedSlots = 5,
            AvailableSlots = 15,
            IsActive = true
        };
        context.YardLocations.Add(yard);

        var movement = new YardMovement
        {
            Id = 1,
            CompanyId = 1,
            YardLocationId = 1,
            Folio = "MOV-001",
            TrailerOrContainerCode = "R-100",
            OriginSpot = "A-1",
            DestinationSpot = "RAMPA-1",
            MovementType = "A_RAMPA_CARGA",
            Status = "EN_CURSO"
        };
        context.YardMovements.Add(movement);

        await context.SaveChangesAsync();

        var summaryResult = await service.GetDashboardSummaryAsync(companyId: 1);

        summaryResult.IsSuccess.Should().BeTrue();
        var summary = summaryResult.Value!;
        summary.TotalYards.Should().Be(1);
        summary.TotalCapacitySlots.Should().Be(20);
        summary.TotalOccupiedSlots.Should().Be(5);
        summary.AvailableSlots.Should().Be(15);
        summary.PendingYardMovements.Should().Be(1);
    }

    [Fact]
    public void DynamicLookups_And_Browsers_Are_Registered_For_Phase19()
    {
        var mockSql = new Mock<ISqlProcedureExecutor>();

        var lookupService = new DynamicLookupService(mockSql.Object);
        var lookupKeys = lookupService.GetAvailableLookupKeys();

        lookupKeys.Should().Contain("patios-logisticos-activos");
        lookupKeys.Should().Contain("cajones-patio-disponibles");
        lookupKeys.Should().Contain("operadores-patio-hostler");

        var browserService = new DynamicBrowserService(mockSql.Object);
        var browserKeys = browserService.GetAvailableBrowserKeys();

        browserKeys.Should().Contain("control-puertas-gate");
        browserKeys.Should().Contain("inspecciones-fisicomecanicas-nom068");
        browserKeys.Should().Contain("inspecciones-seguridad-ctpat");
        browserKeys.Should().Contain("movimientos-internos-patio");
    }

    [Fact]
    public async Task DynamicBrowsers_Metadata_ShouldBeConfiguredCorrectly()
    {
        var mockSql = new Mock<ISqlProcedureExecutor>();
        var browserService = new DynamicBrowserService(mockSql.Object);

        var gateMeta = await browserService.GetMetadataAsync("control-puertas-gate");
        gateMeta.IsSuccess.Should().BeTrue();
        gateMeta.Value!.Title.Should().Contain("Puertas");

        var nomMeta = await browserService.GetMetadataAsync("inspecciones-fisicomecanicas-nom068");
        nomMeta.IsSuccess.Should().BeTrue();
        nomMeta.Value!.Title.Should().Contain("Físico-Mecánica");

        var ctpatMeta = await browserService.GetMetadataAsync("inspecciones-seguridad-ctpat");
        ctpatMeta.IsSuccess.Should().BeTrue();
        ctpatMeta.Value!.Title.Should().Contain("Seguridad");

        var moveMeta = await browserService.GetMetadataAsync("movimientos-internos-patio");
        moveMeta.IsSuccess.Should().BeTrue();
        moveMeta.Value!.Title.Should().Contain("Movimientos");
    }
}
