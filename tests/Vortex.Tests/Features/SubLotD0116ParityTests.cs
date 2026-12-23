using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.CreditNotesAndRep.Dtos;
using Vortex.Application.Features.SavingsAndLoans.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0116ParityTests
{
    private VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    private CreditNoteAndRepService CreateCreditNoteService(VortexDbContext db, int companyId)
    {
        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        policyProviderMock.Setup(p => p.GetPolicy<ICreditNoteAndRepPolicy>(companyId))
            .Returns(new DefaultCreditNoteAndRepPolicy());

        return new CreditNoteAndRepService(db, policyProviderMock.Object, NullLogger<CreditNoteAndRepService>.Instance);
    }

    private SavingsAndLoansService CreateSavingsService(VortexDbContext db, int companyId)
    {
        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        policyProviderMock.Setup(p => p.GetPolicy<ISavingsAndCafeteriaPolicy>(companyId))
            .Returns(new SavingsAndCafeteriaStandardPolicy());

        return new SavingsAndLoansService(db, policyProviderMock.Object, NullLogger<SavingsAndLoansService>.Instance);
    }

    [Fact]
    public async Task abcAplicacionesNotaCredito_ApplyCreditNote_CalculatesBalancesAndDeductsAvailable()
    {
        const int testCompanyId = 12;
        var db = CreateInMemoryDbContext(nameof(abcAplicacionesNotaCredito_ApplyCreditNote_CalculatesBalancesAndDeductsAvailable));
        var service = CreateCreditNoteService(db, testCompanyId);

        var invoice = new FreightInvoice
        {
            CompanyId = testCompanyId, Folio = "FAC-2026-001", Serie = "A",
            CustomerId = 101, CustomerName = "Cliente Industrial SA", CustomerRfc = "CIN900101ABC",
            TotalAmount = 10000m, Subtotal = 8620.69m, VatAmount = 1379.31m,
            FiscalUuid = Guid.NewGuid().ToString().ToUpper()
        };
        db.FreightInvoices.Add(invoice);

        var note = new CreditNote
        {
            CompanyId = testCompanyId, Folio = "NC-2026-001", Serie = "NC",
            CustomerId = 101, CustomerName = "Cliente Industrial SA", CustomerRfc = "CIN900101ABC",
            TotalAmount = 4000m, AvailableBalance = 4000m, Status = CreditNoteStatus.Stamped
        };
        db.CreditNotes.Add(note);
        await db.SaveChangesAsync();

        var cmd = new ApplyCreditNoteToInvoiceCommand(note.Id, invoice.Id, 2500m, "OPERADOR_TEST", "Aplicación parcial");
        var result = await service.ApplyCreditNoteToInvoiceAsync(cmd);

        result.IsSuccess.Should().BeTrue();
        result.Value.AppliedAmount.Should().Be(2500m);
        result.Value.NewAvailableBalance.Should().Be(1500m);
        result.Value.NewInvoiceRemainingBalance.Should().Be(7500m);

        var updatedNote = await db.CreditNotes.FirstAsync(n => n.Id == note.Id);
        updatedNote.AvailableBalance.Should().Be(1500m);
        updatedNote.Status.Should().Be(CreditNoteStatus.PartiallyApplied);

        var appRecord = await db.CreditNoteApplications.FirstOrDefaultAsync(a => a.CreditNoteId == note.Id);
        appRecord.Should().NotBeNull();
        appRecord!.AppliedAmount.Should().Be(2500m);
        appRecord.SecurityTokenSha256.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task abcAplicacionesNotaCredito_CancelApplication_RestoresCreditNoteBalanceAndStatus()
    {
        const int testCompanyId = 14;
        var db = CreateInMemoryDbContext(nameof(abcAplicacionesNotaCredito_CancelApplication_RestoresCreditNoteBalanceAndStatus));
        var service = CreateCreditNoteService(db, testCompanyId);

        var note = new CreditNote
        {
            CompanyId = testCompanyId, Folio = "NC-2026-002", Serie = "NC",
            CustomerId = 102, CustomerName = "Cliente Norte SA", CustomerRfc = "CNO900101DEF",
            TotalAmount = 5000m, AvailableBalance = 2000m, Status = CreditNoteStatus.PartiallyApplied
        };
        db.CreditNotes.Add(note);

        var app = new CreditNoteApplication
        {
            CompanyId = testCompanyId, CreditNoteId = 0, FreightInvoiceId = 999,
            InvoiceFolio = "FAC-999", AppliedAmount = 3000m,
            PreviousInvoiceBalance = 8000m, RemainingInvoiceBalance = 5000m, AppliedByUser = "USER_ORIGINAL"
        };
        note.Applications.Add(app);
        await db.SaveChangesAsync();

        var cancelResult = await service.CancelCreditNoteApplicationAsync(app.Id, "AUDITOR_MESA");
        cancelResult.IsSuccess.Should().BeTrue();

        var updatedNote = await db.CreditNotes.FirstAsync(n => n.Id == note.Id);
        updatedNote.AvailableBalance.Should().Be(5000m);
        updatedNote.Status.Should().Be(CreditNoteStatus.Stamped);
        updatedNote.UpdatedBy.Should().Be("AUDITOR_MESA");

        var softDeletedApp = await db.CreditNoteApplications.IgnoreQueryFilters().FirstAsync(a => a.Id == app.Id);
        softDeletedApp.IsDeleted.Should().BeTrue();
        softDeletedApp.DeletedBy.Should().Be("AUDITOR_MESA");
        softDeletedApp.DeletedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task abcAplicacionesPago_CancelReceiptApplication_RejectsIfStamped()
    {
        const int testCompanyId = 16;
        var db = CreateInMemoryDbContext(nameof(abcAplicacionesPago_CancelReceiptApplication_RejectsIfStamped));
        var service = CreateCreditNoteService(db, testCompanyId);

        var receipt = new PaymentReceiptComplement
        {
            CompanyId = testCompanyId,
            Folio = "REP-2026-001",
            Status = PaymentReceiptStatus.Stamped,
            FiscalUuid = Guid.NewGuid().ToString().ToUpper()
        };
        var doc = new PaymentReceiptDocRelated
        {
            FreightInvoiceId = 1,
            InvoiceFolio = "F-001",
            PaidAmount = 2000m,
            PaymentReceiptComplement = receipt
        };
        db.PaymentReceiptComplements.Add(receipt);
        db.PaymentReceiptDocRelateds.Add(doc);
        await db.SaveChangesAsync();

        var result = await service.CancelPaymentReceiptApplicationAsync(doc.Id, "AUDITOR");
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("ya se encuentra timbrado ante el SAT");
    }

    [Fact]
    public async Task abcAplicacionesPago_CancelReceiptApplication_RejectsIfReconciled()
    {
        const int testCompanyId = 18;
        var db = CreateInMemoryDbContext(nameof(abcAplicacionesPago_CancelReceiptApplication_RejectsIfReconciled));
        var service = CreateCreditNoteService(db, testCompanyId);

        var receipt = new PaymentReceiptComplement
        {
            CompanyId = testCompanyId,
            Folio = "REP-2026-002",
            Status = PaymentReceiptStatus.Draft,
            IsReconciled = true
        };
        var doc = new PaymentReceiptDocRelated
        {
            FreightInvoiceId = 2,
            InvoiceFolio = "F-002",
            PaidAmount = 3500m,
            PaymentReceiptComplement = receipt
        };
        db.PaymentReceiptComplements.Add(receipt);
        db.PaymentReceiptDocRelateds.Add(doc);
        await db.SaveChangesAsync();

        var result = await service.CancelPaymentReceiptApplicationAsync(doc.Id, "AUDITOR");
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("cuenta con conciliación bancaria");
    }

    [Fact]
    public async Task abcAplicacionesPago_CancelReceiptApplication_Success_UpdatesTotals()
    {
        const int testCompanyId = 20;
        var db = CreateInMemoryDbContext(nameof(abcAplicacionesPago_CancelReceiptApplication_Success_UpdatesTotals));
        var service = CreateCreditNoteService(db, testCompanyId);

        var receipt = new PaymentReceiptComplement
        {
            CompanyId = testCompanyId,
            Folio = "REP-2026-003",
            Status = PaymentReceiptStatus.Draft,
            IsReconciled = false,
            TotalAmountPaid = 5000m,
            TotalTaxBaseIva16 = 4310.34m,
            TotalTaxAmountIva16 = 689.66m
        };
        var doc = new PaymentReceiptDocRelated
        {
            FreightInvoiceId = 3,
            InvoiceFolio = "F-003",
            PaidAmount = 5000m,
            BaseAmountIva = 4310.34m,
            TaxAmountIva = 689.66m,
            PaymentReceiptComplement = receipt
        };
        db.PaymentReceiptComplements.Add(receipt);
        db.PaymentReceiptDocRelateds.Add(doc);
        await db.SaveChangesAsync();

        var result = await service.CancelPaymentReceiptApplicationAsync(doc.Id, "TESORERO");
        result.IsSuccess.Should().BeTrue();

        var updatedReceipt = await db.PaymentReceiptComplements.FirstAsync(r => r.Id == receipt.Id);
        updatedReceipt.TotalAmountPaid.Should().Be(0m);
        updatedReceipt.TotalTaxBaseIva16.Should().Be(0m);

        var softDeletedDoc = await db.PaymentReceiptDocRelateds.IgnoreQueryFilters().FirstAsync(d => d.Id == doc.Id);
        softDeletedDoc.IsDeleted.Should().BeTrue();
        softDeletedDoc.DeletedBy.Should().Be("TESORERO");
    }

    [Fact]
    public async Task abcAplicacionesPago_CancelReceipt_RejectsIfReconciledOrStamped()
    {
        const int testCompanyId = 22;
        var db = CreateInMemoryDbContext(nameof(abcAplicacionesPago_CancelReceipt_RejectsIfReconciledOrStamped));
        var service = CreateCreditNoteService(db, testCompanyId);

        var receiptReconciled = new PaymentReceiptComplement
        {
            CompanyId = testCompanyId,
            Folio = "REP-REC",
            Status = PaymentReceiptStatus.Draft,
            IsReconciled = true
        };
        db.PaymentReceiptComplements.Add(receiptReconciled);

        var receiptStamped = new PaymentReceiptComplement
        {
            CompanyId = testCompanyId,
            Folio = "REP-STM",
            Status = PaymentReceiptStatus.Stamped,
            IsReconciled = false
        };
        db.PaymentReceiptComplements.Add(receiptStamped);
        await db.SaveChangesAsync();

        var res1 = await service.CancelPaymentReceiptAsync(receiptReconciled.Id, "ADMIN");
        res1.IsSuccess.Should().BeFalse();
        res1.Error.Should().Contain("cuenta con conciliación bancaria");

        var res2 = await service.CancelPaymentReceiptAsync(receiptStamped.Id, "ADMIN");
        res2.IsSuccess.Should().BeFalse();
        res2.Error.Should().Contain("ya se encuentra timbrado");
    }

    [Fact]
    public async Task abcAplicacionesPago_CancelReceipt_Success_SoftDeletesReceiptAndDocs()
    {
        const int testCompanyId = 24;
        var db = CreateInMemoryDbContext(nameof(abcAplicacionesPago_CancelReceipt_Success_SoftDeletesReceiptAndDocs));
        var service = CreateCreditNoteService(db, testCompanyId);

        var receipt = new PaymentReceiptComplement
        {
            CompanyId = testCompanyId,
            Folio = "REP-CANCEL",
            Status = PaymentReceiptStatus.Draft,
            IsReconciled = false,
            TotalAmountPaid = 2000m
        };
        var doc = new PaymentReceiptDocRelated
        {
            FreightInvoiceId = 4,
            InvoiceFolio = "F-004",
            PaidAmount = 2000m
        };
        receipt.RelatedDocuments.Add(doc);
        db.PaymentReceiptComplements.Add(receipt);
        await db.SaveChangesAsync();

        var result = await service.CancelPaymentReceiptAsync(receipt.Id, "AUDITOR_PAGOS");
        result.IsSuccess.Should().BeTrue();

        var softDeletedReceipt = await db.PaymentReceiptComplements.IgnoreQueryFilters().FirstAsync(r => r.Id == receipt.Id);
        softDeletedReceipt.IsDeleted.Should().BeTrue();
        softDeletedReceipt.Status.Should().Be(PaymentReceiptStatus.Cancelled);
        softDeletedReceipt.DeletedBy.Should().Be("AUDITOR_PAGOS");

        var softDeletedDoc = await db.PaymentReceiptDocRelateds.IgnoreQueryFilters().FirstAsync(d => d.Id == doc.Id);
        softDeletedDoc.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public async Task abcAportacionCajaAhorro_CreateContribution_UpdatesAccountAccumulatedSavings()
    {
        const int testCompanyId = 26;
        var db = CreateInMemoryDbContext(nameof(abcAportacionCajaAhorro_CreateContribution_UpdatesAccountAccumulatedSavings));
        var service = CreateSavingsService(db, testCompanyId);

        var account = new EmployeeSavingsAccount
        {
            CompanyId = testCompanyId,
            EmployeeId = 501,
            EmployeeFullName = "Pedro Ramos",
            TotalAccumulatedSavings = 5000m,
            Status = "ACTIVO"
        };
        db.EmployeeSavingsAccounts.Add(account);
        await db.SaveChangesAsync();

        var req = new RegisterSavingsContributionRequest(
            account.Id, 501, "ORDINARIA_NOMINA", 1500m, DateTime.UtcNow, "SEM-2026-10", "Aportación ordinaria"
        );

        var result = await service.CreateContributionAsync(req, testCompanyId, "NOMINA_ADMIN");
        result.IsSuccess.Should().BeTrue();
        result.Value.Amount.Should().Be(1500m);

        var updatedAccount = await db.EmployeeSavingsAccounts.FirstAsync(a => a.Id == account.Id);
        updatedAccount.TotalAccumulatedSavings.Should().Be(6500m);
    }

    [Fact]
    public async Task abcAportacionCajaAhorro_DeleteContribution_RestoresAccountBalanceAndCancelsRecord()
    {
        const int testCompanyId = 28;
        var db = CreateInMemoryDbContext(nameof(abcAportacionCajaAhorro_DeleteContribution_RestoresAccountBalanceAndCancelsRecord));
        var service = CreateSavingsService(db, testCompanyId);

        var account = new EmployeeSavingsAccount
        {
            CompanyId = testCompanyId,
            EmployeeId = 601,
            EmployeeFullName = "Luis Medina",
            TotalAccumulatedSavings = 8000m,
            Status = "ACTIVO"
        };
        db.EmployeeSavingsAccounts.Add(account);

        var contrib = new SavingsContribution
        {
            CompanyId = testCompanyId,
            SavingsAccountId = account.Id,
            EmployeeId = 601,
            ContributionAmount = 2000m,
            ContributionType = "EXTRAORDINARIA",
            Status = "APLICADA",
            PaymentModule = "MANUAL"
        };
        db.SavingsContributions.Add(contrib);
        await db.SaveChangesAsync();

        var deleteResult = await service.DeleteContributionAsync(contrib.Id, testCompanyId, "SUPERVISOR_CAJA");
        deleteResult.IsSuccess.Should().BeTrue();

        var updatedAccount = await db.EmployeeSavingsAccounts.FirstAsync(a => a.Id == account.Id);
        updatedAccount.TotalAccumulatedSavings.Should().Be(6000m);

        var cancelledContrib = await db.SavingsContributions.IgnoreQueryFilters().FirstAsync(c => c.Id == contrib.Id);
        cancelledContrib.IsDeleted.Should().BeTrue();
        cancelledContrib.Status.Should().Be("CANCELADA");
        cancelledContrib.DeletedBy.Should().Be("SUPERVISOR_CAJA");
        cancelledContrib.DeletedAtUtc.Should().NotBeNull();
    }
}
