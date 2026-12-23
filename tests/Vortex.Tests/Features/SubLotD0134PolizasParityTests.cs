using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0134PolizasParityTests
{
    private static VortexDbContext CreateDbContext(string name, int companyId = 1)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        return new VortexDbContext(options, tenantMock.Object);
    }

    private static GeneralLedgerService CreateService(VortexDbContext db)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        return new GeneralLedgerService(
            db,
            policyMock.Object,
            Mock.Of<IValidator<CreateJournalEntryCommand>>(),
            Mock.Of<IValidator<ApplyJournalEntryCommand>>(),
            Mock.Of<IValidator<CancelJournalEntryCommand>>(),
            Mock.Of<IValidator<CreateAccountingAccountCommand>>(),
            Mock.Of<IValidator<UpdatePeriodStatusAndLocksCommand>>(),
            Mock.Of<IValidator<GenerateDiotLayoutCommand>>());
    }

    [Fact]
    public async Task AbcContabilidadPolizas_Should_EnforceDatePeriodAccountAffectableBalanceAndCfdiDirectPayment()
    {
        using var db = CreateDbContext("D0134_PolizasCore", 1);
        var service = CreateService(db);
        var entryDate = new DateTime(2026, 5, 12, 0, 0, 0, DateTimeKind.Utc);

        db.GeneralLedgerPeriods.Add(new GeneralLedgerPeriod
        {
            CompanyId = 1, FiscalYear = 2026, FiscalMonth = 5,
            StartDate = new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDate = new DateTime(2026, 5, 31, 0, 0, 0, DateTimeKind.Utc),
            Status = GeneralLedgerPeriodStatus.Open, CreatedBy = "SEED"
        });
        db.GeneralLedgerAccounts.AddRange(
            new GeneralLedgerAccount { CompanyId = 1, AccountCode = "119-00", AccountName = "IVA MAYOR", Level = 1, IsPostable = false, IsActive = true, SatGroupCode = "119", CreatedBy = "SEED" },
            new GeneralLedgerAccount { CompanyId = 1, AccountCode = "119-01", AccountName = "IVA ACREDITABLE", Level = 2, IsPostable = true, IsActive = true, SatGroupCode = "119.01", CreatedBy = "SEED" },
            new GeneralLedgerAccount { CompanyId = 1, AccountCode = "102-01", AccountName = "BANCOS NACIONALES", Level = 2, IsPostable = true, IsActive = true, SatGroupCode = "102.01", CreatedBy = "SEED" }
        );
        await db.SaveChangesAsync();

        var noConcept = await service.SaveOrGenerateFolioLegacyAsync(new SaveJournalEntryHeaderLegacyRequest(
            1, null, 2026, 5, JournalEntryType.Egreso, "EGR", entryDate, "", true, true, "PROV", "P", "PAGOS_DIRECTOS", 1, false, "CONTADOR"));
        noConcept.Error.Should().Be("Concepto es Requerido");

        var periodMismatch = await service.SaveOrGenerateFolioLegacyAsync(new SaveJournalEntryHeaderLegacyRequest(
            1, null, 2026, 4, JournalEntryType.Egreso, "EGR", entryDate, "PAGO", true, true, "PROV", "P", "PAGOS_DIRECTOS", 1, false, "CONTADOR"));
        periodMismatch.Error.Should().Be("Para guardar, el campo <b>Periodo</b> tiene que coincidir con la fecha de la póliza.");

        var saved = await service.SaveOrGenerateFolioLegacyAsync(new SaveJournalEntryHeaderLegacyRequest(
            1, null, 2026, 5, JournalEntryType.Egreso, "EGR", entryDate, "PAGO PROVEEDOR IVA", true, true, "PROV", "P", "PAGOS_DIRECTOS", 1, false, "CONTADOR"));
        saved.IsSuccess.Should().BeTrue();
        int polizaId = saved.Value!.Entry!.Summary.Id;

        var ctaLookup = await service.GetAccountByCodeLegacyAsync(1, "119-01");
        ctaLookup.IsSuccess.Should().BeTrue();
        ctaLookup.Value!.AccountName.Should().Be("IVA ACREDITABLE");

        var nonAffectable = await service.AddOrUpdateJournalLineLegacyAsync(new AddOrUpdateJournalEntryLineLegacyRequest(
            1, polizaId, null, "119-00", null, 160m, 0m, "REF1", "IVA", "CONTADOR"));
        nonAffectable.IsSuccess.Should().BeFalse();
        nonAffectable.Error.Should().Be("La Cuenta Contable no es de tipo Afectable!");

        await service.AddOrUpdateJournalLineLegacyAsync(new AddOrUpdateJournalEntryLineLegacyRequest(
            1, polizaId, null, "119-01", null, 160m, 0m, "REF1", "IVA", "CONTADOR"));

        var unbalanced = await service.ApplyJournalEntryLegacyAsync(1, polizaId, "CONTADOR");
        unbalanced.IsSuccess.Should().BeFalse();
        unbalanced.Error.Should().Be("Los cargos y abonos de la poliza no coinciden, favor de verificarlos.");

        await service.AddOrUpdateJournalLineLegacyAsync(new AddOrUpdateJournalEntryLineLegacyRequest(
            1, polizaId, null, "102-01", null, 0m, 160m, "CHQ-1", "BANCO", "CONTADOR"));

        var missingCfdi = await service.ApplyJournalEntryLegacyAsync(1, polizaId, "CONTADOR");
        missingCfdi.IsSuccess.Should().BeFalse();
        missingCfdi.Error.Should().Be("Por la cuenta de Iva, es necesario ligar un CFDI primero");

        await service.AttachVoucherToJournalEntryLegacyAsync(new AttachJournalEntryVoucherLegacyRequest(
            1, polizaId, "UUID-POL-1", "PROV010101AA1", "VTX010101BB1", 1160m, entryDate, "PUE", "CONTADOR"));

        var applied = await service.ApplyJournalEntryLegacyAsync(1, polizaId, "CONTADOR");
        applied.IsSuccess.Should().BeTrue();
        applied.Value!.Entry!.Summary.Status.Should().Be(JournalEntryStatus.Applied);

        var contra = await service.GenerateNegativeContraEntryLegacyAsync(new GenerateNegativeContraEntryLegacyRequest(1, polizaId, "CONTADOR"));
        contra.IsSuccess.Should().BeTrue();
        contra.Value!.Message.Should().Be("Contrapóliza generada correctamente.");
        contra.Value.Entry!.Items.First(i => i.AccountCode == "119-01").Credit.Should().Be(160m);

        var reopened = await service.ReopenAppliedJournalEntryLegacyAsync(new ReopenJournalEntryLegacyRequest(1, polizaId, "CONTADOR"));
        reopened.IsSuccess.Should().BeTrue();
        reopened.Value!.Entry!.Summary.Status.Should().Be(JournalEntryStatus.Draft);

        var cloned = await service.CloneJournalEntryLegacyAsync(new CloneJournalEntryLegacyRequest(1, polizaId, entryDate, 2026, 5, "CONTADOR"));
        cloned.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task AbcContabilidadPolizas_Should_GuardCxpCancelWhenScheduledAndCascadeWhenFree()
    {
        using var db = CreateDbContext("D0134_PolizasCancel", 1);
        var service = CreateService(db);

        var cxp = new VendorPayableInvoice
        {
            CompanyId = 1, BeneficiaryId = 10, VendorRfc = "PRO010101AA1", VendorName = "PROVEEDOR",
            InvoiceFolio = "FAC-77", Currency = "MXN", TotalAmount = 1000m, CurrentBalance = 1000m,
            IssueDate = DateTime.UtcNow, DueDate = DateTime.UtcNow, ReceptionDate = DateTime.UtcNow
        };
        db.VendorPayableInvoices.Add(cxp);
        await db.SaveChangesAsync();

        var entry = new AccountingJournalEntry
        {
            CompanyId = 1, Series = "EGR", Folio = "EGR-202605-0001", EntryType = JournalEntryType.Egreso,
            EntryDateUtc = new DateTime(2026, 5, 10, 0, 0, 0, DateTimeKind.Utc), FiscalYear = 2026, FiscalMonth = 5,
            Concept = "CXP TEST", DirectPaymentPayableInvoiceId = cxp.Id, Status = JournalEntryStatus.Applied,
            CryptographicHash = "abc", CreatedBy = "SEED"
        };
        db.AccountingJournalEntries.Add(entry);
        var sched = new PaymentSchedulingItem
        {
            CompanyId = 1, BatchId = 1, SupplierInvoiceId = cxp.Id, SupplierInvoiceFolio = "FAC-77",
            SupplierId = 10, SupplierName = "PROVEEDOR", ScheduledAmountMxn = 1000m, PaymentStatus = "PROGRAMADO"
        };
        db.PaymentSchedulingItems.Add(sched);
        await db.SaveChangesAsync();

        var blocked = await service.CancelJournalEntryLegacyAsync(
            new CancelJournalEntryLegacyRequest(1, entry.Id, "Error captura", "CONTADOR"));
        blocked.IsSuccess.Should().BeFalse();
        blocked.Error.Should().Be("No se puede cancelar, ya que tiene pago(s) programado(s).");

        var reopenBlocked = await service.ReopenAppliedJournalEntryLegacyAsync(new ReopenJournalEntryLegacyRequest(1, entry.Id, "CONTADOR"));
        reopenBlocked.IsSuccess.Should().BeFalse();
        reopenBlocked.Error.Should().Be("La Factura ya se encuentra programada a pago, no se permitirá abrir la póliza.");

        sched.IsDeleted = true;
        await db.SaveChangesAsync();

        var cancelled = await service.CancelJournalEntryLegacyAsync(
            new CancelJournalEntryLegacyRequest(1, entry.Id, "Error captura", "CONTADOR"));
        cancelled.IsSuccess.Should().BeTrue();
        cancelled.Value!.Message.Should().Be("Poliza y CXP Cancelada");
        cancelled.Value.AffectedPayableInvoiceId.Should().Be(cxp.Id);
    }
}
