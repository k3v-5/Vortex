using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01104SettlementAndAlimonyTests : SpecializedPayrollTestBase
{
    private static (VortexDbContext db, DriverSettlementPayrollService service) CreateSettlementHarness()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01104_Settlement_{Guid.NewGuid()}")
            .Options;
        var db = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultDriverSettlementPayrollPolicy>();
        services.AddTransient<StrictProfileDriverSettlementPayrollPolicy>();
        var sp = services.BuildServiceProvider();

        var service = new DriverSettlementPayrollService(
            db,
            new TenantPolicyProvider(sp),
            new CreateDriverPayrollSettlementDtoValidator(),
            new AuthorizeDriverPayrollSettlementDtoValidator(),
            new RevokeDriverPayrollSettlementDtoValidator(),
            new CancelDriverPayrollSettlementDtoValidator(),
            new AddSettlementBonusDtoValidator(),
            new AddSettlementExpenseDtoValidator(),
            new AuditSettlementDocumentDtoValidator(),
            new GenerateBankBatchDtoValidator());

        return (db, service);
    }

    private static async Task<BankAccount> SeedCompanyBankAndTemplatesAsync(
        VortexDbContext db, int companyId, bool requireEvidence = false)
    {
        var bankAccount = new BankAccount(0, companyId, "BBVA", "0199887766", "012180001998877661", "BBVA LIQ");
        db.BankAccounts.Add(bankAccount);
        await db.SaveChangesAsync();

        db.BankAccountTreasuryProfiles.Add(new BankAccountTreasuryProfile
        {
            CompanyId = companyId,
            BankAccountId = bankAccount.Id,
            BankCatalogId = 12,
            ShowSettlements = true,
            Status = "ACTIVO"
        });

        db.TreasuryLayoutTemplates.AddRange(
            new TreasuryLayoutTemplate
            {
                CompanyId = companyId,
                BankId = 12,
                BankCode = "012",
                BankName = "BBVA",
                LayoutName = "BBVA MISMO BANCO",
                TreasuryType = SettlementTreasuryScopes.Fiscal,
                IsSameBank = true,
                IncludeHeader = true,
                IncludeSummary = true
            },
            new TreasuryLayoutTemplate
            {
                CompanyId = companyId,
                BankId = 12,
                BankCode = "012",
                BankName = "BBVA",
                LayoutName = "BBVA INTERBANCARIO",
                TreasuryType = SettlementTreasuryScopes.Fiscal,
                IsSameBank = false,
                IncludeHeader = true
            });

        if (requireEvidence)
        {
            db.CompanyParameterSettings.Add(new CompanyParameterSetting
            {
                CompanyId = companyId,
                ParameterKey = "usaEvidenciaTesoreriaPagoLiquidaciones",
                ParameterName = "Usa evidencia en liquidaciones",
                ParameterValue = "1"
            });
        }

        await db.SaveChangesAsync();
        return bankAccount;
    }

    [Fact]
    public async Task FiscalScope_ShouldGenerateDualArchives_WhileSociosGeneratesSingleArchive()
    {
        var (db, sut) = CreateSettlementHarness();
        await using var _ = db;

        var bank = await SeedCompanyBankAndTemplatesAsync(db, 1);

        var fiscalSame = (await sut.StageSettlementTreasuryItemLegacyAsync(new StageSettlementTreasuryItemRequest(
            1, SettlementTreasuryScopes.Fiscal, 101, "LI", 501, "CARLOS RUIZ", "LIQ-101", 4250.50m, "MXN",
            12, "BBVA", "0190001112", "012180001900011123", true, true, "UUID-CFDI-101", true, "TESO"))).Value;

        var fiscalInter = (await sut.StageSettlementTreasuryItemLegacyAsync(new StageSettlementTreasuryItemRequest(
            1, SettlementTreasuryScopes.Fiscal, 102, "GE", 502, "LUIS VEGA", "GE-102", 1800.00m, "MXN",
            72, "BANORTE", "0555666777", "072180005556667771", true, true, null, false, "TESO"))).Value;

        var fiscalBatch = await sut.GenerateSettlementLayoutBatchLegacyAsync(
            new GenerateSettlementLayoutBatchRequest(1, SettlementTreasuryScopes.Fiscal, bank.Id, new[] { fiscalSame.DepositItemId, fiscalInter.DepositItemId }, null, "TESO"));

        fiscalBatch.IsSuccess.Should().BeTrue();
        fiscalBatch.Value.SameBankArchive.Should().NotBeNull();
        fiscalBatch.Value.SameBankArchive!.ItemsCount.Should().Be(1);
        fiscalBatch.Value.InterbankArchive.Should().NotBeNull();
        fiscalBatch.Value.InterbankArchive!.ItemsCount.Should().Be(1);

        var socioItem = (await sut.StageSettlementTreasuryItemLegacyAsync(new StageSettlementTreasuryItemRequest(
            1, SettlementTreasuryScopes.Socios, 201, "LI", 901, "SOCIO LOGISTICO", "SOC-201", 12500.00m, "MXN",
            72, "BANORTE", "0888999000", "072180008889990001", true, true, null, false, "TESO"))).Value;

        var sociosBanks = await sut.GetSettlementBankAccountsLegacyAsync(1, SettlementTreasuryScopes.Socios);
        sociosBanks.IsSuccess.Should().BeTrue();
        sociosBanks.Value.Should().ContainSingle(b => !b.HasInterbankTemplate);

        var sociosBatch = await sut.GenerateSettlementLayoutBatchLegacyAsync(
            new GenerateSettlementLayoutBatchRequest(1, SettlementTreasuryScopes.Socios, bank.Id, new[] { socioItem.DepositItemId }, null, "TESO"));
        sociosBatch.IsSuccess.Should().BeTrue();
        sociosBatch.Value.SameBankArchive.Should().NotBeNull();
        sociosBatch.Value.InterbankArchive.Should().BeNull();

        var restored = await sut.UndoSettlementLayoutTokenLegacyAsync(
            new UndoSettlementLayoutTokenRequest(1, SettlementTreasuryScopes.Socios, sociosBatch.Value.BatchToken, "TESO"));
        restored.IsSuccess.Should().BeTrue();
        restored.Value.Should().Be(1);

        var canceledOk = await sut.CancelSettlementDepositLegacyAsync(
            new CancelSettlementReferenceOrDepositRequest(1, SettlementTreasuryScopes.Socios, socioItem.DepositItemId, "Ajuste", "TESO"));
        canceledOk.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task EvidenceGuard_AccountingPeriodCodes_CheckConsecutive_AndTimbrado_ShouldMatchLegacy()
    {
        var (db, sut) = CreateSettlementHarness();
        await using var _ = db;
        var bank = await SeedCompanyBankAndTemplatesAsync(db, 1, requireEvidence: true);

        var closedStart = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var closedEnd = new DateTime(2026, 1, 31, 23, 59, 59, DateTimeKind.Utc);
        db.AccountingPeriods.Add(new AccountingPeriod
        {
            CompanyId = 1,
            FiscalYear = 2026,
            PeriodNumber = 1,
            StartDateUtc = closedStart,
            EndDateUtc = closedEnd,
            Status = "CERRADO"
        });
        await db.SaveChangesAsync();

        var item = (await sut.StageSettlementTreasuryItemLegacyAsync(new StageSettlementTreasuryItemRequest(
            1, SettlementTreasuryScopes.NonFiscal, 301, "LI", 701, "OPERADOR NF", "NF-301", 3100.75m, "MXN",
            12, "BBVA", "0190009998", "012180001900099988", true, true, "UUID-NF-301", true, "TESO"))).Value;

        var missingEv = await sut.SaveSettlementDepositReferenceLegacyAsync(new SaveSettlementDepositReferenceRequest(
            1, SettlementTreasuryScopes.NonFiscal, bank.Id, item.DepositItemId, "REF-NF-1", "03", null,
            new DateTime(2026, 2, 10, 0, 0, 0, DateTimeKind.Utc), null, null, "TESO"));
        missingEv.IsSuccess.Should().BeFalse();
        missingEv.ErrorCode.Should().Be("EVIDENCE_REQUIRED");

        var pdfBase64 = Convert.ToBase64String(new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D });
        var periodClosedNew = await sut.SaveSettlementDepositReferenceLegacyAsync(new SaveSettlementDepositReferenceRequest(
            1, SettlementTreasuryScopes.NonFiscal, bank.Id, item.DepositItemId, "REF-NF-1", "02", 1042,
            new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc), "comp.pdf", pdfBase64, "TESO"));
        periodClosedNew.IsSuccess.Should().BeTrue();
        periodClosedNew.Value.ResultCode.Should().Be(-1);

        var openSave = await sut.SaveSettlementDepositReferenceLegacyAsync(new SaveSettlementDepositReferenceRequest(
            1, SettlementTreasuryScopes.NonFiscal, bank.Id, item.DepositItemId, "REF-NF-OK", "02", 1042,
            new DateTime(2026, 2, 15, 0, 0, 0, DateTimeKind.Utc), "comp.pdf", pdfBase64, "TESO"));
        openSave.IsSuccess.Should().BeTrue();
        openSave.Value.ResultCode.Should().BeGreaterThan(0);
        openSave.Value.Deposit!.HasEvidence.Should().BeTrue();
        openSave.Value.Deposit.LinkedJournalVoucherId.Should().BeGreaterThan(0);

        (await sut.GetLastCheckNumberLegacyAsync(1, bank.Id)).Value.Should().Be(1042);

        var moveToClosed = await sut.SaveSettlementDepositReferenceLegacyAsync(new SaveSettlementDepositReferenceRequest(
            1, SettlementTreasuryScopes.NonFiscal, bank.Id, item.DepositItemId, "REF-NF-UPD", "03", null,
            new DateTime(2026, 1, 20, 0, 0, 0, DateTimeKind.Utc), "comp.pdf", pdfBase64, "TESO"));
        moveToClosed.Value.ResultCode.Should().Be(-2);

        var cancelWithRef = await sut.CancelSettlementDepositLegacyAsync(
            new CancelSettlementReferenceOrDepositRequest(1, SettlementTreasuryScopes.NonFiscal, item.DepositItemId, "Intent", "TESO"));
        cancelWithRef.IsSuccess.Should().BeFalse();
        cancelWithRef.ErrorCode.Should().Be("CONFLICT");

        var removeEv = await sut.RemoveSettlementDepositEvidenceLegacyAsync(1, SettlementTreasuryScopes.NonFiscal, item.DepositItemId, "TESO");
        removeEv.IsSuccess.Should().BeTrue();

        var printLabel = await sut.PrintSettlementCheckLabelLegacyAsync(1, SettlementTreasuryScopes.NonFiscal, item.DepositItemId, "TESO");
        printLabel.Value.PrintCount.Should().Be(1);

        var timbrado = await sut.CheckSettlementTimbradoLegacyAsync(1, SettlementTreasuryScopes.NonFiscal, item.DepositItemId);
        timbrado.Value.TimbradoCode.Should().Be(1);
    }

    [Fact]
    public async Task AlimonyTreasury_ShouldEnforceLegacyReturnCodes_AndHistoryLog()
    {
        using var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var bank = await SeedCompanyBankAndTemplatesAsync(db, 1);
        var sut = new SpecializedPayrollService(db, GetPolicies());

        var dFin1 = (await sut.StageAlimonyTreasuryDepositLegacyAsync(new StageAlimonyTreasuryDepositRequest(
            1, 8001, "JUAN LOPEZ", "MARIA LOPEZ", "OF-1", 30, "BANCO DEL BAJIO", "SEM-01", 1, 1500.00m, true, false, "NOM"))).Value;
        var dFin2 = (await sut.StageAlimonyTreasuryDepositLegacyAsync(new StageAlimonyTreasuryDepositRequest(
            1, 8002, "PEDRO GOMEZ", "ANA GOMEZ", "OF-2", 12, "BBVA", "SEM-01", 2, 2100.00m, true, false, "NOM"))).Value;
        var dStamped = (await sut.StageAlimonyTreasuryDepositLegacyAsync(new StageAlimonyTreasuryDepositRequest(
            1, 8003, "LUIS TORRES", "EVA TORRES", "OF-3", 12, "BBVA", "SEM-02", 3, 950.00m, false, true, "NOM"))).Value;

        var multiFin = await sut.GenerateAlimonyTreasuryLayoutLegacyAsync(
            new GenerateAlimonyTreasuryLayoutRequest(1, bank.Id, new[] { dFin1.ReceiptId, dFin2.ReceiptId }, "001", null, "NOM"));
        multiFin.IsSuccess.Should().BeFalse();
        multiFin.ErrorCode.Should().Be("-4");

        var bajioMissing = await sut.GenerateAlimonyTreasuryLayoutLegacyAsync(
            new GenerateAlimonyTreasuryLayoutRequest(1, bank.Id, new[] { dFin1.ReceiptId }, null, null, "NOM"));
        bajioMissing.IsSuccess.Should().BeFalse();
        bajioMissing.ErrorCode.Should().Be("-5");

        var okLayout = await sut.GenerateAlimonyTreasuryLayoutLegacyAsync(
            new GenerateAlimonyTreasuryLayoutRequest(1, bank.Id, new[] { dFin1.ReceiptId }, "007", null, "NOM"));
        okLayout.IsSuccess.Should().BeTrue();
        okLayout.Value.TipoTesoreria.Should().Be("PENSION ALIMENTICIA");
        db.PayrollTreasuryLayoutHistoryLegacyRecords.Should().ContainSingle(h => h.TipoTesoreria == "PENSION ALIMENTICIA");

        var firstSave = await sut.SaveAlimonyTreasuryReferencesLegacyAsync(
            new SaveAlimonyTreasuryReferencesRequest(1, new[] { dFin1.Id, dStamped.Id }, "REF-PEN-01", "NOM"));
        firstSave.IsSuccess.Should().BeTrue();
        firstSave.Value.ResultCode.Should().BeGreaterThan(0);

        var secondSave = await sut.SaveAlimonyTreasuryReferencesLegacyAsync(
            new SaveAlimonyTreasuryReferencesRequest(1, new[] { dFin1.Id }, "REF-PEN-02", "NOM"));
        secondSave.IsSuccess.Should().BeTrue();
        secondSave.Value.ResultCode.Should().Be(-3);

        var stampedLayout = await sut.GenerateAlimonyTreasuryLayoutLegacyAsync(
            new GenerateAlimonyTreasuryLayoutRequest(1, bank.Id, new[] { dStamped.ReceiptId }, null, null, "NOM"));
        stampedLayout.IsSuccess.Should().BeFalse();
        stampedLayout.ErrorCode.Should().Be("-1");

        var delStampedRef = await sut.DeleteAlimonyTreasuryReferenceLegacyAsync(1, dStamped.Id, "NOM");
        delStampedRef.IsSuccess.Should().BeFalse();
        delStampedRef.ErrorCode.Should().Be("-1");

        var delOpenRef = await sut.DeleteAlimonyTreasuryReferenceLegacyAsync(1, dFin1.Id, "NOM");
        delOpenRef.IsSuccess.Should().BeTrue();
        var delDeposit = await sut.DeleteAlimonyTreasuryDepositLegacyAsync(1, dFin1.Id, "NOM");
        delDeposit.IsSuccess.Should().BeTrue();
    }
}
