using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.AdvancedBilling.DTOs;
using Vortex.Application.Features.AdvancedBilling.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;

namespace Vortex.Tests.Features;

public class AdvancedBillingPhase161Tests
{
    private readonly VortexDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly AdvancedBillingService _service;

    public AdvancedBillingPhase161Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"AdvancedBillingDb_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new MockTenantContext(companyId: 1);

        var services = new ServiceCollection();
        services.AddTransient<DefaultAdvancedBillingPolicy>();
        services.AddTransient<StrictProfileAdvancedBillingPolicy>();
        var sp = services.BuildServiceProvider();

        _policyProvider = new TenantPolicyProvider(sp);
        _context = new VortexDbContext(options, _tenantContext);
        _service = new AdvancedBillingService(_context, _tenantContext, _policyProvider);
    }

    [Fact]
    public void DefaultPolicy_ValidateTaxRetention_ShouldPassOnExact4PercentIva()
    {
        var policy = new DefaultAdvancedBillingPolicy();

        var result = policy.ValidateTaxRetention("GENERAL", 10000m, 400m, 0m);

        result.IsValid.Should().BeTrue();
        result.Reason.Should().Contain("conformes");
    }

    [Fact]
    public void DefaultPolicy_ValidateTaxRetention_ShouldFailOnDiscrepancy()
    {
        var policy = new DefaultAdvancedBillingPolicy();

        var result = policy.ValidateTaxRetention("GENERAL", 10000m, 200m, 0m);

        result.IsValid.Should().BeFalse();
        result.Reason.Should().Contain("Discrepancia en retención de IVA");
    }

    [Fact]
    public void SpecializedPolicy_ValidateTaxRetention_ResicoRequiresIsrRetention()
    {
        var policy = new StrictProfileAdvancedBillingPolicy();

        var valid = policy.ValidateTaxRetention("RESICO_626", 20000m, 800m, 250m);
        valid.IsValid.Should().BeTrue();

        var invalid = policy.ValidateTaxRetention("RESICO_626", 20000m, 800m, 0m);
        invalid.IsValid.Should().BeFalse();
        invalid.Reason.Should().Contain("RESICO Estricto");
    }

    [Fact]
    public void Policy_ValidateCancellationMotive_RequiresReplacementUuidForMotive01()
    {
        var policy = new DefaultAdvancedBillingPolicy();

        var invalid = policy.ValidateCancellationMotive("01", null);
        invalid.IsValid.Should().BeFalse();
        invalid.Reason.Should().Contain("requiere un UUID fiscal de sustitución");

        var valid = policy.ValidateCancellationMotive("01", "A0123456-B890-CDEF-1234-567890ABCDEF");
        valid.IsValid.Should().BeTrue();

        var valid02 = policy.ValidateCancellationMotive("02", null);
        valid02.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Policy_ValidateCreditDaysExceeded_DetectsOverdueBalance()
    {
        var policy = new DefaultAdvancedBillingPolicy();

        var valid = policy.ValidateCreditDaysExceeded(30, 50000m);
        valid.IsValid.Should().BeTrue();

        var invalid = policy.ValidateCreditDaysExceeded(60, 50000m);
        invalid.IsValid.Should().BeFalse();
        invalid.Reason.Should().Contain("excede el plazo máximo de crédito");
    }

    [Fact]
    public void Policy_ValidateBatchInvoicingThreshold_EnforcesMaxOrders()
    {
        var policy = new DefaultAdvancedBillingPolicy();

        var valid = policy.ValidateBatchInvoicingThreshold(30, 450000m);
        valid.IsValid.Should().BeTrue();

        var invalid = policy.ValidateBatchInvoicingThreshold(55, 750000m);
        invalid.IsValid.Should().BeFalse();
        invalid.Reason.Should().Contain("No se permite consolidar más de 50 pedidos");
    }

    [Fact]
    public void CreateBillingInvoiceRequestValidator_ShouldDetectInvalidRfcAndTotals()
    {
        var validator = new CreateBillingInvoiceRequestValidator();

        var invalidReq = new CreateBillingInvoiceRequest(
            Series: "F",
            Folio: "1001",
            ClientId: 1,
            ClientRfc: "INVALID", 
            ClientBusinessName: "Empresa de Prueba",
            PaymentMethod: "INVALID_PPD",
            PaymentForm: "03",
            CfdiUse: "G03",
            Currency: "MXN",
            ExchangeRate: 1.0m,
            SubtotalAmount: -100m, 
            VatAmount: 0m,
            RetentionVatAmount: 0m,
            RetentionIsrAmount: 0m,
            TotalAmount: 0m, 
            Notes: null,
            Items: null,
            ShippingOrderIds: null
        );

        var result = validator.Validate(invalidReq);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ClientRfc");
        result.Errors.Should().Contain(e => e.PropertyName == "PaymentMethod");
        result.Errors.Should().Contain(e => e.PropertyName == "SubtotalAmount");
    }

    [Fact]
    public void CancelInvoiceSatRequestValidator_ShouldRejectInvalidMotive()
    {
        var validator = new CancelInvoiceSatRequestValidator();

        var invalidReq = new CancelInvoiceSatRequest(
            InvoiceId: 1,
            CancellationMotive: "99", 
            ReplacementUuid: null,
            RequestedBy: "USR1",
            Notes: "Cancelación"
        );

        var result = validator.Validate(invalidReq);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "CancellationMotive");
    }

    [Fact]
    public async Task Service_CreateInvoiceAsync_ShouldSucceedAndPersistPrefactura()
    {
        var request = new CreateBillingInvoiceRequest(
            Series: "F",
            Folio: "1001",
            ClientId: 10,
            ClientRfc: "XAXX010101000",
            ClientBusinessName: "VORTEX TRANSPORTES SA DE CV",
            PaymentMethod: "PPD",
            PaymentForm: "99",
            CfdiUse: "G03",
            Currency: "MXN",
            ExchangeRate: 1.0m,
            SubtotalAmount: 10000m,
            VatAmount: 1600m,
            RetentionVatAmount: 400m,
            RetentionIsrAmount: 0m,
            TotalAmount: 11200m,
            Notes: "Factura inicial",
            Items: new List<CreateInvoiceItemRequest>
            {
                new("78101800", "E48", "Servicio flete CDMX-MTY", 1m, 10000m, 1600m, 400m, 0m)
            },
            ShippingOrderIds: new List<int> { 501, 502 }
        );

        var result = await _service.CreateInvoiceAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Status.Should().Be("PREFACTURA");
        result.Value.TotalAmount.Should().Be(11200m);
        result.Value.Items.Should().HaveCount(1);
        result.Value.OrderLinks.Should().HaveCount(2);

        var dbInvoice = await _context.BillingInvoiceMasters.FindAsync(result.Value.Id);
        dbInvoice.Should().NotBeNull();
        dbInvoice!.Folio.Should().Be("1001");
    }

    [Fact]
    public async Task Service_StampInvoiceAsync_ShouldAssignUuidAndRegisterInVault()
    {
        var invoiceResult = await _service.CreateInvoiceAsync(new CreateBillingInvoiceRequest(
            Series: "F", Folio: "2001", ClientId: 20, ClientRfc: "XAXX010101000",
            ClientBusinessName: "Logistica Express", PaymentMethod: "PPD", PaymentForm: "99",
            CfdiUse: "G03", Currency: "MXN", ExchangeRate: 1.0m, SubtotalAmount: 20000m,
            VatAmount: 3200m, RetentionVatAmount: 800m, RetentionIsrAmount: 0m, TotalAmount: 22400m,
            Notes: null, Items: null, ShippingOrderIds: null
        ));

        var stamped = await _service.StampInvoiceAsync(invoiceResult.Value.Id);

        stamped.IsSuccess.Should().BeTrue();
        stamped.Value.Status.Should().Be("TIMBRADA");
        stamped.Value.FiscalUuid.Should().NotBeNullOrEmpty();
        stamped.Value.StampedAtUtc.Should().NotBeNull();
        stamped.Value.PacAuthorizationNumber.Should().StartWith("PAC-");

        var vaultDoc = await _context.BillingVaultDocuments
            .FirstOrDefaultAsync(v => v.FiscalUuid == stamped.Value.FiscalUuid);
        vaultDoc.Should().NotBeNull();
        vaultDoc!.DocumentType.Should().Be("INGRESO");
        vaultDoc.TotalAmount.Should().Be(22400m);
    }

    [Fact]
    public async Task Service_AddOrdersToInvoiceAsync_ShouldLinkOrders()
    {
        var invoiceResult = await _service.CreateInvoiceAsync(new CreateBillingInvoiceRequest(
            Series: "F", Folio: "3001", ClientId: 30, ClientRfc: "XAXX010101000",
            ClientBusinessName: "Distribuidora Bajio", PaymentMethod: "PPD", PaymentForm: "99",
            CfdiUse: "G03", Currency: "MXN", ExchangeRate: 1.0m, SubtotalAmount: 50000m,
            VatAmount: 8000m, RetentionVatAmount: 2000m, RetentionIsrAmount: 0m, TotalAmount: 56000m,
            Notes: null, Items: null, ShippingOrderIds: new List<int> { 101 }
        ));

        var updated = await _service.CreateOrdersToInvoiceAsync(new AddOrdersToInvoiceRequest(
            InvoiceId: invoiceResult.Value.Id,
            ShippingOrderIds: new List<int> { 102, 103 }
        ));

        updated.IsSuccess.Should().BeTrue();
        updated.Value.OrderLinks.Should().HaveCount(3);
    }

    [Fact]
    public async Task Service_CancelInvoiceSatAsync_ShouldCreateCancellationRecord()
    {
        var invoiceResult = await _service.CreateInvoiceAsync(new CreateBillingInvoiceRequest(
            Series: "F", Folio: "4001", ClientId: 40, ClientRfc: "XAXX010101000",
            ClientBusinessName: "Comercializadora Centro", PaymentMethod: "PUE", PaymentForm: "03",
            CfdiUse: "G03", Currency: "MXN", ExchangeRate: 1.0m, SubtotalAmount: 15000m,
            VatAmount: 2400m, RetentionVatAmount: 600m, RetentionIsrAmount: 0m, TotalAmount: 16800m,
            Notes: null, Items: null, ShippingOrderIds: null
        ));

        var cancelResult = await _service.CancelInvoiceSatAsync(new CancelInvoiceSatRequest(
            InvoiceId: invoiceResult.Value.Id,
            CancellationMotive: "02",
            ReplacementUuid: null,
            RequestedBy: "AUDITOR_FISCAL",
            Notes: "Factura emitida por error operativo"
        ));

        cancelResult.IsSuccess.Should().BeTrue();
        cancelResult.Value.CancellationStatus.Should().Be("APROBADA_SAT");
        cancelResult.Value.CancellationMotive.Should().Be("02");

        var dbInvoice = await _context.BillingInvoiceMasters.FindAsync(invoiceResult.Value.Id);
        dbInvoice!.Status.Should().Be("CANCELADA");
        dbInvoice.PendingBalance.Should().Be(0m);
    }

    [Fact]
    public async Task Service_ReleaseRetainedInvoiceAsync_ShouldClearHold()
    {
        var invoice = new BillingInvoiceMaster
        {
            CompanyId = 1,
            Series = "F",
            Folio = "5001",
            ClientId = 50,
            ClientRfc = "XAXX010101000",
            ClientBusinessName = "Cliente Bloqueado",
            SubtotalAmount = 10000m,
            TotalAmount = 11200m,
            Status = "PREFACTURA",
            IsRetained = true,
            RetentionReason = "Retenida por falta de orden de compra",
            CreatedAtUtc = DateTime.UtcNow
        };
        _context.BillingInvoiceMasters.Add(invoice);
        await _context.SaveChangesAsync();

        var released = await _service.ReleaseRetainedInvoiceAsync(new ReleaseRetainedInvoiceRequest(
            InvoiceId: invoice.Id,
            ReleasedBy: "GERENCIA_CREDITO",
            Notes: "OC entregada por cliente"
        ));

        released.IsSuccess.Should().BeTrue();
        released.Value.IsRetained.Should().BeFalse();
        released.Value.RetentionReason.Should().Contain("GERENCIA_CREDITO");
    }

    [Fact]
    public async Task Service_GetSummaryKpisAsync_ShouldAggregateMetrics()
    {
        await _service.CreateInvoiceAsync(new CreateBillingInvoiceRequest(
            Series: "F", Folio: "6001", ClientId: 60, ClientRfc: "XAXX010101000",
            ClientBusinessName: "Cliente A", PaymentMethod: "PPD", PaymentForm: "99",
            CfdiUse: "G03", Currency: "MXN", ExchangeRate: 1.0m, SubtotalAmount: 10000m,
            VatAmount: 1600m, RetentionVatAmount: 400m, RetentionIsrAmount: 0m, TotalAmount: 11200m,
            Notes: null, Items: null, ShippingOrderIds: null
        ));

        var invoice2 = await _service.CreateInvoiceAsync(new CreateBillingInvoiceRequest(
            Series: "F", Folio: "6002", ClientId: 61, ClientRfc: "XAXX010101000",
            ClientBusinessName: "Cliente B", PaymentMethod: "PPD", PaymentForm: "99",
            CfdiUse: "G03", Currency: "MXN", ExchangeRate: 1.0m, SubtotalAmount: 20000m,
            VatAmount: 3200m, RetentionVatAmount: 800m, RetentionIsrAmount: 0m, TotalAmount: 22400m,
            Notes: null, Items: null, ShippingOrderIds: null
        ));

        await _service.StampInvoiceAsync(invoice2.Value.Id);

        var kpis = await _service.GetSummaryKpisAsync();

        kpis.TotalPrefacturasCount.Should().BeGreaterOrEqualTo(1);
        kpis.TotalPrefacturasAmount.Should().BeGreaterOrEqualTo(11200m);
        kpis.StampedInvoicesCount.Should().BeGreaterOrEqualTo(1);
        kpis.StampedInvoicesAmount.Should().BeGreaterOrEqualTo(22400m);
        kpis.OutstandingBalanceAmount.Should().BeGreaterOrEqualTo(22400m);
        kpis.VaultDocumentsCount.Should().BeGreaterOrEqualTo(1);
    }

    private class MockTenantContext : ITenantContext
    {
        public MockTenantContext(int companyId)
        {
            CurrentCompanyId = companyId;
            CurrentUser = "SYSTEM";
        }

        public int CurrentCompanyId { get; private set; }
        public string CurrentUser { get; private set; } = "SYSTEM";

        public void SetTenant(int companyId, string user = "SYSTEM")
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }
    }
}
