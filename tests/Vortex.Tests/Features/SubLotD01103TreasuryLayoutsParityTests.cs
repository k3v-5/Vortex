using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01103TreasuryLayoutsParityTests
{
    private static VortexDbContext CreateDb(string name) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options);

    private static (DirectDepositReimbursementService DirectService, TreasuryReconciliationService ReconService) CreateServices(VortexDbContext db) =>
        (
            new DirectDepositReimbursementService(db, Mock.Of<ITenantPolicyProvider>()),
            new TreasuryReconciliationService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<TreasuryReconciliationService>.Instance)
        );

    private static async Task<(BankAccount BbvaAccount, TreasuryLayoutTemplate SameTpl, TreasuryLayoutTemplate SpeiTpl)> SeedTreasuryInfraAsync(
        VortexDbContext db,
        int cid)
    {
        var account = new BankAccount
        {
            CompanyId = cid,
            BankName = "BBVA",
            AccountNumber = "0198765432",
            Clabe = "012180001987654321",
            Currency = "MXN",
            Alias = "CUENTA OPERATIVA",
            IsActive = true
        };
        db.BankAccounts.Add(account);
        await db.SaveChangesAsync();

        db.BankAccountTreasuryProfiles.Add(new BankAccountTreasuryProfile
        {
            CompanyId = cid,
            BankAccountId = account.Id,
            BankCatalogId = 12,
            ShowPettyCash = true,
            ShowAdvancesAndExpenses = true,
            CheckFormatId = 1,
            PolicyGenerationMode = 1,
            SkipClientDepositPolicy = false,
            Status = "ACTIVO"
        });

        var sameTpl = new TreasuryLayoutTemplate
        {
            CompanyId = cid,
            BankId = 12,
            BankCode = "012",
            BankName = "BBVA",
            LayoutName = "BBVA MISMO BANCO H2H",
            TreasuryType = "ANTICIPOS_GASTOS",
            IsSameBank = true,
            FileExtension = "txt",
            FieldDelimiter = "|",
            IncludeHeader = true,
            IncludeSummary = true
        };
        var speiTpl = new TreasuryLayoutTemplate
        {
            CompanyId = cid,
            BankId = 12,
            BankCode = "012",
            BankName = "BBVA",
            LayoutName = "BBVA SPEI INTERBANCARIO",
            TreasuryType = "ANTICIPOS_GASTOS",
            IsSameBank = false,
            FileExtension = "txt",
            FieldDelimiter = "|",
            IncludeHeader = true,
            IncludeSummary = true
        };
        db.TreasuryLayoutTemplates.AddRange(sameTpl, speiTpl);
        await db.SaveChangesAsync();

        db.BankAccountTreasuryLayoutLinks.AddRange(
            new BankAccountTreasuryLayoutLink { CompanyId = cid, BankAccountId = account.Id, LayoutType = "MISMO_BANCO", LayoutId = sameTpl.Id, Status = "ACTIVO" },
            new BankAccountTreasuryLayoutLink { CompanyId = cid, BankAccountId = account.Id, LayoutType = "INTERBANCARIO", LayoutId = speiTpl.Id, Status = "ACTIVO" });

        db.WorkAreas.Add(new AreaTrabajo(0, "TRACTOCARGA NORTE", "División Norte", 1, "ACTIVO", false, cid, "seed"));
        await db.SaveChangesAsync();

        return (account, sameTpl, speiTpl);
    }

    [Fact]
    public async Task L504_PettyCashLayout_Should_GenerateTokenArchive_PolicyWithoutRef_ValidateDuplicateRef_AndEnforceUndoGuard()
    {
        using var db = CreateDb("D01103_PettyCashLayout");
        const int cid = 51;
        var (account, _, _) = await SeedTreasuryInfraAsync(db, cid);
        var (directService, _) = CreateServices(db);

        var disb = new PettyCashTreasuryDisbursement
        {
            CompanyId = cid,
            Folio = "CC-001",
            PettyCashBoxId = 5,
            PettyCashBoxName = "CAJA MONTERREY",
            CustodianUserId = 88,
            CustodianName = "MARIA LOPEZ",
            DisbursementAmount = 3250.75m,
            BankId = 12,
            BankName = "BBVA",
            BankAccountNumber = "0112233445",
            Status = "SOLICITADO"
        };
        db.PettyCashTreasuryDisbursements.Add(disb);
        await db.SaveChangesAsync();

        var staged = await directService.StagePettyCashLayoutItemLegacyAsync(new(
            cid, "CAJA_CHICA", "PETTY_CASH_DISBURSEMENT", disb.Id, "CC-001", "CAJA_CHICA",
            "CAJA MONTERREY", 88, "MARIA LOPEZ", 12, "BBVA", "0112233445", string.Empty, string.Empty,
            3250.75m, "MXN", 1.0m, true, true, null, null, false, DateTime.UtcNow, "Reposicion", "tesorero"), cid, "tesorero");
        staged.IsSuccess.Should().BeTrue();

        var gen = await directService.GeneratePettyCashBatchLayoutLegacyAsync(
            new(cid, account.Id, new() { staged.Value!.Id }, DateTime.UtcNow, "tesorero"), cid, "tesorero");
        gen.IsSuccess.Should().BeTrue();
        gen.Value!.BatchToken.Should().StartWith("TESORERO");
        gen.Value.Archives.Should().HaveCount(1);
        gen.Value.Archives[0].ContentSha256.Should().HaveLength(64);
        gen.Value.Archives[0].LayoutContent.Should().Contain("3250.75");

        (await db.PettyCashTreasuryDisbursements.FirstAsync(p => p.Id == disb.Id)).BankLayoutToken.Should().Be(gen.Value.BatchToken);

        var policyNoRef = await directService.GeneratePettyCashPolicyWithoutReferenceLegacyAsync(
            new(cid, staged.Value.Id, account.Id, DateTime.UtcNow, "tesorero"), cid, "tesorero");
        policyNoRef.IsSuccess.Should().BeTrue();
        policyNoRef.Value!.HasJournalVoucher.Should().BeTrue();
        policyNoRef.Value.Status.Should().Be("CON_POLIZA_SIN_REF");

        var savedRefs = await directService.SavePettyCashDepositReferenceLegacyAsync(new(
            cid, account.Id,
            new() { new(staged.Value.Id, "REF-CC-7788", "TRANSFERENCIA", null, null, DateTime.UtcNow, DateTime.UtcNow) },
            false, "tesorero"), cid, "tesorero");
        savedRefs.IsSuccess.Should().BeTrue();
        savedRefs.Value![0].Status.Should().Be("DEPOSITADO");
        savedRefs.Value[0].LinkedBankMovementId.Should().NotBeNull();
        (await db.JournalVouchers.CountAsync(j => j.CompanyId == cid)).Should().Be(1);

        // Undo blocked while active bank reference exists
        var blockedUndo = await directService.UndoPettyCashLayoutByTokenLegacyAsync(
            new(cid, gen.Value.BatchToken, "tesorero"), cid, "tesorero");
        blockedUndo.IsSuccess.Should().BeFalse();
        blockedUndo.ErrorCode.Should().Be("CONFLICT");

        // Cancel reference then undo token cleanly
        var cancelRef = await directService.CancelPettyCashDepositReferenceLegacyAsync(
            new(cid, staged.Value.Id, "Error de captura", "tesorero"), cid, "tesorero");
        cancelRef.IsSuccess.Should().BeTrue();

        var undoOk = await directService.UndoPettyCashLayoutByTokenLegacyAsync(
            new(cid, gen.Value.BatchToken, "tesorero"), cid, "tesorero");
        undoOk.IsSuccess.Should().BeTrue();
        undoOk.Value.Should().Be(1);
        (await db.PettyCashTreasuryDisbursements.FirstAsync(p => p.Id == disb.Id)).BankLayoutToken.Should().BeNull();
    }

    [Fact]
    public async Task L505_AdvanceExpenseLayout_Should_SplitSameAndInterbank_EnforceCheckUniqueness_ClosedPeriod_AndCancelGuards()
    {
        using var db = CreateDb("D01103_AdvanceLayout");
        const int cid = 52;
        var (account, _, _) = await SeedTreasuryInfraAsync(db, cid);
        var (_, reconService) = CreateServices(db);

        // Closed accounting period for last month
        var closedStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1).AddMonths(-1);
        db.AccountingPeriods.Add(new AccountingPeriod
        {
            CompanyId = cid,
            FiscalYear = closedStart.Year,
            PeriodNumber = closedStart.Month,
            StartDateUtc = closedStart,
            EndDateUtc = closedStart.AddMonths(1).AddSeconds(-1),
            Status = "CERRADO"
        });
        await db.SaveChangesAsync();

        var sameBankItem = await reconService.StageTreasuryAdvanceExpenseItemLegacyAsync(new(
            cid, "ANTICIPOS_GASTOS", "ADVANCE_DEPOSIT", 101, "ANT-101", "ANTICIPO", "TRACTOCARGA NORTE",
            21, "PEDRO PEREZ", 12, "BBVA", "0155443322", "", "", 1500.50m, "MXN", 1.0m,
            true, true, null, null, false, DateTime.UtcNow, null, "usr"), cid, "usr");
        var interbankItem = await reconService.StageTreasuryAdvanceExpenseItemLegacyAsync(new(
            cid, "ANTICIPOS_GASTOS", "EXPENSE_REIMBURSEMENT", 102, "GAS-102", "GASTO", "TRACTOCARGA NORTE",
            22, "JUAN GOMEZ", 14, "SANTANDER", "", "014180001234567890", "", 2499.75m, "MXN", 1.0m,
            true, true, null, null, false, DateTime.UtcNow, null, "usr"), cid, "usr");
        var unreadyItem = await reconService.StageTreasuryAdvanceExpenseItemLegacyAsync(new(
            cid, "ANTICIPOS_GASTOS", "ADVANCE_DEPOSIT", 103, "ANT-103", "ANTICIPO", "TRACTOCARGA NORTE",
            23, "SIN CUENTA", 14, "SANTANDER", "", "", "", 900m, "MXN", 1.0m,
            false, true, null, null, false, DateTime.UtcNow, null, "usr"), cid, "usr");

        var invalidCheck = await reconService.ValidateTreasuryLayoutSelectionLegacyAsync(
            cid, new(cid, account.Id, new() { sameBankItem.Value!.Id, unreadyItem.Value!.Id }));
        invalidCheck.IsSuccess.Should().BeTrue();
        invalidCheck.Value!.IsValid.Should().BeFalse();
        invalidCheck.Value.InvalidItemsCount.Should().Be(1);

        var validCheck = await reconService.ValidateTreasuryLayoutSelectionLegacyAsync(
            cid, new(cid, account.Id, new() { sameBankItem.Value.Id, interbankItem.Value!.Id }));
        validCheck.Value!.IsValid.Should().BeTrue();
        validCheck.Value.TotalValidAmount.Should().Be(4000.25m);

        var batch = await reconService.GenerateTreasuryAdvanceExpenseLayoutLegacyAsync(
            cid, new(cid, account.Id, new() { sameBankItem.Value.Id, interbankItem.Value.Id }, DateTime.UtcNow, "jefe"), "jefe");
        batch.IsSuccess.Should().BeTrue();
        batch.Value!.SameBankItemsCount.Should().Be(1);
        batch.Value.SameBankAmount.Should().Be(1500.50m);
        batch.Value.InterbankItemsCount.Should().Be(1);
        batch.Value.InterbankAmount.Should().Be(2499.75m);
        batch.Value.Archives.Should().HaveCount(2);

        // Save reference in closed period must fail
        var closedPeriodSave = await reconService.SaveTreasuryDepositReferencesLegacyAsync(
            cid,
            new(cid, account.Id, new() { new(sameBankItem.Value.Id, "CHK-ERR", "02", 501, null, closedStart.AddDays(5), closedStart.AddDays(5)) }, false, "jefe"),
            "jefe");
        closedPeriodSave.IsSuccess.Should().BeFalse();

        // Valid save with cheque 02 in current open period
        var okRefs = await reconService.SaveTreasuryDepositReferencesLegacyAsync(
            cid,
            new(cid, account.Id, new()
            {
                new(sameBankItem.Value.Id, "REF-CHQ-501", "02", 501, "BANCOMER", DateTime.UtcNow, DateTime.UtcNow),
                new(interbankItem.Value.Id, "REF-SPEI-882", "TRANSFERENCIA", null, null, DateTime.UtcNow, DateTime.UtcNow)
            }, false, "jefe"),
            "jefe");
        okRefs.IsSuccess.Should().BeTrue();

        var lastCheck = await reconService.GetLastCheckNumberForBankAccountLegacyAsync(cid, account.Id);
        lastCheck.Value!.LastCheckNumber.Should().Be(501);
        lastCheck.Value.NextSuggestedCheckNumber.Should().Be(502);

        // Duplicate cheque number must fail
        var extraItem = await reconService.StageTreasuryAdvanceExpenseItemLegacyAsync(new(
            cid, "ANTICIPOS_GASTOS", "ADVANCE_DEPOSIT", 104, "ANT-104", "ANTICIPO", "TRACTOCARGA NORTE",
            24, "OTRO OPERADOR", 12, "BBVA", "0199998888", "", "", 500m, "MXN", 1.0m,
            true, true, null, null, false, DateTime.UtcNow, null, "usr"), cid, "usr");
        var dupCheckSave = await reconService.SaveTreasuryDepositReferencesLegacyAsync(
            cid,
            new(cid, account.Id, new() { new(extraItem.Value!.Id, "REF-CHQ-DUP", "02", 501, "BANCOMER", DateTime.UtcNow, DateTime.UtcNow) }, false, "jefe"),
            "jefe");
        dupCheckSave.IsSuccess.Should().BeFalse();

        // Verify legacy cancellation guards on staged items (agreement, settlement, pending comprobacion -1)
        var lockedComprob = await reconService.StageTreasuryAdvanceExpenseItemLegacyAsync(new(
            cid, "ANTICIPOS_GASTOS", "ADVANCE_DEPOSIT", 105, "ANT-105", "ANTICIPO", "TRACTOCARGA NORTE",
            25, "OPE BLOQUEADO", 12, "BBVA", "0199997777", "", "", 800m, "MXN", 1.0m,
            true, true, null, null, true, DateTime.UtcNow, null, "usr"), cid, "usr");
        var blockedCancel = await reconService.CancelTreasuryLayoutDepositLegacyAsync(
            cid, new(cid, lockedComprob.Value!.Id, "Intento cancelacion", "jefe"), "jefe");
        blockedCancel.IsSuccess.Should().BeFalse();
        blockedCancel.Error.Should().Contain("-1");

        var lockedAgreement = await reconService.StageTreasuryAdvanceExpenseItemLegacyAsync(new(
            cid, "ANTICIPOS_GASTOS", "ADVANCE_DEPOSIT", 106, "ANT-106", "ANTICIPO", "TRACTOCARGA NORTE",
            26, "OPE CONVENIO", 12, "BBVA", "0199996666", "", "", 700m, "MXN", 1.0m,
            true, true, 99, null, false, DateTime.UtcNow, null, "usr"), cid, "usr");
        (await reconService.CancelTreasuryLayoutDepositLegacyAsync(
            cid, new(cid, lockedAgreement.Value!.Id, "Convenio", "jefe"), "jefe")).IsSuccess.Should().BeFalse();

        var lockedSettlement = await reconService.StageTreasuryAdvanceExpenseItemLegacyAsync(new(
            cid, "ANTICIPOS_GASTOS", "ADVANCE_DEPOSIT", 107, "ANT-107", "ANTICIPO", "TRACTOCARGA NORTE",
            27, "OPE LIQ", 12, "BBVA", "0199995555", "", "", 650m, "MXN", 1.0m,
            true, true, null, 77, false, DateTime.UtcNow, null, "usr"), cid, "usr");
        (await reconService.CancelTreasuryLayoutDepositLegacyAsync(
            cid, new(cid, lockedSettlement.Value!.Id, "Liquidacion", "jefe"), "jefe")).IsSuccess.Should().BeFalse();

        var cancelOk = await reconService.CancelTreasuryLayoutDepositLegacyAsync(
            cid, new(cid, extraItem.Value.Id, "Ya no requerido", "jefe"), "jefe");
        cancelOk.IsSuccess.Should().BeTrue();

        var export = await reconService.ExportTreasuryLayoutReferencesLegacyAsync(cid, batch.Value.BatchToken);
        export.IsSuccess.Should().BeTrue();
        export.Value!.TotalRows.Should().Be(2);
        export.Value.TotalAmount.Should().Be(4000.25m);
        export.Value.CsvContent.Should().Contain("REF-CHQ-501").And.Contain("REF-SPEI-882");
    }
}
