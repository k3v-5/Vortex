using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class CollectionsAndAgingTests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly Mock<ITenantContext> _tenantContextMock;

    public CollectionsAndAgingTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"CollectionsDb_{Guid.NewGuid()}")
            .Options;

        _tenantContextMock = new Mock<ITenantContext>();
        _tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(1);

        _dbContext = new VortexDbContext(options, _tenantContextMock.Object);

        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _policyProviderMock
            .Setup(p => p.GetPolicy<ICollectionsAndAgingPolicy>(1))
            .Returns(new DefaultCollectionsAndAgingPolicy());

        _policyProviderMock
            .Setup(p => p.GetPolicy<ICollectionsAndAgingPolicy>(2))
            .Returns(new StrictProfileCollectionsAndAgingPolicy());
    }

    [Fact]
    public async Task CreateInvoiceAsync_CalculatesBucketAndSavesInvoice()
    {
        var service = new CollectionsAndAgingService(_dbContext, _policyProviderMock.Object, _tenantContextMock.Object, NullLogger<CollectionsAndAgingService>.Instance);
        var req = new CreateAccountsReceivableInvoiceRequest(
            CompanyId: 1,
            InvoiceFolio: "FAC-2026-08811",
            FiscalUuid: Guid.NewGuid().ToString(),
            CustomerId: 301,
            CustomerCode: "CLI-FEMSA",
            CustomerName: "Coca-Cola FEMSA S.A.B. de C.V.",
            AssignmentOrderFolio: "ORD-2026-05012",
            PodFolio: "POD-202604-00103",
            IssuedAtUtc: DateTime.UtcNow,
            CreditDaysAllowed: 30,
            TotalAmount: 78500.0m,
            CurrencyCode: "MXN",
            Notes: "Flete Monterrey - Guadalajara"
        );

        var res = await service.CreateInvoiceAsync(req);

        res.IsSuccess.Should().BeTrue();
        res.Value.InvoiceFolio.Should().Be("FAC-2026-08811");
        res.Value.OutstandingBalance.Should().Be(78500.0m);
        res.Value.OverdueDays.Should().Be(0);

        var saved = await _dbContext.AccountsReceivableInvoices.FirstOrDefaultAsync(i => i.InvoiceFolio == "FAC-2026-08811");
        saved.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateForecastAsync_GeneratesFolioAndCalculatesProjectedTotal()
    {
        var service = new CollectionsAndAgingService(_dbContext, _policyProviderMock.Object, _tenantContextMock.Object, NullLogger<CollectionsAndAgingService>.Instance);

        var inv = new AccountsReceivableInvoice
        {
            CompanyId = 1,
            InvoiceFolio = "FAC-2026-09001",
            CustomerId = 302,
            CustomerName = "Walmart México",
            IssuedAtUtc = DateTime.UtcNow.AddDays(-10),
            DueDateUtc = DateTime.UtcNow.AddDays(20),
            TotalAmount = 120000.0m,
            OutstandingBalance = 120000.0m
        };
        _dbContext.AccountsReceivableInvoices.Add(inv);
        await _dbContext.SaveChangesAsync();

        var req = new CreateCollectionForecastRequest(
            CompanyId: 1,
            PeriodDescription: "Corte Semanal Semana 42",
            CutoffDateUtc: DateTime.UtcNow,
            ProjectedPaymentDateUtc: DateTime.UtcNow.AddDays(5),
            Notes: "Proyección cobro corporativo",
            CreatedByUsername: "analista_cobranza",
            InitialInvoiceIds: new List<int> { inv.Id }
        );

        var res = await service.CreateForecastAsync(req);

        res.IsSuccess.Should().BeTrue();
        res.Value.ForecastFolio.Should().StartWith("PRON-");
        res.Value.TotalProjectedAmount.Should().Be(120000.0m);
        res.Value.Details.Should().HaveCount(1);
    }

    [Fact]
    public async Task ReconcileForecastCollectionAsync_UpdatesInvoiceBalanceAndForecastTotals()
    {
        var service = new CollectionsAndAgingService(_dbContext, _policyProviderMock.Object, _tenantContextMock.Object, NullLogger<CollectionsAndAgingService>.Instance);

        var inv = new AccountsReceivableInvoice
        {
            CompanyId = 1,
            InvoiceFolio = "FAC-2026-09002",
            CustomerId = 303,
            CustomerName = "Soriana Hiper",
            IssuedAtUtc = DateTime.UtcNow.AddDays(-20),
            DueDateUtc = DateTime.UtcNow.AddDays(10),
            TotalAmount = 50000.0m,
            PaidAmount = 0m,
            OutstandingBalance = 50000.0m
        };
        _dbContext.AccountsReceivableInvoices.Add(inv);

        var forecast = new CashFlowCollectionForecast
        {
            CompanyId = 1,
            ForecastFolio = "PRON-202610-0002",
            PeriodDescription = "Semana 42",
            CutoffDateUtc = DateTime.UtcNow,
            ProjectedPaymentDateUtc = DateTime.UtcNow.AddDays(2),
            TotalProjectedAmount = 50000.0m,
            TotalCollectedAmount = 0m
        };
        _dbContext.CashFlowCollectionForecasts.Add(forecast);
        await _dbContext.SaveChangesAsync();

        var detail = new CashFlowForecastDetail
        {
            CompanyId = 1,
            CashFlowCollectionForecastId = forecast.Id,
            AccountsReceivableInvoiceId = inv.Id,
            InvoiceFolio = inv.InvoiceFolio,
            CustomerId = inv.CustomerId,
            CustomerName = inv.CustomerName,
            ProjectedAmount = 50000.0m,
            ActualCollectedAmount = 0m,
            Status = ForecastStatus.Proyectado
        };
        _dbContext.CashFlowForecastDetails.Add(detail);
        await _dbContext.SaveChangesAsync();

        var reconcileReq = new ReconcileForecastCollectionRequest(
            ForecastDetailId: detail.Id,
            ActualCollectedAmount: 50000.0m,
            BankReferenceTrackingKey: "SPEI-BBVA-99182374",
            ReconciledByUsername: "tesoreria_central",
            Notes: "Pago recibido íntegro vía transferencia"
        );

        var res = await service.ReconcileForecastCollectionAsync(reconcileReq);

        res.IsSuccess.Should().BeTrue();
        res.Value.Status.Should().Be(ForecastStatus.CobradoTotal);
        res.Value.ActualCollectedAmount.Should().Be(50000.0m);

        var updatedInv = await _dbContext.AccountsReceivableInvoices.FindAsync(inv.Id);
        updatedInv!.OutstandingBalance.Should().Be(0m);
        updatedInv.PaidAmount.Should().Be(50000.0m);

        var updatedForecast = await _dbContext.CashFlowCollectionForecasts.FindAsync(forecast.Id);
        updatedForecast!.TotalCollectedAmount.Should().Be(50000.0m);
        updatedForecast.ComplianceRatePercentage.Should().Be(100.0m);
    }

    [Fact]
    public async Task CloseForecastAsync_Fails_WhenComplianceBelowThreshold()
    {
        var service = new CollectionsAndAgingService(_dbContext, _policyProviderMock.Object, _tenantContextMock.Object, NullLogger<CollectionsAndAgingService>.Instance);

        var forecast = new CashFlowCollectionForecast
        {
            CompanyId = 1,
            ForecastFolio = "PRON-202610-0003",
            PeriodDescription = "Corte Bajo Cumplimiento",
            CutoffDateUtc = DateTime.UtcNow,
            TotalProjectedAmount = 100000.0m,
            TotalCollectedAmount = 40000.0m,
            ComplianceRatePercentage = 40.0m,
            IsClosed = false
        };
        _dbContext.CashFlowCollectionForecasts.Add(forecast);
        await _dbContext.SaveChangesAsync();

        var closeReq = new CloseCollectionForecastRequest(
            ForecastId: forecast.Id,
            ClosedByUsername: "auditor_cobranza",
            ClosingNotes: "Intento de cierre prematuro"
        );

        var res = await service.CloseForecastAsync(closeReq);

        res.IsSuccess.Should().BeFalse();
        res.Error.Should().Contain("es inferior al umbral mínimo de política");
    }

    [Fact]
    public async Task CloseForecastAsync_Succeeds_AndGeneratesSha256DigitalSeal()
    {
        var service = new CollectionsAndAgingService(_dbContext, _policyProviderMock.Object, _tenantContextMock.Object, NullLogger<CollectionsAndAgingService>.Instance);

        var forecast = new CashFlowCollectionForecast
        {
            CompanyId = 1,
            ForecastFolio = "PRON-202610-0004",
            PeriodDescription = "Corte Exitoso",
            CutoffDateUtc = DateTime.UtcNow,
            TotalProjectedAmount = 100000.0m,
            TotalCollectedAmount = 95000.0m,
            ComplianceRatePercentage = 95.0m,
            IsClosed = false
        };
        _dbContext.CashFlowCollectionForecasts.Add(forecast);
        await _dbContext.SaveChangesAsync();

        var closeReq = new CloseCollectionForecastRequest(
            ForecastId: forecast.Id,
            ClosedByUsername: "auditor_cobranza",
            ClosingNotes: "Cierre autorizado satisfactoriamente"
        );

        var res = await service.CloseForecastAsync(closeReq);

        res.IsSuccess.Should().BeTrue();
        res.Value.IsClosed.Should().BeTrue();
        res.Value.DigitalSealSha256.Should().NotBeNullOrWhiteSpace();
        res.Value.DigitalSealSha256.Length.Should().Be(64);
    }

    [Fact]
    public async Task AttachRetailAddendaAsync_DecomposesCustomFields1ToN()
    {
        var service = new CollectionsAndAgingService(_dbContext, _policyProviderMock.Object, _tenantContextMock.Object, NullLogger<CollectionsAndAgingService>.Instance);

        var inv = new AccountsReceivableInvoice
        {
            CompanyId = 1,
            InvoiceFolio = "FAC-2026-09005",
            CustomerId = 304,
            CustomerName = "Liverpool S.A.",
            TotalAmount = 85000.0m,
            OutstandingBalance = 85000.0m
        };
        _dbContext.AccountsReceivableInvoices.Add(inv);
        await _dbContext.SaveChangesAsync();

        var addendaReq = new AttachRetailAddendaRequest(
            AccountsReceivableInvoiceId: inv.Id,
            AddendaType: RetailAddendaType.Liverpool,
            PurchaseOrderNumber: "OC-LIV-88129",
            VendorGlnNumber: "7504000998811",
            DeliveryStoreOrCedisCode: "STORE-109",
            DockAppointmentNumber: "CITA-LIV-099",
            InjectedXmlSnippet: "<addenda></addenda>",
            CustomFields: new Dictionary<string, string>
            {
                ["NumeroDepto"] = "DEPTO-DAMAS-14",
                ["CodigoProveedorLiverpool"] = "PROV-881",
                ["CentroDistribucion"] = "CEDIS-ARCO-NORTE"
            }
        );

        var res = await service.AttachRetailAddendaAsync(addendaReq);

        res.IsSuccess.Should().BeTrue();
        res.Value.Fields.Should().HaveCount(3);
        res.Value.Fields.Should().Contain(f => f.FieldKey == "NumeroDepto" && f.FieldValue == "DEPTO-DAMAS-14");
    }

    [Fact]
    public async Task GetAgingReportSummaryAsync_CalculatesCorrectPortfolioBucketsAndOverdueRatio()
    {
        var service = new CollectionsAndAgingService(_dbContext, _policyProviderMock.Object, _tenantContextMock.Object, NullLogger<CollectionsAndAgingService>.Instance);

        _dbContext.AccountsReceivableInvoices.Add(new AccountsReceivableInvoice
        {
            CompanyId = 1,
            InvoiceFolio = "FAC-AGING-01",
            IssuedAtUtc = DateTime.UtcNow,
            DueDateUtc = DateTime.UtcNow.AddDays(10),
            TotalAmount = 30000.0m,
            OutstandingBalance = 30000.0m
        });

        _dbContext.AccountsReceivableInvoices.Add(new AccountsReceivableInvoice
        {
            CompanyId = 1,
            InvoiceFolio = "FAC-AGING-02",
            IssuedAtUtc = DateTime.UtcNow.AddDays(-45),
            DueDateUtc = DateTime.UtcNow.AddDays(-15),
            TotalAmount = 20000.0m,
            OutstandingBalance = 20000.0m
        });

        await _dbContext.SaveChangesAsync();

        var res = await service.GetAgingReportSummaryAsync();

        res.IsSuccess.Should().BeTrue();
        res.Value.TotalPortfolioBalance.Should().Be(50000.0m);
        res.Value.TotalOverdueBalance.Should().Be(20000.0m);
        res.Value.OverdueRatioPercentage.Should().Be(40.0m);
        res.Value.TotalInvoicesCount.Should().Be(2);
    }
}
