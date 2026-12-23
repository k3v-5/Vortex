using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.ProcurementWorkflow.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class ProcurementWorkflowPhase140PaymentTests : ProcurementWorkflowPhase140TestBase
{
    [Fact]
    public async Task RejectPurchaseOrderAsync_ShouldMarkOrderAsRejected()
    {
        using var dbContext = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IProcurementApprovalPolicy>(1))
            .Returns(new DefaultProcurementApprovalPolicy());

        var service = new ProcurementWorkflowService(
            dbContext,
            policyMock.Object,
            NullLogger<ProcurementWorkflowService>.Instance);

        var request = new CreateProcurementWorkflowOrderRequest(
            RequisitionId: null,
            RequisitionFolio: null,
            VendorId: 15,
            VendorName: "Turbos y Mangueras Express",
            VendorRfc: "TME101010ZZ9",
            DestinationType: "WORKSHOP",
            DestinationId: 1,
            DestinationName: "Taller Central",
            PromisedDeliveryDateUtc: DateTime.UtcNow.AddDays(2),
            Currency: "MXN",
            PaymentTerms: "CREDIT",
            Notes: "Turbo de reemplazo",
            Items: new List<CreateProcurementWorkflowOrderItemRequest>
            {
                new(
                    PartItemId: 301,
                    PartNumber: "TRB-ISX15",
                    Description: "Turbocargador Holset Cummins ISX15",
                    WarehouseId: 1,
                    WarehouseName: "Almacén Central",
                    Quantity: 1,
                    UnitOfMeasure: "PZA",
                    UnitPrice: 45000.00m,
                    VatRate: 0.16m,
                    RetentionRate: 0.00m
                )
            }
        );

        var created = await service.CreatePurchaseOrderAsync(request, 1);

        var rejectReq = new AuthorizePurchaseOrderRequest(
            ApproverUserId: 105,
            ApproverUserName: "roberto.gerente",
            ApproverRole: "PURCHASER",
            Decision: "REJECTED",
            Comments: "Precio por encima de tabulador de convenio. Se solicita cotizar con segundo proveedor.");

        var rejected = await service.RejectPurchaseOrderAsync(created.Id, rejectReq, 1);

        rejected.ApprovalStatus.Should().Be("REJECTED");
        rejected.ApprovalSteps[0].Decision.Should().Be("REJECTED");
        rejected.ApprovalSteps[0].Comments.Should().Contain("Precio por encima de tabulador");
    }

    [Fact]
    public async Task RegisterVendorInvoice_AndPayment_ShouldTrackBalancesAndConfirmPayment()
    {
        using var dbContext = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IProcurementApprovalPolicy>(1))
            .Returns(new DefaultProcurementApprovalPolicy());

        var service = new ProcurementWorkflowService(
            dbContext,
            policyMock.Object,
            NullLogger<ProcurementWorkflowService>.Instance);

        var invoiceReq = new RegisterProcurementInvoiceRequest(
            PurchaseOrderId: null,
            PurchaseOrderFolio: "OC-2026-00088",
            VendorId: 25,
            VendorName: "Tractopartes del Bajío SA de CV",
            VendorRfc: "TPB040815AB2",
            InvoiceSeries: "FA",
            InvoiceFolio: "98234",
            FiscalUuid: "550E8400-E29B-41D4-A716-446655440000",
            IssueDateUtc: DateTime.UtcNow.AddDays(-2),
            DueDateUtc: DateTime.UtcNow.AddDays(28),
            Subtotal: 20000.00m,
            TaxAmount: 3200.00m,
            RetentionAmount: 0.00m,
            TotalAmount: 23200.00m,
            Currency: "MXN",
            PdfUrl: null,
            XmlUrl: null,
            Notes: "Factura por 20 tambores de freno"
        );

        var invoice = await service.CreateVendorInvoiceAsync(invoiceReq, 1);
        invoice.Should().NotBeNull();
        invoice.Status.Should().Be("REGISTERED");
        invoice.TotalAmount.Should().Be(23200.00m);

        var paymentReq = new RegisterPurchasePaymentRequest(
            InvoiceId: invoice.Id,
            InvoiceFolio: "FA-98234",
            PurchaseOrderId: null,
            PaymentAmount: 13200.00m,
            PaymentDateUtc: DateTime.UtcNow.AddDays(5),
            PaymentMethod: "TRANSFER_SPEI",
            BankAccountId: 3,
            BankAccountName: "BBVA Bancomer Operativa",
            BankReference: "SPEI-20260416-00123",
            Notes: "Anticipo 50% de la factura"
        );

        var payment = await service.RegisterPurchasePaymentAsync(paymentReq, 1);
        payment.Should().NotBeNull();
        payment.Status.Should().Be("SCHEDULED");

        var confirmedPayment = await service.ConfirmPurchasePaymentAsync(payment.Id, "laura.finanzas", 1);
        confirmedPayment.Status.Should().Be("CONFIRMED");
        confirmedPayment.ConfirmedBy.Should().Be("laura.finanzas");

        var invoices = await service.GetVendorInvoicesAsync(vendorId: 25, companyId: 1);
        var updatedInvoice = invoices.First(i => i.Id == invoice.Id);
        updatedInvoice.Status.Should().Be("REGISTERED");
    }

    [Fact]
    public async Task GetProcurementKpiSummaryAsync_ShouldAggregateOperationalMetrics()
    {
        using var dbContext = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IProcurementApprovalPolicy>(1))
            .Returns(new DefaultProcurementApprovalPolicy());

        var service = new ProcurementWorkflowService(
            dbContext,
            policyMock.Object,
            NullLogger<ProcurementWorkflowService>.Instance);

        await service.CreatePurchaseOrderAsync(new CreateProcurementWorkflowOrderRequest(
            RequisitionId: null,
            RequisitionFolio: null,
            VendorId: 1,
            VendorName: "Proveedor Uno",
            VendorRfc: "UNO111111AAA",
            DestinationType: "WORKSHOP",
            DestinationId: 1,
            DestinationName: "Taller Principal",
            PromisedDeliveryDateUtc: null,
            Currency: "MXN",
            PaymentTerms: "CONTADO",
            Notes: string.Empty,
            Items: new List<CreateProcurementWorkflowOrderItemRequest>
            {
                new(1, "PART-1", "Pieza Uno", 1, "Almacén", 2, "PZA", 5000m, 0.16m, 0m)
            }
        ), 1);

        await service.CreateVendorInvoiceAsync(new RegisterProcurementInvoiceRequest(
            PurchaseOrderId: null,
            PurchaseOrderFolio: null,
            VendorId: 1,
            VendorName: "Proveedor Uno",
            VendorRfc: "UNO111111AAA",
            InvoiceSeries: "F",
            InvoiceFolio: "101",
            FiscalUuid: "UUID-TEST-001",
            IssueDateUtc: DateTime.UtcNow,
            DueDateUtc: DateTime.UtcNow.AddDays(15),
            Subtotal: 10000m,
            TaxAmount: 1600m,
            RetentionAmount: 0m,
            TotalAmount: 11600m,
            Currency: "MXN",
            PdfUrl: null,
            XmlUrl: null,
            Notes: "Prueba KPI"
        ), 1);

        var kpis = await service.GetProcurementKpiSummaryAsync(1);

        kpis.Should().NotBeNull();
        kpis.TotalPurchaseOrdersAmount.Should().Be(11600.00m);
        kpis.PendingApprovalOrdersCount.Should().Be(1);
        kpis.RegisteredInvoicesCount.Should().Be(1);
    }
}
