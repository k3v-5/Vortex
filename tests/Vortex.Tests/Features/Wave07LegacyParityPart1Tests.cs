using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave07LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave07Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1445_L1448_L1467ToL1476_L1506ToL1513_L1530_GlApTreasuryYardAndFreight_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var acct = new GeneralLedgerAccount { CompanyId = CompanyOne, AccountCode = "1010", AccountName = "Bancos", Classification = AccountClassification.Activo, Nature = AccountNature.Deudora, IsPostable = false, SatGroupCode = "102.01", CreatedBy = "seed" };
        ctx.GeneralLedgerAccounts.Add(acct);
        var entry = new AccountingJournalEntry { CompanyId = CompanyOne, Folio = "POL-W7", Series = "DR", EntryDateUtc = now, FiscalYear = 2026, FiscalMonth = 3, Concept = "Aux", FiscalBalanceEnabled = true, Status = JournalEntryStatus.Applied, CreatedBy = "seed" };
        ctx.AccountingJournalEntries.Add(entry);
        ctx.DisbursementPaymentBeneficiaries.Add(new DisbursementPaymentBeneficiary { CompanyId = CompanyOne, BeneficiaryCode = "BEN-1", Rfc = "PROV800101AAA", BusinessName = "Refaccionaria Norte", IsActive = true, CreatedBy = "seed" });
        var inv = new FreightInvoice { CompanyId = CompanyOne, Folio = "F-100", Serie = "A", CustomerId = 5, CustomerName = "Cliente Uno", TotalAmount = 1000m, Status = FreightInvoiceStatus.Stamped, CreatedBy = "seed" };
        ctx.FreightInvoices.Add(inv);
        var ediBatch = new EdiTransactionBatch { CompanyId = CompanyOne, BatchFolio = "EDI-1", TradingPartnerCode = "GM", TradingPartnerName = "GM", OriginalFileName = "204.edi", Status = EdiBatchStatus.ProcessedWithErrors, CreatedBy = "seed" };
        ctx.EdiTransactionBatches.Add(ediBatch);
        var insp = new PhysicalInspectionRecord { CompanyId = CompanyOne, YardLocationId = 1, Folio = "INSP-1", TractorCode = "T-1", DriverName = "Juan", InspectorName = "Luis", CreatedBy = "seed" };
        ctx.PhysicalInspectionRecords.Add(insp);
        var ordAssigned = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = "PED-LOCK", AssignmentOrderId = 50, OriginLocationName = "MTY", DestinationLocationName = "GDL", Status = FreightOrderStatus.EnTransito, CreatedBy = "seed" };
        var ordOpen = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = "PED-OPEN", AssignmentOrderId = null, OriginLocationName = "MTY", DestinationLocationName = "GDL", Status = FreightOrderStatus.ConfirmadoPendienteAsignar, CreatedBy = "seed" };
        ctx.CustomerFreightOrders.AddRange(ordAssigned, ordOpen);
        await ctx.SaveChangesAsync();

        ctx.AccountingJournalEntryItems.Add(new AccountingJournalEntryItem { AccountingJournalEntryId = entry.Id, LineNumber = 1, AccountCode = "1010", AccountName = "Bancos", Debit = 400m, LineConcept = "Abono", CreatedBy = "seed" });
        var ediErr = new EdiTransactionError { CompanyId = CompanyOne, EdiBatchId = ediBatch.Id, RecordLineNumber = 2, SegmentIdentifier = "N1", ErrorCode = "E01", ErrorDescription = "Falta codigo", IsResolved = false, CreatedBy = "seed" };
        ctx.EdiTransactionErrors.Add(ediErr);
        await ctx.SaveChangesAsync();

        var glSvc = new GeneralLedgerService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IValidator<CreateJournalEntryCommand>>(), Mock.Of<IValidator<ApplyJournalEntryCommand>>(), Mock.Of<IValidator<CancelJournalEntryCommand>>(), Mock.Of<IValidator<CreateAccountingAccountCommand>>(), Mock.Of<IValidator<UpdatePeriodStatusAndLocksCommand>>(), Mock.Of<IValidator<GenerateDiotLayoutCommand>>());
        (await glSvc.UpdateFinancialStatementAccountMappingWave07Async(CompanyOne, new ToggleFinancialAccountMappingWave07Request(acct.Id, "BALANCE", true))).IsSuccess.Should().BeTrue();
        (await glSvc.GetFinancialStatementAccountsWave07Async(CompanyOne, "BALANCE")).Value![0].IsPostable.Should().BeTrue();
        (await glSvc.GetAccountingAuxiliaryWave07Async(CompanyOne, "1010", fiscalOnly: true)).Value!.Should().HaveCount(1);

        var apSvc = new VendorAccountsPayableMatchingService(ctx, Mock.Of<ITenantPolicyProvider>());
        (await apSvc.GetMaintenanceSuppliersBrowserWave07Async(CompanyOne)).Value!.Should().HaveCount(1);
        var extInv = await apSvc.SaveOrDeleteVendorExternalInvoiceWave07Async(CompanyOne, new UpsertVendorExternalInvoiceWave07Request(null, 1, "PROV800101AAA", "Refaccionaria Norte", "F", "10", 100m, 16m, 116m, IsWithoutXml: true));
        extInv.Value!.Message.Should().Be("Archivo Cargado Correctamente");
        (await apSvc.ReleaseCxpCreditNoteApplicationWave07Async(CompanyOne, extInv.Value.AffectedId)).IsSuccess.Should().BeTrue();

        var treSvc = new TreasuryService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), Mock.Of<IPacTimbradoService>(), NullLogger<TreasuryService>.Instance, Mock.Of<IValidator<CreateBankAccountRequest>>(), Mock.Of<IValidator<CreateBankMovementRequest>>(), Mock.Of<IValidator<ReconcileBankMovementRequest>>(), Mock.Of<IValidator<CreatePaymentComplementRequest>>());
        (await treSvc.AttachBankDepositComplementWave07Async(CompanyOne, new AttachBankDepositComplementWave07Request(5, "Cliente Uno", "XAXX010101000", 500m, "REP-1", "SPEI-1")))
            .Value!.Message.Should().Be("Archivo Cargado Correctamente");
        (await treSvc.ApplyInvoicesToDepositWave07Async(CompanyOne, new ApplyInvoicesToDepositWave07Request(5, 1, inv.Folio, inv.Id, 2000m)))
            .IsFailure.Should().BeTrue();
        (await treSvc.ApplyInvoicesToDepositWave07Async(CompanyOne, new ApplyInvoicesToDepositWave07Request(5, 1, inv.Folio, inv.Id, 600m)))
            .IsSuccess.Should().BeTrue();
        (await treSvc.ReprocessEdiErrorBatchesWave07Async(CompanyOne, new ReprocessEdiErrorsWave07Request([ediErr.Id])))
            .IsSuccess.Should().BeTrue();
        (await treSvc.GetEdiErrorBatchesWave07Async(CompanyOne, onlyUnresolved: true)).Value!.Should().BeEmpty();

        var yardSvc = new YardManagementService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<YardManagementService>.Instance);
        var dmg = await yardSvc.SaveOrDeleteInspectionDamageWave07Async(CompanyOne, new SaveOrDeleteInspectionDamageWave07Request(null, insp.Id, "GOLPE", "Defensa delantera", "MAYOR", "Reparar"));
        (await yardSvc.GetInspectionDamagesAndEvidencesWave07Async(CompanyOne, insp.Id)).Value!.Should().HaveCount(1);
        (await yardSvc.SaveOrDeleteInspectionDamageWave07Async(CompanyOne, new SaveOrDeleteInspectionDamageWave07Request(dmg.Value!.AffectedId, insp.Id, "GOLPE", "", "MAYOR", null, Delete: true))).IsSuccess.Should().BeTrue();

        var foSvc = new FreightOrderService(ctx, Mock.Of<ITenantPolicyProvider>());
        var attLock = await foSvc.AttachOrDeleteOrderDocumentWave07Async(CompanyOne, new ManageOrderAttachmentWave07Request(null, ordAssigned.Id, "BOL", "bol.pdf", "/bol.pdf"));
        (await foSvc.AttachOrDeleteOrderDocumentWave07Async(CompanyOne, new ManageOrderAttachmentWave07Request(attLock.Value!.AffectedId, ordAssigned.Id, "BOL", "bol.pdf", "/bol.pdf", Delete: true)))
            .IsFailure.Should().BeTrue();
        (await foSvc.LinkOrdersToPreInvoiceOrUsaInvoiceWave07Async(CompanyOne, new LinkOrdersToInvoiceWave07Request([ordOpen.Id], "USA-901", IsUsaInvoice: true))).IsSuccess.Should().BeTrue();
        (await foSvc.AssignTrailerToFreightOrderWave07Async(CompanyOne, new AssignTrailerToOrderWave07Request(ordOpen.Id, "CAJA-55"))).IsSuccess.Should().BeTrue();
    }
}
