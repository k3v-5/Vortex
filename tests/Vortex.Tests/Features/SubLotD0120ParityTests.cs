using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.RouteHighway.Dtos;
using Vortex.Application.Features.RouteHighway.Validators;
using Vortex.Application.Features.SavingsAndLoans.DTOs;
using Vortex.Application.Features.TripLogistics.DTOs;
using Vortex.Application.Features.TripLogistics.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0120ParityTests
{
    private VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    private TripLogisticsService CreateTripLogisticsService(VortexDbContext context, ITenantContext tenantContext)
    {
        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<ITripLogisticsPolicy>(It.IsAny<int>()))
            .Returns(new DefaultTripLogisticsPolicy());

        return new TripLogisticsService(
            context,
            policyProvider.Object,
            tenantContext,
            new CreateTripMasterLogRequestValidator(),
            new CreateTripTrackingRecordRequestValidator(),
            new CreateCargoLashingAssignmentRequestValidator(),
            new CreateTripEmptyLegRequestValidator(),
            new CreateTripCancellationRequestValidator(),
            new CreateTripFuelConciliationRequestValidator()
        );
    }

    private RouteHighwayService CreateRouteHighwayService(VortexDbContext context, ITenantContext tenantContext)
    {
        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<IHighwaySegmentPolicy>(It.IsAny<int>()))
            .Returns(new DefaultHighwaySegmentPolicy());

        return new RouteHighwayService(
            context,
            tenantContext,
            policyProvider.Object,
            new CreateOrUpdateHighwaySegmentValidator(),
            new CreateOrUpdateGeographicLocalityValidator(),
            new RegisterMovementClassificationValidator(),
            new RegisterTrajectoryGeometryValidator(),
            new CreateHighwayRouteCheckpointValidator(),
            NullLogger<RouteHighwayService>.Instance
        );
    }

    private SavingsAndLoansService CreateSavingsService(VortexDbContext context)
    {
        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<ISavingsAndLoansPolicy>(It.IsAny<int>()))
            .Returns(new DefaultSavingsAndLoansPolicy());

        return new SavingsAndLoansService(
            context,
            policyProvider.Object,
            NullLogger<SavingsAndLoansService>.Instance
        );
    }

    private static SaveEmptyTripDispatchLogRequest BuildEmptyTripRequest(
        int? id = null,
        string tripReference = "V-9001",
        string routeName = "AGS - MTY",
        string departureDateTimeText = "10/11/2026 14:30",
        bool isCarCarrier = false,
        bool withoutRouteStretchesMode = false) =>
        new(
            id, tripReference, 10, "TR-55", 20, "Pedro Martinez", null, null,
            1, "AGS", 2, "MTY", 3, routeName, departureDateTimeText,
            250m, 520m, 1500m, 0m, isCarCarrier, withoutRouteStretchesMode, "Reposición"
        );

    [Fact]
    public async Task BitacoraVacio_RejectsInvalidDepartureDateFormat()
    {
        using var context = CreateInMemoryDbContext(nameof(BitacoraVacio_RejectsInvalidDepartureDateFormat));
        var service = CreateTripLogisticsService(context, new FakeTenantContext(1, "DespachoUser"));

        var req = BuildEmptyTripRequest(departureDateTimeText: "2026-11-10 14:00");
        var res = await service.SaveEmptyTripDispatchLogAsync(req);

        res.IsSuccess.Should().BeFalse();
        res.Error.Should().Be("Fecha de Salida Incorrecta.");
    }

    [Fact]
    public async Task BitacoraVacio_BlocksUpdateAndDocumentationWhenLiquidated()
    {
        using var context = CreateInMemoryDbContext(nameof(BitacoraVacio_BlocksUpdateAndDocumentationWhenLiquidated));
        var service = CreateTripLogisticsService(context, new FakeTenantContext(1, "DespachoUser"));

        var log = new EmptyTripDispatchLog
        {
            CompanyId = 1,
            TripReference = "V-9002",
            UnitId = 10,
            UnitEconomicNumber = "TR-55",
            PrimaryOperatorId = 20,
            PrimaryOperatorName = "Pedro Martinez",
            RouteName = "AGS - MTY",
            ScheduledDepartureUtc = DateTime.UtcNow,
            IsLiquidated = true,
            Status = "LIQUIDADA"
        };
        context.EmptyTripDispatchLogs.Add(log);
        await context.SaveChangesAsync();

        var editRes = await service.SaveEmptyTripDispatchLogAsync(BuildEmptyTripRequest(id: log.Id, tripReference: "V-9002-MOD"));
        editRes.IsSuccess.Should().BeFalse();
        editRes.Error.Should().Be("Bitacora Liquidada no se puede modificar.");

        var docRes = await service.GenerateEmptyTripDocumentationAsync(log.Id);
        docRes.IsSuccess.Should().BeFalse();
        docRes.Error.Should().Be("Bitacora Liquidada no se puede modificar.");
    }

    [Fact]
    public async Task BitacoraVacio_RequiresRouteBeforeDocsAndGeneratesInBothModes()
    {
        using var context = CreateInMemoryDbContext(nameof(BitacoraVacio_RequiresRouteBeforeDocsAndGeneratesInBothModes));
        var service = CreateTripLogisticsService(context, new FakeTenantContext(1, "OperadorTrafico"));

        var saveNoRoute = BuildEmptyTripRequest(tripReference: "V-9003", routeName: string.Empty, departureDateTimeText: "10/11/2026 08:15");
        var created = await service.SaveEmptyTripDispatchLogAsync(saveNoRoute);
        created.IsSuccess.Should().BeTrue();
        created.Value.Status.Should().Be("PENDIENTE");

        var missingRouteDoc = await service.GenerateEmptyTripDocumentationAsync(created.Value.Id, withoutRouteStretchesMode: false);
        missingRouteDoc.IsSuccess.Should().BeFalse();
        missingRouteDoc.Error.Should().Be("No Existe Ruta, Favor de Crearla.");

        var withRoute = saveNoRoute with { Id = created.Value.Id, RouteName = "TOLUCA - SILAO VACIO" };
        var updated = await service.SaveEmptyTripDispatchLogAsync(withRoute);
        updated.IsSuccess.Should().BeTrue();

        var docOk = await service.GenerateEmptyTripDocumentationAsync(updated.Value.Id, withoutRouteStretchesMode: false);
        docOk.IsSuccess.Should().BeTrue();
        docOk.Value.DocumentationGenerated.Should().BeTrue();
        docOk.Value.FuelVouchersGenerated.Should().BeTrue();
        docOk.Value.Status.Should().Be("ACTIVA");
        docOk.Value.ActualDepartureUtc.Should().NotBeNull();

        var carCarrierReq = BuildEmptyTripRequest(tripReference: "V-9004", routeName: string.Empty, isCarCarrier: true, withoutRouteStretchesMode: true);
        var carCarrierRes = await service.SaveEmptyTripDispatchLogAsync(carCarrierReq);
        carCarrierRes.IsSuccess.Should().BeTrue();
        carCarrierRes.Value.DocumentationGenerated.Should().BeTrue();
        carCarrierRes.Value.Status.Should().Be("ACTIVA");
    }

    [Fact]
    public async Task Bodegas_RequiresClaveNombreAndCountryId()
    {
        using var context = CreateInMemoryDbContext(nameof(Bodegas_RequiresClaveNombreAndCountryId));
        var service = CreateRouteHighwayService(context, new FakeTenantContext(1, "AlmacenAdmin"));

        var missingCountry = new SaveTransferWarehouseBodegaRequest(null, "BOD-MTY", "Bodega Apodaca", 0, "Patio externo");
        var resCountry = await service.SaveBodegaAsync(missingCountry);
        resCountry.IsSuccess.Should().BeFalse();
        resCountry.Error.Should().Be("Debe Capturar todos los campos requeridos");

        var missingClave = new SaveTransferWarehouseBodegaRequest(null, "", "Bodega Apodaca", 1, "Patio externo");
        var resClave = await service.SaveBodegaAsync(missingClave);
        resClave.IsSuccess.Should().BeFalse();
        resClave.Error.Should().Be("Debe Capturar todos los campos requeridos");

        var validReq = new SaveTransferWarehouseBodegaRequest(null, "BOD-MTY", "Bodega Apodaca", 1, "Zona Industrial");
        var resOk = await service.SaveBodegaAsync(validReq);
        resOk.IsSuccess.Should().BeTrue();
        resOk.Value.CountryId.Should().Be(1);
        resOk.Value.Observations.Should().Be("Zona Industrial");
    }

    [Fact]
    public async Task Bodegas_ValidatesZeroIdAndLinksOnDelete()
    {
        using var context = CreateInMemoryDbContext(nameof(Bodegas_ValidatesZeroIdAndLinksOnDelete));
        var service = CreateRouteHighwayService(context, new FakeTenantContext(1, "AlmacenAdmin"));

        var zeroDel = await service.DeleteBodegaAsync(0);
        zeroDel.IsSuccess.Should().BeFalse();
        zeroDel.Error.Should().Be("No a seleccionado un registro para eliminar");

        var saved = await service.SaveBodegaAsync(new SaveTransferWarehouseBodegaRequest(null, "BOD-QRO", "Bodega Querétaro", 1, "Parque El Marqués"));
        saved.IsSuccess.Should().BeTrue();

        var seg = new HighwaySegment
        {
            CompanyId = 1,
            SegmentCode = "TR-01",
            SegmentName = "México - Querétaro",
            OriginLocalityId = saved.Value.Id,
            DestinationLocalityId = 999
        };
        context.HighwaySegments.Add(seg);
        await context.SaveChangesAsync();

        var blockedDel = await service.DeleteBodegaAsync(saved.Value.Id);
        blockedDel.IsSuccess.Should().BeFalse();
        blockedDel.Error.Should().Be("El registro no se pudo eliminar");

        seg.IsDeleted = true;
        await context.SaveChangesAsync();

        var okDel = await service.DeleteBodegaAsync(saved.Value.Id);
        okDel.IsSuccess.Should().BeTrue();
        okDel.Value.Should().Be($"El registro {saved.Value.Id} fue Cancelado!.");
    }

    [Fact]
    public async Task CajaAhorroTrabajadores_ResolvesDefaultPeriodAndBlocksClosedEnrollment()
    {
        using var context = CreateInMemoryDbContext(nameof(CajaAhorroTrabajadores_ResolvesDefaultPeriodAndBlocksClosedEnrollment));
        var service = CreateSavingsService(context);

        var closedPeriod = new SavingsFundCycle
        {
            CompanyId = 1,
            CycleCode = "CAJA-2025",
            CycleName = "Ciclo 2025",
            StartDateUtc = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDateUtc = new DateTime(2025, 12, 31, 0, 0, 0, DateTimeKind.Utc),
            SettlementDateUtc = new DateTime(2025, 12, 15, 0, 0, 0, DateTimeKind.Utc),
            Status = "CERRADA"
        };
        var activePeriod = new SavingsFundCycle
        {
            CompanyId = 1,
            CycleCode = "CAJA-2026",
            CycleName = "Ciclo 2026",
            StartDateUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDateUtc = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc),
            SettlementDateUtc = new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc),
            Status = "ACTIVO"
        };
        context.SavingsFundCycles.AddRange(closedPeriod, activePeriod);
        await context.SaveChangesAsync();

        var defaultPeriod = await service.GetDefaultPeriodAsync(1);
        defaultPeriod.IsSuccess.Should().BeTrue();
        defaultPeriod.Value.PeriodCode.Should().Be("CAJA-2026");

        var enrollClosedReq = new EnrollWorkerSavingsRequest(
            Id: null,
            SavingsPeriodId: closedPeriod.Id,
            WorkerId: 100,
            WorkerNumber: "E-100",
            WorkerFullName: "Roberto Diaz",
            BiweeklyContributionAmount: 500m,
            WorkerSalary: 5000m,
            BeneficiaryName: "Maria Diaz",
            BeneficiaryRelationship: "CONYUGE"
        );
        var closedRes = await service.EnrollWorkerAsync(enrollClosedReq, 1, "NominaAdmin");
        closedRes.IsSuccess.Should().BeFalse();
        closedRes.Error.Should().Contain("CERRADA");
    }

    [Fact]
    public async Task CajaAhorroTrabajadores_FiltersByStatusAndDismissesActiveWorkerWithLegacyMessage()
    {
        using var context = CreateInMemoryDbContext(nameof(CajaAhorroTrabajadores_FiltersByStatusAndDismissesActiveWorkerWithLegacyMessage));
        var service = CreateSavingsService(context);

        var cycle = new SavingsFundCycle
        {
            CompanyId = 1,
            CycleCode = "CAJA-2026",
            CycleName = "Ciclo 2026",
            StartDateUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDateUtc = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc),
            SettlementDateUtc = new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc),
            Status = "ACTIVO"
        };
        context.SavingsFundCycles.Add(cycle);
        await context.SaveChangesAsync();

        var accPending = new EmployeeSavingsAccount
        {
            CompanyId = 1,
            SavingsCycleId = cycle.Id,
            EmployeeId = 201,
            AccountNumber = "201",
            EmployeeFullName = "Carlos Mendez",
            Status = "PENDIENTE"
        };
        var accAuthorized = new EmployeeSavingsAccount
        {
            CompanyId = 1,
            SavingsCycleId = cycle.Id,
            EmployeeId = 202,
            AccountNumber = "202",
            EmployeeFullName = "Laura Soto",
            Status = "AUTORIZADO",
            CurrentOutstandingLoanBalance = 1200m
        };
        context.EmployeeSavingsAccounts.AddRange(accPending, accAuthorized);
        await context.SaveChangesAsync();

        var onlyPending = await service.GetWorkerAccountsByStatusAsync(1, cycle.Id, "PENDIENTE");
        onlyPending.IsSuccess.Should().BeTrue();
        onlyPending.Value.Should().HaveCount(1);
        onlyPending.Value[0].WorkerFullName.Should().Be("Carlos Mendez");

        // Cannot dismiss worker with outstanding loan balance
        var blockedDismiss = await service.DismissWorkerFromSavingsAsync(accAuthorized.Id, 1, "NominaAdmin");
        blockedDismiss.IsSuccess.Should().BeFalse();
        blockedDismiss.Error.Should().Be("El registro no fue Eliminado! intente mas tarde o llame a soporte por favor.");

        // Can dismiss worker with zero debt in active period
        var okDismiss = await service.DismissWorkerFromSavingsAsync(accPending.Id, 1, "NominaAdmin");
        okDismiss.IsSuccess.Should().BeTrue();
        okDismiss.Value.Should().Be("El trabajador fue dado de baja de la caja de Ahorro!.");

        var reloaded = await context.EmployeeSavingsAccounts.FindAsync(accPending.Id);
        reloaded!.IsDeleted.Should().BeTrue();
        reloaded.Status.Should().Be("BAJA");
        reloaded.DeletedBy.Should().Be("NominaAdmin");
    }

    private sealed class FakeTenantContext : ITenantContext
    {
        public FakeTenantContext(int companyId, string user)
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }

        public int CurrentCompanyId { get; }
        public string CurrentUser { get; }

        public void SetTenant(int companyId, string user = "SYSTEM") { }
    }
}
