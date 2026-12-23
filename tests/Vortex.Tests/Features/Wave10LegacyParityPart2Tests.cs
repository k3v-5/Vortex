using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave10LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave10Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1846ToL1887_GlPnlLogisticsAndAccountsPayableGuardsContraReciboFactoring_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var acct = new GeneralLedgerAccount { CompanyId = CompanyOne, AccountCode = "6100", AccountName = "Combustibles", Classification = AccountClassification.ResultadosDeudoras, Nature = AccountNature.Deudora, IsPostable = true, SatGroupCode = "601.10", CreatedBy = "seed" };
        ctx.GeneralLedgerAccounts.Add(acct);
        var trip = new TripLog { CompanyId = CompanyOne, AssignmentOrderId = 1, AssignmentOrderFolio = "OA-10", TractorUnitId = 1, TractorEconomicNumber = "T-1", DriverEmployeeId = 1, DriverFullName = "Juan", CreatedBy = "seed" };
        ctx.TripLogs.Add(trip);
        var vInv = new VendorPayableInvoice { CompanyId = CompanyOne, BeneficiaryId = 1, VendorRfc = "PROV850101AAA", VendorName = "Proveedora Norte", InvoiceSeries = "F", InvoiceFolio = "P-1001", UuidFiscal = "UUID-P-1001", IssueDate = now, DueDate = now.AddDays(30), ReceptionDate = now, Subtotal = 1000m, TotalAmount = 1160m, CurrentBalance = 1160m, CreatedBy = "seed" };
        ctx.VendorPayableInvoices.Add(vInv);
        var cr = new VendorContraRecibo { CompanyId = CompanyOne, Folio = "CR-101", VendorId = 1, VendorLegalName = "Proveedora Norte", VendorRfc = "PROV850101AAA", ReceptionDateUtc = now, ScheduledPaymentDateUtc = now.AddDays(15), ReceivedBy = "cxp", CreatedBy = "seed" };
        ctx.VendorContraRecibos.Add(cr);
        var fInv = new FreightInvoice { CompanyId = CompanyOne, Folio = "FAC-101", Serie = "A", CustomerId = 5, CustomerName = "Cliente Norte", CustomerRfc = "CLIN850101AAA", TotalAmount = 5000m, CreatedBy = "seed" };
        ctx.FreightInvoices.Add(fInv);
        await ctx.SaveChangesAsync();

        var policy = Mock.Of<ITenantPolicyProvider>();

        // 1. General Ledger P&L Concept + Title binding
        var glSvc = new GeneralLedgerService(ctx, policy,
            Mock.Of<IValidator<CreateJournalEntryCommand>>(), Mock.Of<IValidator<ApplyJournalEntryCommand>>(),
            Mock.Of<IValidator<CancelJournalEntryCommand>>(), Mock.Of<IValidator<CreateAccountingAccountCommand>>(),
            Mock.Of<IValidator<UpdatePeriodStatusAndLocksCommand>>(), Mock.Of<IValidator<GenerateDiotLayoutCommand>>());
        (await glSvc.GetPnlConceptDetailsWave10Async(CompanyOne, "61")).Value.Should().ContainSingle(x => x.AccountCode == "6100");
        (await glSvc.BindPnlStatementTitleWave10Async(CompanyOne, new BindPnlTitleWave10Request(CompanyOne, acct.Id, "GASTOS_OPERACION"))).IsSuccess.Should().BeTrue();

        // 2. Logistics tracking + finish route
        var aoSvc = new AssignmentOrderService(ctx, policy, NullLogger<AssignmentOrderService>.Instance);
        (await aoSvc.UpdateLogisticsTrackingAndStatusWave10Async(CompanyOne, new UpdateLogisticsTrackingWave10Request(CompanyOne, 1, trip.Id, "LOGISTICA", "Arribo confirmado", true))).IsSuccess.Should().BeTrue();
        (await ctx.TripLogs.FirstAsync(t => t.Id == trip.Id)).IsRouteFinished.Should().BeTrue();

        // 3. Accounts Payable vendor invoice search guards (criteria + RFC required)
        var apSvc = new VendorAccountsPayableMatchingService(ctx, policy);
        var noCrit = await apSvc.SearchVendorInvoicesWithGuardsWave10Async(CompanyOne, new SearchVendorInvoicesWave10Request(CompanyOne, null, null, null));
        noCrit.IsSuccess.Should().BeFalse();
        noCrit.Error.Should().Be("Proporciona al Menos un Criterio de Busqueda.");

        var noRfc = await apSvc.SearchVendorInvoicesWithGuardsWave10Async(CompanyOne, new SearchVendorInvoicesWave10Request(CompanyOne, null, null, "P-1001"));
        noRfc.IsSuccess.Should().BeFalse();
        noRfc.Error.Should().Be("El RFC del Emisor es Requerido.");

        var found = await apSvc.SearchVendorInvoicesWithGuardsWave10Async(CompanyOne, new SearchVendorInvoicesWave10Request(CompanyOne, "PROV850101AAA", null, "P-1001"));
        found.Value.Should().ContainSingle(x => x.Id == vInv.Id);

        // 4. Tax compute + Counter Receipt add & review date + Factoring apply + Nettings + Attachments
        var tax = await apSvc.ComputeVendorInvoiceTaxesWave10Async(CompanyOne, new ComputeVendorInvoiceTaxesWave10Request(CompanyOne, vInv.Id, 2000m, 0.16m, 0.04m));
        tax.Value!.TotalAmount.Should().Be(2240m);
        tax.Value.Message.Should().Be("Impuestos generados");

        var addCr = await apSvc.AddInvoicesToCounterReceiptWave10Async(CompanyOne, new AddInvoicesToCounterReceiptWave10Request(CompanyOne, cr.Id, new List<int> { vInv.Id }));
        addCr.Value.Should().Be("Facturas Agregadas a Contra Recibo.");

        var revDate = await apSvc.UpdateCounterReceiptReviewDateWave10Async(CompanyOne, new UpdateCounterReceiptReviewDateWave10Request(CompanyOne, cr.Id, now.AddDays(20)));
        revDate.Value.Should().Be("La fecha de Revisión fue actualizada correctamente.");

        var fact = await apSvc.ApplyInvoicesToFactoringWave10Async(CompanyOne, new ApplyInvoicesToFactoringWave10Request(CompanyOne, 1, new List<int> { fInv.Id }, 0.80m));
        fact.Value.Should().Be("Se aplicaron todas las facturas");

        (await apSvc.ManagePayablesOrPdfAttachmentWave10Async(CompanyOne, new ManageDigitalAttachmentWave10Request(CompanyOne, "CXP_PROVEEDOR", vInv.Id.ToString(), "PDF", "fac.pdf", "/fac.pdf"))).IsSuccess.Should().BeTrue();
    }
}
