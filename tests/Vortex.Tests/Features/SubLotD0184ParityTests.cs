using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.ShippingOrdersSpecialized;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0184ParityTests
{
    private static VortexDbContext CreateDb(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private static WorkshopService CreateWorkshopService(VortexDbContext db)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);
        tenantMock.Setup(t => t.CurrentUser).Returns("TEST_USER");

        return new WorkshopService(
            db,
            policyMock.Object,
            tenantMock.Object,
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
            Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
            Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>());
    }

    [Fact]
    public async Task AbcOrdenMtto_ValidatesPreviousOdometerMileage_AndEnforcesLegacyRule()
    {
        using var db = CreateDb("D0184_Mtto_Odometer");
        var service = CreateWorkshopService(db);

        // When rule is active and current KM is lower than previous KM -> legacy error
        var invalidReq = new ValidateOdometerKmRequest(CurrentKm: 145000m, PreviousKm: 150000m, IsRuleActive: true);
        var invalidRes = await service.ValidatePreviousMaintenanceOdometerKmLegacyAsync(1, invalidReq);
        invalidRes.IsSuccess.Should().BeFalse();
        invalidRes.Error.Should().Be("El Kilometraje actual no puede ser menor al anterior.");

        // When current KM is higher or equal -> success
        var validReq = new ValidateOdometerKmRequest(CurrentKm: 152000m, PreviousKm: 150000m, IsRuleActive: true);
        var validRes = await service.ValidatePreviousMaintenanceOdometerKmLegacyAsync(1, validReq);
        validRes.IsSuccess.Should().BeTrue();
        validRes.Value.Should().BeTrue();

        // Multi-tenant guard
        var guardRes = await service.ValidatePreviousMaintenanceOdometerKmLegacyAsync(0, validReq);
        guardRes.IsSuccess.Should().BeFalse();
        guardRes.Error.Should().Be("Empresa requerida.");
    }

    [Fact]
    public async Task AbcOrdenMtto_ReopenWorkflow_EnforcesStatusAndDualPermissions()
    {
        using var db = CreateDb("D0184_Mtto_Reopen");
        var service = CreateWorkshopService(db);

        // Create initial work order
        var workOrder = new WorkOrder(
            1, "OT-2026-0001", "CORRECTIVO", 101, "T-101", 10, "TALLER MATRIZ",
            120000, "Falla en alternador", "Urgente", "TEST_USER");
        workOrder.UpdateStatus("CERRADA", "TEST_USER");
        db.WorkOrders.Add(workOrder);
        await db.SaveChangesAsync();

        // Attempt reopen when order is already ABIERTA
        var alreadyOpenReq = new ReopenMaintenanceOrderRequest(workOrder.Id, "ABIERTA", true, true);
        var alreadyOpenRes = await service.ReopenMaintenanceOrderLegacyAsync(1, alreadyOpenReq, "TEST_USER");
        alreadyOpenRes.IsSuccess.Should().BeFalse();
        alreadyOpenRes.Error.Should().Be("La orden de mantenimiento ya se encuentra abierta.");

        // Attempt reopen when company policy or user permission is missing
        var noPermReq = new ReopenMaintenanceOrderRequest(workOrder.Id, "CERRADA", PuedeReabrirOrden: false, PermisoUsuario: true);
        var noPermRes = await service.ReopenMaintenanceOrderLegacyAsync(1, noPermReq, "TEST_USER");
        noPermRes.IsSuccess.Should().BeFalse();
        noPermRes.Error.Should().Be("No se pudo reabrir la orden de mantenimiento. Intente de nuevo mas tarte o contacte a soporte, por favor.");

        // Successful reopen with dual permissions
        var authorizedReq = new ReopenMaintenanceOrderRequest(workOrder.Id, "CERRADA", PuedeReabrirOrden: true, PermisoUsuario: true);
        var successRes = await service.ReopenMaintenanceOrderLegacyAsync(1, authorizedReq, "JEFE_TALLER");
        successRes.IsSuccess.Should().BeTrue();
        successRes.Value.Should().Be("Orden de mantenimiento reabierta exitosamente.");

        // Verify status in DB updated to ABIERTA
        var reloaded = await db.WorkOrders.FindAsync(workOrder.Id);
        reloaded!.Status.Should().Be("ABIERTA");
        reloaded.UpdatedBy.Should().Be("JEFE_TALLER");
    }

    [Fact]
    public async Task AbcOrdenMttoBase_PersistsOrderHeaderCostsAndComments()
    {
        using var db = CreateDb("D0184_MttoBase");
        var service = CreateWorkshopService(db);

        var saveReq = new SaveBaseMaintenanceOrderLegacyRequest(
            OrderType: "PREVENTIVO_BASE",
            OrderDate: new DateTime(2026, 11, 10, 8, 30, 0, DateTimeKind.Utc),
            IsExternalMaintenance: false,
            SupplierId: 50,
            QuotedAmount: 18500m,
            BankAccountId: 3,
            PromisedDate: new DateTime(2026, 11, 12, 18, 0, 0, DateTimeKind.Utc),
            Comments: "Mantenimiento preventivo de 50,000 km en base matriz",
            MaintenanceCost: 18500m,
            LaborCost: 4500m,
            SparePartsCost: 11000m,
            TiresCost: 3000m,
            MaintenanceCatalogId: 105);

        var saveRes = await service.SaveBaseMaintenanceOrderLegacyAsync(1, saveReq, "ADMIN_TALLER");
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value!.Id.Should().BeGreaterThan(0);
        saveRes.Value.OrderType.Should().Be("PREVENTIVO_BASE");
        saveRes.Value.QuotedAmount.Should().Be(18500m);
        saveRes.Value.LaborCost.Should().Be(4500m);

        var getRes = await service.GetBaseMaintenanceOrderByIdLegacyAsync(1, saveRes.Value.Id);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value!.Comments.Should().Contain("Mantenimiento preventivo");
        getRes.Value.SparePartsCost.Should().Be(11000m);
        getRes.Value.TiresCost.Should().Be(3000m);
    }

    [Fact]
    public async Task AbcOrdenMttoCitaTaller_ConvertsAppointmentToOrderAndPersistsMetrics()
    {
        using var db = CreateDb("D0184_MttoCitaTaller");
        var service = CreateWorkshopService(db);

        var linkReq = new CreateOrderFromAppointmentLegacyRequest(
            AppointmentId: 42,
            UnitId: 88,
            WorkshopId: 5,
            OperatorId: 12,
            OrderType: "PROGRAMADA_CITA",
            InitialKm: 210000m,
            FinalKm: 215000m,
            KmDifference: 5000m,
            OrderDate: DateTime.UtcNow,
            DeliveryDate: DateTime.UtcNow.AddDays(1),
            Efficiency: 2.85m,
            MaxSpeed: 95m,
            IsExternalMaintenance: false,
            SupplierId: 0,
            BankAccountId: 0,
            QuotedAmount: 12000m,
            MaintenanceCost: 12000m,
            LaborCost: 3500m,
            PartsCost: 8500m,
            TiresCost: 0m,
            Comments: "Cita programada para cambio de aceite y filtros");

        var createRes = await service.CreateMaintenanceOrderFromAppointmentLegacyAsync(1, linkReq, "OPERADOR_CITA");
        createRes.IsSuccess.Should().BeTrue();
        createRes.Value!.Id.Should().BeGreaterThan(0);
        createRes.Value.AppointmentId.Should().Be(42);
        createRes.Value.UnitId.Should().Be(88);
        createRes.Value.KmDifference.Should().Be(5000m);

        var queryRes = await service.GetAppointmentWorkOrderLinkByIdLegacyAsync(1, createRes.Value.Id);
        queryRes.IsSuccess.Should().BeTrue();
        queryRes.Value!.Efficiency.Should().Be(2.85m);
        queryRes.Value.MaxSpeed.Should().Be(95m);
    }

    [Fact]
    public async Task AbcOrdenPedido_EnforcesDelinquencyAndBookingReferenceIntegrity()
    {
        using var db = CreateDb("D0184_OrdenPedido");
        var policyMock = new Mock<ITenantPolicyProvider>();
        var service = new ShippingOrderSpecializedService(db, policyMock.Object, NullLogger<ShippingOrderSpecializedService>.Instance);

        // 1. Delinquent Client Rule (stp_Validarsies_Moroso) -> Halts creation
        var morosoReq = new ValidateShippingOrderCreationLegacyRequest(
            CustomerId: 501,
            CustomerName: "CLIENTE MOROSO SA",
            BookingReference: "BK-2026-001",
            IsMoroso: true,
            RefBookingObligatoria: false,
            NoDuplicarRefBooking: false,
            ValidaBookingRepetidoPedidoRuleActive: false,
            BookingAlreadyExists: false,
            UnitExists: true,
            LocalidadCoincideConConvenio: true);

        var morosoRes = await service.ValidateShippingOrderCreationLegacyAsync(1, morosoReq, "AGENTE_VENTAS");
        morosoRes.IsSuccess.Should().BeFalse();
        morosoRes.Error.Should().Be("No se puede generar un pedido porque el cliente que estás seleccionando está marcado como cliente Moroso.");

        // 2. Mandatory Booking Reference Rule (RefBookingObligatoria)
        var missingBookingReq = morosoReq with { IsMoroso = false, RefBookingObligatoria = true, BookingReference = "" };
        var missingBookingRes = await service.ValidateShippingOrderCreationLegacyAsync(1, missingBookingReq, "AGENTE_VENTAS");
        missingBookingRes.IsSuccess.Should().BeFalse();
        missingBookingRes.Error.Should().Be("La referencia booking es obligatoria para este cliente.");

        // 3. Duplicate Booking Reference Rule (stp_OrdenServicio_Valida_Existe_ReferenciaBoking_v1)
        var dupBookingReq = morosoReq with
        {
            IsMoroso = false,
            BookingReference = "BK-EXISTING-999",
            NoDuplicarRefBooking = true,
            BookingAlreadyExists = true
        };
        var dupBookingRes = await service.ValidateShippingOrderCreationLegacyAsync(1, dupBookingReq, "AGENTE_VENTAS");
        dupBookingRes.IsSuccess.Should().BeFalse();
        dupBookingRes.Error.Should().Be("Ya existe un pedido con la referencia booking: BK-EXISTING-999.");

        // 4. Valid Request passes
        var validReq = morosoReq with
        {
            IsMoroso = false,
            BookingReference = "BK-NEW-2026",
            NoDuplicarRefBooking = true,
            BookingAlreadyExists = false,
            UnitExists = true,
            LocalidadCoincideConConvenio = true
        };
        var validRes = await service.ValidateShippingOrderCreationLegacyAsync(1, validReq, "AGENTE_VENTAS");
        validRes.IsSuccess.Should().BeTrue();
        validRes.Value!.IsApproved.Should().BeTrue();
        validRes.Value.Message.Should().Be("Pedido validado exitosamente para su creación.");

        // 5. Query validation status
        var statusRes = await service.GetShippingOrderValidationStatusLegacyAsync(1, 501);
        statusRes.IsSuccess.Should().BeTrue();
        statusRes.Value!.IsApproved.Should().BeTrue();
    }
}
