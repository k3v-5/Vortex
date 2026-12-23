using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.FreightBilling.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Vortex.Tests.Features;

public class FreightBillingTests
{
    private (FreightBillingService service, VortexDbContext context) CreateService()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddTransient<DefaultFreightBillingPolicy>();
        services.AddTransient<StrictProfileFreightBillingPolicy>();
        services.AddScoped<TenantPolicyProvider>();

        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new VortexDbContext(options);
        context.Companies.AddRange(
            new Company(1, "EKU9003173C9 TEST SA", "VTX", "EKU9003173C9", "EMP-01") { TaxProfile = new CompanyTaxProfile { CompanyId = 1, TaxRegime = "601", PostalCode = "64000" } },
            new Company(2, "URE180429TM6 TEST SA", "VLE", "URE180429TM6", "EMP-02") { TaxProfile = new CompanyTaxProfile { CompanyId = 2, TaxRegime = "601", PostalCode = "65000" } });
        context.SaveChanges();
        var provider = services.BuildServiceProvider();
        var policyProvider = provider.GetRequiredService<TenantPolicyProvider>();
        var service = new FreightBillingService(context, policyProvider, NullLogger<FreightBillingService>.Instance);

        return (service, context);
    }

    [Fact]
    public void DefaultFreightBillingPolicy_CalculatesTaxes_StandardVatAndRetention()
    {
        var policy = new DefaultFreightBillingPolicy();
        decimal subtotal = 10000.00m;

        var result = policy.CalculateTaxes(subtotal, isBorderZone: false, applyRetention: true);

        result.Subtotal.Should().Be(10000.00m);
        result.VatRate.Should().Be(0.16m);
        result.VatAmount.Should().Be(1600.00m);
        result.RetentionVatRate.Should().Be(0.04m);
        result.RetentionVatAmount.Should().Be(400.00m);
        result.TotalAmount.Should().Be(11200.00m);
    }

    [Fact]
    public void DefaultFreightBillingPolicy_CalculatesTaxes_BorderZoneReducedVat()
    {
        var policy = new DefaultFreightBillingPolicy();
        decimal subtotal = 20000.00m;

        var result = policy.CalculateTaxes(subtotal, isBorderZone: true, applyRetention: true);

        result.VatRate.Should().Be(0.08m);
        result.VatAmount.Should().Be(1600.00m);
        result.RetentionVatAmount.Should().Be(800.00m);
        result.TotalAmount.Should().Be(20800.00m);
    }

    [Fact]
    public void StrictProfilePolicy_EnforcesStrictValidation_RequiresPositiveSubtotalAndValidZip()
    {
        var policy = new StrictProfileFreightBillingPolicy();
        var invoice = new FreightInvoice
        {
            CustomerRfc = "NME730209P90",
            CustomerZipCode = "2029", 
            Subtotal = 15000.00m,
            Items = new List<FreightInvoiceItem> { new() { Description = "Transporte", SatProductCode = "78101802" } }
        };

        var result = policy.ValidateForStamping(invoice, null);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("código postal fiscal");
    }

    [Fact]
    public void StrictProfilePolicy_PacRouting_TriggersFailoverOnHighLatency()
    {
        var policy = new StrictProfileFreightBillingPolicy();
        var config = new FreightBillingConfiguration
        {
            CompanyId = 2,
            EnableAutomaticFailover = true,
            PrimaryPacProvider = BillingPacProvider.Edicom,
            PrimaryPacUrl = "https://pac1.edicom.com",
            SecondaryPacProvider = BillingPacProvider.Diverza,
            SecondaryPacUrl = "https://pac2.diverza.com"
        };

        var route = policy.DeterminePacRoute(config, failureCount: 0, lastResponseTimeMs: 4000);

        route.IsFailover.Should().BeTrue();
        route.SelectedPac.Should().Be(BillingPacProvider.Diverza);
        route.RoutingReason.Should().Contain("latencia=4000ms > 3500ms");
    }

    [Fact]
    public void StrictProfilePolicy_Cancellation_BlocksWhenCounterReceiptExists()
    {
        var policy = new StrictProfileFreightBillingPolicy();
        var invoice = new FreightInvoice
        {
            Folio = "FB-002001",
            Status = FreightInvoiceStatus.Stamped,
            FiscalUuid = Guid.NewGuid().ToString()
        };

        var result = policy.ValidateCancellation(
            invoice,
            FreightInvoiceCancellationReason.Motivo02_ErroresSinRelacion,
            substituteUuid: null,
            hasCounterReceipt: true,
            isTripSettled: false);

        result.IsAllowed.Should().BeFalse();
        result.ErrorMessage.Should().Contain("NO_PERMITE_CANCELAR_CON_CONTRARECIBO");
    }

    [Fact]
    public void StrictProfilePolicy_Cancellation_Motivo01RequiresValidSubstituteUuid()
    {
        var policy = new StrictProfileFreightBillingPolicy();
        var invoice = new FreightInvoice
        {
            Folio = "FB-002001",
            Status = FreightInvoiceStatus.Stamped,
            FiscalUuid = "4B87C2DE-82F9-4EE7-9D25-E013A95E9511"
        };

        var invalidUuidResult = policy.ValidateCancellation(
            invoice,
            FreightInvoiceCancellationReason.Motivo01_ErroresConRelacion,
            substituteUuid: "INVALID-UUID",
            hasCounterReceipt: false,
            isTripSettled: false);

        invalidUuidResult.IsAllowed.Should().BeFalse();
        invalidUuidResult.ErrorMessage.Should().Contain("RFC 4122");

        var identicalUuidResult = policy.ValidateCancellation(
            invoice,
            FreightInvoiceCancellationReason.Motivo01_ErroresConRelacion,
            substituteUuid: invoice.FiscalUuid,
            hasCounterReceipt: false,
            isTripSettled: false);

        identicalUuidResult.IsAllowed.Should().BeFalse();
        identicalUuidResult.ErrorMessage.Should().Contain("no puede ser idéntico");
    }

    [Fact]
    public async Task FreightBillingService_CreateInvoiceFromTrips_CreatesDraftWithCalculatedTaxes()
    {
        var (service, context) = CreateService();

        var cmd = new CreateFreightInvoiceCommand(
            CompanyId: 1,
            CustomerId: 1,
            CustomerName: "WALMART DE MEXICO S DE RL DE CV",
            CustomerRfc: "WME651204B62",
            CustomerTaxRegime: "601",
            CustomerZipCode: "02300",
            CfdiUse: "G03",
            PaymentMethod: "PPD",
            PaymentForm: "99",
            IsBorderZone: false,
            ApplyVatRetention: true,
            HasAddenda: false,
            AddendaType: CustomerAddendaType.None,
            HasCartaPorteComplement: true,
            SelectedTripIds: new List<int> { 101 },
            CustomItems: null
        );

        var result = await service.CreateInvoiceFromTripsAsync(cmd);

        result.IsSuccess.Should().BeTrue();
        result.Value.Folio.Should().StartWith("F-");
        result.Value.Subtotal.Should().Be(32500.00m);
        result.Value.VatAmount.Should().Be(5200.00m); 
        result.Value.RetentionVatAmount.Should().Be(1300.00m); 
        result.Value.TotalAmount.Should().Be(36400.00m);
        result.Value.Status.Should().Be(FreightInvoiceStatus.Draft);
        result.Value.SecurityHashSha256.Should().NotBeNullOrWhiteSpace();

        var saved = await context.FreightInvoices.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == result.Value.Id);
        saved.Should().NotBeNull();
        saved!.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task FreightBillingService_StampInvoice_GeneratesFiscalUuidAndSeals()
    {
        var (service, context) = CreateService();

        var cmdCreate = new CreateFreightInvoiceCommand(
            CompanyId: 1,
            CustomerId: 1,
            CustomerName: "WALMART DE MEXICO S DE RL DE CV",
            CustomerRfc: "WME651204B62",
            CustomerTaxRegime: "601",
            CustomerZipCode: "02300",
            CfdiUse: "G03",
            PaymentMethod: "PPD",
            PaymentForm: "99",
            IsBorderZone: false,
            ApplyVatRetention: true,
            HasAddenda: false,
            AddendaType: CustomerAddendaType.None,
            HasCartaPorteComplement: true,
            SelectedTripIds: new List<int> { 101 },
            CustomItems: null
        );

        var created = await service.CreateInvoiceFromTripsAsync(cmdCreate);
        var stampCmd = new StampFreightInvoiceCommand(created.Value.Id, "TEST_USER", ForceFailoverPac: false);

        var stampResult = await service.StampInvoiceAsync(stampCmd);

        stampResult.IsSuccess.Should().BeTrue();
        stampResult.Value.FiscalUuid.Should().NotBeNullOrWhiteSpace();
        stampResult.Value.SatSeal.Should().NotBeNullOrWhiteSpace().And.NotStartWith("SAT-SEAL-");
        stampResult.Value.CfdiSeal.Should().NotBeNullOrWhiteSpace().And.NotStartWith("CFDI-SEAL-");

        var updated = await context.FreightInvoices.FindAsync(created.Value.Id);
        updated!.Status.Should().Be(FreightInvoiceStatus.Stamped);
        updated.TimbradoAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task FreightBillingService_InjectAddenda_InsertsStructuredXml()
    {
        var (service, context) = CreateService();

        var invoice = new FreightInvoice
        {
            CompanyId = 1,
            Folio = "F-001099",
            CustomerId = 1,
            CustomerName = "WALMART DE MEXICO S DE RL DE CV",
            CustomerRfc = "WME651204B62",
            CustomerZipCode = "02300",
            Subtotal = 40000.00m,
            TotalAmount = 44800.00m,
            Status = FreightInvoiceStatus.Stamped,
            FiscalUuid = Guid.NewGuid().ToString()
        };
        context.FreightInvoices.Add(invoice);
        await context.SaveChangesAsync();

        var addendaCmd = new InjectAddendaCommand(
            InvoiceId: invoice.Id,
            AddendaDefinitionId: null,
            PurchaseOrderNumber: "PO-WAL-998811",
            DeliveryNoteNumber: "REM-8812",
            CedisStoreCode: "CEDIS-MEX-01"
        );

        var addendaResult = await service.InjectAddendaAsync(addendaCmd);

        addendaResult.IsSuccess.Should().BeTrue();
        addendaResult.Value.PurchaseOrderNumber.Should().Be("PO-WAL-998811");
        addendaResult.Value.PayloadXml.Should().Contain("requestAddendaCommercial");
        addendaResult.Value.PayloadXml.Should().Contain("PO-WAL-998811");

        var updated = await context.FreightInvoices.Include(x => x.AddendaPayloads).FirstOrDefaultAsync(x => x.Id == invoice.Id);
        updated!.HasAddenda.Should().BeTrue();
        updated.AddendaPayloads.Should().HaveCount(1);
    }

    [Fact]
    public async Task FreightBillingService_CancelInvoice_RegistersCancellationLogAndAcuse()
    {
        var (service, context) = CreateService();

        var invoice = new FreightInvoice
        {
            CompanyId = 1,
            Folio = "F-001098",
            CustomerId = 1,
            CustomerName = "WALMART DE MEXICO S DE RL DE CV",
            CustomerRfc = "WME651204B62",
            CustomerZipCode = "02300",
            Subtotal = 30000.00m,
            TotalAmount = 33600.00m,
            Status = FreightInvoiceStatus.Stamped,
            FiscalUuid = "4B87C2DE-82F9-4EE7-9D25-E013A95E9511"
        };
        context.FreightInvoices.Add(invoice);
        await context.SaveChangesAsync();

        var cancelCmd = new CancelFreightInvoiceCommand(
            InvoiceId: invoice.Id,
            ReasonCode: FreightInvoiceCancellationReason.Motivo02_ErroresSinRelacion,
            SubstituteUuid: null,
            ReasonDescription: "Cancelación autorizada por error en condiciones de pago.",
            RequestedByUser: "ADMIN_FACTURACION",
            HasCounterReceipt: false,
            IsTripSettled: false
        );

        var cancelResult = await service.CancelInvoiceAsync(cancelCmd);

        cancelResult.IsSuccess.Should().BeTrue();
        cancelResult.Value.AcuseXmlSha256.Should().NotBeNullOrWhiteSpace();

        var updated = await context.FreightInvoices.Include(x => x.CancellationLogs).FirstOrDefaultAsync(x => x.Id == invoice.Id);
        updated!.Status.Should().Be(FreightInvoiceStatus.Cancelled);
        updated.CancelledAtUtc.Should().NotBeNull();
        updated.CancellationLogs.Should().HaveCount(1);
        updated.CancellationLogs.First().ReasonCode.Should().Be(FreightInvoiceCancellationReason.Motivo02_ErroresSinRelacion);
    }
}
