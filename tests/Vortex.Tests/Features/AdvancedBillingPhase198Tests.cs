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
    internal readonly DbContextOptions<VortexDbContext> _dbOptions;
    internal readonly Mock<ITenantPolicyProvider> _mockPolicyProvider;

    public AdvancedBillingPhase198Tests()
    {
        _dbOptions = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"AdvancedBillingTestDb_{Guid.NewGuid()}")
            .Options;

        _mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        _mockPolicyProvider
            .Setup(p => p.GetPolicy<IAdvancedBillingReconciliationPolicy>(1))
            .Returns(new DefaultAdvancedBillingReconciliationPolicy());
        _mockPolicyProvider
            .Setup(p => p.GetPolicy<IAdvancedBillingReconciliationPolicy>(2))
            .Returns(new StrictProfileAdvancedBillingReconciliationPolicy());
    }

    [Fact]
    public async Task GetKpisAsync_WhenEmpty_ReturnsFallbackMetrics()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var service = new AdvancedBillingReconciliationService(dbContext, _mockPolicyProvider.Object);

        var result = await service.GetKpisAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.TotalMasterInvoicesCount.Should().BeGreaterThan(0);
        result.Value.TotalMasterBillingAmount.Should().BeGreaterThan(0);
        result.Value.TotalXmlBatchesProcessed.Should().BeGreaterThan(0);
        result.Value.PendingDocumentsAlertCount.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetKpisAsync_WithData_ReturnsAccurateTotals()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var service = new AdvancedBillingReconciliationService(dbContext, _mockPolicyProvider.Object);

        dbContext.AdvancedBillingMasterInvoices.Add(new AdvancedBillingMasterInvoice
        {
            CompanyId = 1,
            Folio = "F-001",
            Series = "A",
            TotalAmount = 50000m,
            OutstandingBalanceAmount = 50000m,
            InvoiceStatus = "TIMBRADA",
            InvoiceDateUtc = DateTime.UtcNow
        });

        dbContext.XmlIngestionBatchPackages.Add(new XmlIngestionBatchPackage
        {
            CompanyId = 1,
            BatchFolio = "BATCH-001",
            TotalFilesCount = 10,
            ValidFilesCount = 10,
            TotalBatchAmount = 50000m,
            ProcessingStatus = "COMPLETADO"
        });

        dbContext.PendingDocumentAuditAlerts.Add(new PendingDocumentAuditAlert
        {
            CompanyId = 1,
            DocumentType = "CARTA_PORTE_PENDIENTE",
            SourceFolio = "CP-99",
            CustomerName = "LOGISTICA NORTE",
            PendingAmount = 12000m,
            ElapsedDays = 3,
            AlertSeverity = "MEDIO",
            IsResolved = false
        });

        await dbContext.SaveChangesAsync();

        var result = await service.GetKpisAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalMasterInvoicesCount.Should().Be(1);
        result.Value.TotalMasterBillingAmount.Should().Be(50000m);
        result.Value.TotalXmlBatchesProcessed.Should().Be(1);
        result.Value.PendingDocumentsAlertCount.Should().Be(1);
    }

    [Fact]
    public async Task CreateMasterInvoiceAsync_Success_CreatesInvoiceWithOutstandingBalance()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var service = new AdvancedBillingReconciliationService(dbContext, _mockPolicyProvider.Object);

        var cmd = new CreateMasterInvoiceCommand(
            CompanyId: 1,
            Folio: "INV-MASTER-101",
            Series: "F",
            SatUuid: string.Empty,
            IssuerRfc: "TTR010101AAA",
            ReceiverRfc: "CLI020202BBB",
            ReceiverBusinessName: "ACEROS INDUSTRIALES SA DE CV",
            InvoiceDateUtc: DateTime.UtcNow,
            CfdiType: "I",
            PaymentMethod: "PPD",
            PaymentForm: "99",
            Currency: "MXN",
            ExchangeRate: 1.0m,
            SubtotalAmount: 100000m,
            TransferredIvaAmount: 16000m,
            RetainedIvaAmount: 4000m,
            RetainedIsrAmount: 0m,
            TotalAmount: 112000m,
            RelatedUuid: null,
            RelationType: null,
            BillingFrequency: "SEMANAL_VIERNES",
            InternalNotes: "Facturación consolidada de fletes"
        );

        var result = await service.CreateMasterInvoiceAsync(cmd);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Folio.Should().Be("INV-MASTER-101");
        result.Value.OutstandingBalanceAmount.Should().Be(112000m);
        result.Value.InvoiceStatus.Should().Be("BORRADOR");
    }

    [Fact]
    public async Task CreateMasterInvoiceAsync_WithSatUuid_SetsStampedStatus()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var service = new AdvancedBillingReconciliationService(dbContext, _mockPolicyProvider.Object);

        var cmd = new CreateMasterInvoiceCommand(
            CompanyId: 1,
            Folio: "INV-TIMBRADA-102",
            Series: "F",
            SatUuid: "AAA11111-BBBB-CCCC-DDDD-EEEEFFFF0001",
            IssuerRfc: "TTR010101AAA",
            ReceiverRfc: "CLI020202BBB",
            ReceiverBusinessName: "DISTRIBUIDORA DEL CENTRO SA DE CV",
            InvoiceDateUtc: DateTime.UtcNow,
            CfdiType: "I",
            PaymentMethod: "PUE",
            PaymentForm: "03",
            Currency: "MXN",
            ExchangeRate: 1.0m,
            SubtotalAmount: 50000m,
            TransferredIvaAmount: 8000m,
            RetainedIvaAmount: 2000m,
            RetainedIsrAmount: 0m,
            TotalAmount: 56000m,
            RelatedUuid: null,
            RelationType: null,
            BillingFrequency: "POR_EVENTO",
            InternalNotes: null
        );

        var result = await service.CreateMasterInvoiceAsync(cmd);

        result.IsSuccess.Should().BeTrue();
        result.Value.InvoiceStatus.Should().Be("TIMBRADA");
        result.Value.StampedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateMasterInvoiceAsync_WhenOverdueRestricted_RejectsCreation()
    {
        using var dbContext = new VortexDbContext(_dbOptions);
        var service = new AdvancedBillingReconciliationService(dbContext, _mockPolicyProvider.Object);

        dbContext.PendingDocumentAuditAlerts.Add(new PendingDocumentAuditAlert
        {
            CompanyId = 2,
            DocumentType = "FACTURA_ANTICIPO",
            SourceFolio = "ANT-999",
            CustomerName = "CLIENTE MOROSO SA",
            PendingAmount = 25000m,
            ElapsedDays = 4, 
            AlertSeverity = "CRITICO",
            IsResolved = false
        });
        await dbContext.SaveChangesAsync();

        var cmd = new CreateMasterInvoiceCommand(
            CompanyId: 2,
            Folio: "INV-BLOQUEADA-103",
            Series: "F",
            SatUuid: string.Empty,
            IssuerRfc: "TTR010101AAA",
            ReceiverRfc: "CLI999999ZZZ",
            ReceiverBusinessName: "CLIENTE MOROSO SA",
            InvoiceDateUtc: DateTime.UtcNow,
            CfdiType: "I",
            PaymentMethod: "PPD",
            PaymentForm: "99",
            Currency: "MXN",
            ExchangeRate: 1.0m,
            SubtotalAmount: 30000m,
            TransferredIvaAmount: 4800m,
            RetainedIvaAmount: 1200m,
            RetainedIsrAmount: 0m,
            TotalAmount: 33600m,
            RelatedUuid: null,
            RelationType: null,
            BillingFrequency: "POR_EVENTO",
            InternalNotes: null
        );

        var result = await service.CreateMasterInvoiceAsync(cmd);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("saldos vencidos pendientes");
    }

}
