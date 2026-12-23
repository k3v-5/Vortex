using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using Vortex.Application.Features.CreditNotesAndRep.Dtos;
using Vortex.Application.Features.CreditNotesAndRep.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class CreditNoteAndRepTests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantPolicyProvider> _tenantPolicyProviderMock;
    private readonly CreditNoteAndRepService _service;

    public CreditNoteAndRepTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"Vortex_CreditNoteRepTests_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);
        _dbContext.Companies.AddRange(
            new Company(1, "EKU9003173C9 TEST SA", "VTX", "EKU9003173C9", "EMP-01") { TaxProfile = new CompanyTaxProfile { CompanyId = 1, TaxRegime = "601", PostalCode = "64000" } },
            new Company(2, "URE180429TM6 TEST SA", "VLE", "URE180429TM6", "EMP-02") { TaxProfile = new CompanyTaxProfile { CompanyId = 2, TaxRegime = "601", PostalCode = "65000" } });
        _dbContext.SaveChanges();

        _tenantPolicyProviderMock = new Mock<ITenantPolicyProvider>();
        _tenantPolicyProviderMock
            .Setup(p => p.GetPolicy<ICreditNoteAndRepPolicy>(1))
            .Returns(new DefaultCreditNoteAndRepPolicy());
        _tenantPolicyProviderMock
            .Setup(p => p.GetPolicy<ICreditNoteAndRepPolicy>(2))
            .Returns(new StrictProfileCreditNoteAndRepPolicy());

        _service = new CreditNoteAndRepService(
            _dbContext,
            _tenantPolicyProviderMock.Object,
            NullLogger<CreditNoteAndRepService>.Instance);
    }

    [Fact]
    public void DefaultCreditNoteAndRepPolicy_CalculatesTaxesCorrectly()
    {

        var policy = new DefaultCreditNoteAndRepPolicy();
        decimal subtotal = 10000m;
        decimal vatRate = 0.16m;
        bool applyRetention = true;

        var result = policy.CalculateCreditNoteTaxes(subtotal, vatRate, applyRetention);

        result.Subtotal.Should().Be(10000m);
        result.VatAmount.Should().Be(1600m);
        result.RetentionVatAmount.Should().Be(400m); 
        result.TotalAmount.Should().Be(11200m); 
    }

    [Fact]
    public void DefaultCreditNoteAndRepPolicy_DeterminePacRouting_SupportsFailover()
    {

        var policy = new DefaultCreditNoteAndRepPolicy();

        var primaryRouting = policy.DeterminePacRouting(BillingPacProvider.Edicom, forceFailover: false, consecutiveFailuresCount: 0);
        var failoverRouting = policy.DeterminePacRouting(BillingPacProvider.Edicom, forceFailover: true, consecutiveFailuresCount: 0);

        primaryRouting.IsFailover.Should().BeFalse();
        primaryRouting.SelectedPac.Should().Be(BillingPacProvider.Edicom);
        failoverRouting.IsFailover.Should().BeTrue();
        failoverRouting.SelectedPac.Should().Be(BillingPacProvider.Diverza);
    }

    [Fact]
    public void StrictProfileCreditNoteAndRepPolicy_EnforcesDualApproval_WhenExceeds10000()
    {

        var policy = new StrictProfileCreditNoteAndRepPolicy();
        var note = new CreditNote
        {
            CompanyId = 2,
            CustomerRfc = "NME6109304V2",
            TotalAmount = 15000m,
            IsApproved = false,
            Items = new List<CreditNoteItem> { new() { Description = "Ajuste tarifa", UnitPrice = 15000m } }
        };

        var result = policy.ValidateCreditNoteForStamping(note, 0m);

        result.RequiresDualApproval.Should().BeTrue();
        result.IsValid.Should().BeFalse(); 
        result.ValidationErrors.Should().Contain(e => e.Contains("doble visto bueno"));
    }

    [Fact]
    public void StrictProfileCreditNoteAndRepPolicy_RejectsApplication_WhenInvoiceIsCancelled()
    {

        var policy = new StrictProfileCreditNoteAndRepPolicy();
        var note = new CreditNote { AvailableBalance = 5000m, Status = CreditNoteStatus.Stamped };
        var invoice = new FreightInvoice { Status = FreightInvoiceStatus.Cancelled, TotalAmount = 10000m };

        var result = policy.ValidateCreditNoteApplication(note, invoice, 2000m);

        result.IsAllowed.Should().BeFalse();
        result.RejectionReason.Should().Contain("cancelada");
    }

    [Fact]
    public async Task CreditNoteAndRepService_CreateCreditNote_GeneratesFolioAndSaves()
    {

        var command = new CreateCreditNoteCommand(
            CompanyId: 1,
            CustomerId: 1,
            CustomerName: "NUEVA WALMART DE MEXICO",
            CustomerRfc: "NWM9709244W4",
            CustomerTaxRegime: "601",
            CustomerZipCode: "02300",
            Currency: "MXN",
            ExchangeRate: 1.0m,
            ConceptType: CreditNoteConceptType.CommercialDiscount,
            ReasonNotes: "Bonificación por volumen",
            VatRate: 0.16m,
            ApplyRetention: true,
            Items: new List<CreateCreditNoteItemCommand>
            {
                new("84111506", "ACT", "Bonificación mensual", 1.0m, 5000m, null, null)
            });

        var result = await _service.CreateCreditNoteAsync(command);

        result.IsSuccess.Should().BeTrue();
        result.Value.Folio.Should().StartWith("NC-");
        result.Value.TotalAmount.Should().Be(5600m); 
        result.Value.SecurityHashSha256.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task CreditNoteAndRepService_AuthorizeCreditNote_UpdatesStatus()
    {

        var note = new CreditNote
        {
            CompanyId = 2,
            Folio = "NC-202610-00005",
            CustomerName = "NISSAN MEXICANA",
            CustomerRfc = "NME6109304V2",
            TotalAmount = 20000m,
            RequiresDualApproval = true,
            IsApproved = false,
            Status = CreditNoteStatus.Draft
        };
        _dbContext.CreditNotes.Add(note);
        await _dbContext.SaveChangesAsync();

        var command = new AuthorizeCreditNoteCommand(note.Id, "DIRECTOR_FINANZAS", "Autorizado tras conciliación de cuenta");

        var result = await _service.AuthorizeCreditNoteAsync(command);

        result.IsSuccess.Should().BeTrue();
        result.Value.IsApproved.Should().BeTrue();
        result.Value.ApprovedByUser.Should().Be("DIRECTOR_FINANZAS");
        result.Value.Status.Should().Be(CreditNoteStatus.ReadyToStamp);
    }

    [Fact]
    public async Task CreditNoteAndRepService_StampCreditNote_GeneratesFiscalUuid()
    {

        var note = new CreditNote
        {
            CompanyId = 1,
            Folio = "NC-202610-00010",
            CustomerName = "WALMART",
            CustomerRfc = "NWM9709244W4",
            CustomerZipCode = "03100",
            Subtotal = 5000m,
            VatAmount = 800m,
            RetentionVatAmount = 200m,
            TotalAmount = 5600m,
            Status = CreditNoteStatus.ReadyToStamp,
            Items = new List<CreditNoteItem>
            {
                new() { Description = "Descuento", UnitPrice = 5000m, Quantity = 1m }
            }
        };
        _dbContext.CreditNotes.Add(note);
        await _dbContext.SaveChangesAsync();

        var command = new StampCreditNoteCommand(note.Id, false, "ANALISTA_COBRANZA");

        var result = await _service.StampCreditNoteAsync(command);

        result.IsSuccess.Should().BeTrue();
        result.Value.FiscalUuid.Should().NotBeNullOrEmpty();
        result.Value.SatSeal.Should().NotBeNullOrEmpty();
        result.Value.PacUsed.Should().Be(BillingPacProvider.Edicom);

        var saved = await _dbContext.CreditNotes.FindAsync(note.Id);
        saved!.Status.Should().Be(CreditNoteStatus.Stamped);
    }

    [Fact]
    public async Task CreditNoteAndRepService_ApplyCreditNoteToInvoice_DecrementsBalances()
    {

        var invoice = new FreightInvoice
        {
            CompanyId = 1,
            Folio = "FA-002000",
            CustomerName = "WALMART",
            TotalAmount = 25000m,
            Status = FreightInvoiceStatus.Stamped,
            FiscalUuid = Guid.NewGuid().ToString().ToUpper()
        };
        _dbContext.FreightInvoices.Add(invoice);

        var note = new CreditNote
        {
            CompanyId = 1,
            Folio = "NC-202610-00020",
            CustomerName = "WALMART",
            TotalAmount = 10000m,
            AvailableBalance = 10000m,
            Status = CreditNoteStatus.Stamped
        };
        _dbContext.CreditNotes.Add(note);
        await _dbContext.SaveChangesAsync();

        var command = new ApplyCreditNoteToInvoiceCommand(note.Id, invoice.Id, 4000m, "COBRANZA_USER", "Abono a flete");

        var result = await _service.ApplyCreditNoteToInvoiceAsync(command);

        result.IsSuccess.Should().BeTrue();
        result.Value.AppliedAmount.Should().Be(4000m);
        result.Value.NewAvailableBalance.Should().Be(6000m); 
        result.Value.NewInvoiceRemainingBalance.Should().Be(21000m); 

        var updatedNote = await _dbContext.CreditNotes.FindAsync(note.Id);
        updatedNote!.Status.Should().Be(CreditNoteStatus.PartiallyApplied);
    }

    [Fact]
    public async Task CreditNoteAndRepService_CreateAndStampPaymentReceipt_SavesRepAndDocs()
    {

        var command = new CreatePaymentReceiptCommand(
            CompanyId: 1,
            CustomerId: 1,
            CustomerName: "WALMART",
            CustomerRfc: "NWM9709244W4",
            CustomerTaxRegime: "601",
            CustomerZipCode: "02300",
            PaymentDateUtc: DateTime.UtcNow,
            PaymentFormSat: "03",
            Currency: "MXN",
            ExchangeRate: 1.0m,
            TotalAmountPaid: 35000m,
            OperationReference: "SPEI-BANXICO-12345",
            SenderBankName: "BBVA",
            SenderAccountOrClabe: "012180001234567890",
            ReceiverBankName: "BANORTE",
            ReceiverAccountOrClabe: "072180009876543210",
            RelatedDocuments: new List<CreatePaymentReceiptDocRelatedCommand>
            {
                new(1, "A0000000-0000-0000-0000-000000000001", "FA", "FA-002000", 35000m, 35000m, 1)
            });

        var createResult = await _service.CreatePaymentReceiptAsync(command);
        createResult.IsSuccess.Should().BeTrue();
        createResult.Value.Folio.Should().StartWith("REP-");

        var stampResult = await _service.StampPaymentReceiptAsync(new StampPaymentReceiptCommand(createResult.Value.Id, false, "TESORERIA"));
        stampResult.IsSuccess.Should().BeTrue();
        stampResult.Value.FiscalUuid.Should().NotBeNullOrEmpty();

        var saved = await _dbContext.PaymentReceiptComplements.FindAsync(createResult.Value.Id);
        saved!.Status.Should().Be(PaymentReceiptStatus.Stamped);
    }

    [Fact]
    public async Task CreditNoteAndRepService_GetStats_AggregatesKpis()
    {

        _dbContext.CreditNotes.Add(new CreditNote
        {
            CompanyId = 1,
            Folio = "NC-001",
            CustomerName = "CLIENTE 1",
            TotalAmount = 8000m,
            AvailableBalance = 3000m,
            Status = CreditNoteStatus.Stamped
        });

        _dbContext.PaymentReceiptComplements.Add(new PaymentReceiptComplement
        {
            CompanyId = 1,
            Folio = "REP-001",
            CustomerName = "CLIENTE 1",
            TotalAmountPaid = 50000m,
            Status = PaymentReceiptStatus.Stamped
        });

        _dbContext.CollectionForecastRecords.Add(new CollectionForecastRecord
        {
            CompanyId = 1,
            CustomerName = "CLIENTE 1",
            ProjectedCollectionAmount = 120000m
        });

        await _dbContext.SaveChangesAsync();

        var statsResult = await _service.GetStatsAsync(1);

        statsResult.IsSuccess.Should().BeTrue();
        statsResult.Value.TotalCreditNotesCount.Should().Be(1);
        statsResult.Value.TotalCreditNotesAmount.Should().Be(8000m);
        statsResult.Value.TotalRepAmountCollected.Should().Be(50000m);
        statsResult.Value.TotalForecastProjectedAmount.Should().Be(120000m);
    }
}
