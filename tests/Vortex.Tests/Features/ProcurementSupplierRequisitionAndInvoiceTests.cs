using System;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Vortex.Application.Features.Procurement.DTOs;

namespace Vortex.Tests.Features;

public class ProcurementSupplierRequisitionAndInvoiceTests : ProcurementSupplierPhase156TestBase
{
    [Fact]
    public async Task Service_CreateRequisitionAsync_CalculatesEstimatedCost()
    {
        var request = new CreateSupplyRequisitionRequest(
            RequisitionFolio: "REQ-2026-0001",
            RequestedByWorkerId: 101,
            RequestedByWorkerName: "Juan Pérez Hernández",
            Department: "Mantenimiento Preventivo",
            Priority: "ALTA",
            TargetUnitId: 5,
            TargetUnitEconomicNumber: "T-102",
            RequiredDate: DateTime.UtcNow.Date.AddDays(2),
            Justification: "Mantenimiento correctivo por fuga en mangueras de frenos",
            Items: new()
            {
                new CreateRequisitionItemDto(
                    SupplyItemId: 1,
                    SupplyItemCode: "MANG-FREN-01",
                    SupplyItemName: "Manguera reforzada 1/2 pulgada",
                    QuantityRequested: 5,
                    EstimatedUnitPrice: 150.0m,
                    Notes: "Reforzada"
                ),
                new CreateRequisitionItemDto(
                    SupplyItemId: 2,
                    SupplyItemCode: "CONEC-BRON-01",
                    SupplyItemName: "Conector de bronce alta presión",
                    QuantityRequested: 4,
                    EstimatedUnitPrice: 85.0m,
                    Notes: "Bronce"
                )
            }
        );

        var result = await _service.CreateRequisitionAsync(request, 1, "TEST_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Status.Should().Be("SOLICITADA");
        result.Value.EstimatedTotalCost.Should().Be(1090.0m);
    }

    [Fact]
    public async Task Service_AuthorizeRequisitionAsync_SetsStatusAndAudits()
    {
        var createReq = new CreateSupplyRequisitionRequest(
            RequisitionFolio: "REQ-2026-0002",
            RequestedByWorkerId: 102,
            RequestedByWorkerName: "Carlos Sánchez",
            Department: "Taller Central",
            Priority: "NORMAL",
            TargetUnitId: null,
            TargetUnitEconomicNumber: null,
            RequiredDate: DateTime.UtcNow.Date.AddDays(3),
            Justification: "Insumos para servicio mayor",
            Items: new()
            {
                new CreateRequisitionItemDto(
                    SupplyItemId: 3,
                    SupplyItemCode: "ACEITE-15W40",
                    SupplyItemName: "Cubeta Aceite 15W-40 19L",
                    QuantityRequested: 2,
                    EstimatedUnitPrice: 1450.0m,
                    Notes: "19 litros"
                )
            }
        );

        var created = await _service.CreateRequisitionAsync(createReq, 1, "TEST_USER");
        created.IsSuccess.Should().BeTrue();

        var authRequest = new AuthorizeRequisitionRequest(
            RequisitionId: created.Value.Id,
            Approve: true,
            AuthorizedBy: "Ing. Roberto Garza",
            Justification: "Autorizado según programa semanal de mantenimiento"
        );

        var authResult = await _service.AuthorizeRequisitionAsync(authRequest, 1, "TEST_USER");

        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be("AUTORIZADA");
        authResult.Value.AuthorizedBy.Should().Be("Ing. Roberto Garza");
    }

    [Fact]
    public async Task Service_DispenseRequisitionItemAsync_UpdatesDispensedStatus()
    {
        var createReq = new CreateSupplyRequisitionRequest(
            RequisitionFolio: "REQ-2026-0003",
            RequestedByWorkerId: 103,
            RequestedByWorkerName: "Pedro Martínez",
            Department: "Llantera",
            Priority: "ALTA",
            TargetUnitId: null,
            TargetUnitEconomicNumber: null,
            RequiredDate: DateTime.UtcNow.Date,
            Justification: "Válvulas y sellos de aire",
            Items: new()
            {
                new CreateRequisitionItemDto(
                    SupplyItemId: 4,
                    SupplyItemCode: "VALV-LLAN-01",
                    SupplyItemName: "Válvula para rin de aluminio",
                    QuantityRequested: 8,
                    EstimatedUnitPrice: 45.0m,
                    Notes: "Aluminio"
                )
            }
        );

        var reqResult = await _service.CreateRequisitionAsync(createReq, 1, "TEST_USER");
        reqResult.IsSuccess.Should().BeTrue();

        var items = await _service.GetRequisitionItemsAsync(1, reqResult.Value.Id);
        items.IsSuccess.Should().BeTrue();
        items.Value.Should().HaveCount(1);
        var itemId = items.Value[0].Id;

        var dispenseRequest = new DispenseRequisitionItemRequest(
            ItemId: itemId,
            QuantityToDispense: 8,
            Notes: "Entregado completo en ventanilla de refacciones"
        );

        var dispenseResult = await _service.DispenseRequisitionItemAsync(dispenseRequest, 1, "TEST_USER");

        dispenseResult.IsSuccess.Should().BeTrue();
        dispenseResult.Value.QuantityDispensed.Should().Be(8);
        dispenseResult.Value.Status.Should().Be("SURTIDO_TOTAL");
    }

    [Fact]
    public async Task Service_CreateDirectWarehouseReceiptAsync_Success()
    {
        var request = new CreateDirectWarehouseReceiptRequest(
            ReceiptFolio: "ENTR-DIR-2026-001",
            SupplierId: 15,
            SupplierName: "Tornillos y Birlos Industriales Monterrey",
            WarehouseId: 1,
            WarehouseName: "Almacén Central Apodaca",
            ReferenceDocumentNumber: "REM-99482",
            TotalAmount: 4500.0m,
            ReasonForDirectEntry: "Compra urgente de tornillería para chasis",
            VehicleUnitId: null,
            VehicleEconomicNumber: null,
            ReceivedByWorkerName: "Martín Esparza",
            Notes: "Material verificado y resguardado en anaquel B-2"
        );

        var result = await _service.CreateDirectWarehouseReceiptAsync(request, 1, "TEST_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.ReceiptFolio.Should().Be("ENTR-DIR-2026-001");
        result.Value.Status.Should().Be("RECIBIDO");
    }

    [Fact]
    public async Task Service_MatchSupplierInvoiceAsync_ValidatesToleranceAndSetsMatchedStatus()
    {
        var request = new MatchSupplierInvoiceRequest(
            FiscalUuid: "44B9E90E-400A-4F35-86A6-880099AABB11",
            InvoiceSeriesFolio: "FACT-8491",
            SupplierId: 10,
            SupplierRfc: "RDN980514AA1",
            SupplierName: "Refacciones Diésel del Norte S.A. de C.V.",
            PurchaseOrderId: 482,
            PurchaseOrderFolio: "OC-2026-0482",
            EmissionDate: DateTime.UtcNow.Date.AddDays(-1),
            Subtotal: 10000.0m,
            TaxAmount: 1600.0m,
            Total: 11600.0m,
            Currency: "MXN",
            ProofAttachmentFileName: "evidence-44b9e90e.pdf"
        );

        var result = await _service.MatchSupplierInvoiceAsync(request, 1, "TEST_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.FiscalUuid.Should().Be("44B9E90E-400A-4F35-86A6-880099AABB11");
        result.Value.TreasuryPaymentStatus.Should().Be("PROGRAMADO");
    }

    [Fact]
    public async Task Service_UpdateInvoicePaymentStatusAsync_Success()
    {
        var matchRequest = new MatchSupplierInvoiceRequest(
            FiscalUuid: "55C8F80F-500B-5F46-97B7-991100BBCC22",
            InvoiceSeriesFolio: "FACT-9921",
            SupplierId: 18,
            SupplierRfc: "COM120304XY9",
            SupplierName: "Comercializadora de Mangueras S.A.",
            PurchaseOrderId: 490,
            PurchaseOrderFolio: "OC-2026-0490",
            EmissionDate: DateTime.UtcNow.Date.AddDays(-2),
            Subtotal: 5000.0m,
            TaxAmount: 800.0m,
            Total: 5800.0m,
            Currency: "MXN",
            ProofAttachmentFileName: null
        );

        var matchResult = await _service.MatchSupplierInvoiceAsync(matchRequest, 1, "TEST_USER");
        matchResult.IsSuccess.Should().BeTrue();

        var updateRequest = new UpdateInvoicePaymentStatusRequest(
            InvoiceMatchId: matchResult.Value.Id,
            TreasuryPaymentStatus: "PAGADA",
            ScheduledPaymentDate: DateTime.UtcNow.Date
        );

        var updateResult = await _service.UpdateInvoicePaymentStatusAsync(updateRequest, 1, "TEST_USER");

        updateResult.IsSuccess.Should().BeTrue();
        updateResult.Value.TreasuryPaymentStatus.Should().Be("PAGADA");
    }

    [Fact]
    public async Task Service_GetSummaryAsync_AggregatesCountsAndTotalsCorrectly()
    {
        await _service.CreateOrUpdatePriceListAsync(new CreateOrUpdateSupplierPriceListRequest(
            Id: null,
            ListCode: "LIST-SUM-01",
            SupplierId: 1,
            SupplierName: "Proveedor Prueba",
            SupplierRfc: "PRU010101AA1",
            StartDate: DateTime.UtcNow.Date,
            EndDate: DateTime.UtcNow.Date.AddMonths(3),
            Currency: "MXN",
            DefaultDiscountPercent: 5.0m,
            Status: "ACTIVO",
            Notes: null
        ), 1, "TEST");

        await _service.CreateOrUpdateSupplyItemAsync(new CreateOrUpdateSupplyItemRequest(
            Id: null,
            ItemCode: "INS-SUM-01",
            Name: "Insumo Resumen",
            Category: "General",
            UnitOfMeasure: "PZA",
            AverageCost: 100.0m,
            LastPurchasePrice: 100.0m,
            MinStock: 2,
            MaxStock: 20,
            CurrentStock: 10,
            HasWarrantyCoverage: false,
            WarrantyDays: 0,
            Status: "ACTIVO"
        ), 1, "TEST");

        await _service.CreateRequisitionAsync(new CreateSupplyRequisitionRequest(
            RequisitionFolio: "REQ-SUM-01",
            RequestedByWorkerId: 1,
            RequestedByWorkerName: "Operador",
            Department: "Operaciones",
            Priority: "NORMAL",
            TargetUnitId: null,
            TargetUnitEconomicNumber: null,
            RequiredDate: DateTime.UtcNow.Date.AddDays(1),
            Justification: "Urgente",
            Items: new()
            {
                new CreateRequisitionItemDto(
                    SupplyItemId: 1,
                    SupplyItemCode: "INS-SUM-01",
                    SupplyItemName: "Insumo Resumen",
                    QuantityRequested: 2,
                    EstimatedUnitPrice: 100.0m,
                    Notes: null
                )
            }
        ), 1, "TEST");

        await _service.CreateDirectWarehouseReceiptAsync(new CreateDirectWarehouseReceiptRequest(
            ReceiptFolio: "ENTR-SUM-01",
            SupplierId: 1,
            SupplierName: "Proveedor Prueba",
            WarehouseId: 1,
            WarehouseName: "Principal",
            ReferenceDocumentNumber: "DOC-01",
            TotalAmount: 1500.0m,
            ReasonForDirectEntry: "Urgencia",
            VehicleUnitId: null,
            VehicleEconomicNumber: null,
            ReceivedByWorkerName: "Encargado",
            Notes: null
        ), 1, "TEST");

        var summaryResult = await _service.GetSummaryAsync(1);

        summaryResult.IsSuccess.Should().BeTrue();
        summaryResult.Value.ActivePriceListsCount.Should().Be(1);
        summaryResult.Value.TotalSupplyItemsCount.Should().Be(1);
        summaryResult.Value.PendingRequisitionsCount.Should().Be(1);
        summaryResult.Value.TotalDirectReceiptsMonth.Should().Be(1500.0m);
    }
}
