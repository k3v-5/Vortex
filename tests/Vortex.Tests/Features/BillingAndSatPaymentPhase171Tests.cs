using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using FluentAssertions;
using Vortex.Application.Features.BillingAndSat.DTOs;
using Vortex.Application.Features.BillingAndSat.Services;
using Vortex.Application.Features.BillingAndSat.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class BillingAndSatPaymentPhase171Tests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly BillingAndSatPaymentService _service;

    public BillingAndSatPaymentPhase171Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"BillingSatDb_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _policyProviderMock.Setup(p => p.GetPolicy<IBillingAndSatPaymentPolicy>(1))
            .Returns(new DefaultBillingAndSatPaymentPolicy());
        _policyProviderMock.Setup(p => p.GetPolicy<IBillingAndSatPaymentPolicy>(2))
            .Returns(new StrictProfileBillingAndSatPaymentPolicy());

        _service = new BillingAndSatPaymentService(
            _dbContext,
            _policyProviderMock.Object,
            NullLogger<BillingAndSatPaymentService>.Instance
        );
    }

    [Fact]
    public void Policy_Default_CalculatesDigitalSealCorrectly()
    {
        var policy = new DefaultBillingAndSatPaymentPolicy();
        var date = new DateTime(2026, 10, 17, 12, 0, 0, DateTimeKind.Utc);
        var seal = policy.ComputeDigitalSeal("NC-2026-00001", 11600.00m, "XAXX010101000", date);

        seal.Should().NotBeNullOrWhiteSpace();
        seal.Length.Should().Be(64); 
    }

    [Fact]
    public void Policy_Default_RequiresDualAuth_WhenAmountExceedsFiftyThousand()
    {
        var policy = new DefaultBillingAndSatPaymentPolicy();

        policy.RequiresDualAuthorizationForCreditNotes(1, 49999m).Should().BeFalse();
        policy.RequiresDualAuthorizationForCreditNotes(1, 50001m).Should().BeTrue();
    }

    [Fact]
    public void Policy_Specialized_EnforcesZeroCashAndLowerDualAuthThreshold()
    {
        var policy = new StrictProfileBillingAndSatPaymentPolicy();

        policy.MaximumCashBillingAllowed(2).Should().Be(0.00m);
        policy.RequiresDualAuthorizationForCreditNotes(2, 15000m).Should().BeTrue();
        policy.MaxDaysToCancelInvoiceWithoutAcceptance(2).Should().Be(0);
    }

    [Fact]
    public void Validator_CreateCreditDebitNote_Fails_WhenInvalidNoteTypeOrMissingRfc()
    {
        var validator = new CreateCreditDebitNoteCommandValidator();
        var command = new CreateCreditDebitNoteCommand(
            NoteType: "TipoInvalido",
            CustomerId: 0,
            CustomerRfc: "RFC-INVALIDO",
            CustomerBusinessName: "Cliente Test",
            RelatedInvoiceUuid: "",
            RelatedInvoiceFolio: "F-100",
            CfdiRelationType: "99",
            Currency: "MXN",
            ExchangeRate: 1.0m,
            Subtotal: 0m,
            TaxVatAmount: 0m,
            TaxRetentionAmount: 0m,
            TotalAmount: 0m,
            ConceptReason: "Ajuste"
        );

        var result = validator.Validate(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "NoteType");
        result.Errors.Should().Contain(e => e.PropertyName == "CustomerId");
        result.Errors.Should().Contain(e => e.PropertyName == "CustomerRfc");
        result.Errors.Should().Contain(e => e.PropertyName == "RelatedInvoiceUuid");
        result.Errors.Should().Contain(e => e.PropertyName == "CfdiRelationType");
        result.Errors.Should().Contain(e => e.PropertyName == "Subtotal");
    }

    [Fact]
    public void Validator_CreateCreditDebitNote_Passes_WhenValid()
    {
        var validator = new CreateCreditDebitNoteCommandValidator();
        var command = new CreateCreditDebitNoteCommand(
            NoteType: "NotaCredito",
            CustomerId: 10,
            CustomerRfc: "XAXX010101000",
            CustomerBusinessName: "Cliente Aprobado SA de CV",
            RelatedInvoiceUuid: Guid.NewGuid().ToString(),
            RelatedInvoiceFolio: "F-1001",
            CfdiRelationType: "01",
            Currency: "MXN",
            ExchangeRate: 1.0m,
            Subtotal: 10000m,
            TaxVatAmount: 1600m,
            TaxRetentionAmount: 400m,
            TotalAmount: 11200m,
            ConceptReason: "Descuento por pronto pago"
        );

        var result = validator.Validate(command);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validator_CreateCancellationNotice_Fails_WhenReason01WithoutReplacementUuid()
    {
        var validator = new CreateFiscalCancellationNoticeCommandValidator();
        var command = new CreateFiscalCancellationNoticeCommand(
            DocumentUuid: Guid.NewGuid().ToString(),
            DocumentFolio: "FAC-500",
            DocumentType: "Factura",
            CancellationReasonSatCode: "01",
            ReplacementUuid: null,
            RequestedBy: "AdminUser"
        );

        var result = validator.Validate(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ReplacementUuid");
    }

    [Fact]
    public void Validator_CreateBillingConcept_Fails_WhenSatCodeNot8Digits()
    {
        var validator = new CreateBillingConceptItemCommandValidator();
        var command = new CreateBillingConceptItemCommand(
            ConceptCode: "FLETE-01",
            ConceptName: "Flete Nacional",
            ConceptGroupName: "Fletes",
            SatProductServiceCode: "781018", 
            SatUnitCode: "E48",
            DefaultUnitPrice: 5000m,
            VatRate: 0.16m,
            VatRetentionRate: 0.04m,
            IsCashBillable: false
        );

        var result = validator.Validate(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "SatProductServiceCode");
    }

    [Fact]
    public async Task Service_CreateCreditDebitNote_CreatesWithDigitalSealAndCorrectFolio()
    {
        var command = new CreateCreditDebitNoteCommand(
            NoteType: "NotaCredito",
            CustomerId: 5,
            CustomerRfc: "XAXX010101000",
            CustomerBusinessName: "Transportes Logisticos del Centro",
            RelatedInvoiceUuid: Guid.NewGuid().ToString(),
            RelatedInvoiceFolio: "FAC-901",
            CfdiRelationType: "01",
            Currency: "MXN",
            ExchangeRate: 1.0m,
            Subtotal: 25000m,
            TaxVatAmount: 4000m,
            TaxRetentionAmount: 1000m,
            TotalAmount: 28000m,
            ConceptReason: "Ajuste de tarifa en ruta convenida"
        );

        var result = await _service.CreateCreditDebitNoteAsync(1, command);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Folio.Should().StartWith("NC-");
        result.Value.DigitalSealSha256.Should().NotBeNullOrWhiteSpace();
        result.Value.Status.Should().Be("Borrador");
    }

    [Fact]
    public async Task Service_StampCreditDebitNote_UpdatesPacUuidAndStatus()
    {
        var note = new CommercialCreditDebitNote
        {
            CompanyId = 1,
            Folio = "NC-2026-00001",
            NoteType = "NotaCredito",
            CustomerId = 1,
            CustomerRfc = "XAXX010101000",
            CustomerBusinessName = "Cliente Test",
            RelatedInvoiceUuid = Guid.NewGuid().ToString(),
            RelatedInvoiceFolio = "F-10",
            TotalAmount = 5000m,
            Status = "Borrador",
            DigitalSealSha256 = "hash123",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "Tester"
        };
        await _dbContext.CommercialCreditDebitNotes.AddAsync(note);
        await _dbContext.SaveChangesAsync();

        var result = await _service.StampCreditDebitNoteAsync(1, note.Id);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("Timbrada");
        result.Value.PacUuid.Should().NotBeNullOrWhiteSpace();
        result.Value.PacStampDateUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task Service_CreateCancellationNotice_ComputesSignatureHashAndStoresNotice()
    {
        var command = new CreateFiscalCancellationNoticeCommand(
            DocumentUuid: Guid.NewGuid().ToString(),
            DocumentFolio: "FAC-2026-0099",
            DocumentType: "Factura",
            CancellationReasonSatCode: "02",
            ReplacementUuid: null,
            RequestedBy: "FacturacionUser"
        );

        var result = await _service.CreateCancellationNoticeAsync(1, command);

        result.IsSuccess.Should().BeTrue();
        result.Value.CancellationStatus.Should().Be("Solicitada");
        result.Value.DigitalSignatureHash.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Service_GetKpis_CalculatesAggregatesCorrectly()
    {
        await _dbContext.CommercialCreditDebitNotes.AddRangeAsync(
            new CommercialCreditDebitNote
            {
                CompanyId = 1,
                Folio = "NC-001",
                NoteType = "NotaCredito",
                CustomerRfc = "RFC1",
                CustomerBusinessName = "C1",
                TotalAmount = 10000m,
                Status = "Timbrada"
            },
            new CommercialCreditDebitNote
            {
                CompanyId = 1,
                Folio = "ND-001",
                NoteType = "NotaCargo",
                CustomerRfc = "RFC2",
                CustomerBusinessName = "C2",
                TotalAmount = 4500m,
                Status = "Timbrada"
            }
        );

        await _dbContext.ClientBillingSchedulePolicies.AddAsync(
            new ClientBillingSchedulePolicy
            {
                CompanyId = 1,
                CustomerId = 1,
                CustomerRfc = "RFC1",
                CustomerName = "C1",
                BillingFrequency = "Semanal",
                EnforceStampBeforeDispatch = true,
                IsActive = true
            }
        );

        await _dbContext.InvoiceComplementAttachmentRecords.AddAsync(
            new InvoiceComplementAttachmentRecord
            {
                CompanyId = 1,
                InvoiceUuid = Guid.NewGuid().ToString(),
                InvoiceFolio = "FAC-1",
                ComplementType = "RecepcionPagosREP",
                AmountApplied = 14500m,
                AttachedBy = "User",
                IsActive = true
            }
        );

        await _dbContext.SaveChangesAsync();

        var kpiResult = await _service.GetKpisAsync(1);

        kpiResult.IsSuccess.Should().BeTrue();
        kpiResult.Value.ActiveCreditNotesCount.Should().Be(1);
        kpiResult.Value.TotalCreditNotesAmount.Should().Be(10000m);
        kpiResult.Value.ActiveDebitNotesCount.Should().Be(1);
        kpiResult.Value.TotalDebitNotesAmount.Should().Be(4500m);
        kpiResult.Value.ClientsWithMandatoryStampCount.Should().Be(1);
        kpiResult.Value.TotalComplementsAmount.Should().Be(14500m);
    }
}
