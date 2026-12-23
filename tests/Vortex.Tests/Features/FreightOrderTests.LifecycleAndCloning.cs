using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Xunit;

namespace Vortex.Tests.Features;

public partial class FreightOrderTests
{
    [Fact]
    public async Task AssignToDispatch_ShouldUpdateStatusAndStoreAssignedTractorAndDriver()
    {
        var order = await CreateAndConfirmTestOrder(companyId: 1);

        var assignDto = new AssignFreightOrderToDispatchDto(
            Id: order.Id,
            AssignmentOrderId: 501,
            AssignmentOrderFolio: "ASIG-2026-00501",
            AssignedTractorCode: "TR-10",
            AssignedTrailerCode: "REM-10",
            AssignedDriverFullName: "Carlos Mendoza Silva"
        );

        var result = await _service.AssignToDispatchAsync(assignDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(FreightOrderStatus.AsignadoEnDespacho);
        result.Value.AssignmentOrderId.Should().Be(501);
        result.Value.AssignmentOrderFolio.Should().Be("ASIG-2026-00501");
        result.Value.AssignedTractorCode.Should().Be("TR-10");
        result.Value.AssignedDriverFullName.Should().Be("Carlos Mendoza Silva");
    }

    [Fact]
    public async Task MarkDelivered_ShouldUpdateStatusToEntregadoPendienteFacturar()
    {
        var order = await CreateAndConfirmTestOrder(companyId: 1);

        var deliverDto = new MarkFreightOrderDeliveredDto(
            Id: order.Id,
            DeliveryDateUtc: DateTime.UtcNow,
            ReceivedByPerson: "Almacenista Pedro Gómez",
            Notes: "Recepción conforme en andén 4"
        );

        var result = await _service.MarkDeliveredAsync(deliverDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(FreightOrderStatus.EntregadoPendienteFacturar);
        result.Value.ActualDeliveryDateUtc.Should().NotBeNull();
        result.Value.Notes.Should().Contain("Pedro Gómez");
    }

    [Fact]
    public async Task InvoiceOrder_ShouldEnforceStatusAndMarkChargesAsFacturado()
    {
        var order = await CreateAndConfirmTestOrder(companyId: 1);

        var invoiceDto = new InvoiceFreightOrderDto(
            Id: order.Id,
            InvoiceUuid: "a1b2c3d4-e5f6-7890-abcd-ef0123456789",
            InvoiceFolio: "FAC-1001",
            InvoiceDateUtc: DateTime.UtcNow
        );

        var earlyInvoiceResult = await _service.InvoiceOrderAsync(invoiceDto);
        earlyInvoiceResult.IsSuccess.Should().BeFalse();
        earlyInvoiceResult.Error.Should().Contain("EntregadoPendienteFacturar");

        await _service.MarkDeliveredAsync(new MarkFreightOrderDeliveredDto(order.Id, DateTime.UtcNow, "Recepción", null));

        var invoiceResult = await _service.InvoiceOrderAsync(invoiceDto);
        invoiceResult.IsSuccess.Should().BeTrue();
        invoiceResult.Value.Status.Should().Be(FreightOrderStatus.Facturado);
        invoiceResult.Value.InvoiceUuid.Should().Be("a1b2c3d4-e5f6-7890-abcd-ef0123456789");
        invoiceResult.Value.InvoiceFolio.Should().Be("FAC-1001");
        invoiceResult.Value.Charges.All(c => c.IsInvoiced).Should().BeTrue();
    }

    [Fact]
    public async Task CloneOrder_E1_ShouldAllowCloningWithoutAgreement()
    {
        var order = await CreateAndConfirmTestOrder(companyId: 1, agreementCode: null);

        var cloneDto = new CloneFreightOrderDto(
            SourceFreightOrderId: order.Id,
            TargetScheduledLoadingDateUtc: DateTime.UtcNow.AddDays(7),
            TargetEstimatedDeliveryDateUtc: DateTime.UtcNow.AddDays(8),
            ClonedByUser: "OPERADOR_CLONADOR",
            CustomerPurchaseOrder: "PO-CLON-001",
            Notes: "Clonación semanal regular"
        );

        var cloneResult = await _service.CloneOrderAsync(cloneDto);

        cloneResult.IsSuccess.Should().BeTrue();
        cloneResult.Value.Should().NotBeNull();
        cloneResult.Value.Folio.Should().NotBe(order.Folio);
        cloneResult.Value.Status.Should().Be(FreightOrderStatus.Borrador);
        cloneResult.Value.OriginalClonedOrderId.Should().Be(order.Id);
        cloneResult.Value.CloningToken.Should().NotBeNullOrWhiteSpace();

        var logs = await _service.GetCloningLogsAsync(1);
        logs.IsSuccess.Should().BeTrue();
        logs.Value.Should().Contain(l => l.SourceFreightOrderId == order.Id && l.Status == "Exitoso");
    }

    [Fact]
    public async Task CloneOrder_E2_ShouldRejectCloningWithoutAgreement()
    {
        var createDto = new CreateFreightOrderDto(
            CompanyId: 2,
            BookingReference: "BKG-E2-NO-AGREEMENT",
            CustomerId: 201,
            CustomerName: "Cliente Sin Convenio",
            CustomerPurchaseOrder: "PO-NO-AGREE",
            CommercialAgreementCode: "",
            CommercialAgreementName: null,
            CargoType: FreightCargoType.GeneralSeca,
            ScheduledLoadingDateUtc: DateTime.UtcNow.AddDays(1),
            EstimatedDeliveryDateUtc: DateTime.UtcNow.AddDays(2),
            OriginLocationName: "Saltillo",
            OriginAddress: null,
            DestinationLocationName: "Nuevo Laredo",
            DestinationAddress: null,
            TotalWeightKg: 10000,
            TotalPieces: 100,
            EstimatedKm: 300,
            IsFullTrip: true,
            ContainerNumber: null,
            ContainerType: null,
            FreightRateAmount: 20000,
            Currency: "MXN",
            Notes: null
        );

        var created = await _service.CreateOrderAsync(createDto);
        created.IsSuccess.Should().BeTrue();

        var cloneDto = new CloneFreightOrderDto(
            SourceFreightOrderId: created.Value.Id,
            TargetScheduledLoadingDateUtc: DateTime.UtcNow.AddDays(5),
            TargetEstimatedDeliveryDateUtc: DateTime.UtcNow.AddDays(6),
            ClonedByUser: "USUARIO_E2",
            CustomerPurchaseOrder: "PO-E2-CLON",
            Notes: null
        );

        var cloneResult = await _service.CloneOrderAsync(cloneDto);

        cloneResult.IsSuccess.Should().BeFalse();
        cloneResult.Error.Should().Contain("Convenio Comercial");

        var logs = await _service.GetCloningLogsAsync(2);
        logs.IsSuccess.Should().BeTrue();
        logs.Value.Should().Contain(l => l.SourceFreightOrderId == created.Value.Id && l.Status == "Fallido");
    }

    [Fact]
    public async Task E2E_FullLifecycle_OrderCreation_Products_Confirmation_Dispatch_Delivery_Invoicing()
    {
        var createDto = new CreateFreightOrderDto(
            CompanyId: 1,
            BookingReference: "BKG-LIFECYCLE-100",
            CustomerId: 105,
            CustomerName: "Nestlé México SA de CV",
            CustomerPurchaseOrder: "PO-NES-8891",
            CommercialAgreementCode: "CONV-ALIM-2026",
            CommercialAgreementName: "Convenio Alimentos y Lácteos",
            CargoType: FreightCargoType.GeneralSeca,
            ScheduledLoadingDateUtc: DateTime.UtcNow.AddDays(1),
            EstimatedDeliveryDateUtc: DateTime.UtcNow.AddDays(2),
            OriginLocationName: "Querétaro",
            OriginAddress: "Planta Nestlé",
            DestinationLocationName: "Villahermosa",
            DestinationAddress: "Cedis Sureste",
            TotalWeightKg: 22000,
            TotalPieces: 880,
            EstimatedKm: 850,
            IsFullTrip: true,
            ContainerNumber: null,
            ContainerType: null,
            FreightRateAmount: 42000.00m,
            Currency: "MXN",
            Notes: "Carga de café y cereales"
        );

        var createResult = await _service.CreateOrderAsync(createDto);
        createResult.IsSuccess.Should().BeTrue();
        int orderId = createResult.Value.Id;

        var prodResult = await _service.CreateProductAsync(new AddFreightOrderProductDto(
            FreightOrderId: orderId,
            SatProductServiceCode: "50201700",
            Description: "Café soluble frasco cristal",
            Quantity: 440,
            UnitOfMeasure: "CAJA",
            SatUnitCode: "XBX",
            WeightKg: 11000,
            VolumeM3: 25,
            PackagingType: FreightOrderPackagingType.CajaCarton,
            SatPackagingCode: "4G",
            IsHazardousMaterial: false,
            HazMatCode: null,
            CustomsPedimentoNumber: null,
            EstimatedValueMxn: 550000,
            Notes: "Fragil"
        ));
        prodResult.IsSuccess.Should().BeTrue();

        var chargeResult = await _service.CreateChargeAsync(new AddFreightOrderChargeDto(
            FreightOrderId: orderId,
            ConceptCode: "MANIOBRA_DESCARGA",
            ConceptDescription: "Descarga en andén nocturno",
            Subtotal: 2500.00m,
            VatPercentage: 16.0m,
            VatRetentionPercentage: 4.0m,
            Currency: "MXN",
            BillableToCustomer: true
        ));
        chargeResult.IsSuccess.Should().BeTrue();

        var attachResult = await _service.CreateAttachmentAsync(new AddFreightOrderAttachmentDto(
            FreightOrderId: orderId,
            DocumentTypeName: "OrdenCompraCliente",
            FileName: "PO-NES-8891.pdf",
            FileExtension: "pdf",
            FileSizeBytes: 125000,
            StorageUrl: "https://vortex-files.s3.amazonaws.com/po.pdf",
            MimeType: "application/pdf",
            UploadedByUser: "EJECUTIVO_NESTLE"
        ));
        attachResult.IsSuccess.Should().BeTrue();

        var confirmResult = await _service.ConfirmOrderAsync(orderId, "GERENTE_TRAFICO");
        confirmResult.IsSuccess.Should().BeTrue();
        confirmResult.Value.Status.Should().Be(FreightOrderStatus.ConfirmadoPendienteAsignar);

        var dispatchResult = await _service.AssignToDispatchAsync(new AssignFreightOrderToDispatchDto(
            Id: orderId,
            AssignmentOrderId: 901,
            AssignmentOrderFolio: "ASIG-2026-00901",
            AssignedTractorCode: "TR-55",
            AssignedTrailerCode: "REM-55",
            AssignedDriverFullName: "Gonzalo Alatorre Peña"
        ));
        dispatchResult.IsSuccess.Should().BeTrue();
        dispatchResult.Value.Status.Should().Be(FreightOrderStatus.AsignadoEnDespacho);

        var deliverResult = await _service.MarkDeliveredAsync(new MarkFreightOrderDeliveredDto(
            Id: orderId,
            DeliveryDateUtc: DateTime.UtcNow,
            ReceivedByPerson: "Guardia Cedis Sureste",
            Notes: "Sello intacto"
        ));
        deliverResult.IsSuccess.Should().BeTrue();
        deliverResult.Value.Status.Should().Be(FreightOrderStatus.EntregadoPendienteFacturar);

        var invoiceResult = await _service.InvoiceOrderAsync(new InvoiceFreightOrderDto(
            Id: orderId,
            InvoiceUuid: "c3d4e5f6-a7b8-9012-cdef-0123456789ab",
            InvoiceFolio: "FAC-8812",
            InvoiceDateUtc: DateTime.UtcNow
        ));
        invoiceResult.IsSuccess.Should().BeTrue();
        invoiceResult.Value.Status.Should().Be(FreightOrderStatus.Facturado);

        var summary = await _service.GetSummaryAsync(1);
        summary.IsSuccess.Should().BeTrue();
        summary.Value.InvoicedOrders.Should().BeGreaterThanOrEqualTo(1);
    }

    private async Task<CustomerFreightOrderDto> CreateAndConfirmTestOrder(int companyId, string? agreementCode = "CONV-DEFAULT")
    {
        var createDto = new CreateFreightOrderDto(
            CompanyId: companyId,
            BookingReference: $"BKG-{Guid.NewGuid():N}"[..12],
            CustomerId: 100,
            CustomerName: "Cliente Automático Test",
            CustomerPurchaseOrder: "PO-AUTO-01",
            CommercialAgreementCode: agreementCode,
            CommercialAgreementName: "Convenio Test",
            CargoType: FreightCargoType.GeneralSeca,
            ScheduledLoadingDateUtc: DateTime.UtcNow.AddDays(1),
            EstimatedDeliveryDateUtc: DateTime.UtcNow.AddDays(2),
            OriginLocationName: "Origen Test",
            OriginAddress: "Direccion Origen",
            DestinationLocationName: "Destino Test",
            DestinationAddress: "Direccion Destino",
            TotalWeightKg: 10000,
            TotalPieces: 100,
            EstimatedKm: 250,
            IsFullTrip: false,
            ContainerNumber: null,
            ContainerType: null,
            FreightRateAmount: 15000.00m,
            Currency: "MXN",
            Notes: null
        );

        var created = await _service.CreateOrderAsync(createDto);
        var confirmed = await _service.ConfirmOrderAsync(created.Value.Id, "TEST_USER");
        return confirmed.Value;
    }
}
