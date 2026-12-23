using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.Procurement;
using Vortex.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Features;

public class ProcurementRequisitionAndQuotationTests
{
    [Fact]
    public async Task CreateRequisition_ShouldSucceed_AndCalculateTotalsCorrectly()
    {
        var (_, service, _) = ProcurementTestEnvironment.Create(companyId: 1);

        var request = new CreatePurchaseRequisitionRequest(
            CompanyId: 1,
            RequestedByEmployeeId: 101,
            RequestedByEmployeeName: "Juan Mecánico",
            Department: "Mantenimiento Diésel",
            DestinationType: PurchaseDestinationType.Taller,
            TargetUnitNumber: "ECO-101",
            CostCenterCode: "CC-MTO-01",
            RequiredDateUtc: DateTime.UtcNow.AddDays(3),
            Justification: "Reemplazo preventivo de balatas y filtros de combustible.",
            Items: new List<CreatePurchaseRequisitionItemRequest>
            {
                new("REF-BAL-01", "Juego Balatas Traseras 16.5x7", "4707-Q", 2m, "JGO", 1500m, "Para unidad ECO-101"),
                new("REF-FIL-02", "Filtro Trampa Combustible FS19764", "FS19764", 4m, "PZA", 450m, "Cambio de servicio")
            }
        );

        var result = await service.CreateRequisitionAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Folio.Should().StartWith("REQ-");
        result.Value.Status.Should().Be(RequisitionStatus.Solicitada);
        result.Value.EstimatedSubtotal.Should().Be(4800m);
        result.Value.EstimatedTax.Should().Be(768m);
        result.Value.EstimatedTotal.Should().Be(5568m);
        result.Value.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task CreateRequisition_Company2_RequiresCostCenterOrUnit_WhenMissing_ShouldFail()
    {
        var (_, service, _) = ProcurementTestEnvironment.Create(companyId: 2);

        var request = new CreatePurchaseRequisitionRequest(
            CompanyId: 2,
            RequestedByEmployeeId: 202,
            RequestedByEmployeeName: "Almacenista Central",
            Department: "Almacén General",
            DestinationType: PurchaseDestinationType.Almacen,
            TargetUnitNumber: "",
            CostCenterCode: "",
            RequiredDateUtc: DateTime.UtcNow.AddDays(5),
            Justification: "Compra general de tornillería variada sin centro de costo.",
            Items: new List<CreatePurchaseRequisitionItemRequest>
            {
                new("TORN-01", "Tornillo Grado 8 1/2x2", "T8-122", 100m, "PZA", 15m, "Stock")
            }
        );

        var result = await service.CreateRequisitionAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("centro de costos o número de unidad");
    }

    [Fact]
    public async Task CreateRequisition_Company2_WithCostCenter_ShouldSucceed()
    {
        var (_, service, _) = ProcurementTestEnvironment.Create(companyId: 2);

        var request = new CreatePurchaseRequisitionRequest(
            CompanyId: 2,
            RequestedByEmployeeId: 202,
            RequestedByEmployeeName: "Almacenista Central",
            Department: "Almacén General",
            DestinationType: PurchaseDestinationType.Almacen,
            TargetUnitNumber: "",
            CostCenterCode: "CC-ALM-GRAL",
            RequiredDateUtc: DateTime.UtcNow.AddDays(5),
            Justification: "Compra general de tornillería con centro de costos asignado.",
            Items: new List<CreatePurchaseRequisitionItemRequest>
            {
                new("TORN-01", "Tornillo Grado 8 1/2x2", "T8-122", 100m, "PZA", 15m, "Stock")
            }
        );

        var result = await service.CreateRequisitionAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.CostCenterCode.Should().Be("CC-ALM-GRAL");
    }

    [Fact]
    public async Task CreateQuotation_ShouldSucceed_AndCalculateTotalsWithDiscount()
    {
        var (_, service, _) = ProcurementTestEnvironment.Create(companyId: 1);

        var req = await service.CreateRequisitionAsync(new CreatePurchaseRequisitionRequest(
            1, 101, "Juan Solicitante", "Taller", PurchaseDestinationType.Taller, "ECO-200", "CC-01",
            DateTime.UtcNow.AddDays(4), "Refacciones de turbo",
            new List<CreatePurchaseRequisitionItemRequest>
            {
                new("TURBO-01", "Cartucho Turbo Cummins ISX", "TUR-ISX", 1m, "PZA", 22000m, "Urgente")
            }
        ));

        var quotationReq = new CreateVendorQuotationRequest(
            CompanyId: 1,
            PurchaseRequisitionId: req.Value.Id,
            VendorId: 501,
            VendorName: "Turbos y Refacciones del Norte SA de CV",
            VendorRfc: "TRN990101AA1",
            ExpirationDateUtc: DateTime.UtcNow.AddDays(15),
            Currency: "MXN",
            ExchangeRate: 1.0m,
            CreditDays: 30,
            DeliveryDays: 2,
            PaymentTerms: "Crédito 30 días",
            Items: new List<CreateVendorQuotationItemRequest>
            {
                new(req.Value.Items[0].Id, "TURBO-01", "Cartucho Turbo Cummins ISX Original", 1m, 20000m, 5m, 16m, true)
            }
        );

        var quoteResult = await service.CreateQuotationAsync(quotationReq);

        quoteResult.IsSuccess.Should().BeTrue();
        quoteResult.Value.Folio.Should().StartWith("COT-");
        quoteResult.Value.Subtotal.Should().Be(19000m);
        quoteResult.Value.TaxAmount.Should().Be(3040m);
        quoteResult.Value.TotalAmount.Should().Be(22040m);
        quoteResult.Value.Status.Should().Be(VendorQuotationStatus.EnRevision);
    }

    [Fact]
    public async Task SelectQuotation_ShouldMarkWinner_AndRejectOtherQuotations()
    {
        var (_, service, _) = ProcurementTestEnvironment.Create(companyId: 1);

        var req = await service.CreateRequisitionAsync(new CreatePurchaseRequisitionRequest(
            1, 101, "Juan Solicitante", "Taller", PurchaseDestinationType.Almacen, "", "CC-01",
            DateTime.UtcNow.AddDays(4), "Filtros de aceite",
            new List<CreatePurchaseRequisitionItemRequest>
            {
                new("FIL-ACE-01", "Filtro de Aceite LF9009", "LF9009", 10m, "PZA", 300m, "")
            }
        ));

        var qA = await service.CreateQuotationAsync(new CreateVendorQuotationRequest(
            1, req.Value.Id, 10, "Distribuidora Diésel SA", "DDI800101AA1", DateTime.UtcNow.AddDays(10),
            "MXN", 1m, 15, 3, "Crédito 15 días",
            new List<CreateVendorQuotationItemRequest>
            {
                new(req.Value.Items[0].Id, "FIL-ACE-01", "Filtro LF9009 Fleetguard", 10m, 280m, 0m, 16m, true)
            }
        ));

        var qB = await service.CreateQuotationAsync(new CreateVendorQuotationRequest(
            1, req.Value.Id, 20, "Refacciones Rápidas SAPI", "RRA900101BB2", DateTime.UtcNow.AddDays(10),
            "MXN", 1m, 30, 1, "Crédito 30 días",
            new List<CreateVendorQuotationItemRequest>
            {
                new(req.Value.Items[0].Id, "FIL-ACE-01", "Filtro LF9009 Donaldson", 10m, 310m, 0m, 16m, true)
            }
        ));

        var selectResult = await service.SelectQuotationAsync(new SelectVendorQuotationRequest(
            qA.Value.Id, "GerenteCompras", "Mejor precio y entrega inmediata"
        ));

        selectResult.IsSuccess.Should().BeTrue();
        selectResult.Value.Status.Should().Be(VendorQuotationStatus.Seleccionada);
        selectResult.Value.SelectedByUser.Should().Be("GerenteCompras");

        var allQuotes = await service.GetQuotationsByRequisitionAsync(req.Value.Id);
        allQuotes.Value.First(q => q.Id == qB.Value.Id).Status.Should().Be(VendorQuotationStatus.Rechazada);
    }

    [Fact]
    public async Task ConvertRequisitionToOrder_ShouldGenerateProcurementOrder_AndTransitionRequisitionStatus()
    {
        var (_, service, _) = ProcurementTestEnvironment.Create(companyId: 1);

        var req = await service.CreateRequisitionAsync(new CreatePurchaseRequisitionRequest(
            1, 105, "Laura Ingeniera", "Flota", PurchaseDestinationType.Taller, "ECO-505", "CC-FLOTA",
            DateTime.UtcNow.AddDays(2), "Amortiguadores delanteros",
            new List<CreatePurchaseRequisitionItemRequest>
            {
                new("AMORT-01", "Amortiguador Gabriel Delantero", "GAB-85001", 2m, "PZA", 1800m, "Vibración")
            }
        ));

        var convertRequest = new ConvertRequisitionToOrderRequest(
            RequisitionId: req.Value.Id,
            VendorId: 88,
            VendorName: "Suspensión Pesada Mexicana",
            VendorRfc: "SPM010101ZZ9",
            VendorEmail: "ventas@suspensionpesada.mx",
            VendorPhone: "555-123-4567",
            PromisedDeliveryDateUtc: DateTime.UtcNow.AddDays(2),
            PaymentTerms: "Crédito 30 días",
            Observations: "Enviar directo a Taller Central",
            CreatedBy: "CompradorSenior"
        );

        var orderResult = await service.ConvertRequisitionToOrderAsync(convertRequest);

        orderResult.IsSuccess.Should().BeTrue();
        orderResult.Value.Folio.Should().StartWith("OC-");
        orderResult.Value.PurchaseRequisitionId.Should().Be(req.Value.Id);
        orderResult.Value.Status.Should().Be(PurchaseOrderStatus.PorAutorizar);

        var updatedReq = await service.GetRequisitionByIdAsync(req.Value.Id);
        updatedReq.Value.Status.Should().Be(RequisitionStatus.ConvertidaAOrden);
    }

    [Fact]
    public async Task FulfillRequisitionItems_Partial_ShouldSetStatusSurtidaParcial()
    {
        var (_, service, _) = ProcurementTestEnvironment.Create(companyId: 1);

        var req = await service.CreateRequisitionAsync(new CreatePurchaseRequisitionRequest(
            1, 10, "Almacenista", "Almacen", PurchaseDestinationType.Almacen, "", "CC-01",
            DateTime.UtcNow.AddDays(3), "Aceite de motor",
            new List<CreatePurchaseRequisitionItemRequest>
            {
                new("ACE-15W40", "Aceite Mobil Delvac 15W40", "MOB-15W40", 20m, "LTO", 120m, "")
            }
        ));

        var fulfillResult = await service.FulfillRequisitionItemsAsync(new FulfillRequisitionItemsRequest(
            RequisitionId: req.Value.Id,
            Items: new List<FulfillItemEntry>
            {
                new(req.Value.Items[0].Id, 10m)
            },
            WarehouseUser: "DespachadorAlmacen"
        ));

        fulfillResult.IsSuccess.Should().BeTrue();
        fulfillResult.Value.Status.Should().Be(RequisitionStatus.SurtidaParcial);
        fulfillResult.Value.Items[0].QuantityFilled.Should().Be(10m);
    }

    [Fact]
    public async Task FulfillRequisitionItems_Total_ShouldSetStatusSurtidaTotal()
    {
        var (_, service, _) = ProcurementTestEnvironment.Create(companyId: 1);

        var req = await service.CreateRequisitionAsync(new CreatePurchaseRequisitionRequest(
            1, 10, "Almacenista", "Almacen", PurchaseDestinationType.Almacen, "", "CC-01",
            DateTime.UtcNow.AddDays(3), "Aceite de motor",
            new List<CreatePurchaseRequisitionItemRequest>
            {
                new("ACE-15W40", "Aceite Mobil Delvac 15W40", "MOB-15W40", 20m, "LTO", 120m, "")
            }
        ));

        var fulfillResult = await service.FulfillRequisitionItemsAsync(new FulfillRequisitionItemsRequest(
            RequisitionId: req.Value.Id,
            Items: new List<FulfillItemEntry>
            {
                new(req.Value.Items[0].Id, 20m)
            },
            WarehouseUser: "DespachadorAlmacen"
        ));

        fulfillResult.IsSuccess.Should().BeTrue();
        fulfillResult.Value.Status.Should().Be(RequisitionStatus.SurtidaTotal);
        fulfillResult.Value.Items[0].QuantityFilled.Should().Be(20m);
    }
}
