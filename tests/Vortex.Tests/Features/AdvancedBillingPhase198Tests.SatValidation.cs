using System;
using System.Threading.Tasks;
using Vortex.Application.Features.AdvancedBillingReconciliation.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public partial class AdvancedBillingPhase198Tests
{
    [Fact]
    public async Task StampMasterInvoiceAsync_Valid_UpdatesUuidAndStatus()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var service = new AdvancedBillingReconciliationService(dbContext, _mockPolicyProvider.Object);

        var invoice = new AdvancedBillingMasterInvoice
        {
            CompanyId = 1,
            Folio = "INV-BORR-104",
            Series = "A",
            TotalAmount = 20000m,
            OutstandingBalanceAmount = 20000m,
            InvoiceStatus = "BORRADOR"
        };
        dbContext.AdvancedBillingMasterInvoices.Add(invoice);
        await dbContext.SaveChangesAsync();

        var stampCmd = new StampMasterInvoiceCommand(invoice.Id, "TIMBRE-UUID-12345678");
        var result = await service.StampMasterInvoiceAsync(stampCmd);

        result.IsSuccess.Should().BeTrue();
        result.Value.InvoiceStatus.Should().Be("TIMBRADA");
        result.Value.SatUuid.Should().Be("TIMBRE-UUID-12345678");
        result.Value.StampedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task CancelMasterInvoiceAsync_Valid_SetsCancellationReason()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var service = new AdvancedBillingReconciliationService(dbContext, _mockPolicyProvider.Object);

        var invoice = new AdvancedBillingMasterInvoice
        {
            CompanyId = 1,
            Folio = "INV-CANCEL-105",
            Series = "A",
            TotalAmount = 15000m,
            OutstandingBalanceAmount = 15000m,
            InvoiceStatus = "TIMBRADA"
        };
        dbContext.AdvancedBillingMasterInvoices.Add(invoice);
        await dbContext.SaveChangesAsync();

        var cancelCmd = new CancelMasterInvoiceCommand(invoice.Id, "02 - Comprobante emitido con errores con relación");
        var result = await service.CancelMasterInvoiceAsync(cancelCmd);

        result.IsSuccess.Should().BeTrue();
        result.Value.InvoiceStatus.Should().Be("CANCELADA");
        result.Value.CancellationReason.Should().Contain("02");
    }

    [Fact]
    public async Task AddInvoiceLineItemAsync_Valid_CalculatesTaxesAndUpdatesMasterInvoice()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var service = new AdvancedBillingReconciliationService(dbContext, _mockPolicyProvider.Object);

        var invoice = new AdvancedBillingMasterInvoice
        {
            CompanyId = 1,
            Folio = "INV-LINES-106",
            Series = "A",
            SubtotalAmount = 0m,
            TransferredIvaAmount = 0m,
            RetainedIvaAmount = 0m,
            TotalAmount = 0m,
            OutstandingBalanceAmount = 0m,
            InvoiceStatus = "BORRADOR"
        };
        dbContext.AdvancedBillingMasterInvoices.Add(invoice);
        await dbContext.SaveChangesAsync();

        var lineCmd = new CreateMasterInvoiceLineItemCommand(
            CompanyId: 1,
            MasterInvoiceId: invoice.Id,
            SatProductServiceCode: "78101802",
            SatUnitCode: "E48",
            ItemDescription: "Servicio de transporte de carga general en tractocamión articulado",
            Quantity: 2.0m,
            UnitPrice: 25000m,
            DiscountAmount: 0m,
            TransferredIvaRate: 0.16m,
            RetainedIvaRate: 0.04m,
            TaxObjectCode: "02"
        );

        var lineResult = await service.CreateInvoiceLineItemAsync(lineCmd);

        lineResult.IsSuccess.Should().BeTrue();
        lineResult.Value.SubtotalAmount.Should().Be(50000m);
        lineResult.Value.TransferredIvaAmount.Should().Be(8000m);
        lineResult.Value.RetainedIvaAmount.Should().Be(2000m);
        lineResult.Value.TotalAmount.Should().Be(56000m);

        var invoiceDto = (await service.GetMasterInvoiceByIdAsync(invoice.Id)).Value;
        invoiceDto.TotalAmount.Should().Be(56000m);
        invoiceDto.OutstandingBalanceAmount.Should().Be(56000m);
        invoiceDto.LineItems.Should().HaveCount(1);
    }

    [Fact]
    public async Task AddXmlParsedRecordAsync_Company2RejectsCfdi33ForExpenses()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var service = new AdvancedBillingReconciliationService(dbContext, _mockPolicyProvider.Object);

        var batch = new XmlIngestionBatchPackage
        {
            CompanyId = 2,
            BatchFolio = "XML-EGRESO-BATCH",
            BatchType = "EGRESO",
            PackageFileName = "gastos_combustible.zip"
        };
        dbContext.XmlIngestionBatchPackages.Add(batch);
        await dbContext.SaveChangesAsync();

        var cmd = new CreateXmlParsedRecordCommand(
            CompanyId: 2,
            BatchPackageId: batch.Id,
            SatUuid: "CFDI-33-UUID-EGRESO",
            Series: "E",
            Folio: "987",
            IssuerRfc: "GAS010101XYZ",
            IssuerName: "COMBUSTIBLES DEL NORTE",
            ReceiverRfc: "TTR010101AAA",
            ReceiverName: "TRANSPORTES MODERNOS SA",
            InvoiceDateUtc: DateTime.UtcNow,
            CfdiType: "E",
            CfdiVersion: "3.3",
            SubtotalAmount: 5000m,
            TaxAmount: 800m,
            TotalAmount: 5800m,
            SatValidationStatus: "VALIDO_VIGENTE",
            ValidationErrorMessage: null
        );

        var result = await service.CreateXmlParsedRecordAsync(cmd);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("exige exclusivamente CFDI versión 4.0");
    }

    [Fact]
    public async Task CreatePendingDocumentAlertAsync_WhenElapsedDaysExceedsTolerance_MarksSeverityCritical()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var service = new AdvancedBillingReconciliationService(dbContext, _mockPolicyProvider.Object);

        var oldDate = DateTime.UtcNow.AddDays(-5);
        var cmd = new CreatePendingDocumentAlertCommand(
            CompanyId: 2,
            DocumentType: "CARTA_PORTE_PENDIENTE",
            SourceFolio: "CP-DELAY-01",
            CustomerId: 50,
            CustomerName: "MINERALES DEL PACIFICO",
            DocumentDateUtc: oldDate,
            PendingAmount: 45000m,
            AlertSeverity: "MEDIO"
        );

        var result = await service.CreatePendingDocumentAlertAsync(cmd);

        result.IsSuccess.Should().BeTrue();
        result.Value.AlertSeverity.Should().Be("CRITICO");
        result.Value.ElapsedDays.Should().BeGreaterThanOrEqualTo(5);
    }

    [Fact]
    public async Task CreatePaymentReconciliationAsync_WhenBalancePaid_FinalizesInvoice()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var service = new AdvancedBillingReconciliationService(dbContext, _mockPolicyProvider.Object);

        var invoice = new AdvancedBillingMasterInvoice
        {
            CompanyId = 1,
            Folio = "INV-PAGAR-108",
            Series = "A",
            TotalAmount = 10000m,
            OutstandingBalanceAmount = 10000m,
            InvoiceStatus = "TIMBRADA"
        };
        dbContext.AdvancedBillingMasterInvoices.Add(invoice);
        await dbContext.SaveChangesAsync();

        var paymentCmd = new CreatePaymentReconciliationCommand(
            CompanyId: 1,
            MasterInvoiceId: invoice.Id,
            PaymentComplementFolio: "REP-2026-001",
            PaymentUuid: "UUID-PAGO-COMPLETO-999",
            InstallmentNumber: 1,
            PreviousBalanceAmount: 10000m,
            PaidAmount: 10000m,
            PaymentDateUtc: DateTime.UtcNow,
            PaymentForm: "03"
        );

        var result = await service.CreatePaymentReconciliationAsync(paymentCmd);

        result.IsSuccess.Should().BeTrue();
        result.Value.RemainingBalanceAmount.Should().Be(0m);

        var updatedInvoice = (await service.GetMasterInvoiceByIdAsync(invoice.Id)).Value;
        updatedInvoice.OutstandingBalanceAmount.Should().Be(0m);
        updatedInvoice.InvoiceStatus.Should().Be("PAGADA");
    }

    [Fact]
    public async Task CreateDebitNoteAsync_AboveThreshold_RequiresManagerApproval()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var service = new AdvancedBillingReconciliationService(dbContext, _mockPolicyProvider.Object);

        var cmd = new CreateCustomerDebitNoteCommand(
            CompanyId: 2,
            DebitNoteFolio: "NC-2026-001",
            CustomerId: 88,
            CustomerName: "CEMENTERA NACIONAL SA",
            RelatedInvoiceId: null,
            RelatedInvoiceFolio: "INV-8888",
            DebitReasonCategory: "DEMORAS_ESTADIAS",
            DebitAmount: 5000.00m,
            TaxAmount: 800.00m,
            JustificationText: "Demora en descarga superior a 6 horas en planta Monterrey"
        );

        var result = await service.CreateDebitNoteAsync(cmd);

        result.IsSuccess.Should().BeTrue();
        result.Value.RequiresManagerApproval.Should().BeTrue();
        result.Value.IsApproved.Should().BeFalse();

        var approveCmd = new ApproveCustomerDebitNoteCommand(result.Value.Id, "GERENTE_COBRANZA");
        var approveResult = await service.ApproveDebitNoteAsync(approveCmd);

        approveResult.IsSuccess.Should().BeTrue();
        approveResult.Value.IsApproved.Should().BeTrue();
        approveResult.Value.ApprovedBy.Should().Be("GERENTE_COBRANZA");
    }
}
