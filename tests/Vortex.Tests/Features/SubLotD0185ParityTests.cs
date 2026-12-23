using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.ShippingOrdersSpecialized;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0185ParityTests
{
    private static VortexDbContext CreateDb(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private static ShippingOrderSpecializedService CreateService(VortexDbContext db)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        return new ShippingOrderSpecializedService(db, policyMock.Object, NullLogger<ShippingOrderSpecializedService>.Instance);
    }

    [Fact]
    public async Task AbcOrdenPedidoArrendamiento_SaveAndQuery_LeasingOrderLifecycle()
    {
        using var db = CreateDb("D0185_Leasing_SaveQuery");
        var service = CreateService(db);

        // Validation error on empty folio
        var invalidReq = new SaveFreightOrderLeasingLegacyRequest(
            OrderId: 501,
            Folio: "",
            CustomerId: 88,
            CustomerName: "LOGISTICA GLOBAL SA",
            UnitEconomicNumber: "ECO-102",
            LeasingStartDate: DateTime.UtcNow.Date,
            LeasingEndDate: DateTime.UtcNow.Date.AddMonths(6),
            DailyRate: 1500m,
            TotalAmount: 45000m,
            Currency: "MXN",
            Comments: "Contrato semestral");

        var invalidRes = await service.SaveFreightOrderLeasingLegacyAsync(1, invalidReq, "OPERADOR_TEST");
        invalidRes.IsSuccess.Should().BeFalse();
        invalidRes.Error.Should().Be("Folio de orden requerido.");

        // Valid creation
        var validReq = invalidReq with { Folio = "ARR-2026-001" };
        var createRes = await service.SaveFreightOrderLeasingLegacyAsync(1, validReq, "OPERADOR_TEST");
        createRes.IsSuccess.Should().BeTrue();
        createRes.Value!.Id.Should().BeGreaterThan(0);
        createRes.Value.Folio.Should().Be("ARR-2026-001");
        createRes.Value.DailyRate.Should().Be(1500m);
        createRes.Value.TotalAmount.Should().Be(45000m);

        // Query by ID
        var queryRes = await service.GetFreightOrderLeasingByIdLegacyAsync(1, createRes.Value.Id);
        queryRes.IsSuccess.Should().BeTrue();
        queryRes.Value!.CustomerName.Should().Be("LOGISTICA GLOBAL SA");
        queryRes.Value.UnitEconomicNumber.Should().Be("ECO-102");

        // Multi-tenant check
        var guardRes = await service.GetFreightOrderLeasingByIdLegacyAsync(2, createRes.Value.Id);
        guardRes.IsSuccess.Should().BeFalse();
        guardRes.Error.Should().Be("Orden de arrendamiento no encontrada.");
    }

    [Fact]
    public async Task AbcOrdenPedidoArrendamiento_Delete_BlocksWhenAssignedAndPermitsWhenFree()
    {
        using var db = CreateDb("D0185_Leasing_Delete");
        var service = CreateService(db);

        // Create leasing order
        var leasingReq = new SaveFreightOrderLeasingLegacyRequest(
            OrderId: 502,
            Folio: "ARR-BLOCKED-01",
            CustomerId: 90,
            CustomerName: "FLETERA DEL NORTE",
            UnitEconomicNumber: "ECO-205",
            LeasingStartDate: DateTime.UtcNow.Date,
            LeasingEndDate: DateTime.UtcNow.Date.AddMonths(3),
            DailyRate: 1200m,
            TotalAmount: 32000m,
            Currency: "MXN",
            Comments: "Unidad asignada a ruta");

        var createRes = await service.SaveFreightOrderLeasingLegacyAsync(1, leasingReq, "TEST_USER");
        createRes.IsSuccess.Should().BeTrue();

        // Attempt delete when active assignments exist -> stp_Delete_Orden_Servicio_PedidoArrendamiento parity
        var deleteBlockReq = new DeleteLeasingOrderLegacyRequest(OrderId: 502, HasActiveAssignments: true, Comments: "Baja temporal");
        var blockRes = await service.DeleteFreightOrderLeasingLegacyAsync(1, deleteBlockReq, "TEST_USER");
        blockRes.IsSuccess.Should().BeFalse();
        blockRes.Error.Should().Be("No se puede eliminar la orden de servicio porque cuenta con asignaciones activas.");

        // Attempt delete on unassigned order -> successful deletion
        var deleteFreeReq = new DeleteLeasingOrderLegacyRequest(OrderId: 502, HasActiveAssignments: false, Comments: "Cancelacion voluntaria");
        var successRes = await service.DeleteFreightOrderLeasingLegacyAsync(1, deleteFreeReq, "TEST_USER");
        successRes.IsSuccess.Should().BeTrue();
        successRes.Value!.Success.Should().BeTrue();
        successRes.Value.Message.Should().Be("Registro eliminado correctamente.");
    }

    [Fact]
    public async Task AbcOrdenPedidoB1_And_Maquinaria_ExternalMetadataAndCargoClassification()
    {
        using var db = CreateDb("D0185_B1_Maquinaria");
        var service = CreateService(db);

        // Save SAP B1 and Machinery metadata
        var req = new SaveFreightOrderExternalMetadataLegacyRequest(
            OrderId: 601,
            ExternalSystem: "SAP_B1",
            ExternalDocEntry: "10452",
            ExternalDocNum: "98214",
            AddendaType: "HapagLloyd",
            AddendaCustomerCode: "SAP-CUST-882",
            CustomField1: "FOL-EXT-2026-X1",
            CustomField2: "MAQUINARIA_PESADA - Lowboy");

        var saveRes = await service.SaveFreightOrderExternalMetadataLegacyAsync(1, req, "SAP_SYNC_USER");
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value!.OrderId.Should().Be(601);
        saveRes.Value.ExternalDocEntry.Should().Be("10452");
        saveRes.Value.AddendaType.Should().Be("HapagLloyd");
        saveRes.Value.CustomField2.Should().Contain("MAQUINARIA_PESADA");

        // Retrieve external metadata
        var getRes = await service.GetFreightOrderExternalMetadataByOrderIdLegacyAsync(1, 601);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value!.CustomField1.Should().Be("FOL-EXT-2026-X1");
        getRes.Value.ExternalSystem.Should().Be("SAP_B1");

        // Multi-tenant isolation check
        var wrongTenantRes = await service.GetFreightOrderExternalMetadataByOrderIdLegacyAsync(2, 601);
        wrongTenantRes.IsSuccess.Should().BeFalse();
        wrongTenantRes.Error.Should().Be("Metadatos externos de orden no encontrados.");
    }

    [Fact]
    public async Task AbcOrdenPedidoV2_InstructionLetterAndCarrierTariffTracking()
    {
        using var db = CreateDb("D0185_Instruction_Letter");
        var service = CreateService(db);

        var req = new SaveFreightOrderInstructionLetterLegacyRequest(
            OrderId: 701,
            Folio: "CI-2026-9901",
            HasActiveLetter: true,
            CarrierId: 44,
            CarrierName: "TRANSPORTES ESPECIALIZADOS DEL CENTRO",
            CarrierTariff: 28500.00m,
            Currency: "MXN");

        var saveRes = await service.SaveFreightOrderInstructionLetterLegacyAsync(1, req, "DISPATCHER_USER");
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value!.Folio.Should().Be("CI-2026-9901");
        saveRes.Value.CarrierTariff.Should().Be(28500.00m);
        saveRes.Value.HasActiveLetter.Should().BeTrue();

        // Retrieve and verify
        var getRes = await service.GetFreightOrderInstructionLetterByOrderIdLegacyAsync(1, 701);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value!.CarrierName.Should().Be("TRANSPORTES ESPECIALIZADOS DEL CENTRO");
        getRes.Value.Status.Should().Be("VIGENTE");

        // Multi-tenant check
        var guardRes = await service.SaveFreightOrderInstructionLetterLegacyAsync(0, req, "USER");
        guardRes.IsSuccess.Should().BeFalse();
        guardRes.Error.Should().Be("Empresa requerida.");
    }

    [Fact]
    public async Task AbcOrdenPedidoV3_SalesAmountsVisibilityMasking()
    {
        using var db = CreateDb("D0185_Sales_Visibility");
        var service = CreateService(db);

        // When user lacks PERMISO_VER_IMPORTES -> amounts are masked (null)
        var unauthReq = new SalesAmountVisibilityLegacyRequest(
            OrderId: 801,
            HasPermissionVerImportes: false);

        var unauthRes = await service.GetSalesAmountVisibilityLegacyAsync(1, unauthReq);
        unauthRes.IsSuccess.Should().BeTrue();
        unauthRes.Value!.CanViewAmounts.Should().BeFalse();
        unauthRes.Value.SalesAmount.Should().BeNull();
        unauthRes.Value.RateAmount.Should().BeNull();

        // When user has PERMISO_VER_IMPORTES -> amounts are visible verbatim
        var authReq = unauthReq with { HasPermissionVerImportes = true };
        var authRes = await service.GetSalesAmountVisibilityLegacyAsync(1, authReq);
        authRes.IsSuccess.Should().BeTrue();
        authRes.Value!.CanViewAmounts.Should().BeTrue();
        authRes.Value.SalesAmount.Should().Be(35000m);
        authRes.Value.RateAmount.Should().Be(32000m);

        // Multi-tenant guard
        var guardRes = await service.GetSalesAmountVisibilityLegacyAsync(0, authReq);
        guardRes.IsSuccess.Should().BeFalse();
        guardRes.Error.Should().Be("Empresa requerida.");
    }
}
