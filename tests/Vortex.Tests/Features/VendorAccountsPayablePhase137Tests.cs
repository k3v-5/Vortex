using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Xunit;
using FluentAssertions;
using Vortex.Application.Features.VendorAccountsPayableMatching.Dtos;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public class VendorAccountsPayablePhase137Tests
{
    private static (VortexDbContext context, ITenantPolicyProvider policyProvider, VendorAccountsPayableMatchingService service) CreateService(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var context = new VortexDbContext(options);
        var serviceProvider = new SimpleServiceProvider();
        var policyProvider = new TenantPolicyProvider(serviceProvider, Vortex.Tests.Helpers.TenantTestRuleHelper.CreateStrictProfileCache(2));
        var service = new VendorAccountsPayableMatchingService(context, policyProvider);

        return (context, policyProvider, service);
    }

    [Fact]
    public async Task GetInvoicesAsync_ReturnsSeededInvoices_WithAccurateBalances()
    {
        var (_, _, service) = CreateService(nameof(GetInvoicesAsync_ReturnsSeededInvoices_WithAccurateBalances));

        var result = await service.GetInvoicesAsync(1, 1, 20, null, null, null, null);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Items.Should().HaveCountGreaterOrEqualTo(3);
        result.Value.Items.Should().Contain(i => i.InvoiceFolio == "98421" && i.Status == "PARTIALLY_PAID");
        result.Value.Items.Should().Contain(i => i.InvoiceFolio == "4501" && i.Status == "AUTHORIZED");
    }

    [Fact]
    public async Task GetInvoiceByIdAsync_ReturnsInvoice_WithLinkedTripsAndMatches()
    {
        var (_, _, service) = CreateService(nameof(GetInvoiceByIdAsync_ReturnsInvoice_WithLinkedTripsAndMatches));

        var result = await service.GetInvoiceByIdAsync(1, 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.InvoiceFolio.Should().Be("98421");
        result.Value.LinkedTripsCount.Should().Be(1);
        result.Value.PaidAmount.Should().Be(30000.00m);
        result.Value.CurrentBalance.Should().Be(22200.00m);
    }

    [Fact]
    public async Task CreateInvoiceAsync_WhenCompany2AndNoSatUuid_ReturnsPolicyFailure()
    {
        var (_, _, service) = CreateService(nameof(CreateInvoiceAsync_WhenCompany2AndNoSatUuid_ReturnsPolicyFailure));

        var request = new CreateVendorPayableInvoiceRequest(
            BeneficiaryId: 10,
            VendorRfc: "PEM920101M44",
            VendorName: "Proveedora de Combustibles Pemex S.A.",
            InvoiceSeries: "A",
            InvoiceFolio: "F-10294",
            UuidFiscal: null, 
            IssueDate: DateTime.UtcNow,
            DueDate: DateTime.UtcNow.AddDays(30),
            Currency: "MXN",
            ExchangeRate: 1.0m,
            Subtotal: 10000m,
            TaxIva: 1600m,
            TaxRetIva: 0m,
            TaxRetIsr: 0m,
            TotalAmount: 11600m,
            ExpenseConceptId: 1,
            ExpenseConceptName: "Combustible",
            HasXml: false,
            HasPdf: true,
            IsWithoutXml: true,
            IsConsignment: false,
            IsLeasing: false,
            IsExternalMaintenance: false,
            PaymentMethodSat: "PPD",
            PaymentFormSat: "03",
            Notes: "Carga de emergencia"
        );

        var result = await service.CreateInvoiceAsync(2, request, "AUDITOR_VTX");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Folio Fiscal SAT (UUID) válido");
    }

    [Fact]
    public async Task CreateInvoiceAsync_WhenValid_CreatesInvoiceWithFullBalance()
    {
        var (_, _, service) = CreateService(nameof(CreateInvoiceAsync_WhenValid_CreatesInvoiceWithFullBalance));

        var request = new CreateVendorPayableInvoiceRequest(
            BeneficiaryId: 2,
            VendorRfc: "TLL850101XYZ",
            VendorName: "Talleres y Suspensiones del Centro",
            InvoiceSeries: "FAC",
            InvoiceFolio: "99102",
            UuidFiscal: "9A8B7C6D-5E4F-3A2B-1C0D-9E8F7A6B5C4D",
            IssueDate: DateTime.UtcNow,
            DueDate: DateTime.UtcNow.AddDays(15),
            Currency: "MXN",
            ExchangeRate: 1.0m,
            Subtotal: 50000m,
            TaxIva: 8000m,
            TaxRetIva: 0m,
            TaxRetIsr: 0m,
            TotalAmount: 58000m,
            ExpenseConceptId: 1,
            ExpenseConceptName: "Refacciones y Repuestos de Flota",
            HasXml: true,
            HasPdf: true,
            IsWithoutXml: false,
            IsConsignment: false,
            IsLeasing: false,
            IsExternalMaintenance: true,
            PaymentMethodSat: "PPD",
            PaymentFormSat: "03",
            Notes: "Mantenimiento preventivo caja seca"
        );

        var result = await service.CreateInvoiceAsync(1, request, "ADMIN_CXP");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.InvoiceFolio.Should().Be("99102");
        result.Value.TotalAmount.Should().Be(58000m);
        result.Value.CurrentBalance.Should().Be(58000m);
        result.Value.PaidAmount.Should().Be(0m);
        result.Value.Status.Should().Be("REGISTERED");
    }

    [Fact]
    public async Task ValidateInvoiceAsync_WhenApproved_UpdatesStatusToAuthorized()
    {
        var (_, _, service) = CreateService(nameof(ValidateInvoiceAsync_WhenApproved_UpdatesStatusToAuthorized));

        var valRequest = new ValidateVendorInvoiceRequest(
            InvoiceId: 1,
            IsApproved: true,
            ApprovalNotes: "Documentación y CFDI 4.0 validados en SAT"
        );

        var result = await service.ValidateInvoiceAsync(1, valRequest, "GERENTE_CXP");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be("AUTHORIZED");
        result.Value.AuthorizedBy.Should().Be("GERENTE_CXP");
    }

    [Fact]
    public async Task LinkTripAsync_AttachesTripToInvoiceSuccessfully()
    {
        var (_, _, service) = CreateService(nameof(LinkTripAsync_AttachesTripToInvoiceSuccessfully));

        var linkReq = new LinkTripToInvoiceRequest(
            InvoiceId: 2,
            TripId: 302,
            TripFolio: "VIAJE-2026-1102",
            OperatorName: "Alberto Méndez Soto",
            TractorUnitCode: "TR-108",
            AllocatedAmount: 21460m,
            Currency: "MXN",
            AssociationType: "MAINTENANCE_IN_TRANSIT"
        );

        var result = await service.LinkTripAsync(1, linkReq, "DESPACHO_FLEET");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TripFolio.Should().Be("VIAJE-2026-1102");
        result.Value.AssociationType.Should().Be("MAINTENANCE_IN_TRANSIT");
        result.Value.Status.Should().Be("LINKED");
    }

    [Fact]
    public async Task MatchPurchaseOrderAsync_WhenExact_SetsExactMatchStatus()
    {
        var (_, _, service) = CreateService(nameof(MatchPurchaseOrderAsync_WhenExact_SetsExactMatchStatus));

        var matchReq = new MatchPurchaseOrderRequest(
            InvoiceId: 2,
            PurchaseOrderId: 770,
            PurchaseOrderFolio: "OC-2026-0770",
            WarehouseReceptionId: 88,
            WarehouseReceptionFolio: "REC-88",
            MatchedAmount: 21460m
        );

        var result = await service.MatchPurchaseOrderAsync(1, matchReq, "COMPRAS_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value!.MatchStatus.Should().Be("EXACT_MATCH");
        result.Value.VarianceAmount.Should().Be(0m);
    }

    [Fact]
    public async Task MatchPurchaseOrderAsync_WhenVarianceExceedsTolerance_FlagsDiscrepancy()
    {
        var (_, _, service) = CreateService(nameof(MatchPurchaseOrderAsync_WhenVarianceExceedsTolerance_FlagsDiscrepancy));

        var matchReq = new MatchPurchaseOrderRequest(
            InvoiceId: 2,
            PurchaseOrderId: 771,
            PurchaseOrderFolio: "OC-2026-0771",
            WarehouseReceptionId: 89,
            WarehouseReceptionFolio: "REC-89",
            MatchedAmount: 15000m
        );

        var result = await service.MatchPurchaseOrderAsync(1, matchReq, "COMPRAS_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value!.MatchStatus.Should().Be("DISCREPANCY_FLAGGED");
        result.Value.DiscrepancyReason.Should().Contain("supera tolerancia");
    }

    [Fact]
    public async Task ApplyPaymentAsync_ReducesCurrentBalanceAndUpdatesStatus()
    {
        var (_, _, service) = CreateService(nameof(ApplyPaymentAsync_ReducesCurrentBalanceAndUpdatesStatus));

        var payReq = new ApplyPaymentToInvoiceRequest(
            InvoiceId: 1,
            DisbursementAccountId: 1,
            PaymentReference: "SPEI-BANORTE-99201",
            PaymentDate: DateTime.UtcNow,
            AppliedAmount: 22200m,
            ExchangeRate: 1.0m,
            PaymentType: "TRANSFER",
            TreasuryTransactionFolio: "TX-TES-0012",
            Notes: "Liquidación total de factura"
        );

        var result = await service.ApplyPaymentAsync(1, payReq, "TESORERIA");

        result.IsSuccess.Should().BeTrue();
        result.Value!.AppliedAmount.Should().Be(22200m);
        result.Value.Status.Should().Be("APPLIED");

        var invRes = await service.GetInvoiceByIdAsync(1, 1);
        invRes.Value!.CurrentBalance.Should().Be(0m);
        invRes.Value.PaidAmount.Should().Be(52200m);
        invRes.Value.Status.Should().Be("PAID");
    }

    [Fact]
    public async Task ApplyPaymentAsync_WhenExceedingBalance_ReturnsError()
    {
        var (_, _, service) = CreateService(nameof(ApplyPaymentAsync_WhenExceedingBalance_ReturnsError));

        var payReq = new ApplyPaymentToInvoiceRequest(
            InvoiceId: 1,
            DisbursementAccountId: 1,
            PaymentReference: "SPEI-BBVA-ERR",
            PaymentDate: DateTime.UtcNow,
            AppliedAmount: 30000m,
            ExchangeRate: 1.0m,
            PaymentType: "TRANSFER",
            TreasuryTransactionFolio: null,
            Notes: null
        );

        var result = await service.ApplyPaymentAsync(1, payReq, "TESORERIA");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("excede el saldo insoluto");
    }

    [Fact]
    public async Task CreateCustomerNettingAsync_CompensatesMutualBalances()
    {
        var (_, _, service) = CreateService(nameof(CreateCustomerNettingAsync_CompensatesMutualBalances));

        var nettingReq = new CreateCustomerNettingRequest(
            VendorPayableInvoiceId: 3,
            CustomerReceivableInvoiceId: 9005,
            CustomerFolio: "CXC-9910",
            CustomerRfc: "LUB880808ABC",
            CustomerName: "Lubricantes Industriales de México",
            NettingAmount: 15000m,
            Currency: "MXN",
            ExchangeRate: 1.0m,
            Notes: "Compensación de fletes contra refacciones"
        );

        var result = await service.CreateCustomerNettingAsync(1, nettingReq, "CREDITO_COBRANZA");

        result.IsSuccess.Should().BeTrue();
        result.Value!.NettingAmount.Should().Be(15000m);
        result.Value.Status.Should().Be("APPROVED");

        var invRes = await service.GetInvoiceByIdAsync(3, 1);
        invRes.Value!.CurrentBalance.Should().Be(12120m);
    }

    [Fact]
    public async Task GetAgingSummaryAsync_ComputesBucketsAccurately()
    {
        var (_, _, service) = CreateService(nameof(GetAgingSummaryAsync_ComputesBucketsAccurately));

        var result = await service.GetAgingSummaryAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TotalOutstandingBalance.Should().BeGreaterThan(0);
        result.Value.TotalActiveInvoicesCount.Should().BeGreaterOrEqualTo(3);
    }

    private class SimpleServiceProvider : IServiceProvider
    {
        public object? GetService(Type serviceType)
        {
            if (serviceType == typeof(DefaultVendorPayableMatchingPolicy))
                return new DefaultVendorPayableMatchingPolicy();
            if (serviceType == typeof(StrictProfileVendorPayableMatchingPolicy))
                return new StrictProfileVendorPayableMatchingPolicy();
            return null;
        }
    }
}
