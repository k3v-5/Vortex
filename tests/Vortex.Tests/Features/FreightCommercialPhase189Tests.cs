using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.CommercialAgreements.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class FreightCommercialPhase189Tests
{
    private static VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var tenantContextMock = new Mock<ITenantContext>();
        tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(1);

        return new VortexDbContext(options, tenantContextMock.Object);
    }

    private static (FreightCommercialService service, VortexDbContext dbContext) CreateTestSetup(string dbName, int companyId = 1)
    {
        var db = CreateInMemoryDbContext(dbName);
        var tenantContextMock = new Mock<ITenantContext>();
        tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(companyId);

        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        policyProviderMock.Setup(p => p.GetPolicy<IFreightCommercialPolicy>(1))
            .Returns(new DefaultFreightCommercialPolicy());
        policyProviderMock.Setup(p => p.GetPolicy<IFreightCommercialPolicy>(2))
            .Returns(new StrictProfileFreightCommercialPolicy());

        var service = new FreightCommercialService(
            db,
            tenantContextMock.Object,
            policyProviderMock.Object,
            NullLogger<FreightCommercialService>.Instance
        );

        return (service, db);
    }

    [Fact]
    public async Task GetKpisAsync_ShouldReturnValidMetrics()
    {
        var (service, db) = CreateTestSetup("Phase189_Kpis");

        db.CommercialAgreements.Add(new CommercialAgreement
        {
            CompanyId = 1,
            AgreementFolio = "CONV-2026-001",
            CustomerName = "Logística Internacional del Norte",
            Status = "VIGENTE"
        });

        db.CustomerFreightDeposits.Add(new CustomerFreightDeposit
        {
            CompanyId = 1,
            DepositFolio = "DEP-2026-001",
            CustomerName = "Logística Internacional del Norte",
            TotalDepositAmountMxn = 150000m,
            AvailableBalanceMxn = 150000m,
            Status = "DISPONIBLE"
        });

        await db.SaveChangesAsync();

        var result = await service.GetKpisAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.ActiveAgreementsCount.Should().Be(1);
        result.Value.TotalAvailableDepositsMxn.Should().Be(150000m);
    }

    [Fact]
    public async Task CreateAgreementProductAsync_ShouldSaveProductSuccessfully()
    {
        var (service, db) = CreateTestSetup("Phase189_Product");

        var req = new CreateCommercialAgreementProductRequest(
            CommercialAgreementId: 10,
            ProductCode: "PROD-ACERO",
            ProductName: "Rollos de Acero Calibre 12",
            SatProductCode: "78101802",
            CargoSector: "GENERAL",
            TemperatureControl: "SECO",
            AgreedUnitRateMxn: 18500.00m,
            BillingUnit: "VIAJE",
            RequiresCofeprisPermit: false,
            Notes: "Carga pesada plataforma 48ft"
        );

        var result = await service.CreateAgreementProductAsync(req);

        result.IsSuccess.Should().BeTrue();
        result.Value!.ProductCode.Should().Be("PROD-ACERO");
        result.Value.AgreedUnitRateMxn.Should().Be(18500.00m);

        var entity = await db.CommercialAgreementProducts.FirstOrDefaultAsync(p => p.ProductCode == "PROD-ACERO");
        entity.Should().NotBeNull();
        entity!.ProductName.Should().Be("Rollos de Acero Calibre 12");
    }

    [Fact]
    public async Task CreateAgreementAddendumAsync_ShouldRecordAddendum()
    {
        var (service, db) = CreateTestSetup("Phase189_Addendum");

        var req = new CreateCommercialAgreementAddendumFolioRequest(
            CommercialAgreementId: 5,
            FolioNumber: "ADENDA-2026-01",
            AddendumDescription: "Ajuste inflacionario semestral",
            AddendumVersion: 2,
            EffectiveStartDateUtc: DateTime.UtcNow,
            EffectiveEndDateUtc: DateTime.UtcNow.AddMonths(6),
            AdjustedFuelBasePriceMxn: 25.50m,
            GeneralRateAdjustmentPercentage: 4.5m,
            Status: "VIGENTE"
        );

        var result = await service.CreateAgreementAddendumAsync(req);

        result.IsSuccess.Should().BeTrue();
        result.Value!.FolioNumber.Should().Be("ADENDA-2026-01");
        result.Value.AddendumVersion.Should().Be(2);
    }

    [Fact]
    public async Task EvaluateAgreementApprovalAsync_WhenMarginIsLow_RequiresGeneralManagerApproval()
    {
        var (service, db) = CreateTestSetup("Phase189_Approval");

        db.CommercialAgreements.Add(new CommercialAgreement
        {
            Id = 20,
            CompanyId = 1,
            AgreementFolio = "CONV-MARGIN-LOW",
            CustomerName = "Comercializadora de Granos",
            Status = "OBSERVADO"
        });
        await db.SaveChangesAsync();

        var req = new EvaluateAgreementApprovalRequest(
            CommercialAgreementId: 20,
            AgreementFolio: "CONV-MARGIN-LOW",
            CustomerName: "Comercializadora de Granos",
            AgreedFreightRateMxn: 12000.00m,
            TargetProfitMarginPercentage: 11.5m, 
            Decision: "APROBADO",
            ReviewerComments: "Aprobado por volumen estratégico"
        );

        var result = await service.EvaluateAgreementApprovalAsync(req);

        result.IsSuccess.Should().BeTrue();
        result.Value!.ApprovalLevelRequired.Should().Be("DIRECCION_GENERAL");
        result.Value.Decision.Should().Be("APROBADO");

        var agreement = await db.CommercialAgreements.FindAsync(20);
        agreement!.Status.Should().Be("VIGENTE");
    }

    [Fact]
    public async Task CreateCustomerDepositAsync_ShouldInitializeWithFullAvailableBalance()
    {
        var (service, db) = CreateTestSetup("Phase189_Deposit");

        var req = new CreateCustomerFreightDepositRequest(
            DepositFolio: "DEP-CUST-880",
            CustomerId: 301,
            CustomerName: "Aceros y Perfiles Monterrey",
            CustomerRfc: "APM980101XYZ",
            DepositType: "GARANTIA_OPERATIVA",
            BankAccountName: "BBVA Bancomer Concentradora 0192",
            BankReferenceTrackingCode: "SPEI-99882211",
            PaymentMethod: "TRANSFERENCIA_SPEI",
            Currency: "MXN",
            TotalDepositAmountMxn: 80000.00m,
            DepositDateUtc: DateTime.UtcNow,
            Notes: "Garantía de crédito 30 días"
        );

        var result = await service.CreateCustomerDepositAsync(req);

        result.IsSuccess.Should().BeTrue();
        result.Value!.DepositFolio.Should().Be("DEP-CUST-880");
        result.Value.TotalDepositAmountMxn.Should().Be(80000.00m);
        result.Value.AvailableBalanceMxn.Should().Be(80000.00m);
        result.Value.Status.Should().Be("DISPONIBLE");
    }

    [Fact]
    public async Task CreateDepositRefundAsync_WhenAmountExceedsAvailableBalance_ShouldFail()
    {
        var (service, db) = CreateTestSetup("Phase189_Refund_Exceed");

        var deposit = new CustomerFreightDeposit
        {
            Id = 50,
            CompanyId = 1,
            DepositFolio = "DEP-50",
            CustomerId = 12,
            CustomerName = "Cliente Prueba",
            TotalDepositAmountMxn = 50000.00m,
            AvailableBalanceMxn = 20000.00m,
            AppliedAmountMxn = 30000.00m,
            Status = "PARCIALMENTE_APLICADO"
        };
        db.CustomerFreightDeposits.Add(deposit);
        await db.SaveChangesAsync();

        var req = new CreateCustomerFreightDepositRefundRequest(
            CustomerFreightDepositId: 50,
            RefundFolio: "REF-50-EXC",
            CustomerId: 12,
            CustomerName: "Cliente Prueba",
            RefundAmountMxn: 25000.00m, 
            SourceBankAccountName: "BBVA Bancomer 0192",
            CustomerDestinationAccountClabe: "012180001234567890",
            SpeiTrackingKey: "SPEI-REF-01",
            RefundReason: "TERMINACION_CONTRATO"
        );

        var result = await service.CreateDepositRefundAsync(req);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("supera el saldo disponible");
    }

    [Fact]
    public async Task CreateCreditNoteAsync_WhenAmountIsHigh_RequiresDualApproval()
    {
        var (service, db) = CreateTestSetup("Phase189_CreditNote_Dual");

        var req = new CreateCommercialFreightCreditNoteRequest(
            CreditNoteFolio: "NC-2026-0044",
            Serie: "NC",
            CustomerId: 99,
            CustomerName: "Industrial Minera México",
            CustomerRfc: "IMM850512AAA",
            ReasonId: 3,
            ReasonCode: "BONIF_VOL",
            ReasonDescription: "Bonificación anual por cumplimiento de metas de volumen",
            RelatedInvoiceId: 440,
            RelatedInvoiceFolio: "FAC-TR-440",
            SubtotalMxn: 30000.00m,
            VatAmountMxn: 4800.00m,
            RetentionVatAmountMxn: 1200.00m,
            TotalAmountMxn: 33600.00m 
        );

        var result = await service.CreateCreditNoteAsync(req);

        result.IsSuccess.Should().BeTrue();
        result.Value!.RequiresDualApproval.Should().BeTrue();
        result.Value.AvailableBalanceMxn.Should().Be(33600.00m);
    }

    [Fact]
    public async Task CreatePaymentApplicationAsync_ShouldAmortizeDepositBalanceCorrectly()
    {
        var (service, db) = CreateTestSetup("Phase189_PaymentApp");

        var deposit = new CustomerFreightDeposit
        {
            Id = 70,
            CompanyId = 1,
            DepositFolio = "DEP-APP-70",
            CustomerId = 44,
            CustomerName = "Bebidas Mundiales",
            TotalDepositAmountMxn = 100000.00m,
            AvailableBalanceMxn = 100000.00m,
            AppliedAmountMxn = 0m,
            Status = "DISPONIBLE"
        };
        db.CustomerFreightDeposits.Add(deposit);
        await db.SaveChangesAsync();

        var req = new CreateFreightInvoicePaymentApplicationRequest(
            ApplicationFolio: "APP-PAY-2026-001",
            CustomerId: 44,
            CustomerName: "Bebidas Mundiales",
            SourceType: "DEPOSITO_BANCARIO",
            SourceDepositId: 70,
            SourceCreditNoteId: null,
            SourceFolio: "DEP-APP-70",
            TotalAppliedAmountMxn: 45000.00m,
            ApplicationDateUtc: DateTime.UtcNow,
            BankReferenceTrackingCode: "SPEI-APP-001",
            Notes: "Aplicación a dos facturas de flete",
            Details: new List<CreateFreightInvoicePaymentApplicationDetailRequest>
            {
                new(FreightInvoiceId: 101, InvoiceFolio: "FAC-A-101", InvoiceFiscalUuid: "UUID-101", PreviousInvoiceBalanceMxn: 25000.00m, AppliedAmountMxn: 25000.00m, InstallmentNumber: 1),
                new(FreightInvoiceId: 102, InvoiceFolio: "FAC-A-102", InvoiceFiscalUuid: "UUID-102", PreviousInvoiceBalanceMxn: 30000.00m, AppliedAmountMxn: 20000.00m, InstallmentNumber: 1)
            }
        );

        var result = await service.CreatePaymentApplicationAsync(req);

        result.IsSuccess.Should().BeTrue();
        result.Value!.TotalAppliedAmountMxn.Should().Be(45000.00m);
        result.Value.Details.Should().HaveCount(2);

        var updatedDeposit = await db.CustomerFreightDeposits.FindAsync(70);
        updatedDeposit!.AvailableBalanceMxn.Should().Be(55000.00m);
        updatedDeposit.AppliedAmountMxn.Should().Be(45000.00m);
        updatedDeposit.Status.Should().Be("PARCIALMENTE_APLICADO");
    }

    [Fact]
    public async Task StrictProfilePolicy_ShouldEnforceStricterThresholds()
    {
        var (service, db) = CreateTestSetup("Phase189_SpecializedPolicy", companyId: 2);

        var req = new CreateCommercialFreightCreditNoteRequest(
            CreditNoteFolio: "NC-SPEC-01",
            Serie: "NC",
            CustomerId: 77,
            CustomerName: "Cliente Especializado",
            CustomerRfc: "CES990101XYZ",
            ReasonId: 1,
            ReasonCode: "DESCTO",
            ReasonDescription: "Descuento comercial",
            RelatedInvoiceId: null,
            RelatedInvoiceFolio: string.Empty,
            SubtotalMxn: 12000.00m,
            VatAmountMxn: 1920.00m,
            RetentionVatAmountMxn: 480.00m,
            TotalAmountMxn: 13440.00m 
        );

        var result = await service.CreateCreditNoteAsync(req);

        result.IsSuccess.Should().BeTrue();
        result.Value!.RequiresDualApproval.Should().BeTrue();
    }
}
