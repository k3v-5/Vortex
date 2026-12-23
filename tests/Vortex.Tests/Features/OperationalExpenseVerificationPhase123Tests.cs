using Vortex.Application.Features.OperationalExpenseVerification.Dtos;
using Vortex.Application.Features.OperationalExpenseVerification.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Tests.Features;

public class OperationalExpenseVerificationPhase123Tests
{
    private static OperationalExpenseVerificationService CreateService(int activeCompanyId = 1)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(activeCompanyId);

        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Phase123_ExpenseVerif_{Guid.NewGuid()}")
            .Options;

        var dbContext = new VortexDbContext(options, tenantMock.Object);

        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        policyProviderMock
            .Setup(p => p.GetPolicy<IOperationalExpenseVerificationPolicy>(1))
            .Returns(new OperationalExpenseVerificationStandardPolicy());
        policyProviderMock
            .Setup(p => p.GetPolicy<IOperationalExpenseVerificationPolicy>(2))
            .Returns(new OperationalExpenseVerificationSpecializedPolicy());

        OperationalExpenseVerificationCatalogSeeder.SeedAsync(dbContext, 1, policyProviderMock.Object).GetAwaiter().GetResult();
        OperationalExpenseVerificationCatalogSeeder.SeedAsync(dbContext, 2, policyProviderMock.Object).GetAwaiter().GetResult();
        return new OperationalExpenseVerificationService(
            dbContext,
            policyProviderMock.Object,
            new CreateExpenseToVerifyVoucherValidator(),
            new RegisterVerifiedExpenseReceiptValidator(),
            new UpsertCfdiAutoKeywordRuleValidator(),
            new CreateYardMovementExpenseTypeValidator(),
            new ConvertPendingBalanceToAgreementValidator());
    }

    [Fact]
    public async Task GetSummaryAsync_ShouldResolveMultiTenantPolicies_ForStandardAndSpecialized()
    {
        var service = CreateService();

        var tcuSummary = await service.GetSummaryAsync(1);
        var rloSummary = await service.GetSummaryAsync(2);

        tcuSummary.IsSuccess.Should().BeTrue();
        tcuSummary.Value!.ActivePolicyCode.Should().Be("POL-EXP-VERIF-STD-01");
        tcuSummary.Value.MaxDaysToVerifyExpense.Should().Be(7);
        tcuSummary.Value.AmountThresholdRequiringSoxHmacMxn.Should().Be(10000m);
        tcuSummary.Value.TotalVouchersCount.Should().BeGreaterThanOrEqualTo(2);

        rloSummary.IsSuccess.Should().BeTrue();
        rloSummary.Value!.ActivePolicyCode.Should().Be("POL-EXP-VERIF-SPEC-Control Interno");
        rloSummary.Value.MaxDaysToVerifyExpense.Should().Be(3);
        rloSummary.Value.AmountThresholdRequiringSoxHmacMxn.Should().Be(3500m);
    }

    [Fact]
    public async Task CreateVoucher_And_BatchGenerate_ShouldPersistVouchersCleanly()
    {
        var service = CreateService();

        var singleResult = await service.CreateVoucherAsync(new CreateExpenseToVerifyVoucherRequest(
            CompanyId: 1,
            EmployeeId: Guid.NewGuid(),
            EmployeeCode: "OP-STD-501",
            EmployeeName: "Carlos Alberto Ríos",
            DriverClassificationB1: "CARRETERA_FULL",
            AssignmentOrderFolio: "OA-STD-2026-0990",
            UnitEcoNumber: "TR-144",
            SettlementReceiptFolio: "LIQ-STD-2026-0510",
            DepositReferenceFolio: "SPEI-STD-771201",
            ExpenseCategory: "GASTO_CARRETERA",
            IsHighwayExpenseB1: true,
            IsYardExpense: false,
            IsTransferB1: false,
            CurrencyCodeB1: "MXN",
            PaymentMethodB1: "SPEI_OPERADOR",
            AdvancedAmount: 6400m,
            RequiresFiscalCfdi: true,
            EfsInvoiceNumber: null,
            Observations: "Anticipo de ruta Monterrey - Manzanillo"));

        singleResult.IsSuccess.Should().BeTrue();
        singleResult.Value!.PendingBalanceAmount.Should().Be(6400m);
        singleResult.Value.Status.Should().Be("PENDIENTE_COMPROBAR");

        var batchResult = await service.BatchGenerateVouchersAsync(new BatchGenerateExpenseVouchersRequest(
            CompanyId: 1,
            BatchSourceType: "CARGA_MASIVA_EFS",
            CurrencyCodeB1: "USD",
            Items:
            [
                new CreateExpenseToVerifyVoucherRequest(
                    1, Guid.NewGuid(), "OP-B1-301", "Mario Villarreal", "TRANSFER_B1",
                    "OA-B1-901", "TR-301", null, "EFS-BATCH-001", "CARGA_MASIVA_EFS",
                    true, false, true, "USD", "TARJETA_EFS", 450m, true, "INV-EFS-901", "Cruces Laredo")
            ],
            RequestedBy: "tesoreria@vortex.mx"));

        batchResult.IsSuccess.Should().BeTrue();
        batchResult.Value.Should().HaveCount(1);
    }

    [Fact]
    public async Task RegisterVerifiedReceipt_ShouldAutoClassifyByKeyword_And_DeductVoucherBalance()
    {
        var service = CreateService();
        var vouchers = await service.GetVouchersAsync(1);
        var targetVoucher = vouchers.Value!.First(v => v.PendingBalanceAmount > 1000m);
        var initialPending = targetVoucher.PendingBalanceAmount;

        var receiptResult = await service.CreateVerifiedReceiptAsync(new RegisterVerifiedExpenseReceiptRequest(
            CompanyId: 1,
            ExpenseToVerifyVoucherId: targetVoucher.Id,
            VendorRfc: "CAP850101AAA",
            VendorName: "CAPUFE Autopistas Federales",
            DocumentType: "CFDI_FACTURA",
            DocumentFolio: "FAC-CAP-2026-99",
            CfdiUuid: "9F112233-4455-6677-8899-AABBCCDDEEFF",
            ConceptDescription: "Peaje telepeaje IAVE autopista Monterrey Nuevo Laredo",
            SubtotalAmount: 1000m,
            VatRatePercent: 16m,
            RetainedVatAmount: 0m,
            IepsOrOtherTaxAmount: 0m,
            IsTaxExempt: false,
            IsFiscalDeductible: true,
            CurrencyCodeB1: "MXN",
            TollBoothTicketNumber: "TCK-IAVE-551",
            SubmittedFromMobileApp: true,
            AuthorizationTokenHmac: null,
            Observations: "Cruce caseta Sabinas"));

        receiptResult.IsSuccess.Should().BeTrue();
        receiptResult.Value!.GeneratedByAutoKeyword.Should().BeTrue();
        receiptResult.Value.MatchedKeywordCategory.Should().Be("CASETAS_Y_PEAJES_CARRETEROS");
        receiptResult.Value.NetVerifiedAmount.Should().Be(1160m);
        receiptResult.Value.Status.Should().Be("AUTORIZADO_CONTABLE");

        var updatedVouchers = await service.GetVouchersAsync(1);
        var updatedVoucher = updatedVouchers.Value!.First(v => v.Id == targetVoucher.Id);
        updatedVoucher.PendingBalanceAmount.Should().Be(initialPending - 1160m);
    }

    [Fact]
    public async Task RegisterVerifiedReceipt_UnderSpecializedPolicy_ShouldRejectMissingUuidOrHmac()
    {
        var service = CreateService(2);
        var vouchers = await service.GetVouchersAsync(2);
        var rloVoucher = vouchers.Value!.First();

        var missingUuidResult = await service.CreateVerifiedReceiptAsync(new RegisterVerifiedExpenseReceiptRequest(
            CompanyId: 2,
            ExpenseToVerifyVoucherId: rloVoucher.Id,
            VendorRfc: "PRO990101AAA",
            VendorName: "Servicios de Maniobra Especializada",
            DocumentType: "CFDI_FACTURA",
            DocumentFolio: "F-100",
            CfdiUuid: null,
            ConceptDescription: "Maniobra de patio",
            SubtotalAmount: 1000m,
            VatRatePercent: 16m,
            RetainedVatAmount: 0m,
            IepsOrOtherTaxAmount: 0m,
            IsTaxExempt: false,
            IsFiscalDeductible: true,
            CurrencyCodeB1: "MXN",
            TollBoothTicketNumber: null,
            SubmittedFromMobileApp: false,
            AuthorizationTokenHmac: null,
            Observations: null));

        missingUuidResult.IsFailure.Should().BeTrue();
        missingUuidResult.ErrorCode.Should().Be("SPEC_UUID_REQUIRED");

        var missingHmacResult = await service.CreateVerifiedReceiptAsync(new RegisterVerifiedExpenseReceiptRequest(
            CompanyId: 2,
            ExpenseToVerifyVoucherId: rloVoucher.Id,
            VendorRfc: "PRO990101AAA",
            VendorName: "Servicios de Maniobra Especializada",
            DocumentType: "CFDI_FACTURA",
            DocumentFolio: "F-101",
            CfdiUuid: "11223344-5566-7788-99AA-BBCCDDEEFF00",
            ConceptDescription: "Maniobra especializada grúa",
            SubtotalAmount: 3200m,
            VatRatePercent: 16m,
            RetainedVatAmount: 0m,
            IepsOrOtherTaxAmount: 0m,
            IsTaxExempt: false,
            IsFiscalDeductible: true,
            CurrencyCodeB1: "MXN",
            TollBoothTicketNumber: null,
            SubmittedFromMobileApp: false,
            AuthorizationTokenHmac: null,
            Observations: null));

        missingHmacResult.IsFailure.Should().BeTrue();
        missingHmacResult.ErrorCode.Should().Be("SPEC_SOX_HMAC_REQUIRED");
    }

    [Fact]
    public async Task ConvertPendingBalanceToAgreement_And_PayInstallment_ShouldUpdateAgreementStatus()
    {
        var service = CreateService(1);
        var vouchers = await service.GetVouchersAsync(1);
        var target = vouchers.Value!.First(v => v.PendingBalanceAmount > 0m && !v.ConvertedToAgreement);

        var convResult = await service.ConvertPendingBalanceToAgreementAsync(new ConvertPendingBalanceToAgreementRequest(
            CompanyId: 1,
            ExpenseToVerifyVoucherId: target.Id,
            DeductionFrequency: "SEMANAL",
            TotalInstallmentsCount: 2,
            ApplyVat: false,
            ChargeToDriverFlag: true,
            AuthorizedByUser: "contraloria@vortex.mx",
            AuthorizationTokenHmac: "AUTH-STD-CONV-991",
            Comments: "Convenio por viáticos no comprobados"));

        convResult.IsSuccess.Should().BeTrue();
        convResult.Value!.TotalInstallmentsCount.Should().Be(2);
        convResult.Value.Status.Should().Be("VIGENTE");

        var pay1 = await service.CreateAgreementInstallmentPaymentAsync(convResult.Value.Id, 1, "nomina@vortex.mx");
        pay1.IsSuccess.Should().BeTrue();
        pay1.Value!.PaidInstallmentsCount.Should().Be(1);

        var pay2 = await service.CreateAgreementInstallmentPaymentAsync(convResult.Value.Id, 1, "nomina@vortex.mx");
        pay2.IsSuccess.Should().BeTrue();
        pay2.Value!.Status.Should().Be("LIQUIDADO");
        pay2.Value.RemainingBalanceAmount.Should().Be(0m);
    }

    [Fact]
    public async Task Phase123_LookupsAndBrowsers_ShouldBeRegisteredInModularEngines()
    {
        var sqlMock = new Mock<Vortex.Application.Contracts.ISqlProcedureExecutor>();
        var lookupService = new DynamicLookupService(sqlMock.Object);
        var browserService = new DynamicBrowserService(sqlMock.Object);

        string[] expectedLookups =
        [
            "pick-gastos-comprobar",
            "pick-gastos-comprobar-b1",
            "pick-gastos-comprobar-patio",
            "pick-gastos-comprobados",
            "pick-trabajador-gastos-comprobar",
            "pick-palabras-clave-gastos-comprobados-automaticos",
            "pick-tipo-gasto-patio"
        ];

        foreach (var key in expectedLookups)
        {
            var meta = await lookupService.GetMetadataAsync(key);
            meta.IsSuccess.Should().BeTrue($"el lookup {key} debe estar registrado");
        }

        string[] expectedBrowsers =
        [
            "brw-conciliacion-cfdi-gastos",
            "brw-informe-viaticos",
            "brw-saldo-de-viaticos-a-convenio",
            "compobacion-gastos-autoriza",
            "compobacion-gastos-autoriza-1",
            "compobacion-gastos-autoriza-b1"
        ];

        foreach (var key in expectedBrowsers)
        {
            var meta = await browserService.GetMetadataAsync(key);
            meta.IsSuccess.Should().BeTrue($"el browser {key} debe estar registrado");
        }
    }
}
